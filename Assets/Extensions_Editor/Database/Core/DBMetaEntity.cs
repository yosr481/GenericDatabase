using System;
using System.Collections.Generic;
using UnityEngine;

namespace Database
{
    [Serializable]
    public class DBMetaEntity : IEquatable<DBMetaEntity>
    {
        protected readonly DBStoreMeta Store = new DBStoreMeta();
        
        public DBEntity this[Guid entityId] => Store[entityId];
        public DBEntity this[int index] => Store[index];
        public DBEntity this[string entityName] => Store[entityName];
        public int CountEntities => Store.Count;
        private Guid id;
        public Guid Id => id;
        public string Name;

        public DBMetaEntity(string dbEntityName = "")
        {
            this.id = Guid.NewGuid();
            Name = dbEntityName;
        }
        
        public DBMetaEntity(Guid id, string name)
        {
            this.id = id;
            Name = name;
        }

        public DBEntity NewEntity()
        {
            var result = new DBEntity(this);
            return result;
        }

        public DBEntity NewEntity(Guid entityId)
        {
            var result = new DBEntity(this, entityId);
            return result;
        }

        public DBEntity GetEntity(Guid entityId)
        {
            return Store[entityId];
        }

        public DBEntity GetEntity(string entityName)
        {
            return Store[entityName];
        }

        public DBEntity GetEntity(int index)
        {
            return Store[index];
        }

        public void ForEachEntity(Action<DBEntity> action, Predicate<DBEntity> filter = null, Comparison<DBEntity> sort = null)
        {
            if (sort == null)
            {
                var storeCount = Store.Count;
                //do not change to foreach
                for (var i = 0; i < storeCount; i++)
                {
                    var entity = Store[i];
                    if (filter != null && !filter(entity)) continue;
                    action(entity);
                }
            }
            else
            {
                var list = new List<DBEntity>();
                var storeCount = Store.Count;
                //do not change to foreach
                for (var i = 0; i < storeCount; i++)
                {
                    var entity = Store[i];
                    if (filter != null && !filter(entity)) continue;
                    list.Add(entity);
                }

                list.Sort(sort);
                var count = list.Count;
                //do not change to foreach
                for (var i = 0; i < count; i++) action(list[i]);

            }
        }

        public DBEntity FindEntity(Predicate<DBEntity> filter)
        {
            if (Store.Count == 0) return null;
            for (var i = 0; i < Store.Count; i++)
            {
                var entity = Store[i];
                if (filter(entity)) return entity;
            }

            return null;
        }

        public List<DBEntity> FindEntities(Predicate<DBEntity> filter, List<DBEntity> result = null, Comparison<DBEntity> sort = null)
        {
            if (result == null) result = new List<DBEntity>();
            else result.Clear();

            if (Store.Count == 0) return result;

            for (var i = 0; i < Store.Count; i++)
            {
                var entity = Store[i];
                if (filter == null || filter(entity)) result.Add(entity);
            }

            if (sort != null) result.Sort(sort);
            return result;
        }

        public List<DBEntity> GetAllEntities()
        {
            return Store.ToList();
        }

        internal void OnEntityNameChange(int entityIndex, string oldName, string newName)
        {
            Store.OnEntityNameChange(entityIndex, oldName, newName);
        }

        internal void InvalidateNameCache()
        {
            Store.InvalidateNameCache();
        }

        public bool HasEntity(Guid entityId)
        {
            return Store.ContainsKey(entityId);
        }

        public List<DBEntity> EntitiesToList(List<DBEntity> result = null)
        {
            return Store.ToList(result);
        }

        public int FindEntityIndex(Predicate<DBEntity> filter)
        {
            for (var i = 0; i < Store.Count; i++)
            {
                var entity = Store[i];
                if (filter(entity)) return i;
            }

            return -1;
        }

        public int FindEntityIndex(Guid id)
        {
            var entity = GetEntity(id);
            return entity?.Index ?? -1;
        }

        public Guid FindEntityId(int index)
        {
            var entity = GetEntity(index);
            return entity?.Id ?? Guid.Empty;
        }

        public void ClearEntities()
        {
            Store.Clear();
        }

        //register (add) row
        internal void Register(DBEntity entity)
        {
            Store.Add(entity);
            DBRepo.Instance.AddMeta(this);
        }

        //unregister (remove) row
        internal void Unregister(DBEntity entity, bool clearRelations = true)
        {
            Store.Remove(entity);
        }

        public override string ToString() => "Meta [name:" + Name + ", type:" + GetType().FullName + "]";

        public bool Equals(DBMetaEntity? other) => other != null && Id == other.Id;
    }
}