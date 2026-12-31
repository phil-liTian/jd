using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Settlement.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Mc.Settlement.Service.Test1.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class SettlementController : ControllerBase
    {
        [HttpPost]
        public CheckTransactionStatusResponse Check(CheckTransactionStatusRequest requset)
        {
            CheckTransactionStatusResponse res = new CheckTransactionStatusResponse();
            res.Data = Enum.TransactionStatus.RollBack;
            return res;
        }
        [HttpGet]
        public string invoke()
        {
            return "ok";
        }
    }
}
