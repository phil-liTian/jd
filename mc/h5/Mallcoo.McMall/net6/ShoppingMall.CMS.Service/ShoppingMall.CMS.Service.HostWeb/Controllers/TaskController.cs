using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 任务历史数据处理
    /// </summary>
    public class TaskController : BaseApiController
    {
        //[HttpGet]
        //public string AddTest()
        //{
        //    OrderTrade orderTrade = new OrderTrade()
        //    {
        //        MallID = 99999,
        //        OrderMode = Enum.OrderMode.Order,
        //        IsCombinePay = false,
        //        MemberPay = false,
        //        OrderPayStatus = Enum.OrderPayStatus.Unpay,
        //        OrderProcessState = Enum.OrderProcessState.Processing,
        //        OrderTradeNo = "OrderTradeNo202406141009",
        //        PaymentTradeNo = "PaymentTradeNo123",
        //        PayOrderID = "PayOrderID123",
        //        Status = Mc.Mall.Enum.Status.Normal,
        //        UID = 99,
        //        CreateTime = DateTime.Now,
        //        UpdateTime = DateTime.Now,
        //        PayDateTime = DateTime.Now
        //    };

        //    //using (UnitOfWork work = new UnitOfWork())
        //    //{
        //    //    work.orderTradeRep.Insert(orderTrade);
        //    //    work.Save();
        //    //}

        //    using (EFContext context = new EFContext())
        //    {
        //        orderTrade = context.OrderTrades.Add(orderTrade);
        //        context.SaveChanges();
        //    }

        //    return "success";
        //}


        /// <summary>
        /// 手动处理MPMessageTask 历史数据
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //public string UpdateMPMessageTask() {
        //    TaskBusiness.GetInstance.UpdateHistory();
        //    return "OK";
        //}
    }
}
