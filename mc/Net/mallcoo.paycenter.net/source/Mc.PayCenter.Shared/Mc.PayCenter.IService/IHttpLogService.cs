using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 调用日志业务接口
    /// </summary>
    public interface IHttpLogService
    {
        /// <summary>
        /// 创建日志
        /// </summary>
        /// <param name="uniqueNo"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        Task<bool> AddCreateLog(string uniqueNo, HttpType httpType, Object request, Object response);
    }
}
