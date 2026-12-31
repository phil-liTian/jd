using Gma.QrCodeNet.Encoding.DataEncodation;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.Entity.XTD;
using Mc.Custom.Enum.XTD;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Member;
using Mc.Custom.MP.WebSite.Models.XTD;
using Mc.Custom.MP.WebSite.Util;
using Mc.Gift.ClientApp.Service.ContractModel;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class XTDController : BaseController
    {
        private List<string> defaultBackgroundImg = new List<string>()
        {
            "sp_mall/6e/l8/75/53-0646-4ec7-8dfc-bff6cd10b43b.jpg",
            "sp_mall/60/la/74/a3-f766-4a23-be17-3667083673fd.jpg"
        };
        #region 首页配置
        // GET: xtd自定义组件
        [CheckPermission(PermissionList.XTD_CustomComponents)]
        public ActionResult CustomComponents(long mallId = 10069)
        {
            return View();
        }
        //获取单组件的详细内容
        [CheckPermission(PermissionList.XTD_CustomComponents)]
        public async Task<ActionResult> ComponentView(long mallId = 10069, string code = "新天地-小程序-首页-头部组件")
        {
            var components = await XTDBusiness.GetAsync(mallId, code);
            if (components == null)
            {
                components = new Entity.XTD.XTDComponents()
                {
                    ComponentCode = code,
                    MallID = mallId
                };
            }
            ViewBag.DefaultBackgroundImg = defaultBackgroundImg;
            return View(components);
        }
        /// <summary>
        /// 删除组件内容
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_CustomComponents)]
        public async Task<ActionResult> DelComponent(long mallId = 10069, string code = "")
        {
            if (string.IsNullOrEmpty(code))
            {
                return Json(new { success = false, err = "清空失败" });
            }
            else
            {
                var components = await XTDBusiness.GetAsync(mallId, code);
                if (components == null)
                {
                    return Json(new { success = false, err = "改组件内容不存在" });
                }
                components.UpdateTime = DateTime.Now;
                components.Updator = Identity.CMSUser.Name;
                components.UpdatorID = Identity.CMSUser.ID;
                components.IsDel = true;
                await XTDBusiness.Update(components);
                return Json(new { success = true });
            }

        }
        /// <summary>
        /// 编辑组件内容
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.XTD_CustomComponents)]
        public async Task<ActionResult> EditComponent(XTDComponentsModel model)
        {
            var components = await XTDBusiness.GetAsync(model.MallID, model.ComponentCode);
            if (components != null)//更新
            {
                components.ComponentContent = model.ComponentContent;
                components.UpdateTime = DateTime.Now;
                components.Updator = Identity.CMSUser.Name;
                components.UpdatorID = Identity.CMSUser.ID;
                await XTDBusiness.Update(components);
            }
            else
            {//添加
                components = new Entity.XTD.XTDComponents()
                {
                    IsDel = false,
                    MallID = model.MallID,
                    ComponentCode = model.ComponentCode,
                    ComponentContent = model.ComponentContent,
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    CreateTime = DateTime.Now,
                    Creator = Identity.CMSUser.Name,
                    CreatorID = Identity.CMSUser.ID,
                };
                await XTDBusiness.Insert(components);
            }
            return Json(new { success = true, err = $"操作成功" });
        }
        /// <summary>
        /// 获取团购信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> GetTuanListByIds(List<long> idList)
        {
            if (idList == null || idList.Count < 0)
            {
                return Json(new { success = false });
            }
            var tuanRes = await Tuan.Service.Client.APIClient.GetInstance.GetTuanListByIdsAsync(new Tuan.API.ContractModel.TuanList.GetTuanListByIdsRequest()
            {
                TuanIDList = idList
            });
            if (tuanRes.Code == 1 && tuanRes.Data.Tuans != null && tuanRes.Data.Tuans.Count > 0)
            {
                tuanRes.Data.Tuans = tuanRes.Data.Tuans.OrderBy(e =>
                {
                    var index = 0;
                    index = Array.IndexOf(idList.ToArray(), e.ID);
                    if (index != -1) { return index; }
                    else
                    {
                        return int.MaxValue;
                    }

                }).ToList();
                return Json(new { success = true, data = JsonConvert.SerializeObject(tuanRes.Data) });
            }
            else
            {
                return Json(new { success = false });
            }

        }
        /// <summary>
        /// 选择组件
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> SelectComponent(long mallId, string componentCode)
        {
            ViewBag.componentCode = componentCode;
            //ViewBag.Components = new Dictionary<string, string>()
            //{
            //    {"新天地-小程序-首页-头部组件","小程序-首页-头部组件"},
            //    {"新天地-小程序-首页-滚屏消息组件","小程序-首页-滚屏消息组件"},
            //    {"新天地-小程序-首页-直播组件","小程序-首页-直播组件"},
            //    {"新天地-小程序-首页-电商组件","小程序-首页-电商组件"},
            //    {"新天地-小程序-首页-iTiandi Go组件","小程序-首页-iTiandi Go组件"},
            //    {"新天地-小程序-首页-秒杀组件","小程序-首页-秒杀组件"},
            //    {"新天地-小程序-首页-商户组件","小程序-首页-商户组件"},
            //    {"新天地小程序悬浮图标","小程序-首页-悬浮图标"},
            //    {"新天地-h5-首页-Banner组件","H5-首页-Banner组件"},
            //    {"新天地-降级&积分清零组件","降级&积分清零组件"}
            //};
            var Components = await XTDBusiness.GetAsync(mallId, "XTD_Custom_Component");
            ViewBag.Components = new Dictionary<string, string>() { };
            if (!string.IsNullOrEmpty(Components.ComponentContent))
            {
                ViewBag.Components = JsonConvert.DeserializeObject<Dictionary<string, string>>(Components.ComponentContent);
            }
            ViewBag.UsedComponents = await XTDBusiness.GetComponentCodes(mallId);
            return View();
        }
        #endregion
        #region 团购定制
        // 团购页面配置列表
        [CheckPermission(PermissionList.XTD_Tuan)]
        public ActionResult TuanPageList(long mallId = 10296)
        {
            return View();
        }
        /// <summary>
        /// 团购页面配置列表视图
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_Tuan)]
        public async Task<ActionResult> TuanPageView(string jsFunc, long mallId = 10296, int pageIndex = 1, int pageSize = 10, string name = "")
        {
            var res = await XTDBusiness.GetXTDTuanConfigList(mallId, pageIndex, pageSize, name);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        /// <summary>
        /// 团购页面配置编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <pa
        /// ram name="cID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_Tuan)]
        public async Task<ActionResult> TuanPageEdit(long mallID = 10296, long id = 0)
        {
            ViewBag.MallID = mallID;
            var model = new XTDGrouponConfig()
            {
                MallID = mallID,
                CommonTuanShowType = CommonTuanShowType.Horizontal,
                GroupTuanShowType = GroupTuanShowType.Horizontal,
                FlashSale = new FlashSale()
                {
                    FlashTuanShowType = FlashTuanShowType.Horizontal
                }
            };
            if (id > 0)
            {
                model = await XTDBusiness.GetConfigById(mallID, id);
            }
            return View(model);
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.XTD_Tuan)]
        public async Task<ActionResult> DoEditTuanPage(XTDGrouponConfig model)
        {
            var config = await XTDBusiness.GetConfigById(model.MallID, model.ID);
            if (config != null)//更新
            {
                config.MallID = model.MallID;
                config.Status = model.Status;
                config.FlashSale = model.FlashSale;
                config.Name = model.Name;
                config.Title = model.Title;
                config.CommonTuanShowType = model.CommonTuanShowType;
                config.GroupTuanShowType = model.GroupTuanShowType;
                config.UpdateTime = DateTime.Now;
                config.Updator = Identity.CMSUser.Name;
                config.UpdatorID = Identity.CMSUser.ID;
                config.Status = model.Status;
                config.IsOpenDaySeckill = model.IsOpenDaySeckill;
                await XTDBusiness.Update(config);
            }
            else
            {//添加
                config = new Entity.XTD.XTDGrouponConfig()
                {
                    IsDel = false,
                    MallID = model.MallID,
                    Status = model.Status,
                    FlashSale = model.FlashSale,
                    Name = model.Name,
                    Title = model.Title,
                    CommonTuanShowType = model.CommonTuanShowType,
                    GroupTuanShowType = model.GroupTuanShowType,
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    CreateTime = DateTime.Now,
                    Creator = Identity.CMSUser.Name,
                    CreatorID = Identity.CMSUser.ID,
                    IsOpenDaySeckill = model.IsOpenDaySeckill
                };
                await XTDBusiness.Insert(config);
            }
            return Json(new { success = true, err = $"操作成功" });
        }
        /// <summary>
        /// 删除团购配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.XTD_Tuan)]
        public async Task<ActionResult> DeleteTuanConfig(long mallid, long id)
        {
            var config = await XTDBusiness.GetConfigById(mallid, id);
            if (config == null)
            {
                return Json(new { success = false, err = "该配置不存在" });
            }
            if (config.Status == PublishStatus.Publish)
            {
                return Json(new { success = false, err = "该配置处于已发布的状态" });
            }
            config.IsDel = true;
            await XTDBusiness.Update(config);
            return Json(new { success = true });
        }
        /// <summary>
        /// 
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.XTD_Tuan)]
        public async Task<ActionResult> PublishTuanConfig(long mallid, long id)
        {
            var config = await XTDBusiness.GetConfigById(mallid, id);
            if (config == null)
            {
                return Json(new { success = false, err = "该配置不存在" });
            }
            if (config.Status == PublishStatus.Publish)
            {
                return Json(new { success = false, err = "该配置处于已发布的状态" });
            }
            config.Status = PublishStatus.Publish;
            await XTDBusiness.Update(config);
            return Json(new { success = true });

        }
        #endregion
        #region  会员日

        /// <summary>
        /// 会员日配置列表
        /// </summary>
        [CheckPermission(PermissionList.XTD_VIPDay)]
        public ActionResult VIPDayConfig(long mallId = 10296)
        {
            return View();
        }
        /// <summary>
        /// 会员日配置列表视图
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_VIPDay)]
        public async Task<ActionResult> VIPDayConfigView(string jsFunc, long mallId = 10296, int pageIndex = 1, int pageSize = 10, string name = "")
        {
            var res = await XTDBusiness.GetVIPDataConfigList(mallId, pageIndex, pageSize, name);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        /// <summary>
        /// 编辑会员日配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_VIPDay)]
        public async Task<ActionResult> VIPDayConfigEdit(long mallId = 10296, long id = 0)
        {
            ViewBag.TemplateList = await XTDBusiness.GetAsync(0, "VIPConfigTemplate");
            ViewBag.MallID = mallId;
            var model = new XTDMemberDay()
            {
                MallID = mallId,
            };
            if (id > 0)
            {
                model = await XTDBusiness.GetVipConfigById(mallId, id);
                var giftIds = new List<long>();
                if (model.SeckillGift != null && model.SeckillGift.Gifts != null)
                {
                    giftIds.AddRange(model.SeckillGift.Gifts.Select(x => x.ID).ToList());
                }
                if (model.SuperBrand != null && model.SuperBrand.Brands != null)
                {
                    foreach (var item in model.SuperBrand.Brands)
                    {
                        giftIds.AddRange(item.Gifts.Select(x => x.ID).ToList());
                    }
                }
                if (model.ExcellentValue != null)
                {
                    giftIds.AddRange(model.ExcellentValue.Gifts.Select(x => x.ID).ToList());
                }
                giftIds = giftIds.Distinct().ToList();
                var giftsRes = await Mc.Gift.Client.APIClient.GetInstance.GetGiftInfosByGiftInfoIdLst(new Gift.ClientApp.Service.ContractModel.GiftInfoListByGiftInfoIdLstRequest()
                {
                    MallID = mallId,
                    GiftInfoIdLst = giftIds
                });
                if (giftsRes.Code == 1)
                {
                    foreach (var item in giftsRes.Data)
                    {
                        if (model.SeckillGift != null && model.SeckillGift.Gifts != null)
                        {
                            foreach (var giftItem in model.SeckillGift.Gifts)
                            {
                                if (giftItem.ID == item.ID)
                                {
                                    giftItem.Name = item.Name;
                                    giftItem.Bonus = item.Bonus;
                                }
                            }
                        }
                        if (model.SuperBrand != null && model.SuperBrand.Brands != null)
                        {
                            foreach (var brandItem in model.SuperBrand.Brands)
                            {
                                foreach (var giftItem in brandItem.Gifts)
                                {
                                    if (giftItem.ID == item.ID)
                                    {
                                        giftItem.Name = item.Name;
                                        giftItem.Bonus = item.Bonus;
                                    }
                                }
                            }
                        }
                        if (model.ExcellentValue != null)
                        {
                            foreach (var giftItem in model.ExcellentValue.Gifts)
                            {
                                if (giftItem.ID == item.ID)
                                {
                                    giftItem.Name = item.Name;
                                    giftItem.Bonus = item.Bonus;
                                }

                            }
                        }
                    }
                }
            }
            return View(model);
        }
        /// <summary>
        /// 编辑会员日配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_VIPDay)]
        public async Task<ActionResult> VIPDayConfigEditV3(long mallId = 10296, long id = 0)
        {
            ViewBag.TemplateList = await XTDBusiness.GetAsync(0, "VIPConfigTemplate");
            ViewBag.MallID = mallId;
            var model = new XTDMemberDay()
            {
                MallID = mallId,
            };
            if (id > 0)
            {
                model = await XTDBusiness.GetVipConfigById(mallId, id);
                var pageContentList = model.PageContent ?? new List<PageContentItem>();
                var giftIds = new List<long>();
                foreach (var item in pageContentList)
                {
                    giftIds.AddRange(GetGiftIDList(item.Key, item.Content));
                }
                giftIds = giftIds.Distinct().ToList();
                var giftsRes = await Mc.Gift.Client.APIClient.GetInstance.GetGiftInfosByGiftInfoIdLst(new Gift.ClientApp.Service.ContractModel.GiftInfoListByGiftInfoIdLstRequest()
                {
                    MallID = mallId,
                    GiftInfoIdLst = giftIds
                });
                if (giftsRes.Code == 1 && giftsRes.Data != null && giftsRes.Data.Count > 0)
                {
                    foreach (var item in pageContentList)
                    {
                        item.Content = HandleGifts(item.Key, item.Content, giftsRes.Data);
                    };
                }
            }
            return View(model);
        }
        /// <summary>
        /// 获取IDList
        /// </summary>
        /// <returns></returns>
        private static List<long> GetGiftIDList(MemberDayModule Key, string obj)
        {
            var idList = new List<long>();
            if (string.IsNullOrEmpty(obj))
            {
                return idList;
            }
            switch (Key)
            {
                case MemberDayModule.SeckillGift:
                    var seckillGift = JsonConvert.DeserializeObject<SeckillGift>(obj);
                    if (seckillGift.Gifts != null)
                    {
                        foreach (var giftItem in seckillGift.Gifts)
                        {
                            idList.Add(giftItem.ID);
                        }
                    }
                    break;
                case MemberDayModule.SuperBrand:
                    var superBrand = JsonConvert.DeserializeObject<SuperBrand>(obj);
                    if (superBrand.Brands != null)
                    {
                        foreach (var brandItem in superBrand.Brands)
                        {
                            if (brandItem.Gifts != null)
                            {
                                foreach (var giftItem in brandItem.Gifts)
                                {
                                    idList.Add(giftItem.ID);
                                }
                            }
                        }
                    }
                    break;
                case MemberDayModule.ExcellentValue:
                    var excellentValue = JsonConvert.DeserializeObject<ExcellentValue>(obj);
                    if (excellentValue.Gifts != null)
                    {
                        foreach (var giftItem in excellentValue.Gifts)
                        {
                            idList.Add(giftItem.ID);
                        }
                    }
                    break;
                case MemberDayModule.GraphicTemplate:
                    break;
                default:
                    break;
            }
            return idList;
        }
        /// <summary>
        /// 处理礼品数据
        /// </summary>
        private static string HandleGifts(MemberDayModule Key, string obj, List<GiftInfoModel> gifts)
        {
            var content = "";
            if (string.IsNullOrEmpty(obj))
            {
                return content;
            }
            switch (Key)
            {
                case MemberDayModule.SeckillGift:
                    var seckillGift = JsonConvert.DeserializeObject<SeckillGift>(obj);
                    if (seckillGift.Gifts != null)
                    {
                        foreach (var giftItem in seckillGift.Gifts)
                        {
                            ConvertGift(giftItem, gifts);
                        }
                    }
                    content = JsonConvert.SerializeObject(seckillGift);
                    break;
                case MemberDayModule.SuperBrand:
                    var superBrand = JsonConvert.DeserializeObject<SuperBrand>(obj);
                    if (superBrand.Brands != null)
                    {
                        foreach (var brandItem in superBrand.Brands)
                        {
                            if (brandItem.Gifts != null)
                            {
                                foreach (var giftItem in brandItem.Gifts)
                                {
                                    ConvertGift(giftItem, gifts);
                                }
                            }
                        }
                    }
                    content = JsonConvert.SerializeObject(superBrand);
                    break;
                case MemberDayModule.ExcellentValue:
                    var excellentValue = JsonConvert.DeserializeObject<ExcellentValue>(obj);
                    if (excellentValue.Gifts != null)
                    {
                        foreach (var giftItem in excellentValue.Gifts)
                        {
                            ConvertGift(giftItem, gifts);
                        }
                    }
                    content = JsonConvert.SerializeObject(excellentValue);
                    break;
                case MemberDayModule.GraphicTemplate:
                    content = obj;
                    break;
                default:
                    content = obj;
                    break;
            }
            return content;
        }
        /// <summary>
        ///处理礼品
        /// </summary>
        private static void ConvertGift(GiftItem giftItem, List<GiftInfoModel> gifts)
        {
            var gift = gifts.FirstOrDefault(o => o.ID == giftItem.ID);
            if (gift == null) { return; }
            giftItem.Bonus = gift.Bonus;
            giftItem.Name = gift.Name;
            giftItem.PayMoney = gift.PayMoney;
            giftItem.PayType = gift.PayType;
        }
        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.XTD_VIPDay)]
        public async Task<ActionResult> DoVIPDayConfigEdit(XTDMemberDay model)
        {
            var config = await XTDBusiness.GetVipConfigById(model.MallID, model.ID);
            if (config != null)//更新
            {
                config.MallID = model.MallID;
                config.Status = model.Status;
                config.Name = model.Name;
                config.Title = model.Title;
                config.HeadPicture = model.HeadPicture;
                config.StartTime = model.StartTime;
                config.EndTime = model.EndTime;
                config.SeckillGift = model.SeckillGift;
                config.SuperBrand = model.SuperBrand;
                config.ExcellentValue = model.ExcellentValue;
                config.Recommendeds = model.Recommendeds;
                config.TemplateCode = model.TemplateCode;
                config.UpdateTime = DateTime.Now;
                config.Updator = Identity.CMSUser.Name;
                config.UpdatorID = Identity.CMSUser.ID;
                await XTDBusiness.updateVipConfig(config);
            }
            else
            {//添加
                config = new Entity.XTD.XTDMemberDay()
                {
                    IsDel = false,
                    MallID = model.MallID,
                    Status = model.Status,
                    Name = model.Name,
                    Title = model.Title,
                    HeadPicture = model.HeadPicture,
                    StartTime = model.StartTime,
                    EndTime = model.EndTime,
                    SeckillGift = model.SeckillGift,
                    SuperBrand = model.SuperBrand,
                    ExcellentValue = model.ExcellentValue,
                    Recommendeds = model.Recommendeds,
                    TemplateCode = model.TemplateCode,
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    CreateTime = DateTime.Now,
                    Creator = Identity.CMSUser.Name,
                    CreatorID = Identity.CMSUser.ID,
                    PageContent = new List<PageContentItem>(),
                };
                await XTDBusiness.insertVipConfig(config);
            }
            return Json(new { success = true, err = $"操作成功" });
        }
        /// <summary>
        /// 保存//新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.XTD_VIPDay)]
        public async Task<ActionResult> DoVIPDayConfigEditV3(XTDMemberDay model)
        {
            var config = await XTDBusiness.GetVipConfigById(model.MallID, model.ID);
            if (config != null)//更新
            {
                config.MallID = model.MallID;
                config.Status = model.Status;
                config.Name = model.Name;
                config.Title = model.Title;
                config.HeadPicture = model.HeadPicture;
                config.StartTime = model.StartTime;
                config.EndTime = model.EndTime;
                config.TemplateCode = model.TemplateCode;
                config.UpdateTime = DateTime.Now;
                config.Updator = Identity.CMSUser.Name;
                config.UpdatorID = Identity.CMSUser.ID;
                config.Status = model.Status;
                config.PageContent = model.PageContent;
                await XTDBusiness.updateVipConfig(config);
            }
            else
            {//添加
                config = new Entity.XTD.XTDMemberDay()
                {
                    IsDel = false,
                    MallID = model.MallID,
                    Status = model.Status,
                    Name = model.Name,
                    Title = model.Title,
                    HeadPicture = model.HeadPicture,
                    StartTime = model.StartTime,
                    EndTime = model.EndTime,
                    TemplateCode = model.TemplateCode,
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    CreateTime = DateTime.Now,
                    Creator = Identity.CMSUser.Name,
                    CreatorID = Identity.CMSUser.ID,
                    PageContent = model.PageContent,
                };
                await XTDBusiness.insertVipConfig(config);
            }
            return Json(new { success = true, err = $"操作成功" });
        }
        /// <summary>
        /// 发布会员日配置
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.XTD_VIPDay)]
        public async Task<ActionResult> PublishVIPDayConfig(long mallid, long id)
        {
            var config = await XTDBusiness.GetVipConfigById(mallid, id);
            if (config == null)
            {
                return Json(new { success = false, err = "该配置不存在" });
            }
            if (config.Status == PublishStatus.Publish)
            {
                return Json(new { success = false, err = "该配置处于已发布的状态" });
            }
            config.Status = PublishStatus.Publish;
            await XTDBusiness.updateVipConfig(config);
            return Json(new { success = true });

        }
        #endregion

        #region 收集信息
        /// <summary>
        /// 收集信息配置list
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_AncillaryInfoGathering)]
        public ActionResult AncillaryInfoSettingList(long mallid)
        {
            return View();
        }
        /// <summary>
        /// 数据
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_AncillaryInfoGathering)]
        public async Task<ActionResult> AncillaryInfoSettingListView(string jsFunc, long mallid, string title, int pageIndex = 1, int pageSize = 10)
        {
            var res = await XTDBusiness.GetAncillaryInfoSettingList(mallid, pageIndex, pageSize, title);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        /// <summary>
        ///编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_AncillaryInfoGathering)]
        public async Task<ActionResult> AncillaryInfoSettingEdit(long mallid, long id = 0)
        {
            ViewBag.mallcardsetting = new List<InfoFieldsSetting>()
            {
                new InfoFieldsSetting(){
                   Name="ChildName",
                   ShowName="子女姓名",
                   Type=InfoFieldsType.Text,
                   PlaceHolder="请输入子女姓名"
                },
                 new InfoFieldsSetting(){
                   Name="ChildGender",
                   ShowName="子女性别",
                   PlaceHolder="请选择性别"
                },
                new InfoFieldsSetting(){
                   Name="ChildBirthday",
                   ShowName="子女生日",
                   PlaceHolder="请输入子女生日",
                   Type=InfoFieldsType.Datepicker
                },
                new InfoFieldsSetting(){
                   Name="ChildAge",
                   PlaceHolder="请输入子女年龄",
                   ShowName="子女年龄",
                },
                new InfoFieldsSetting(){
                   Name="ChildHeadImg",
                   ShowName="子女头像",
                   Type=InfoFieldsType.Image,
                   PlaceHolder="添加子女照片",
                },
                new InfoFieldsSetting(){
                   Name="PetName",
                   ShowName="宠物昵称",
                   PlaceHolder="请输入宠物昵称",
                },
                  new InfoFieldsSetting(){
                   Name="PetGender",
                   ShowName="宠物性别",
                   PlaceHolder="请选择宠物性别",
                },
                  new InfoFieldsSetting(){
                   Name="PetHeadImg",
                   ShowName="宠物头像",
                    Type=InfoFieldsType.Image,
                   PlaceHolder="添加宠物照片",
                },
                  new InfoFieldsSetting(){
                   Name="PetBirthday",
                   ShowName="宠物生日",
                   Type=InfoFieldsType.Datepicker,
                   PlaceHolder="请选择宠物生日",
                } ,
                  new InfoFieldsSetting(){
                   Name="PetBreed",
                   ShowName="宠物品种",
                   PlaceHolder="请选择宠物品种",
                } ,
                  new InfoFieldsSetting(){
                   Name="PetWeight",
                   ShowName="宠物体重",
                   PlaceHolder="请输入宠物体重",
                },
                  new InfoFieldsSetting(){
                   Name="PetIsSterilization",
                   ShowName="是否绝育",
                   PlaceHolder="请选择是否绝育",
                },
                new InfoFieldsSetting(){
                   Name="Remark1",
                   ShowName="备用字段1",
                   PlaceHolder="请输入备用字段1",
                },new InfoFieldsSetting(){
                   Name="Remark2",
                   ShowName="备用字段2",
                   PlaceHolder="请输入备用字段2",
                },new InfoFieldsSetting(){
                   Name="Remark3",
                   ShowName="备用字段3",
                    PlaceHolder="请输入备用字段3",
                },new InfoFieldsSetting(){
                   Name="Remark4",
                   ShowName="备用字段4",
                   PlaceHolder="请输入备用字段4",
                }
            };
            var setting = await XTDBusiness.GetInfoSetting(mallid, id);
            if (setting != null && setting.IsAddTag && setting.MemberTagID > 0)
            {
                var mallMemberTags = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagListAsync(new ClientUser.Service.ContractModel.GetMemberTagListRequest
                {
                    MallID = mallid,
                });

                if (mallMemberTags.Code == 1 && mallMemberTags.Data != null && mallMemberTags.Data.Count > 0)
                {
                    var selectMemberTag = mallMemberTags.Data.Where(x => x.ID == setting.MemberTagID)?.FirstOrDefault();
                    if (selectMemberTag != null)
                    {

                        setting.MemberTagName = selectMemberTag.TagName;
                    }
                }
            }
            return View(setting);
        }

        /// <summary>
        /// 保存编辑
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.XTD_AncillaryInfoGathering)]
        public async Task<ActionResult> doAncillaryInfoSettingEdit(XTDAncillaryInfoSetting model)
        {
            var setting = await XTDBusiness.GetInfoSetting(model.MallID, model.ID);
            if (setting == null)
            { //新增
                model.UpdateTime = DateTime.Now;
                model.Updator = Identity.CMSUser.Name;
                model.UpdatorID = Identity.CMSUser.ID;
                model.CreateTime = DateTime.Now;
                model.Creator = Identity.CMSUser.Name;
                model.CreatorID = Identity.CMSUser.ID;
            }
            else
            {
                model.CreateTime = setting.CreateTime;
                model.Creator = setting.Creator;
                model.CreatorID = setting.CreatorID;
                model.UpdateTime = DateTime.Now;
                model.Updator = Identity.CMSUser.Name;
                model.UpdatorID = Identity.CMSUser.ID;
                model.IsDel = setting.IsDel;
            }
            var resule = await XTDBusiness.EditInfoSetting(model);
            return Json(new { success = resule.Item1, err = resule.Item2 });
        }

        /// <summary>
        /// 信息收集详情
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_AncillaryInfoGathering)]
        public ActionResult AncillaryInfoList(long mallid, long sid = 0)
        {
            ViewBag.sID = sid;
            return View();
        }

        /// <summary>
        /// 信息收集视图
        /// </summary>
        /// <param name="jsFunc"></param>
        /// <param name="mallid"></param>
        /// <param name="sid"></param>
        /// <param name="UID"></param>
        /// <param name="Mobile"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_AncillaryInfoGathering)]
        public async Task<ActionResult> AncillaryInfoListView(string jsFunc, long mallid, long sid, long? UID, string Mobile, DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10)
        {

            var res = await XTDBusiness.GetAncillaryInfoList(mallid, sid, pageIndex, pageSize, UID, Mobile, StartTime, EndTime);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            var setting = await XTDBusiness.GetInfoSetting(mallid, sid);
            if (setting == null)
            {
                ViewBag.fieldSetting = new List<InfoFieldsSetting>();
            }
            else {
                ViewBag.fieldSetting = setting.InfoFieldsSetting;
            }
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="jsFunc"></param>
        /// <returns></returns>
        public async Task<ActionResult> ExportAncillaryInfoList(long mallid, long sid, long? UID, string Mobile, DateTime? StartTime, DateTime? EndTime) {
            #region 直接下载
            try
            {
                var res = await XTDBusiness.GetAncillaryInfoList(mallid, sid, UID, Mobile, StartTime, EndTime);
                var setting = await XTDBusiness.GetInfoSetting(mallid, sid);
                var fieldSetting = new List<InfoFieldsSetting>();
                if (setting != null)
                {
                    fieldSetting = setting.InfoFieldsSetting;
                }
                using (var stream = new ExportUtil().Export(GetAncillaryInfoDataTable(res, fieldSetting)))
                {
                    var fileName = string.Format("用户信息收集记录_{0}_{1}.xlsx", sid, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        public DataTable GetAncillaryInfoDataTable(List<XTDAncillaryInfo> list, List<InfoFieldsSetting> fieldSetting)
        {

            DataTable dt = new DataTable();

            dt.Columns.Add("提交时间", typeof(string));
            dt.Columns.Add("用户ID", typeof(string));
            dt.Columns.Add("标签", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            foreach (var item in fieldSetting)
            {
                dt.Columns.Add(item.ShowName, typeof(string));
            }
            if (list != null)
            {
                foreach (var item in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["提交时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["用户ID"] = item.UID;
                    dr["标签"] = $"{item.MemberTagName}{(item.MemberTagID.HasValue ? "【" + item.MemberTagID.Value + "】" : "")}";
                    dr["手机号"] = item.Mobile;
                    foreach (var stitem in fieldSetting)
                    {
                        var value = "";
                        Type Ts = item.GetType();
                        object o = Ts.GetProperty(stitem.Name).GetValue(item, null);
                        value = Convert.ToString(o);
                        switch (stitem.Type)
                        {
                            case Mc.Custom.Enum.XTD.InfoFieldsType.Text:
                                break;
                            case Mc.Custom.Enum.XTD.InfoFieldsType.Dropdownbox:
                                var options = GetOptions(stitem.Options);
                                if (options == null || options.Count <= 0)
                                {
                                    value = "";
                                }
                                else
                                {
                                    var selectOption = options.FirstOrDefault(x => x.ID == value);
                                    if (selectOption == null)
                                    {
                                        value = "";
                                    }
                                    else
                                    {

                                        value = selectOption.Name;
                                    }
                                }
                                break;
                            case Mc.Custom.Enum.XTD.InfoFieldsType.Datepicker:
                                try
                                {
                                    if (string.IsNullOrEmpty(value))
                                    {
                                        value = "";
                                    }
                                    else
                                    {
                                        DateTime dtime = DateTime.Parse(value);
                                        value = dtime.ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                }
                                catch (Exception)
                                {

                                    value = "";
                                }
                                break;
                            case Mc.Custom.Enum.XTD.InfoFieldsType.Image:
                                if (string.IsNullOrEmpty(value))
                                {
                                    value = "";
                                }
                                else
                                {
                                    value = CommonBLL.GetImgUrl(value);
                                }
                                break;
                            case Mc.Custom.Enum.XTD.InfoFieldsType.Number:
                                break;
                            default:
                                break;
                        }
                        dr[stitem.ShowName] = value;
                    }
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
        /// <summary>
        /// 获取选项
        /// </summary>
        /// <param name="optionStr"></param>
        /// <returns></returns>
        public static List<OptionsModel> GetOptions(string optionStr)
        {
            var result = new List<OptionsModel>();
            try
            {
                if (string.IsNullOrEmpty(optionStr))
                {
                    return result;
                }
                else
                {
                    var options = optionStr.Split(',');
                    for (int i = 0; i < options.Count(); i++)
                    {
                        var itemStr = options[i];
                        if (string.IsNullOrEmpty(itemStr))
                        {
                            continue;
                        }
                        var items = itemStr.Split(':');
                        if (items.Length == 1)
                        {
                            result.Add(new OptionsModel()
                            {
                                ID = i.ToString(),
                                Name = items[0]
                            });
                        }
                        else if (items.Length > 1)
                        {
                            result.Add(new OptionsModel()
                            {
                                ID = items[0],
                                Name = items[1]
                            });
                        }
                    }
                    return result;
                }
            }
            catch
            {

                return result;
            }
        }
        #endregion
        #region 选择标签(单选)
        /// <summary>
        /// 选择标签
        /// </summary>
        /// <returns></returns>
        public ActionResult SelectMemberTagView()
        {

            return View();
        }
        /// <summary>
        /// 获取标签
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isShowGroup"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetMallTags(long mallID, bool isShowGroup = false)
        {
            var response = new MallMemberTagModel();
            var mallMemberTags = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagListAsync(new ClientUser.Service.ContractModel.GetMemberTagListRequest
            {
                MallID = mallID,
            });

            if (mallMemberTags.Code == 1)
            {
                List<CTag> tagList = mallMemberTags.Data.Select(e =>
                {
                    return new CTag
                    {
                        ID = e.ID.ToString(),
                        Name = e.TagName,
                        TypeID = 1
                    };
                }).ToList();
                response.data.AddRange(tagList);

                response.data2.Add(new TypeModel()
                {
                    ID = 1,
                    Name = "会员标签",
                });
            }

            return Json(new { success = true, data = response });
        }

        #endregion

        #region 车场配置
        /// <summary>
        /// 车场列表页
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ParkingPlace)]
        public ActionResult ParkList(long mallid)
        {
            return View();
        }
        /// <summary>
        /// 车场首页视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ParkingPlace)]
        public async Task<ActionResult> ParkListView(string jsFunc, long mallid, string parkName, Status? status, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await XTDBusiness.GetParkList(mallid, parkName, status, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ParkingPlace)]
        public async Task<ActionResult> EditPark(long mallid, long id = 0)
        {
            if (id <= 0)
            {
                return View(new XTDParkExtend() { MallID = mallid });
            }
            else
            {
                var park = await XTDBusiness.GetParkExtend(mallid, id);
                if (park == null)
                {
                    return View(new XTDParkExtend() { MallID = mallid });
                }
                else
                {

                    return View(park);
                }
            }
        }
        /// <summary>
        /// 确定编辑
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.XTD_ParkingPlace)]
        public async Task<ActionResult> DoEditPark(XTDParkExtend extend)
        {
            extend.UpdateTime = DateTime.Now;
            extend.Updator = Identity.CMSUser.Name;
            extend.UpdatorID = Identity.CMSUser.ID;
            if (extend.ID > 0)
            {
                var update = await XTDBusiness.UpdateParkExtend(extend);
                return Json(new { success = update });
            }
            else
            {
                extend.CreateTime = extend.UpdateTime;
                extend.CreatorID = extend.UpdatorID;
                extend.Updator = extend.Updator;
                await XTDBusiness.InsertParkExtend(extend);
            }
            return Json(new { success = true });
        }
        /// <summary>
        /// 更新状态
        /// </summary>
        [CheckPermission(PermissionList.XTD_ParkingPlace)]
        public async Task<ActionResult> UpdateParkExtendStatus(long mallid, long id, Status status)
        {
            var res = await XTDBusiness.UpdateParkExtendStatus(mallid, id, status, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(new { success = res });
        }
        #endregion

        #region 礼品全局配置
        /// <summary>
        //积分换礼全局配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_GiftConfig)]
        public async Task<ActionResult> GiftConfig(long mallid)
        {
            var configStr = await XTDBusiness.GetGiftConfig(mallid);
            var result = new GiftConfigModel();
            var ids = new List<long>();
            if (configStr.IconList != null)
            {
                result.IconList = new List<Models.XTD.IconItem>();
                foreach (var item in configStr.IconList)
                {
                    result.IconList.Add(new Models.XTD.IconItem()
                    {
                        ID = item.ID,
                        Title = item.Title,
                        Photo = item.Photo,
                        Url = item.Url,
                        Type = item.Type,
                        gifts = item.Ids?.Select(x => new Models.XTD.GiftModel()
                        {
                            ID = x,
                            Name = ""
                        }).ToList() ?? new List<Models.XTD.GiftModel>()
                    });
                    if (item.Ids != null)
                    {
                        ids.AddRange(item.Ids);
                    }
                }
            }
            if (configStr.FocusPhotoList != null)
            {
                result.FocusPhotoList = new List<ContentModel>();
                foreach (var item in configStr.FocusPhotoList)
                {
                    result.FocusPhotoList.Add(new Models.XTD.ContentModel()
                    {
                        Title = item.Title,
                        Photo = item.Photo,
                        Url = item.Url,
                    });
                }
            }
            ids = ids.Distinct().ToList();
            var giftsRes = await Mc.Gift.Client.APIClient.GetInstance.GetGiftInfosByGiftInfoIdLst(new Gift.ClientApp.Service.ContractModel.GiftInfoListByGiftInfoIdLstRequest()
            {
                MallID = mallid,
                GiftInfoIdLst = ids
            });
            if (giftsRes.Code == 1 && giftsRes.Data != null && giftsRes.Data.Count >= 0)
            {
                var data = giftsRes.Data;
                if (result.IconList != null)
                {
                    foreach (var item in result.IconList)
                    {
                        if (item.gifts != null)
                        {
                            foreach (var giftItem in item.gifts)
                            {
                                var gift = data.Find(x => x.ID == giftItem.ID);
                                if (gift != null)
                                {
                                    giftItem.Name = gift.Name;
                                }
                            }

                        }
                    }

                }
            }
            return View(result);
        }
        /// <summary>
        /// 保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.XTD_GiftConfig)]
        public async Task<ActionResult> SaveGiftConfig(XTDGiftConfig model)
        {
            model.CreateTime = model.UpdateTime = DateTime.Now;
            model.Updator = model.Creator = Identity.CMSUser.Name;
            model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
            var result = await XTDBusiness.UpdateOrUpdateGiftConfig(model, WebConfig.SiteDomain_CustomM);
            return Json(new { success = result, err = $"操作成功" });
        }
        #endregion

        #region 商户同步后台
        /// <summary>
        /// 商户同步列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ShopSync)]
        public async Task<ActionResult> ShopSyncRecordList(long mallid)
        {
            ViewBag.ThirdPartyList = await XTDBusiness.GetThirdPartyInfoList(mallid);
            ViewBag.CategoryList = await XTDBusiness.GetMallCategoryList(mallid);
            ViewBag.BlockList = await XTDBusiness.GetBlockRelationShip(mallid);
            return View();
        }
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ShopSync)]
        public async Task<ActionResult> ShopSyncRecordListView(long mallid, string shopName, string shopCode, ShopSyncApprovalStatus status, string jsFunc, string mallCode, int? commercialTypeID, int? subCommercialTypeID, int pageIndex = 1, int pageSize = 10)
        {
            var res = await XTDBusiness.GetShopSyncRecordList(mallid, shopName, shopCode, status, mallCode, commercialTypeID, subCommercialTypeID, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            ViewBag.status = status;
            return View(res.Item1);
        }
        /// <summary>
        /// 审核通过
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ShopSync)]
        public async Task<ActionResult> XTDShopAuditPass(long mallid, long id, string shopName, int commercialTypeID, int subCommercialTypeID, string commercialTypeName, string subCommercialTypeName, string thirdPartyType, string thirdPartyID)
        {
            var result = await XTDBusiness.XTDShopAuditPass(mallid, id, shopName, commercialTypeID, subCommercialTypeID, commercialTypeName, subCommercialTypeName, thirdPartyType, thirdPartyID, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(new { success = result.Item1, message = result.Item2 });
        }
        /// <summary>
        ///驳回
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ShopSync)]
        public async Task<ActionResult> XTDShopReject(long mallid, long id, string remarks)
        {
            var result = await XTDBusiness.XTDShopReject(mallid, id, Identity.CMSUser.ID, Identity.CMSUser.Name, remarks);
            return Json(new { success = result.Item1, message = result.Item2 });
        }
        /// <summary>
        /// 绑定第三方
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ShopSync)]
        public async Task<ActionResult> BindThirdParty(long mallid, long id, string thirdPartyType, string thirdPartyID)
        {
            var result = await XTDBusiness.BindThirdParty(mallid, id, thirdPartyType, thirdPartyID, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(new { success = result.Item1, message = result.Item2 });
        }
        /// <summary>
        /// 变更业态
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="commercialTypeID"></param>
        /// <param name="subCommercialTypeID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ShopSync)]
        public async Task<ActionResult> ChangeShopCategory(long mallid, long id, int commercialTypeID, int subCommercialTypeID, string commercialTypeName, string subCommercialTypeName)
        {
            var result = await XTDBusiness.ChangeShopCategory(mallid, id, commercialTypeID, subCommercialTypeID, Identity.CMSUser.ID, Identity.CMSUser.Name, commercialTypeName, subCommercialTypeName);
            return Json(new { success = result.Item1, message = result.Item2 });
        }
        /// <summary>  
        /// 批量审核
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ShopSync)]
        public async Task<ActionResult> XTDBatchShopAuditPass(long mallid, List<long> ids)
        {
            var result = await XTDBusiness.XTDBatchShopAuditPass(mallid, ids, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(new { success = result.Item1, data = result.Item2 });
        }
        /// <summary>
        /// 批量驳回
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ShopSync)]
        public async Task<ActionResult> XTDBatchShopReject(long mallid, List<long> ids, string remarks)
        {
            var result = await XTDBusiness.XTDBatchShopReject(mallid, ids, Identity.CMSUser.ID, Identity.CMSUser.Name, remarks);
            return Json(new { success = result.Item1, data = result.Item2 });
        }
        #endregion

        #region  建行绑定用户
        /// <summary>
        /// 用户列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public ActionResult JHBankMemberList(long mallid)
        {

            return View();
        }
        /// <summary>
        /// 用户
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<ActionResult> JHBankMemberListView(long mallid, string openid, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await XTDBusiness.GetJHBankMemberList(mallid, openid, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
        #endregion

        #region 岭南天地预约车位
        /// <summary>
        /// 预约车位配置列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public ActionResult VIPParkingAreaList(long mallid)
        {
            return View();
        }
        /// <summary>
        /// 车位配置列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> VIPParkingAreaListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await XTDBusiness.GetVIPParkingAreaList(mallID, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
        /// <summary>
        /// 编辑车位配置
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> VIPParkingAreaEdit(long mallid, long id = 0)
        {
            var memberCardConfigList = new List<MemberCardConfigModel>();
            var cardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = mallid
            });
            if (cardConfigRes.Code == 1)
            {
                memberCardConfigList.AddRange(cardConfigRes.Data);
            }
            ViewBag.MemberCardConfigList = memberCardConfigList;
            var area = new XTDVIPParkingArea() { MallID = mallid };
            if (id > 0)
            {
                area = await XTDBusiness.GetXTDVIPParkingArea(id, mallid);
            }
            return View(area);
        }
        /// <summary>
        /// 编辑车位信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> UpdateVIPParkingArea(XTDVIPParkingArea area)
        {
            area.CreateTime = area.UpdateTime = DateTime.Now;
            area.Creator = area.Updator = Identity.CMSUser.Name;
            area.CreatorID = area.UpdatorID = Identity.CMSUser.ID;
            var update = await XTDBusiness.UpdateVIPParkingArea(area);
            return Json(new { success = update.Item1, msg = update.Item2 });
        }
        /// <summary>
        /// 预约列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> ReservationOrderList(long mallid)
        {
            var memberCardConfigList = new List<MemberCardConfigModel>();
            var cardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = mallid
            });
            if (cardConfigRes.Code == 1)
            {
                memberCardConfigList.AddRange(cardConfigRes.Data);
            }
            ViewBag.MemberCardConfigList = memberCardConfigList;
            return View();
        }
        /// <summary>
        /// 获取预约列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="userName"></param>
        /// <param name="mobile"></param>
        /// <param name="status"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="UserId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> ReservationOrderListView(
            long mallID, string plateNo, string userName,
            string mobile, XTDParkingReservationOrderStatus? status,
            DateTime? startTime, DateTime? endTime, long? userId, string jsFunc,
            int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await XTDBusiness.GetReservationOrderList(mallID, plateNo, userName, mobile, status, startTime, endTime, userId, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
        /// <summary>
        /// 取消预约
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> CancelReservation(long mallID, long orderId, string cancelReason)
        {
            var res = await XTDBusiness.CancelReservation(mallID, orderId, cancelReason, Identity.CMSUser.Name, Identity.CMSUser.ID);
            return Json(new { success = res.Item1, msg = res.Item2 });
        }
        /// <summary>
        /// 导出预约订单
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> ExportReservationOrder(long mallID, string plateNo, string userName,
            string mobile, XTDParkingReservationOrderStatus? status,
            DateTime? startTime, DateTime? endTime, long? UserId)
        {
            var listRet = await XTDBusiness.GetReservationOrderList(mallID, plateNo, userName, mobile, status, startTime, endTime, UserId, 0, 0);
            var order = listRet.Item1.Select(item => new ReservationOrderModel()
            {
                UserId = item.UserId,
                UserName = item.UserName,
                Mobile = item.Mobile,
                ReservationTime = item.ReservationTime,
                EnterTime = item.EnterTime,
                LeaveTime = item.LeaveTime,
                Status = item.Status,
                PlateNo = item.PlateNo
                //Operator = item.AdminOperation?.Operator,
                //OperatorID = item.AdminOperation?.OperatorID?.ToString() ?? ""
                //OperatorTime=
            });
            #region 直接下载
            try
            {
                using (var stream = ExportUtil.Export(listRet.Item1))
                {
                    var fileName = string.Format("机械车场订单{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }
        /// <summary>
        /// 获取日志
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> GetReservationOrderLog(long mallID, long orderId)
        {
            var log = await XTDBusiness.GetReservationOrderLog(mallID, orderId);

            var result = JsonConvert.SerializeObject(new { success = true, data = log }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }
        /// <summary>
        /// 获取预约规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> GetReservationRule(long mallID)
        {
            var res = await XTDBusiness.GetReservationRule(mallID);
            return Json(new { success = res.Item1,data= res.Item2, msg = res.Item3 });
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="reservationRule"></param>
        /// <param name="operatorName"></param>
        /// <param name="operatorID"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> UpdateReservationRule(XTDVIPParkingArea area)
        {
            bool hasSeniorPermission = CheckLoginUtil.IsHasPermission(PermissionList.XTD_ReservedParkingSpace_Senior);
            var res = await XTDBusiness.UpdateReservationRule(area, Identity.CMSUser.Name, Identity.CMSUser.ID, hasSeniorPermission);
            return Json(new { success = res.Item1, msg = res.Item2 });
        }

        [CheckPermission(PermissionList.XTD_ReservedParkingSpace)]
        public async Task<ActionResult> ManualEndParkingReservationOrder(long mallID, long orderId)
        {

            var res = await XTDBusiness.ManualEndParkingReservationOrder(mallID, orderId, Identity.CMSUser.Name, Identity.CMSUser.ID);
            return Json(new { success = res.Item1, msg = res.Item2 });
        }
        #endregion

        #region 绿色聚合页
        /// <summary>
        /// 绿色聚合页
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_GreenPolymerization)]
        public async Task<ActionResult> GreenPolymerization(long mallid)
        {
            var model = await XTDBusiness.GetXTDGreenPolymerizationByMallID(mallid);
            if (model == null) {
                model = new XTDGreenPolymerization()
                {
                    MallID = mallid
                };
            }
            return View(model);
        }
        /// <summary>
        /// 更新绿色聚合页配置
        /// </summary>
        /// <param name="greenPolymerization"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_GreenPolymerization)]
        public async Task<ActionResult> UpdateGreenPolymerization(XTDGreenPolymerization greenPolymerization)
        {
            greenPolymerization.UpdateTime = DateTime.Now;
            greenPolymerization.Updator = Identity.CMSUser.Name;
            greenPolymerization.UpdatorID = Identity.CMSUser.ID;
            greenPolymerization.CreateTime = greenPolymerization.UpdateTime;
            greenPolymerization.Creator = greenPolymerization.Updator;
            greenPolymerization.CreatorID = greenPolymerization.UpdatorID;
            var result = await XTDBusiness.UpdateXTDGreenPolymerization(greenPolymerization);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }
        #endregion

        #region 黑卡聚合页
        /// <summary>
        /// 黑卡聚合页
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_BlackCardPageConfig)]
        public async Task<ActionResult> BlackCardPageConfig(long mallId) {
            var components = await XTDBusiness.GetAsync(mallId, "XTD_BlackCard_Page_Config");
            if (components == null)
            {
                components = new Entity.XTD.XTDComponents()
                {
                    ComponentCode = "XTD_BlackCard_Page_Config",
                    MallID = mallId
                };
            }
            return View(components);
        }

        /// <summary>
        /// 更新黑卡聚合页配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [CheckPermission(PermissionList.XTD_BlackCardPageConfig)]
        public async Task<ActionResult> UpdateCardPageConfig(XTDComponentsModel model)
        {
            if (model.ComponentCode != "XTD_BlackCard_Page_Config") {
                return Json(new { success = false, err = $"参数异常，请刷新重试" });
            }
            var components = await XTDBusiness.GetAsync(model.MallID, model.ComponentCode);
            if (components != null)//更新
            {
                components.ComponentContent = model.ComponentContent;
                components.UpdateTime = DateTime.Now;
                components.Updator = Identity.CMSUser.Name;
                components.UpdatorID = Identity.CMSUser.ID;
                await XTDBusiness.Update(components);
            }
            else
            {//添加
                components = new Entity.XTD.XTDComponents()
                {
                    IsDel = false,
                    MallID = model.MallID,
                    ComponentCode = model.ComponentCode,
                    ComponentContent = model.ComponentContent,
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    CreateTime = DateTime.Now,
                    Creator = Identity.CMSUser.Name,
                    CreatorID = Identity.CMSUser.ID,
                };
                await XTDBusiness.Insert(components);
            }
            return Json(new { success = true, err = $"操作成功" });

        }
        #endregion

        #region 聚合页
        /// <summary>
        /// 聚合页
        /// </summary>
        /// <returns></returns>
        public ActionResult AggregatePage() {
            return View();
        }

       /// <summary>
       /// 聚合页详情
       /// </summary>
       /// <param name="mallId"></param>
       /// <param name="type">1:绿色聚合页，2：</param>
       /// <returns></returns>
        public async Task<ActionResult> AggregatePageView(long mallId,int type) 
        {
            ViewBag.type = type;
            if (type == 1)
            {
                var model = await XTDBusiness.GetXTDGreenPolymerizationByMallID(mallId);
                if (model == null)
                {
                    model = new XTDGreenPolymerization()
                    {
                        MallID = mallId
                    };
                }
                return View(model);
            }
            else if(type==2){
                var components = await XTDBusiness.GetAsync(mallId, "XTD_BlackCard_Page_Config");
                if (components == null)
                {
                    components = new Entity.XTD.XTDComponents()
                    {
                        ComponentCode = "XTD_BlackCard_Page_Config",
                        MallID = mallId
                    };
                }
                return View(components);
            }
            return View();
        }
        #endregion

        #region  卡等级规则配置
        /// <summary>
        /// 卡等级规则配置
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XTD_CardRuleConfig)]
        public async Task<ActionResult> CardRuleConfig(long mallId)
        {
            var cardConfigRes = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { 
              MallID=mallId
            }) ;
            if (cardConfigRes.Code == 1)
            {
                ViewBag.CardSetting = cardConfigRes.Data ?? new List<MemberCardConfigModel>();
            }
            else {
                ViewBag.CardSetting = new List<MemberCardConfigModel>();
            }
            var components = await XTDBusiness.GetAsync(mallId, "XTD_Card_Rule_Config");
            if (components == null)
            {
                components = new Entity.XTD.XTDComponents()
                {
                    ComponentCode = "XTD_Card_Rule_Config",
                    MallID = mallId
                };
            }
            //if(string.IsNullOrEmpty(components.ComponentContent)) {
            //    components.ComponentContent = Newtonsoft.Json.JsonConvert.SerializeObject(new List<Object>() { new { CardID = "", CardTitle="", CardPhoto = "", UpgradeRules = "", DegradationRules = ""} });
            //}
            return View(components);
        }

        /// <summary>
        /// 更新卡等级规则配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [CheckPermission(PermissionList.XTD_CardRuleConfig)]
        public async Task<ActionResult> UpdateCardRuleConfig(XTDComponentsModel model)
        {
            if (model.ComponentCode != "XTD_Card_Rule_Config")
            {
                return Json(new { success = false, err = $"参数异常，请刷新重试" });
            }
            var components = await XTDBusiness.GetAsync(model.MallID, model.ComponentCode);
            if (components != null)//更新
            {
                components.ComponentContent = model.ComponentContent;
                components.UpdateTime = DateTime.Now;
                components.Updator = Identity.CMSUser.Name;
                components.UpdatorID = Identity.CMSUser.ID;
                await XTDBusiness.Update(components);
            }
            else
            {//添加
                components = new Entity.XTD.XTDComponents()
                {
                    IsDel = false,
                    MallID = model.MallID,
                    ComponentCode = model.ComponentCode,
                    ComponentContent = model.ComponentContent,
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    CreateTime = DateTime.Now,
                    Creator = Identity.CMSUser.Name,
                    CreatorID = Identity.CMSUser.ID,
                };
                await XTDBusiness.Insert(components);
            }
            return Json(new { success = true, err = $"操作成功" });

        }
        #endregion
    }
}