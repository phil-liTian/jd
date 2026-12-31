using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    [Route("[controller]/[action]")]
    public class MemberController : BaseApiController
    {
        private MemberService memberService;

        public MemberController()
        {
            memberService = new MemberService();
        }
        /// <summary>
        /// 获取用户积分
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Obsolete]
        public ResponseModel<decimal> GetMyBonus()
        {
            var data = memberService.GetMyBonus(UID, MallID);
            ResponseModel<decimal> response = new ResponseModel<decimal>() { Data = data };
            return response;
        }

        /// <summary>
        /// 开/绑卡
        /// </summary>
        /// <param name="mobile">用户手机号</param>
        /// <param name="refID">关联卡ID（有值是绑卡，没值是开卡）</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Obsolete]
        public ResponseModel<bool> PostMallCard(string mobile, string refID)
        {
            var data = memberService.PostMallCard(UID, MallID, mobile, refID);
            ResponseModel<bool> response = new ResponseModel<bool>() { Data = data };
            return response;
        }

        /// <summary>
        /// 获取用户会员信息
        /// </summary>
        /// <param name="sourceMallID">来源商场MallID</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Obsolete]
        public ResponseModel<MallCardSModel> GetMallCard(long? sourceMallID = null)
        {
            return memberService.GetMallCard(UID, (sourceMallID.HasValue ? sourceMallID.Value : MallID));
        }

        /// <summary>
        /// 获取该用户对应的第三方会员卡列表默认的第一个卡等级代码
        /// </summary>
        /// <param name="mobile">用户手机</param>
        /// <returns>默认第一个卡等级代码，没有则标示该用户没有开卡过，需要开卡，否则要绑卡</returns>
        [CheckUserToken]
        [HttpPost]
        [Obsolete]
        public ResponseModel<string> GetUserCardCode(string mobile)
        {
            ResponseModel<string> response = new ResponseModel<string>();
            var data = memberService.GetUserCardCode(UID, MallID, mobile);
            response.Data = data;
            return response;
        }
    }
}
