using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 商场服务接口
    /// </summary>
    public interface IMallService
    {
        /// <summary>
        /// 根据商场ID获取商场名称
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        Task<string> GetMallNameById(long mallId);
        /// <summary>
        /// 根据商场ID获取商场电话
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<string> GetMallTelById(long mallId);
    }
}
