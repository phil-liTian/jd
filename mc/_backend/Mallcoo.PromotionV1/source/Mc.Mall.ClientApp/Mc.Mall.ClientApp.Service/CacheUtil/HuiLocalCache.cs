using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Mc.Mall.ClientApp.Service.CacheUtil
{
    public class HuiLocalCache<TData>
    {
        private static InMemDataCache<TData> _instance;
        private static object objLock = new object();

        public static InMemDataCache<TData> Instance()
        {
            //需要单例实现
            if (_instance == null)
            {
                lock (objLock)
                {
                    if (_instance == null)
                    {
                        _instance = new InMemDataCache<TData>();
                    }
                }
            }
            return _instance;
        }
    }
}
