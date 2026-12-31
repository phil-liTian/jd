using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.WebSite.Filters;
using Mc.Mall.Code;
using Mc.Mobile.WebSite.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopController : BaseController
    {
        #region 列表
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            ViewBag.IsUseBlockMap = false;
            GetMallConfigRequest request = new GetMallConfigRequest();
            request.MallID = MallID;
            var res = Util.MallAPIClient.GetInstance.GetMallConfig(request);
            if (res != null && res.Code == 1 && res.Data != null)
            {
                ViewBag.IsUseBlockMap = res.Data.IsUseBlockMap;
            }
            return View();
        }

        /// <summary>
        /// 收藏列表
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult FavouriteList()
        {
            return View();
        }
        #endregion

        #region 详情
        /// <summary>
        /// 详情
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Detail(long id = 0)
        {
            ViewBag.NowTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            ViewBag.UID = await GetUID(); 
            //商户类型判断，如果是影院，则走其单独处理
            var getShopRequest = new Service.ContractModel.GetShopRequest()
            {
                ID = id,
                MallID = MallID
            };
            //剥离对影院的依赖，不再做影院特殊处理
            return View();

            #region 非“影院”类型的商户不做任何处理
            var shopTypeResponse = Util.MallAPIClient.GetInstance.GetShopTypeV2(getShopRequest);
            if (shopTypeResponse.Code != 1 || shopTypeResponse.Data != Enum.ShopType.Cinema)
            {
                return View();
            }
            #endregion

            #region 影院类型商户配置处理

            #region 基础数据获取及验证
            var request = new Movie.ClientApp.Service.ContractModel.GetMovieConfigRequest()
            {
                ShopID = id
            };
            var response = await Mc.Movie.Client.APIClient.GetInstance.GetMovieConfigAsync(request);
            if (response.Code != 1 || response.Data == null)
            {
                return View();
            }
            #endregion

            #region 数据处理
            //如果是外部链接，则直接跳转到该链接
            if (response.Data.ConfigType == Movie.Enum.ConfigType.OutLink && !string.IsNullOrEmpty(response.Data.OutLink))
            {
                return Redirect(response.Data.OutLink);
            }
            //如果不是外部链接，则处理相关数据
            ViewBag.MallCardTypeList = response.Data.MallCardTypeList;
            ViewBag.IsStateType = (int)response.Data.IsStateType;   //是否开通售票
            ViewBag.IsNeedCard = response.Data.IsNeedCard;  //是否有会员卡等级限制
            ViewBag.CinemaID = response.Data.PartnerMovieID; //
            #endregion

            #endregion

            return View();
        }
        #endregion

    }
}