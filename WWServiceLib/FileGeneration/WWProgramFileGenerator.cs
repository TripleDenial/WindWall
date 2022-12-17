using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.IO;

using WWCoreLib;
using WWCoreLib.DataStructures;

namespace WWServiceLib.FileGeneration {
    public class WWProgramFileGenerator : WWFileGeneratorBase {
        public override string FileName => WWFileName.ProgramsFile;
        public WWProgramFileGenerator(int controllerId, DateTime timeStamp) : base(controllerId, timeStamp) { }

        public override byte[] Generate() {
            DataTable programsTable = WWQuery.GetProgramsForController(ControllerId);
            DataTable reactionsTable = WWQuery.GetReactionsForController(ControllerId);
            WWCollection programs = new WWCollection(256, new WWProgram().StructSize);
            foreach(DataRow programRow in programsTable.Rows) {
                WWProgram program = new WWProgram(programRow);
                if(!program.ServerScope) program.SetReactions(reactionsTable);
                programs.Add(program);
            }

            using (MemoryStream ms = new MemoryStream()) {
                ms.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(TimeStamp)), 0, 4);
                ms.Write(programs.ToBytes(), 0, programs.StructSize);
                return ms.ToArray();
            }
        }
    }
}
