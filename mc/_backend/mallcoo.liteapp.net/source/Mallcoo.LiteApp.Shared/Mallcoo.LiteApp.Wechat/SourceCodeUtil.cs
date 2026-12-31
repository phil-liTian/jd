using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.WechatEnity;
using Mallcoo.LiteApp.WechatEnity.LiveInfo.Request;
using Mallcoo.LiteApp.WechatEnity.LiveInfo.Response;

namespace Mallcoo.LiteApp.Wechat
{
    /// <summary>
    /// 代码处理类
    /// </summary>
    public class SourceCodeUtil
    {
        private ILitelog log;
        public SourceCodeUtil(ILitelog liteLog)
        {
            log = liteLog;
        }

        /// <summary>
        /// 为授权的小程序帐号上传小程序代码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaCommitResponse> WxaCommit(WxaCommitRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXACOMMIT, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaCommitResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 获取体验小程序的体验二维码地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public string WxaGetQrcode(WxaGetQrcodeRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXAGET_QRCODE, request.access_token, request.path);
            return url;
        }

        /// <summary>
        /// 获取授权小程序帐号的可选类目
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaGetCategoryResponse> WxaGetCategory(WxaGetCategoryRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXAGET_CATEGORY, request.access_token);
            var result = await NetUtil.NetGetRequest<WxaGetCategoryResponse>(url, log);
            return result;
        }

        /// <summary>
        /// 添加类目
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaGetCategoryResponse> WxaAddCategory(WxaAddCategoryRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXAADD_CATEGORY, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaGetCategoryResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 获取小程序的第三方提交代码的页面配置（仅供第三方开发者代小程序调用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaGetPageResponse> WxaGetPage(WxaGetPageRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXAGET_PAGE, request.access_token);
            var result = await NetUtil.NetGetRequest<WxaGetPageResponse>(url, log);
            return result;
        }



        /// <summary>
        /// 将第三方提交的代码包提交审核（仅供第三方开发者代小程序调用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaSubmitAuditResponse> WxaSubmitAudit(WxaSubmitAuditRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXASUBMIT_AUDIT, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaSubmitAuditResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 小程序审核撤回（单个帐号每天审核撤回次数最多不超过1次，一个月不超过10次。）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaUndoCodeAuditResponse> WxaUndoCodeAudit(WxaUndoCodeAuditRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXAUNDO_CODE_AUDIT, request.access_token);
            var result = await NetUtil.NetGetRequest<WxaUndoCodeAuditResponse>(url, log);
            return result;
        }

        /// <summary>
        /// 查询最新一次提交的审核状态（仅供第三方代小程序调用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaGetLatestAuditStatusResponse> WxaGetLatestAuditStatus(WxaGetLatestAuditStatusRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXAGET_LATEST_AUDITSTATUS, request.access_token);
            var result = await NetUtil.NetGetRequest<WxaGetLatestAuditStatusResponse>(url, log);
            return result;
        }

        /// <summary>
        /// 发布已通过审核的小程序（仅供第三方代小程序调用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaReleseResponse> WxaRelese(WxaReleseRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXARELEASE, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaReleseResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 加急审核
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaSpeedupAuditResponse> WxaSpeedupAudit(WxaSpeedupAuditRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXASPEEDUPAUDIT, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaSpeedupAuditResponse>(url, request, log);
            return result;
        }


        /// <summary>
        /// 小程序版本回退（仅供第三方代小程序调用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaRevertCodeReleaseResponse> WxaRevertCodeRelease(WxaRevertCodeReleaseRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXAREVERTCODERELEASE, request.access_token);
            var result = await NetUtil.NetGetRequest<WxaRevertCodeReleaseResponse>(url, log);
            return result;
        }

        /// <summary>
        /// 修改小程序可见性
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaChangeVisitStatusResponse> WxaChangeVisitStatus(WxaChangeVisitStatusRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXACHANGE_VISITSTATUS, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaChangeVisitStatusResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 获取小程序访问数据分布
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DataCubeGetVisitDistributionResponse> DataCubeGetVisitDistribution(DataCubeGetVisitDistributionRequest request)
        {
            string url = string.Format(WechatLiteUrl.DATACUBE_GET_APPID_VISIT_DISTRIBUTION, request.access_token);
            var result = await NetUtil.NetPostRequest<DataCubeGetVisitDistributionResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 获取小程序访问页面数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DataCubeGetVisitPageResponse> DataCubeGetVisitPage(DataCubeGetVisitPageRequest request)
        {
            string url = string.Format(WechatLiteUrl.DATACUBE_GET_APPID_VISIT_Page, request.access_token);
            var result = await NetUtil.NetPostRequest<DataCubeGetVisitPageResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 获取用户访问小程序数据概况
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DataCubeGetDailySummaryResponse> DataCubeGetDailySummary(DataCubeGetDailySummaryRequest request)
        {
            string url = string.Format(WechatLiteUrl.DATACUBE_GET_APPID_DAILY_SUMMARY, request.access_token);
            var result = await NetUtil.NetPostRequest<DataCubeGetDailySummaryResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 获取用户访问小程序数据日趋势
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DataCubeGetDailyVisitTrendResponse> DataCubeGetDailyVisitTrend(DataCubeGetDailyVisitTrendRequest request)
        {
            string url = string.Format(WechatLiteUrl.DATACUBE_GET_APPID_DAILY_VISIT, request.access_token);
            var result = await NetUtil.NetPostRequest<DataCubeGetDailyVisitTrendResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 获取小程序码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<byte[]> WxMiniAppCreateQRCode(WxMiniAppCreateQRCodeRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXAAPP_CREATEWXAQRCODE, request.access_token);
            var result = await NetUtil.NetPostRequestForByteArray(url, request);
            return result;
        }

        /// <summary>
        /// 获取小程序码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<byte[]> WxMiniAppGetWxaCode(WxMiniAppGetWxaCodeRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXA_GETWXACODE, request.access_token);
            var result = await NetUtil.NetPostRequestForByteArray(url, request);
            return result;
        }


        /// <summary>
        /// 获取小程序码,没次数限制的
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<byte[]> WxMiniAppGetWxaCodeUnlimited(WxMiniAppGetWxaCodeUnlimitedRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXA_GETWXACODEUNLIMITED, request.access_token);
            var result = await NetUtil.NetPostRequestForByteArray(url, request);
            return result;
        }

        /// <summary>
        /// 查询服务商的当月提审限额（quota）和加急次数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaQueryQuotaResponse> WxMiniAppQueryQuota(WxaQueryQuotaRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXAQUERYQUOTA, request.access_token);
            var result = await NetUtil.NetGetRequest<WxaQueryQuotaResponse>(url, log);
            return result;
        }

        public async Task<WxaUserLogSearchResponse> WxaUserLogSearch(WxaUserLogSearchRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXAUSERLOGSEARCH, request.date, request.begintime, request.endtime, request.start, request.limit, request.traceId, request.id, request.filterMsg, request.level, request.access_token);
            var result = await NetUtil.NetGetRequest<WxaUserLogSearchResponse>(url, log);
            return result;
        }

        /// <summary>
        /// 检查一段文本是否含有违法违规内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaMsgSecCheckResponse> WxaMsgSeckCheck(WxaMsgSecCheckRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXA_MSG_SEC_CHECK, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaMsgSecCheckResponse>(url, request);
            return result;
        }

        /// <summary>
        /// 检查一张图片是否含有违法违规内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaImgSecCheckResponse> WxaImgSeckCheck(WxaImgSecCheckRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXA_IMG_SEC_CHECK, request.access_token);
            var result = await NetUtil.NetPostHttpContentRequest<WxaImgSecCheckResponse>(url, request.content);
            return result;
        }

        /// <summary>
        /// 设置服务器域名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaModifyDomainResponse> WxaModifyDomain(WxaModifyDomainRequest request, string source = "MP")
        {
            string url = string.Format(WechatLiteUrl.WXA_MODIFY_DOMAIN, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaModifyDomainResponse>(url, request, log, source);
            return result;
        }

        /// <summary>
        /// 设置业务域名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaSetWebViewDomainResponse> WxaSetWebViewDomain(WxaSetWebViewDomainRequest request, string source = "MP")
        {
            string url = string.Format(WechatLiteUrl.WXA_SET_WEBVIEW_DOMAIN, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaSetWebViewDomainResponse>(url, request, log, source);
            return result;
        }

        /// <summary>
        /// 插件管理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaPluginResponse> WxaPlugin(WxaPluginRequest request)
        {
            string url = string.Format(WechatLiteUrl.WXA_PLUGIN, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaPluginResponse>(url, request, log);
            return result;
        }

        /// <summary>
        /// 拉取小程序直播数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WxaGetLiveInfoResponse> GetLiveInfo(WxaGetLiveInfoRequest request, string source = "JOB", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_GET_LIVEINFO, request.access_token);
            var result = await NetUtil.NetPostRequestForJob<WxaGetLiveInfoResponse>(url, request, log, source, appId);
            return result;
        }

        public async Task<WxaOcrResponse> WxaServiceMarket(WxaServiceMarketRequest request, string source = "Service", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_SERVICE_MARKET, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaOcrResponse>(url, request, log, source, appId);
            return result;
        }

        /// <summary>
        /// 获取小程序AccessToken
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAppAccessTokenResponse> GetAppAccessToken(GetAppAccessTokenRequest request, string source = "JOB", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.GET_APP_ACCESSTOKEN, request.AppId, request.AppSecret);
            var result = await NetUtil.NetGetRequest<GetAppAccessTokenResponse>(url, log, source, appId);
            return result;
        }

        public async Task<WxaApiBroadcastGoodsAddResponse> WxaApiBroadcastGoodsAdd(WxaApiBroadcastGoodsAddRequest request, string source = "Service", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_API_BROADCAST_GOODS_ADD, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaApiBroadcastGoodsAddResponse>(url, request, log, source, appId);
            return result;
        }

        public async Task<WxaApiBroadcastGoodsResetAuditResponse> WxaApiBroadcastGoodsResetAudit(WxaApiBroadcastGoodsResetAuditRequest request, string source = "Service", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_API_BROADCAST_GOODS_RESET_AUDIT, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaApiBroadcastGoodsResetAuditResponse>(url, request, log, source, appId);
            return result;
        }

        public async Task<WxaApiBroadcastGoodsAuditResponse> WxaApiBroadcastGoodsAudit(WxaApiBroadcastGoodsAuditRequest request, string source = "Service", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_API_BROADCAST_GOODS_AUDIT, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaApiBroadcastGoodsAuditResponse>(url, request, log, source, appId);
            return result;
        }

        public async Task<WxaApiBroadcastGoodsDeleteResponse> WxaApiBroadcastGoodsDelete(WxaApiBroadcastGoodsDeleteRequest request, string source = "Service", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_API_BROADCAST_GOODS_DELETE, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaApiBroadcastGoodsDeleteResponse>(url, request, log, source, appId);
            return result;
        }

        public async Task<WxaApiBroadcastGoodsUpdateResponse> WxaApiBroadcastGoodsUpdate(WxaApiBroadcastGoodsUpdateRequest request, string source = "Service", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_API_BROADCAST_GOODS_ADD, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaApiBroadcastGoodsUpdateResponse>(url, request, log, source, appId);
            return result;
        }

        public async Task<WxaApiBroadcastGoodsUpdateStatusResponse> WxaApiBroadcastGoodsUpdateStatus(WxaApiBroadcastGoodsUpdateStatusRequest request, string source = "JOB", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_API_BROADCAST_GOODS_UPDATESTATUS, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaApiBroadcastGoodsUpdateStatusResponse>(url, request, log, source, appId);
            return result;
        }

        /// <summary>
        /// 上传临时素材
        /// </summary>
        /// <param name="request"></param>
        /// <param name="source"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<WxaApiBroadcastGoodsMediaImageUploadResponse> WxaApiBroadcastGoodsTempImageUpload(WxaApiBroadcastGoodsMediaImageUploadRequest request, string source = "Service", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_API_BROADCAST_GOODS_MEDIA_IMAGE_UPLOAD, request.access_token, request.type);
            var result = await NetUtil.NetPostHttpContentRequest<WxaApiBroadcastGoodsMediaImageUploadResponse>(url, request.media, log, source, appId);
            return result;
        }

        public async Task<WxaApiBroadcastAddRoomGoodsResponse> WxaApiBroadcastAddRoomGoods(WxaApiBroadcastAddRoomGoodsRequest request, string source = "Service", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_API_BROADCAST_ADD_ROOM_GOODS, request.access_token);
            var result = await NetUtil.NetPostRequest<WxaApiBroadcastAddRoomGoodsResponse>(url, request, log, source, appId);
            return result;
        }

        public async Task<WxaApiBroadcastGetApprovedGoodsResponse> WxaApiBroadcastGetApprovedGoods(WxaApiBroadcastGetApprovedGoodsRequest request, string source = "JOB", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXA_API_BROADCAST_GET_APPROVED_GOODS, request.offset, request.limit, request.status, request.access_token);
            var result = await NetUtil.NetGetRequest<WxaApiBroadcastGetApprovedGoodsResponse>(url, log, source, appId);
            return result;
        }

        public async Task<SnsJscode2sessionResponse> SnsJscode2session(SnsJscode2sessionRequest request)
        {
            string url = string.Format(WechatLiteUrl.SNS_JSCODE2SESSION, request.AppId, request.AppSecret);
            var result = await NetUtil.NetGetRequest<SnsJscode2sessionResponse>(url, log);
            return result;
        }


        /// <summary>
        /// 新增直播间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CreateLiveRoomResponse> CreateLiveRoom(CreateLiveRoomRequest request, string source = "", string appId = "")
        {
            string url = string.Format(WechatLiteUrl.WXAPI_ROOM_CREATE, request.access_token);
            var result = await NetUtil.NetPostRequest<CreateLiveRoomResponse>(url, request, log, source, appId);

            return result;
        }
    }
}
