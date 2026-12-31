using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service.Info;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.Export.HostWeb.Controllers
{
    /// <summary>
    /// 测试api
    /// </summary>
    [Route("Test")]
    public class TestController : ControllerBase
    {
        private const string OK = "OK";

        /// <summary>
        /// 接口测试
        /// </summary>
        /// <returns></returns>
        [Route("Invoke")]
        [HttpGet]
        public string Invoke()
        {
            return OK;
        }

        //[Route("QueryTest")]
        //[HttpGet]
        //public async Task<string> QueryTest()
        //{
        //    UseDetailExportParam request = new UseDetailExportParam()
        //    {
        //        MallID = 10296,
        //        OperatorTimeBegin = DateTime.Now.AddMonths(-6),
        //        OperatorTimeEnd = DateTime.Now,
        //        Verification = Enum.VerificationType.MallVerification
        //    };

        //    long count = await CouponDbSwitchService.GetInstance.GetUseDetailListTotalCount(request);

        //    List<CardVoucherInfo> couponList = await CouponDbSwitchService.GetInstance.GetUseDetailList(request, 1, 1000);
        //    return "Success";
        //}

    }
}