using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.ContractModel.Service.V1.Privilege;
using Mc.MemberPro.ContractModel.Service.V1.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Client
{
    /// <summary>
    /// 付费会员接口客户端 - 同步
    /// </summary>
    public partial class APIClient
    {
        #region 冻结/解冻 指定的一个付费会员【同步】
        /// <summary>
        /// 冻结/解冻 指定的一个付费会员【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel Freeze(FreezeRequest request)
        {
            return _client.Post<FreezeRequest, ResponseModel>(APIUrl.MemberPlusFreezeUrl, request);
        }
        #endregion

        #region 生效 指定的一个付费会员【同步】
        /// <summary>
        /// 生效 指定的一个付费会员【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel TakeEffect(MemberPlusTakeEffectRequest request)
        {
            return _client.Post<MemberPlusTakeEffectRequest, ResponseModel>(APIUrl.MemberPlusTakeEffectUrl, request);
        }
        #endregion

        #region 获取某个用户的付费会员信息/获取指定用户是否为付费会员【同步】
        /// <summary>
        /// 获取某个用户的付费会员信息/获取指定用户是否为付费会员【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetInfoByUIDModel> GetInfoByUID(GetInfoByUIDRequest request)
        {
            return _client.Post<GetInfoByUIDRequest, ResponseModel<GetInfoByUIDModel>>(APIUrl.MemberPlusGetInfoByUIDUrl, request);
        }
        #endregion

        #region 权益发放记录上传【同步】
        /// <summary>
        /// 权益发放记录上传【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel PrivilegeRecordUploadData(UploadDataRequest request)
        {
            return _client.Post<UploadDataRequest, ResponseModel>(APIUrl.PrivilegeRecordUploadDataUrl, request);
        }
        #endregion

        #region 身份认证
        /// <summary>
        /// 身份认证
        /// </summary>
        public ResponseModel<CheckIdCardAuthenticationModel> CheckIdCardAuthentication(CheckIdCardAuthenticationRequest request)
        {
            return _client.Post<CheckIdCardAuthenticationRequest, ResponseModel<CheckIdCardAuthenticationModel>>(APIUrl.IdCardCheckAuthenticationUrl, request);
        }
        #endregion

        #region 获取指定商场的付费会员相关配置信息【同步】
        /// <summary>
        /// 获取指定商场的付费会员相关配置信息【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetConfigByMallIDModel> GetConfigByMallID(GetConfigByMallIDRequest request)
        {
            return _client.Post<GetConfigByMallIDRequest, ResponseModel<GetConfigByMallIDModel>>(APIUrl.MemberPlusGetConfigByMallIDUrl, request);
        }
        #endregion

        #region 批量删除待支付订单请求【同步】

        /// <summary>
        /// 批量删除待支付订单请求【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel BulkCloseExpiredOrders(BCExpiredOrdersRequest request)
        {
            return _client.Post<BCExpiredOrdersRequest, ResponseModel>(APIUrl.BulkCloseExpiredOrdersUrl, request);
        }

        #endregion

        #region 兑换码，支付金额为0的订单完成【同步】

        /// <summary>
        /// 兑换码，支付金额为0的订单完成【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel Released(ReleasedRequest request)
        {
            return _client.Post<ReleasedRequest, ResponseModel>(APIUrl.ReleasedUrl, request);
        }

        #endregion
    }
}
