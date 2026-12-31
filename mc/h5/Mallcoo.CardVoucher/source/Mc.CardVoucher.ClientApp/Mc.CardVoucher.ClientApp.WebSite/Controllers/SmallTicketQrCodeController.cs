using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.SmallTicketQrCode.Param;
using Mc.CardVoucher.ClientApp.Service.LAPP;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 小票二维码
    /// </summary>
    [CheckLogin(businessSourceID: WebConfig.BUSINESS_SOURCE_ID)]
    public class SmallTicketQrCodeController : BaseController
    {
        #region 使用小票二维码

        /// <summary>
        /// 使用小票二维码 - 领取积分
        /// </summary>
        /// <param name="id">小票二维码明细ID</param>
        /// <returns></returns>
        public async Task<ActionResult> PlusBonus(string id)
        {
            var result = await Plus(Enum.JumpType.GetPointsPage, id);
            if (result.Item1 != null)
            {
                return result.Item1;
            }
            ViewBag.Data = result.Item2;
            ViewBag.ID = id;
            return View();
        }

        /// <summary>
        /// 使用小票二维码 - 领取抽奖机会
        /// </summary>
        /// <param name="id">小票二维码明细ID</param>
        /// <returns></returns>
        public async Task<ActionResult> PlusLotteryChance(string id)
        {
            //var request = new GetSTQRCodeInfoParam()
            //{
            //    ID = id,
            //    JumpType = Enum.JumpType.Lottery
            //};
            //var response = await SmallTicketQrCodeService.GetInstance.GetSTQrCodeInfo(request);
            //if (response.Code != ClientCode.Code.Success)
            //{
            //    if (response.Code == ClientCode.Code.DataEmpty)
            //    {
            //        return GotoError("数据不存在或机会已被别人领取");
            //    }
            //    else if (response.Code == ClientCode.Code.Expire)
            //    {
            //        return GotoError("机会已过有效期，无法领取");
            //    }
            //}
            //ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(response);

            var result = await Plus(Enum.JumpType.Lottery, id);
            if (result.Item1 != null)
            {
                return result.Item1;
            }
            ViewBag.Data = result.Item2;
            ViewBag.ID = id;
            return View();
        }

        /// <summary>
        /// 根据类别获取其对应的小票二维码详细信息
        /// </summary>
        /// <param name="jumpType"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private async Task<Tuple<RedirectResult, string>> Plus(Enum.JumpType jumpType, string id)
        {
            RedirectResult rResult = null;
            var request = new GetSTQRCodeInfoParam()
            {
                ID = id,
                MallID = MallID,
                JumpType = jumpType
            };
            var response = await SmallTicketQrCodeService.GetInstance.GetSTQrCodeInfo(request);
            if (response.Code != ClientCode.Code.Success)
            {
                #region 不同类别的错误关键字提示
                string errMsg = string.Empty;
                switch (jumpType)
                {
                    case Enum.JumpType.Lottery:
                        errMsg = "机会";
                        break;
                    case Enum.JumpType.GetPointsPage:
                        errMsg = "积分";
                        break;
                }
                #endregion
                if (response.Code == ClientCode.Code.DataEmpty)
                {
                    rResult = GotoError(string.Format("数据不存在或{0}已被别人领取", errMsg));
                }
                else if (response.Code == ClientCode.Code.Expire)
                {
                    rResult = GotoError(string.Format("{0}已过有效期，无法领取", errMsg));
                }
            }
            var responseStr = Newtonsoft.Json.JsonConvert.SerializeObject(response);
            Tuple<RedirectResult, string> tup = new Tuple<RedirectResult, string>(rResult, responseStr);
            return tup;
        }

        #endregion
    }
}