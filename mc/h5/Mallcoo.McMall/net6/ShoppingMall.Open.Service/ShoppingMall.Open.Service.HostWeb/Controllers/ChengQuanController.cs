using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.ContractModel;
using ShoppingMall.Open.Business;
using ShoppingMall.Open.Business.Fulu;
using ShoppingMall.Open.Business.Model.ChengQuan;
using System.Net;
using System.Text;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{
    [Route("")]
    public class ChengQuanController : BaseController
    {

        private ChengQuanBusiness chengQuanBusiness;



        public ChengQuanController(ChengQuanBusiness chengQuanBusiness)
        {
            this.chengQuanBusiness = chengQuanBusiness;
        }

        /// <summary>
        /// 橙券订单通知接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("chengQuan/notify")]
        public IActionResult Notify([FromForm] CQNotifyParam request)
        {
            string result = chengQuanBusiness.Notify(request);
            return Ok(result);
        }
    }
}
