using System.Collections.Generic;
using UnityEngine;

namespace Database
{
	public class DBRepo
	{
		private static DBRepo _instance = null;

		public static DBRepo Instance
		{
			get { return _instance ??= new DBRepo(); }
		}

		private static List<DBMetaEntity> _metas = new List<DBMetaEntity>();

		public static List<DBMetaEntity> Metas => _metas;

		public void AddMeta(DBMetaEntity meta)
		{
			if (_metas.Contains(meta)) return;
			_metas.Add(meta);
		}

		public void AddMetaList(List<DBMetaEntity> metaList) => metaList.ForEach(entity =>
		{
			if (!_metas.Contains(entity)) _metas.Add(entity);
		});

		public void ClearAllMetas() => _metas.Clear();

		public DBMetaEntity? FindMetaByName(string metaName)
		{
			var result = _metas.Find(entity => entity.Name.Equals(metaName));
			return result ?? null;
		}
	}
}