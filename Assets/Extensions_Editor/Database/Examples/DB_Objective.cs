using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Database
{
    [Serializable]
    public class DB_Objective : DBEntity
    {
        public List<Predicate<object>> Checks = new List<Predicate<object>>();
        
        public DB_Objective(DBMetaEntity meta) : base(meta)
        {
        }
        public DB_Objective(DBMetaEntity meta, Guid id) : base(meta, id)
        {
        }
    }
}