using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using System.IO;

namespace WWCoreLib {
    class WWMessageFormatter : IFormatter {
        ISurrogateSelector IFormatter.SurrogateSelector { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        SerializationBinder IFormatter.Binder { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        StreamingContext IFormatter.Context { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        object IFormatter.Deserialize(Stream serializationStream) {
            throw new NotImplementedException();
        }

        void IFormatter.Serialize(Stream serializationStream, object graph) {
            throw new NotImplementedException();
        }

    }
}
