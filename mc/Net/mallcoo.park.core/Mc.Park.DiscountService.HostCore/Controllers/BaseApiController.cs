using Mc.Park.DiscountService.HostCore.Util;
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

namespace Mc.Park.DiscountService.HostCore.Controllers
{
    public class BaseApiController : ApiController
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        //[DataMember(Name = "PT")]
        public long ProjectType { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID
        {
            get
            {
                return HttpContextData.GetUID(Request);
            }
        }

        /// <summary>
        /// 需要用户登录
        /// </summary>
        /// <returns></returns>
        public static ResponseModel UserTokenError()
        {
            ResponseModel result = new ResponseModel();
            result.Code = Mc.Mall.Code.CodeEnum.UserTokenError.GetValue();
            result.Message = Mc.Mall.Code.CodeEnum.UserTokenError.GetDesc();

            return result;
        }

        #region 车场服务
        //protected static ParkService parkService = new ParkService();
        //protected static ParkFeeService parkFeeService = new ParkFeeService();
        //protected static ParkInvoiceService parkInvoiceService = new ParkInvoiceService();
        //protected static ParkDeduService parkDeduService = new ParkDeduService();
        //protected static ParkOrderService parkOrderService = new ParkOrderService();
        //protected static ParkUserService parkUserService = new ParkUserService();
        //protected static ParkAliPaySerivce aliPayParkService = new ParkAliPaySerivce();
        //protected static ParkOpenService parkOpenService = new ParkOpenService();
        //protected static BindCarService bindCarService = new BindCarService();
        //protected static TicketService ticketService = new TicketService();
        //protected static ParkCustomService parkCustomService = new ParkCustomService();
        #endregion

        #region 未知异常
        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Error(Exception ex = null)
        {
            ResponseModel result = new ResponseModel();
            result.Code = Mc.Mall.Code.CodeEnum.Error.GetValue();
            result.Message = ex != null ? ex.Message : "未知异常";
            return result;
        }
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
            //string newTicket = string.Empty;
            //if (string.IsNullOrEmpty(ticket) || !(ticket.Length == 10 || (ticket.Length == 14 && ticket.Contains("."))))
            //{
            //    return ticket;
            //}
            //if (ticket.Contains("."))
            //{
            //    newTicket = ticket;
            //}
            //else
            //{
            //    newTicket = string.Format("{0}.0{1}.0{2}", ticket.Substring(0, 4), ticket.Substring(4, 3), ticket.Substring(7));
            //}

            //return newTicket;
            return ticket;
        } 
        #endregion
    }
}
