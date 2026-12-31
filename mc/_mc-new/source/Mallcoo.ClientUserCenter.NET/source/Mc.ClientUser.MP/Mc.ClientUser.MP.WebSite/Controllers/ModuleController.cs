using Mallcoo.PMS.Client;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ViewModel;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Repository;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class ModuleController : BaseController
    {
        #region 仓储

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MemberCardConfigSNSRepo memberCardConfigSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ActionResult ShowShop(long? mallID)
        {
            if (!mallID.HasValue || mallID.Value <= 0)
            {
                mallID = Identity.MallID;
            }
            ViewBag.MallID = mallID;
            return View();
        }


        /// <summary>
        /// 通过商场ID查询商家数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<JsonResult> GetShopItem(long mallId)
        {
            var shopData = new ShopDataModel();
            // 商场业态
            var resultList = new List<ShopCommercial>();
            //商场下商户数据
            var shopList = new List<ShopSelModel>();
            var list = await shopRepo.GetShopList(mallId: mallId,"");
            if (list != null && list.Count > 0)
            {
                ShopCommercial commercialEn;
                ShopSelModel shopEn;
                foreach (var item in list)
                {
                    var shopCommEntity = resultList.Find(x => x.ID == item.CommercialTypeID);
                    if (shopCommEntity == null)
                    {
                        commercialEn = new ShopCommercial();
                        commercialEn.ID = item.CommercialTypeID;
                        commercialEn.Name = item.CommercialTypeName;
                        resultList.Add(commercialEn);
                    }
                    var selShop = shopList.Find(x => x.ID == item.ID);
                    if (selShop == null)
                    {
                        shopEn = new ShopSelModel();
                        shopEn.ID = item.ID;
                        shopEn.Name = item.Name;
                        shopEn.Logo = item.Logo;
                        shopEn.TypeID = item.CommercialTypeID;
                        shopList.Add(shopEn);
                    }
                }
            }
            shopData.data2 = resultList;
            shopData.data = shopList;

            return Json(new { data = shopData });

        }

    }
}