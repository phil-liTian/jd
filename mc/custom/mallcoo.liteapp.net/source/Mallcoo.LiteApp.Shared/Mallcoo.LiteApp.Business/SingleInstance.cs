using System;

namespace Mallcoo.LiteApp.Business
{
    /// <summary>
    /// 单例方法
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SingleInstance<T>
    {
        private static readonly Lazy<T> Lazy = new Lazy<T>();

        public static T Instance
        {
            get { return Lazy.Value; }
        }
    }
}
