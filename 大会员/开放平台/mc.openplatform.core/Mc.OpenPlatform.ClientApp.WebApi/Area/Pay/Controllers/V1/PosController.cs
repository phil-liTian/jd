using Mc.Mall.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Entity;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Param;
using Mc.OpenPlatform.ClientApp.Service.Pay;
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
    
    [Route("Pay/Pos/v1")]
    public class PosController:BaseController
    {
        #region 初始化

        /// <summary>
        /// 商家服务
        /// </summary>
        private static ShopService shopService = new ShopService();

        #endregion


        #region 1.创建订单【OrderAdd】
        /// <summary>
        /// 创建订单
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/Add")]
        public async Task<APIResponse<PosOrderModel>> OrderAdd([FromBody]PosOrderParam param)
        {
            var result = new APIResponse<PosOrderModel>();
            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }
            if (!string.IsNullOrEmpty(param.DevShopID))
            {
                var Valid = await ShopValidate<PosOrderModel>(param.DevShopID);
                if (Valid.Code != 1)
                {
                    result.Code = Valid.Code;
                    result.Message = Valid.Message;
                    return result;
                }
            }
            var BasicInfo = GetBasicInfo();
            param.MallID = BasicInfo.MallID;

            return await PosService.Instance.OrderAdd(param);
        }
        #endregion

        #region 2.订单同步【OrderSync】
        /// <summary>
        /// 订单同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/Sync")]
        public async Task<APIResponse> OrderSync([FromBody]SyncOrderParam param)
        {
            var result = new APIResponse();
            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }
            return await PosService.Instance.OrderSync(param);
        }

        #endregion

        #region 3.订单支付结果通知【OrderInform】
        /// <summary>
        /// 订单支付结果通知
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/Inform")]
        public async Task<APIResponse> OrderInform([FromBody]OrderInformParam param)
        {
            var result = new APIResponse();
            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }
            return await PosService.Instance.OrderInform(param);
        }
        #endregion

        #region 4.订单查询【OrderRecords】
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/Records")]
        public async Task<APIResponse<OrderInfoResponseModel>> OrderRecords([FromBody]OrderRecordsParam param)
        {
            var result = new APIResponse<OrderInfoResponseModel>();
            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }
            if (!string.IsNullOrEmpty(param.DevShopID))
            {
                 var Valid = await ShopValidate<PosOrderModel>(param.DevShopID);
                if (Valid.Code != 1)
                {
                    result.Code = Valid.Code;
                    result.Message = Valid.Message;
                    return result;
                }

               
            }
              
            return await PosService.Instance.OrderRecords(param);
        }
        #endregion

        #region 5.退款单创建【RefundAdd】
        /// <summary>
        /// 退款单创建
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Refund/Add")]
        public async Task<APIResponse<RefundModel>> RefundAdd([FromBody]RefundParam param)
        {
            var result = new APIResponse<RefundModel>();
            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }
            if (!string.IsNullOrEmpty(param.DevShopID))
            {
                var Valid = await ShopValidate<PosOrderModel>(param.DevShopID);
                if (Valid.Code != 1)
                {
                    result.Code = Valid.Code;
                    result.Message = Valid.Message;
                    return result;
                }
            }
            param.MallID= GetBasicInfo().MallID;

            return await PosService.Instance.RefundAdd(param);
        }
        #endregion

        #region 6.退款单退款结果通知【RefundInform】
        /// <summary>
        /// 退款单退款结果通知
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Refund/Inform")]
        public async Task<APIResponse> RefundInform([FromBody]RefundResultParam param)
        {
            var result = new APIResponse();
            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }
            return await PosService.Instance.RefundInform(param);
        }
        #endregion

        #region 7.退款单查询【RefundRecords】
        /// <summary>
        /// 退款单查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Refund/Records")]
        public async Task<APIResponse<RefundInfoResponseModel>> RefundRecords([FromBody]RefundQueryParam param)
        {
            var result = new APIResponse<RefundInfoResponseModel>();
            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }
            if (!string.IsNullOrEmpty(param.DevShopID))
            {
                var Valid = await ShopValidate<PosOrderModel>(param.DevShopID);
                if (Valid.Code != 1)
                {
                    result.Code = Valid.Code;
                    result.Message = Valid.Message;
                    return result;
                }
            }
              
            return await PosService.Instance.RefundRecords(param);
        }
        #endregion


        #region 8.订单取消

        /// <summary>
        /// 同步订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/Cancel")]
        public async Task<APIResponse> OrderCancel([FromBody]OrderCancelParam param)
        {
            var result = new APIResponse();
            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }
            return await PosService.Instance.OrderCancel(param); 
        }



        #endregion

        /// <summary>
        /// 参数校验
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="DevShopID"></param>
        /// <returns></returns>
        private async Task<APIResponse<T>> ShopValidate<T>(string DevShopID)
        {
            var BasicInfo = GetBasicInfo();
            var result = new APIResponse<T>();
            if (BasicInfo == null)
            {
                ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
            }

            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<T>(ClientCode.ParamsError);
            }
            if (string.IsNullOrEmpty(DevShopID))
            {
                return ResponseBuilder.Create<T>(ClientCode.ParamsError);
            }
            var shopId = await shopService.GetShopID(BasicInfo.MallID, null, "", DevShopID, BasicInfo.DevID);
            if (shopId <=0)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：未找到相关商家";
                return result;
            }
            return ResponseBuilder.Create<T>(ClientCode.Success);
        }

    }

}
