using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HT;
using Mc.PayCenter.Protocol;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{

    public class HTController : BaseApiController
    {
        private HTService _hTService => new HTService();
        /// <summary>
        ///  获取储值账户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<SvcAccountModel>> GetSvcAccount(CommonRequest request)
        {
            request.UID = UID;
            return await HTService.GetSvcAccount(request);
        }


        /// <summary>
        ///  绑定储值卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> BindSvcCard(BindSvcCardRequest request)
        {
            return await HTService.BindSvcCard(request, UID);
        }

        /// <summary>
        ///  储值卡账户及二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<SvcAccountQCModel>> SvcAccountQC(SvcQrCodeRequest request)
        {
            return await HTService.SvcAccountQC(request, UID);
        }

        /// <summary>
        ///  储值卡二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<SvcQrCodeModel>> SvcQrCode(SvcQrCodeRequest request)
        {
            return await HTService.SvcQrCode(request, UID);
        }

        /// <summary>
        ///  积分流水
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<BonusRecordModel>>> BonusList(BonusListRequest request)
        {
            return await HTService.BonusList(request, UID);
        }

        /// <summary>
        /// 充值
        /// </summary>
        /// <param name="recharge"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<RechargeModel>> Recharge(RechargeRequest recharge)
        {
            return await _hTService.Recharge(recharge, UID);
        }

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayDepositOrderNotifyByPayCenter(AppPayNotify notify)
        {
            if (notify == null)
            {
                return new Raven.Rpc.IContractModel.ResponseModel<int>
                {
                    Code = 1,
                    Message = "参数异常"
                };
            }
            return await _hTService.AppPayNotifyCallback(notify);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="payOrderDetail"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<PayOrderDetailModel>> GetPayOrderDetail(PayOrderDetailRequest payOrderDetail)
        {
            if (payOrderDetail == null)
            {
                return new ResponseModel<PayOrderDetailModel>
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            return await _hTService.GetPayOrderDetail(payOrderDetail, UID);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<RechargeListModel>>> GetRechargeList(RechargeListRequest rechargeList)
        {
            rechargeList.Uid = UID;
            return await _hTService.GetRechargeList(rechargeList);
        }
    }
}
