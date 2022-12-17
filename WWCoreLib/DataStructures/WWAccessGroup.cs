using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WWCoreLib.DataStructures {
    public class WWAccessGroup : IDataStructure {
        public int StructSize { get; } = 125;

        public short Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<WWAccessLevel> Levels { get; } = new List<WWAccessLevel>();
        public WWAccessGroup TempGroup { get; set; }

        public byte[] ToBytes () {
            BitArray access_lvls = new BitArray(1000);
            foreach (WWAccessLevel level in Levels.Where(lvl => lvl.LevelIdOnHac >= 0))                
                access_lvls[level.LevelIdOnHac] = true;
            if(TempGroup != null) {
                foreach (WWAccessLevel level in TempGroup.Levels.Where(lvl => lvl.LevelIdOnHac >= 0))
                    access_lvls[level.LevelIdOnHac] = true;
            }
            return WW.ToBytes(access_lvls);
        }
    }
}
