using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Database
{
    [Serializable]
    public class DB_MissionDef : DBEntity
    {
        public enum Status
        {
            Inactive,
            Active
        }

        public Status CurrentStatus;
        public List<DB_MissionDef> PreRequiredMissions = new List<DB_MissionDef>();
        public List<DB_Objective> Objectives = new List<DB_Objective>();
        public List<DB_Reward> Rewards = new List<DB_Reward>();

        public DB_MissionDef(DBMetaEntity meta) : base(meta)
        {
        }
        public DB_MissionDef(DBMetaEntity meta, Guid id) : base(meta, id)
        {
        }
    }
}