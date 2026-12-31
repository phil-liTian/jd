using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Shop;
using Mc.OpenPlatform.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.User.Controllers.V1
{
    /// <summary>
    /// 用户积分管理接口
    /// </summary>
    [Route("User/Score/v1")]
    public class ScoreController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserService userService = new UserService();

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        /// <summary>
        /// 权限服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        /// <summary>
        /// 商户服务
        /// </summary>
        private static ShopService shopService = new ShopService();

        #endregion

        #region 根据用户ID扣除会员积分接口

        /// <summary>
        /// 根据用户ID扣除会员积分接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Subtract/ByOpenUserID/")]
        public async Task<APIResponse> SubtractByOpenUserID([FromBody]SubtractByOpenUserIDParam param)
        {
            var result = new APIResponse();
            if (string.IsNullOrWhiteSpace(param.OpenUserId) || string.IsNullOrWhiteSpace(param.TransID) || param.Score < 1 || !System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.ScoreEvent))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUserByOpenUserID(param.OpenUserId);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                return result;
            }

            APIResponse<CheckToken> checkResult = new APIResponse<CheckToken>();
            if (!string.IsNullOrWhiteSpace(param.UserToken))
            {
                //检查UserToken的正确性
                checkResult = await authService.CheckToken(param.UserToken);
                if (checkResult.Code != (int)ClientCode.Success)
                {
                    result.Code = (int)checkResult.Code;
                    result.Message = checkResult.Message;
                    return result;
                }

                if (ou.UserID != checkResult.Data.UserID)
                {
                    result.Code = (int)ClientCode.ParamsError;
                    result.Message = ClientCode.ParamsError.Description() + ",Token与OpenUserId不匹配";
                    return result;
                }
            }

            return await userService.OperationScore(BasicInfo.AppID, param.TransID, ou.OpenUserID, ou.UserID, BasicInfo.MallID, -Math.Abs(param.Score), "Subtract/ByOpenUserID/", param.ScoreEvent, ScoreOperationType.Subtract,param.Reason);
        }

        #endregion

        #region 根据用户ID增加会员积分接口

        /// <summary>
        /// 根据用户ID增加会员积分接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Plus/ByOpenUserID/")]
        public async Task<APIResponse> PlusByOpenUserID([FromBody]PlusByOpenUserIDParam param)
        {
            var result = new APIResponse();
            if (string.IsNullOrWhiteSpace(param.OpenUserId) || string.IsNullOrWhiteSpace(param.TransID) || param.Score < 1 || !System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.ScoreEvent))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUserByOpenUserID(param.OpenUserId);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                return result;
            }

            APIResponse<CheckToken> checkResult = new APIResponse<CheckToken>();
            if (!string.IsNullOrWhiteSpace(param.UserToken))
            {
                //检查UserToken的正确性
                checkResult = await authService.CheckToken(param.UserToken);
                if (checkResult.Code != (int)ClientCode.Success)
                {
                    result.Code = (int)checkResult.Code;
                    result.Message = checkResult.Message;
                    return result;
                }

                if (ou.UserID != checkResult.Data.UserID)
                {
                    result.Code = (int)ClientCode.ParamsError;
                    result.Message = ClientCode.ParamsError.Description() + ",Token与OpenUserId不匹配";
                    return result;
                }
            }

            return await userService.OperationScore(BasicInfo.AppID, param.TransID, ou.OpenUserID, ou.UserID, BasicInfo.MallID, Math.Abs(param.Score), "Plus/ByOpenUserID/", param.ScoreEvent, ScoreOperationType.Plus,param.Reason);
        }

        #endregion


        #region 根据手机号消费增加积分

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

            if (string.IsNullOrWhiteSpace(param.Mobile) || param.Amount <= 0 || param.TradeTime == null ||
                (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID)))
                return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ParamsError);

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
            
            result = await userService.ConsumePlusByMobile(basicInfo.MallID, param, "Consume/Plus/ByMobile", basicInfo.AppID);

            return result;
        }

        #endregion

        #region 根据卡号消费增加积分

        /// <summary>
        /// 根据卡号消费增加积分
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

            if (string.IsNullOrWhiteSpace(param.MallCardNo) || param.Amount <= 0 || param.TradeTime == null || 
                (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID)))
                return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.ParamsError);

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

            result = await userService.ConsumePlusByCardNo(basicInfo.MallID, param, "Consume/Plus/ByMallCardNo", basicInfo.AppID);

            return result;
        }

        #endregion


        #region 根据手机号获取会员积分明细列表

        /// <summary>
        /// 根据手机号获取会员积分明细列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/Records/ByMobile/")]
        public async Task<APIResponse<GetScoreRecordModel>> GetRecordsByMobile([FromBody] GetScoreRecordByMobileParam param)
        {
            if (string.IsNullOrWhiteSpace(param.Mobile) || string.IsNullOrWhiteSpace(param.VCode))
                return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.BasicInfoIsNull);

            var result = await userService.GetScoreRecords(basicInfo.AppID, basicInfo.MallID, param);
            return result;
        }
        #endregion


        #region 积分抵线下消费-通过手机号扣减积分

        /// <summary>
        /// 积分抵线下消费-通过手机号扣减积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/Subtract/ByMobile")]
        public async Task<APIResponse> ConsumeSubtractByMobile([FromBody]SubtractConsumeScoreParam param)
        {
            var result = new APIResponse();

            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (string.IsNullOrWhiteSpace(param.Mobile) || param.Score <= 0 || param.SubtractTime == null || param.SubtractTime==DateTime.MinValue)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (!(param.Deduction == 1 || param.Deduction == 2))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            //扣减方为商户，但是没有传入商户时
            if (param.Deduction==2 && !param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            //扣减方为商户
            if (param.Deduction == 2)
            {
                var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
                if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
                {
                    result.Code = (int)ClientCode.ParamsError;
                    result.Message = "参数异常：未找到相关商家";
                    return result;
                }

                param.McShopID = sid;
            }

            result = await userService.ConsumeSubtractByMobile(basicInfo.MallID, param, "Consume/Subtract/ByMobile", basicInfo.AppID);

            return result;
        }

        #endregion

        #region 积分抵线下消费-通过会员卡号扣减积分

        /// <summary>
        /// 积分抵线下消费-通过会员卡号扣减积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/Subtract/ByMallCardNo")]
        public async Task<APIResponse> ConsumeSubtractByMallCardNo([FromBody]SubtractConsumeScoreParam param)
        {
            var result = new APIResponse();

            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (string.IsNullOrWhiteSpace(param.MallCardNo) || param.Score <= 0 || param.SubtractTime == null || param.SubtractTime == DateTime.MinValue)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (!(param.Deduction == 1 || param.Deduction == 2))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            //扣减方为商户，但是没有传入商户时
            if (param.Deduction == 2 && !param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            //扣减方为商户
            if (param.Deduction == 2)
            {
                var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
                if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
                {
                    result.Code = (int)ClientCode.ParamsError;
                    result.Message = "参数异常：未找到相关商家";
                    return result;
                }

                param.McShopID = sid;
            }

            result = await userService.ConsumeSubtractByMallCardNo(basicInfo.MallID, param, "Consume/Subtract/ByMallCardNo", basicInfo.AppID);

            return result;
        }
        #endregion


        #region 积分抵线下消费-查询扣减是否成功
        /// <summary>
        /// 查询商场/商户的积分扣减记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Check/ByTransID/")]
        public async Task<APIResponse> CheckByTransID([FromBody]SubtractConsumeScoreCheckParam param)
        {
            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var result = await userService.GetDeductScoreCheck(param.TransID, basicInfo.AppID);
            return result;
        }
        #endregion

        #region 积分抵线下消费-查询扣减积分记录
        /// <summary>
        /// 查询商场/商户的积分扣减记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/DeductScoreRecord/")]
        public async Task<APIResponse<List<GetDeductScoreRecordModel>>> GetDeductScoreRecord([FromBody]GetDeductScoreRecordParam param)
        {
            if (param == null)
                return ResponseBuilder.Create<List<GetDeductScoreRecordModel>>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<GetDeductScoreRecordModel>>(ClientCode.BasicInfoIsNull);

            if (param.Deduction == 2)
            {
                var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
                if (sid == 0)
                    return ResponseBuilder.Create<List<GetDeductScoreRecordModel>>(ClientCode.Fail);

                param.McShopID = sid;
            }
            var result = await userService.GetDeductScoreRecord(param, basicInfo.AppID);
            return result;
        }
        #endregion


        #region 根据手机号增加会员积分
        /// <summary>
        /// 根据手机号增加会员积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Plus/ByMobile/")]
        public async Task<APIResponse> PlusByMobile([FromBody]PlusBonusByMobileParam param)
        {
            var result = new APIResponse();
            if (string.IsNullOrWhiteSpace(param.Mobile) || string.IsNullOrWhiteSpace(param.TransID) || param.Score < 1 || !System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.ScoreEvent))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }
            return await userService.OperationScoreByMobile(appID: BasicInfo.AppID,transID: param.TransID,mobile: param.Mobile,cardNO:"",mallID: BasicInfo.MallID, 
               score: Math.Abs(param.Score),aPIName: "Plus/ByMobile/", scoreEvent: param.ScoreEvent,type: ScoreOperationType.Plus,reason: param.Reason);
        }
        #endregion

        #region 根据手机号扣减会员积分
        /// <summary>
        /// 根据手机号扣减会员积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Subtract/ByMobile/")]
        public async Task<APIResponse> SubtractByMobile([FromBody]SubtractBonusByMobileParam param)
        {
            var result = new APIResponse();
            if (string.IsNullOrWhiteSpace(param.Mobile) || string.IsNullOrWhiteSpace(param.TransID) || param.Score < 1 || !System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.ScoreEvent))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            return await userService.OperationScoreByMobile(appID: BasicInfo.AppID, transID: param.TransID, mobile: param.Mobile, cardNO: "", mallID: BasicInfo.MallID,
               score: -Math.Abs(param.Score), aPIName: "Subtract/ByMobile/", scoreEvent: param.ScoreEvent, type: ScoreOperationType.Subtract, reason: param.Reason);
        }
        #endregion

        #region 根据手机号回滚会员积分
        /// <summary>
        /// 根据手机号回滚会员积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Revoke/ByMobile/")]
        public async Task<APIResponse> RevokeByMobile([FromBody] RevokeBonusByMobileParam param)
        {
            var result = new APIResponse();
            if (string.IsNullOrWhiteSpace(param.Mobile) || string.IsNullOrWhiteSpace(param.TransID) || string.IsNullOrWhiteSpace(param.ReturnTransID)
                || param.Score == 0 || !System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.ScoreEvent))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            return await userService.RevokeScoreByMobileOrCardNo(appID: BasicInfo.AppID, transID: param.TransID,returnTransID:param.ReturnTransID, mobile: param.Mobile, cardNO: "", mallID: BasicInfo.MallID,
               score: param.Score, scoreEvent: param.ScoreEvent,reason: param.Reason,other:param.Other);
        }
        #endregion

        #region 根据会员卡号增加会员积分
        /// <summary>
        /// 根据手机号增加会员积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Plus/ByCardNo/")]
        public async Task<APIResponse> PlusByCardNo([FromBody]PlusBonusByCardNoParam param)
        {
            var result = new APIResponse();
            if (string.IsNullOrWhiteSpace(param.CardNo) || string.IsNullOrWhiteSpace(param.TransID) || param.Score < 1 || !System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.ScoreEvent))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }
            return await userService.OperationScoreByMobile(appID: BasicInfo.AppID, transID: param.TransID, mobile: "", cardNO: param.CardNo, mallID: BasicInfo.MallID,
               score: Math.Abs(param.Score), aPIName: "Plus/ByCardNo/", scoreEvent: param.ScoreEvent, type: ScoreOperationType.Plus, reason: param.Reason);
        }
        #endregion

        #region 根据会员卡号扣减会员积分
        /// <summary>
        /// 根据手机号扣减会员积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Subtract/ByCardNo/")]
        public async Task<APIResponse> SubtractByCardNo([FromBody]SubtractBonusByCardNoParam param)
        {
            var result = new APIResponse();
            if (string.IsNullOrWhiteSpace(param.CardNo) || string.IsNullOrWhiteSpace(param.TransID) || param.Score <1 || !System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.ScoreEvent))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            return await userService.OperationScoreByMobile(appID: BasicInfo.AppID, transID: param.TransID, mobile:"", cardNO: param.CardNo, mallID: BasicInfo.MallID,
               score: -Math.Abs(param.Score), aPIName: "Subtract/ByCardNo/", scoreEvent: param.ScoreEvent, type: ScoreOperationType.Subtract, reason: param.Reason);
        }
        #endregion

        #region 根据会员卡号回滚会员积分
        /// <summary>
        /// 根据会员卡号回滚会员积分
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Revoke/ByCardNo/")]
        public async Task<APIResponse> RevokeByCardNo([FromBody] RevokeBonusByCardNoParam param)
        {
            var result = new APIResponse();
            if (string.IsNullOrWhiteSpace(param.CardNo) || string.IsNullOrWhiteSpace(param.TransID) || string.IsNullOrWhiteSpace(param.ReturnTransID)
                || param.Score == 0 || !System.Enum.IsDefined(typeof(Mc.OpenPlatform.Enum.ScoreEvent), param.ScoreEvent))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            return await userService.RevokeScoreByMobileOrCardNo(appID: BasicInfo.AppID, transID: param.TransID, returnTransID: param.ReturnTransID, "", cardNO: param.CardNo, mallID: BasicInfo.MallID,
               score: param.Score, scoreEvent: param.ScoreEvent, reason: param.Reason, other: param.Other);
        }
        #endregion

    }
}
