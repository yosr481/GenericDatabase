using System;
using System.Collections.Generic;

namespace Database
{
    public class DB_DataRow<T> where T : DBEntity
    {
        private static DBMetaEntity _metaDefault;
        public static DBMetaEntity MetaDefault
        {
            get
            {
                if (_metaDefault == null) _metaDefault = DBRepo.Instance.FindMetaByName(typeof(T).Name + "_meta") ?? new DBMetaEntity(typeof(T).Name + "_meta");
                return _metaDefault;
            }
        }

        public static int CountEntities => MetaDefault.CountEntities;

        public static T? FindEntity(Predicate<T> filter)
        {
            return MetaDefault.FindEntity(entity => filter == null || filter((T)entity)) as T;
        }
        public static List<T> FindEntities(Predicate<T> filter, List<T> result = null, Comparison<T> sort = null) => DbUtils.FindEntities(MetaDefault, filter, result, sort);
        public static void ForEachEntity(Action<T> action, Predicate<T> filter = null, Comparison<T> sort = null)
        {
            MetaDefault.ForEachEntity(entity => action((T)entity),
                filter == null ? null : (Predicate<DBEntity>)(entity => filter((T)entity)),
                (Comparison<DBEntity>)(sort == null ? (Comparison<T>)null : (e1, e2) => sort((T)e1, (T)e2)));
        }
        public static T GetEntity(Guid entityId) => (T)MetaDefault.GetEntity(entityId);
        public static T GetEntity(int index) => (T)MetaDefault.GetEntity(index);
        public static T GetEntity(string entityName) => (T)MetaDefault.GetEntity(entityName);

        private static readonly DbUtils.ConstructorDelegate DefaultConstructor = DbUtils.CreateConstructor(typeof(T), typeof(DBMetaEntity));
        private static readonly DbUtils.ConstructorDelegate IdConstructor = DbUtils.CreateConstructor(typeof(T), typeof(DBMetaEntity), typeof(Guid));
        public static T NewEntity() => (T) DefaultConstructor(MetaDefault);
        public static T NewEntity(Guid id) => (T) IdConstructor(MetaDefault, id);
    }
}