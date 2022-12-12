using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.IMGUI.Controls;

public class DatabaseEditorWindow : EditorWindow
{
    
    [MenuItem("Window/AnotherDBEditor")]
    private static void ShowWindow()
    {
        // Create a new editor window and set the title
        var window = EditorWindow.GetWindow<DatabaseEditorWindow>();
        window.titleContent = new GUIContent("Database Editor");
        // Show the editor window
        window.Show();
    }

    private void OnEnable()
    {
        // Get all the classes in the current assembly
        var classes = Assembly.GetExecutingAssembly().GetTypes();

        // Filter the classes to only include those that implement the IEntity interface
        entityClasses = classes.Where(c => typeof(IEntity).IsAssignableFrom(c) && !c.IsInterface).ToArray();
    }
    
    private Type[] entityClasses;

    // Private field to hold a reference to the database
    private readonly Database<IEntity> database = Database<IEntity>.Instance;

    // Private field to hold the type of entity to display in the editor window
    private Type entityType;

    // Private field to hold the list of entities to display in the editor window
    private List<IEntity> entities;
    int selectedEntityTypeIndex = -1;

    // Private method to draw the editor window's user interface
    private void OnGUI()
    {
        // Draw a drop-down list to allow the user to select the type of entity to display
        var entityTypes = entityClasses.Select(c => c.Name).ToArray();
        selectedEntityTypeIndex = EditorGUILayout.Popup(selectedEntityTypeIndex, entityTypes);
        entityType = entityClasses[selectedEntityTypeIndex];


        // Draw a button to refresh the editor window's view of the database
        if (GUILayout.Button("Refresh"))
        {
            // Retrieve the list of entities of the specified type from the database
            entities = database.GetAll();
        }
        
        if (entities != null && entities.Count > 0)
        {
            
            // Draw a scrollable list to display the entities in the editor window
            foreach (var entity in entities)
            {
                EditorGUILayout.LabelField(entity.Id.ToString());
            }
        }
        
        // Draw a button to create a new entity of the specified type
        if (GUILayout.Button("Create Entity"))
        {
            // Create a new instance of the entity type
            var entity = (IEntity)Activator.CreateInstance(entityType);

            // Add the entity to the database
            database.Add(entity);
        }

        // Draw a button to save the current state of the database to a file
        if (GUILayout.Button("Save Database"))
        {
            // Save the database to a file
            database.Save(Application.dataPath + "/Resources/DB.bytes");
        }

        // Draw a button to load a saved state of the database from a file
        if (GUILayout.Button("Load Database"))
        {
            // Load the database from a file
            database.Load(Application.dataPath + "/Resources/DB.bytes");
        }

        // Draw a button to delete the selected entity from the database
        if (GUILayout.Button("Delete Entity"))
        {
            // Delete the selected entity from the database
            database.Delete(entities.FirstOrDefault().Id);
        }

        // Draw a button to update the selected entity in the database
        if (GUILayout.Button("Update Entity"))
        {
            // Update the selected entity in the database
            database.Update(entities.FirstOrDefault());
        }
    }
}
