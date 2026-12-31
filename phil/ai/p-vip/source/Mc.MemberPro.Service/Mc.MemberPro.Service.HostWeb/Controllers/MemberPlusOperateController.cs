using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.MemberPro.Service.HostCore.Controllers
{
    /// <summary>
    /// 付费会员操作 controller
    /// </summary>
    [Route("MemberPlus/Operate/v1")]
    public class MemberPlusOperateController : BaseApiController
    {
        private readonly MemberPlusOperateService memberPlusOperateService;
        private readonly OrderPayService orderPayService;
        public MemberPlusOperateController(MemberPlusOperateService memberPlusOperateService, OrderPayService orderPayService)
        {
            this.memberPlusOperateService = memberPlusOperateService;
            this.orderPayService = orderPayService;
        }

        #region 冻结/解冻 付费会员
        /// <summary>
        /// 冻结/解冻 指定的一个付费会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Freeze")]
        [HttpPost]
        public async Task<ResponseModel> Freeze(FreezeRequest request)
        {
            return await memberPlusOperateService.Freeze(request);
        }
        #endregion

        #region 付费会员延迟生效
        /// <summary>
        /// 付费会员延迟生效
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("TakeEffect")]
        [HttpPost]
        public async Task<ResponseModel> TakeEffect(MemberPlusTakeEffectRequest request)
        {
            return await orderPayService.MemberPlusTakeEffect(request);
        }
        #endregion
    }
}