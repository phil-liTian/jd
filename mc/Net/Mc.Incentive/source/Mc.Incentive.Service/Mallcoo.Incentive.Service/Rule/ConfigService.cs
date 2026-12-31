using Mc.Incentive.Entity;
using Mc.Incentive.Service.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.Rule
{
    /// <summary>
    /// 配置service
    /// </summary>
    public class ConfigService
    {
        #region GetInstance
        private static Lazy<ConfigService> _lazy = new Lazy<ConfigService>(() => { return new ConfigService(); });
        public static ConfigService GetInstance => _lazy.Value;
        private ConfigService() { }
        #endregion

        #region Init
        private IncentiveConfigRepositoryAsync configRepAsync => RepositoryContainer.Resolve<IncentiveConfigRepositoryAsync>();
        #endregion

        /// <summary>
        /// 获取商场的满赠活动配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IncentiveConfig> GetConfigByMall(long mallID)
        {
            IncentiveConfig config = await configRepAsync.GetByMall(mallID);
            if (config == null)
            {
                config = new IncentiveConfig()
                {
                    MallID = mallID,
                    CantStackConsume = false
                };
            }

            return config;
        }
    }
}
