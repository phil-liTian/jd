using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Param;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Return;
using Mc.OpenPlatform.ClientApp.Service.Shop;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Return.Controllers.V1
{
    /// <summary>
    /// 退货
    /// </summary>
    [Route("Return/v1")]
    public class ReturnController:BaseController
    {
        private ReturnService returnService = new ReturnService();
        private ShopService shopService = new ShopService();
        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();


        #region 消费记录查询

        /// <summary>
        /// 获取某用户某商户下的消费记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/Records/ByMobile")]
        public async Task<APIResponse<ConsumeRecordResponseModel>> ConsumeRecordsByMobile([FromBody] ConsumeRecordsParam param)
        {
            if (string.IsNullOrWhiteSpace(param.Mobile))
                return ResponseBuilder.Create<ConsumeRecordResponseModel>(ClientCode.ParamsError);

            if (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create<ConsumeRecordResponseModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ConsumeRecordResponseModel>(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
            if (sid == 0)
                return ResponseBuilder.Create<ConsumeRecordResponseModel>(ClientCode.ParamsError);

            var result = await returnService.GetConsumeRecords(basicInfo, sid, param);

            return result;
        }


        /// <summary>
        /// 获取某商户下的消费记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/Records/ByShop")]
        public async Task<APIResponse<ConsumeRecordResponseModel>> ConsumeRecordsByShop([FromBody] ConsumeRecordsParam param)
        {
            if (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create<ConsumeRecordResponseModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ConsumeRecordResponseModel>(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
            if (sid == 0)
                return ResponseBuilder.Create<ConsumeRecordResponseModel>(ClientCode.ParamsError);

            var result = await returnService.GetConsumeRecords(basicInfo, sid, param,type:2);

            return result;
        }

        /// <summary>
        /// 通过OpenUserID查询消费记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/Records/ByOpenUserID")]
        public async Task<APIResponse<ConsumeRecordsByOpenUserIDResponseModel>> ConsumeRecordsByOpenUserID([FromBody] ConsumeRecordsByOpenUserIDParam param)
        {
            if (string.IsNullOrWhiteSpace(param.OpenUserID))
                return ResponseBuilder.Create<ConsumeRecordsByOpenUserIDResponseModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ConsumeRecordsByOpenUserIDResponseModel>(ClientCode.BasicInfoIsNull);
            //查询用户是否存在
            var ou = await oauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            if (ou == null)
            {
                return ResponseBuilder.Create<ConsumeRecordsByOpenUserIDResponseModel>(ClientCode.UserIsNull);
            }

            var result = await returnService.GetConsumeRecordsByOpenUserID(basicInfo, ou.UserID, param);

            return result;
        }

        #endregion


        #region 执行退货

        /// <summary>
        /// 退货检查（查询消费数据是否参与消费积分或满赠）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/Check")]
        public async Task<APIResponse<ConsumeOrderCheckModel>> ConsumeCheck([FromBody] ConsumeOrderCheckParam param)
        {
            var result = new APIResponse<ConsumeOrderCheckModel>();

            if (param.Amount<=0)//string.IsNullOrWhiteSpace(param.TransID) || 
                return ResponseBuilder.Create<ConsumeOrderCheckModel>(ClientCode.ParamsError);

            if (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create<ConsumeOrderCheckModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ConsumeOrderCheckModel>(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：未找到相关商家";
                return result;
            }

            result = await returnService.ConsumeCheck(basicInfo, sid, param);

            return result;
        }

        /// <summary>
        /// 执行退货（1：成功 2：失败 3：需补差价，无法退积分  4：参与满赠，无法退积分）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Execute")]
        public async Task<APIResponse<ConsumeOrderExecuteModel>> Execute([FromBody] ConsumeOrderExecuteParam param)
        {
            var result = new APIResponse<ConsumeOrderExecuteModel>();

            if (param.Amount < 0)//string.IsNullOrWhiteSpace(param.TransID) || 
                return ResponseBuilder.Create<ConsumeOrderExecuteModel>(ClientCode.ParamsError);

            if (string.IsNullOrWhiteSpace(param.ReturnTradeID) || param.ReturnAmount < 0)
                return ResponseBuilder.Create<ConsumeOrderExecuteModel>(ClientCode.ParamsError);

            if (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create<ConsumeOrderExecuteModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ConsumeOrderExecuteModel>(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：未找到相关商家";
                return result;
            }

            result = await returnService.Execute(basicInfo, sid, param);

            return result;
        }


        /// <summary>
        /// 退货退积分预计算接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("PreCalculate")]
        public async Task<APIResponse<ConsumeOrderExecuteModel>> PreCalculate([FromBody] ConsumeOrderExecuteParam param)
        {
            var result = new APIResponse<ConsumeOrderExecuteModel>();

            if (param.Amount < 0)
                return ResponseBuilder.Create<ConsumeOrderExecuteModel>(ClientCode.ParamsError);

            if (string.IsNullOrWhiteSpace(param.ReturnTradeID) || param.ReturnAmount < 0)
                return ResponseBuilder.Create<ConsumeOrderExecuteModel>(ClientCode.ParamsError);

            if (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create<ConsumeOrderExecuteModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ConsumeOrderExecuteModel>(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：未找到相关商家";
                return result;
            }

            result = await returnService.PreCalculate(basicInfo, sid, param);

            return result;
        }

        #endregion

        #region 查询消费是否参与IMS满赠
        /// <summary>
        /// 查询消费是否参与IMS满赠
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Consume/CheckIMS")]
        public async Task<APIResponse<ConsumeCheckIMSResponseModel>> ConsumeCheckIMS([FromBody] ConsumeCheckIMSParam param)
        {
            var result = new APIResponse<ConsumeCheckIMSResponseModel>();

            if (param.Amount <= 0)//string.IsNullOrWhiteSpace(param.TransID) || 
                return ResponseBuilder.Create<ConsumeCheckIMSResponseModel>(ClientCode.ParamsError);

            if (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create<ConsumeCheckIMSResponseModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ConsumeCheckIMSResponseModel>(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：未找到相关商家";
                return result;
            }

            result = await returnService.ConsumeCheckIMS(basicInfo, sid, param);

            return result;
        }

        #endregion

        #region 暂时不做

        /// <summary>
        /// 退消费积分
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Score/Execute")]
        public APIResponse ScoreExecute()
        {
            return null;
        }

        /// <summary>
        /// 退消费积分-查询订单记录详情,积分及退货记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Score/Order/Detail")]
        public APIResponse<ConsumeOrderCheckParam> ScoreOrderDetail()
        {
            return null;
        }

        /// <summary>
        /// 退消费积分-补消费积分差价流程
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Score/Execute/DifferentPrice")]
        public APIResponse ScoreExecuteDifferentPrice()
        {
            return null;
        }

        /// <summary>
        ///退消费积分-取消退消费积分
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Score/Cancel")]
        public APIResponse ScoreCancel()
        {
            return null;
        }

        #endregion


    }

}
