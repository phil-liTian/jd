using Mc.Tuan.API.ContractModel;
using Mc.Tuan.Code;
using Mc.Tuan.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Service
{
    [DependencyIoc(typeof(IEnterpriseService))]
    public class EnterpriseService : IEnterpriseService
    {


        IEnterpriseConfigRuleRepository enterpriseConfigRuleRep = null;

        IEnterpriseConfigRepository enterpriseConfigRep = null;

        public EnterpriseService()
        {
            enterpriseConfigRuleRep = GlobalAppContext.ServiceProvider.GetRequiredService<IEnterpriseConfigRuleRepository>();

            enterpriseConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<IEnterpriseConfigRepository>();
        }

        /// <summary>
        /// 查询企业配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<QueryEnterpriseConfigResponse>> QueryEnterpriseConfig(QueryEnterpriseConfigRequest request)
        {
            if (request.MallId <= 0 || request.TuanId <= 0 || request.PageLocation == Enum.PageLocationType.None)
            {
                throw new McTuanException(APIResponseCode.ParamsError);
            }
            ResponseModel<QueryEnterpriseConfigResponse> response = new ResponseModel<QueryEnterpriseConfigResponse>()
            {
                Code = (int)APIResponseCode.Success,
                Data = new QueryEnterpriseConfigResponse()
            };
            EnterpriseConfig enterpriseConfig = null;
            //获取设置指定商品的规则
            var rule = await enterpriseConfigRuleRep.GetEffectRuleByTuanId(request.MallId, request.TuanId);
            if (rule != null && rule.ID > 0)
            {
                enterpriseConfig = await enterpriseConfigRep.GetConfig(request.MallId, rule.BusinessConfigId);
            }

            if (CheckAvailability(enterpriseConfig, request.PageLocation))
            {
                response.Data.BusinessConfigId = enterpriseConfig.BusinessConfigId;
                response.Data.BusinessCode = !string.IsNullOrEmpty(ConfigContainer.Enterprise_BusinessCode) ? int.Parse(ConfigContainer.Enterprise_BusinessCode) : 0;
                response.Data.Extend = new ChannelExtendInfo
                {
                    MainTitle = enterpriseConfig.MainTitle ?? "",
                    SubTitle = enterpriseConfig.SubTitle ?? ""
                };
                return response;
            }

            //获取全部团购参与配置
            enterpriseConfig = await enterpriseConfigRep.GetAllTuanConfig(request.MallId, request.PageLocation);
            //展示入口
            if (enterpriseConfig != null)
            {
                response.Data.BusinessConfigId = enterpriseConfig.BusinessConfigId;
                response.Data.BusinessCode = !string.IsNullOrEmpty(ConfigContainer.Enterprise_BusinessCode) ? int.Parse(ConfigContainer.Enterprise_BusinessCode) : 0;
                response.Data.Extend = new ChannelExtendInfo
                {
                    MainTitle = enterpriseConfig.MainTitle ?? "",
                    SubTitle = enterpriseConfig.SubTitle ?? ""
                };
            }
            return response;
        }

        /// <summary>
        /// 验证有效性
        /// </summary>
        /// <param name="config"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private bool CheckAvailability(EnterpriseConfig config, PageLocationType type)
        {
            var now = DateTime.Now;
            //校验时间是否有效以及展示入口
            if (config != null && config.AllowShowPages.Contains((int)type) && (config.PeriodType == PeriodType.LongTerm || (config.ShowBeginTime < now && config.ShowEndTime > now)))
            {
                return true;
            }
            return false;
        }
    }
}
