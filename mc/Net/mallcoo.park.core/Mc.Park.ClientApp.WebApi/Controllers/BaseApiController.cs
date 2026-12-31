
using Mc.Mobile.API.Util.Controllers;
using Microsoft.AspNetCore.Mvc;
using Mc.Park.Service;
using Mc.Park.ClientApp.WebApi.Exceptions;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    [GlobalException]
    [ApiController]
    [Route("[controller]/[action]")]
    public class BaseApiController : BasicApiController
    {
        protected static ParkService parkService = new ParkService();
        protected static ParkFeeService parkFeeService = new ParkFeeService();
        protected static ParkInvoiceService parkInvoiceService = new ParkInvoiceService();
        protected static ParkDeduService parkDeduService = new ParkDeduService();
        protected static ParkOrderService parkOrderService = new ParkOrderService();
        protected static ParkUserService parkUserService = new ParkUserService();
        protected static ParkAliPaySerivce aliPayParkService = new ParkAliPaySerivce();
        protected static ParkOpenService parkOpenService = new ParkOpenService();
        protected static BindCarService bindCarService = new BindCarService();
        protected static TicketService ticketService = new TicketService();
        protected static ParkCustomService parkCustomService = new ParkCustomService();
        protected static CalculateDiscountService discountService = new CalculateDiscountService();
        protected static DZHuaRunSettingSevice dzHuaRunSettingService = new DZHuaRunSettingSevice();
        protected static DiscountManageService discountManageService = new DiscountManageService();
        protected static ShopReductionService shopReductionService = new ShopReductionService();
        protected static CMBCarService cmbCarService = new CMBCarService();
    }
}
