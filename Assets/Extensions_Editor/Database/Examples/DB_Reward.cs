using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Database
{
    [Serializable]
    public class DB_Reward : DBEntity
    {

        public DB_Reward(DBMetaEntity meta) : base(meta)
        {
        }
        public DB_Reward(DBMetaEntity meta, Guid id) : base(meta, id)
        {
        }
    }
}