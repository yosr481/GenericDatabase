using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;

public interface IEntity
{
    // Private field to store the next available ID value
    private static int nextId = 1;

    // Public property to access the ID value of the entity
    public int Id { get; set; }
}

[Serializable]
public class Users : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; }

    public List<Posts> Posts { get; set; }
}

[Serializable]
public class Posts : IEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
}


public class Database<T> where T : IEntity
{
    private Dictionary<Type, List<IEntity>> tables;

    // Private constructor to prevent external instantiation
    private Database()
    {
        this.tables = new Dictionary<Type, List<IEntity>>();
    }

    // Static instance property
    public static Database<T> Instance { get; } = new Database<T>();
    // Create methods
    public void Add(T entity)
    {
        // Get the list of entities for the specified type
        // or create a new list if it doesn't exist
        // Assign a unique ID value to the entity
        var type = typeof(T);
        if (type.GetField("nextId", BindingFlags.NonPublic | BindingFlags.Static) is FieldInfo nextIdField)
        {
            nextIdField.SetValue(null, (int)nextIdField.GetValue(null) + 1);
            entity.Id = (int)nextIdField.GetValue(null);
        }
        if (!this.tables.ContainsKey(type))
        {
            this.tables[type] = new List<IEntity>();
        }

        var list = this.tables[type];

        // Use the GetProperties method to get a list of the properties of the entity type
        var properties = type.GetProperties();

        // Iterate over the list of properties
        foreach (var property in properties)
        {
            // Check if the property is of a type that implements the IEntity interface
            if (typeof(IEntity).IsAssignableFrom(property.PropertyType))
            {
                // The property is of a type that implements the IEntity interface, so the entity has a nested entity
                Console.WriteLine("The entity has a nested entity of type " + property.PropertyType.Name);
            }
        }

        // Add the entity to the list
        list.Add(entity);
    }

    public void Add<TParent, TNested>(TParent parentEntity, TNested nestedEntity) where TParent : IEntity where TNested : IEntity
    {
        // Assume that the parentEntity variable holds a reference to the parent entity, and the nestedEntity variable holds a reference to the nested entity

        // Check if the parent entity has a property that is a list of the type of the nested entity
        if (typeof(TParent).GetProperty(typeof(TNested).Name) is PropertyInfo listProperty)
        {
            // The parent entity has a list property of the type of the nested entity, and can be accessed through the listProperty variable
            // Use the GetValue method of the PropertyInfo class to get the value of the list property
            var list = (List<TNested>)listProperty.GetValue(parentEntity);
            if (list == null)
            {
                listProperty.SetValue(parentEntity, new List<TNested>());
                list = (List<TNested>)listProperty.GetValue(parentEntity);
            }
            // Use the Add method of the List class to add the nested entity to the list
            list?.Add(nestedEntity);
        }
    }

    // Read methods
    public T GetById(int id)
    {
        // Get the list of entities for the specified type
        var type = typeof(T);
        if (!this.tables.ContainsKey(type))
        {
            return default(T);
        }

        var list = this.tables[type];

        // Return the entity with the specified ID
        return (T)list.FirstOrDefault(x => x.Id == id);
    }

    public List<T> GetAll()
    {
        // Get the list of entities for the specified type
        var type = typeof(T);
        if (!this.tables.ContainsKey(type))
        {
            return new List<T>();
        }

        var list = this.tables[type];

        // Return the list of entities as the specified type
        return list.Cast<T>().ToList();
    }

    // Update methods
    public void Update(T entity)
    {
        // Get the list of entities for the specified type
        var type = typeof(T);
        if (!this.tables.ContainsKey(type))
        {
            return;
        }

        var list = this.tables[type];

        // Find the existing entity with the specified ID
        var existingEntity = list.FirstOrDefault(x => x.Id == entity.Id);
        if (existingEntity != null)
        {
            // Update the properties of the existing entity
            // with the values from the new entity
        }
    }

    public void Delete(int id)
    {
        // Get the list of entities for the specified type
        var type = typeof(T);
        if (!this.tables.ContainsKey(type))
        {
            return;
        }

        var list = this.tables[type];

        // Find the entity with the specified ID
        var entity = list.FirstOrDefault(x => x.Id == id);
        if (entity != null)
        {
            // Use reflection to find the properties of the entity
            // that implement the IEntity interface
            var properties = type.GetProperties()
                .Where(x => typeof(IEntity).IsAssignableFrom(x.PropertyType));

            foreach (var property in properties)
            {
                // Get the value of the property
                var propertyValue = property.GetValue(entity);

                // If the property value is not null,
                // it represents a nested entity
                if (propertyValue != null)
                {
                    // Delete the nested entity
                    this.Delete((IEntity)propertyValue);
                }
            }

            // Remove the entity from the list
            list.Remove(entity);
        }
    }

    private void Delete(IEntity propertyValue)
    {
        Delete(propertyValue.Id);
    }

    public void Save(string filePath)
    {
        // Generate a new AES key and initialization vector
        using (var aes = Aes.Create())
        {
            aes.GenerateKey();
            aes.GenerateIV();

            // Create a new binary formatter
            var formatter = new BinaryFormatter();

            // Open the specified file for writing
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
#pragma warning disable SYSLIB0011
                // Write the AES key and initialization vector to the file
                formatter.Serialize(stream, aes.Key);
                formatter.Serialize(stream, aes.IV);

                // Create a new crypto stream using the AES key and initialization vector
                using (var cryptoStream = new CryptoStream(stream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    // Iterate over the entities in the tables dictionary
                    foreach (var table in this.tables)
                    {
                        // Serialize each entity to the crypto stream
                        foreach (var entity in table.Value)
                        {
                            formatter.Serialize(cryptoStream, entity);
                        }
                    }
                }
#pragma warning restore SYSLIB0011
            }
        }
    }

    public void Load(string filePath)
    {
        // Create a new binary formatter
        var formatter = new BinaryFormatter();

        // Open the specified file for reading
        using (var stream = new FileStream(filePath, FileMode.Open))
        {
#pragma warning disable SYSLIB0011
            // Read the AES key and initialization vector from the file
            var key = (byte[])formatter.Deserialize(stream);
            var iv = (byte[])formatter.Deserialize(stream);

            // Create a new AES object using the key and initialization vector
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                // Create a new crypto stream using the AES key and initialization vector
                using (var cryptoStream = new CryptoStream(stream, aes.CreateDecryptor(), CryptoStreamMode.Read))
                {
                    // Deserialize the entity data from the crypto stream
                    while (cryptoStream.Position < cryptoStream.Length)
                    {
                        var entity = (T)formatter.Deserialize(cryptoStream);

                        // Add the entity to the tables dictionary
                        this.Add(entity);
                    }
                }
            }
#pragma warning restore SYSLIB0011
        }
    }
}