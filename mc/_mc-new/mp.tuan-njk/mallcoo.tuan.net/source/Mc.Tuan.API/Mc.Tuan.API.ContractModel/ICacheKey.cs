using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{
    /// <summary>
    /// 缓存key
    /// </summary>
    public interface ICacheKey
    {
        string GetCacheKey();
    }
}
