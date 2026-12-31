using Gma.QrCodeNet.Encoding;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ServiceController : Controller
    {

        #region 获取图片上传配置路径

        /// <summary>
        /// 获取图片上传配置路径
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetPicUploadConfig()
        {
            //2015-04图片上传地址整合
            string UploadBasePath = CommonBLL.UploadBasePath;
            string DynamicImagePath = CommonBLL.DynamicImagePath;

            return Json(new { UploadBasePath = UploadBasePath, DynamicImagePath = DynamicImagePath });
        }
        #endregion


        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="queryString"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public FileContentResult GeneralQrCode(string queryString, int width, int height)
        {
            using (MemoryStream strem = Web.Util.QRCode.CreateQrStream(queryString, new Point(width, height), ErrorCorrectionLevel.H))
            {
                return File(strem.ToArray(), "image/png");
            }
        }

        /// <summary>
        /// 获取商家列表数据（Suggest Metronic）
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetShopList(long mallId, string name)
        {
            //var mallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(new Mall.Service.ContractModel.GetMallConfigRequest()
            //{
            //    MallID = mallId
            //});
            var shopListRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest
            {
                MallID = mallId,
                Keyword = name,
                Count = 10,
                IsGetPromtion = false,
            });


            List<object> dataList = new List<object>();
            if (shopListRes != null && shopListRes.Code == 1&& shopListRes.Data!=null)
            {
                foreach (var shop in shopListRes.Data)
                {
                    var isBonusShop = true;
                    //if (mallConfig != null && mallConfig.NotPosTicketBonusShopList != null && mallConfig.NotPosTicketBonusShopList.Contains(shop.ShopID))
                    //{
                    //    isBonusShop = false;
                    //}
                    dataList.Add(new
                    {
                        ID = shop.ShopID,
                        Name = shop.ShopName,
                        //Floor = shop.FloorName,
                        Logo = shop.Logo ?? "",
                        IsBonusShop = isBonusShop
                    });
                }
            }
            return Json(new { total = dataList.Count, shops = dataList });
        }


        /// <summary>
        /// 会员积分(检查)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> CheckUserBonusAdd(string cardNoMobile, long mallId)
        {
            MallCardGetRequest requestData = new MallCardGetRequest()
            {
                MallID = mallId
            };
            if (Mc.Util.Verifyer.IsMobile(cardNoMobile))
            {
                requestData.Mobile = cardNoMobile;
            }
            else
            {
                requestData.CardNO = cardNoMobile;
            }

            var mallCard = await ClientUser.Client.APIClient.GetInstance.GetMallCardAsync(requestData);
            if (mallCard != null && mallCard.Code == 1&& mallCard.Data!=null)
            {
                var userInfo = await ClientUser.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = mallId,
                    UID = mallCard.Data.UID
                });

                return Json(new
                {
                    success = true,
                    cardID = mallCard.Data.ID,
                    bonus = mallCard.Data.Bonus,
                    userID = mallCard.Data.UID,
                    mallCard.Data.CardTitle,
                    mallCard.Data.Mobile,
                    mallCardID = mallCard.Data.ID,
                    mallCard.Data.CardNo,
                    CreateTime = mallCard.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ApplyTime = mallCard.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    mallCard.Data.MallID,
                    UserName = userInfo?.Data?.UserName
                });
            }
            else
            {
                return Json(new { success = false, err = "该会员卡号/手机号不存在" });
            }
        }


        /// <summary>
        /// 授权地址
        /// </summary>
        /// <param name="ssourl"></param>
        /// <param name="mpurl"></param>
        /// <returns></returns>
        public async Task<ActionResult> Auth(string sso,string mp)
        {
            // http://custom1.mp-t.mallcoo.cn/service/auth?sso=http%3a%2f%2fwww.baidu.com%3fredirect%3d&mp=https%3a%2f%2fmp.mallcoo.cn%3fticket%3d
            // 获取ticket
            var ticket_res = await Mc.Custom.Client.APIClient.GetInstance.XCGetMPSinglePointTicket(new ClientApp.Service.ContractModel.XC.GetMPSinglePointTicketRequest { 
                AccountID = Mc.Util.GUDIHelper.GetBy6(),
                Expires = 1
            });
            mp += ticket_res.Data;
            return Redirect(HttpUtility.UrlDecode(sso) + HttpUtility.UrlEncode(mp));
        }

        public async Task<ActionResult> ZolNaTemp(string ticket, string auth)
        {
            var userName = "";
            await Mc.Custom.Client.APIClient.GetInstance.SetRedisData(new ClientApp.Service.ContractModel.RedisRequest
            {
                Key = "ZolNaTicket_" + ticket,
                Minutes = 60,
                Value = userName
            });
            var name = HttpContext.User.Identity?.Name;//Current.User.Identity.Name
            //return Redirect(auth+"?ticket="+ ticket);
            // 获取ticket
            return Content(name);
        }
    }
}