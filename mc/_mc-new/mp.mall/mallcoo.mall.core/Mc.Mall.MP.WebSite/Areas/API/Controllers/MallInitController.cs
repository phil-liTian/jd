using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Areas.API.Filters;
using Mc.Mall.MP.WebSite.Areas.API.Model;
using Mc.Mall.ViewModel;
using Mc.Mall.ViewModel.PQR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Mall.MP.WebSite.Areas.API.Controllers
{
    public class MallInitController : ApiController
    {
        private MallRegApplyBusiness mallRegApplyBusiness
        {
            get
            {
                return RepositoryContainer.Resolve<MallRegApplyBusiness>();
            }
        }
        /// <summary>
        /// 初始化商场（PMS调用）
        /// </summary>
        [HttpPost]
        public async Task<Tuple<bool, string>> Index(MallInit2Request request)
        {
            return await mallRegApplyBusiness.MallInit2(request.MallID, WebConfig.PageJsonSettingsV2, request.IsTest,request.CRMType, request.UserID, request.UserName);
        }

    }
}