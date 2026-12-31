using Mc.Custom.Entity.Discount;
using Mc.Custom.MP.Business;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class DiscountController : BaseController
    {
        // GET: Discount 卡等级 折扣配置页面
        public async Task<ActionResult> Config(long mallid = 10232)
        {
            ViewBag.MallID = mallid;
            var discountConfig = await DiscountConfigBusiness.GetConfig(mallid);
            if (discountConfig == null)
            {
              var response =  await GetMallMemberCardLevel(mallid);
                if (response != null)
                {
                    var cardlist = response;
                    return View(cardlist);
                }
            }
            return View(discountConfig);
        }
        /// <summary>
        /// 商户参加卡等级折扣配置
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<ActionResult> ShopConfig(long mallid = 10232)
        {
            ViewBag.MallID = mallid;
            var discountConfig = await DiscountConfigBusiness.GetConfig(mallid);
            if (discountConfig == null)
            {
                var response = await GetMallMemberCardLevel(mallid);
                if (response != null)
                {
                    var cardlist = response;
                    return View(cardlist);
                }
            }
            return View(discountConfig);
        }

        [HttpPost]
        public async Task<DiscountConfig> GetMallMemberCardLevel(long mallId)
        {

            var cardLevelList = new DiscountConfig();
            var cardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId
            });

            if (cardResult.Code == 1 && cardResult.Data != null)
            {
                cardLevelList.CardDiscountList = cardResult.Data.Select(e => new CardDiscountConfig
                {
                    CardID = e.ID,
                    CardTitle = e.Title,
                    CardCode = e.Code,
                    CardLevel = (int)e.CardLevel
                }).ToList();

                cardLevelList.MallID = mallId;
                return cardLevelList;
            }
            return null;

        }

        [HttpPost]
        public async Task<JsonResult> GetMemberCardConfig(long mallId)
        {

            var cardLevelList = new DiscountConfig();
            var cardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId
            });

            if (cardResult.Code == 1 && cardResult.Data != null)
            {
                cardLevelList.CardDiscountList = cardResult.Data.Select(e => new CardDiscountConfig
                {
                    CardID = e.ID,
                    CardTitle = e.Title,
                    CardCode = e.Code,
                    CardLevel = (int)e.CardLevel
                }).ToList();

                cardLevelList.MallID = mallId;

                return Json(new { success = true, data = cardLevelList });
            }

            return Json(new { success = false, err = "未配置卡等级信息" });

        }

        /// <summary>
        /// 保存折扣率配置
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomArticleEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveCardConfig(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.Discount.DiscountConfig>(postData);
                if (sumbited != null && sumbited.CardDiscountList != null && sumbited.CardDiscountList.Count > 0)
                {
                    var newArr = sumbited.CardDiscountList.GroupBy(x => x.CardID).Where(g => g.Count() > 1).Select(y => y.Key).ToList();
                    if (newArr.Count > 0)
                    {
                        return Json(new { success = false, message = "操作失败，不可多次设置同一卡级折扣" });
                    }
                }

                if (sumbited.ID > 0)
                {
                    //    var article = await CustomMemberRightsBusiness.GetCustomMemberRightsById(sumbited.ID);
                    sumbited.UpdateTime = DateTime.Now;
                    await DiscountConfigBusiness.Update(sumbited);
                }
                else
               {
                    sumbited.Creator = Identity.CMSUser.Name;
                    sumbited.CreatorID = Identity.CMSUser.ID;
                    sumbited.CreateTime = DateTime.Now;

                    await DiscountConfigBusiness.Insert(sumbited);
                }

            return Json(new { success = true, aid = sumbited.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveCardShopConfig(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.Discount.DiscountConfig>(postData);
                //卡级ID 获取重复的卡ID列表
                var cardIDList = sumbited.CardDiscountList.GroupBy(x => x.CardID).Where(g => g.Count() > 1).Select(y => y.Key).ToList();

                if (cardIDList != null && cardIDList.Count > 0)
                {
                    foreach (var cardId in cardIDList)
                    {
                        var shopList = sumbited.CardDiscountList.Where(x => x.CardID == cardId).Select(x => x.ApprovalShopList).ToList();

                        var newShopList = new List<ApprovalShop>();
                        foreach (var shopItems in shopList)
                        {
                            foreach (var shopItem in shopItems)
                            {
                                newShopList.Add(shopItem);
                            }
                        }
                        if (newShopList.Count > 0)
                        {
                            var shopIdList = newShopList.GroupBy(x => x.ShopID).Where(g => g.Count() > 1).Select(y => y.Key).ToList();
                            if (shopIdList != null && shopIdList.Count > 0)
                            {
                                return Json(new { success = false, message = "同一卡级商户不能重复，请重新设置！" });
                            }
                        }
                    }

                }

                if (sumbited.ID > 0)
                {
                    //    var article = await CustomMemberRightsBusiness.GetCustomMemberRightsById(sumbited.ID);
                    sumbited.UpdateTime = DateTime.Now;
                    await DiscountConfigBusiness.Update(sumbited);
                }
                else
                {
                    sumbited.Creator = Identity.CMSUser.Name;
                    sumbited.CreatorID = Identity.CMSUser.ID;
                    sumbited.CreateTime = DateTime.Now;

                    await DiscountConfigBusiness.Insert(sumbited);
                }

                return Json(new { success = true, aid = sumbited.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


    }
}