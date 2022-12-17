using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WWCoreLib;

namespace WWServiceLib.FileGeneration {
    public abstract class WWFileGeneratorBase {
        public int ControllerId { get; set; }
        public DateTime TimeStamp { get; set; } = WW.BaseDateTime;
        public abstract string FileName { get; }

        public WWFileGeneratorBase(int controllerId, DateTime timeStamp) {
            ControllerId = controllerId;
            TimeStamp = timeStamp;
        }

        public abstract byte[] Generate();
    }
}
