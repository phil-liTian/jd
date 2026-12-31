using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    public class TestController :Controller
    {

        public ActionResult Test2()
        {
            var data = new Dictionary<string,string>{{"a","xxxxxxxxx"}};
            var result = ClientAppAPIClient.GetInstance.Post<ResponseModel<string>>("Test/Add", data);
            return View();
        }
        
        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
