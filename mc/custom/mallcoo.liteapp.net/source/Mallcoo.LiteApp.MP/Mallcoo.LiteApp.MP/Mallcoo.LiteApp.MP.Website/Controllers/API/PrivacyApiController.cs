using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.Api
{
    /// <summary>
    /// 隐私接口相关接口
    /// </summary>
    public class PrivacyApiController : BasicApiController
    {
        private WxMiniAppService miniappService = new WxMiniAppService();
        
        /// <summary>
        /// 重新申请隐私接口能力
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<PrivacyInterfaceApplyResponse>> PrivacyInterfaceApply(PrivacyInterfaceApplyRequest request)
        {
            //获取所有的小程序
            var wxMiniApp = await miniappService.GetWxMiniApp(request.MiniAppId);
            await miniappService.UpdatePrivacyInterface(wxMiniApp, await GetMiniToken(wxMiniApp.AppID), true);
            return new ResponseModel<PrivacyInterfaceApplyResponse>()
            {
                Code = 1,
                Message = "成功",
                Data = new PrivacyInterfaceApplyResponse()
            };
        }

        /// <summary>
        /// 获取隐私接口申请情况
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<PrivacyInterfaceDetailResponse>> GetPrivacyInterfaceDetail(PrivacyInterfaceDetailRequest request)
        {
            PrivacyInterfaceDetailResponse result = new PrivacyInterfaceDetailResponse()
            {
                PrivacyInterfaceApply = new List<PrivacyInterfaceApplyEntity>()
            };
            var miniApp = await miniappService.GetWxMiniApp(request.MiniAppId);
            if (miniApp != null && miniApp.PrivacyInterfaceApply != null && miniApp.PrivacyInterfaceApply.Count() > 0)
            {
                miniApp.PrivacyInterfaceApply.ForEach(l =>
                {
                    PrivacyInterfaceApplyEntity item = new PrivacyInterfaceApplyEntity();
                    item.ApiDesc = l.ApiDesc;
                    item.ApiName = l.ApiName;
                    item.ApplyTime = Util.UnixtimeStampToDateTime(l.ApplyTime);
                    item.AuditId = l.AuditId;
                    item.FailReason = l.FailReason;
                    switch (l.Status)
                    {
                        case "1": item.Status = "待申请开通"; break;
                        case "2": item.Status = "无权限"; break;
                        case "3": item.Status = "申请中"; break;
                        case "4": item.Status = "申请失败"; break;
                        case "5": item.Status = "已开通"; break;
                        default: item.Status = "未知状态"; break;
                    }
                    result.PrivacyInterfaceApply.Add(item);
                });
                result.PrivacyInterfaceApply = result.PrivacyInterfaceApply.OrderBy(l => l.ApiName).ToList();
            }
            return new ResponseModel<PrivacyInterfaceDetailResponse>()
            {
                Code = 1,
                Message = "成功",
                Data = result
            };
        }
    }
}