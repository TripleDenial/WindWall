using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace WWServiceLib.FileGeneration {
    public static class WWFileGeneratorFactory {
        public static WWFileGeneratorBase Create(string fileName, int controllerId, DateTime timeStamp) {
            switch(fileName) {
                case WWFileName.PointsFile: return new WWPointFileGenerator(controllerId, timeStamp);
                case WWFileName.ModesFile: return new WWModeFileGenerator(controllerId, timeStamp);
                case WWFileName.LevelsFile: return new WWLevelFileGenerator(controllerId, timeStamp);
                case WWFileName.CardsFile: return new WWCardFileGenerator(controllerId, timeStamp);
                case WWFileName.ProgramsFile: return new WWProgramFileGenerator(controllerId, timeStamp);
                default: return null;
            }
        }
    }
}
