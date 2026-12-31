using System;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.MP.Code;
using Mc.Incentive.MP.ContractModel;
using Mc.Incentive.MP.ContractModel.MP;
using Mc.Incentive.MP.Repository;
using MongoDB.Repository;

namespace Mc.Incentive.MP.Service
{
    /// <summary>
    /// 配置 service
    /// </summary>
    public class ConfigService
    {
        #region GetInstance
        private static Lazy<ConfigService> _lazy = new Lazy<ConfigService>(() => { return new ConfigService(); });
        public static ConfigService GetInstance => _lazy.Value;
        private ConfigService() { }
        #endregion

        #region Init
        /// <summary>
        /// 满赠配置 异步仓储实例
        /// </summary>
        private IncentiveConfigRepositoryAsync ConfigRepAsync => RepositoryContainer.Resolve<IncentiveConfigRepositoryAsync>();
        #endregion

        /// <summary>
        /// 获取商场配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IncentiveConfig> GetByMall(long mallID)
        {
            return await ConfigRepAsync.GetByMall(mallID);
        }

        #region 保存配置信息
        /// <summary>
        /// 保存配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public async Task<MPResponse> Save(SaveConfigParam request, long updateID, string updateName)
        {
            MPResponse response = new MPResponse();
            #region 基础参数校验
            if (request == null || request.MallID <= 0)
            {
                response.Code = CodeEnum.ParamsError;
                return response;
            }
            #endregion

            IncentiveConfig config = await GetByMall(request.MallID);
            #region 新增
            if (config == null)
            {
                config = await AddConfig(request, updateID, updateName);
            }
            #endregion
            #region 修改
            else
            {
                await UpdateConfig(request, updateID, updateName, config);
            }
            #endregion

            return response;
        }

        /// <summary>
        /// 修改配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        private async Task UpdateConfig(SaveConfigParam request, long updateID, string updateName, IncentiveConfig config)
        {
            config.CantStackConsume = request.CantStackConsume;
            config.UpdateID = updateID;
            config.UpdateName = updateName;
            config.UpdateTime = DateTime.Now;

            await ConfigRepAsync.Modify(config);
        }

        /// <summary>
        /// 新增配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        private async Task<IncentiveConfig> AddConfig(SaveConfigParam request, long updateID, string updateName)
        {
            DateTime nowTime = DateTime.Now;

            IncentiveConfig config = new IncentiveConfig()
            {
                MallID = request.MallID,
                CantStackConsume = request.CantStackConsume,
                CreateID = updateID,
                CreateName = updateName,
                CreateTime = nowTime,
                UpdateID = updateID,
                UpdateName = updateName,
                UpdateTime = nowTime,
                State = Enum.StateType.Normal
            };
            await ConfigRepAsync.Add(config);
            return config;
        }
        #endregion
    }
}
