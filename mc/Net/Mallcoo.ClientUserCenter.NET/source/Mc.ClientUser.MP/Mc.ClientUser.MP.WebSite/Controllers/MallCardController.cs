using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.MallBase;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RabbitMQ.Client.Framing.Impl;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class MallCardController : BaseController
    {
        //
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private BonusLimitRepo bonusLimitRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusLimitRepo>();
            }
        }

        private MallCardFieldsSettingRepo mallCardFieldsSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardFieldsSettingRepo>();
            }
        }
        private BonusLimitShopRepo bonusLimitShopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusLimitShopRepo>();
            }
        }



        private RegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RegionRepo>();
            }
        }

        #region 商场会员卡配置
        /// <summary>
        /// 商场会员卡配置
        /// </summary>
        /// <returns>商场会员卡配置首页</returns>
        [CheckPermission(PermissionList.MallCardSettingList)]
        public async Task<ActionResult> MallCardSettingList()
        {
            ViewBag.mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync(sortExp: t => t.Sort, sortType: SortType.Ascending);

            ViewBag.mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == Identity.MallID);

            ViewBag.MallID = Identity.MallID;

            bool isThirdCRM = true;
            try
            {
                Service.ContractModel.MallCardSettingGetRequest request = new Service.ContractModel.MallCardSettingGetRequest()
                {
                    MallID = Identity.MallID
                };
                var result = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSetting(request);
                if (result != null && result.Code == 1 && result.Data.IsThirdCRM == false)
                {
                    isThirdCRM = false;
                }
            }
            catch { }
            ViewBag.IsThirdCRMType = isThirdCRM;
            ViewBag.ProvinceList = await regionRepo.GetListAsync(x => x.Depth == 1 && x.Status == 1);
            return this.View();
        }

        /// <summary>
        /// 商场会员卡配置列表
        /// </summary>
        /// <param name="market">商场ID</param>
        /// <param name="jsFunc">js函数名称</param>
        /// <param name="pageIndex">页索引</param>
        /// <param name="pageSize">页尺码</param>
        /// <returns>会员卡配置列表</returns>
        //public async Task<ActionResult> MallCardSettingListView(string mid, string jsFunc, int pageIndex = 1, int pageSize = 20)
        //{
        //    List<long> mallIDList = null;
        //    if (!CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID) && string.IsNullOrEmpty(mid))
        //    {
        //        // 非管理员用户，只能显示此用户所关联的商场
        //        if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
        //        {
        //            mallIDList = Identity.CMSUser.MallIDList;
        //        }
        //        else
        //        {
        //            return this.View();
        //        }
        //    }
        //    else if (!string.IsNullOrEmpty(mid))
        //    {
        //        // 返回特定商场下拉列表
        //        mallIDList = new List<long>(1);
        //        mallIDList.Add(long.Parse(mid));
        //    }

        //    var cardList =await mallCardSettingRepo.GetMallCardList(mallIDList, pageIndex, pageSize);
        //    long count = await mallCardSettingRepo.GetCount(mallIDList);

        //    ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

        //    return this.View(cardList.ToList());
        //}

        /// <summary>
        /// 商场会员卡配置编辑页初始化
        /// </summary>
        /// <param name="id">索引id(_id)</param>
        /// <param name="mallID">商场ID</param>
        /// <returns>编辑页对象</returns>
        //public async Task<ActionResult> MallCardSettingEditor(string _id)
        //{
        //    List<long> mallIDList = null;
        //    if (String.IsNullOrEmpty(_id))
        //    {
        //        // 新增会员配置场合
        //        ViewBag.IsAdd = true;
        //        // 非管理员用户，只能显示此用户所关联的商场
        //        if (!CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID))
        //        {
        //            mallIDList = Identity.CMSUser.MallIDList;
        //            ViewBag.mallList = await mallRepo.GetMallListByIds(mallIDList);
        //        }
        //        else
        //        {
        //            ViewBag.mallList = await mallRepo.GetMallList();
        //        }
        //        ViewBag.IsAdd = true;
        //    }
        //    else
        //    {
        //        // 加载字段类型下拉框
        //        var j = await mallCardSettingRepo.GetAsync(_id) ?? new MallCardSetting();
        //        mallIDList = new List<long>(1) { j.MallID };
        //        ViewBag.IsAdd = false;
        //        ViewBag.mallCardObj = j;
        //        ViewBag.mallList = await mallRepo.GetMallListByIds(mallIDList);
        //    }
        //    // 商场会员卡配置对象
        //    return this.View();
        //}

        /// <summary>
        /// 商场会员卡配置保存
        /// </summary>
        [CheckPermission(PermissionList.MallCardSettingEdit)]
        public async Task<JsonResult> SaveCardConfig(long mallID, string cardfielddata, string profilefielddata, string mustfielddata, string completematerialdesc)
        {
            var flag = false;
            var err = string.Empty;

            try
            {
                List<Mc.ClientUser.Entity.MallCardFieldsSetting> cardfieldlist = null;
                List<Mc.ClientUser.Entity.MallCardFieldsSetting> profilefieldlist = null;
                List<Mc.ClientUser.Entity.MallCardFieldsSetting> mustfieldlist = null;
                var mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();
                if (!string.IsNullOrEmpty(cardfielddata))
                {
                    cardfieldlist = JsonConvert.DeserializeObject<List<Mc.ClientUser.Entity.MallCardFieldsSetting>>(cardfielddata, settings);
                    if (cardfieldlist != null && cardfieldlist.Count > 0 && mallcardfieldssettinglist != null && mallcardfieldssettinglist.Count > 0)
                    {
                        cardfieldlist.ForEach(x =>
                        {
                            var temp = mallcardfieldssettinglist.Where(t => t.Name == x.Name).FirstOrDefault();
                            if (temp != null)
                            {
                                if (temp.IsPre && temp.Type != MallCardFieldsType.Dropdownbox && temp.Type != MallCardFieldsType.Checkbox)
                                {
                                    x.Type = temp.Type;
                                }
                                x.OpenMallCardField = temp.OpenMallCardField;
                                x.IsPre = temp.IsPre;
                            }
                        });
                    }
                }
                if (!string.IsNullOrEmpty(profilefielddata))
                {
                    profilefieldlist = JsonConvert.DeserializeObject<List<Mc.ClientUser.Entity.MallCardFieldsSetting>>(profilefielddata, settings);
                    if (profilefieldlist != null && profilefieldlist.Count > 0 && mallcardfieldssettinglist != null && mallcardfieldssettinglist.Count > 0)
                    {
                        profilefieldlist.ForEach(x =>
                        {
                            var temp = mallcardfieldssettinglist.Where(t => t.Name == x.Name).FirstOrDefault();
                            if (temp != null)
                            {
                                if (temp.IsPre && temp.Type != MallCardFieldsType.Dropdownbox && temp.Type != MallCardFieldsType.Checkbox)
                                {
                                    x.Type = temp.Type;
                                }
                                x.OpenMallCardField = temp.OpenMallCardField;
                                x.IsPre = temp.IsPre;
                            }
                        });
                    }
                }
                if (!string.IsNullOrEmpty(mustfielddata))
                {
                    mustfieldlist = JsonConvert.DeserializeObject<List<Mc.ClientUser.Entity.MallCardFieldsSetting>>(mustfielddata, settings);
                    if (mustfieldlist != null && mustfieldlist.Count > 0 && mallcardfieldssettinglist != null && mallcardfieldssettinglist.Count > 0)
                    {
                        mustfieldlist.ForEach(x =>
                        {
                            var temp = mallcardfieldssettinglist.Where(t => t.Name == x.Name).FirstOrDefault();
                            if (temp != null)
                            {
                                if (temp.IsPre && temp.Type != MallCardFieldsType.Dropdownbox && temp.Type != MallCardFieldsType.Checkbox)
                                {
                                    x.Type = temp.Type;
                                }
                                x.OpenMallCardField = temp.OpenMallCardField;
                                x.IsPre = temp.IsPre;
                            }
                        });
                    }
                }
                var entity = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
                if (entity != null)
                {
                    var oldentity = entity.ToBsonDocument();
                    entity.RequiredFieldsList = cardfieldlist;
                    entity.ProfileFieldsList = profilefieldlist;
                    entity.MustFieldsList = mustfieldlist;
                    entity.CompleteMaterialDesc = completematerialdesc;
                    entity.UpdatorID = Identity.CMSUser.ID;
                    entity.Updator = Identity.CMSUser.Name;
                    entity.UpdateTime = DateTime.Now;
                    await mallCardSettingRepo.UpdateAsync(x => x.ID == entity.ID, entity, oldentity);
                    flag = true;
                }
                else
                {
                    MallCardSetting mallcardsetting = new MallCardSetting();
                    mallcardsetting.MallID = mallID;
                    mallcardsetting.RequiredFieldsList = cardfieldlist;
                    mallcardsetting.ProfileFieldsList = profilefieldlist;
                    mallcardsetting.MustFieldsList = mustfieldlist;
                    mallcardsetting.CompleteMaterialDesc = completematerialdesc;
                    mallcardsetting.UpdatorID = Identity.CMSUser.ID;
                    mallcardsetting.Updator = Identity.CMSUser.Name;
                    mallcardsetting.UpdateTime = DateTime.Now;
                    await mallCardSettingRepo.InsertAsync(mallcardsetting);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = "保存失败，请重试！" });
            }

            return Json(new { success = flag });
        }

        #endregion

        #region 积分上限管理

        /// <summary>
        /// 积分上限管理列表编辑页初始化
        /// </summary>
        /// <param name="id">索引id(_id)</param>
        /// <param name="mallID">商场ID</param>
        /// <returns>编辑页对象</returns>
        [CheckPermission(PermissionList.BonusLimit)]
        public async Task<ActionResult> BonusLimitEditor()
        {
            var bonusLimitList = await bonusLimitRepo.GetBonusListByMallID(Identity.MallID);
            ViewBag.bonusLimitList = bonusLimitList;
            var bonusLimitShopList = await bonusLimitShopRepo.GetBonusListByMallID(Identity.MallID);
            ViewBag.bonusLimitShopList = bonusLimitShopList;
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == Identity.MallID);
            ViewBag.MallCardSetting = mallCardSetting;
            return this.View();
        }

        /// <summary>
        /// 商场会员卡配置保存
        /// </summary>
        /// <param name="data">序列化表单</param>
        /// <param name="isAdd">状态(编辑、新增)</param>
        /// <param name="mid">商场ID</param>
        /// <param name="mallName">商场名称</param>
        /// <param name="id">索引id(_id)</param>
        /// <returns>处理结果</returns>
        [CheckPermission(PermissionList.BonusLimitEdit)]
        public async Task<JsonResult> SaveBonusRule(string data)
        {
            var flag = false;
            var err = string.Empty;
            if (!string.IsNullOrEmpty(data))
            {
                try
                {
                    JObject obj = (JObject)JsonConvert.DeserializeObject(data);
                    if (obj != null)
                    {
                        double? defuiltValue = null;
                        long? defaultValuelong = null;
                        long mallid = long.Parse(obj["MallID"].ToString());
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallid, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }

                        string mallname = obj["MallName"].ToString();
                        double? bonussum = string.IsNullOrEmpty(obj["BonusSum"].ToString()) ? defuiltValue : Convert.ToDouble(obj["BonusSum"].ToString());

                        long? bonussumlimt = string.IsNullOrEmpty(obj["BonusSumLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["BonusSumLimit"].ToString());
                        //long? bonussumprelimit = string.IsNullOrEmpty(obj["BonusSumPreLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["BonusSumPreLimit"].ToString());


                        double? cost = string.IsNullOrEmpty(obj["Cost"].ToString()) ? defuiltValue : Convert.ToDouble(obj["Cost"].ToString());
                        double? costper = string.IsNullOrEmpty(obj["CostPer"].ToString()) ? defuiltValue : Convert.ToDouble(obj["CostPer"].ToString());

                        long? costlimit = string.IsNullOrEmpty(obj["CostLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["CostLimit"].ToString());
                        long? costperlimit = string.IsNullOrEmpty(obj["CostPerLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["CostPerLimit"].ToString());
                        long? costPerLimitMonth = string.IsNullOrEmpty(obj["CostPerLimitMonth"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["CostPerLimitMonth"].ToString());
                        long? costPerLimitMonthBonus = string.IsNullOrEmpty(obj["CostPerLimitMonthBonus"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["CostPerLimitMonthBonus"].ToString());


                        //double? costscan = string.IsNullOrEmpty(obj["CostScan"].ToString()) ? defuiltValue : Convert.ToDouble(obj["CostScan"].ToString());
                        //double? costscanper = string.IsNullOrEmpty(obj["CostScanPer"].ToString()) ? defuiltValue : Convert.ToDouble(obj["CostScanPer"].ToString());

                        //double? costphotograph = string.IsNullOrEmpty(obj["CostPhotograph"].ToString()) ? defuiltValue : Convert.ToDouble(obj["CostPhotograph"].ToString());
                        //double? costphotographper = string.IsNullOrEmpty(obj["CostPhotographPer"].ToString()) ? defuiltValue : Convert.ToDouble(obj["CostPhotographPer"].ToString());


                        double? manual = string.IsNullOrEmpty(obj["Manual"].ToString()) ? defuiltValue : Convert.ToDouble(obj["Manual"].ToString());
                        double? manualper = string.IsNullOrEmpty(obj["ManualPer"].ToString()) ? defuiltValue : Convert.ToDouble(obj["ManualPer"].ToString());
                        long? manuallimit = string.IsNullOrEmpty(obj["ManualLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["ManualLimit"].ToString());
                        long? manualperlimit = string.IsNullOrEmpty(obj["ManualPerLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["ManualPerLimit"].ToString());
                        long? manualPerLimitMonth = string.IsNullOrEmpty(obj["ManualPerLimitMonth"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["ManualPerLimitMonth"].ToString());
                        long? manualPerLimitMonthBonus = string.IsNullOrEmpty(obj["ManualPerLimitMonthBonus"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["ManualPerLimitMonthBonus"].ToString());

                        //double groupon = string.IsNullOrEmpty(obj["Groupon"].ToString()) ? 0 : Convert.ToDouble(obj["Groupon"].ToString());
                        //double grouponper = string.IsNullOrEmpty(obj["GrouponPer"].ToString()) ? 0 : Convert.ToDouble(obj["GrouponPer"].ToString());
                        //double activity = string.IsNullOrEmpty(obj["Activity"].ToString()) ? 0 : Convert.ToDouble(obj["Activity"].ToString());
                        //double activityper = string.IsNullOrEmpty(obj["ActivityPer"].ToString()) ? 0 : Convert.ToDouble(obj["ActivityPer"].ToString());
                        double? newuser = string.IsNullOrEmpty(obj["NewUser"].ToString()) ? defuiltValue : Convert.ToDouble(obj["NewUser"].ToString());
                        double? newuserper = string.IsNullOrEmpty(obj["NewUserPer"].ToString()) ? defuiltValue : Convert.ToDouble(obj["NewUserPer"].ToString());

                        long? newuserlimit = string.IsNullOrEmpty(obj["NewUserLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["NewUserLimit"].ToString());
                        long? newuserperlimit = string.IsNullOrEmpty(obj["NewUserPerLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["NewUserPerLimit"].ToString());

                        long? newUserPerLimitMonth = string.IsNullOrEmpty(obj["NewUserPerLimitMonth"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["NewUserPerLimitMonth"].ToString());
                        long? newUserPerLimitMonthBonus = string.IsNullOrEmpty(obj["NewUserPerLimitMonthBonus"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["NewUserPerLimitMonthBonus"].ToString());

                        //double mobileverycode = string.IsNullOrEmpty(obj["MobileVeryCode"].ToString()) ? 0 : Convert.ToDouble(obj["MobileVeryCode"].ToString());
                        //double mobileverycodeper = string.IsNullOrEmpty(obj["MobileVeryCodePer"].ToString()) ? 0 : Convert.ToDouble(obj["MobileVeryCodePer"].ToString());
                        double? signin = string.IsNullOrEmpty(obj["SignIn"].ToString()) ? defuiltValue : Convert.ToDouble(obj["SignIn"].ToString());
                        double? signinper = string.IsNullOrEmpty(obj["SignInPer"].ToString()) ? defuiltValue : Convert.ToDouble(obj["SignInPer"].ToString());

                        long? signinlimit = string.IsNullOrEmpty(obj["SignInLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["SignInLimit"].ToString());
                        long? signinperlimit = string.IsNullOrEmpty(obj["SignInPerLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["SignInPerLimit"].ToString());
                        long? signInPerLimitMonth = string.IsNullOrEmpty(obj["SignInPerLimitMonth"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["SignInPerLimitMonth"].ToString());
                        long? signInPerLimitMonthBonus = string.IsNullOrEmpty(obj["SignInPerLimitMonthBonus"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["SignInPerLimitMonthBonus"].ToString());

                        double? personinfo = string.IsNullOrEmpty(obj["PersonInfo"].ToString()) ? defuiltValue : Convert.ToDouble(obj["PersonInfo"].ToString());
                        double? personinfoper = string.IsNullOrEmpty(obj["PersonInfoPer"].ToString()) ? defuiltValue : Convert.ToDouble(obj["PersonInfoPer"].ToString());

                        long? personinfolimit = string.IsNullOrEmpty(obj["PersonInfoLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["PersonInfoLimit"].ToString());
                        long? personinfoperlimit = string.IsNullOrEmpty(obj["PersonInfoPerLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["PersonInfoPerLimit"].ToString());
                        long? personInfoPerLimitMonth = string.IsNullOrEmpty(obj["PersonInfoPerLimitMonth"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["PersonInfoPerLimitMonth"].ToString());
                        long? personInfoPerLimitMonthBonus = string.IsNullOrEmpty(obj["PersonInfoPerLimitMonthBonus"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["PersonInfoPerLimitMonthBonus"].ToString());


                        double? lottery = string.IsNullOrEmpty(obj["Lottery"].ToString()) ? defuiltValue : Convert.ToDouble(obj["Lottery"].ToString());
                        double? lotteryper = string.IsNullOrEmpty(obj["LotteryPer"].ToString()) ? defuiltValue : Convert.ToDouble(obj["LotteryPer"].ToString());

                        long? lotterylimit = string.IsNullOrEmpty(obj["LotteryLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["LotteryLimit"].ToString());
                        long? lotteryperlimit = string.IsNullOrEmpty(obj["LotteryPerLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["LotteryPerLimit"].ToString());
                        long? lotteryPerLimitMonth = string.IsNullOrEmpty(obj["LotteryPerLimitMonth"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["LotteryPerLimitMonth"].ToString());
                        long? lotteryPerLimitMonthBonus = string.IsNullOrEmpty(obj["LotteryPerLimitMonthBonus"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["LotteryPerLimitMonthBonus"].ToString());


                        long? shopCost = string.IsNullOrEmpty(obj["ShopCost"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["ShopCost"].ToString());
                        long? shopCostPer = string.IsNullOrEmpty(obj["ShopCostPer"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["ShopCostPer"].ToString());
                        long? shopCostLimit = string.IsNullOrEmpty(obj["ShopCostLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["ShopCostLimit"].ToString());
                        long? shopCostPerLimit = string.IsNullOrEmpty(obj["ShopCostPerLimit"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["ShopCostPerLimit"].ToString());
                        long? shopCostPerLimitMonth = string.IsNullOrEmpty(obj["ShopCostPerLimitMonth"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["ShopCostPerLimitMonth"].ToString());
                        long? shopCostPerLimitMonthBonus = string.IsNullOrEmpty(obj["ShopCostPerLimitMonthBonus"].ToString()) ? defaultValuelong : Convert.ToInt64(obj["ShopCostPerLimitMonthBonus"].ToString());

                        var bonusLimitShopList = await bonusLimitShopRepo.GetBonusListByMallID(mallid);
                        var bonusLimitShopObj = bonusLimitShopList?.FirstOrDefault();
                        if (bonusLimitShopObj != null)
                        {
                            var oldomcc = bonusLimitShopObj.ToBsonDocument();
                            bonusLimitShopObj.TotalDay = shopCost;
                            bonusLimitShopObj.TotalPerDay = shopCostPer;
                            bonusLimitShopObj.TotalDayLimit = shopCostLimit;
                            bonusLimitShopObj.TotalPerDayLimit = shopCostPerLimit;
                            bonusLimitShopObj.TotalPerMonthLimit = shopCostPerLimitMonth;
                            bonusLimitShopObj.TotalPerMonth = shopCostPerLimitMonthBonus;
                            await bonusLimitShopRepo.UpdateAsync(x => x.ID == bonusLimitShopObj.ID, bonusLimitShopObj, oldomcc);
                        }
                        else
                        {
                            BonusLimitShop b1 = new BonusLimitShop()
                            {
                                MallID = mallid,
                                //MallName = mallname,
                                TotalDay = shopCost,
                                TotalPerDay = shopCostPer,
                                TotalDayLimit = shopCostLimit,
                                TotalPerDayLimit = shopCostPerLimit,
                                TotalPerMonthLimit = shopCostPerLimitMonth,
                                TotalPerMonth = shopCostPerLimitMonthBonus,
                                CreateTime = DateTime.Now,
                                UpdateTime = DateTime.Now,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name
                            };
                            await bonusLimitShopRepo.InsertAsync(b1);
                        }

                        var bonusLimitList = await bonusLimitRepo.GetBonusListByMallID(mallid);

                        var bonussumTemp = bonusLimitList.Where(x => x.BonusAction == BonusAction.BonusSum).FirstOrDefault();
                        if (bonussumTemp != null)
                        {
                            var oldomcc = bonussumTemp.ToBsonDocument();
                            bonussumTemp.TotalDay = bonussum;
                            bonussumTemp.TotalDayLimit = bonussumlimt;
                            //bonussumTemp.TotalPerDayLimit = bonussumprelimit;
                            await bonusLimitRepo.UpdateAsync(x => x.ID == bonussumTemp.ID, bonussumTemp, oldomcc);
                        }
                        else
                        {
                            BonusLimit b1 = new BonusLimit()
                            {
                                MallID = mallid,
                                //MallName = mallname,
                                BonusAction = BonusAction.BonusSum,
                                TotalDay = bonussum,
                                TotalDayLimit = bonussumlimt,
                                //TotalPerDayLimit = bonussumprelimit,
                                CreateTime = DateTime.Now,
                                UpdateTime = DateTime.Now,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name
                            };
                            await bonusLimitRepo.InsertAsync(b1);
                        }

                        var costTemp = bonusLimitList.Where(x => x.BonusAction == BonusAction.Cost).FirstOrDefault();
                        if (costTemp != null)
                        {
                            var oldomcc = costTemp.ToBsonDocument();
                            costTemp.TotalDay = cost;
                            costTemp.TotalPerDay = costper;
                            costTemp.TotalDayLimit = costlimit;
                            costTemp.TotalPerDayLimit = costperlimit;
                            costTemp.TotalPerMonthLimit = costPerLimitMonth;
                            costTemp.TotalPerMonth = costPerLimitMonthBonus;
                            await bonusLimitRepo.UpdateAsync(x => x.ID == costTemp.ID, costTemp, oldomcc);
                        }
                        else
                        {
                            BonusLimit b1 = new BonusLimit()
                            {
                                MallID = mallid,
                                //MallName = mallname,
                                BonusAction = BonusAction.Cost,
                                TotalDay = cost,
                                TotalPerDay = costper,
                                TotalDayLimit = costlimit,
                                TotalPerDayLimit = costperlimit,
                                TotalPerMonthLimit = costPerLimitMonth,
                                TotalPerMonth = costPerLimitMonthBonus,
                                CreateTime = DateTime.Now,
                                UpdateTime = DateTime.Now,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name
                            };
                            await bonusLimitRepo.InsertAsync(b1);
                        }

                        //var costscanTemp = bonusLimitList.Where(x => x.BonusAction == BonusAction.CostScan).FirstOrDefault();
                        //if (costscanTemp != null)
                        //{
                        //    var oldomcc = costscanTemp.ToBsonDocument();
                        //    costscanTemp.TotalDay = costscan;
                        //    costscanTemp.TotalPerDay = costscanper;
                        //    await bonusLimitRepo.UpdateAsync(x => x.ID == costscanTemp.ID, costscanTemp, oldomcc);
                        //}
                        //else
                        //{
                        //    BonusLimit b1 = new BonusLimit()
                        //    {
                        //        MallID = mallid,
                        //        MallName = mallname,
                        //        BonusAction = BonusAction.CostScan,
                        //        TotalDay = costscan,
                        //        TotalPerDay = costscanper,
                        //        CreateTime = DateTime.Now,
                        //        UpdateTime = DateTime.Now,
                        //        UpdatorID = Identity.CMSUser.ID,
                        //        Updator = Identity.CMSUser.Name
                        //    };
                        //    await bonusLimitRepo.InsertAsync(b1);
                        //}

                        //var costphotographTemp = bonusLimitList.Where(x => x.BonusAction == BonusAction.CostPhotograph).FirstOrDefault();
                        //if (costphotographTemp != null)
                        //{
                        //    var oldomcc = costphotographTemp.ToBsonDocument();
                        //    costphotographTemp.TotalDay = costphotograph;
                        //    costphotographTemp.TotalPerDay = costphotographper;
                        //    await bonusLimitRepo.UpdateAsync(x => x.ID == costphotographTemp.ID, costphotographTemp, oldomcc);
                        //}
                        //else
                        //{
                        //    BonusLimit b1 = new BonusLimit()
                        //    {
                        //        MallID = mallid,
                        //        MallName = mallname,
                        //        BonusAction = BonusAction.CostPhotograph,
                        //        TotalDay = costphotograph,
                        //        TotalPerDay = costphotographper,
                        //        CreateTime = DateTime.Now,
                        //        UpdateTime = DateTime.Now,
                        //        UpdatorID = Identity.CMSUser.ID,
                        //        Updator = Identity.CMSUser.Name
                        //    };
                        //    await bonusLimitRepo.InsertAsync(b1);
                        //}

                        var manualTemp = bonusLimitList.Where(x => x.BonusAction == BonusAction.Manual).FirstOrDefault();
                        if (manualTemp != null)
                        {
                            var oldomcc = manualTemp.ToBsonDocument();
                            manualTemp.TotalDay = manual;
                            manualTemp.TotalPerDay = manualper;
                            manualTemp.TotalDayLimit = manuallimit;
                            manualTemp.TotalPerDayLimit = manualperlimit;
                            manualTemp.TotalPerMonthLimit = manualPerLimitMonth;
                            manualTemp.TotalPerMonth = manualPerLimitMonthBonus;
                            await bonusLimitRepo.UpdateAsync(x => x.ID == manualTemp.ID, manualTemp, oldomcc);
                        }
                        else
                        {
                            BonusLimit b1 = new BonusLimit()
                            {
                                MallID = mallid,
                                //MallName = mallname,
                                BonusAction = BonusAction.Manual,
                                TotalDay = manual,
                                TotalPerDay = manualper,
                                TotalDayLimit = manuallimit,
                                TotalPerDayLimit = manualperlimit,
                                TotalPerMonthLimit = manualPerLimitMonth,
                                TotalPerMonth = manualPerLimitMonthBonus,
                                CreateTime = DateTime.Now,
                                UpdateTime = DateTime.Now,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name
                            };
                            await bonusLimitRepo.InsertAsync(b1);
                        }

                        var signinTemp = bonusLimitList.Where(x => x.BonusAction == BonusAction.SignIn).FirstOrDefault();
                        if (signinTemp != null)
                        {
                            var oldomcc = signinTemp.ToBsonDocument();
                            signinTemp.TotalDay = signin;
                            signinTemp.TotalPerDay = signinper;
                            signinTemp.TotalDayLimit = signinlimit;
                            signinTemp.TotalPerDayLimit = signinperlimit;
                            signinTemp.TotalPerMonthLimit = signInPerLimitMonth;
                            signinTemp.TotalPerMonth = signInPerLimitMonthBonus;
                            await bonusLimitRepo.UpdateAsync(x => x.ID == signinTemp.ID, signinTemp, oldomcc);
                        }
                        else
                        {
                            BonusLimit b1 = new BonusLimit()
                            {
                                MallID = mallid,
                                //MallName = mallname,
                                BonusAction = BonusAction.SignIn,
                                TotalDay = signin,
                                TotalPerDay = signinper,
                                TotalDayLimit = signinlimit,
                                TotalPerDayLimit = signinperlimit,
                                TotalPerMonthLimit = signInPerLimitMonth,
                                TotalPerMonth = signInPerLimitMonthBonus,
                                CreateTime = DateTime.Now,
                                UpdateTime = DateTime.Now,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name
                            };
                            await bonusLimitRepo.InsertAsync(b1);
                        }

                        var newuserTemp = bonusLimitList.Where(x => x.BonusAction == BonusAction.NewUser).FirstOrDefault();
                        if (newuserTemp != null)
                        {
                            var oldomcc = newuserTemp.ToBsonDocument();
                            newuserTemp.TotalDay = newuser;
                            newuserTemp.TotalPerDay = newuserper;
                            newuserTemp.TotalDayLimit = newuserlimit;
                            newuserTemp.TotalPerDayLimit = newuserperlimit;
                            newuserTemp.TotalPerMonthLimit = newUserPerLimitMonth;
                            newuserTemp.TotalPerMonth = newUserPerLimitMonthBonus;
                            await bonusLimitRepo.UpdateAsync(x => x.ID == newuserTemp.ID, newuserTemp, oldomcc);
                        }
                        else
                        {
                            BonusLimit b1 = new BonusLimit()
                            {
                                MallID = mallid,
                                //MallName = mallname,
                                BonusAction = BonusAction.NewUser,
                                TotalDay = newuser,
                                TotalPerDay = newuserper,
                                TotalDayLimit = newuserlimit,
                                TotalPerDayLimit = newuserperlimit,
                                TotalPerMonthLimit = newUserPerLimitMonth,
                                TotalPerMonth = newUserPerLimitMonthBonus,
                                CreateTime = DateTime.Now,
                                UpdateTime = DateTime.Now,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name
                            };
                            await bonusLimitRepo.InsertAsync(b1);
                        }

                        var personinfoTemp = bonusLimitList.Where(x => x.BonusAction == BonusAction.PersonInfo).FirstOrDefault();
                        if (personinfoTemp != null)
                        {
                            var oldomcc = personinfoTemp.ToBsonDocument();
                            personinfoTemp.TotalDay = personinfo;
                            personinfoTemp.TotalPerDay = personinfoper;
                            personinfoTemp.TotalDayLimit = personinfolimit;
                            personinfoTemp.TotalPerDayLimit = personinfoperlimit;
                            personinfoTemp.TotalPerMonthLimit = personInfoPerLimitMonth;
                            personinfoTemp.TotalPerMonth = personInfoPerLimitMonthBonus;
                            await bonusLimitRepo.UpdateAsync(x => x.ID == personinfoTemp.ID, personinfoTemp, oldomcc);
                        }
                        else
                        {
                            BonusLimit b1 = new BonusLimit()
                            {
                                MallID = mallid,
                                //MallName = mallname,
                                BonusAction = BonusAction.PersonInfo,
                                TotalDay = personinfo,
                                TotalPerDay = personinfoper,
                                TotalDayLimit = personinfolimit,
                                TotalPerDayLimit = personinfoperlimit,
                                TotalPerMonthLimit = personInfoPerLimitMonth,
                                TotalPerMonth = personInfoPerLimitMonthBonus,
                                CreateTime = DateTime.Now,
                                UpdateTime = DateTime.Now,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name
                            };
                            await bonusLimitRepo.InsertAsync(b1);
                        }

                        var lotteryTemp = bonusLimitList.Where(x => x.BonusAction == BonusAction.Lottery).FirstOrDefault();
                        if (lotteryTemp != null)
                        {
                            var oldomcc = lotteryTemp.ToBsonDocument();
                            lotteryTemp.TotalDay = lottery;
                            lotteryTemp.TotalPerDay = lotteryper;
                            lotteryTemp.TotalDayLimit = lotterylimit;
                            lotteryTemp.TotalPerDayLimit = lotteryperlimit;
                            lotteryTemp.TotalPerMonthLimit = lotteryPerLimitMonth;
                            lotteryTemp.TotalPerMonth = lotteryPerLimitMonthBonus;
                            await bonusLimitRepo.UpdateAsync(x => x.ID == lotteryTemp.ID, lotteryTemp, oldomcc);
                        }
                        else
                        {
                            BonusLimit b1 = new BonusLimit()
                            {
                                MallID = mallid,
                                //MallName = mallname,
                                BonusAction = BonusAction.Lottery,
                                TotalDay = lottery,
                                TotalPerDay = lotteryper,
                                TotalDayLimit = lotterylimit,
                                TotalPerDayLimit = lotteryperlimit,
                                TotalPerMonthLimit = lotteryPerLimitMonth,
                                TotalPerMonth = lotteryPerLimitMonthBonus,
                                CreateTime = DateTime.Now,
                                UpdateTime = DateTime.Now,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name
                            };
                            await bonusLimitRepo.InsertAsync(b1);
                        }


                        flag = true;
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { success = flag, err = ex.Message });
                }

            }
            else
            {
                return Json(new { success = flag, err = "发生错误，请重试！" });
            }
            return Json(new { success = flag });
        }

        #endregion


        #region 卡号配置
        /// <summary>
        /// 卡号配置
        /// </summary>
        /// <returns></returns>
        //[ThirdCrm]
        [CheckPermission(PermissionList.MallCardSettingList)]
        public async Task<ActionResult> CardNoConfig()
        {
            ViewBag.mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        //[ThirdCrm]
        [CheckPermission(PermissionList.MallCardSettingEdit)]
        public async Task<JsonResult> DoCardNoConfig(long mallID, string postData)
        {
            var flag = false;
            var err = string.Empty;
            if (!string.IsNullOrEmpty(postData))
            {
                var mallcardsetting = JsonConvert.DeserializeObject<MallCardSetting>(postData, settings);

                var entity = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
                if (entity != null)
                {
                    var oldentity = entity.ToBsonDocument();
                    entity.IsCardNoDefault = mallcardsetting.IsCardNoDefault;
                    entity.CardNoPre = mallcardsetting.CardNoPre;
                    entity.CardNoLength = mallcardsetting.CardNoLength;
                    //entity.IsDisplayDefault = mallcardsetting.IsDisplayDefault;
                    entity.CodeDisplayMode = mallcardsetting.CodeDisplayMode;
                    entity.IsCodeRefresh = mallcardsetting.IsCodeRefresh;
                    entity.CodeActiveRefreshNumber = mallcardsetting.CodeActiveRefreshNumber;
                    entity.UpdatorID = Identity.CMSUser.ID;
                    entity.Updator = Identity.CMSUser.Name;
                    entity.UpdateTime = DateTime.Now;
                    await mallCardSettingRepo.UpdateAsync(x => x.ID == entity.ID, entity, oldentity);
                    flag = true;
                }
                else
                {
                    MallCardSetting model = new MallCardSetting();
                    model.MallID = mallID;
                    model.IsCardNoDefault = mallcardsetting.IsCardNoDefault;
                    model.CardNoPre = mallcardsetting.CardNoPre;
                    model.CardNoLength = mallcardsetting.CardNoLength;
                    //model.IsDisplayDefault = mallcardsetting.IsDisplayDefault;
                    model.CodeDisplayMode = mallcardsetting.CodeDisplayMode;
                    model.IsCodeRefresh = mallcardsetting.IsCodeRefresh;
                    model.CodeActiveRefreshNumber = mallcardsetting.CodeActiveRefreshNumber;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.UpdateTime = DateTime.Now;
                    await mallCardSettingRepo.InsertAsync(model);
                    flag = true;
                }
                return Json(new { success = flag });
            }
            else
            {
                return Json(new { success = flag, err = "数据出错，请重试！" });
            }
        }
        #endregion
    }
}