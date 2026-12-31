using Mc.ClientUser.Service.ContractModel;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.Business;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Bson;
using System.Threading;
using Mc.Park.MP.WebSite.Filter;
using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class ParkController : BaseController
    {
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        //private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static InterfaceConfigRepo configRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        private static ParkingButtonDictRepo buttonRepo = RepositoryContainer.Resolve<ParkingButtonDictRepo>();
        private static ParkDemoInfoRepo parkDemoInfoRepo = RepositoryContainer.Resolve<ParkDemoInfoRepo>();
        private static ParkAuthConfigRepo parkAuthConfigRepo = RepositoryContainer.Resolve<ParkAuthConfigRepo>();
        private static ParkPurchaseBenefitsRepo parkPurchaseBenefitsRepo = RepositoryContainer.Resolve<ParkPurchaseBenefitsRepo>();
        private static VerSionConfigRepo verSionConfigRepo = RepositoryContainer.Resolve<VerSionConfigRepo>();
        private static RemainSpacesRepo remainSpacesRepo = RepositoryContainer.Resolve<RemainSpacesRepo>();

        /// <summary>
        /// 停车场列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckVersion("Park","List")]
        public ActionResult EmptyList()
        {
            return View();
        }

        /// <summary>
        /// 停车场列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ActionResult> List()
        {
            return View();
        }

        /// <summary>
        /// 停车场列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkList)]
        public async Task<ActionResult> ListView(DateTime? startTime, DateTime? endTime, Enum.Status? status, string keyword, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var parkList = await parkRepo.GetList(Identity.MallID, startTime, endTime, status, keyword, pageIndex, pageSize);
            var count = await parkRepo.GetCount(Identity.MallID, startTime, endTime, status, keyword);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.ParkList = parkList;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 停车场基础配置（跳转3.0用：如果本商场没有车场的情况下，有2.0配置，进2.0新建车场;没有配置，新建3.0配置，进3.0新建车场）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkEditTemp(long? id)
        {
            var count = await parkRepo.GetCount(Identity.MallID, null, null, null, "");
            string url = string.Empty;
            if(count > 0)
            {
                return Redirect("/Park/ParkEdit?id=" + id + "&mallID="+ Identity.MallID + "&groupID=6");
            }
            else
            {
                var verSionNumber = await verSionConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
                if(verSionNumber != null && verSionNumber.VerSion == VerSionNumber.VerSion_2)
                {
                    return Redirect("/Park/ParkEdit?id=" + id + "&mallID=" + Identity.MallID + "&groupID=6");
                }
                else
                {
                    if (verSionNumber == null)
                    {
                        //处理版本号，新增车场时候检查版本是否存在，不存在创建默认为3.0版本
                        await verSionConfigRepo.InsertAsync(new Entity.VerSionConfig(Identity.MallID, VerSionNumber.VerSion_3, Identity.CMSUser.Name, Identity.CMSUser.ID));
                    }
                    return Redirect("/ParkExtend/ParkEdit?id=" + id + "&mallID=" + Identity.MallID + "&groupID=6");
                }
            }
        }


        /// <summary>
        /// 停车场基础配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkEdit(long? id)
        {
            var provinceList = new List<string> { "京", "沪", "浙", "苏", "鲁", "粤", "晋", "冀", "豫", "川", "渝", "辽", "吉", "黑", "皖", "鄂", "湘", "赣", "闽", "陕", "甘", "宁", "蒙", "津", "贵", "云", "桂", "琼", "青", "新", "藏" };

            if (id.HasValue)//编辑
            {
                var park = await parkRepo.GetAsync(id.Value);
                ViewBag.Park = park;

                ViewBag.ParkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == id.Value);
            }
            var config = await configRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.NotifyPerson = config == null || config.FuseConfig == null ? "" : string.IsNullOrEmpty(config.FuseConfig.NotifyPerson) ? config.NotifyPerson : config.FuseConfig.NotifyPerson;

            ViewBag.ProvinceList = provinceList;

            var verSionNumber = await verSionConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.verSionNumber = verSionNumber != null ? (verSionNumber.VerSion == VerSionNumber.VerSion_3 ? 1 : 0) : 0;//默认为2.0，如果有数据，并且配了3.0则为1

            return View();
        }

        /// <summary>
        /// 新版积分兑换规则视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkBonusRulesView(string jsFunc, string ids = "", int pageIndex = 1, int pageSize = 5)
        {
            if (!string.IsNullOrWhiteSpace(ids))
            {
                var Ids = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                if (Ids.Count == 1)
                {
                    var park = await parkRepo.GetAsync(Ids[0]);
                    //老版本积分数据迁移
                    if (park.PaymentSupportTypes.Contains(PaymentSupporType.Bonus))
                    {
                        var bonusRulesID = 0;
                        var oldPark = park.ToBsonDocument();
                        bonusRulesID = park.ParkBonusRulesList.Count + 1;
                        var leastBonus = Math.Floor(park.BonusConvertUnit / park.BaseBonusConvertUnit * park.BonusConvertRules);//最少兑换单位：元→积分
                        ParkBonusRules parkBonusRules = new ParkBonusRules(bonusRulesID: bonusRulesID, bonusConvertTimeType: BonusConvertTimeType.AllTime, planEndTime: DateTime.Now, planStartTime: DateTime.Now,
                            maxBonbus: 0, leastBonus: leastBonus, newBonusConvertTime: 0, newBonusConvertRules: park.BonusConvertRules,
                            deductionType: 0, newBonusConvertUnit: park.BaseBonusConvertUnit, newIsOpenBonusUnit: park.IsOpenBonusUnit, bonusLimitType: 1, number: 0, newBonusConvertTimeUnit: 0);
                        park.ParkBonusRulesList.Add(parkBonusRules);
                        park.PaymentSupportTypes.Remove(PaymentSupporType.Bonus);
                        park.PaymentSupportTypes.Add(PaymentSupporType.NewBonus);

                        await parkRepo.UpdateAsync(x => x.ID == park.ID, park, oldPark);
                    }

                    var count = park.ParkBonusRulesList == null ? 0 : park.ParkBonusRulesList.Where(x => x.BonusRulesStatus != Enum.Status.Deleted).ToList().Count;
                    var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
                    ViewBag.pager = pager;
                    ViewBag.parkid = Ids[0];
                    if (park.ParkBonusRulesList != null && park.ParkBonusRulesList.Count > 0)
                    {
                        ViewBag.ParkBonusRulesList = park.ParkBonusRulesList.Where(x => x.BonusRulesStatus != Enum.Status.Deleted).OrderByDescending(x => x.BonusRulesID).Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
                    }
                }
            }
            return View();
        }

        /// <summary>
        /// 返回积分规则生效时间集合
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<JsonResult> GetTimeTypeList(string ids = "")
        {
            List<int> list = new List<int>();
            if (!string.IsNullOrWhiteSpace(ids))
            {
                var Ids = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                if (Ids.Count == 1)
                {
                    var park = await parkRepo.GetAsync(Ids[0]);

                    if (park.ParkBonusRulesList != null && park.ParkBonusRulesList.Count > 0)
                    {
                        park.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Enum.Status.Normal).ToList().ForEach(y => list.Add((int)y.BonusConvertTimeType));
                    }
                }
            }
            return Json(list);
        }


        /// <summary>
        /// 新版积分规则编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkBonusRulesEdit()
        {
            return View();
        }

        /// <summary>
        /// 新版积分规则保存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> SaveParkBonusRules(BonusConvertTimeType bonusConvertTimeType, DateTime? startTime, DateTime? endTime, int deductionType, double newBonusConvertRules,
            double newBonusConvertUnit, double newBonusConvertTime, bool newIsOpenBonusUnit, int bonusLimitType, string ids = "", double leastBonus = 1, int number = 1, double maxBonbus = 0, int newBonusConvertTimeUnit = 0)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(ids))
                {
                    var idList = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                    var errorIds = new List<long>();

                    foreach (var id in idList)
                    {
                        if (id > 0)
                        {
                            var park = await parkRepo.GetAsync(id);
                            var count = 0;
                            var oldPark = park.ToBsonDocument();
                            if (park.ParkBonusRulesList == null || park.ParkBonusRulesList.Count == 0)
                                park.ParkBonusRulesList = new List<ParkBonusRules>();
                            count = park.ParkBonusRulesList.Count + 1;
                            ParkBonusRules parkBonusRules = new ParkBonusRules(bonusRulesID: count, bonusConvertTimeType: bonusConvertTimeType, planStartTime: startTime, planEndTime: endTime,
                                maxBonbus: maxBonbus, leastBonus: leastBonus, newBonusConvertTime: newBonusConvertTime, newBonusConvertRules: newBonusConvertRules,
                                deductionType: deductionType, newBonusConvertUnit: newBonusConvertUnit, newIsOpenBonusUnit: newIsOpenBonusUnit, bonusLimitType: bonusLimitType, number: number, newBonusConvertTimeUnit: newBonusConvertTimeUnit);
                            park.ParkBonusRulesList.Add(parkBonusRules);

                            await parkRepo.UpdateAsync(x => x.ID == park.ID, park, oldPark);
                        }
                        else
                        {
                            errorIds.Add(id);
                        }
                    }

                    if (errorIds.Count > 0)
                        return Json(new { success = !flag, err = string.Format("停车场ID为(0)未找到,更新失败", string.Join(",", errorIds)) });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 停车场缴费配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkFeeEdit(string ids = "")
        {
            if (!string.IsNullOrWhiteSpace(ids))
            {
                var Ids = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                if (Ids.Count == 1)
                {
                    var park = await parkRepo.GetAsync(Ids[0]);
                    ViewBag.Park = park;

                    //add by wulefu 2018-01-17
                    var purchaseBenefit = await parkPurchaseBenefitsRepo.GetAsync(x => x.MallID == park.MallID && x.ParkID == park.ID && x.Status == Enum.Status.Normal);
                    ViewBag.PurchaseBenefit = purchaseBenefit;
                }
            }

            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
                ViewBag.CardLevels = memberCardConfigList.Data.Select(x => x.Title).ToList();
            ViewBag.Ids = ids;
            return View();
        }

        /// <summary>
        /// 停车场功能按钮
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkingButtonView(long? ID)
        {
            if (ID != 0)
            {
                var park = await parkRepo.GetAsync(ID.Value);

                if (park.ParkingButtonList != null && park.ParkingButtonList.Count > 0)
                {
                    if (!park.ParkingButtonList.Any(x => !string.IsNullOrEmpty(x.ButtonUrl)))
                    {
                        var parkingButtonDict = await buttonRepo.GetListAsync(x => x.Status == Enum.Status.Normal);
                        ViewBag.ParkingButtonList = new List<ParkingButton>();
                        var placeholder = GetPlaceHolder();
                        foreach (var item in park.ParkingButtonList)
                        {
                            switch (item.ParkingButtonType)
                            {
                                case ParkingBuutonType.Payed:
                                    item.Function = new ParkingButtonDict()
                                    {
                                        ID = 2,
                                        ParentID = 1,
                                        Name = "缴费"
                                    };
                                    item.SubFunction = new ParkingButtonDict()
                                    {
                                        ID = park.PaymentSearchType == 0 ? 6 : 7,
                                        ParentID = item.Function.ID,
                                        Name = park.PaymentSearchType == 0 ? "车牌缴费" : "扫码缴费"
                                    };

                                    long pageid = 0;

                                    if (item.SubFunction.ID == 6)
                                    {
                                        var parkDic = parkingButtonDict.Find(x => x.ParentID == item.SubFunction.ID && x.Name == park.DefaultProvince);
                                        if (parkDic != null)
                                            pageid = parkDic.ID;
                                    }

                                    item.PageAttribute = new ParkingButtonDict()
                                    {
                                        ID = item.SubFunction.ID == 6 ? pageid : park.IsSupportNewTemplateToBarCode || park.IsSupportNewTemplateToQrCode ? 14 : 15,
                                        Name = item.SubFunction.ID == 6 ? park.DefaultProvince : park.IsSupportNewTemplateToBarCode || park.IsSupportNewTemplateToQrCode ? "使用新版" : "使用旧版",
                                        ParentID = item.SubFunction.ID
                                    };

                                    break;
                                case ParkingBuutonType.RememberParking:
                                    item.Function = new ParkingButtonDict()
                                    {
                                        ID = 3,
                                        ParentID = 1,
                                        Name = "记车位"
                                    };
                                    item.SubFunction = new ParkingButtonDict()
                                    {
                                        ID = 9,
                                        ParentID = item.Function.ID,
                                        Name = "记车位"
                                    };

                                    item.PageAttribute = new ParkingButtonDict()
                                    {
                                        ID = 0,
                                        Name = "无",
                                        ParentID = 0
                                    };
                                    break;
                                case ParkingBuutonType.SearchCar:
                                    item.Function = new ParkingButtonDict()
                                    {
                                        ID = 4,
                                        ParentID = 1,
                                        Name = "寻车"
                                    };
                                    item.SubFunction = new ParkingButtonDict()
                                    {
                                        ID = park.RemeberSpaceType == 1 ? 12 : 10,
                                        ParentID = item.Function.ID,
                                        Name = park.RemeberSpaceType == 1 ? "视频寻车" : "车位寻车",
                                    };

                                    item.PageAttribute = new ParkingButtonDict()
                                    {
                                        ID = item.SubFunction.ID == 12 ? (park.IsSupportCarSnapshot ? 20 : 21) : (park.RemeberSpaceType == 0 ? 18 : 19),
                                        Name = item.SubFunction.ID == 12 ? (park.IsSupportCarSnapshot ? "展示列表图片" : "不展示列表图片") : (park.RemeberSpaceType == 0 ? "蓝牙寻车" : "手动寻车"),
                                        ParentID = item.SubFunction.ID
                                    };
                                    break;
                                    //case ParkingBuutonType.ParkingReserve:
                                    //    item.Function = new ParkingButtonDict()
                                    //    {
                                    //        ID = -1,
                                    //        ParentID = -1,
                                    //        Name = "未选择"
                                    //    };
                                    //    item.SubFunction = new ParkingButtonDict()
                                    //    {
                                    //        ID = -1,
                                    //        ParentID = -1,
                                    //        Name = "未选择"
                                    //    };

                                    //    item.PageAttribute = new ParkingButtonDict()
                                    //    {
                                    //        ID = 0,
                                    //        ParentID = 0,
                                    //        Name = "无"
                                    //    };
                                    //    break;
                            }
                            if (item.SubFunction != null && item.SubFunction.ID != -1)
                            {
                                item.ButtonShowName = parkingButtonDict.Find(x => x.ID == item.SubFunction.ID).Name;
                                if (!string.IsNullOrWhiteSpace(parkingButtonDict.Find(x => x.ID == item.SubFunction.ID).DefaultLink))
                                    item.ButtonUrl = parkingButtonDict.Find(x => x.ID == item.SubFunction.ID).DefaultLink.Replace("{env}", placeholder).Replace("{mallid}", Identity.MallID.ToString()).Replace("{pid}", ID.ToString());
                                item.ButtonIcon = parkingButtonDict.Find(x => x.ID == item.Function.ID).DefaultIcon;
                            }

                            ViewBag.ParkingButtonList.Add(item);
                        }
                    }
                    else
                    {
                        if (park.ParkingButtonList.Count < 5)
                        {
                            park.ParkingButtonList.Add(new ParkingButton
                            {
                                ButtonDefaultName = "",
                                ButtonIcon = "",
                                ButtonShowName = "",
                                ButtonUrl = "",
                                Function = new ParkingButtonDict { Name = "未选择", ParentID = -1 },
                                SubFunction = new ParkingButtonDict { Name = "未选择", ParentID = -1 },
                                PageAttribute = new ParkingButtonDict { Name = "无", ParentID = 0 },
                            });
                        }
                        ViewBag.ParkingButtonList = park.ParkingButtonList;
                    }
                }

            }

            //停车场功能按钮
            ViewBag.ParkingBuutonDict = DataDict.ParkingBuutonDict;


            var verSionNumber = await verSionConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.verSionNumber = verSionNumber != null ? (verSionNumber.VerSion == VerSionNumber.VerSion_3 ? 1 : 0) : 0;//默认为2.0，如果有数据，并且配了3.0则为1
            return View();
        }

        /// <summary>
        /// 根据id获取Dict
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> GetDict(int id)
        {
            var buttonList = await buttonRepo.GetList(id);
            return Json(buttonList);
        }

        /// <summary>
        /// 保存停车场基础配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="floordata"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoEditPark(string formData, string ParkingButton, string notifyPerson, string ParkPageTemplate, string ParkAuthConfig)
        {
            var flag = true;
            List<ParkingButton> ParkingButtonList = null;
            List<ParkPageTemplate> ParkPageTemplateList = null;
            try
            {
                var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest() { MallID = Identity.MallID });
                var mallName = mall.Code == 1 && mall.Data != null ? mall.Data.MallName : "";
                string mallAddress = mall.Code == 1 && mall.Data != null ? string.Format("{0}{1}{2}", mall.Data.City, mall.Data.District, mall.Data.Address) : "";

                var config = await configRepo.GetAsync(x => x.MallID == Identity.MallID);
                if (config == null)
                {
                    config = new InterfaceConfig(Identity.MallID);
                    config.CreateTime = DateTime.Now;
                    config.CreatorID = Identity.CMSUser.ID;
                    config.Creator = Identity.CMSUser.Name;
                }
                if (config.FuseConfig == null)
                    config.FuseConfig = new Entity.FuseConfig(60, 10, config.NotifyPerson);

                var oldConfig = config.ToBsonDocument();
                config.FuseConfig.NotifyPerson = notifyPerson.Replace("，", ",");
                config.UpdateTime = DateTime.Now;
                config.UpdatorID = Identity.CMSUser.ID;
                config.Updator = Identity.CMSUser.Name;
                await configRepo.UpdateAsync(x => x.MallID == Identity.MallID, config, oldConfig, true);

                //停车按钮列表
                if (!string.IsNullOrEmpty(ParkingButton))
                {
                    ParkingButtonList = JsonConvert.DeserializeObject<List<ParkingButton>>(ParkingButton, settings);
                }
                //模板
                if (!string.IsNullOrEmpty(ParkPageTemplate))
                {
                    ParkPageTemplateList = JsonConvert.DeserializeObject<List<ParkPageTemplate>>(ParkPageTemplate, settings);
                }

                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.Park>(formData, settings);

                    var floorNames = model.FloorNames.Replace("，", ",").ToUpper().Split(',').ToList();
                    var cmsFloorNames = model.CMSFloorNames.Replace("，", ",").ToUpper().Split(',').ToList();
                    if (floorNames.Count != cmsFloorNames.Count)
                    {
                        return Json(new { success = !flag, err = "接口楼层和cms楼层需要保持一一对应" });
                    }
                    model.FloorConfigList = new List<ParkFloorConfig>();
                    for (int i = 0; i < floorNames.Count; i++)
                    {
                        model.FloorConfigList.Add(new ParkFloorConfig()
                        {
                            Floor = floorNames[i],
                            CmsFloor = cmsFloorNames[i],
                        });
                    }

                    model.Tel = model.Tel.Replace("，", ",");
                    model.FloorNames = model.FloorNames.Replace("，", ",");
                    model.CMSFloorNames = model.CMSFloorNames.Replace("，", ",");

                    #region parkconfig
                    if (model.ID > 0)//编辑
                    {
                        var park = await parkRepo.GetAsync(model.ID);
                        var oldPark = park.ToBsonDocument();
                        park.ParkID = model.ParkID;
                        park.ParkCode = model.ParkCode; // 后期需要更改
                        park.ParkName = model.ParkName;
                        park.TotalCount = model.TotalCount;
                        park.FeeTips = model.FeeTips;
                        park.Address = model.Address;
                        park.FloorNames = model.FloorNames.ToUpper();
                        park.CMSFloorNames = model.CMSFloorNames.ToUpper();
                        park.FloorConfigList = model.FloorConfigList;
                        park.IsHideVacancy = model.IsHideVacancy;
                        park.PaymentSearchType = model.PaymentSearchType;
                        park.PaymentStyle = model.PaymentStyle;
                        park.RemeberSpaceType = model.RemeberSpaceType;
                        park.IsSupportCarSnapshot = model.IsSupportCarSnapshot;
                        park.IsSupportNewTemplateToBarCode = model.IsSupportNewTemplateToBarCode;
                        park.IsSupportNewTemplateToQrCode = model.IsSupportNewTemplateToQrCode;
                        park.ParkingButtonList = ParkingButtonList;
                        park.Templates = ParkPageTemplateList;
                        park.DefaultProvince = model.DefaultProvince;
                        park.PayDesc = model.PayDesc;
                        park.ReserveDesc = model.ReserveDesc;
                        park.UpdateTime = DateTime.Now;
                        park.UpdatorID = Identity.CMSUser.ID;
                        park.Updator = Identity.CMSUser.Name;
                        park.Tel = model.Tel;
                        park.IsForInvoice = model.IsForInvoice;
                        park.ForInvoiceDesc = model.ForInvoiceDesc;
                        park.ThirdPayParkID = model.ThirdPayParkID;
                        park.OfficialAccountsID = model.OfficialAccountsID;
                        park.IsShowParkLocation = model.IsShowParkLocation;
                        park.CarLocationUrl = model.CarLocationUrl;
                        park.ShopAccountsID = model.ShopAccountsID;
                        park.MallName = mallName;
                        park.MallAddress = mallAddress;
                        park.ParkIndexLogo = model.ParkIndexLogo;

                        await parkRepo.UpdateAsync(x => x.ID == park.ID, park, oldPark);
                    }
                    else//新增
                    {
                        ////验证停车场ID是否已经存在
                        //if (await parkRepo.IsExsitsParkID(model.MallID, model.ParkID))
                        //{
                        //    return Json(new { success = !flag, err = "该停车场ID已经存在，不能重复添加" });
                        //}
                        if (await parkRepo.IsExsitsParkCode(model.MallID, model.ParkCode))
                        {
                            return Json(new { success = !flag, err = "该停车场编码已经存在，不能重复添加" });
                        }

                        //停车列表按钮
                        model.ParkingButtonList = ParkingButtonList;
                        model.Templates = ParkPageTemplateList;
                        model.CreateTime = DateTime.Now;
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.MallName = mallName;
                        model.MallAddress = mallAddress;

                        await parkRepo.InsertAsync(model);
                        //处理按钮链接
                        var oldPark = model.ToBsonDocument();
                        for (int i = 0; i < model.ParkingButtonList.Count; i++)
                        {
                            model.ParkingButtonList[i].ButtonUrl = model.ParkingButtonList[i].ButtonUrl.Replace("{pid}", model.ID.ToString()).Replace("%7Bpid%7D", model.ID.ToString());
                        }

                        await parkRepo.UpdateAsync(x => x.ID == model.ID, model, oldPark);


                        //处理版本号，新增车场时候检查版本是否存在，不存在创建默认为3.0版本
                        var verSionConfig = await verSionConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
                        if (verSionConfig == null)
                        {
                            await verSionConfigRepo.InsertAsync(new Entity.VerSionConfig(Identity.MallID, VerSionNumber.VerSion_3, Identity.CMSUser.Name, Identity.CMSUser.ID));
                        }
                    }
                    #endregion

                    //ParkAuthConfig authConfig = new Entity.ParkAuthConfig();
                    if (!string.IsNullOrWhiteSpace(ParkAuthConfig))
                    {
                        if (MP.WebSite.Util.CheckLoginUtil.IsHasPermission(ParkPermission.ParkAuthConfigEdit.ToString()))
                        {
                            var newAuthConfig = JsonConvert.DeserializeObject<Entity.ParkAuthConfig>(ParkAuthConfig, settings);
                            var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == model.ID);
                            if (parkAuthConfig != null)
                            {
                                var oldParkAuthConfig = parkAuthConfig.ToBsonDocument();

                                parkAuthConfig.IsSupportRightsPay = newAuthConfig.IsSupportRightsPay;
                                parkAuthConfig.IsSupportNoPwdPay = newAuthConfig.IsSupportNoPwdPay;
                                parkAuthConfig.RightIsRefundWhenNoPwdPay = newAuthConfig.RightIsRefundWhenNoPwdPay;
                                parkAuthConfig.IsEnterNotify = newAuthConfig.IsEnterNotify;
                                parkAuthConfig.IsExitNotify = newAuthConfig.IsExitNotify;
                                parkAuthConfig.AuthChannels = newAuthConfig.AuthChannels;
                                parkAuthConfig.IsRightsUsedOnlyByMember = newAuthConfig.IsRightsUsedOnlyByMember;


                                parkAuthConfig.UpdateTime = DateTime.Now;
                                parkAuthConfig.UpdatorID = Identity.CMSUser.ID;
                                parkAuthConfig.Updator = Identity.CMSUser.Name;

                                await parkAuthConfigRepo.UpdateAsync(x => x.MallID == Identity.MallID && x.ParkID == model.ID, parkAuthConfig, oldParkAuthConfig);
                            }
                            else
                            {
                                newAuthConfig.MallID = Identity.MallID;
                                newAuthConfig.ParkID = model.ID;
                                newAuthConfig.CreateTime = DateTime.Now;
                                newAuthConfig.CreatorID = Identity.CMSUser.ID;
                                newAuthConfig.Creator = Identity.CMSUser.Name;

                                await parkAuthConfigRepo.InsertAsync(newAuthConfig);
                            }
                        }
                        //else
                        //{
                        //    return Json(new { success = !flag, err = "您没有高级配置的权限！！！" });
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 刷新车场数据库中的所有MallAddress字段
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> UpdateMallAddressOfPark()
        {
            for (int i = 1; i < 830; i = i + 30)
            {
                var projection = BaseRepository.Mongo.ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.Park, long>.Projection.Exclude(x => x.ID).Exclude(x => x.MallID);
                var list = await parkRepo.GetListAsync(x => x.Status == Enum.Status.Normal && x.MallID > 10000 && string.IsNullOrEmpty(x.MallAddress) && x.ID >= i && x.ID < i + 30
                , x => new { ID = x.ID, MallID = x.MallID });
                if(list != null)
                {
                    foreach (var item in list)
                    {
                        var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest() { MallID = item.MallID });
                        string mallAddress = mall.Code == 1 && mall.Data != null ? string.Format("{0}{1}{2}", mall.Data.City, mall.Data.District, mall.Data.Address) : "";

                        var  model = await parkRepo.GetAsync(x => x.ID == item.ID);
                        model.MallAddress = mallAddress;
                        model.UpdateTime = DateTime.Now;
                        await parkRepo.UpdateOneAsync(x => x.ID == item.ID, model);
                    }
                }
            }
            return Json(new { success = true });
        }
        /// <summary>
        /// 保存停车场缴费配置
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoEditParkFee(string ids, string formData, string purchaseData)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.Park>(formData, settings);
                    var idList = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                    var errorIds = new List<long>();

                    foreach (var id in idList)
                    {
                        if (id > 0)//编辑
                        {
                            var park = await parkRepo.GetAsync(id);
                            var oldPark = park.ToBsonDocument();
                            park.DeduContent = model.DeduContent;
                            park.OfflineDeductionTypes = model.OfflineDeductionTypes;
                            park.PaymentSupportTypes = model.PaymentSupportTypes;
                            park.BonusConvertRules = model.BonusConvertRules;
                            park.BaseBonusConvertUnit = model.BaseBonusConvertUnit;
                            park.BonusConvertUnit = model.BonusConvertUnit;
                            park.IsHaveMallAllowance = model.IsHaveMallAllowance;
                            park.MallAllowances = model.MallAllowances;
                            park.MallAllowanceFrequency = model.MallAllowanceFrequency;
                            park.MallAllowanceStart = model.MallAllowanceStart.HasValue ? model.MallAllowanceStart.Value.Date : DateTime.Now.Date;
                            park.MallAllowanceEnd = model.MallAllowanceEnd.HasValue ? model.MallAllowanceEnd.Value.Date.AddSeconds(86399) : DateTime.Now.Date.AddSeconds(86399);
                            park.IsAccessPC = model.IsAccessPC;
                            park.RegisterGuide = model.RegisterGuide;
                            park.MemberRights = model.MemberRights;
                            park.DelayTime = model.DelayTime;
                            //park.IsForInvoice = model.IsForInvoice;
                            //park.ForInvoiceDesc = model.ForInvoiceDesc;
                            park.UpdateTime = DateTime.Now;
                            park.UpdatorID = Identity.CMSUser.ID;
                            park.Updator = Identity.CMSUser.Name;
                            park.IsHaveThirdPrivilege = model.IsHaveThirdPrivilege;
                            park.ThirdPrivilegeDescribe = model.ThirdPrivilegeDescribe;
                            park.IsOpenBonusUnit = model.IsOpenBonusUnit;
                            park.CouponLimitType = model.CouponLimitType;
                            park.CouponUseNumber = model.CouponUseNumber;

                            await parkRepo.UpdateAsync(x => x.ID == park.ID, park, oldPark);



                            try
                            {
                                //add by wulefu 2018-01-18
                                if (!string.IsNullOrEmpty(purchaseData))
                                {
                                    var purchase = JsonConvert.DeserializeObject<Entity.ParkPurchaseBenefits>(purchaseData, settings);
                                    if (purchase != null)
                                    {
                                        purchase.MallID = park.MallID;
                                        purchase.ParkID = park.ID;
                                        purchase.Status = Enum.Status.Normal;
                                        purchase.isHaveScanCode = true;
                                        if (purchase.PurchaseBenefitItems != null && purchase.PurchaseBenefitItems.Count > 0)
                                        {
                                            foreach (var item in purchase.PurchaseBenefitItems)
                                            {
                                                item.purchaseBenefitRatio.Sort((x, y) =>
                                                {
                                                    return x.PurchaseLevel.CompareTo(y.PurchaseLevel);
                                                });
                                            }
                                        }
                                        if (purchase.ID > 0)
                                        {//更新
                                            var pModel = await parkPurchaseBenefitsRepo.GetAsync(purchase.ID);
                                            if (pModel != null)
                                            {
                                                pModel.PurchaseBenefitItems = purchase.PurchaseBenefitItems;
                                                pModel.UpdateTime = DateTime.Now;
                                                pModel.UpdatorID = Identity.CMSUser.ID;
                                                pModel.Updator = Identity.CMSUser.Name;
                                                pModel.DeductionUnit = purchase.DeductionUnit;
                                                pModel.isHavePurchase = purchase.isHavePurchase;
                                                await parkPurchaseBenefitsRepo.FindOneAndUpdateAsync(x => x.ID == purchase.ID, pModel);
                                            }
                                        }
                                        else
                                        {//新增
                                            purchase.CreateTime = DateTime.Now;
                                            purchase.CreatorID = Identity.CMSUser.ID;
                                            purchase.Creator = Identity.CMSUser.Name;
                                            purchase.UpdateTime = DateTime.Now;
                                            purchase.UpdatorID = Identity.CMSUser.ID;
                                            purchase.Updator = Identity.CMSUser.Name;
                                            await parkPurchaseBenefitsRepo.InsertAsync(purchase);
                                        }
                                    }

                                }
                            }
                            catch (Exception ex1)
                            {

                            }
                        }
                        else
                        {
                            errorIds.Add(id);
                        }
                    }

                    if (errorIds.Count > 0)
                        return Json(new { success = !flag, err = string.Format("停车场ID为(0)未找到,更新失败", string.Join(",", errorIds)) });

                    //await parkRepo.UpdateManyAsync(filterExp: x => x.MallID == Identity.MallID, updateExp: x => x.Set("IsForInvoice", model.IsForInvoice));
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.ToString()
                });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改状态（正常，删除）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ChangeParkStatus(long id, Enum.Status status)
        {
            var flag = false;

            try
            {
                var park = await parkRepo.GetAsync(id);
                var oldPark = park.ToBsonDocument();
                if (park != null)
                {
                    park.Status = status;
                    park.UpdateTime = DateTime.Now;
                    park.UpdatorID = Identity.CMSUser.ID;
                    park.Updator = Identity.CMSUser.Name;

                    await parkRepo.UpdateAsync(x => x.ID == park.ID, park, oldPark);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改新版积分配置状态（正常，删除）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ChangeBonusRulesStatus(long id, long bonusRulesId, Enum.Status status)
        {
            var flag = false;

            try
            {
                List<ParkBonusRules> list = new List<ParkBonusRules>();
                var park = await parkRepo.GetAsync(id);
                var oldPark = park.ToBsonDocument();
                if (park != null)
                {
                    foreach (ParkBonusRules bonusRule in park.ParkBonusRulesList)
                    {
                        if (bonusRule.BonusRulesID == bonusRulesId)
                        {
                            bonusRule.BonusRulesStatus = status;
                        }
                        list.Add(bonusRule);
                    }

                    park.ParkBonusRulesList = list;
                    park.UpdateTime = DateTime.Now;
                    park.UpdatorID = Identity.CMSUser.ID;
                    park.Updator = Identity.CMSUser.Name;

                    await parkRepo.UpdateAsync(x => x.ID == park.ID, park, oldPark);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 演示车场
        /// </summary>
        /// <returns></returns>
        [CheckVersion("Park", "ParkDemoInfoView")]
        public ActionResult EmptyParkDemoList()
        {
            return View();
        }

        [CheckPermission(ParkPermission.MallParkDemoEdit)]
        public async Task<ActionResult> ParkDemoInfoView()
        {
            ViewBag.floorConfig = string.Format("https://cms.mp{0}.mallcoo.cn/MP/MallFP/FloorConfig/?mallID={1}&groupID=8", GetPlaceHolder(), Identity.MallID);
            ViewBag.parkDemoInfo = await parkDemoInfoRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkDemoEdit)]
        public async Task<ActionResult> ParkDemoInfoEdit(long mallID, int parkingMinutes = 0, double parkingTotalFee = 0, double timeConvertMoney = 0, bool isSuccess = true)
        {
            try
            {
                //新增
                if (!await parkDemoInfoRepo.ExistsAsync(x => x.MallID == mallID))
                {
                    await parkDemoInfoRepo.InsertAsync(new ParkDemoInfo()
                    {
                        MallID = mallID,
                        ParkingMinutes = parkingMinutes,
                        ParkingTotalFee = parkingTotalFee,
                        TimeConvertMoney = timeConvertMoney,
                        IsSuccess = isSuccess,
                        CreateTime = DateTime.Now,
                        CreatorID = Identity.CMSUser.ID,
                        Creator = Identity.CMSUser.Name
                    });
                }
                //编辑
                else
                {
                    ParkDemoInfo parkDemoInfo = await parkDemoInfoRepo.GetAsync(x => x.MallID == Identity.MallID);
                    parkDemoInfo.ParkingMinutes = parkingMinutes;
                    parkDemoInfo.ParkingTotalFee = parkingTotalFee;
                    parkDemoInfo.TimeConvertMoney = timeConvertMoney;
                    parkDemoInfo.IsSuccess = isSuccess;
                    parkDemoInfo.UpdateTime = DateTime.Now;
                    parkDemoInfo.UpdatorID = Identity.CMSUser.ID;
                    parkDemoInfo.Updator = Identity.CMSUser.Name;
                    await parkDemoInfoRepo.UpdateOneAsync(x => x.ID == parkDemoInfo.ID, parkDemoInfo);
                }

                var InterfaceConfig = await configRepo.GetAsync(x => x.MallID == Identity.MallID);
                if (InterfaceConfig == null)
                {
                    InterfaceConfig config = new InterfaceConfig(Identity.MallID);
                    config.CreateTime = DateTime.Now;
                    config.CreatorID = Identity.CMSUser.ID;
                    config.Creator = Identity.CMSUser.Name;
                    config.AssemblyName = "McTestParkService";
                    await configRepo.InsertAsync(config);
                }
                else
                {
                    if (!InterfaceConfig.AssemblyName.Trim().Equals("McTestParkService"))
                        return Json(new { success = false, err = "请联系开发配置程序集" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }

        /// <summary>
        /// 添加按钮数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpGet]
        public async Task<string> ParkingButtonDictAdd()
        {
            var addIds = "";

            try
            {
                var pb1 = await buttonRepo.GetAsync(x=>x.ID == 55);
                pb1.Code = "5";
                pb1.Name = "预定车位";
                pb1.ParentID = 1;
                pb1.RefID = 0;
                pb1.SortNum = 0;
                pb1.Status = Enum.Status.Normal;
                pb1.CreateTime = DateTime.Now;
                pb1.DefaultIcon = "";
                pb1.DefaultLink = "";
                await buttonRepo.UpdateOneAsync(x => x.ID == 55, pb1);
                //ParkingButtonDict parkingButton = new ParkingButtonDict
                //{
                //    Code = "5",
                //    Name = "预定车位",
                //    ParentID = 1,
                //    RefID = 0,
                //    SortNum = 0,
                //    Status = Enum.Status.Normal,
                //    CreateTime = DateTime.Now,
                //    DefaultIcon = "",
                //    DefaultLink = ""
                //};
                //await buttonRepo.InsertAsync(parkingButton);
                //addIds += parkingButton.ID.ToString() + ",";

                ParkingButtonDict parkingButton1 = new ParkingButtonDict
                {
                    Code = "6",
                    Name = "缴费记录",
                    ParentID = 1,
                    RefID = 0,
                    SortNum = 0,
                    Status = Enum.Status.Normal,
                    CreateTime = DateTime.Now,
                    DefaultIcon = "mc/6d/0b/fe/7a-457b-4be9-a6bf-163be22b8c0d.png",
                    DefaultLink = ""
                };
                await buttonRepo.InsertAsync(parkingButton1);
                addIds += parkingButton1.ID.ToString() + ",";

                ParkingButtonDict parkingButton2 = new ParkingButtonDict
                {
                    Code = "0",
                    Name = "缴费记录",
                    ParentID = parkingButton1.ID,
                    RefID = 0,
                    SortNum = 0,
                    Status = Enum.Status.Normal,
                    CreateTime = DateTime.Now,
                    DefaultIcon = "",
                    DefaultLink = "//m{env}.mallcoo.cn/a/park/{mallid}/Order/List?pid={pid}"
                };
                await buttonRepo.InsertAsync(parkingButton2);
                addIds += parkingButton2.ID.ToString() + ",";

            }
            catch (Exception ex)
            {

            }

            return addIds;
        }

        public async Task<string> ParkRemainSpaces(long MallID, long ParkID = 0, string ParkCode = "")
        {
            await remainSpacesRepo.FindOneAndUpdateAsync(x => x.MallID == MallID && x.ParkID == ParkID, x => x.Set(m => m.ParkCode, ParkCode));
            return "ok";
        }

        public async Task<string> ParkRemainSpacesParkID(long MallID, string ParkCode = "", long ParkID = 0)
        {
            await remainSpacesRepo.FindOneAndUpdateAsync(x => x.MallID == MallID && x.ParkCode == ParkCode, x => x.Set(m => m.ParkID, ParkID));
            return "ok";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public static async Task<bool> IsExsitsPark(long mid, long pid)
        {
            return await parkRepo.IsExsitsPark(mid, pid);
        }
    }
}