using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using Mc.Custom.ClientApp.Service.ContractModel.OuterAPI;
using Mc.Custom.ClientApp.Service.ContractModel.TechTrans;
using Mc.Custom.ClientApp.Service.ContractModel.XC;
using Mc.Custom.ClientApp.Service.TechTrans;
using Mc.Custom.Entity.MallcooOpenPlatform.ContractModel;
using Mc.Custom.Entity.MallcooOpenPlatform.User;
using Mc.Custom.WeiXin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 对外接口
    /// </summary>
    public class OuterAPIController : BaseApiController
    {
        Lazy<TechTransParkCouponService> TechTransParkCouponService = new Lazy<TechTransParkCouponService>();
        /// <summary>
        /// 根据手机号码开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<OuterAPIYTGetMallcardResponse> YTGetMallcard(OuterAPIYTGetMallcardRequest request)
        {
            var result = new OuterAPIYTGetMallcardResponse();
            var mallcardRequest = new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID
            };
            if (request.data == null)
            {
                result.Data.code = "300";
                result.Data.message = "参数错误";
                return result;
            }
            if (string.IsNullOrEmpty(request.data.cardno))
            {
                result.Data.code = "300";
                result.Data.message = "参数错误";
                return result;
            }
            switch (request.data.type)
            {
                case "1":
                    mallcardRequest.CardNO = request.data.cardno;
                    break;
                case "2":
                    mallcardRequest.Mobile = request.data.cardno;
                    break;
                default:
                    result.Data.code = "300";
                    result.Data.message = "参数错误";
                    return result;
            }
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallcardRequest);
            if (mallcardRes.Code == 1)
            {
                result.Data.status = true;
                result.Data.code = "200";
                result.Data.data = new OuterAPIYTGetMallcardResponseDataModel()
                {
                    cardno = mallcardRes.Data.CardNo,
                    memo = mallcardRes.Data.Mobile,
                    score = mallcardRes.Data.Bonus.ToString(),
                    usetag = "1",
                };
                //获取付费会员状态
                var memberProRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
                {
                    MallID = request.MallID,
                    UserID = mallcardRes.Data.UID,
                });
                if (memberProRes.Code == 1 && memberProRes.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    result.Data.data.usetag = "3";
                }
            }
            else
            {
                result.Data.code = "300";
                result.Data.message = "未找到相关会员信息";
            }


            return result;
        }

        #region 朝阳大悦城
        /// <summary>
        /// 朝阳大悦城-发送定制积分变动模板消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> CYDYCSendBonusChangeWeChatTemplateMessage(Service.ContractModel.CYDYC.SendBonusChangeWeChatTemplateMessageRequest request)
        {
            return await new CYDYCService().SendBonusChangeWeChatTemplateMessage(request);
        }
        #endregion

        #region 恒隆 handsfree 
        /// <summary>
        /// 恒隆 handsfree 回执消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> HLHandsFreeSecretReport(OuterAPISecretReport request)
        {
            return await new HLService().HandsFreeSecretReport(request);
        }
        #endregion


        #region 科传停车券核销
        /// <summary>
        /// 科传停车券核销-订单查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<TechTransParkCouponData>> TechTransParkCouponUseOrderQuery(TechTransParkCouponOrderQueryRequest request)
        {
            return await TechTransParkCouponService.Value.QueryParkCouponUseOrder(request);
        }
        /// <summary>
        /// 科传停车券核销-订单保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> TechTransParkCouponUseOrderSave(TechTransParkCouponOrderSaveRequest request)
        {
            await TechTransParkCouponService.Value.SaveParkCouponUseOrder(request);
            return new ResponseModel() { Code = 1 };
        }
        /// <summary>
        /// 科传停车券核销-订单删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> TechTransParkCouponUseOrderRemove(TechTransParkCouponOrderQueryRequest request)
        {
            await TechTransParkCouponService.Value.RemoveParkCouponUseOrder(request);
            return new ResponseModel() { Code = 1 };
        }
        #endregion

        #region 港汇 恒隆 地锁状态通知
        /// <summary>
        /// 港汇 恒隆 地锁状态通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> FloorLockStatusNotification(HengLongFloorLockRequest request)
        {
            return await new HLService().FloorLockStatusNotification(request);
        }

        #endregion


        #region 聚龙湾 车辆预出场通知
        /// <summary>
        /// 聚龙湾 车辆预出场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> JuLongWanPlateCaptureNotification(PreExitNotifyRequest request)
        {
            return await new JuLongWanService().JuLongWanPlateCaptureNotification(request);
        }

        #endregion



    }
}
