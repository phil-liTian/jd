using Mc.CatCoupon.API.ContractModel;
using Mc.CatCoupon.API.ContractModel.DTO;
using Mc.CatCoupon.API.Service;
using Mc.CatCoupon.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.API.HostCore.Controllers
{
    /// <summary>
    /// 提供给猫管家5.0新版本的接口
    /// </summary>
    [Route("CatCoupon")]
    public class CatManagerController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 猫管家发券的服务
        /// </summary>
        private CatManagerService cmService = GlobalAppContext.ServiceProvider.GetRequiredService<CatManagerService>();

        private CatMenuService catMenuService = GlobalAppContext.ServiceProvider.GetRequiredService<CatMenuService>();

        #endregion

        /// <summary>
        /// 获取当前用户的猫管家发券列表
        /// </summary>
        /// <param name="Param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetCouponRuleList/")]
        public async Task<APIResponse<GetCouponListModel>> GetCouponRuleList(GetCouponListParam Param)
        {
            return await cmService.GetCouponRuleList(Param);
        }

        /// <summary>
        /// 生成发券二维码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GenerateCouponQR/")]
        public async Task<APIResponse<GenerateCouponQRModel>> GenerateCouponQR([FromBody] GenerateCouponQRParam param)
        {
            return await cmService.GenerateCouponQR(param);
        }

        /// <summary>
        /// 显示发券二维码中券的详情
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetQRCouponList/")]
        public async Task<APIResponse<GetQRCouponListModel>> GetQRCouponList(GetQRCouponListParam param)
        {
            return await cmService.GetQRCouponList(param);
        }

        /// <summary>
        /// 通过手机号码或者会员卡号查询用户信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("QueryUserInfo/")]
        public async Task<APIResponse<QueryUserInfoModel>> QueryUserInfo(QueryUserInfoParam param)
        {
            return await cmService.QueryUserInfo(param);
        }

        /// <summary>
        /// 确认发券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCatCoupon/")]
        public async Task<APIResponse<SendCatCouponModel>> SendCatCoupon(SendCatCouponParam param)
        {
            return await cmService.SendCatCoupon(param, false);
        }

        /// <summary>
        /// 提供给微信的回调接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("WXCallbackToCatManager/")]
        public async Task<Response<WXCallbackToSendCouponModel>> WXCallbackToCatManager(WXCallbackToCatManagerParam param)
        {
            var reslut = await cmService.WXCallbackToCatManager(param);
            return new Response<WXCallbackToSendCouponModel>()
            {
                Code = (Mc.CatCoupon.Enum.Code)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.Code), ((int)reslut.Code).ToString()),
                Data = reslut.Data,
                Message = reslut.Message
            };
        }

        /// <summary>
        /// 提供给微信的回调接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("WXCallbackToCatManagerInner/")]
        public async Task<APIResponse<WXCallbackToSendCouponModel>> WXCallbackToCatManagerInner(WXCallbackToCatManagerParam param)
        {
            return await cmService.WXCallbackToCatManager(param);
        }

        //撤销发券生成的二维码,同时回收库存
        [HttpPost]
        [Route("ReleaseCouponQR/")]
        public async Task<APIResponse> ReleaseCouponQR(ReleaseCouponQRParam param)
        {
            return await cmService.ReleaseCouponQR(param);
        }

        /// <summary>
        /// 轻应用端的用户领取的券列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetRecieveList/")]
        public async Task<APIResponse<WXReceiveListModel>> GetRecieveCatCouponList_Lapp(GetRecieveCatCouponListParam param)
        {
            return await cmService.GetRecieveCatCouponList(param);
        }

        /// <summary>
        /// 轻应用端的领取全部券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("RecieveALLCatCoupon/")]
        public async Task<APIResponse<SendCatCouponModel>> RecieveALLCatCoupon_lapp(SendCatCouponParam param)
        {
            return await cmService.SendCatCoupon(param, true);
        }

        /// <summary>
        /// 轻应用端获取优惠券列表前的领取检查
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CheckRecieveALLCatCoupon/")]
        public async Task<APIResponse<CheckRecieveALLCatCouponModel>> CheckRecieveALLCatCoupon(SendCatCouponParam param)
        {
            return await cmService.CheckRecieveALLCatCoupon(param);
        }

        /// <summary>
        /// 商户投放券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("PutInCoupon/")]
        public async Task<APIResponse<PutInCouponModel>> PutInCoupon(PutInCouponParam param)
        {
            return await cmService.PutInCoupon(param);
        }

        /// <summary>
        /// 获取所有菜单
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetMenuList/")]
        public async Task<APIResponse<MenuListModel>> GetMenuList(MenuListParam param)
        {
            return await catMenuService.GetMenuList(param);
        }

    }
}
