using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    /// <summary>
    /// 封装OPService相关客户端方法
    /// </summary>
    public interface IOPServiceClientWrap
    {
        /// <summary>
        /// 根据mallId获取AppId
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<string> GetAppIdByMallId(long mallId);
    }
}
