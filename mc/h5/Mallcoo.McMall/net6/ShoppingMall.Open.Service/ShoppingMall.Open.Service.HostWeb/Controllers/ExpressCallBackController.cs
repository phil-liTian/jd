using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.Open.Business;
using ShoppingMall.OpenService.Repository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{

    /// <summary>
    /// 新的物流回调地址
    /// </summary>
    public class ExpressCallBackController : BaseController
    {
        ExpressLogRepository rep
        {
            get { return RepositoryContainer.Resolve<ExpressLogRepository>(); }
        }

        [HttpPost]
        [Route("ExpressCallBack/CallBack")]
        public async Task<Kuaidi100Response> CallBack([FromQuery]long expressId, [FromForm]Kuaidi100CallBackParam req)
        {
            try
            {
                Kuaidi100CallBackRequest request = JsonConvert.DeserializeObject<Kuaidi100CallBackRequest>(req.param);
                request.expressId = expressId;
                await Log(request);
                if (request == null)
                {
                    throw new Exception("参数不能为空");
                }
                new ExpressBusiness().ProcessKuaidi100(request);
                return (new Kuaidi100Response()
                {
                    message = "成功",
                    result = true,
                    returnCode = "200"
                });
            }
            catch (Exception ex)
            {
                await Log(ex, req);
                return new Kuaidi100Response()
                {
                    message = ex.Message,
                    result = false,
                    returnCode = "500"
                };
            }

        }


        private async Task Log(Kuaidi100CallBackRequest request)
        {
            try
            {
                rep.Insert(new Entity.Other.ExpressLog()
                {
                    CreateTime = DateTime.Now,
                    Url = Request.GetDisplayUrl(),
                    Content =  JsonConvert.SerializeObject(request)
                }); ;
            }
            catch (Exception ex)
            {
                rep.Insert(new Entity.Other.ExpressLog()
                {
                    CreateTime = DateTime.Now,
                    Url = Request.GetDisplayUrl(),
                    Content =  ex.Message
                }); ;

            }
        }

        private async Task Log(Exception ex, Kuaidi100CallBackParam req)
        {
            try
            {
                rep.Insert(new Entity.Other.ExpressLog()
                {
                    CreateTime = DateTime.Now,
                    Url = Request.GetDisplayUrl(),
                    Message = ex.Message,
                    Content = req.param
                });
            }
            catch (Exception ex_insert)
            {

            }
        }



    }

    public class TestRequest
    {
        public string param { get; set; }
    }
}
