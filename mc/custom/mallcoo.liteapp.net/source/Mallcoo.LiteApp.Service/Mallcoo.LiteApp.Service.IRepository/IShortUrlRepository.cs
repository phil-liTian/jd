using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.IRepository
{
    /// <summary>
    /// 短链相关功能
    /// </summary>
    public interface IShortUrlRepository
    {
        /// <summary>
        /// 生成短链相关功能
        /// </summary>
        /// <param name="orignUrl"></param>
        /// <returns></returns>
        Task<string> GetShortUrl(long mallId, string orignUrl);
    }
}
