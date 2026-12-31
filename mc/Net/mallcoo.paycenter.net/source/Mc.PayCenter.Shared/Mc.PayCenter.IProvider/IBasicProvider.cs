using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 基础信息相关
    /// </summary>
    public interface IBasicProvider
    {
        /// <summary>
        ///获取基础信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="msgType"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        Task<string> GetBasicMessage(long mallId, string msgType, object param);
    }
}
