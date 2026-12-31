using System;

namespace Mc.PayCenter.Util
{
    public class SingleInstance<T>
    {
        private static readonly Lazy<T> Lazy = new Lazy<T>();

        public static T Instance => Lazy.Value;
    }
}
