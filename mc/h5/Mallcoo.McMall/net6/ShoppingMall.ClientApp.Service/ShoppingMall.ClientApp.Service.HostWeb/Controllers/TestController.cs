using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using ShoppingMall.Web.Util;
using ShoppingMall.ClientApp.Business;
using System.Threading.Tasks;
using Mc.Util;
using System.Net.Http.Headers;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using System.Diagnostics;
using System.Web;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.Entity;
using ShoppingMall.ClientApp.Business.JD;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Repository;
using ShoppingMall.Enum;
using Mc.Mall.Enum;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Web.Util.Cache.Cache.ExpireTime;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        /// <summary>
        /// 点火
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }

        //[HttpGet]
        //public string AddTest()
        //{
        //    //OrderTrade orderTrade = new OrderTrade()
        //    //{
        //    //    MallID = 99999,
        //    //    OrderMode = Enum.OrderMode.Order,
        //    //    IsCombinePay = false,
        //    //    MemberPay = false,
        //    //    OrderPayStatus = Enum.OrderPayStatus.Unpay,
        //    //    OrderProcessState = Enum.OrderProcessState.Processing,
        //    //    OrderTradeNo = "OrderTradeNo202406141009",
        //    //    PaymentTradeNo = "PaymentTradeNo123",
        //    //    PayOrderID = "PayOrderID123",
        //    //    Status = Mc.Mall.Enum.Status.Normal,
        //    //    UID = 99,
        //    //    CreateTime = DateTime.Now,
        //    //    UpdateTime = DateTime.Now,
        //    //    PayDateTime = DateTime.Now
        //    //};

        //    //using (UnitOfWork work = new UnitOfWork())
        //    //{
        //    //    work.orderTradeRep.Insert(orderTrade);
        //    //    work.Save();
        //    //}

        //    DateTime nowTime = DateTime.Now;
        //    OrderTrade orderTradeModel = GetOrderTrade(10296, 4480128, nowTime, false);

        //    orderTradeModel.PayType = PayType.NoSelect;
        //    orderTradeModel.MemberPay = false;

        //    orderTradeModel.Status = Status.Normal;
        //    orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processing);

        //    using (EFContext context = new EFContext())
        //    {
        //        orderTradeModel = context.OrderTrades.Add(orderTradeModel);
        //        context.SaveChanges();
        //    }

        //    using (UnitOfWork work = new UnitOfWork())
        //    {
        //        work.OrderTradeRep.UpdateOrderStatus(orderTradeModel.ID, 4480128, null, OrderProcessState.Succes, orderTradeModel.PayOrderID);
        //    }

        //    return "success";
        //}

        ///// <summary>
        ///// 获取OrderTrade
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="userID"></param>
        ///// <param name="nowTime"></param>
        ///// <param name="isOpenRebate"></param>
        ///// <returns></returns>
        //private OrderTrade GetOrderTrade(long mallID, long userID, DateTime nowTime, bool isOpenRebate)
        //{
        //    OrderTrade orderTradeModel = new OrderTrade();
        //    orderTradeModel.CreateTime = nowTime;
        //    orderTradeModel.UpdateTime = nowTime;
        //    orderTradeModel.SumPrice = 0;
        //    orderTradeModel.TotalAmount = 0;
        //    orderTradeModel.TotalPoints = 0;
        //    orderTradeModel.MallID = mallID;
        //    orderTradeModel.OrderPayStatus = OrderPayStatus.Unpay;
        //    orderTradeModel.UID = userID;
        //    orderTradeModel.OrderMode = OrderMode.Order;
        //    orderTradeModel.OrderTradeNo = AutoIncrementedBusiness.GetInstance.GetOrderTradeNo(mallID);//编号需要先生成
        //    orderTradeModel.IsCombinePay = isOpenRebate;
        //    return orderTradeModel;
        //}

        //[HttpGet]
        //public HttpResponseMessage TestStream()
        //{
        //    var res = Request.CreateResponse();
        //    var note = HttpUtility.HtmlEncode("给朋友的祝福,");
        //    var apiUrl = $"http://127.0.0.1:8080/test/jystream";
        //    var requestBody = new
        //    {
        //        literrary = 0,
        //        style = 0,
        //        content = "给朋友的祝福"
        //    };
        //    res.Content = new PushStreamContent(async (stream, httpContent, transportContext) =>
        //    {
        //        using (var writer = new StreamWriter(stream))
        //        {
        //            using (var httpClient = new HttpClient())
        //            {
        //                //安全协议
        //                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        //                //证书问题
        //                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
        //                var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
        //                request.Content = new StringContent(
        //               Newtonsoft.Json.JsonConvert.SerializeObject(requestBody),
        //               System.Text.Encoding.UTF8,
        //               "application/json");
        //                httpClient.Timeout = TimeSpan.FromSeconds(90);
        //                try
        //                {
        //                    var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        //                    using (var stream1 = await response.Content.ReadAsStreamAsync())
        //                    {
        //                        using (var reader = new StreamReader(stream1))
        //                        {
        //                            while (!reader.EndOfStream)
        //                            {
        //                                var line = await reader.ReadLineAsync();
        //                                writer.WriteLine(line);
        //                                writer.Flush();
        //                            }
        //                        }

        //                    }
        //                }
        //                catch (Exception ex)
        //                {

        //                    throw ex;
        //                }

        //            }
        //        }

        //    }, "text/event-stream");

        //    return res;

        //}

        //[HttpGet]
        //public async Task PayTest()
        //{
        //    var userAgent = HttpContext.Request.Headers["User-Agent"];
        //    await JDWorldwideService.GetInstance.PayTest();
        //}
    }
}
