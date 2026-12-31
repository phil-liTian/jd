using Aop.Api.Request;
using Aop.Api.Response;
using Mallcoo.LiteApp.AlipayEntity.SourceCode;
using Mallcoo.LiteApp.Business;
using Newtonsoft.Json;

namespace Mallcoo.LiteApp.Alipay
{
    /// <summary>
    /// 代码处理类
    /// </summary>
    public class AliSourceCodeUtil
    {
        private ILitelog liteLog;

        public AliSourceCodeUtil(ILitelog liteLog)
        {
            this.liteLog = liteLog;
        }

        /// <summary>
        /// 上传代码
        /// </summary>
        /// <param name="miniVersionUploadEntity"></param>
        /// <returns></returns>
        public async Task<MiniVersionUploadResponse> miniVersionUpload(MiniVersionUploadEntity miniVersionUploadEntity)
        {
            MiniVersionUploadResponse result = new MiniVersionUploadResponse();
            var client = NetUtil.GetAliOpenClient(miniVersionUploadEntity.appId);
            AlipayOpenMiniVersionUploadRequest request = new AlipayOpenMiniVersionUploadRequest()
            {
                BizContent = JsonConvert.SerializeObject(miniVersionUploadEntity)
            };
            request.BizContent = JsonConvert.SerializeObject(miniVersionUploadEntity);
            var response = client.Execute(request, null, miniVersionUploadEntity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg;
            liteLog.LogInfo(new
            {
                Url = "miniVersionUpload",
                RequestData = JsonConvert.SerializeObject(miniVersionUploadEntity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = miniVersionUploadEntity.authToken
            }, "Alipay", "MP");
            return result;
        }

        /// <summary>
        /// 小程序查询版本构建状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MiniVersionBuildQueryResponse> MiniVersionBuildQuery(MiniVersionBuildQueryEntity entity)
        {
            MiniVersionBuildQueryResponse result = new MiniVersionBuildQueryResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniVersionBuildQueryRequest request = new AlipayOpenMiniVersionBuildQueryRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            var response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg; ;
            result.need_rotation = response.NeedRotation;
            result.create_status = response.CreateStatus;
            liteLog.LogInfo(new
            {
                Url = "MiniVersionBuildQuery",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }

        /// <summary>
        /// 生成体验版本
        /// </summary>
        /// <returns></returns>
        public async Task<MiniExperienceCreateResponse> MiniExperienceCreate(MiniExperienceCreateEntity entity)
        {
            MiniExperienceCreateResponse result = new MiniExperienceCreateResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniExperienceCreateRequest request = new AlipayOpenMiniExperienceCreateRequest()
            {
                BizContent = JsonConvert.SerializeObject(entity)
            };
            var response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg; ;
            liteLog.LogInfo(new
            {
                Url = "MiniExperienceCreate",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }

        /// <summary>
        /// 小程序体验版状态查询接口
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MiniExperienceQueryResponse> MiniExperienceQuery(MiniExperienceQueryEntity entity)
        {
            MiniExperienceQueryResponse result = new MiniExperienceQueryResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniExperienceQueryRequest request = new AlipayOpenMiniExperienceQueryRequest()
            {
                BizContent = JsonConvert.SerializeObject(entity)
            };
            var response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg; ;
            result.exp_qr_code_url = response.ExpQrCodeUrl;
            result.status = result.status;
            liteLog.LogInfo(new
            {
                Url = "MiniExperienceQuery",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }

        /// <summary>
        /// 小程序提交审核
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MiniVersionAuditApplyResponse> MiniVersionAuditApply(MiniVersionAuditApplyEntity entity)
        {
            MiniVersionAuditApplyResponse result = new MiniVersionAuditApplyResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniVersionAuditApplyRequest request = new AlipayOpenMiniVersionAuditApplyRequest();
            request.VersionDesc = entity.version_desc;
            request.RegionType = entity.region_type;
            request.AppVersion = entity.app_version;
            request.ServicePhone = entity.service_phone;
            AlipayOpenMiniVersionAuditApplyResponse response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg;
            liteLog.LogInfo(new
            {
                Url = "MiniVersionAuditApply",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }

        //提交审核撤回
        public async Task<MiniVersionAuditCancelResponse> MiniVersionAuditCancel(MiniVersionAuditCancelEntity entity)
        {
            MiniVersionAuditCancelResponse result = new MiniVersionAuditCancelResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniVersionAuditCancelRequest request = new AlipayOpenMiniVersionAuditCancelRequest();
            request.PutOtherTextParam("app_auth_token", entity.authToken);
            AlipayOpenMiniVersionAuditCancelResponse response = client.Execute(request);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg; ;
            liteLog.LogInfo(new
            {
                Url = "MiniVersionAuditCancel",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }

        //审核失败之后，如果需要重新审核需要手动将小程序撤回开发状态
        public async Task<MiniVersionAuditedCancelResponse> MiniVersionAuditedCancel(MiniVersionAuditedCancelEntity entity)
        {
            MiniVersionAuditedCancelResponse result = new MiniVersionAuditedCancelResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniVersionAuditedCancelRequest request = new AlipayOpenMiniVersionAuditedCancelRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            AlipayOpenMiniVersionAuditedCancelResponse response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg; ;
            liteLog.LogInfo(new
            {
                Url = "MiniVersionAuditedCancel",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }

        /// <summary>
        /// 查询小程序版本详情
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MiniVersionDetailQueryResponse> MiniVersionDetailQuery(MiniVersionDetailQueryEntity entity)
        {
            MiniVersionDetailQueryResponse result = new MiniVersionDetailQueryResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniVersionDetailQueryRequest request = new AlipayOpenMiniVersionDetailQueryRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            AlipayOpenMiniVersionDetailQueryResponse response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg; ;
            result.app_desc = response.AppDesc;
            result.app_english_name = response.AppEnglishName;
            result.app_logo = response.AppLogo;
            result.app_name = response.AppName;
            result.app_version = response.AppVersion;
            result.gmt_apply_audit = response.GmtApplyAudit;
            result.gmt_audit_end = response.GmtAuditEnd;
            result.gmt_create = response.GmtCreate;
            result.gmt_offline = response.GmtOffline;
            result.gmt_online = response.GmtOnline;
            result.reject_reason = response.RejectReason;
            result.scan_result = response.ScanResult;
            result.service_email = response.ServicePhone;
            result.service_region_type = response.ServiceRegionType;
            result.status = response.Status;
            result.version_desc = response.VersionDesc;
            liteLog.LogInfo(new
            {
                Url = "MiniVersionDetailQuery",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }

        /// <summary>
        /// 发布小程序
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MiniVersionOnlineResponse> MiniVersionOnline(MiniVersionOnlineEntity entity)
        {
            MiniVersionOnlineResponse result = new MiniVersionOnlineResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniVersionOnlineRequest request = new AlipayOpenMiniVersionOnlineRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            AlipayOpenMiniVersionOnlineResponse response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg;
            liteLog.LogInfo(new
            {
                Url = "MiniVersionOnline",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");


            return result;
        }

        /// <summary>
        /// 小程序回滚
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MiniVersionRollbackResponse> MiniVersionRollback(MiniVersionRollbackEntity entity)
        {
            MiniVersionRollbackResponse result = new MiniVersionRollbackResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniVersionRollbackRequest request = new AlipayOpenMiniVersionRollbackRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            AlipayOpenMiniVersionRollbackResponse response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg; ;
            liteLog.LogInfo(new
            {
                Url = "MiniVersionRollback",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }

        /// <summary>
        /// 小程序版本列表查询
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MiniVersionListQueryResponse> MiniVersionListQuery(MiniVersionListQueryEntity entity)
        {
            MiniVersionListQueryResponse result = new MiniVersionListQueryResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniVersionListQueryRequest request = new AlipayOpenMiniVersionListQueryRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            AlipayOpenMiniVersionListQueryResponse response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg; ;
            result.app_version_infos = new List<AppVersionInfo>();
            response?.AppVersionInfos?.ForEach(l =>
            {
                AppVersionInfo appVersionInfo = new AppVersionInfo()
                {
                    app_version = l.AppVersion,
                    bundle_id = l.BundleId,
                    create_time = l.CreateTime,
                    version_description = l.VersionDescription,
                    version_status = l.VersionStatus
                };
                result.app_version_infos.Add(appVersionInfo);
            });
            return result;
        }
        /// <summary>
        /// 删除版本
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MiniVersionDeleteReponse> MiniVersionDelete(MiniVersionDeleteEntity entity)
        {
            MiniVersionDeleteReponse result = new MiniVersionDeleteReponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniVersionDeleteRequest request = new AlipayOpenMiniVersionDeleteRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            AlipayOpenMiniVersionDeleteResponse response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg; ;
            liteLog.LogInfo(new
            {
                Url = "MiniVersionDelete",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }
    }
}
