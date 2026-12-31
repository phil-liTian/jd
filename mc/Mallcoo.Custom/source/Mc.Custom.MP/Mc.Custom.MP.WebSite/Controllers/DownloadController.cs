using Mc.Custom.Entity;
using Mc.Custom.Entity.Article;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class DownloadController : BaseController
    {

        Lazy<DownloadCenterBusiness> DownloadCenterBusiness => new Lazy<DownloadCenterBusiness>(() =>
        {
            var _b = new DownloadCenterBusiness();
            SetCurrentUserToBusiness(_b);
            return _b;
        });
        /// <summary>
        /// 获取最新记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetNewRecordList(long mallId, Enum.DownloadBusinessType type)
        {
            if (!CheckMallPermission(mallId))
            {
                return PermissionErrorResponse;
            }
            var tupleRes = await DownloadCenterBusiness.Value.GetRecordList(mallId, type);
            return JsonByJSONNET(new Models.ResponseModel<List<DownLoadRecord>>() { Data = tupleRes.Item1 });
        }

        [HttpPost]
        public async Task<ActionResult> GetById(long mallId, long id)
        {
            if (!CheckMallPermission(mallId))
            {
                return PermissionErrorResponse;
            }
            var res = await DownloadCenterBusiness.Value.GetRecord(mallId, id);
            if (res == null)
            {
                return ParamErrorResponse;
            }
            return JsonByJSONNET(new Models.ResponseModel<DownLoadRecord>() { Data = res });
        }
    }
}