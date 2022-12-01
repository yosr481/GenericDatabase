using System.Collections.Generic;

namespace Database
{
	public class DBRepo
	{
		private static List<DBMetaEntity> _metas = new List<DBMetaEntity>();

		public static List<DBMetaEntity> Metas => _metas;

		public static void AddMeta(DBMetaEntity meta)
		{
			if (_metas.Contains(meta)) return;
			_metas.Add(meta);
		}

		public static void AddMetaList(List<DBMetaEntity> metaList) => metaList.ForEach(entity =>
		{
			if (!_metas.Contains(entity)) _metas.Add(entity);
		});

		public static void ClearAllMetas() => _metas.Clear();

		public static DBMetaEntity? FindMetaByName(string metaName)
		{
			var result = _metas.Find(entity => entity.Name.Equals(metaName));
			return result ?? null;
		}
	}
}