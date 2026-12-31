using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.Config;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Shared;
using Mc.Mall.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 卡券系统配置服务
    /// </summary>
    public class CouponConfigService
    {
        #region 初始化

        /// <summary>
        /// 卡券系统配置服务-异步仓储
        /// </summary>
        private CouponConfigRepositoryAsync ccRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<CouponConfigRepositoryAsync>();
            }
        }

        /// <summary>
        /// 商场配置表-异步仓储
        /// </summary>
        private MallConfigRepositoryReaderAsync mcrRedAsync
        {
            get { return RepositoryContainer.Resolve<MallConfigRepositoryReaderAsync>(); }
        }

        #endregion

        /// <summary>
        /// 更改商户券配置
        /// </summary>
        /// <param name="request">商户券配置数据</param>
        /// <returns></returns>
        public async Task<MPResponse> UpdateShopRuleConfig(SaveShopConfigRequest request)
        {
            MPResponse response = new MPResponse() { Code = Code.Success };

            #region 入参校验
            if (request == null || request.MallID <= 0)
            {
                response.Code = Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            await ccRepAsync.UpdateShopRuleAudit(request);

            return response;
        }

        #region 是否需要审核商户券模板
        /// <summary>
        /// 是否需要审核商户券模板
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns>true：需要审核，false：不需要审核</returns>
        public async Task<bool> IsAuditShopRule(long mallID)
        {
            CouponConfig config = await ccRepAsync.Get(mallID);
            if (config == null)
            {
                return false;
            }

            return config.IsAuditShopRule;
        }
        #endregion

        #region 获取商场关于卡券系统的配置信息

        /// <summary>
        /// 获取商场关于卡券系统的配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<CouponConfig> GetByMallID(long mallID)
        {
            return ccRepAsync.Get(mallID);
        }

        ///// <summary>
        ///// 通过商场ID修改长效二维码天数
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="days">长效二维码天数</param>
        ///// <returns></returns>
        //public async Task ModifyQrCodeTime(long mallID, int days)
        //{
        //    await ccRepAsync.ModifyQrCodeTime(mallID: mallID, days: days);
        //}

        ///// <summary>
        ///// 获取商场关于卡券系统的配置信息
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <returns></returns>
        //public CouponConfig GetByMallID2(long mallID)
        //{
        //    return ccRepAsync.GetByMallID(mallID);
        //}

        public async Task<MallConfig> GetMallConfig(long mallID)
        {
            return await mcrRedAsync.GetAsync(x => x.MallID == mallID);
        }

        #endregion
    }
}
