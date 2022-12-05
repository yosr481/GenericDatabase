using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;

namespace Database
{
	public static class DBExtensions
	{
		public static T[] GetAllInstances<T>() where T : DBEntity
		{
			Type type = typeof(T);
			string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name); // FindAssets uses tags - check documentation for more info
			T[] result = new T[guids.Length];
			for (int i = 0; i < guids.Length; i++)
			{
				string path = AssetDatabase.GUIDToAssetPath(guids[i]);
				result[i] = AssetDatabase.LoadAssetAtPath(path, typeof(T)) as T;
			}

			return result;
		}

		public static Type[] GetAllTypes(Type ofType)
		{
			var listOfTypes = AppDomain.CurrentDomain.GetAssemblies()
				.SelectMany(domainAssembly => domainAssembly.GetTypes())
				.Where(type => type.IsSubclassOf(ofType)
				).ToArray();
			return listOfTypes;
		}
		
		public static T[] GetAllTypes<T>()
		{
			var listOfTypes = AppDomain.CurrentDomain.GetAssemblies()
				.SelectMany(domainAssembly => domainAssembly.GetTypes())
				.Where(type => type.IsSubclassOf(typeof(T)))
				.Select(type => (T) DbUtils.CreateConstructor(typeof(T), typeof(DBMetaEntity))?.Invoke(DBRepo.Instance.FindMetaByName(typeof(T).Name + "_meta") ?? new DBMetaEntity(typeof(T).Name + "_meta")))
				.ToArray();

			return listOfTypes;
		}

		public static FieldInfo[] GetAllFieldsOfType(Type ofType)
		{
			return ofType.GetFields();
		}
		
		public static PropertyInfo[] GetAllPropsOfType(Type ofType)
		{
			return ofType.GetProperties();
		}
	}
}
