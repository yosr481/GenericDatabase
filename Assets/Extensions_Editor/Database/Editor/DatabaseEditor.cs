using System.Linq;
using Database;
using UnityEditor;
using UnityEngine;

namespace Extensions_Editor.Database.Editor
{
	public class DatabaseEditor : EditorWindow
	{
		[MenuItem("Window/DBEditor")]
		private static void ShowWindow()
		{
			var window = GetWindow<DatabaseEditor>();
			window.titleContent = new GUIContent("Database");
			window.Show();
		}

		private void OnGUI()
		{
			EditorGUILayout.BeginVertical(new GUIStyle());
			var entities = DBExtensions.GetAllTypes(typeof(DBEntity));
			foreach (var entity in entities)
			{
				if (GUILayout.Button(entity.Name))
				{
					var fields = DBExtensions.GetAllFieldsOfType(entity).ToList();
					var props = DBExtensions.GetAllPropsOfType(typeof(DBEntity)).ToList();
					foreach (var propInfo in props)
					{
						Debug.Log(propInfo.PropertyType.Name + " : " + propInfo.Name);
					}
					foreach (var fieldInfo in fields)
					{
						Debug.Log(fieldInfo.FieldType.Name + " : " + fieldInfo.Name);
					}
				}
			}
			EditorGUILayout.EndVertical();
		}
	}
}
