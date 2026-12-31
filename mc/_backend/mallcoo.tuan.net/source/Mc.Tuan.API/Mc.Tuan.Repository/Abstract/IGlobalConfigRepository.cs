using Mc.Tuan.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    public interface IGlobalConfigRepository
    {
        /// <summary>
        /// 获取商场全局配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<GlobalConfig> GetGlobalConfig(long mallID);


        /// <summary>
        /// 同步获取全局配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        GlobalConfig GetGlobalConfigSync(long mallID);

        /// <summary>
        /// 获取全局配置列表
        /// </summary>
        /// <returns></returns>
        Task<List<GlobalConfig>> GetGlobalConfigs(List<long> mallIds);
    }
}
