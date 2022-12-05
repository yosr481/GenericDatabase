using System;
using System.Linq;
using Database;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Extensions_Editor.Database.Editor
{
	public class DatabaseEditor : EditorWindow
	{
		private Type[] entities;
		private Type selectedType;
		
		private Vector2 sideBarScrollView;
		private Vector2 propertiesScrollView;

		[MenuItem("Window/DBEditor")]
		private static void ShowWindow()
		{
			var window = GetWindow<DatabaseEditor>();
			window.titleContent = new GUIContent("Database");
			window.Show();
		}
		
		private MultiColumnHeaderState _multiColumnHeaderState;
		private MultiColumnHeader _multiColumnHeader;
		private readonly Color _lighterColor = Color.white * 0.3f;
		private readonly Color _darkerColor = Color.white * 0.1f;
		

		private void OnEnable()
		{
			DbUtils.Load();
			entities = DBExtensions.GetAllTypes(typeof(DBEntity));
			if (entities.Length > 0)
			{
				selectedType = entities[0];
			}
		}

		private void OnGUI()
		{
			DrawTopFrame();

			EditorGUILayout.BeginHorizontal();

			DrawLeftView();

			EditorGUILayout.BeginVertical("box", GUILayout.ExpandHeight(true), GUILayout.ExpandWidth(true));
			
			GUILayout.BeginHorizontal();
			if (selectedType == null) return;
			
			var fields = selectedType.GetFields();
			foreach (var field in fields)
			{
				EditorGUILayout.LabelField(field.Name, GUILayout.Width(150));
			}
			GUILayout.EndHorizontal();
			
			GUILayout.Space(10);
			
			propertiesScrollView =
				EditorGUILayout.BeginScrollView(propertiesScrollView, GUILayout.ExpandHeight(true));

			var meta = DBRepo.Instance.FindMetaByName(selectedType.Name + "_meta");
			if (meta != null && meta.CountEntities > 0)
			{
				for (int i = 0; i < meta.CountEntities; i++)
				{
					var item = meta[i];
					var props = DBExtensions.GetAllPropsOfType(item.GetType()).ToList();
					var currentFields = DBExtensions.GetAllFieldsOfType(item.GetType()).ToList();
					EditorGUILayout.BeginHorizontal();
					foreach (var fieldInfo in currentFields)
					{
						if (fieldInfo.GetValue(item) == null)
						{
							EditorGUILayout.LabelField("", GUILayout.Width(150));
							continue;
						}
						EditorGUILayout.LabelField(fieldInfo.GetValue(item).ToString(), GUILayout.Width(150));
					}
					EditorGUILayout.EndHorizontal();
				}
			}
			
			EditorGUILayout.EndScrollView();
			GUILayout.Space(10);

			EditorGUILayout.EndVertical();

			EditorGUILayout.EndHorizontal();
		}

		private void DrawLeftView()
		{
			EditorGUILayout.BeginVertical("box", GUILayout.MaxWidth(175), GUILayout.ExpandHeight(true));

			DrawMetasTitle();

			GUILayout.Space(10);
			sideBarScrollView = EditorGUILayout.BeginScrollView(sideBarScrollView, GUILayout.MaxWidth(175));

			foreach (var entity in entities)
			{
				if (GUILayout.Button(entity.Name[3..]))
				{
					selectedType = entity;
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

			EditorGUILayout.EndScrollView();

			EditorGUILayout.EndVertical();
		}

		private void DrawMetasTitle()
		{
			ColorUtility.TryParseHtmlString("#784B84", out var newColor);
			EditorGUILayout.BeginHorizontal(backgroundStyle(newColor));

			GUILayout.Space(65);

			GUILayout.Label("Metas", GUILayout.MaxWidth(175));

			EditorGUILayout.EndHorizontal();
		}

		private static void DrawTopFrame()
		{
			EditorGUILayout.BeginHorizontal();
			if (GUILayout.Button("Reload", GUILayout.MaxWidth(65)))
			{
				DbUtils.Load();
				Debug.Log("Loading...");
			}

			if (GUILayout.Button("Save Database", GUILayout.MaxWidth(120)))
			{
				DbUtils.SaveDatabase();
			}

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
