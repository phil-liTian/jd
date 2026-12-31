using Microsoft.AspNetCore.Mvc;
using Raven.AspNetCore.WebApiExtensions.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.DiscountService.WebApi.Controllers
{
    public class TestController : BaseApiController
    {
        [HttpGet]
        [NonTracing]
        /// <summary>
        /// Test
        /// </summary>
        /// <returns></returns>
        public string Invoke()
        {
            return "OK";
        }

        [HttpGet]
        public async Task<string> EditPaidMember(string id)
        {
            StandardService.PaidMemberFactory paidMemberFactory = new StandardService.PaidMemberFactory();
            await paidMemberFactory.EditPaidMember(id);
            return "EditPaidMember OK";
        }

        [HttpGet]
        public async Task<string> RefreshAllowanceAmount(string test, long mallID)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            Discount.Service.MPayrReductionDiscountService service = new Discount.Service.MPayrReductionDiscountService(mallID);
            var RefreshLogs =  await service.RefreshLogs(mallID);
            return "RefreshAllowanceAmount OK" + RefreshLogs;
        }

        [HttpGet]
        public async Task<string> RefreshRefundOrder(string test, long mallID)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            Mc.Park.Discount.Service.MPayServiceBase service = new Mc.Park.Discount.Service.MPayServiceBase();
            var RefreshLogs = await service.FixRefundOrder(mallID);
            return "RefreshRefundOrder OK" + RefreshLogs;
        }
    }
}
