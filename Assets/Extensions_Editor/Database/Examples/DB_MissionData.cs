using System;
using System.Collections.Generic;

namespace Database
{
    [Serializable]
    public class DB_MissionData : DBEntity
    {
        public DB_MissionDef MissionDef;
        public enum Status
        {
            Unassigned,
            Active,
            Fail,
            Success
        }
        public Status CurrentStatus;
        public List<Status> CurrentObjectivesStatus = new List<Status>();

        public DB_MissionData(DBMetaEntity meta) : base(meta)
        {
        }
        public DB_MissionData(DBMetaEntity meta, Guid id) : base(meta, id)
        {
        }
    }
}