using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Open.ContractModel;
using Mc.Park.Service.OpenService;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.Service.WebApi.Controllers.Open
{
    /// <summary>
    /// 定制优惠
    /// </summary>
    public class DzDiscountController: BaseApiController
    {
        static DzDiscountService discountService = new DzDiscountService();

        /// <summary>
        /// 获取用户权益 （仁恒置地，走开放平台调用）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.Open.ContractModel.GetDzMemberRightResponse> GetMemberRight(GetDzMemberRightRequest request)
        {
            return await discountService.GetMemberRight(request);
        }

        /// <summary>
        /// 核销会员权益 （仁恒置地，走开放平台调用）
        /// </summary>
        /// <param name="rightID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.Open.ContractModel.ResponseModel> UseMemberRight(UseDzMemberRightRequest request)
        {
            return await discountService.UseMemberRight(request);
        }
    }
}
