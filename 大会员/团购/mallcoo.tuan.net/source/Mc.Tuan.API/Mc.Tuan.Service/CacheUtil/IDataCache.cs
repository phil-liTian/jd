using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.CacheUtil
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public interface IDataCache<TData>
    {
        TimeSpan Ttl
        {
            get;
        }

        void Set(string key, TData value);

        void Set(string key, TData value, TimeSpan ttl);

        object Get(string key);

        void PurgeExpiredEntries();
    }
}
