using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.MP.Code;
using Mc.Coupon.Weixin.MP.ContractModel;
using Mc.Coupon.Weixin.MP.ContractModel.Config;
using Mc.Coupon.Weixin.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.MP.Service
{
    /// <summary>
    /// 核销通知配置service
    /// </summary>
    public class UseNoticeConfigService
    {
        #region GetInstance
        private static Lazy<UseNoticeConfigService> _lazy = new Lazy<UseNoticeConfigService>(() => { return new UseNoticeConfigService(); });
        public static UseNoticeConfigService GetInstance => _lazy.Value;
        private UseNoticeConfigService() { }
        #endregion

        /// <summary>
        /// 核销通知配置仓储实例
        /// </summary>
        private UseNoticeConfigRepoAsync useNoticeConfigRep = RepositoryContainer.Resolve<UseNoticeConfigRepoAsync>();

        private CardVoucherRuleRepoAsync ruleRep = RepositoryContainer.Resolve<CardVoucherRuleRepoAsync>();

        #region 保存核销通知第三方配置信息
        /// <summary>
        /// 保存核销通知第三方配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MPResponse> SaveConfig(UseNoticeConfigSaveRequest request, long updateID, string updateName)
        {
            MPResponse response = new MPResponse() { Code = MPCode.Success };

            if (request == null || request.NoticeType <= 0)
            {
                response.Code = Code.MPCode.ParamsError;
                response.Message = response.Code.Description();
                return response;
            }

            UseNoticeConfig config = ConfigDTOToConfig(request, updateID, updateName);

            if (request.ID > 0)
            {
                await useNoticeConfigRep.UpdateByID(config);
            }
            else
            {
                config.CreatorID = config.UpdatorID;
                config.Creator = config.Updator;
                config.CreateTime = config.UpdateTime;
                await useNoticeConfigRep.Add(config);
            }

            return response;
        }

        #region 将配置DTO转换为实体
        /// <summary>
        /// 将配置DTO转换为实体
        /// </summary>
        /// <param name="request"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        private UseNoticeConfig ConfigDTOToConfig(UseNoticeConfigSaveRequest request, long updateID, string updateName)
        {
            UseNoticeConfig config = new UseNoticeConfig()
            {
                ID = request.ID,
                NoticeType = (NoticeType)request.NoticeType,
                RuleIDs = request.RuleIDs,
                PubKey = request.PubKey,
                IdentityID = request.IdentityID,
                Url = request.Url,

                Del = false,
                UpdatorID = updateID,
                Updator = updateName,
                UpdateTime = DateTime.Now
            };

            return config;
        }
        #endregion

        #endregion

        #region 获取指定类别的配置信息
        /// <summary>
        /// 获取平安配置信息
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse<UseNoticeConfigModel>> GetWecloudxInfo()
        {
            return await GetInfo(NoticeType.Wecloudx);
        }

        /// <summary>
        /// 获取指定类别的配置信息
        /// </summary>
        /// <param name="noticeType"></param>
        /// <returns></returns>
        private async Task<MPResponse<UseNoticeConfigModel>> GetInfo(NoticeType noticeType)
        {
            MPResponse<UseNoticeConfigModel> response = new MPResponse<UseNoticeConfigModel>() { Code = MPCode.Success };

            UseNoticeConfig config = await useNoticeConfigRep.GetByNoticeType(noticeType);
            if (config == null)
            {
                response.Code = MPCode.DataIsNull;
                response.Message = response.Code.Description();
                return response;
            }

            UseNoticeConfigModel model = new UseNoticeConfigModel()
            {
                ID = config.ID,
                NoticeType = (int)config.NoticeType,
                PubKey = config.PubKey,
                IdentityID = config.IdentityID,
                Url = config.Url,
                RuleInfos = await GetRuleInfos(config.RuleIDs)
            };

            response.Data = model;
            return response;
        }

        /// <summary>
        /// 获取配置对应的券模板集合
        /// </summary>
        /// <param name="ruleIDs"></param>
        /// <returns></returns>
        private async Task<List<RuleInfo>> GetRuleInfos(IEnumerable<long> ruleIDs)
        {
            if (ruleIDs == null || ruleIDs.Count() == 0)
            {
                return new List<RuleInfo>();
            }

            List<CardVoucherRule> ruleList = await ruleRep.GetBaseInfosByIDs(ruleIDs);
            if (ruleList == null || ruleList.Count == 0)
            {
                return new List<RuleInfo>();
            }

            List<RuleInfo> ruleInfoList = new List<RuleInfo>(ruleList.Count);
            foreach (var rule in ruleList)
            {
                RuleInfo ruleInfo = new RuleInfo()
                {
                    ID = rule.ID,
                    RuleNo = rule.RuleNo,
                    RuleName = rule.RuleName
                };
                ruleInfoList.Add(ruleInfo);
            }

            return ruleInfoList;
        }
        #endregion
    }
}
