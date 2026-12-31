using Mc.Park.Service.WebApi.Util;
using Mc.Park.Service.ContractModel;
using Mc.Mall.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Park.Service;
using Mc.Mobile.API.Util.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.Service.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class BaseApiController : BasicApiController
    {  


        #region 车场服务
        protected static ParkService parkService = new ParkService();
        protected static ParkFeeService parkFeeService = new ParkFeeService();
        protected static ParkInvoiceService parkInvoiceService = new ParkInvoiceService();
        protected static ParkDeduService parkDeduService = new ParkDeduService();
        protected static ParkOrderService parkOrderService = new ParkOrderService();
        protected static ParkUserService parkUserService = new ParkUserService();
        protected static ParkOpenService parkOpenService = new ParkOpenService();
        protected static BindCarService bindCarService = new BindCarService();
        protected static ExportTaskService exportTaskService = new ExportTaskService();
        protected static OrderNodeTaskService orderNodeTaskService = new OrderNodeTaskService();
        protected static PorscheService porscheService = new PorscheService();
        protected static DiscountManageService discountManageService = new DiscountManageService();
        protected static ShopReductionTaskService shopReductionTaskService = new ShopReductionTaskService();
        protected static CMBCarService cMBCarService = new CMBCarService();
        protected static NormalTaskService normalTaskService = new NormalTaskService();
        protected static EventHandleService eventHandleService = new EventHandleService();
        protected static AuthChannelsEnterNodeTaskService authChannelsEnterNodeTaskService = new AuthChannelsEnterNodeTaskService();
        protected static AliPayOrderNodeTaskService aliPayOrderNodeTaskService = new AliPayOrderNodeTaskService();
        protected static StatisticService statisticService = new StatisticService();
        #endregion


        #region  小票号格式化
        /// <summary>
        /// 小票号
        /// </summary>
        /// <param name="ticket">小票号</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static string FormatTicket(string ticket)
        {
            string newTicket = string.Empty;
            if (string.IsNullOrEmpty(ticket) || !(ticket.Length == 10 || (ticket.Length == 14 && ticket.Contains("."))))
            {
                return ticket;
            }
            if (ticket.Contains("."))
            {
                newTicket = ticket;
            }
            else
            {
                newTicket = string.Format("{0}.0{1}.0{2}", ticket.Substring(0, 4), ticket.Substring(4, 3), ticket.Substring(7));
            }

            return newTicket;
        } 
        #endregion
    }
}
