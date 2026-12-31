using Mc.Mall.MP.Business;
using Mc.Mall.MP.WebSite.Areas.API.Filters;
using Mc.Mall.MP.WebSite.Areas.API.Model;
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
    public class PQRController : ApiController
    {

        #region  带参二维码-链接处理

        /// <summary>
        /// 带参二维码-链接处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PRQLinkResponse> PQRLinkDeal(PQRLinkRequest request)
        {
            return await PQRBusiness.PQRLinkDeal(request.MallID, request.LocationID,  request.MiniProgramOpenID);
        }


        #endregion
    }
}