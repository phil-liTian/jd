using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.ContractModel.DTO.User.Model;
using Mallcoo.LiteApp.Service.ContractModel.DTO.User.Params;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.API.Client
{
    /// <summary>
    /// 
    /// </summary>
    public partial class LiteAppServiceClient
    {

        #region  获取认证文件

        /// <summary>
        /// 获取认证文件
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<AuthFileModel>> GetAuthFileAsync(GetAuthFileRequest param)
        {
            return await _client.PostAsync<GetAuthFileRequest, APIResponse<AuthFileModel>>(APIUrl.AcquireAuthFile, param);
        }

        /// <summary>
        /// 获取认证文件
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<AuthFileModel> GetAuthFile(GetAuthFileRequest param)
        {
            return _client.Post<GetAuthFileRequest, APIResponse<AuthFileModel>>(APIUrl.AcquireAuthFile, param);
        }

        #endregion

        #region 获取小程序身份信息

        /// <summary>
        /// 获取小程序身份信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<WxMiniIdentityModel>> GetWxMiniIdentityAsync(WxMiniIdentityRequest param)
        {
            return await _client.PostAsync<WxMiniIdentityRequest, APIResponse<WxMiniIdentityModel>>(APIUrl.GetWxMiniIdentity, param);
        }

        /// <summary>
        /// 获取小程序身份信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<WxMiniIdentityModel> GetWxMiniIdentity(WxMiniIdentityRequest param)
        {
            return _client.Post<WxMiniIdentityRequest, APIResponse<WxMiniIdentityModel>>(APIUrl.GetWxMiniIdentity, param);
        }

        #endregion

        #region 通过wx.login和getuserinfo的opentype获取用户的相关信息（包括unionid）

        /// <summary>
        /// 获取小程序身份信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<WxMinUserInfoModel>> GetWxMinUserInfoAsync(WxMinUserInfoRequest param)
        {
            return await _client.PostAsync<WxMinUserInfoRequest, APIResponse<WxMinUserInfoModel>>(APIUrl.GetWxMinUserInfo, param);
        }

        /// <summary>
        /// 通过wx.login和getuserinfo的opentype获取用户的相关信息（包括unionid）
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<WxMinUserInfoModel> GetWxMinUserInfo(WxMinUserInfoRequest param)
        {
            return _client.Post<WxMinUserInfoRequest, APIResponse<WxMinUserInfoModel>>(APIUrl.GetWxMinUserInfo, param);
        }

        #endregion

        #region  查询已经发布的小程序项目列表

        /// <summary>
        /// 查询已经发布的小程序项目列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<WxMiniAppModel>>> AcquireWxMiniAppListAsync(GetWxMiniAppRequest param)
        {
            return await _client.PostAsync<GetWxMiniAppRequest, APIResponse<List<WxMiniAppModel>>>(APIUrl.GetLiteAppList, param);
        }
        /// <summary>
        /// 查询已经发布的小程序项目列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<List<WxMiniAppModel>> AcquireWxMiniAppList(GetWxMiniAppRequest param)
        {
            return _client.Post<GetWxMiniAppRequest, APIResponse<List<WxMiniAppModel>>>(APIUrl.GetLiteAppList, param);
        }

        #endregion

    

        #region 内容安全检查

        /// <summary>
        /// 图片检查 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<ImgSecCheckModel>> ImgSecCheckAsync(ImgSecCheckRequest param)
        {
            return await _client.PostAsync<ImgSecCheckRequest, APIResponse<ImgSecCheckModel>>(APIUrl.ImgSecCheck, param);
        }

        /// <summary>
        /// 图片检查 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<ImgSecCheckModel> ImgSecCheck(ImgSecCheckRequest param)
        {
            return _client.Post<ImgSecCheckRequest, APIResponse<ImgSecCheckModel>>(APIUrl.ImgSecCheck, param);
        }


        /// <summary>
        /// 文本检查 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<MsgSecCheckModel>> MsgSecCheckAsync(MsgSecCheckRequest param)
        {
            return await _client.PostAsync<MsgSecCheckRequest, APIResponse<MsgSecCheckModel>>(APIUrl.MsgSecCheck, param);
        }

        /// <summary>
        /// 文本检查 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<MsgSecCheckModel> MsgSecCheck(MsgSecCheckRequest param)
        {
            return _client.Post<MsgSecCheckRequest, APIResponse<MsgSecCheckModel>>(APIUrl.MsgSecCheck, param);
        }


        #endregion


        #region  日志信息

        /// <summary>
        /// 获取认证文件
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<AddLogListModel>> AddLogList(AddLogListRequest param)
        {
            return await _client.PostAsync<AddLogListRequest, APIResponse<AddLogListModel>>(APIUrl.AddLogList, param);
        }

        /// <summary>
        /// 获取认证文件
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<AddBehavierListModel>> AddBehavierList(AddBehavierListRequest param)
        {
            return await _client.PostAsync<AddBehavierListRequest, APIResponse<AddBehavierListModel>>(APIUrl.AddBehavierList, param);
        }

        #endregion

        #region  直播信息

        /// <summary>
        /// 分页获取直播数据 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<PageLiveInfoListModel> GetPageLiveinfoList(PageLiveInfoListRequest param)
        {
            return _client.Post<PageLiveInfoListRequest, APIResponse<PageLiveInfoListModel>>(APIUrl.GetPageLiveInfoList, param);
        }

        /// <summary>
        /// 分页获取直播数据 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<PageLiveInfoListModel>> GetPageLiveinfoListAsync(PageLiveInfoListRequest param)
        {
            return await _client.PostAsync<PageLiveInfoListRequest, APIResponse<PageLiveInfoListModel>>(APIUrl.GetPageLiveInfoList, param);
        }

        /// <summary>
        /// 获取某个商品是否开通直播 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GoodsIsLiveModel> GetGoodsIsLive(GoodsIsLiveRequest param)
        {
            return _client.Post<GoodsIsLiveRequest, APIResponse<GoodsIsLiveModel>>(APIUrl.GetGoodsIsLive, param);
        }

        /// <summary>
        /// 获取某个商品是否开通直播 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GoodsIsLiveModel>> GetGoodsIsLiveAsync(GoodsIsLiveRequest param)
        {
            return await _client.PostAsync<GoodsIsLiveRequest, APIResponse<GoodsIsLiveModel>>(APIUrl.GetGoodsIsLive, param);
        }

        #endregion

        #region  OCR

        /// <summary>
        /// 营业执照OCR 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<BusinessLicenseOcrModel> BusinessLicenseOcr(BusinessLicenseOcrRequest param)
        {
            return _client.Post<BusinessLicenseOcrRequest, APIResponse<BusinessLicenseOcrModel>>(APIUrl.BusinessLicenseOcr, param);
        }

        /// <summary>
        /// 营业执照OCR 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<BusinessLicenseOcrModel>> BusinessLicenseOcrAsync(BusinessLicenseOcrRequest param)
        {
            return await _client.PostAsync<BusinessLicenseOcrRequest, APIResponse<BusinessLicenseOcrModel>>(APIUrl.BusinessLicenseOcr, param);
        }

        /// <summary>
        /// 银行卡OCR 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<BankCardOcrModel> BankCardOcr(BankCardOcrRequest param)
        {
            return _client.Post<BankCardOcrRequest, APIResponse<BankCardOcrModel>>(APIUrl.BankCardOcr, param);
        }

        /// <summary>
        /// 银行卡OCR 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<BankCardOcrModel>> BankCardOcrAsync(BankCardOcrRequest param)
        {
            return await _client.PostAsync<BankCardOcrRequest, APIResponse<BankCardOcrModel>>(APIUrl.BankCardOcr, param);
        }

        /// <summary>
        /// 身份证OCR 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<IdCardOcrModel> IdCardOcr(IdCardOcrRequest param)
        {
            return _client.Post<IdCardOcrRequest, APIResponse<IdCardOcrModel>>(APIUrl.IdCardOcr, param);
        }

        /// <summary>
        /// 身份证OCR 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<IdCardOcrModel>> IdCardOcrAsync(IdCardOcrRequest param)
        {
            return await _client.PostAsync<IdCardOcrRequest, APIResponse<IdCardOcrModel>>(APIUrl.IdCardOcr, param);
        }
        #endregion

        #region 小程序通用码功能

        /// <summary>
        /// 更新业务和小程序的默认关系 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<SetBusinessDefaultAppModel> SetBusinessDefaultApp(SetBusinessDefaultAppRequest param)
        {
            return _client.Post<SetBusinessDefaultAppRequest, APIResponse<SetBusinessDefaultAppModel>>(APIUrl.SetBusinessDefaultApp, param);
        }

        /// <summary>
        /// 更新业务和小程序的默认关系 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<SetBusinessDefaultAppModel>> SetBusinessDefaultAppAsync(SetBusinessDefaultAppRequest param)
        {
            return await _client.PostAsync<SetBusinessDefaultAppRequest, APIResponse<SetBusinessDefaultAppModel>>(APIUrl.SetBusinessDefaultApp, param);
        }

        /// <summary>
        /// 获取业务和小程序的默认关系 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GetBusinessDefaultAppModel> GetBusinessDefaultApp(GetBusinessDefaultAppRequest param)
        {
            return _client.Post<GetBusinessDefaultAppRequest, APIResponse<GetBusinessDefaultAppModel>>(APIUrl.GetBusinessDefaultApp, param);
        }

        /// <summary>
        /// 获取业务和小程序的默认关系 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetBusinessDefaultAppModel>> GetBusinessDefaultAppAsync(GetBusinessDefaultAppRequest param)
        {
            return await _client.PostAsync<GetBusinessDefaultAppRequest, APIResponse<GetBusinessDefaultAppModel>>(APIUrl.GetBusinessDefaultApp, param);
        }

        /// <summary>
        /// 得到平台通用码 同步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<GetCommonCodeModel> GetCommonCode(GetCommonCodeRequest param)
        {
            return _client.Post<GetCommonCodeRequest, APIResponse<GetCommonCodeModel>>(APIUrl.GetCommonCode, param);
        }

        /// <summary>
        /// 得到平台通用码 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCommonCodeModel>> GetCommonCodeAsync(GetCommonCodeRequest param)
        {
            return await _client.PostAsync<GetCommonCodeRequest, APIResponse<GetCommonCodeModel>>(APIUrl.GetCommonCode, param);
        }

        #endregion

        #region 京东小程序
        /// <summary>
        /// 得到平台通用码 异步
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<JdMiniMobileModel>> GetJdMiniMobile(JdMiniIdentityRequest param)
        {
            return await _client.PostAsync<JdMiniIdentityRequest, APIResponse<JdMiniMobileModel>>(APIUrl.GetJdMiniMobile, param);
        }
        #endregion

    }
}
