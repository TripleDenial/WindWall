using System;

namespace WWCoreLib.Cryptography
{
    public static class WWKeyGenerator {
        private static Random rand = new Random();

        public static byte[] Generate(int length) {
            byte[] key = new byte[length];
            rand.NextBytes(key);
            return key;
        }
    }
}
