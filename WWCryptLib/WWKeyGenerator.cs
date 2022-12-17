using System;
using System.Collections.Generic;
using System.Text;

namespace WWCryptLib
{
    public static class WWKeyGenerator
    {
        private static Random rand;

        static WWKeyGenerator()
        {
            rand = new Random();
        }

        public static byte[] Generate(int length)
        {
            byte[] key = new byte[length];
            rand.NextBytes(key);
            return key;
        }
    }
}
