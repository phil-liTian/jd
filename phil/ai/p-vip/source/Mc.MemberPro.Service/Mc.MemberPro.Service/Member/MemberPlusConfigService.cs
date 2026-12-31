using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Member
{
    /// <summary>
    /// 付费会员相关配置 Service
    /// </summary>
    public class MemberPlusConfigService
    {
        #region Init
        /// <summary>
        /// 付费会员 - 异步仓储
        /// </summary>
        private readonly MemberPlusConfigRepositoryAsync MemberPlusConfigRep;

        /// <summary>
        /// 付费会员卡等级 - 异步仓储
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;

        public MemberPlusConfigService(MemberPlusConfigRepositoryAsync memberPlusConfigRepositoryAsync, CardLevelRepo cardLevelRepo)
        {
            this.MemberPlusConfigRep = memberPlusConfigRepositoryAsync;
            this.cardLevelRepo = cardLevelRepo;
        }

        #endregion



        #region 获取指定商场的付费会员相关配置信息
        /// <summary>
        /// 获取指定商场的付费会员相关配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pluginNo">应用编号</param>
        /// <returns></returns>
        public async Task<ResponseModel<GetConfigByMallIDModel>> GetConfigByMallID(GetConfigByMallIDRequest request, string pluginNo)
        {
            ResponseModel<GetConfigByMallIDModel> response = new ResponseModel<GetConfigByMallIDModel>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }
            #endregion

            response.Data = new GetConfigByMallIDModel() { IsGranted = true };

            #region 此商场是否有 付费会员 模块使用权限处理

            try
            {
                response.Data.IsGranted = PMSCheck(request.MallID, pluginNo);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "Mallcoo.PMS.Client调用异常";
                return response;
            }


            #endregion

            #region 获取商场的付费会员相关配置
            var memberPlusConfig = await MemberPlusConfigRep.GetByMallID(request.MallID);
            if (memberPlusConfig != null)
            {
                response.Data.Name = memberPlusConfig.Title;
                response.Data.ShortName = memberPlusConfig.SubTitle;
                response.Data.LableUrl = memberPlusConfig.Label;
                response.Data.AgreementName = memberPlusConfig.AgreementName;
            }
            //处理协议是否展示
            response.Data.ShowAgreement = HandleShowAgreement(memberPlusConfig, response.Data.IsGranted);
            #endregion

            #region 获取该商场的卡级信息
            var cardLevelList = await cardLevelRepo.GetListByMallID(request.MallID);
            response.Data.CardLevelList = cardLevelList.Select(x => Mc.Util.ModelConverter.ConvertObject<Mc.MemberPro.Entity.CardLevel, CardLevel>(x)).ToList();

            #endregion

            return response;
        }

        /// <summary>
        /// 处理是否展示协议
        /// </summary>
        /// <param name="config"></param>
        /// <param name="isGranted"></param>
        /// <returns></returns>
        private bool HandleShowAgreement(Entity.MemberPlusConfig config, bool isGranted)
        {
            //未开通销控 或 未配置过付费会员
            if (!isGranted || config == null)
            {
                return false;
            }

            //协议内容是否配置
            if (string.IsNullOrWhiteSpace(config.AgreementName) || string.IsNullOrWhiteSpace(config.Agreement))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 销控校验
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pluginNo"></param>
        /// <returns></returns>
        private bool PMSCheck(long mallID, string pluginNo)
        {
            var res = Mallcoo.PMS.Client.APIClient.GetInstance.Check(new Mallcoo.PMS.Contract.Request.GetMaintRequest
            {
                MallID = mallID,
                ProdCode = pluginNo
            });

            return res.Code == Mallcoo.PMS.Code.CodeEnum.Success && res.Data != null && res.Data.BizCode == Mallcoo.PMS.Code.CodeEnum.Success;

        }
        #endregion

    }
}
