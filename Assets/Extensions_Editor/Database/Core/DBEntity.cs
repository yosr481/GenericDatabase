using System;
using UnityEngine;

namespace Database
{
    [Serializable]
    public class DBEntity : IEquatable<DBEntity>
    {
        public DBMetaEntity Meta { get; private set; }
        public Guid MetaId => Meta.Id;
        public string MetaName => Meta.Name;
        protected bool deleted;
        public bool IsDeleted => deleted;
        public event Action<DBEntity> OnUnload;
        private Guid id;
        public Guid Id => id;
        public string Name;
        public int Index { internal set; get; }

        public DBEntity(DBMetaEntity meta) : this(meta, NewEntityId())
        {
            
        }

        public DBEntity(DBMetaEntity meta, Guid id)
        {
            Meta = meta ?? throw new Exception("Meta can not be null");
            this.id = id;
            Meta.Register(this);
        }

        private static Guid NewEntityId()
        {
            return Guid.NewGuid();
        }

        public void Delete()
        {
            if (IsDeleted) return;

            Exception ex = null;

            Catch(ref ex, () =>
            {
                Meta.Unregister(this);
            });

            Catch(ref ex, Unload, () =>
            {
                Meta = null;
            });

            if (ex != null) throw ex;
        }

        public bool Equals(DBEntity? other) => other != null && Id == other.Id;

        public override string ToString() => "Entity [id:" + Id + (IsDeleted ? ", [deleted]" : (Meta == null ? "" : ", meta=" + Meta.Name)) + ", type:" + GetType().FullName + "]";

        private void Unload()
        {
            deleted = true;
            OnUnload?.Invoke(this);
        }

        private static void Catch(ref Exception exception, Action action, Action finallyAction = null)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                if (exception == null) exception = e;
            }
            finally
            {
                finallyAction?.Invoke();
            }
        }
    }
}