using System.Linq;
using Database;
using UnityEditor;
using UnityEngine;

namespace Extensions_Editor.Database.Editor
{
	public class DatabaseEditor : EditorWindow
	{
		private Vector2 sideBarScrollView;
		private Vector2 propertiesScrollView;

		[MenuItem("Window/DBEditor")]
		private static void ShowWindow()
		{
			var window = GetWindow<DatabaseEditor>();
			window.titleContent = new GUIContent("Database");
			window.Show();
		}

		private void OnGUI()
		{
			EditorGUILayout.BeginHorizontal();
			if (GUILayout.Button("Reload", GUILayout.MaxWidth(65)))
			{
			}
			if (GUILayout.Button("Save Database", GUILayout.MaxWidth(120)))
			{
			}
			EditorGUILayout.EndHorizontal();
			
			EditorGUILayout.BeginHorizontal();

			EditorGUILayout.BeginVertical("box", GUILayout.MaxWidth(175), GUILayout.ExpandHeight(true));
			ColorUtility.TryParseHtmlString("#784B84", out var newColor);
			EditorGUILayout.BeginHorizontal(backgroundStyle(newColor));
			GUILayout.Space(65);
			GUILayout.Label("Metas", GUILayout.MaxWidth(175));
			EditorGUILayout.EndHorizontal();
			GUILayout.Space(10);
			sideBarScrollView = EditorGUILayout.BeginScrollView(sideBarScrollView, GUILayout.MaxWidth(175));

			var entities = DBExtensions.GetAllTypes(typeof(DBEntity));
			foreach (var entity in entities)
			{
				if (GUILayout.Button(entity.Name[3..]))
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
			// DrawSidebar(currentProperty);

			EditorGUILayout.EndScrollView();

			// DrawAddCharacterClassTypeButton();

			EditorGUILayout.EndVertical();

			EditorGUILayout.BeginVertical("box", GUILayout.ExpandHeight(true), GUILayout.ExpandWidth(true));
			// if (selectedClass != null)
			// {
			GUILayout.BeginHorizontal();
			// DrawClassLabelName();
			// DrawDeleteCharacterClassButton();
			GUILayout.EndHorizontal();
			GUILayout.Space(10);
			propertiesScrollView =
				EditorGUILayout.BeginScrollView(propertiesScrollView, GUILayout.ExpandHeight(true));

				// DrawClassFields();
				//DrawSelectedPropertiesPanel();

			EditorGUILayout.EndScrollView();
			GUILayout.Space(10);
				// DrawAddStatButton();
			// }
			// else
			// {
			// 	EditorGUILayout.BeginVertical(GUILayout.ExpandHeight(true));
			// 	GUILayout.FlexibleSpace();
			//
			//
			// 	EditorGUILayout.LabelField("Select an item from the list", labelFieldStyle);
			// 	GUILayout.FlexibleSpace();
			// 	EditorGUILayout.EndVertical();
			// }

			EditorGUILayout.EndVertical();

			EditorGUILayout.EndHorizontal();
		}
		
		private GUIStyle backgroundStyle(Color color)
		{
			GUIStyle style = new GUIStyle();
			Texture2D texture = new Texture2D(1, 1);

			texture.SetPixel(0, 0, color);
			texture.Apply();
			style.normal.background = texture;
			return style;
		}
		
	}
}
