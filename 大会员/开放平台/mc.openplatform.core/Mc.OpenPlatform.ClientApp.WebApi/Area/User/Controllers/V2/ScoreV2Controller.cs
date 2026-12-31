using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Param;
using Mc.OpenPlatform.ClientApp.Service.Shop;
using Mc.OpenPlatform.ClientApp.Service.User;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.User.Controllers.V2
{
    /// <summary>
    /// 用户积分管理接口
    /// </summary>
    [Route("User/Score/v2")]
    public class ScoreV2Controller : BaseController
    {
        #region 初始化

        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserServiceV2 userServiceV2 = new UserServiceV2();

        /// <summary>
        /// 商户服务
        /// </summary>
        private static ShopService shopService = new ShopService();


        #endregion


        #region 根据手机号增加消费积分

        /// <summary>
        /// 根据手机号消费增加积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/Plus/ByMobile")]
        public async Task<APIResponse<ConsumeScoreByMobileModel>> ConsumePlusByMobile([FromBody]PlusConsumeScoreParam param)
        {
            var result = new APIResponse<ConsumeScoreByMobileModel>();

            if (param == null)
                return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError);

            if (string.IsNullOrWhiteSpace(param.Mobile) || param.PayAmount < 0 || param.TradeTime == null ||
                (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID)))
                return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError);

            if (param.TotalAmount < 0 || param.PromotionAmount < 0)
            {
                return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError,"订单总金额或优惠总金额格式错误");
            }

            var consumePromotionList = param.ConsumePromotionList;
            if (consumePromotionList != null && consumePromotionList.Count>0)
            {
                foreach (var item in consumePromotionList)
                {
                    if (item.Amount <= 0)
                    {
                        return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError, "优惠明细列表优惠金额格式错误");
                    }
                }
            }

            var consumePayList = param.ConsumePayList;
            if (consumePayList != null && consumePayList.Count > 0)
            {
                foreach (var item in consumePayList)
                {
                    if (item.Amount <= 0)
                    {
                        return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError, "付费明细列表优惠金额格式错误");
                    }
                }
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：未找到相关商家";
                return result;
            }

            param.McShopID = sid;

            result = await userServiceV2.ConsumePlusByMobile(basicInfo.MallID, param, "Consume/Plus/ByMobile", basicInfo.AppID);

            return result;
        }

        #endregion

        #region 根据卡号增加消费积分

        /// <summary>
        /// 根据卡号增加消费积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/Plus/ByMallCardNo")]
        public async Task<APIResponse<ConsumeScoreByCardNoModel>> ConsumePlusByMallCardNo([FromBody]PlusConsumeScoreParam param)
        {
            var result = new APIResponse<ConsumeScoreByCardNoModel>();

            if (param == null)
                return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.ParamsError);

            if (string.IsNullOrWhiteSpace(param.MallCardNo) || param.PayAmount < 0 || param.TradeTime == null ||
                (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID)))
                return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.ParamsError);

            if (param.TotalAmount < 0 || param.PromotionAmount < 0)
            {
                return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.ParamsError, "订单总金额或优惠总金额格式错误");
            }

            var consumePromotionList = param.ConsumePromotionList;
            if (consumePromotionList != null && consumePromotionList.Count > 0)
            {
                foreach (var item in consumePromotionList)
                {
                    if (item.Amount <= 0)
                    {
                        return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.ParamsError, "优惠明细列表优惠金额格式错误");
                    }
                }
            }

            var consumePayList = param.ConsumePayList;
            if (consumePayList != null && consumePayList.Count > 0)
            {
                foreach (var item in consumePayList)
                {
                    if (item.Amount <= 0)
                    {
                        return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.ParamsError, "付费明细列表优惠金额格式错误");
                    }
                }
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：未找到相关商家";
                return result;
            }

            param.McShopID = sid;

            result = await userServiceV2.ConsumePlusByCardNo(basicInfo.MallID, param, "Consume/Plus/ByMallCardNo", basicInfo.AppID);

            return result;
        }

        #endregion

        #region 根据微信OpenID增加消费积分

        /// <summary>
        /// 根据微信OpenID增加消费积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/Plus/ByWXOpenID")]
        public async Task<APIResponse<ConsumeScoreByMobileModel>> ConsumePlusByWXOpenID([FromBody]PlusConsumeScoreParam param)
        {
            var result = new APIResponse<ConsumeScoreByMobileModel>();

            if (param == null)
                return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError);

            if (string.IsNullOrWhiteSpace(param.WXOpenID) || param.PayAmount < 0 || param.TradeTime == null ||
                (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID)))
                return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError);

            if (param.TotalAmount <= 0 || param.PromotionAmount < 0)
            {
                return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError, "订单总金额或优惠总金额格式错误");
            }

            var consumePromotionList = param.ConsumePromotionList;
            if (consumePromotionList != null && consumePromotionList.Count > 0)
            {
                foreach (var item in consumePromotionList)
                {
                    if (item.Amount <= 0)
                    {
                        return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError, "优惠明细列表优惠金额格式错误");
                    }
                }
            }

            var consumePayList = param.ConsumePayList;
            if (consumePayList != null && consumePayList.Count > 0)
            {
                foreach (var item in consumePayList)
                {
                    if (item.Amount <= 0)
                    {
                        return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError, "付费明细列表优惠金额格式错误");
                    }
                }
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：未找到相关商家";
                return result;
            }

            param.McShopID = sid;

            result = await userServiceV2.ConsumePlusByOpenID(basicInfo.MallID, param, "Consume/Plus/ByOpenID", basicInfo.AppID);

            return result;
        }

        #endregion

        #region 获取会员积分明细列表

        /// <summary>
        /// 获取会员积分明细列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/Records/")]
        public async Task<APIResponse<GetScoreRecordModel>> GetRecords([FromBody] GetScoreRecordParam param)
        {
            if (string.IsNullOrWhiteSpace(param.Mobile) && string.IsNullOrWhiteSpace(param.MallCardNo)&& string.IsNullOrWhiteSpace(param.OpenUserID))
                return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.BasicInfoIsNull);

            var result = await userServiceV2.GetScoreRecords(basicInfo.AppID, basicInfo.MallID, param);
            return result;
        }
        #endregion


    }
}
