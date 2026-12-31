using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;
using Mc.CardVoucher.ContractModel.DTO.API.ShopAssociationRelation;
using Mc.CardVoucher.ContractModel.DTO.Lapp;
using Mc.CardVoucher.Enum;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.CardVoucher.Service.Client
{
    #region 卡券接口客户端

    /// <summary>
    /// 卡券接口客户端
    /// </summary>
    public partial class APIClient
    {
        #region 测试

        /// <summary>
        /// 测试
        /// </summary>
        /// <returns></returns>
        public async Task<string> test()
        {
            return await _client.PostAsync<string>(APIUrl.Test, new Dictionary<string, string>());
        }

        #endregion

        #region 校验VCode

        /// <summary>
        /// 校验VCode
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response<CheckVCodeModel>> CheckVCode(CheckVCodeParam param)
        {
            return _client.PostAsync<object, Response<CheckVCodeModel>>(APIUrl.CheckVCode, param);
        }

        #endregion

        #region 校验VCode【同步】

        /// <summary>
        /// 校验VCode【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response<CheckVCodeModel> CheckVCodeSync(CheckVCodeParam param)
        {
            return _client.Post<object, Response<CheckVCodeModel>>(APIUrl.CheckVCode, param);
        }

        #endregion

        #region 券核销

        /// <summary>
        /// 券核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> Verification(VerificationParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.Verification, param);
        }

        #endregion

        #region 券核销【同步】

        /// <summary>
        /// 券核销【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response VerificationSync(VerificationParam param)
        {
            return _client.Post<object, Response>(APIUrl.Verification, param);
        }

        #endregion

        #region 修改微信审核状态

        /// <summary>
        /// 修改微信审核状态
        /// </summary>
        /// <param name="wxCardID">微信CardID</param>
        /// <param name="wxCheckState">审核状态</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<Response> UpdateWXCheckState(string wxCardID, CheckState wxCheckState, long mallID)
        {
            var param = new UpdateWXCheckStateParam();
            param.wxCardID = wxCardID;
            param.wxCheckState = wxCheckState;
            param.mallID = mallID;
            return _client.PostAsync<object, Response>(APIUrl.UpdateWXCheckState, param);
        }

        #endregion

        #region 修改微信审核状态

        /// <summary>
        /// 修改微信审核状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response> UpdateWXCheckState(UpdateWXCheckStateParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.UpdateWXCheckState, param);
        }

        #endregion

        #region 修改微信审核状态【同步】

        /// <summary>
        /// 修改微信审核状态【同步】
        /// </summary>
        /// <param name="wxCardID">微信CardID</param>
        /// <param name="wxCheckState">审核状态</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Response UpdateWXCheckStateSync(string wxCardID, CheckState wxCheckState, long mallID)
        {
            var param = new UpdateWXCheckStateParam();
            param.wxCardID = wxCardID;
            param.wxCheckState = wxCheckState;
            param.mallID = mallID;
            return _client.Post<object, Response>(APIUrl.UpdateWXCheckState, param);
        }

        #endregion

        #region 修改微信审核状态【同步】

        /// <summary>
        /// 修改微信审核状态【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response UpdateWXCheckStateSync(UpdateWXCheckStateParam param)
        {
            return _client.Post<object, Response>(APIUrl.UpdateWXCheckState, param);
        }

        #endregion

        #region 微信修改领取状态

        /// <summary>
        /// 微信修改领取状态
        /// </summary>
        /// <param name="vcode">VCode</param>
        /// <param name="wxCardID">微信card_id</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<Response> WXUpdateReceiveState(string vcode, string wxCardID, long mallID)
        {
            var param = new WXUpdateReceiveStateParam();
            param.vcode = vcode;
            param.wxCardID = wxCardID;
            param.mallID = mallID;
            return _client.PostAsync<object, Response>(APIUrl.WXUpdateReceiveState, param);
        }

        #endregion

        #region 微信修改领取状态【同步】

        /// <summary>
        /// 微信修改领取状态【同步】
        /// </summary>
        /// <param name="vcode">VCode</param>
        /// <param name="wxCardID">微信card_id</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Response WXUpdateReceiveStateSync(string vcode, string wxCardID, long mallID)
        {
            var param = new WXUpdateReceiveStateParam();
            param.vcode = vcode;
            param.wxCardID = wxCardID;
            param.mallID = mallID;
            return _client.Post<object, Response>(APIUrl.WXUpdateReceiveState, param);
        }

        #endregion

        #region 微信修改领取状态

        /// <summary>
        /// 微信修改领取状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response> WXUpdateReceiveState(WXUpdateReceiveStateParam param)
        {
             return _client.PostAsync<object, Response>(APIUrl.WXUpdateReceiveState, param);
        }

        #endregion

        #region 微信修改领取状态【同步】

        /// <summary>
        /// 微信修改领取状态【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response WXUpdateReceiveStateSync(WXUpdateReceiveStateParam param)
        {
            return _client.Post<object, Response>(APIUrl.WXUpdateReceiveState, param);
        }

        #endregion

        #region 修改领取状态

        /// <summary>
        /// 修改领取状态
        /// </summary>
        /// <param name="vcode">VCode</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> UpdateReceiveState(string vcode, long cvrID, long mallID)
        {
            var param = new UpdateReceiveStateParam();
            param.vcode = vcode;
            param.cvrID = cvrID;
            param.mallID = mallID;
            return _client.PostAsync<object, Response>(APIUrl.UpdateReceiveState, param);
        }

        #endregion

        #region 修改领取状态【同步】

        /// <summary>
        /// 修改领取状态【同步】
        /// </summary>
        /// <param name="vcode">VCode</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response UpdateReceiveStateSync(string vcode, long cvrID, long mallID)
        {
            var param = new UpdateReceiveStateParam();
            param.vcode = vcode;
            param.cvrID = cvrID;
            param.mallID = mallID;
            return _client.Post<object, Response>(APIUrl.UpdateReceiveState, param);
        }

        #endregion

        #region 修改领取状态

        /// <summary>
        /// 修改领取状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> UpdateReceiveState(UpdateReceiveStateParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.UpdateReceiveState, param);
        }

        #endregion

        #region 修改领取状态【同步】

        /// <summary>
        /// 修改领取状态【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response UpdateReceiveStateSync(UpdateReceiveStateParam param)
        {
            return _client.Post<object, Response>(APIUrl.UpdateReceiveState, param);
        }

        #endregion

        #region 微信删除券

        /// <summary>
        /// 微信删除券
        /// </summary>
        /// <param name="vcode">VCode</param>
        /// <param name="wxCardID">微信card_id</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<Response> WXDeleteCoupon(string vcode, string wxCardID, long mallID)
        {
            var param = new WXDeleteCouponParam();
            param.vcode = vcode;
            param.wxCardID = wxCardID;
            param.mallID = mallID;
            return _client.PostAsync<object, Response>(APIUrl.WXDeleteCoupon, param);
        }

        #endregion

        #region 微信删除券【同步】

        /// <summary>
        /// 微信删除券【同步】
        /// </summary>
        /// <param name="vcode">VCode</param>
        /// <param name="wxCardID">微信card_id</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Response WXDeleteCouponSync(string vcode, string wxCardID, long mallID)
        {
            var param = new WXDeleteCouponParam();
            param.vcode = vcode;
            param.wxCardID = wxCardID;
            param.mallID = mallID;
            return _client.Post<object, Response>(APIUrl.WXDeleteCoupon, param);
        }

        #endregion

        #region 微信删除券

        /// <summary>
        /// 微信删除券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response> WXDeleteCoupon(WXDeleteCouponParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.WXDeleteCoupon, param);
        }

        #endregion

        #region 微信删除券【同步】

        /// <summary>
        /// 微信删除券【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response WXDeleteCouponSync(WXDeleteCouponParam param)
        {
            return _client.Post<object, Response>(APIUrl.WXDeleteCoupon, param);
        }

        #endregion

        #region 操作卡券系统配置

        /// <summary>
        /// 操作卡券系统配置
        /// </summary>
        /// <param name="isVerifyPhone">是否需要校验使用者手机</param>
        /// <param name="isWXAPN">是否强制关注微信公众号</param>
        /// <param name="isWXCoupon">是否启用微信券体系</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="typeList">启用的券类型集合</param>
        /// <returns></returns>
        public Task<Response> OperatingCouponConfig(bool isVerifyPhone, bool isWXAPN, bool isWXCoupon, long mallID,  List<int> typeList)
        {
            var param = new OperatingCouponConfigParam();
            param.isVerifyPhone = isVerifyPhone;
            param.isWXAPN = isWXAPN;
            param.isWXCoupon = isWXCoupon;
            param.mallID = mallID;
            param.typeList = typeList;           
            return _client.PostAsync<object, Response>(APIUrl.OperatingCouponConfig,param);
        }

        #endregion

        #region 操作卡券系统配置【同步】

        /// <summary>
        /// 操作卡券系统配置【同步】
        /// </summary>
        /// <param name="isVerifyPhone">是否需要校验使用者手机</param>
        /// <param name="isWXAPN">是否强制关注微信公众号</param>
        /// <param name="isWXCoupon">是否启用微信券体系</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="typeList">启用的券类型集合</param>
        /// <returns></returns>
        public Response OperatingCouponConfigSync(bool isVerifyPhone, bool isWXAPN, bool isWXCoupon, long mallID,  List<int> typeList)
        {
            var param = new OperatingCouponConfigParam();
            param.isVerifyPhone = isVerifyPhone;
            param.isWXAPN = isWXAPN;
            param.isWXCoupon = isWXCoupon;
            param.mallID = mallID;
            param.typeList = typeList;
            return _client.Post<object, Response>(APIUrl.OperatingCouponConfig, param);
        }

        #endregion

        #region 操作卡券系统配置

        /// <summary>
        /// 操作卡券系统配置
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response> OperatingCouponConfig(OperatingCouponConfigParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.OperatingCouponConfig, param);
        }

        #endregion

        #region 操作卡券系统配置【同步】

        /// <summary>
        /// 操作卡券系统配置【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response OperatingCouponConfigSync(OperatingCouponConfigParam param)
        {
            return _client.Post<object, Response>(APIUrl.OperatingCouponConfig, param);
        }

        #endregion

        #region 获取商场关于卡券系统的配置信息

        /// <summary>
        /// 获取商场关于卡券系统的配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<Response<CouponConfigModel>> GetCouponConfig(long mallID)
        {
            var param = new GetCouponConfigParam();
            param.mallID = mallID;
            return _client.PostAsync<object, Response<CouponConfigModel>>(APIUrl.GetCouponConfig, param);
        }

        #endregion

        #region 获取商场关于卡券系统的配置信息【同步】

        /// <summary>
        /// 获取商场关于卡券系统的配置信息【同步】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Response<CouponConfigModel> GetCouponConfigSync(long mallID)
        {
            var param = new GetCouponConfigParam();
            param.mallID = mallID;
            return _client.Post<object, Response<CouponConfigModel>>(APIUrl.GetCouponConfig, param);
        }

        #endregion

        #region 获取商场关于卡券系统的配置信息

        /// <summary>
        /// 获取商场关于卡券系统的配置信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<CouponConfigModel>> GetCouponConfig(GetCouponConfigParam param)
        {
            return _client.PostAsync<object, Response<CouponConfigModel>>(APIUrl.GetCouponConfig, param);
        }

        #endregion

        #region 获取商场关于卡券系统的配置信息【同步】

        /// <summary>
        /// 获取商场关于卡券系统的配置信息【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<CouponConfigModel> GetCouponConfigSync(GetCouponConfigParam param)
        {
            return _client.Post<object, Response<CouponConfigModel>>(APIUrl.GetCouponConfig, param);
        }

        #endregion

        #region 猫管家已核销列表查询

        /// <summary>
        /// 猫管家已核销列表查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<Tuple<List<ContractModel.CouponInfoModel>, long>>> GetVerifyList(GetVerifyListParam param)
        {
            return _client.PostAsync<object, Response<Tuple<List<ContractModel.CouponInfoModel>, long>>>(APIUrl.GetVerifyList, param);
        }

        #endregion

        #region 猫管家已核销列表查询【同步】

        /// <summary>
        /// 猫管家已核销列表查询【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<Tuple<List<ContractModel.CouponInfoModel>, long>> GetVerifyListSync(GetVerifyListParam param)
        {
            return _client.Post<object, Response<Tuple<List<ContractModel.CouponInfoModel>, long>>>(APIUrl.GetVerifyList, param);
        }

        #endregion

        #region 获取用户在商场的核销统计数据

        /// <summary>
        /// 获取用户在商场的核销统计数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<VerifyStatisticsModels>> GetUserToMallVerifyStatistics(GetUserToMallVerifyStatisticsParam param)
        {
            return _client.PostAsync<object, Response<VerifyStatisticsModels>>(APIUrl.GetUserToMallVerifyStatistics, param);
        }

        #endregion

        #region 获取用户在商场的核销统计数据【同步】

        /// <summary>
        /// 获取用户在商场的核销统计数据【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<VerifyStatisticsModels> GetUserToMallVerifyStatisticsSync(GetUserToMallVerifyStatisticsParam param)
        {
            return _client.Post<object, Response<VerifyStatisticsModels>>(APIUrl.GetUserToMallVerifyStatistics, param);
        }

        #endregion

        #region 验证短信验证码正确性

        ///// <summary>
        ///// 验证短信验证码正确性
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="mobile">手机号码</param>
        ///// <param name="vcode">验证码</param>
        ///// <param name="smsType">验证码类型</param>
        ///// <returns></returns>
        //public Task<Response> CheckSMSCode(long mallID, string mobile, string vcode, SMSType smsType)
        //{
        //    Dictionary<string, string> urlParam = new Dictionary<string, string>();
        //    urlParam.Add("mallID", mallID.ToString());
        //    urlParam.Add("mobile", HttpUtility.UrlEncode(mobile, Encoding.UTF8));
        //    urlParam.Add("vcode", HttpUtility.UrlEncode(vcode, Encoding.UTF8));
        //    urlParam.Add("smsType", smsType.ToString());
        //    return _client.PostAsync<object, Response>(APIUrl.CheckSMSCode, null, urlParameters: urlParam);
        //}

        #endregion

        #region 验证短信验证码正确性【同步】

        ///// <summary>
        ///// 验证短信验证码正确性【同步】
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="mobile">手机号码</param>
        ///// <param name="vcode">验证码</param>
        ///// <param name="smsType">验证码类型</param>
        ///// <returns></returns>
        //public Response CheckSMSCodeSync(long mallID, string mobile, string vcode, SMSType smsType)
        //{
        //    Dictionary<string, string> urlParam = new Dictionary<string, string>();
        //    urlParam.Add("mallID", mallID.ToString());
        //    urlParam.Add("mobile", HttpUtility.UrlEncode(mobile, Encoding.UTF8));
        //    urlParam.Add("vcode", HttpUtility.UrlEncode(vcode, Encoding.UTF8));
        //    urlParam.Add("smsType", smsType.ToString());
        //    return _client.Post<object, Response>(APIUrl.CheckSMSCode, null, urlParameters: urlParam);
        //}

        #endregion

        #region 发送短信验证码

        ///// <summary>
        ///// 发送短信验证码
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="mobile">手机号码</param>
        ///// <param name="smsType">验证码类型</param>
        ///// <returns></returns>
        //public Task<Response> SendSMSCode(long mallID, string mobile, SMSType smsType)
        //{
        //    Dictionary<string, string> urlParam = new Dictionary<string, string>();
        //    urlParam.Add("mallID", mallID.ToString());
        //    urlParam.Add("mobile", HttpUtility.UrlEncode(mobile, Encoding.UTF8));
        //    urlParam.Add("smsType", smsType.ToString());
        //    return _client.PostAsync<object, Response>(APIUrl.SendSMSCode, null, urlParameters: urlParam);
        //}

        #endregion

        #region 发送短信验证码【同步】

        ///// <summary>
        ///// 发送短信验证码【同步】
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="mobile">手机号码</param>
        ///// <param name="smsType">验证码类型</param>
        ///// <returns></returns>
        //public Response SendSMSCodeSync(long mallID, string mobile, SMSType smsType)
        //{
        //    Dictionary<string, string> urlParam = new Dictionary<string, string>();
        //    urlParam.Add("mallID", mallID.ToString());
        //    urlParam.Add("mobile", HttpUtility.UrlEncode(mobile, Encoding.UTF8));
        //    urlParam.Add("smsType", smsType.ToString());
        //    return _client.Post<object, Response>(APIUrl.SendSMSCode, null, urlParameters: urlParam);
        //}

        #endregion

        #region 查询用户在商户的每日核销统计数据

        /// <summary>
        /// 查询用户在商户的每日核销统计数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<VerifyStatisticsModels>> GetDailyUserToShopVerifyStatistics(GetDailyUserToShopVerifyStatisticsParam param)
        {
            return _client.PostAsync<object, Response<VerifyStatisticsModels>>(APIUrl.GetDailyUserToShopVerifyStatistics, param);
        }

        #endregion

        #region 查询用户在商户的每日核销统计数据【同步】

        /// <summary>
        /// 查询用户在商户的每日核销统计数据【同步】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        public Response<VerifyStatisticsModels> GetDailyUserToShopVerifyStatisticsSync(GetDailyUserToShopVerifyStatisticsParam param)
        {
            return _client.Post<object, Response<VerifyStatisticsModels>>(APIUrl.GetDailyUserToShopVerifyStatistics, param);
        }

        #endregion

        #region 初始化投放[即将废弃]

        /// <summary>
        /// 初始化投放[即将废弃]
        /// </summary>
        /// <param name="picList"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public  Task<Response<Dictionary<long, Response<long>>>> InitPutIn(List<PutInCoupon> picList)
        {
            return _client.PostAsync<List<PutInCoupon>, Response<Dictionary<long, Response<long>>>>(APIUrl.InitPutIn, picList);
        }

        #endregion

        #region 初始化投放[即将废弃]【同步】

        /// <summary>
        /// 初始化投放[即将废弃]【同步】
        /// </summary>
        /// <param name="picList">投放集合</param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response<Dictionary<long, Response<long>>> InitPutInSync(List<PutInCoupon> picList)
        {
            return _client.Post<List<PutInCoupon>, Response<Dictionary<long, Response<long>>>>(APIUrl.InitPutIn, picList);
        }

        #endregion

        #region 初始化投放V2

        /// <summary>
        /// 初始化投放
        /// </summary>
        /// <param name="picList"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response<Dictionary<string, Response<string>>>> InitPutInV2(List<PutInCoupon> picList)
        {
            return _client.PostAsync<List<PutInCoupon>, Response<Dictionary<string, Response<string>>>>(APIUrl.InitPutInV2, picList);
        }

        #endregion

        #region 初始化投放【同步】

        /// <summary>
        /// 初始化投放【同步】
        /// </summary>
        /// <param name="picList">投放集合</param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response<Dictionary<string, Response<string>>> InitPutInSyncV2(List<PutInCoupon> picList)
        {
            return _client.Post<List<PutInCoupon>, Response<Dictionary<string, Response<string>>>>(APIUrl.InitPutInV2, picList);
        }

        #endregion

        #region 操作投放库存

        /// <summary>
        /// 操作投放库存 [必填字段：券模板ID、投放ID、商场ID、库存、每人最多领取多少、每日至多领取多少、是否开启每人无限领取、是否开启每日无限领取、操作人ID、操作人名称]
        /// </summary>
        /// <param name="picList">投放集合</param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response<Dictionary<long, Response>>> OperatingPutInStoreCount(List<PutInCoupon> picList)
        {
            return _client.PostAsync<List<PutInCoupon>, Response<Dictionary<long, Response>>>(APIUrl.OperatingPutInStoreCount, picList);
        }

        #endregion

        #region 操作投放库存【同步】

        /// <summary>
        /// 操作投放库存 [必填字段：券模板ID、投放ID、商场ID、库存、每人最多领取多少、每日至多领取多少、是否开启每人无限领取、是否开启每日无限领取、操作人ID、操作人名称]【同步】
        /// </summary>
        /// <param name="picList">投放集合</param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response<Dictionary<long, Response>> OperatingPutInStoreCountSync(List<PutInCoupon> picList)
        {
            return _client.Post<List<PutInCoupon>, Response<Dictionary<long, Response>>>(APIUrl.OperatingPutInStoreCount, picList);
        }

        #endregion

        #region 获取券模板集合

        /// <summary>
        /// 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
        /// </summary>
        /// <param name="crimList">券模板集合</param>
        /// <returns></returns>
        public Task<Response<List<ContractModel.CouponRuleInfoModel>>> GetCouponRuleList(List<ContractModel.CouponRuleInfoModel> crimList)
        {
            return _client.PostAsync<List<ContractModel.CouponRuleInfoModel>, Response<List<ContractModel.CouponRuleInfoModel>>>(APIUrl.GetCouponRuleList, crimList);
        }

        #endregion

        #region 获取券模板集合【同步】

        /// <summary>
        /// 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】【同步】
        /// </summary>
        /// <param name="crimList">券模板集合</param>
        /// <returns></returns>
        public Response<List<ContractModel.CouponRuleInfoModel>> GetCouponRuleListSync(List<ContractModel.CouponRuleInfoModel> crimList)
        {
            return _client.Post<List<ContractModel.CouponRuleInfoModel>, Response<List<ContractModel.CouponRuleInfoModel>>>(APIUrl.GetCouponRuleList, crimList);
        }

        #endregion

        #region 重置投放的库存

        /// <summary>
        /// 重置投放的库存
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> ResettingPutInStock(ResettingPutInStockParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.ResettingPutInStock, param);
        }

        #endregion

        #region 重置投放的库存【同步】

        /// <summary>
        /// 重置投放的库存【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response ResettingPutInStockSync(ResettingPutInStockParam param)
        {
            return _client.Post<object, Response>(APIUrl.ResettingPutInStock, param);
        }

        #endregion

        #region 获取可以显示在前台的券模板集合【C端接口】

        /// <summary>
        /// 获取可以显示在前台的券模板集合【C端接口】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="idList">券投放ID集合(用逗号隔开)</param>
        /// <returns></returns>
        public Task<Response<List<ContractModel.DTO.Lapp.CouponRuleInfoModel>>> GetCouponRuleList_Lapp(long mallID, long userID, List<long> idList)
        {
            var param = new GetCouponRuleList_LappParam();
            param.mallID = mallID;
            param.userID = userID;
            param.idList = idList;
            return _client.PostAsync<object, Response<List<ContractModel.DTO.Lapp.CouponRuleInfoModel>>>(APIUrl.GetCouponRuleList_Lapp, param);
        }

        #endregion

        #region 获取可以显示在前台的券模板集合【C端接口】【同步】

        /// <summary>
        /// 获取可以显示在前台的券模板集合【C端接口】【同步】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="idList">券投放ID集合(用逗号隔开)</param>
        /// <returns></returns>
        public Response<List<ContractModel.DTO.Lapp.CouponRuleInfoModel>> GetCouponRuleListSync_Lapp(long mallID, long userID, List<long> idList)
        {
            var param = new GetCouponRuleList_LappParam();
            param.mallID = mallID;
            param.userID = userID;
            param.idList = idList;
            return _client.Post<object, Response<List<ContractModel.DTO.Lapp.CouponRuleInfoModel>>>(APIUrl.GetCouponRuleList_Lapp, param);
        }

        #endregion

        #region 获取可以显示在前台的票规则集合【C端接口】

        /// <summary>
        /// 获取可以显示在前台的票规则集合【C端接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<List<ContractModel.DTO.Lapp.CouponRuleInfoModel>>> GetCouponRuleList_Lapp(GetCouponRuleList_LappParam param)
        {
            return _client.PostAsync<object, Response<List<ContractModel.DTO.Lapp.CouponRuleInfoModel>>>(APIUrl.GetCouponRuleList_Lapp, param);
        }

        #endregion

        #region 获取可以显示在前台的券模板集合【C端接口】【同步】

        /// <summary>
        /// 获取可以显示在前台的券模板集合【C端接口】【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<List<ContractModel.DTO.Lapp.CouponRuleInfoModel>> GetCouponRuleListSync_Lapp(GetCouponRuleList_LappParam param)
        {
            return _client.Post<object, Response<List<ContractModel.DTO.Lapp.CouponRuleInfoModel>>>(APIUrl.GetCouponRuleList_Lapp, param);
        }

        #endregion

        #region 获取当前用户和对应商场下的某个票券【C端接口】

        /// <summary>
        /// 获取当前用户和对应商场下的某个票券【C端接口】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="cviID">券ID</param>
        /// <returns></returns>
        public Task<Response<ContractModel.DTO.Lapp.CouponInfoModel>> GetMallByUser_Lapp(long mallID, long userID, long cviID)
        {
            var param = new GetMallByUser_LappParam();
            param.mallID = mallID;
            param.userID = userID;
            param.cviID = cviID;
            return _client.PostAsync<object, Response<ContractModel.DTO.Lapp.CouponInfoModel>>(APIUrl.GetMallByUser_Lapp, param);
        }

        #endregion

        #region 获取当前用户和对应商场下的某个票券【C端接口】【同步】

        /// <summary>
        /// 获取当前用户和对应商场下的某个票券【C端接口】【同步】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="cviID">券ID</param>
        /// <returns></returns>
        public Response<ContractModel.DTO.Lapp.CouponInfoModel> GetMallByUserSync_Lapp(long mallID, long userID, long cviID)
        {
            var param = new GetMallByUser_LappParam();
            param.mallID = mallID;
            param.userID = userID;
            param.cviID = cviID;
            return _client.Post<object, Response<ContractModel.DTO.Lapp.CouponInfoModel>>(APIUrl.GetMallByUser_Lapp, param);
        }

        #endregion

        #region 获取当前用户和对应商场下的某个票券【C端接口】

        /// <summary>
        /// 获取当前用户和对应商场下的某个票券【C端接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<ContractModel.DTO.Lapp.CouponInfoModel>> GetMallByUser_Lapp(GetMallByUser_LappParam param)
        {
            return _client.PostAsync<object, Response<ContractModel.DTO.Lapp.CouponInfoModel>>(APIUrl.GetMallByUser_Lapp, param);
        }

        #endregion

        #region 获取当前用户和对应商场下的某个票券【C端接口】【同步】

        /// <summary>
        /// 获取当前用户和对应商场下的某个票券【C端接口】【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<ContractModel.DTO.Lapp.CouponInfoModel> GetMallByUserSync_Lapp(GetMallByUser_LappParam param)
        {
            return _client.Post<object, Response<ContractModel.DTO.Lapp.CouponInfoModel>>(APIUrl.GetMallByUser_Lapp, param);
        }

        #endregion

        //#region 商户口令核销【C端接口】

        ///// <summary>
        ///// 商户口令核销【C端接口】
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="mallName">商场名称</param>
        ///// <param name="shopID">商户ID</param>
        ///// <param name="shopName">商户名称</param>
        ///// <param name="vcode">验证码</param>
        ///// <param name="password">口令</param>
        ///// <returns></returns>
        //public Task<Response> ShopPasswordVerification_Lapp(long mallID, string mallName, long shopID, string shopName, string vcode, string password)
        //{
        //    Dictionary<string, string> urlParam = new Dictionary<string, string>();
        //    urlParam.Add("mallID", mallID.ToString());
        //    urlParam.Add("mallName", HttpUtility.UrlEncode(mallName, Encoding.UTF8));
        //    urlParam.Add("shopID", shopID.ToString());
        //    urlParam.Add("shopName", HttpUtility.UrlEncode(shopName, Encoding.UTF8));
        //    urlParam.Add("vcode", HttpUtility.UrlEncode(vcode, Encoding.UTF8));
        //    urlParam.Add("password", HttpUtility.UrlEncode(password, Encoding.UTF8));
        //    return _client.PostAsync<object, Response>(APIUrl.ShopPasswordVerification_Lapp, null, urlParameters: urlParam);
        //}

        //#endregion

        //#region 商户口令核销【C端接口】【同步】

        ///// <summary>
        ///// 商户口令核销【C端接口】【同步】
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="mallName">商场名称</param>
        ///// <param name="shopID">商户ID</param>
        ///// <param name="shopName">商户名称</param>
        ///// <param name="vcode">验证码</param>
        ///// <param name="password">口令</param>
        ///// <returns></returns>
        //public Response ShopPasswordVerificationSync_Lapp(long mallID, string mallName, long shopID, string shopName, string vcode, string password)
        //{
        //    Dictionary<string, string> urlParam = new Dictionary<string, string>();
        //    urlParam.Add("mallID", mallID.ToString());
        //    urlParam.Add("mallName", HttpUtility.UrlEncode(mallName, Encoding.UTF8));
        //    urlParam.Add("shopID", shopID.ToString());
        //    urlParam.Add("shopName", HttpUtility.UrlEncode(shopName, Encoding.UTF8));
        //    urlParam.Add("vcode", HttpUtility.UrlEncode(vcode, Encoding.UTF8));
        //    urlParam.Add("password", HttpUtility.UrlEncode(password, Encoding.UTF8));
        //    return _client.Post<object, Response>(APIUrl.ShopPasswordVerification_Lapp, null, urlParameters: urlParam);
        //}

        //#endregion

        #region 获取用户卡券集合【C端接口】

        /// <summary>
        /// 获取用户卡券集合【C端接口】
        /// </summary>
        /// <param name="cscm">券收索条件</param>
        /// <returns></returns>
        public Task<Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>> GetUserCouponByMallList_Lapp(ContractModel.DTO.Lapp.CouponSearchCriteriaRequest cscm)
        {
            return _client.PostAsync<ContractModel.DTO.Lapp.CouponSearchCriteriaRequest, Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>>(APIUrl.GetUserCouponByMallList_Lapp, cscm);
        }

        #endregion

        #region 获取用户卡券集合【C端接口】【同步】

        /// <summary>
        /// 获取用户卡券集合【C端接口】【同步】
        /// </summary>
        /// <param name="cscm">券收索条件</param>
        /// <returns></returns>
        public Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>> GetUserCouponByMallListSync_Lapp(ContractModel.DTO.Lapp.CouponSearchCriteriaRequest cscm)
        {
            return _client.Post<ContractModel.DTO.Lapp.CouponSearchCriteriaRequest, Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>>(APIUrl.GetUserCouponByMallList_Lapp, cscm);
        }

        #endregion

        #region 领券【C端接口】

        /// <summary>
        /// 领券【C端接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response<ContractModel.DTO.Lapp.CouponInfoModel>> GetCoupon_Lapp(GetCouponParam param)
        {
            return _client.PostAsync<object, Response<ContractModel.DTO.Lapp.CouponInfoModel>>(APIUrl.GetCoupon_Lapp, param);
        }

        #endregion

        #region 领券【C端接口】【同步】

        /// <summary>
        /// 领券【C端接口】【同步】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response<ContractModel.DTO.Lapp.CouponInfoModel> GetCouponSync_Lapp(GetCouponParam param)
        {
            return _client.Post<object, Response<ContractModel.DTO.Lapp.CouponInfoModel>>(APIUrl.GetCoupon_Lapp, param);
        }

        #endregion

        #region 获取商场下用户历史券数据【C端接口】

        /// <summary>
        /// 获取商场下用户历史券数据【C端接口】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="pageSize">每页显示的数量</param>
        /// <param name="minID">当前页最小ID[因为是倒序](首页则填写0)</param>
        /// <returns></returns>
        public Task<Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>> GetUserHistoryCoupon_Lapp(long mallID, long uid, int pageSize = 10, long minID = 0)
        {
            var param = new GetUserHistoryCoupon_LappParam();
            param.mallID = mallID;
            param.uid = uid;
            param.pageSize = pageSize;
            param.minID = minID;
            return _client.PostAsync<object, Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>>(APIUrl.GetUserHistoryCoupon_Lapp, param);
        }

        #endregion

        #region 获取商场下用户历史券数据【C端接口】【同步】

        /// <summary>
        /// 获取商场下用户历史券数据【C端接口】【同步】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="pageSize">每页显示的数量</param>
        /// <param name="minID">当前页最小ID[因为是倒序](首页则填写0)</param>
        /// <returns></returns>
        public Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>> GetUserHistoryCouponSync_Lapp(long mallID, long uid, int pageSize = 10, long minID = 0)
        {
            var param = new GetUserHistoryCoupon_LappParam();
            param.mallID = mallID;
            param.uid = uid;
            param.pageSize = pageSize;
            param.minID = minID;
            return _client.Post<object, Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>>(APIUrl.GetUserHistoryCoupon_Lapp, param);
        }

        #endregion

        #region 获取商场下用户历史券数据【C端接口】

        /// <summary>
        /// 获取商场下用户历史券数据【C端接口】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        public Task<Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>> GetUserHistoryCoupon_Lapp(GetUserHistoryCoupon_LappParam param)
        {
            return _client.PostAsync<object, Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>>(APIUrl.GetUserHistoryCoupon_Lapp, param);
        }

        #endregion

        #region 获取商场下用户历史券数据【C端接口】【同步】

        /// <summary>
        /// 获取商场下用户历史券数据【C端接口】【同步】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        public Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>> GetUserHistoryCouponSync_Lapp(GetUserHistoryCoupon_LappParam param)
        {
            return _client.Post<object, Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>>(APIUrl.GetUserHistoryCoupon_Lapp, param);
        }

        #endregion

        #region 轻应用删除券【C端接口】

        /// <summary>
        /// 轻应用删除券【C端接口】
        /// </summary>
        /// <param name="cviID">券ID</param>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> DeleteCoupon_Lapp(long cviID, long uid)
        {
            var param = new DeleteCoupon_LappParam();
            param.cviID = cviID;
            param.uid = uid;
            return _client.PostAsync<object, Response>(APIUrl.DeleteCoupon_Lapp, param);
        }

        #endregion

        #region 轻应用删除券【C端接口】【同步】

        /// <summary>
        /// 轻应用删除券【C端接口】【同步】
        /// </summary>
        /// <param name="cviID">券ID</param>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response DeleteCouponSync_Lapp(long cviID, long uid)
        {
            var param = new DeleteCoupon_LappParam();
            param.cviID = cviID;
            param.uid = uid;
            return _client.Post<object, Response>(APIUrl.DeleteCoupon_Lapp, param);
        }

        #endregion

        #region 轻应用删除券【C端接口】

        /// <summary>
        /// 轻应用删除券【C端接口】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> DeleteCoupon_Lapp(DeleteCoupon_LappParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.DeleteCoupon_Lapp, param);
        }

        #endregion

        #region 轻应用删除券【C端接口】【同步】

        /// <summary>
        /// 轻应用删除券【C端接口】【同步】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response DeleteCouponSync_Lapp(DeleteCoupon_LappParam param)
        {
            return _client.Post<object, Response>(APIUrl.DeleteCoupon_Lapp, param);
        }

        #endregion

        #region 多券领取接口【C端接口】

        /// <summary>
        /// 多券领取接口【C端接口】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="picmIDList">投放券模板ID集合</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户姓名</param>
        /// <param name="nickName">昵称</param>
        /// <param name="cardNo">会员卡号</param>
        /// <param name="mobile">手机号码</param>
        /// <param name="getType">领取平台类型</param>
        /// <param name="receiveState">领取状态</param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response<List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>>> GetMultiCoupon_Lapp(long mallID, List<long> picmIDList, long userID, string userName, string nickName, string cardNo, string mobile, OPType getType, ReceiveState receiveState)
        {
            var param = new GetMultiCoupon_LappParam();
            param.mallID = mallID;
            param.picmIDList = picmIDList;
            param.picmIDList = picmIDList;
            param.userID = userID;
            param.userName = userName;
            param.nickName = nickName;
            param.cardNo = cardNo;
            param.mobile = mobile;
            param.getType = getType;
            param.receiveState = receiveState;

            return _client.PostAsync<object, Response<List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>>>(APIUrl.GetMultiCoupon_Lapp, param);
        }

        #endregion

        #region 多券领取接口【C端接口】【同步】

        /// <summary>
        /// 多券领取接口【C端接口】【同步】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="picmIDList">投放券模板ID集合</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户姓名</param>
        /// <param name="nickName">昵称</param>
        /// <param name="cardNo">会员卡号</param>
        /// <param name="mobile">手机号码</param>
        /// <param name="getType">领取平台类型</param>
        /// <param name="receiveState">领取状态</param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response<List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>> GetMultiCouponSync_Lapp(long mallID, List<long> picmIDList, long userID, string userName, string nickName, string cardNo, string mobile, OPType getType, ReceiveState receiveState)
        {
            var param = new GetMultiCoupon_LappParam();
            param.mallID = mallID;
            param.picmIDList = picmIDList;
            param.picmIDList = picmIDList;
            param.userID = userID;
            param.userName = userName;
            param.nickName = nickName;
            param.cardNo = cardNo;
            param.mobile = mobile;
            param.getType = getType;
            param.receiveState = receiveState;

            return _client.Post<object, Response<List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>>>(APIUrl.GetMultiCoupon_Lapp, param);
        }

        #endregion

        #region 多券领取接口【C端接口】

        /// <summary>
        /// 多券领取接口【C端接口】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response<List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>>> GetMultiCoupon_Lapp(GetMultiCoupon_LappParam param)
        {

            return _client.PostAsync<object, Response<List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>>>(APIUrl.GetMultiCoupon_Lapp, param);
        }

        #endregion

        #region 多券领取接口【C端接口】【同步】

        /// <summary>
        /// 多券领取接口【C端接口】【同步】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response<List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>> GetMultiCouponSync_Lapp(GetMultiCoupon_LappParam param)
        {

            return _client.Post<object, Response<List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>>>(APIUrl.GetMultiCoupon_Lapp, param);
        }

        #endregion

        #region 获取某商场下用户指定的券【C端接口】

        /// <summary>
        /// 获取某商场下用户指定的券【C端接口】
        /// </summary>
        /// <param name="idList">券ID集合</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public Task<Response<List<ContractModel.DTO.Lapp.CouponInfoModel>>> GetUserAppointCouponList_Lapp(string idList, long mallID, long uid)
        {
            var param = new GetUserAppointCouponList_LappParam();
            param.idList = idList;
            param.mallID = mallID;
            param.uid = uid;
            return _client.PostAsync<object, Response<List<ContractModel.DTO.Lapp.CouponInfoModel>>>(APIUrl.GetUserAppointCouponList_Lapp, param);
        }

        #endregion

        #region 获取某商场下用户指定的券【C端接口】【同步】

        /// <summary>
        /// 获取某商场下用户指定的券【C端接口】【同步】
        /// </summary>
        /// <param name="idList">券ID集合</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public Response<List<ContractModel.DTO.Lapp.CouponInfoModel>> GetUserAppointCouponListSync_Lapp(string idList, long mallID, long uid)
        {
            var param = new GetUserAppointCouponList_LappParam();
            param.idList = idList;
            param.mallID = mallID;
            param.uid = uid;
            return _client.Post<object, Response<List<ContractModel.DTO.Lapp.CouponInfoModel>>>(APIUrl.GetUserAppointCouponList_Lapp, param);
        }

        #endregion

        #region 获取某商场下用户指定的券【C端接口】

        /// <summary>
        /// 获取某商场下用户指定的券【C端接口】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        public Task<Response<List<ContractModel.DTO.Lapp.CouponInfoModel>>> GetUserAppointCouponList_Lapp(GetUserAppointCouponList_LappParam param)
        {
            return _client.PostAsync<object, Response<List<ContractModel.DTO.Lapp.CouponInfoModel>>>(APIUrl.GetUserAppointCouponList_Lapp, param);
        }

        #endregion

        #region 获取某商场下用户指定的券【C端接口】【同步】

        /// <summary>
        /// 获取某商场下用户指定的券【C端接口】【同步】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        public Response<List<ContractModel.DTO.Lapp.CouponInfoModel>> GetUserAppointCouponListSync_Lapp(GetUserAppointCouponList_LappParam param)
        {
            return _client.Post<object, Response<List<ContractModel.DTO.Lapp.CouponInfoModel>>>(APIUrl.GetUserAppointCouponList_Lapp, param);
        }

        #endregion

        #region 获取业态与商户信息【C端接口】

        /// <summary>
        /// 获取业态与商户信息【C端接口】
        /// </summary>
        /// <param name="cvrID">券ID</param>
        /// <returns></returns>
        public Task<Response<List<ContractModel.DTO.Lapp.ShopAndCommercialTypeModel>>> GetShopAndCommercialType_Lapp(long cvrID)
        {
            var param = new GetShopAndCommercialType_LappParam();
            param.cvrID = cvrID;
            return _client.PostAsync<object, Response<List<ContractModel.DTO.Lapp.ShopAndCommercialTypeModel>>>(APIUrl.GetShopAndCommercialType_Lapp, param);
        }

        #endregion

        #region 获取业态与商户信息【C端接口】【同步】

        /// <summary>
        /// 获取业态与商户信息【C端接口】【同步】
        /// </summary>
        /// <param name="cvrID">券ID</param>
        /// <returns></returns>
        public Response<List<ContractModel.DTO.Lapp.ShopAndCommercialTypeModel>> GetShopAndCommercialTypeSync_Lapp(long cvrID)
        {
            var param = new GetShopAndCommercialType_LappParam();
            param.cvrID = cvrID;
            return _client.Post<object, Response<List<ContractModel.DTO.Lapp.ShopAndCommercialTypeModel>>>(APIUrl.GetShopAndCommercialType_Lapp, param);
        }

        #endregion

        #region C端口令核销【C端接口】

        /// <summary>
        /// C端口令核销【C端接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> PasswordVerification_Lapp(PasswordVerification_LappParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.PasswordVerification_Lapp, param);
        }

        #endregion

        #region C端口令核销【C端接口】【同步】

        /// <summary>
        /// C端口令核销【C端接口】【同步】
        /// </summary>
        ///  <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response PasswordVerificationSync_Lapp(PasswordVerification_LappParam param)
        {
            return _client.Post<object, Response>(APIUrl.PasswordVerification_Lapp, param);
        }

        #endregion

        #region 通过商场ID+商户ID集合查询券模板【接口】

        /// <summary>
        /// 通过商场ID+商户ID集合查询券模板【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<List<CouponCardVoucherRuleModel>>> GetCVRByMallIDAndShopIDList(CouponCardVoucherRuleSearchParam param)
        {
            return _client.PostAsync<object, Response<List<CouponCardVoucherRuleModel>>>(APIUrl.GetCVRByMallIDAndShopIDList, param);
        }

        #endregion

        #region 通过商场ID+商户ID集合查询券模板【接口】[同步]

        /// <summary>
        /// 通过商场ID+商户ID集合查询券模板【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<List<CouponCardVoucherRuleModel>> GetCVRByMallIDAndShopIDListSync(CouponCardVoucherRuleSearchParam param)
        {
            return _client.Post<object, Response<List<CouponCardVoucherRuleModel>>>(APIUrl.GetCVRByMallIDAndShopIDList, param);
        }

        #endregion

        #region 券合并【接口】

        /// <summary>
        /// 券合并【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> CouponMerge(CouponMergeSearchParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.CouponMerge, param);
        }

        #endregion

        #region 券合并【接口】[同步]

        /// <summary>
        /// 券合并【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response CouponMergeSync(CouponMergeSearchParam param)
        {
            return _client.Post<object, Response>(APIUrl.CouponMerge, param);
        }

        #endregion

        #region 发券【接口】

        /// <summary>
        /// 发券【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response<SendCouponModel>> SendCoupon(SendCouponParam param)
        {
            return _client.PostAsync<object, Response<SendCouponModel>>(APIUrl.SendCoupon, param);
        }

        #endregion

        #region 发券【接口】[同步]

        /// <summary>
        /// 发券【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response<SendCouponModel> SendCouponSync(SendCouponParam param)
        {
            return _client.Post<object, Response<SendCouponModel>>(APIUrl.SendCoupon, param);
        }

        #endregion

        #region 修改发券领取状态【接口】【废弃】

        ///// <summary>
        ///// 修改发券领取状态【接口】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public Task<Response> UpdateSendCouponReceiveState(UpdateSendCouponReceiveStateParam param)
        //{
        //    return _client.PostAsync<object, Response>(APIUrl.UpdateSendCouponReceiveState, param);
        //}

        #endregion

        #region 修改发券领取状态【接口】[同步]【废弃】

        ///// <summary>
        ///// 修改发券领取状态【接口】[同步]
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public Response UpdateSendCouponReceiveStateSync(UpdateSendCouponReceiveStateParam param)
        //{
        //    return _client.Post<object, Response>(APIUrl.UpdateSendCouponReceiveState, param);
        //}

        #endregion

        #region 通过发券ID查询券模板信息接口【接口】

        /// <summary>
        /// 通过发券ID查询券模板信息接口【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<GetCardVoucherRuleBySCIIDModel>> GetCardVoucherRuleBySCIID(GetCardVoucherRuleBySCIIDParam param)
        {
            return _client.PostAsync<object, Response<GetCardVoucherRuleBySCIIDModel>>(APIUrl.GetCardVoucherRuleBySCIID, param);
        }

        #endregion

        #region 通过发券ID查询券模板信息接口【接口】[同步]

        /// <summary>
        /// 通过发券ID查询券模板信息接口【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<GetCardVoucherRuleBySCIIDModel> GetCardVoucherRuleBySCIIDSync(GetCardVoucherRuleBySCIIDParam param)
        {
            return _client.Post<object, Response<GetCardVoucherRuleBySCIIDModel>>(APIUrl.GetCardVoucherRuleBySCIID, param);
        }

        #endregion

        #region 微信回调发券接口【接口】

        /// <summary>
        /// 微信回调发券接口【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<WXCallbackToSendCouponModel>> WXCallbackToSendCoupon(WXCallbackToSendCouponParam param)
        {
            return _client.PostAsync<object, Response<WXCallbackToSendCouponModel>>(APIUrl.WXCallbackToSendCoupon, param);
        }

        #endregion

        #region 微信回调发券接口【接口】[同步]

        /// <summary>
        /// 微信回调发券接口【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<WXCallbackToSendCouponModel> WXCallbackToSendCouponSync(WXCallbackToSendCouponParam param)
        {
            return _client.Post<object, Response<WXCallbackToSendCouponModel>>(APIUrl.WXCallbackToSendCoupon, param);
        }

        #endregion

        #region 猫管家发券【接口】

        /// <summary>
        /// 猫管家发券【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<ContractModel.DTO.Lapp.CouponInfoModel>> GetCoupon_MG(GetCoupon_MGParam param)
        {
            return _client.PostAsync<object, Response<ContractModel.DTO.Lapp.CouponInfoModel>>(APIUrl.GetCoupon_MG, param);
        }

        #endregion

        #region 猫管家发券【接口】[同步]

        /// <summary>
        /// 猫管家发券【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<ContractModel.DTO.Lapp.CouponInfoModel> GetCoupon_MGSync(GetCoupon_MGParam param)
        {
            return _client.Post<object, Response<ContractModel.DTO.Lapp.CouponInfoModel>>(APIUrl.GetCoupon_MG, param);
        }

        #endregion

        #region 事务ID查券【接口】

        /// <summary>
        /// 事务ID查券【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>    
        public  Task<Response<List<CouponInfoBuyModel>>> GetCouponListByBussinessID(GetCouponListByBussinessID_LappParam param)
        {
            return _client.PostAsync<object, Response<List<CouponInfoBuyModel>>>(APIUrl.GetCouponListByBussinessID_Lapp, param);
        }

        #endregion

        #region 事务ID查券【接口】[同步]

        /// <summary>
        /// 事务ID查券【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public  Response<List<CouponInfoBuyModel>> GetCouponListByBussinessIDSync(GetCouponListByBussinessID_LappParam param)
        {
            return _client.Post<object, Response<List<CouponInfoBuyModel>>>(APIUrl.GetCouponListByBussinessID_Lapp, param);
        }

        #endregion

        #region 根据MallID和券模板ID查询券模板【接口】

        /// <summary>
        /// 根据MallID和券模板ID查询券模板【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<CouponCVRModel>> GetCVRByMallIDAndID(CouponCVRSearchParam param)
        {
            return _client.PostAsync<object, Response<CouponCVRModel>>(APIUrl.GetCVRByMallIDAndID, param);
        }

        #endregion

        #region 根据MallID和券模板ID查询券模板【接口】

        /// <summary>
        /// 根据MallID和券模板ID查询券模板【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<List<Response<CouponCVRModel>>>> GetCVRByMallIDAndIDList(List<CouponCVRSearchParam> param)
        {
            return _client.PostAsync<object, Response<List<Response<CouponCVRModel>>>>(APIUrl.GetCVRByMallIDAndIDList, param);
        }

        #endregion

        #region 根据MallID和券模板ID查询券模板【接口】[同步]

        /// <summary>
        /// 根据MallID和券模板ID查询券模板【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<CouponCVRModel> GetCVRByMallIDAndIDSync(CouponCVRSearchParam param)
        {
            return _client.Post<object, Response<CouponCVRModel>>(APIUrl.GetCVRByMallIDAndID, param);
        }

        #endregion

        #region 获取猫管家投放的券模板列表【接口】

        /// <summary>
        /// 获取猫管家投放的券模板列表【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<List<OfflineCouponModel>>> GetPutInCouponRuleList(GetCouponListByIDParam param)
        {
            return _client.PostAsync<object, Response<List<OfflineCouponModel>>>(APIUrl.GetPutInCouponRuleList, param);

        }

        #endregion

        #region 获取猫管家投放的券模板列表【接口】[同步]

        /// <summary>
        /// 获取猫管家投放的券模板列表【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<List<OfflineCouponModel>> GetPutInCouponRuleListSync(GetCouponListByIDParam param)
        {
            return _client.Post<object, Response<List<OfflineCouponModel>>>(APIUrl.GetPutInCouponRuleList, param);
        }

        #endregion

        #region 领券撤销【接口】

        /// <summary>
        /// 领券撤销【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>    
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> CouponGetCancelByBussinessID(CouponGetCancelByBussinessIDParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.CouponGetCancelByBussinessID, param);
        }

        #endregion

        #region 领券撤销【接口】[同步]

        /// <summary>
        /// 领券撤销【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response CouponGetCancelByBussinessIDSync(CouponGetCancelByBussinessIDParam param)
        {
            return _client.Post<object, Response>(APIUrl.CouponGetCancelByBussinessID, param);
        }

        #endregion

        #region 检查是否可以团购撤销【接口】

        /// <summary>
        /// 检查是否可以团购撤销【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>  
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> CheckGroupbuyCancel(CheckGroupbuyCancelParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.CheckGroupbuyCancel, param);
        }

        #endregion

        #region 检查是否可以团购撤销【接口】[同步]

        /// <summary>
        /// 检查是否可以团购撤销【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>    
        [Obsolete("废弃，改到卡券2.0")]
        public Response CheckGroupbuyCancelSync(CheckGroupbuyCancelParam param)
        {
            return _client.Post<object, Response>(APIUrl.CheckGroupbuyCancel, param);
        }

        #endregion

        #region 更新券状态接口【接口】

        /// <summary>
        /// 更新券状态接口【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>    
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response> UpdateCouponState(UpdateCouponStateParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.UpdateCouponState, param);
        }

        #endregion

        #region  更新券状态接口[团购冻结与解冻专用]【接口】[同步]

        /// <summary>
        ///  更新券状态接口[团购冻结与解冻专用]【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>    
        [Obsolete("废弃，改到卡券2.0")]
        public Response UpdateCouponStateSync(UpdateCouponStateParam param)
        {
            return _client.Post<object, Response>(APIUrl.UpdateCouponState, param);
        }

        #endregion

        #region 事务ID查券【接口】

        /// <summary>
        /// 事务ID查券【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>    
        public Task<Response<List<CouponInfoBuyModel>>> GetPutInCouponManage(GetCouponListByBussinessID_LappParam param)
        {
            return _client.PostAsync<object, Response<List<CouponInfoBuyModel>>>(APIUrl.GetCouponListByBussinessID_Lapp, param);
        }

        #endregion

        #region 事务ID查券【接口】[同步]

        /// <summary>
        /// 事务ID查券【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<List<CouponInfoBuyModel>> GetPutInCouponManageSync(GetCouponListByBussinessID_LappParam param)
        {
            return _client.Post<object, Response<List<CouponInfoBuyModel>>>(APIUrl.GetCouponListByBussinessID_Lapp, param);
        }

        #endregion

        #region 小票二维码微信回调接口【接口】

        /// <summary>
        /// 小票二维码微信回调接口【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>    
        public Task<Response<WXCallbackToSendCouponModel>> SmallTicketQrCodeWXCallback(WXCallbackToSendCouponParam param)
        {
            return _client.PostAsync<object, Response<WXCallbackToSendCouponModel>>(APIUrl.SmallTicketQrCodeWXCallback, param);
        }

        #endregion

        #region 小票二维码微信回调接口【接口】[同步]

        /// <summary>
        /// 小票二维码微信回调接口【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>    
        public Response<WXCallbackToSendCouponModel> SmallTicketQrCodeWXCallbackSync(WXCallbackToSendCouponParam param)
        {
            return _client.Post<object, Response<WXCallbackToSendCouponModel>>(APIUrl.SmallTicketQrCodeWXCallback, param);
        }

        #endregion

        #region 更新商户关联关系接口【接口】

        /// <summary>
        /// 更新商户关联关系接口【接口】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response> UpdateShopAssociationRelation(UpdateShopAssociationRelationParam param)
        {
            return _client.PostAsync<object, Response>(APIUrl.UpdateShopAssociationRelation, param);
        }

        /// <summary>
        /// 更新商户关联关系接口【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response UpdateShopAssociationRelationSync(UpdateShopAssociationRelationParam param)
        {
            return _client.Post<object, Response>(APIUrl.UpdateShopAssociationRelation, param);
        }

        #endregion

        #region 取消核销接口【接口】

        /// <summary>
        /// 取消核销接口【接口】[此接口为批量接口，但是每次调用本接口的数据量不得超过50条，如果数据量大于50条则返回失败]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Task<Response<CancelVerificationModel>> CancelVerification(CancelVerificationParam param)
        {
            return _client.PostAsync<object, Response<CancelVerificationModel>>(APIUrl.CancelVerification, param);
        }

        /// <summary>
        /// 取消核销接口【接口】[同步][此接口为批量接口，但是每次调用本接口的数据量不得超过50条，如果数据量大于50条则返回失败]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Obsolete("废弃，改到卡券2.0")]
        public Response<CancelVerificationModel> CancelVerificationSync(CancelVerificationParam param)
        {
            return _client.Post<object, Response<CancelVerificationModel>>(APIUrl.CancelVerification, param);
        }

        #endregion

        #region 猫管家2.0接口
        /// <summary>
        /// 券列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<Tuple<List<RefCouponListModel>, long>>> GetCouponList(SelCouponListParam param)
        {
            return _client.PostAsync<object, Response<Tuple<List<RefCouponListModel>, long>>>(APIUrl.GetCatCouponList, param);
        }

        /// <summary>
        /// 冻结券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<RefFrozenStockModel>> FrozenStock(SelCouponParam param)
        {
            return _client.PostAsync<object, Response<RefFrozenStockModel>>(APIUrl.FrozenStock, param);
        }

        /// <summary>
        /// 解冻券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<bool>> UnFrozenStock(SelResetFrozenStock param)
        {
            return _client.PostAsync<object, Response<bool>>(APIUrl.ResetFrozenStock, param);
        }

        /// <summary>
        /// 点击确认输入手机号或会员卡号调用接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<WXCallbackToCatManagerModel>> GetUserWithCoupon(SureCallbackToCatManagerParam param)
        {
            return _client.PostAsync<object, Response<WXCallbackToCatManagerModel>>(APIUrl.SureCallbackToCatManager, param);
        }

        /// <summary>
        /// 确认发放
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<CatGrantCouponModel>> SendCoupon(CatGrantCouponParam param)
        {
            return _client.PostAsync<object, Response<CatGrantCouponModel>>(APIUrl.ConfirmGrant, param);
        }

        /// <summary>
        /// 收券列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<WXReceiveListModel>> GetReceiveCouponList_Lapp(WXCallbackToCatManagerParam param)
        {
            return _client.PostAsync<object, Response<WXReceiveListModel>>(APIUrl.GetReceiveList, param);
        }

        /// <summary>
        /// 全部领取
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<CatGrantCouponModel>> ReceiveAllCoupon(CatGrantCouponParam param)
        {
            return _client.PostAsync<object, Response<CatGrantCouponModel>>(APIUrl.ReceiveAllCoupon, param);
        }

        /// <summary>
        /// 再发一位
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<RefFrozenStockModel>> SendCouponAgain(SelResetFrozenStock param)
        {
            return _client.PostAsync<object, Response<RefFrozenStockModel>>(APIUrl.SendAgain, param);
        }

        /// <summary>
        /// 获取选择的券列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<GetOptCouponListModel>> GetOptCouponList(SelResetFrozenStock param)
        {
            return _client.PostAsync<object, Response<GetOptCouponListModel>>(APIUrl.GetOptCouponList, param);
        }

        /// <summary>
        /// 微信回调发券接口(暂时无人调用)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<WXCallbackToSendCouponModel>> WXCallbackToCatManager(CallbackToCatManagerParam param)
        {
            return _client.PostAsync<object, Response<WXCallbackToSendCouponModel>>(APIUrl.GetWXCallbackToCatManager, param);
        }

        #region 微信回调发券接口【接口】[同步]

        /// <summary>
        /// 微信回调发券接口【接口】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<WXCallbackToSendCouponModel> WXCallbackToCatManagerSync(CallbackToCatManagerParam param)
        {
            return _client.Post<object, Response<WXCallbackToSendCouponModel>>(APIUrl.GetWXCallbackToCatManager, param);
        }

        #endregion

        #endregion 

    }

    #endregion
}
