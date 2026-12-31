namespace Mc.Tuan.Util
{
    public class SingleInstance<T>
    {
        private static readonly Lazy<T> Lazy = new Lazy<T>();

        public static T Instance
        {
            get { return Lazy.Value; }
        }
    }
}
