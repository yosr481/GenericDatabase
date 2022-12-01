using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization.Formatters.Binary;

namespace Database
{
    public class DbUtils
    {
        private static readonly List<DBEntity> ReusableList = new List<DBEntity>();

        public static List<T> FindEntities<T>(DBMetaEntity meta, Predicate<T> filter, List<T> result, Comparison<T> sort) where T : DBEntity
        {
            ClearReusableEntityList();
            var value = meta.FindEntities(
                filter == null ? (Predicate<DBEntity>)null : e => filter((T)e),
                ReusableList,
                sort == null ? (Comparison<DBEntity>)null : (e1, e2) => sort((T)e1, (T)e2));
            InitList(ref result, value.Count);
            if (value.Count != 0)
            {
                for (var i = 0; i < value.Count; i++) result.Add((T)value[i]);
                ClearReusableEntityList();
            }

            return result;
        }
        private static void InitList<T>(ref List<T> result, int capacity = 0) where T : DBEntity
        {
            if (result != null) result.Clear();
            else result = new List<T>(capacity);
        }
        private static void ClearReusableEntityList()
        {
            ReusableList.Clear();
        }

        private static readonly string LocalPath = 
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppDomain.CurrentDomain.FriendlyName, "SaveV1.bytes");
        public static void SaveDatabase()
        {
            var allMetas = DBRepo.Metas;

            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppDomain.CurrentDomain.FriendlyName);
            if (!Path.IsPathFullyQualified(path))
            {
                Directory.CreateDirectory(path);
            }
            using (FileStream stream = File.Open(LocalPath, FileMode.Create))
            {
                BinaryFormatter formatter = new BinaryFormatter();
#pragma warning disable SYSLIB0011
                formatter.Serialize(stream, allMetas);
#pragma warning restore SYSLIB0011
                Console.WriteLine($"File saved at: {LocalPath}");
            }
        }

        public static List<DBMetaEntity> Load()
        {
            if (!File.Exists(LocalPath))
            {
                return new List<DBMetaEntity>();
            }

            using (FileStream stream = File.Open(LocalPath, FileMode.Open))
            {
                BinaryFormatter formatter = new BinaryFormatter();
#pragma warning disable SYSLIB0011
                return (List<DBMetaEntity>)formatter.Deserialize(stream);
#pragma warning restore SYSLIB0011
            }
        }

        // this delegate is just, so you don't have to pass an object array. _(params)_
        public delegate object ConstructorDelegate(params object[] args);

        public static ConstructorDelegate CreateConstructor(Type type, params Type[] parameters)
        {
            // Get the constructor info for these parameters
            var constructorInfo = type.GetConstructor(parameters);

            // define a object[] parameter
            var paramExpr = Expression.Parameter(typeof(Object[]));

            // To feed the constructor with the right parameters, we need to generate an array 
            // of parameters that will be read from the initialize object array argument.
            var constructorParameters = parameters.Select((paramType, index) =>
                // convert the object[index] to the right constructor parameter type.
                Expression.Convert(
                    // read a value from the object[index]
                    Expression.ArrayAccess(
                        paramExpr,
                        Expression.Constant(index)),
                    paramType)).ToArray();

            // just call the constructor.
            var body = Expression.New(constructorInfo, constructorParameters);

            var constructor = Expression.Lambda<ConstructorDelegate>(body, paramExpr);
            return constructor.Compile();
        }
    }
}