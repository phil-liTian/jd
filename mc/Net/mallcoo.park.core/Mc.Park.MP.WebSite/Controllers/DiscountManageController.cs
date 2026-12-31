using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Service.ContractModel;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filter;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using RabbitMQ.Client.Framing.Impl;
using System.Text;

namespace Mc.Park.MP.WebSite.Controllers
{
    //[MallPermission]
    public class DiscountManageController : BaseController
    {
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        private static ParkDiscountSettingRepo parkDiscountSettingRepo = RepositoryContainer.Resolve<ParkDiscountSettingRepo>();
        private static ParkDiscountSettingDicRepo parkDiscountSettingDicRepo = RepositoryContainer.Resolve<ParkDiscountSettingDicRepo>();
        private static MallRightsRepo mallRightsRepo = RepositoryContainer.Resolve<MallRightsRepo>();
        private static DZFRXTDBounsRepo dZFRXTDBounsRepo = RepositoryContainer.Resolve<DZFRXTDBounsRepo>();
        private static ParkCouponWhiteListRepo parkCouponWhiteListRepo = RepositoryContainer.Resolve<ParkCouponWhiteListRepo>();
        private static DZMemberRightSetRepo dzMemberRightRepo = RepositoryContainer.Resolve<DZMemberRightSetRepo>();
        private static DZHuaRunCDSettingRepo dzHuaRunCDSettingRepo = RepositoryContainer.Resolve<DZHuaRunCDSettingRepo>();
        private static HqgParkCouponSetRepo hqgParkCouponSetRepo = RepositoryContainer.Resolve<HqgParkCouponSetRepo>();
        private static DZCommonRightSetRepo dzCommonRightSetRepo = RepositoryContainer.Resolve<DZCommonRightSetRepo>();
        private static RandomReductionRepo randomReductionRepo = RepositoryContainer.Resolve<RandomReductionRepo>();
        private static RandomItemRepo randomItemRepo = RepositoryContainer.Resolve<RandomItemRepo>();
        private static RandomItemBudgetDataRepo randomItemBudgetDataRepo = RepositoryContainer.Resolve<RandomItemBudgetDataRepo>();
        private static ShopReductionFactoryRepo shopReductionFactoryRepo = RepositoryContainer.Resolve<ShopReductionFactoryRepo>();
        private static ShopReductionBudgetRepo shopReductionBudgetRepo = RepositoryContainer.Resolve<ShopReductionBudgetRepo>();
        private static string connStringHidden = DBConfig.ParkHidden.ConnString;
        private static IGCDiscountRuleRepo igcDiscountRuleRepo = RepositoryContainer.Resolve<IGCDiscountRuleRepo>();
        private static IGCDiscountBonusRuleRepo igcDiscountBonusRuleRepo = RepositoryContainer.Resolve<IGCDiscountBonusRuleRepo>();
        private static XTDParkBonusSettingRepo xTDParkBonusSettingRepo = RepositoryContainer.Resolve<XTDParkBonusSettingRepo>();
        private static CustomizedMemberRightSetRepo customizedMemberRightSetRepo = RepositoryContainer.Resolve<CustomizedMemberRightSetRepo>();
        private static BonusLimitSettingRepo bonusLimitSettingRepo = RepositoryContainer.Resolve<BonusLimitSettingRepo>();  
        private static XFCMemberRightSetRepo xFCMemberRightSetRepo = RepositoryContainer.Resolve<XFCMemberRightSetRepo>(); 

        [CheckPermission(ParkPermission.DiscountManage)]
        public ActionResult Index()
        {
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<JsonResult> GetDiscount(long mallID)
        {
            try
            {
                Dictionary<string, List<ParkDiscountSetting>> result = new Dictionary<string, List<ParkDiscountSetting>>();
                List<ParkDiscountSetting> reslutList = new List<ParkDiscountSetting>();
                var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Enum.Status.Normal);
                List<ParkDiscountSetting> list = await parkDiscountSettingRepo.GetListAsync(x => x.MallID == mallID);
                var dic = await parkDiscountSettingDicRepo.GetListAsync();
                foreach (var park in parkList)
                {
                    var temp = list.Where(x => x.PID == park.ID).OrderByDescending(x => x.IsStandard).ThenByDescending(x => x.SortWeight).ToList();
                    reslutList = new List<ParkDiscountSetting>();
                    foreach (var itemDic in dic.OrderByDescending(x => x.SortWeight))
                    {
                        var isIn = temp.Where(x => x.DiscountName == itemDic.DiscountName).FirstOrDefault();
                        if (isIn != null)
                        {
                            reslutList.Add(isIn);
                        }
                        else
                        {
                            ParkDiscountSetting tempItem = new ParkDiscountSetting();
                            tempItem.IsStandard = true;
                            tempItem.IsOpen = true;
                            tempItem.MallID = mallID;
                            tempItem.PID = park.ID;
                            tempItem.DiscountName = itemDic.DiscountName;
                            tempItem.QueryUrl = itemDic.QueryUrl;
                            tempItem.DeductUrl = itemDic.DeductUrl;
                            tempItem.RollbackUrl = itemDic.RollbackUrl;
                            tempItem.OrderRecord = itemDic.OrderRecord;
                            tempItem.SortWeight = itemDic.SortWeight;
                            reslutList.Add(tempItem);
                        }

                    }

                    if (temp.Count > 0)
                    {
                        var isNoStandard = temp.Where(x => x.IsStandard == false);
                        reslutList.AddRange(isNoStandard);
                    }

                    string key = $"{park.ParkName}&&&&{park.ID}";
                    if (!result.Keys.Contains(key))
                    {
                        result.Add(key, reslutList);
                    }
                }

                return Json(new { success = true, data = JsonConvert.SerializeObject(result) });
            }
            catch (Exception ex)
            {

                return Json(new { success = false, err = ex.Message });
            }

        }

        [CheckPermission(ParkPermission.DiscountManage)]
        [HttpPost]
        public async Task<JsonResult> SaveDiscount(List<ParkDiscountSetting> list)
        {
            try
            {
                if (list != null && list.Count > 0)
                {
                    foreach (var model in list)
                    {
                        if (model.DiscountName == "delete")
                        {
                            await parkDiscountSettingRepo.DeleteOneAsync(model.ID);
                            continue;
                        }
                        #region 
                        if (model.ID > 0)//编辑;
                        {
                            var entity = await parkDiscountSettingRepo.GetAsync(model.ID);
                            var oldEntity = entity.ToBsonDocument();
                            entity.IsOpen = model.IsOpen;
                            if (!model.IsStandard)
                            {
                                entity.QueryUrl = model.QueryUrl;
                                entity.DeductUrl = model.DeductUrl;
                                entity.RollbackUrl = model.RollbackUrl;
                                entity.OrderRecord = model.OrderRecord;
                                entity.DiscountName = model.DiscountName;
                                entity.SortWeight = model.SortWeight;
                                entity.BackUrl = model.BackUrl;
                            }
                            else
                            {
                                entity.SortWeight = model.SortWeight;
                            }
                            entity.DefaultCheck = model.DefaultCheck;
                            entity.UpdateID = Identity.CMSUser.ID;
                            entity.UpdateUserName = Identity.CMSUser.Name;

                            await parkDiscountSettingRepo.UpdateAsync(x => x.ID == entity.ID, entity, oldEntity);
                        }
                        else//新增
                        {
                            ////验证停车场ID是否已经存在
                            //if (await parkRepo.IsExsitsParkID(model.MallID, model.ParkID))
                            //{
                            //    return Json(new { success = !flag, err = "该停车场ID已经存在，不能重复添加" });
                            //}

                            if (!model.IsStandard)
                            {
                                List<ParkDiscountSetting> temp = await parkDiscountSettingRepo.GetSortList(model.MallID, model.PID);
                                if (temp.Count > 0)
                                {
                                    model.SortWeight = temp[0].SortWeight + 50;
                                }
                                else
                                {
                                    model.SortWeight = 1000;
                                }
                            }
                            model.UpdateID = Identity.CMSUser.ID;
                            model.UpdateUserName = Identity.CMSUser.Name;

                            await parkDiscountSettingRepo.InsertAsync(model, writeConcern: WriteConcern.Acknowledged);
                        }
                        #endregion
                    }
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        //[CheckPermission(ParkPermission.DiscountManage)]
        [HttpPost]
        public async Task<JsonResult> GetClone(long ID)
        {
            try
            {
                ParkDiscountSetting result = new ParkDiscountSetting();
                result = await parkDiscountSettingRepo.GetAsync(ID);
                if (result != null)
                {
                    return Json(new { success = true, data = JsonConvert.SerializeObject(result) });
                }
                else
                {
                    return Json(new { success = false, err = "需要拷贝的【优惠规则编号】没有对应项！" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 车场，商场级信息配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkRightsSet()
        {
            var item = await mallRightsRepo.GetAsync(x => x.mallID == Identity.MallID);
            List<long> parkIDList = new List<long>();
            var parkList = await parkRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Enum.Status.Normal);
            if (parkList != null)
            {
                parkIDList = parkList.Select(x => x.ID).ToList();
            }
            var parkDiscount = await parkDiscountSettingRepo.GetListAsync(x => x.MallID == Identity.MallID);
            ViewBag.model = item;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> RightsSet()
        {
            var item = await mallRightsRepo.GetAsync(x => x.mallID == Identity.MallID);
            List<long> parkIDList = new List<long>();
            var parkList = await parkRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Enum.Status.Normal);
            if (parkList != null)
            {
                parkIDList = parkList.Select(x => x.ID).ToList();
            }
            var parkDiscount = await parkDiscountSettingRepo.GetListAsync(x => x.MallID == Identity.MallID);
            ViewBag.model = item;
            ViewBag.list = parkDiscount;
            ViewBag.parkList = parkIDList;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveRights(string formData)
        {
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.MallRights>(formData, settings);
                    #region 
                    if (model.ID > 0)//编辑;
                    {
                        var entity = await mallRightsRepo.GetAsync(model.ID);
                        if (entity != null)
                        {
                            var oldEntity = entity.ToBsonDocument();
                            entity.IsRightsUsedOnlyByMember = model.IsRightsUsedOnlyByMember;
                            entity.DeduContent = model.DeduContent;
                            entity.Standard = model.Standard;
                            entity.Nosec = model.Nosec;
                            entity.UpdateTime = DateTime.Now;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.Updator = Identity.CMSUser.Name;
                            await mallRightsRepo.UpdateAsync(entity.ID, entity, oldEntity);
                        }
                    }
                    else//新增
                    {
                        await mallRightsRepo.InsertAsync(model);
                    }
                    #endregion
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        public class ParkDiscountSettingModel
        {
            /// <summary>
            /// 主键 也作为优惠编号
            /// </summary>
            public long ID { get; set; }

            /// <summary>
            /// 商场ID
            /// </summary>
            public long MallID { get; set; }

            /// <summary>
            ///车场ID
            /// </summary>
            public long PID { get; set; }

            /// <summary>
            /// 车场名称
            /// </summary>
            public long ParkName { get; set; }

            /// <summary>
            /// 是否为标准优惠
            /// </summary>
            public bool IsStandard { get; set; }

            /// <summary>
            /// 优惠名称
            /// </summary>
            public string DiscountName { get; set; }

            /// <summary>
            /// 查询地址
            /// </summary>
            public string QueryUrl { get; set; }

            /// <summary>
            /// 核销地址
            /// </summary>
            public string DeductUrl { get; set; }

            /// <summary>
            /// 回滚地址
            /// </summary>
            public string RollbackUrl { get; set; }

            /// <summary>
            /// 是否开启
            /// </summary>
            public bool IsOpen { get; set; }

            public ParkDiscountSettingModel(ParkDiscountSetting item, string parkName)
            {
                ID = item.ID;
                MallID = item.MallID;
                PID = item.PID;
                ParkName = ParkName;
                IsOpen = item.IsOpen;
                IsStandard = item.IsStandard;
                DiscountName = item.DiscountName;
                QueryUrl = item.QueryUrl;
                DeductUrl = item.DeductUrl;
                RollbackUrl = item.RollbackUrl;
            }
        }


        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> SetStandardData(string update, long update_mallID = 0)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                sb.Append($"内容:<br/>");
                var dic = await parkDiscountSettingDicRepo.GetListAsync();
                List<Entity.Park> parkList = new List<Entity.Park>();
                if (update_mallID == 0)
                {
                    parkList = await parkRepo.GetListAsync(x => x.Status != Enum.Status.Deleted);
                }
                else
                {
                    parkList = await parkRepo.GetListAsync(x => x.MallID == update_mallID && x.Status != Enum.Status.Deleted);
                }
                foreach (var park in parkList)
                {
                    sb.Append($"车场名称:{park.ParkName}（{park.ID}）");
                    List<ParkDiscountSetting> list = await parkDiscountSettingRepo.GetListAsync(x => x.PID == park.ID && x.IsStandard == true);
                    if (list == null || list.Count == 0 || (!string.IsNullOrWhiteSpace(update)))
                    {
                        foreach (var itemDic in dic)
                        {
                            var isIn = list.Where(x => x.DiscountName == itemDic.DiscountName).FirstOrDefault();
                            if (isIn != null)
                            {
                                var oldEntity = isIn.ToBsonDocument();
                                isIn.PID = park.ID;
                                isIn.MallID = park.MallID;
                                isIn.DiscountName = itemDic.DiscountName;
                                isIn.QueryUrl = itemDic.QueryUrl;
                                isIn.DeductUrl = itemDic.DeductUrl;
                                isIn.RollbackUrl = itemDic.RollbackUrl;
                                isIn.OrderRecord = itemDic.OrderRecord;
                                isIn.UpdateID = Identity.CMSUser.ID;
                                isIn.UpdateUserName = Identity.CMSUser.Name;
                                isIn.IsOpen = true;
                                await parkDiscountSettingRepo.UpdateAsync(x => x.ID == isIn.ID, isIn, oldEntity);
                            }
                            else
                            {
                                ParkDiscountSetting tempItem = new ParkDiscountSetting();
                                tempItem.IsStandard = true;
                                tempItem.IsOpen = true;
                                tempItem.MallID = park.MallID;
                                tempItem.PID = park.ID;
                                tempItem.DiscountName = itemDic.DiscountName;
                                tempItem.QueryUrl = itemDic.QueryUrl;
                                tempItem.DeductUrl = itemDic.DeductUrl;
                                tempItem.RollbackUrl = itemDic.RollbackUrl;
                                tempItem.OrderRecord = itemDic.OrderRecord;
                                tempItem.UpdateID = Identity.CMSUser.ID;
                                tempItem.UpdateUserName = Identity.CMSUser.Name;
                                await parkDiscountSettingRepo.InsertAsync(tempItem);
                            }
                        }
                    }
                    sb.Append($"<br/>");
                }
            }
            catch (Exception ex)
            {
                sb.Append($"<br/>报错内容:{ex.Message}");
            }
            ViewBag.result = sb.ToString();
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> FRXTDBouns(long ParkID)
        {

            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
                ViewBag.CardLevels = memberCardConfigList.Data.Select(x => x.Title).ToList();
            //ViewBag.CardLevels = new List<string> { "体验卡", "银卡" };
            ViewBag.mallID = Identity.MallID;
            ViewBag.ParkID = ParkID;

            var list = await dZFRXTDBounsRepo.GetDZFRXTDBounsList(Identity.MallID, ParkID);
            ViewBag.list = list;

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DoFRXTDBouns(List<DZFRXTDBouns> list, long mallID, long ParkID)
        {
            try
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                await dZFRXTDBounsRepo.DeleteManyAsync(x => x.MallID == mallID && x.ParkID == ParkID && x.Type == 0);
                if (list != null && list.Count > 0)
                {
                    list.ForEach(item =>
                    {
                        item.Type = 0;
                        item.UpdateTime = DateTime.Now;
                        item.Updator = Identity.CMSUser.Name;
                        item.UpdatorID = Identity.CMSUser.ID;
                    });
                    await dZFRXTDBounsRepo.InsertBatchAsync(list);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    err = ex.Message
                });
            }

            return Json(new
            {
                success = true
            });
        }



        #region 大悦城定制优惠
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DYCAmount(long ParkID)
        {
            ViewBag.mallID = Identity.MallID;
            ViewBag.ParkID = ParkID;

            var data = await dZFRXTDBounsRepo.GetDycData(Identity.MallID, ParkID, 1);
            ViewBag.data = data;

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DoDYCAmount(string formData)
        {
            try
            {
                bool success = false;
                string err = "错误，操作失败！";

                DZFRXTDBouns model = JsonConvert.DeserializeObject<DZFRXTDBouns>(formData, settings);

                //var l = ids.Split(',').Where(x => rechargeRulesList.Exists(y => y.ID.ToString() == x));
                //var l1 = ids.Split(',').Where(x => !rechargeRulesList.Exists(y => y.ID.ToString() == x));
                //return null;
                if (model != null)
                {
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    if (!string.IsNullOrEmpty(model.ID))
                    {
                        var dycData = await dZFRXTDBounsRepo.GetAsync(model.ID);
                        if (dycData == null)
                        {
                            return Json(new
                            {
                                success = false,
                                err = "参数异常"
                            });
                        }
                        if (dycData.MallID != model.MallID)
                        {
                            return Json(new
                            {
                                success = false,
                                err = "参数异常"
                            });
                        }
                        if (dycData.Type == 1)
                        {
                            dycData.socre = Math.Floor(model.socre * 100);
                            dycData.price = Math.Floor(model.price * 100);
                            dycData.OrderLimitType = model.OrderLimitType;
                            dycData.OrderUseNumber = Math.Floor(model.OrderUseNumber * 100);
                            dycData.UpdateTime = DateTime.Now;
                            dycData.Updator = Identity.CMSUser.Name;
                            dycData.UpdatorID = Identity.CMSUser.ID;
                            await dZFRXTDBounsRepo.UpdateOneAsync(dycData.ID, dycData);
                        }
                    }
                    else
                    {
                        model.socre = Math.Floor(model.socre * 100);
                        model.price = Math.Floor(model.price * 100);
                        model.OrderUseNumber = Math.Floor(model.OrderUseNumber * 100);
                        model.UpdateTime = DateTime.Now;
                        model.Updator = Identity.CMSUser.Name;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Type = 1;
                        await dZFRXTDBounsRepo.InsertOneAsync(model);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    err = ex.Message
                });
            }

            return Json(new
            {
                success = true
            });
        }

        //[CheckPermission(ParkPermission.MallParkEdit)]
        //public async Task<ActionResult> DoDYCAmount(List<DZFRXTDBouns> list, long mallID, long ParkID)
        //{
        //    try
        //    {
        //        await dZFRXTDBounsRepo.DeleteManyAsync(x => x.MallID == mallID && x.ParkID == ParkID);
        //        if (list != null && list.Count > 0)
        //        {
        //            await dZFRXTDBounsRepo.InsertBatchAsync(list);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            err = ex.Message
        //        });
        //    }

        //    return Json(new
        //    {
        //        success = true
        //    });
        //}
        #endregion

        #region 上海新天地  XTD
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XTDParkBonus(long mallID, long parkID, int version = 0)
        {
            var xTDParkBonusSetting = await xTDParkBonusSettingRepo.GetAsync(n => n.MallID == mallID && n.ParkID == parkID);
            ViewBag.model = xTDParkBonusSetting;
            ViewBag.MallID = mallID;
            ViewBag.ParkID = parkID;
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);
            ViewBag.MemberCardConfigList = await DiscountCoreController.GetMemberCardInfo(Identity.MallID);
            ViewBag.version = version;
            return View();
        }
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XTDParkBonusRulesEdit()
        {
            return View();
        }
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> SaveXTDParkBonusRules(string formData, long id, long mallID, long parkID)
        {
            try
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                var config = await xTDParkBonusSettingRepo.GetAsync(id);
                if (config == null)
                {
                    config = new XTDParkBonusSetting() { MallID = mallID, ParkID = parkID, CreateTime = DateTime.Now, IsIntellegent = true, BonusZeroLimit = true };
                }
                else
                {
                    if (config.MallID != mallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    config.UpdateTime = DateTime.Now;
                    config.UpdatorID = Identity.CMSUser.ID;
                    config.Updator = Identity.CMSUser.Name;
                }
                if (config.ParkBonusRulesList == null || config.ParkBonusRulesList.Count == 0)
                {
                    config.ParkBonusRulesList = new List<ParkBonusRules>();
                }
                var count = config.ParkBonusRulesList.Count + 1;
                var parkBonusRules = JsonConvert.DeserializeObject<ParkBonusRules>(formData, settings);
                parkBonusRules.BonusRulesID = count;
                parkBonusRules.BonusRulesStatus = Status.Normal;
                config.ParkBonusRulesList.Add(parkBonusRules);
                await xTDParkBonusSettingRepo.UpdateAsync(config.ID, config, true);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    err = ex.Message
                });
            }
            return Json(new { success = true });
        }
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<JsonResult> GetTimeTypeList(long id)
        {
            List<int> list = new List<int>();
            var config = await xTDParkBonusSettingRepo.GetAsync(id);
            if (config != null && config.ParkBonusRulesList != null && config.ParkBonusRulesList.Count > 0)
            {
                config.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList().ForEach(y => list.Add((int)y.BonusConvertTimeType));
            }
            return Json(list);
        }
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoEditXTDParkBonus(string formData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<XTDParkBonusSetting>(formData, settings);
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (model.ID > 0)//编辑
                {
                    var config = await xTDParkBonusSettingRepo.GetAsync(model.ID);
                    if (config == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (config.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    config.BonusZeroLimit = model.BonusZeroLimit;
                    config.IsIntellegent = model.IsIntellegent;
                    config.LimitRightsNum = model.LimitRightsNum;
                    config.IsLimitRight = model.IsLimitRight;
                    config.IsLimitByCard = model.IsLimitByCard;
                    config.LimitUserRightsNum = model.LimitUserRightsNum;
                    config.XTDParkBonusCardRuleSetList = model.XTDParkBonusCardRuleSetList;
                    config.IsLimitPlateNoRight = model.IsLimitPlateNoRight;
                    config.IsUsedPlateNoDailyLimit = model.IsUsedPlateNoDailyLimit;
                    config.UsedPlateNoDailyLimit = model.UsedPlateNoDailyLimit;
                    config.IsLimitPlateNoDailyLimit = model.IsLimitPlateNoDailyLimit;
                    config.LimitPlateNoDailyLimit = model.LimitPlateNoDailyLimit;
                    config.LimitPlateNoMonthLimit = model.LimitPlateNoMonthLimit;
                    config.UpdateTime = DateTime.Now;
                    config.UpdatorID = Identity.CMSUser.ID;
                    config.Updator = Identity.CMSUser.Name;
                    await xTDParkBonusSettingRepo.UpdateAsync(model.ID, config);
                }
                else
                {
                    model.CreateTime = DateTime.Now;
                    await xTDParkBonusSettingRepo.InsertAsync(model);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    err = ex.ToString()
                });
            }
            return Json(new { success = true });
        }
        /// <summary>
        /// 修改积分配置状态（正常，删除）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ChangeXTDBonusRulesStatus(long id, long bonusRulesId, Status status)
        {
            var flag = false;
            try
            {
                List<ParkBonusRules> list = new List<ParkBonusRules>();
                var config = await xTDParkBonusSettingRepo.GetAsync(id);
                if (config != null)
                {
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(config.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    foreach (ParkBonusRules bonusRule in config.ParkBonusRulesList)
                    {
                        if (bonusRule.BonusRulesID == bonusRulesId)
                        {
                            bonusRule.BonusRulesStatus = status;
                        }
                        list.Add(bonusRule);
                    }
                    config.ParkBonusRulesList = list;
                    config.UpdateTime = DateTime.Now;
                    config.UpdatorID = Identity.CMSUser.ID;
                    config.Updator = Identity.CMSUser.Name;
                    await xTDParkBonusSettingRepo.UpdateOneAsync(n => n.ID == config.ID, config);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XTDParkBonusRulesView(string jsFunc, long id, int pageIndex = 1, int pageSize = 5)
        {
            var config = await xTDParkBonusSettingRepo.GetAsync(id);
            if (config != null)
            {
                var count = config.ParkBonusRulesList == null ? 0 : config.ParkBonusRulesList.Where(x => x.BonusRulesStatus != Status.Deleted).ToList().Count;
                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
                ViewBag.pager = pager;
                if (config.ParkBonusRulesList != null && config.ParkBonusRulesList.Count > 0)
                {
                    ViewBag.ParkBonusRulesList = config.ParkBonusRulesList.Where(x => x.BonusRulesStatus != Status.Deleted).OrderByDescending(x => x.BonusRulesID).Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
                }
            }
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XTDParkCoupon(long mallID, long parkID)
        {
            var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Enum.Status.Normal);
            ViewBag.parkList = parkList;

            var parkCouponWhiteList = await parkCouponWhiteListRepo.GetListAsync(x => x.MallID == mallID && x.Status == Enum.Status.Normal);
            ViewBag.parkCouponWhiteList = parkCouponWhiteList;

            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(mallID, parkID);
            ViewBag.parkID = parkID;
            ViewBag.mallID = mallID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> XTDSaveParkCoupon(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";
            bool checkMallID = false;
            List<ParkCouponWhiteList> parkCouponList = JsonConvert.DeserializeObject<List<ParkCouponWhiteList>>(formData, settings);
            if (parkCouponList != null)
            {
                foreach (var item in parkCouponList)
                {
                    //var other = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == rechargeRule.MallID && x.ParkID == rechargeRule.ParkID && x.Type != rechargeRule.Type);
                    //if (other != null && rechargeRule.RuleIds != null)
                    //{
                    //    var sames = other.RuleIds.Where(x => rechargeRule.RuleIds.Contains(x));
                    //    if (sames != null && sames.Count() > 0)
                    //    {
                    //        return Json(new { success = false, err = $"{(rechargeRule.Type == 2 ? "可叠加券" : "不可叠加券")}中已有如下券规则", sames = string.Join("，", sames) });
                    //    }
                    //}
                    if (!checkMallID && !CheckLoginUtil.CheckCurrentUserHasMallPermission(item.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    checkMallID = true;
                    if (item.ID > 0)
                    {
                        var parkCouponWhite = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == item.MallID && x.ID == item.ID);
                        if (parkCouponWhite == null)
                        {
                            return Json(new
                            {
                                success = false,
                                err = CommonBLL.GetErrorMallIDRoleText()
                            });
                        }
                        parkCouponWhite.RuleIds = item.RuleIds;
                        parkCouponWhite.CouponLimitType = item.CouponLimitType;
                        parkCouponWhite.CouponUseNumber = item.CouponUseNumber;
                        parkCouponWhite.CouponUseNumberEveryTime = item.CouponUseNumberEveryTime;
                        parkCouponWhite.CouponIsIntellegent = item.CouponIsIntellegent;
                        parkCouponWhite.CouponCanExceed = item.CouponCanExceed;
                        parkCouponWhite.IntellegentType = item.IntellegentType;
                        await parkCouponWhiteListRepo.UpdateOneAsync(x => x.ID == parkCouponWhite.ID, parkCouponWhite);
                    }
                    else
                    {
                        await parkCouponWhiteListRepo.InsertAsync(item);
                    }
                }
            }

            return Json(new { success = true, err = err });
        }

        #region 对接券系统service，自动补齐

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="fieldName"></param>
        /// <param name="fieldValue"></param>
        /// <param name="maxSelectSize"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> AutoCompleteSuggestForCVR(long mallID, string fieldName, string fieldValue, int maxSelectSize)
        {
            ResultModel resData = new ResultModel();
            resData.data = new List<ResultDataModel>();
            #region 券对接

            try
            {
                #region 基础验证
                if (fieldName != "Name" && fieldName != "RuleNo")
                {
                    return Json(new { code = 1, data = resData.data });
                }
                #endregion
                var param = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.GetRulesParam()
                {
                    MallID = mallID,
                    GroupID = 0,
                    PlatformType = 1,
                    Name = fieldName == "Name" ? fieldValue : "",
                    PlatformRuleNo = fieldName == "RuleNo" ? fieldValue : "",
                    pageSize = 10,
                    isOnlyValidData = false,
                    BlevelType = Mc.Coupon.API.ContractModel.Enum.BlevelType.Mall_GroupToMall_ShopToMall
                };

                var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRulesAsync(param);
                if (res.Code == Coupon.API.ClientCode.APIClientCode.Success && res.Data?.Count > 0)
                {
                    resData.data.Add(new ResultDataModel()
                    {
                        id = -1,
                        ruleno = "",
                        name = ""
                    });
                    for (int i = 0, length = res.Data.GetRulesList.Count; i < length && i < 10; i++)
                    {
                        var item = res.Data.GetRulesList[i];
                        resData.data.Add(new ResultDataModel()
                        {
                            id = item.ID,
                            name = item.Name,
                            ruleno = item.RuleNo
                        });
                    }
                }
                resData.code = (long)res.Code;
            }
            catch (Exception ex)
            {
            }
            #endregion

            return Json(new { code = resData.code, data = resData.data });
        }

        #endregion

        #region 获取券系统的自动补齐接口

        class QueryModel
        {
            public long mallID { get; set; }

            public string fieldName { get; set; }

            public string fieldValue { get; set; }
            public int maxSelectSize { get; set; }
        }

        class ResultModel
        {
            public long code { get; set; }

            public List<ResultDataModel> data { get; set; }
        }
        class ResultDataModel
        {
            public long id { get; set; }

            public string ruleno { get; set; }

            public string name { get; set; }
        }

        [HttpPost]
        public async Task<JsonResult> AutoCompleteSuggestForCVROld(long mallID, string fieldName, string fieldValue, int maxSelectSize)
        {
            var url = $"{WebConfig.SiteDomain_Coupon_MP}Service/AutoCompleteSuggestForCVR";
            #region
            try
            {
                // 构造Http头
                HttpHelper httpHelper = new HttpHelper();
                HttpItem httpItem = new HttpItem();

                StringBuilder buffer = new StringBuilder();
                buffer.AppendFormat("mallID={0}&fieldName={1}&fieldValue={2}&maxSelectSize={3}", mallID.ToString(), fieldName, fieldValue, maxSelectSize.ToString());
                url = url + "?" + buffer;

                httpItem.URL = url;
                httpItem.ContentType = "aplication/json";
                httpItem.Timeout = 6000;
                httpItem.Encoding = Encoding.UTF8;
                httpItem.PostEncoding = httpItem.Encoding;

                httpItem.Method = "Post";
                var queryModel = new QueryModel()
                {
                    mallID = mallID,
                    fieldName = fieldName,
                    fieldValue = fieldValue,
                    maxSelectSize = maxSelectSize
                };
                httpItem.Postdata = Newtonsoft.Json.JsonConvert.SerializeObject(queryModel);

                // http请求
                HttpResult response = httpHelper.GetHtml(httpItem);

                // 构建返回对象
                var Response = response.IsException ? "" : response.Html;
                var res = JsonConvert.DeserializeObject<ResultModel>(Response);
                return Json(new { code = res.code, data = res.data });
            }
            catch (Exception ex)
            {

            }
            #endregion

            return Json(new { code = 0, data = new List<ResultModel>() });
        }

        #endregion

        #endregion

        #region 仁恒置地 会员权益
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DZMemberRightSetEdit(long parkID)
        {
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
                ViewBag.CardLevels = memberCardConfigList.Data.Select(x => x.Title).ToList();
            //ViewBag.CardLevels = new List<string> { "体验卡", "银卡" };

            var memberRightSet = await dzMemberRightRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            if (null == memberRightSet)
            {
                memberRightSet = new DZMemberRightSet();
            }
            ViewBag.memberRight = memberRightSet;
            ViewBag.parkID = parkID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> DoEditDZMemberRightSet(string formData)
        {
            string err = "错误，操作失败！";

            DZMemberRightSet dzMemberRight = JsonConvert.DeserializeObject<DZMemberRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(dzMemberRight.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (dzMemberRight != null)
            {
                if (dzMemberRight.ID > 0)
                {
                    var model = await dzMemberRightRepo.GetAsync(x => x.ID == dzMemberRight.ID && x.MallID == dzMemberRight.MallID);
                    if (model == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    dzMemberRight.IsLimitPlate = dzMemberRight.LimitPlateCount != 0;
                    dzMemberRight.IsLimitMember = dzMemberRight.LimitMemberCount != 0;
                    dzMemberRight.UpdateID = Identity.CMSUser.ID;
                    dzMemberRight.UpdateTime = DateTime.Now;
                    await dzMemberRightRepo.UpdateOneAsync(x => x.ID == dzMemberRight.ID, dzMemberRight);
                }
                else
                {
                    dzMemberRight.CreateID = Identity.CMSUser.ID;
                    await dzMemberRightRepo.InsertAsync(dzMemberRight);
                }
                err = "";
            }

            return Json(new { success = true, err = err });
        }
        #endregion

        #region 新城优惠
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XcDiscountEdit(long parkID)
        {
            var parkCouponWhite = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID && x.Type == 1);
            ViewBag.parkCouponWhite = parkCouponWhite;
            ViewBag.parkID = parkID;

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> SaveParkCouponWhiteListV2(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            ParkCouponWhiteList rechargeRule = JsonConvert.DeserializeObject<ParkCouponWhiteList>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(rechargeRule.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (rechargeRule != null)
            {
                rechargeRule.Type = 1;
                if (rechargeRule.ID > 0)
                {
                    var parkCouponWhite = await parkCouponWhiteListRepo.GetAsync(rechargeRule.ID);
                    if (parkCouponWhite == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    if (parkCouponWhite.MallID != rechargeRule.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    parkCouponWhite.PlateUseNumber = rechargeRule.PlateUseNumber;
                    parkCouponWhite.PlateUseNumberByMallAllowance = rechargeRule.PlateUseNumber;
                    parkCouponWhite.PlateUseNumberByMemberRight = rechargeRule.PlateUseNumber;
                    parkCouponWhite.PlateUseNumberByBonusRight = rechargeRule.PlateUseNumber;
                    parkCouponWhite.PlateUseNumberByMultiCoupon = rechargeRule.PlateUseNumber;
                    parkCouponWhite.PlateUseNumberByCoupon = rechargeRule.PlateUseNumber;
                    //parkCouponWhite.PlateUseNumberByMemberRight = rechargeRule.PlateUseNumberByMemberRight;
                    //parkCouponWhite.PlateUseNumberByBonusRight = rechargeRule.PlateUseNumberByBonusRight;
                    //parkCouponWhite.PlateUseNumberByMultiCoupon = rechargeRule.PlateUseNumberByMultiCoupon;
                    //parkCouponWhite.PlateUseNumberByCoupon = rechargeRule.PlateUseNumberByCoupon;
                    await parkCouponWhiteListRepo.UpdateOneAsync(x => x.ID == parkCouponWhite.ID, parkCouponWhite);
                }
                else
                {
                    rechargeRule.PlateUseNumberByMallAllowance = rechargeRule.PlateUseNumber;
                    rechargeRule.PlateUseNumberByMemberRight = rechargeRule.PlateUseNumber;
                    rechargeRule.PlateUseNumberByBonusRight = rechargeRule.PlateUseNumber;
                    rechargeRule.PlateUseNumberByMultiCoupon = rechargeRule.PlateUseNumber;
                    rechargeRule.PlateUseNumberByCoupon = rechargeRule.PlateUseNumber;
                    await parkCouponWhiteListRepo.InsertAsync(rechargeRule);
                }
            }

            return Json(new { success = true, err = err });
        }
        #endregion

        #region 华润成都万象城
        public async Task<ActionResult> HuaRunCDEdit(long mallID)
        {
            var model = await dzHuaRunCDSettingRepo.GetAsync(x => x.MallID == mallID);
            ViewBag.setting = model;
            ViewBag.mallID = mallID;
            return View();
        }

        public async Task<ActionResult> PostHuaRunCDEdit(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZHuaRunCDSetting model = JsonConvert.DeserializeObject<DZHuaRunCDSetting>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.ID))
                {
                    var newModel = await dzHuaRunCDSettingRepo.GetAsync(model.ID);
                    if (newModel == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (newModel.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    newModel.ConsumAmountNotMember = model.ConsumAmountNotMember;
                    newModel.DayTopMin = model.DayTopMin;
                    newModel.DayTopType = model.DayTopType;
                    newModel.DisountMinNotMember = model.DisountMinNotMember;
                    newModel.MallID = model.MallID;
                    newModel.Updatetime = DateTime.Now;
                    await dzHuaRunCDSettingRepo.UpdateOneAsync(x => x.ID == newModel.ID, newModel);
                }
                else
                {
                    model.Updatetime = DateTime.Now;
                    await dzHuaRunCDSettingRepo.InsertAsync(model);
                }
            }

            return Json(new { success = true, err = err });
        }
        #endregion

        #region 常州环球港
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> HqgParkCouponSet(long parkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var parkCouponSet = await hqgParkCouponSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            ViewBag.parkCouponSet = parkCouponSet;
            ViewBag.parkID = parkID;

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> HqgParkCouponSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            HqgParkCouponSet model = JsonConvert.DeserializeObject<HqgParkCouponSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                //var other = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == rechargeRule.MallID && x.ParkID == rechargeRule.ParkID && x.Type != rechargeRule.Type);
                //if (other != null && rechargeRule.RuleIds != null)
                //{
                //    var sames = other.RuleIds.Where(x => rechargeRule.RuleIds.Contains(x));
                //    if (sames != null && sames.Count() > 0)
                //    {
                //        return Json(new { success = false, err = $"{(rechargeRule.Type == 2 ? "可叠加券" : "不可叠加券")}中已有如下券规则", sames = string.Join("，", sames) });
                //    }
                //}
                if (model.ID > 0)
                {
                    var entity = await hqgParkCouponSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.RuleIdsLteMinutes = model.RuleIdsLteMinutes;
                    entity.RuleIdsGtMinutes = model.RuleIdsGtMinutes;
                    entity.CouponLimitType = model.CouponLimitType;
                    entity.CouponUseNumber = model.CouponUseNumber;
                    entity.CouponUseNumberEveryTime = model.CouponUseNumberEveryTime;
                    entity.Minute = model.Minute;
                    await hqgParkCouponSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    await hqgParkCouponSetRepo.InsertAsync(model);
                }
            }

            return Json(new { success = true, err = err });
        }
        #endregion


        #region 定制权益配置
        /// <summary>
        /// 定制权益配置
        /// </summary>
        /// <param name="t">1|享道出行</param>
        /// <returns></returns>

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> CommonRightSet(int t = 1, string mallName = "")
        {
            var rightSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.rightSet = rightSet;
            ViewBag.t = t;
            ViewBag.mallName = mallName;

            if (mallName == "tgh")
            {
                var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
                if (memberCardConfigList.Data != null)
                    ViewBag.CardLevels = memberCardConfigList.Data.ToList();
            }
            return View();
        }

        //[CheckPermission(ParkPermission.MallParkEdit)]
        //public async Task<ActionResult> XDCXRightSet()
        //{
        //    var xdcxRightSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
        //    ViewBag.xdcxRightSet = xdcxRightSet;

        //    return View();
        //}

        /// <summary>
        /// 享道出行
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> XDCXRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.XDCXConfigSet.DayTopType = model.XDCXConfigSet.DayTopType;
                    entity.XDCXConfigSet.Amount = model.XDCXConfigSet.Amount * 100;
                    entity.XDCXConfigSet.ExpireDays = model.XDCXConfigSet.ExpireDays;

                    entity.XDCXConfigSet.IsShow = model.XDCXConfigSet.IsShow;
                    entity.XDCXConfigSet.Photo = model.XDCXConfigSet.Photo;
                    entity.XDCXConfigSet.Url = model.XDCXConfigSet.Url;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 三里屯
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> SltRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.SltConfigSet.UsedTotalDaily = model.SltConfigSet.UsedTotalDaily;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 太古汇 会员权益
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> TghRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.TghConfigSet.DayOfTime = model.TghConfigSet.DayOfTime;
                    entity.TghConfigSet.TghCardSetList = model.TghConfigSet.TghCardSetList;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 太古汇 券
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> TghCouponRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.TghConfigSet.UsedNumberDailyLimit = model.TghConfigSet.UsedNumberDailyLimit;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 天河城 券
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> ThcCouponRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.ThcConfigSet.UsedNumberDailyLimit = model.ThcConfigSet.UsedNumberDailyLimit;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #region 11230长沙金茂览秀城
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> JMLXCRightsSet(long parkID = 0)
        {
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
                ViewBag.cards = memberCardConfigList.Data;

            DZCommonRightSet rightsSet = null;
            //if (parkID > 0)
            //    rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            //else
            rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.rightsSet = rightsSet;
            ViewBag.parkID = parkID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> JMLXCRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.JMLXCConfigSet = model.JMLXCConfigSet;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }
        #endregion

        #region 11125三里屯太古里 黑钻卡补贴设置
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> SltHZKRightsSet(long parkID = 0)
        {
            DZCommonRightSet rightsSet = null;
            //if (parkID > 0)
            //    rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            //else
            rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.rightsSet = rightsSet;
            ViewBag.parkID = parkID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> SltHZKRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.SltConfigSet.AmountOffset = model.SltConfigSet.AmountOffset;
                    entity.SltConfigSet.TimeOffset = model.SltConfigSet.TimeOffset;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }
        #endregion

        #region 11248	GarlandSquare 花果园 定制会员权益
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> HgyMemberRightsSet(long parkID = 0)
        {
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
                ViewBag.cards = memberCardConfigList.Data;

            DZCommonRightSet rightsSet = null;
            //if (parkID > 0)
            //    rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            //else
            rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.rightsSet = rightsSet;
            ViewBag.parkID = parkID;
            ViewBag._dateTime = DateTime.Now;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> HgyMemberRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model.HgyConfigSet.ByDay == 0)
            {
                var start = DateTime.Parse(DateTime.Now.ToShortDateString() + " " + model.HgyConfigSet.EffectiveStartTime);
                var end = DateTime.Parse(DateTime.Now.ToShortDateString() + " " + model.HgyConfigSet.EffectiveEndTime);
                if (start >= end)
                    return Json(new { success = success, err = "可使用时段不正确" });
            }
            else
            {
                var start = DateTime.Parse(DateTime.Now.ToShortDateString() + " " + model.HgyConfigSet.EffectiveStartTime);
                var end = DateTime.Parse(DateTime.Now.ToShortDateString() + " " + model.HgyConfigSet.EffectiveEndTime);
                if (end > start)
                    return Json(new { success = success, err = "可使用时段不正确" });
            }

            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.HgyConfigSet.EffectiveStartTime = model.HgyConfigSet.EffectiveStartTime;
                    entity.HgyConfigSet.ByDay = model.HgyConfigSet.ByDay;
                    entity.HgyConfigSet.EffectiveEndTime = model.HgyConfigSet.EffectiveEndTime;
                    entity.HgyConfigSet.MemberRights = model.HgyConfigSet.MemberRights;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    entity.MemberIsIntellegent = model.MemberIsIntellegent;
                    entity.MemberZeroLimit = model.MemberZeroLimit;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }
        #endregion

        #region 11248	GarlandSquare 花果园 定制积分权益
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> HgyBonusRightsSet(long parkID = 0)
        {
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
                ViewBag.cards = memberCardConfigList.Data;

            DZCommonRightSet rightsSet = null;
            //if (parkID > 0)
            //    rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            //else
            rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.rightsSet = rightsSet;
            ViewBag.parkID = parkID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> HgyBonusRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model.HgyBonusConfigSet.ByDay == 0)
            {
                var start = DateTime.Parse(DateTime.Now.ToShortDateString() + " " + model.HgyBonusConfigSet.EffectiveStartTime);
                var end = DateTime.Parse(DateTime.Now.ToShortDateString() + " " + model.HgyBonusConfigSet.EffectiveEndTime);
                if (start >= end)
                    return Json(new { success = success, err = "可使用时段不正确" });
            }
            else
            {
                var start = DateTime.Parse(DateTime.Now.ToShortDateString() + " " + model.HgyBonusConfigSet.EffectiveStartTime);
                var end = DateTime.Parse(DateTime.Now.ToShortDateString() + " " + model.HgyBonusConfigSet.EffectiveEndTime);
                if (end > start)
                    return Json(new { success = success, err = "可使用时段不正确" });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.HgyBonusConfigSet.EffectiveStartTime = model.HgyBonusConfigSet.EffectiveStartTime;
                    entity.HgyBonusConfigSet.ByDay = model.HgyBonusConfigSet.ByDay;
                    entity.HgyBonusConfigSet.EffectiveEndTime = model.HgyBonusConfigSet.EffectiveEndTime;
                    entity.HgyBonusConfigSet.LimitType = model.HgyBonusConfigSet.LimitType;
                    entity.HgyBonusConfigSet.UseCount = model.HgyBonusConfigSet.UseCount;
                    entity.HgyBonusConfigSet.DeductType = model.HgyBonusConfigSet.DeductType;
                    entity.HgyBonusConfigSet.HgyCardScoreSetList = model.HgyBonusConfigSet.HgyCardScoreSetList;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    entity.BonusIsIntellegent = model.BonusIsIntellegent;
                    entity.BonusZeroLimit = model.BonusZeroLimit;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }
        #endregion

        #region 11586 IBC Mall
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> IBCMMemberRightsSet(long parkID = 0)
        {
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
                ViewBag.cards = memberCardConfigList.Data;

            DZCommonRightSet rightsSet = null;
            //if (parkID > 0)
            //    rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            //else
            rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.rightsSet = rightsSet;
            ViewBag.parkID = parkID;
            ViewBag._dateTime = DateTime.Now;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> IBCMMemberRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.IBCMConfigSet = model.IBCMConfigSet;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }
        #endregion
        #endregion


        #region  指定名称优惠规则修改

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DiscountCoreEdit(string test = "", string disCountName = "", long BusiID = 0)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            ParkDiscountSetting model = new ParkDiscountSetting();
            if (!string.IsNullOrWhiteSpace(disCountName))
            {
                model = await parkDiscountSettingRepo.GetAsync(x => x.DiscountName == disCountName && x.MallID == Identity.MallID && x.PID == BusiID);
            }
            ViewBag.model = model;
            ViewBag.BusiID = BusiID;
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoDiscountCoreEdit(string formData, bool isFresh = false)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.ParkDiscountSetting>(formData, settings);
                    #region
                    if (model.ID > 0)//编辑
                    {
                        var entity = await parkDiscountSettingRepo.GetAsync(model.ID);
                        await parkDiscountSettingRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, x => x.Set(m => m.DiscountName, model.DiscountName)
                        .Set(m => m.OrderRecord, model.OrderRecord).Set(m => m.QueryUrl, model.QueryUrl).Set(m => m.DeductUrl, model.DeductUrl)
                        .Set(m => m.RollbackUrl, model.RollbackUrl).Set(m => m.BackUrl, model.BackUrl).Set(m => m.SortWeight, model.SortWeight)
                        );
                    }
                    else//新增
                    {
                        var entity = await parkDiscountSettingRepo.GetAsync(x => x.MallID == model.MallID && x.PID == model.PID && x.DiscountName == model.DiscountName);
                        if (entity != null)
                        {
                            return Json(new { success = !flag, err = "已经存在，不能重复添加" });
                        }
                        model.CreateTime = DateTime.Now;
                        await parkDiscountSettingRepo.InsertAsync(model);

                    }
                    #endregion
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

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DiscountCoreDelete(string test = "")
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoDiscountCoreDelete(string formData, bool isFresh = false)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.ParkDiscountSetting>(formData, settings);
                    #region
                    if (model.ID > 0)//编辑
                    {
                        await parkDiscountSettingRepo.DeleteOneAsync(model.ID, writeConcern: WriteConcern.Acknowledged);
                    }
                    #endregion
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


        #endregion

        #region 随机立减
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> ReductionFactory(long ParkID = 0)
        {
            var model = await randomReductionRepo.GetAsync(x => x.MallID == Identity.MallID);
            List<RandomItem> randomItemList = new List<RandomItem>();
            if (model == null)
            {
                model = new ParkRandomReduction()
                {
                    MallID = Identity.MallID,
                    DateValidityType = DateValidityType.Long,
                    Days = new List<int>(),
                    LimitType = 0,
                    UseType = 0,
                };
            }
            else
            {
                randomItemList = await randomItemRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Enum.Status.Normal);
            }
            ViewBag.mallID = Identity.MallID;
            ViewBag.model = model;
            ViewBag.randomItemList = randomItemList;
            ViewBag.parkID = ParkID;
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, ParkID);
            return View();
        }

        #region ParkRandomReductionParam

        public class ParkRandomReductionParam
        {
            public long ID { get; set; }

            /// <summary>
            /// 商场ID
            /// </summary>
            public long MallID { get; set; }

            /// <summary>
            /// 优惠前端显示名称
            /// </summary>
            public string DiscountName { get; set; }

            /// <summary>
            /// 仅通过其他业务系统发放
            /// </summary>
            public bool IsSendByOther { get; set; }

            /// <summary>
            /// 权益简介
            /// </summary>
            public string Desc { get; set; }

            /// <summary>
            /// 有效期类型 1|长期优惠, 2|定期优惠，3|周期优惠
            /// </summary>
            public DateValidityType DateValidityType { get; set; }

            /// <summary>
            /// 周期规则 （周期优惠时需要设置）1|法定节假日，2|工作日
            /// </summary>
            public ConvertTimeType ConvertTimeType { get; set; }

            /// <summary>
            /// 星期配置 （周期规则=指定星期时需要设置） DayOfWeek 0-7|星期1-星期7（星期天）
            /// </summary>
            public List<int> Days { get; set; }
            /// <summary>
            /// 固定起始时段 （定期优惠时需要设置）
            /// </summary>
            public DateTime? StartTime { get; set; }

            /// <summary>
            /// 固定结束时段 （定期优惠时需要设置）
            /// </summary>
            public DateTime? EndTime { get; set; }

            #region 优惠配置

            /// <summary>
            /// 是否智选
            /// </summary>
            public bool IsIntellegent { get; set; }

            /// <summary>
            /// 不限： 0 ，DailyPerson: 1, Period: 2
            /// </summary>
            public int LimitType { get; set; }

            /// <summary>
            /// UnLimit=true,每人每天次数 xx次
            /// </summary>
            public int DailyPersonLimit { get; set; }

            /// <summary>
            /// UnLimit=true,活动期间多少次
            /// </summary>
            public int PeriodLimit { get; set; }

            /// <summary>
            /// 可享用户类型 0:所有人.1:用户或会员
            /// </summary>
            public int UseType { get; set; }


            #endregion

            public List<RandomItemPara> RandomItemList { get; set; }
        }
        public class RandomItemPara
        {
            public string ID { get; set; }

            /// <summary>
            /// 商场ID
            /// </summary>
            public long MallID { get; set; }

            /// <summary>
            /// 预算
            /// </summary>
            public int Budget { get; set; }

            /// <summary>
            /// 立减区间最小值
            /// </summary>
            public int BugdegMin { get; set; }

            /// <summary>
            /// 立减区间最大值
            /// </summary>
            public int BugdegMax { get; set; }
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> ReductionFactorySave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";
            if (string.IsNullOrWhiteSpace(formData))
            {
                return Json(new { success = success, err = err });
            }
            ParkRandomReductionParam modelParam = JsonConvert.DeserializeObject<ParkRandomReductionParam>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(modelParam.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }

            var model = await randomReductionRepo.GetAsync(x => x.MallID == modelParam.MallID);
            if (model == null)
            {
                ParkRandomReduction entity = new ParkRandomReduction();
                entity.MallID = modelParam.MallID;
                entity.DiscountName = modelParam.DiscountName;
                entity.DateValidityType = modelParam.DateValidityType;
                entity.StartTime = modelParam.StartTime;
                entity.EndTime = modelParam.EndTime;
                entity.IsIntellegent = modelParam.IsIntellegent;
                entity.ConvertTimeType = modelParam.ConvertTimeType;
                entity.PeriodLimit = modelParam.PeriodLimit;
                entity.DailyPersonLimit = modelParam.DailyPersonLimit;
                entity.Days = modelParam.Days;
                entity.LimitType = modelParam.LimitType;
                entity.UseType = modelParam.UseType;
                entity.CreateTime = DateTime.Now;
                entity.Creator = Identity.CMSUser.Name;
                entity.CreatorID = Identity.CMSUser.ID;
                entity.Status = Enum.Status.Normal;
                entity.PeriodLimitResetTime = DateTime.Now;
                entity.IsSendByOther = modelParam.IsSendByOther;
                entity.Desc = modelParam.IsSendByOther ? modelParam.Desc : "";
                await randomReductionRepo.InsertAsync(entity);
                if (modelParam.RandomItemList?.Count > 0)
                {
                    //添加立减优惠规则项
                    List<RandomItem> entityItem = new List<RandomItem>();
                    modelParam.RandomItemList.ForEach(item =>
                    {
                        entityItem.Add(new RandomItem()
                        {
                            MallID = item.MallID,
                            Budget = item.Budget,
                            BugdegMin = item.BugdegMin,
                            BugdegMax = item.BugdegMax,
                            Creator = Identity.CMSUser.Name,
                            CreatorID = Identity.CMSUser.ID,
                            CreateTime = DateTime.Now,
                            LeftBudget = item.Budget,
                            Status = Enum.Status.Normal,
                        });
                    });
                    await randomItemRepo.InsertBatchAsync(entityItem);
                }
            }
            else
            {
                model.MallID = modelParam.MallID;
                model.DiscountName = modelParam.DiscountName;
                model.DateValidityType = modelParam.DateValidityType;
                model.StartTime = modelParam.StartTime;
                model.EndTime = modelParam.EndTime;
                model.IsIntellegent = modelParam.IsIntellegent;
                model.ConvertTimeType = modelParam.ConvertTimeType;
                model.PeriodLimit = modelParam.PeriodLimit;
                model.DailyPersonLimit = modelParam.DailyPersonLimit;
                model.Days = modelParam.Days;
                model.LimitType = modelParam.LimitType;
                model.UseType = modelParam.UseType;
                model.Updator = Identity.CMSUser.Name;
                model.UpdatorID = Identity.CMSUser.ID;
                model.UpdateTime = DateTime.Now;
                model.IsSendByOther = modelParam.IsSendByOther;
                model.Desc = modelParam.IsSendByOther ? modelParam.Desc : "";
                await randomReductionRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, model);
                var randomItemList = await randomItemRepo.GetListAsync(x => x.MallID == model.MallID);
                List<string> editList = new List<string>();
                //编辑立减优惠规则项
                if (modelParam.RandomItemList?.Count > 0)
                {
                    for (var i = 0; i < modelParam.RandomItemList.Count; i++)
                    {
                        var item = modelParam.RandomItemList[i];
                        var itemModel = randomItemList.FirstOrDefault(x => x.ID == item.ID);
                        if (itemModel != null)
                        {
                            var LeftBudget = item.Budget - itemModel.Budget + itemModel.LeftBudget;
                            var tempModel = new RandomItem()
                            {
                                ID = item.ID,
                                Budget = item.Budget,
                                LeftBudget = LeftBudget,
                                BugdegMin = item.BugdegMin,
                                BugdegMax = item.BugdegMax,
                                MallID = model.MallID,
                                Updator = Identity.CMSUser.Name,
                                UpdatorID = Identity.CMSUser.ID,
                                Status = Enum.Status.Normal
                            };
                            await randomItemRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, tempModel);
                            editList.Add(item.ID);
                        }
                        else
                        {
                            await randomItemRepo.InsertAsync(new RandomItem()
                            {
                                Budget = item.Budget,
                                LeftBudget = item.Budget,
                                BugdegMin = item.BugdegMin,
                                BugdegMax = item.BugdegMax,
                                MallID = model.MallID,
                                CreateTime = DateTime.Now,
                                Creator = Identity.CMSUser.Name,
                                CreatorID = Identity.CMSUser.ID,
                                Status = Enum.Status.Normal
                            });
                        }
                    }

                }

                if (randomItemList?.Count > 0)
                {
                    // 删除所有项
                    for (var i = 0; i < randomItemList.Count; i++)
                    {
                        var item = randomItemList[i];
                        if (!editList.Contains(item.ID))
                        {
                            await randomItemRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.Status, Enum.Status.Deleted));
                        }
                    }
                }
            }
            success = true;
            err = "";
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 重置
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> ReductionFactoryResetSave(long MallID, int EditTimeType)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var model = await randomReductionRepo.GetAsync(x => x.MallID == MallID);
            if (model == null)
            {
                return Json(new { success = success, err = err });
            }
            else
            {
                if (EditTimeType == 1)
                {
                    model.PeriodLimitResetTime = DateTime.Now;
                    model.Updator = Identity.CMSUser.Name;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.UpdateTime = DateTime.Now;
                    await randomReductionRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, model);
                }
                else if (EditTimeType == 2)
                {
                    // 预算重置，重置立减规则表的已使用预算，同时更新预算统计表记录状态
                    var tempList = await randomItemRepo.GetListAsync(x => x.MallID == MallID);
                    if (tempList?.Count > 0)
                    {
                        foreach (var itemR in tempList)
                        {
                            await randomItemRepo.FindOneAndUpdateAsync(x => x.ID == itemR.ID
                            , x => x.Set(m => m.LeftBudget, itemR.Budget)
                             .Set(m => m.UpdateTime, DateTime.Now));
                        }
                    }
                    await randomItemBudgetDataRepo.UpdateManyAsync(x => x.MallID == MallID && x.Status == Status.Normal, x => x
                            .Set(u => u.Status, Status.Freezed)
                            .Set(u => u.UpdatorID, Identity.CMSUser.ID)
                            .Set(u => u.Updator, Identity.CMSUser.Name)
                            .Set(u => u.UpdateTime, DateTime.Now));
                }
            }

            success = true;
            err = "";
            return Json(new { success = success, err = err });
        }

        #endregion

        #region 停车费减免

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ShopReductionEdit)]
        [MallPermission]
        public async Task<ActionResult> ShopReductionFactory()
        {
            ViewBag.mallID = Identity.MallID;
            var mall = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new GetShopListRequest() { MallID = Identity.MallID });
            if (mall.Code == 1)
            {
                ViewBag.mallList = mall.Data;
            }
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ShopReductionEdit)]
        public async Task<ActionResult> ShopReductionFactoryList(long? mallID, string fundInOutNo, DateTime? operateTimeStart, DateTime? operateTimeEnd, int? operationIdentityT, long? shopID, string plateNo, string orderTradeNo, string name, string operateTypesT, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            OperationIdentity operationIdentity = OperationIdentity.NIL;
            try
            {
                operationIdentity = (OperationIdentity)operationIdentityT;
            }
            catch { }
            List<Mc.Park.Enum.OperateType> operateTypes = new List<Mc.Park.Enum.OperateType>();
            if (!string.IsNullOrWhiteSpace(operateTypesT))
            {
                var tempA = operateTypesT.Split(',');
                for (var i = 0; i < tempA.Length; i++)
                {
                    int item = 0;
                    int.TryParse(tempA[i], out item);
                    operateTypes.Add((Mc.Park.Enum.OperateType)item);
                }
            }

            var count = await shopReductionFactoryRepo.GetCount(Identity.MallID, fundInOutNo, operateTimeStart, operateTimeEnd, operationIdentity, shopID.HasValue ? shopID.Value : 0, plateNo, orderTradeNo, name, operateTypes);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.pager = pager;
            ViewBag.List = await shopReductionFactoryRepo.GetList(Identity.MallID, fundInOutNo, operateTimeStart, operateTimeEnd, operationIdentity, shopID.HasValue ? shopID.Value : 0, plateNo, orderTradeNo, name, operateTypes, pageIndex, pageSize);
            return View();
        }

        /// <summary>
        /// 列表导出
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(ParkPermission.ShopReductionExport)]
        public async Task ShopReductionOrderExport(long? mallID, string fundInOutNo, DateTime? operateTimeStart, DateTime? operateTimeEnd, int? operationIdentityT, long? shopID, string plateNo, string orderTradeNo, string name, string operateTypesT)
        {
            OperationIdentity operationIdentity = OperationIdentity.NIL;
            try
            {
                operationIdentity = (OperationIdentity)operationIdentityT;
            }
            catch { }
            List<Mc.Park.Enum.OperateType> operateTypes = new List<Mc.Park.Enum.OperateType>();
            if (!string.IsNullOrWhiteSpace(operateTypesT))
            {
                var tempA = operateTypesT.Split(',');
                for (var i = 0; i < tempA.Length; i++)
                {
                    int item = 0;
                    int.TryParse(tempA[i], out item);
                    operateTypes.Add((Mc.Park.Enum.OperateType)item);
                }
            }

            var taskId = await shopReductionFactoryRepo.Export_Extend(Identity.MallID, fundInOutNo, operateTimeStart, operateTimeEnd, operationIdentity, shopID.HasValue ? shopID.Value : 0, plateNo, orderTradeNo, name, operateTypes, Identity.CMSUser.ID, Identity.CMSUser.Name, connStringHidden);
            //var res = OrderExportService.Thrift.Rpc.OrderExportServiceProxy.Export(taskId);
            //if (res.Code != 0)
            //{
            //    Response.Redirect("/DiscountManage/ShopReductionFactory?mallID=" + Identity.MallID + "&GroupID=6");
            //}
            //else
            //{
            //    Response.Redirect("/OrderExport/ExportTaskList?mallID=" + Identity.MallID + "&id=" + taskId);
            //}
            //TODO 写入下载中心
            Response.Redirect("/OrderExport/ExportTaskList?mallID=" + Identity.MallID + "&id=" + taskId);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetMoney(long MallID, long ShopID, int Type)
        {
            int money = 0;
            if (2 == Type)
            {
                var tempM = await shopReductionBudgetRepo.GetModel(MallID, 0);
                if (null != tempM)
                {
                    money = tempM.LeftAmount;
                }
            }
            else if (1 == Type)
            {
                var tempM = await shopReductionBudgetRepo.GetModel(MallID, ShopID);
                if (null != tempM)
                {
                    money = tempM.LeftAmount;
                }
            }
            return Json(new { success = true, data = money });
        }

        /// <summary>
        /// 额度增减
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ShopReductionEdit)]
        [MallPermission]
        public async Task<ActionResult> ShopReductionFactoryEdit()
        {
            ViewBag.mallID = Identity.MallID;
            var mall = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new GetShopListRequest() { MallID = Identity.MallID });
            if (mall.Code == 1)
            {
                ViewBag.mallList = mall.Data;
            }
            return View();
        }

        public class ShopReductionModel
        {
            public long MallID { get; set; }
            public string MallName { get; set; }
            public long ShopID { get; set; }
            public string ShopName { get; set; }
            public OperationIdentity OperationIdentity { get; set; }
            public OperateType OperateType { get; set; }
            public int Amount { get; set; }
            public string Desc { get; set; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(ParkPermission.ShopReductionEdit)]
        public async Task<ActionResult> ShopReductionSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";
            string mallName = string.Empty;
            if (string.IsNullOrWhiteSpace(formData))
            {
                return Json(new { success = success, err = err });
            }
            ShopReductionModel modelParam = JsonConvert.DeserializeObject<ShopReductionModel>(formData, settings);
            try
            {
                var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest() { MallID = modelParam.MallID });
                mallName = mall.Code == 1 && mall.Data != null ? mall.Data.MallName : "";
            }
            catch { }
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(modelParam.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }

            ShopReduction entity = new ShopReduction();
            entity.MallID = modelParam.MallID;
            entity.MallName = mallName;
            entity.ShopID = modelParam.ShopID;
            entity.ShopName = modelParam.ShopName;
            entity.OperationIdentity = modelParam.OperationIdentity;
            entity.OperateType = modelParam.OperateType;
            entity.OperateTime = DateTime.Now;
            entity.OperateID = Identity.CMSUser.ID;
            entity.Operator = Identity.CMSUser.Name;
            entity.Desc = modelParam.Desc;
            entity.Amount = modelParam.Amount;
            entity.FundInOutNo = await IncrementedService.GetInstance.GetTradeNo(entity.MallID);
            await shopReductionFactoryRepo.InsertAsync(entity);

            if (entity.ID > 0)
            {
                var modelTemp = await shopReductionBudgetRepo.GetModel(entity.MallID, entity.ShopID);
                if (modelTemp != null)
                {
                    if (entity.OperateType == OperateType.Decrease)
                    {
                        var tempA = await shopReductionBudgetRepo.FindOneAndUpdateAsync(x => x.ID == modelTemp.ID
                        , x => x.Set(m => m.LeftAmount, modelTemp.LeftAmount - entity.Amount), writeConcern: WriteConcern.Acknowledged);
                        if (null == tempA)
                        {
                            await shopReductionFactoryRepo.DeleteOneAsync(x => x.ID == entity.ID);
                            success = false;
                            err = "请重试";
                            return Json(new { success = success, err = err });
                        }
                        await shopReductionFactoryRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID,
                            x => x.Set(m => m.LeftAmount, tempA.LeftAmount), writeConcern: WriteConcern.Acknowledged);
                    }
                    else
                    {
                        var tempA = await shopReductionBudgetRepo.FindOneAndUpdateAsync(x => x.ID == modelTemp.ID
                        , x => x.Inc(m => m.LeftAmount, entity.Amount), writeConcern: WriteConcern.Acknowledged);
                        if (null == tempA)
                        {
                            await shopReductionFactoryRepo.DeleteOneAsync(x => x.ID == entity.ID);
                            success = false;
                            err = "请重试";
                            return Json(new { success = success, err = err });
                        }
                        await shopReductionFactoryRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID,
                            x => x.Set(m => m.LeftAmount, tempA.LeftAmount), writeConcern: WriteConcern.Acknowledged);
                    }
                }
                else
                {
                    if (entity.OperateType == OperateType.Decrease)
                    {
                        success = false;
                        err = "已无预算，无法进行减少操作，请重试";
                        return Json(new { success = success, err = err });
                    }
                    // 预算表添加
                    ShopReductionBudgetData item = new ShopReductionBudgetData()
                    {
                        MallID = entity.MallID,
                        ShopID = entity.ShopID,
                        LeftAmount = entity.Amount,
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now
                    };
                    await shopReductionBudgetRepo.InsertAsync(item);
                    if (string.IsNullOrWhiteSpace(item.ID))
                    {
                        await shopReductionFactoryRepo.DeleteOneAsync(x => x.ID == entity.ID);
                        success = false;
                        err = "请重试";
                        return Json(new { success = success, err = err });
                    }
                    await shopReductionFactoryRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID,
                        x => x.Set(m => m.LeftAmount, item.LeftAmount), writeConcern: WriteConcern.Acknowledged);
                }
            }

            success = true;
            err = "";
            return Json(new { success = success, err = err });
        }

        [CheckPermission(ParkPermission.ShopReductionEdit)]
        public async Task<string> ShopReductionDataUpdate(long ID, long MallID, string MallName, string ShopName, long AccountID, string AccountName)
        {
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(MallID, Identity.CMSUser))
            {
                return "ok-1";
            }
            if (string.IsNullOrWhiteSpace(MallName) || string.IsNullOrWhiteSpace(ShopName) || string.IsNullOrWhiteSpace(AccountName))
            {
                return "ok-2";
            }
            await shopReductionFactoryRepo.FindOneAndUpdateAsync(x => x.ID == ID,
                      x => x.Set(m => m.MallName, MallName).Set(m => m.ShopName, ShopName)
                      .Set(m => m.OperateID, AccountID).Set(m => m.Operator, AccountName)
                      , writeConcern: WriteConcern.Acknowledged);

            return "ok";
        }

        #endregion

        #region IGC定制优惠

        public async Task<ActionResult> IGCCouponDiscountEdit(long parkID = 0)
        {
            // 获取会员卡等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
            {
                ViewBag.CardLevels = memberCardConfigList.Data;
            }
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.rightsSet = rightsSet;
            ViewBag.parkID = parkID;
            return View();
        }
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> IGCCouponSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.IGCCouponSet = model.IGCCouponSet;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        public async Task<ActionResult> IGCMemberDiscountEdit(long parkID = 0)
        {
            // 获取会员卡等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
            {
                ViewBag.CardLevels = memberCardConfigList.Data;
            }
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.rightsSet = rightsSet;

            ViewBag.parkID = parkID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> IGCMemberRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.IGCMemberSet = model.IGCMemberSet;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 卓越定制券

        public async Task<ActionResult> ZYCouponDiscountEdit(long parkID = 0)
        {
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            //DZCommonRightSet rightsSet = null;
            //if (parkID == 0)
            //{
            //    rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            //}
            //else
            //{
            //    rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            //}
            ViewBag.rightsSet = rightsSet;
            ViewBag.parkID = parkID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ZYCouponSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.CouponIsIntellegent = model.CouponIsIntellegent;
                    entity.CouponCanExceed = model.CouponCanExceed;
                    entity.ZYCouponSet = model.ZYCouponSet;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }


        public async Task<ActionResult> ZYBonusDiscountEdit(long parkID = 0)
        {
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.rightsSet = rightsSet;
            ViewBag.parkID = parkID;
            return View();
        }

        #endregion

        #region 青岛金茂湾定制会员权益
        public async Task<ActionResult> QDJMWMemberRightsSet(long parkID = 0)
        {
            // 获取会员卡等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
            {
                ViewBag.CardLevels = memberCardConfigList.Data;
            }
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.rightsSet = rightsSet;

            ViewBag.mallID = Identity.MallID;
            ViewBag.parkID = parkID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> QDJMWMemberRightsSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.QDJMWMemberSet = model.QDJMWMemberSet;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }
        #endregion

        #region

        /// <summary>
        /// 新版积分规则编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> BonusRulesEdit()
        {
            return View();
        }

        /// <summary>
        /// 新版积分兑换规则视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> BonusRulesView(DZCommonRightSet.BonusRules bonusRules)
        {
            List<DZCommonRightSet.BonusRules> list = new List<DZCommonRightSet.BonusRules>();
            if (bonusRules != null && bonusRules.BonusRulesStatus == Status.Normal)
            {
                list.Add(bonusRules);
            }
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID);
            if (rightsSet != null && rightsSet.ZYBonusSet != null && rightsSet.ZYBonusSet.BonusRulesList != null && rightsSet.ZYBonusSet.BonusRulesList.Count > 0)
            {
                var ParkBonusRulesList = rightsSet.ZYBonusSet.BonusRulesList.Where(x => x.BonusRulesStatus != Enum.Status.Deleted).ToList();
                list.AddRange(ParkBonusRulesList);
                //
                List<DZCommonRightSet.BonusRules> listT = new List<DZCommonRightSet.BonusRules>();
                if (bonusRules != null && bonusRules.BonusRulesStatus == Status.Normal)
                {
                    listT.Add(bonusRules);
                }
                listT.AddRange(ParkBonusRulesList);
                await dzCommonRightSetRepo.FindOneAndUpdateAsync(x => x.ID == rightsSet.ID, x => x.Set(m => m.ZYBonusSet.BonusRulesList, listT));
            }
            else
            {
                if (rightsSet != null)
                {
                    await dzCommonRightSetRepo.FindOneAndUpdateAsync(x => x.ID == rightsSet.ID, x => x.Set(m => m.ZYBonusSet.BonusRulesList, list));
                }
                else
                {
                    DZCommonRightSet model = new DZCommonRightSet();
                    model.MallID = Identity.MallID;
                    model.ZYBonusSet = new DZCommonRightSet.ZYBonus();
                    model.ZYBonusSet.BonusRulesList = list;
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
            }
            ViewBag.ParkBonusRulesList = list;

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ZYBonusSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.BonusIsIntellegent = model.BonusIsIntellegent;
                    entity.BonusZeroLimit = model.BonusZeroLimit;
                    entity.ZYBonusSet = model.ZYBonusSet;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ZYBonusSaveDel(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var ZYBonusSet = entity.ZYBonusSet;
                    ZYBonusSet.BonusRulesList = model.ZYBonusSet.BonusRulesList;
                    await dzCommonRightSetRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, x => x.Set(m => m.ZYBonusSet.BonusRulesList, ZYBonusSet.BonusRulesList)); ;
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }
        #endregion


        #region
        /// <summary>
        /// 
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<string> ZYBonusSet(long MallID = 0)
        {
            if (MallID == 0)
            {
                return "mallid";
            }
            var model = await dzCommonRightSetRepo.GetAsync(x => x.MallID == MallID);
            if (model != null)
            {
                var temp = new DZCommonRightSet.ZYBonus() { BonusRulesList = new List<DZCommonRightSet.BonusRules>(), CanUseWithOffline = true };
                await dzCommonRightSetRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, x => x.Set(m => m.ZYBonusSet, temp));
            }
            return "ok";
        }

        #endregion

        #region IGC定制优惠规则

        #region 券以及每日限制
        /// <summary>
        /// IGC定制优惠规则
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<ActionResult> IGCCouponDiscountRuleEdit(long mallID, long parkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.mallID = mallID;
            ViewBag.parkID = parkID;
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(mallID, parkID);
            return View();
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parkID">车场ID</param>
        /// <returns></returns>
        public async Task<JsonResult> LoadDiscountRule(long mallID, long parkID)
        {
            if (mallID < 1 || parkID < 1)
            {
                return Json(new { success = false, err = "请走正确的渠道入口" });
            }
            var data = await igcDiscountRuleRepo.GetRule(mallID: mallID, parkID: parkID);
            if (data == null)
                data = new IGCDiscountRule();
            return Json(new { success = true, data = data, err = "" });
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        public async Task<JsonResult> IGCDiscountRuleSave(IGCDiscountRuleSettingParam param)
        {
            if (param.MallID < 1 || param.ParkID < 1 || param.HolidayHourLimit < 0 || param.UnHolidayHourLimit < 0)
            {
                return Json(new { success = false, err = "请填写正确的上限值" });
            }
            var ruleEn = new IGCDiscountRule()
            {
                ID = param.RuleID,
                MallID = param.MallID,
                ParkID = param.ParkID,
                HolidayHourLimit = param.HolidayHourLimit,
                WorkDayHourLimit = param.UnHolidayHourLimit,
                IsIntellegent = param.IsIntellegent,
                CreateID = Identity.CMSUser.ID,
                CreateTime = DateTime.Now,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                UpdateTime = DateTime.Now
            };
            if (ruleEn.ID > 0)
            {
                #region 修改
                var updateEn = await igcDiscountRuleRepo.ModifyDiscountRule(id: ruleEn.ID, entity: ruleEn);
                if (updateEn != null)
                {
                    return Json(new { success = true, err = "" });
                }
                return Json(new { success = false, err = "修改失败,请刷新页面后重试" });
                #endregion
            }
            else
            {
                #region 新增前判断数据是否存在
                var discountRule = await igcDiscountRuleRepo.GetRule(mallID: ruleEn.MallID, parkID: ruleEn.ParkID);
                if (discountRule != null)
                {
                    return Json(new { success = false, err = "该商场的车场已存在上限配置,请刷新页面后重试" });
                }
                await igcDiscountRuleRepo.InsertAsync(ruleEn);
                return Json(new { success = true, err = "" });
                #endregion
            }
        }

        #endregion

        #region 积分
        /// <summary>
        /// 积分规则配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parkID">车场ID</param>
        /// <returns></returns>
        public async Task<ActionResult> IGCMallBounsRuleEdit(long mallID, long parkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.mallID = mallID;
            ViewBag.parkID = parkID;

            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);

            return View();
        }
        #endregion

        #region 获取商场积分配置
        /// <summary>
        /// 获取商场积分配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parkID">车场ID</param>
        /// <returns></returns>
        public async Task<JsonResult> LoadMallBonusRule(long mallID, long parkID)
        {
            if (mallID < 1 || parkID < 1)
            {
                return Json(new { success = false, err = "请走正确的渠道入口" });
            }
            var data = await igcDiscountBonusRuleRepo.GetRule(mallID: mallID, parkID: parkID);
            if (data == null)
                data = new IGCDiscountBonusRule();
            else
            {
                if (data.BonusRuleList != null && data.BonusRuleList.Count > 0)
                    data.BonusRuleList = data.BonusRuleList.OrderBy(x => x.UseBonus).ToList();
            }

            return Json(new { success = true, data = data, err = "" });
        }
        #endregion

        #region 保存商场积分配置
        /// <summary>
        /// 保存商场积分配置
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        public async Task<JsonResult> IGCMallBonusRuleSave(IGCMallBonusRuleSettingParam param)
        {
            if (param.MallID < 1 || param.ParkID < 1 || param.MallBonusRules == null || param.MallBonusRules.Count < 1)
            {
                return Json(new { success = false, err = "请走正确的渠道入口" });
            }
            var index = 1;
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(param.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            #region 积分优惠规则
            var bonusRule = new IGCDiscountBonusRule()
            {
                ID = param.RuleID,
                MallID = param.MallID,
                ParkID = param.ParkID,
                IsIntellegent = param.IsIntellegent,
                CreateID = Identity.CMSUser.ID,
                BonusRuleList = new List<MallBonusRule>(),
                CreateTime = DateTime.Now,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                UpdateTime = DateTime.Now
            };
            bool isSuccess = true;
            var err = "";
            foreach (var item in param.MallBonusRules)
            {
                if (item.UseBonus < 1)
                {
                    isSuccess = false;
                    err = $"积分优惠配置第{index}行使用积分数填写错误";
                }
                if (!isSuccess)
                {
                    break;
                }
                if (item.ReductionHour < 1)
                {
                    isSuccess = false;
                    err = $"积分优惠配置第{index}行减免时间填写错误";
                }
                if (!isSuccess)
                {
                    break;
                }
                bonusRule.BonusRuleList.Add(item);
                index++;
            }
            if (!isSuccess)
            {
                return Json(new { success = isSuccess, err = err });
            }
            #endregion

            #region 判断规则是否存在
            var data = await igcDiscountBonusRuleRepo.GetRule(mallID: param.MallID, parkID: param.ParkID);
            if (data != null && data.ID != param.RuleID)
            {
                return Json(new { success = false, err = "商场规则对应异常，请刷新页面重新编辑" });
            }
            if (bonusRule.ID > 0)
            {
                #region 修改 
                var updateEn = await igcDiscountBonusRuleRepo.ModifyMallBonusRule(id: bonusRule.ID, entity: bonusRule);
                if (updateEn != null)
                {
                    return Json(new { success = true, err = "" });
                }
                return Json(new { success = false, err = "修改失败,请刷新页面后重试" });
                #endregion
            }
            else
            {
                #region 新增
                await igcDiscountBonusRuleRepo.InsertAsync(bonusRule);
                return Json(new { success = true, err = "" });
                #endregion
            }
            #endregion
        }
        #endregion

        #endregion


        #region 金茂定制会员权益、停车券


        /// <summary>
        /// 金茂定制会员权益、停车券
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<ActionResult> JMMemberRightsSet(long parkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            ViewBag.rightsSet = rightsSet;

            ViewBag.mallID = Identity.MallID;
            ViewBag.parkID = parkID;
            return View();
        }

        /// <summary>
        /// 金茂定制会员权益、停车券POST
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> JMMemberRightsSetSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.JMRightSetO = model.JMRightSetO;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 西安大悦城定制 会员权益
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> WYMemberRightSetEdit(long parkID)
        {
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
            {
                ViewBag.CardLevels = memberCardConfigList.Data;
            }

            ViewBag.memberRight = await dzMemberRightRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            ViewBag.parkID = parkID;
            List<GetDiscountSettingListModel> parkDiscountSetting = new List<GetDiscountSettingListModel>();
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> DoEditWYMemberRightSet(string formData)
        {
            string err = "错误，操作失败！";

            DZMemberRightSet dzMemberRight = JsonConvert.DeserializeObject<DZMemberRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(dzMemberRight.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (dzMemberRight != null)
            {
                if (dzMemberRight.ID > 0)
                {
                    var entity = await dzMemberRightRepo.GetAsync(x => x.ID == dzMemberRight.ID && x.MallID == dzMemberRight.MallID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != dzMemberRight.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }

                    dzMemberRight.UpdateID = Identity.CMSUser.ID;
                    dzMemberRight.UpdateTime = DateTime.Now;
                    await dzMemberRightRepo.UpdateOneAsync(x => x.ID == dzMemberRight.ID, dzMemberRight);
                }
                else
                {
                    dzMemberRight.CreateID = Identity.CMSUser.ID;
                    await dzMemberRightRepo.InsertAsync(dzMemberRight);
                }
                err = "";
            }

            return Json(new { success = true, err = err });
        }
        #endregion


        #region  定制 会员权益  （限制车牌，限制次数）
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> CustomizedMemberRightSetEdit(long parkID)
        {
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
            {
                ViewBag.CardLevels = memberCardConfigList.Data;
            }

            ViewBag.memberRight = await customizedMemberRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            ViewBag.parkID = parkID;
            List<GetDiscountSettingListModel> parkDiscountSetting = new List<GetDiscountSettingListModel>();
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> DoEditCustomizedMemberRightSet(string formData)
        {
            string err = "错误，操作失败！";

            CustomizedMemberRightSet dzMemberRight = JsonConvert.DeserializeObject<CustomizedMemberRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(dzMemberRight.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (dzMemberRight != null)
            {
                if (!string.IsNullOrWhiteSpace(dzMemberRight.ID))
                {
                    var entity = await customizedMemberRightSetRepo.GetAsync(x => x.ID == dzMemberRight.ID && x.MallID == dzMemberRight.MallID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != dzMemberRight.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    dzMemberRight.UpdateID = Identity.CMSUser.ID;
                    dzMemberRight.UpdateTime = DateTime.Now;
                    await customizedMemberRightSetRepo.UpdateOneAsync(x => x.ID == dzMemberRight.ID, dzMemberRight);
                }
                else
                {
                    dzMemberRight.CreateID = Identity.CMSUser.ID;
                    await customizedMemberRightSetRepo.InsertAsync(dzMemberRight);
                }
                err = "";
            }

            return Json(new { success = true, err = err });
        }
        #endregion

        #region

        public async Task<ActionResult> HLCouponDiscountEdit(long parkID = 0)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            // 获取会员卡等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
            {
                ViewBag.CardLevels = memberCardConfigList.Data;
            }
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            if (rightsSet == null)
            {
                rightsSet = new DZCommonRightSet();
            }
            ViewBag.rightsSet = rightsSet;
            ViewBag.parkID = parkID;
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> HLCouponSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    var oldEntity = entity.ToBsonDocument();
                    entity.HLCouponSet = model.HLCouponSet;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.ID;
                    entity.UpdateName = Identity.CMSUser.Name;
                    await dzCommonRightSetRepo.UpdateAsync(x => x.ID == entity.ID, entity, oldEntity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.ID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 字典表

        /// <summary>
        /// 根据指定的“优惠规则名称”添加修改字典表的标准规则
        /// </summary>
        /// <param name="test"></param>
        /// <param name="disCountName"></param>
        /// <returns></returns>
        public async Task<ActionResult> DiscountEdit(string test = "", string disCountName = "")
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            ParkDiscountSettingDic model = new ParkDiscountSettingDic();
            if (!string.IsNullOrWhiteSpace(disCountName))
            {
                model = await parkDiscountSettingDicRepo.GetAsync(x => x.DiscountName == disCountName);
            }
            ViewBag.model = model;
            return View();
        }

        /// <summary>
        /// 优惠规则标准版添加
        /// </summary>
        /// <param name="formData">有值的时候才操作</param>
        /// <param name="isFresh">决定是否要进行车场的优惠规则刷数据</param>
        /// <returns></returns>
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> DoDiscountEdit(string formData, bool isFresh = false)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.ParkDiscountSettingDic>(formData, settings);
                    #region
                    if (model.ID > 0)//编辑
                    {
                        var entity = await parkDiscountSettingDicRepo.GetAsync(model.ID);
                        await parkDiscountSettingDicRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, x => x.Set(m => m.DiscountName, model.DiscountName)
                        .Set(m => m.OrderRecord, model.OrderRecord).Set(m => m.QueryUrl, model.QueryUrl).Set(m => m.DeductUrl, model.DeductUrl)
                        .Set(m => m.RollbackUrl, model.RollbackUrl).Set(m => m.SortWeight, model.SortWeight)
                        .Set(m => m.DefaultCheck, model.DefaultCheck)
                        );
                    }
                    else//新增
                    {
                        var entity = await parkDiscountSettingDicRepo.GetAsync(x => x.DiscountName == model.DiscountName);
                        if (entity != null)
                        {
                            return Json(new { success = !flag, err = "已经存在，不能重复添加" });
                        }
                        model.CreateTime = DateTime.Now;
                        await parkDiscountSettingDicRepo.InsertAsync(model);

                    }

                    #endregion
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
        /// 删除指定
        /// </summary>
        /// <param name="test"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> DiscountDelete(string test = "", long id = 0)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "o k";
            }
            if (id > 0)
            {
                await parkDiscountSettingDicRepo.DeleteOneAsync(x => x.ID == id);
            }
            await parkDiscountSettingDicRepo.DeleteOneAsync(x => x.ID == id);
            return "ok";

        }

        #endregion

        #region 享道 新老权益

        private static XDCXRightConfigRepo _XDCXRightConfigRepo = RepositoryContainer.Resolve<XDCXRightConfigRepo>();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> XDCXRightCofingSet()
        {
            var rightSet = await _XDCXRightConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
            if (rightSet == null)
            {
                rightSet = new XDCXRightConfig();
            }
            ViewBag.rightSet = rightSet;
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// 
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> XDCXRightCofingSetSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            XDCXRightConfig model = JsonConvert.DeserializeObject<XDCXRightConfig>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (!string.IsNullOrWhiteSpace(model.ID))
                {
                    var entity = await _XDCXRightConfigRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }

                    model.UpdateTime = DateTime.Now;
                    model.UpdateID = Identity.CMSUser.ID;
                    model.UpdateName = Identity.CMSUser.Name;
                    var oldEntity = entity.ToBsonDocument();
                    await _XDCXRightConfigRepo.UpdateAsync(entity.ID, model, oldEntity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    await _XDCXRightConfigRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 移动积分权益

        private static YDBonusCofingRepo _YDBonusCofingRepo = RepositoryContainer.Resolve<YDBonusCofingRepo>();
        private static YDBounsDiscountUseInfoRepo _YDBounsDiscountUseInfoRepo = RepositoryContainer.Resolve<YDBounsDiscountUseInfoRepo>();

        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> YDBonusCofingSet()
        {
            var rightSet = await _YDBonusCofingRepo.GetAsync(x => x.MallID == Identity.MallID);
            if (rightSet == null)
            {
                rightSet = new YDBounsConfig();
            }
            ViewBag.rightSet = rightSet;
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> YDBonusCofingSetSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            YDBounsConfig model = JsonConvert.DeserializeObject<YDBounsConfig>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (!string.IsNullOrWhiteSpace(model.ID))
                {
                    var entity = await _YDBonusCofingRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }

                    model.UpdateTime = DateTime.Now;
                    model.UpdateID = Identity.CMSUser.ID;
                    model.UpdateName = Identity.CMSUser.Name;
                    var oldEntity = entity.ToBsonDocument();
                    await _YDBonusCofingRepo.UpdateAsync(entity.ID, model, oldEntity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    await _YDBonusCofingRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> YDBonusIndex()
        {
            ViewBag.mallID = Identity.MallID;
            return View();
        }


        [HttpPost]
        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> YDBonusListView(long? mallID, DateTime? startTime, DateTime? endTime, string phone, long? uid, string cyphone, string mcTradeNo
           , string cyTradeNo, string orderTradeNo, string resultStatue = null, int? status = null, string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            if (!(startTime.HasValue && endTime.HasValue))
            {
                //两个时间必须都得有值
                ViewBag.ParkFeeOrderList = null;
                ViewBag.pager = "";
                ViewBag.pageSize = 0;

                return View();
            }

            var list = await _YDBounsDiscountUseInfoRepo.GetList(startTime, endTime, mallID, phone, uid, cyphone, mcTradeNo, cyTradeNo, orderTradeNo, resultStatue, status, pageIndex: pageIndex, pageSize: pageSize);
            var count = await _YDBounsDiscountUseInfoRepo.GetCount(startTime, endTime, mallID, phone, uid, cyphone, mcTradeNo, cyTradeNo, orderTradeNo, resultStatue, status);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            ViewBag.pageSize = pageSize;

            return View();
        }


        /// <summary>
        /// 列表导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task YDBonusListExport(long? mallID, DateTime? startTime, DateTime? endTime, string phone, long? uid, string cyphone, string mcTradeNo
           , string cyTradeNo, string orderTradeNo, string resultStatue = null, int? status = null)
        {

            if (!(startTime.HasValue && endTime.HasValue))
            {
                //两个时间必须都得有值
                Response.Redirect("/DiscountManage/YDBonusIndex?mallID=" + Identity.MallID + "&GroupID=6");
            }

            var taskId = await _YDBounsDiscountUseInfoRepo.Export_Extend(startTime, endTime, mallID, phone, uid, cyphone, mcTradeNo, cyTradeNo, orderTradeNo, resultStatue, status, Identity.CMSUser.ID, Identity.CMSUser.Name, connStringHidden);
            //var res = OrderExportService.Thrift.Rpc.OrderExportServiceProxy.Export(taskId);
            //if (res.Code != 0)
            //{
            //    Response.Redirect("/DiscountManage/YDBonusIndex?mallID=" + Identity.MallID + "&GroupID=6");
            //}
            //else
            //{
            //    Response.Redirect("/OrderExport/ExportTaskList?mallID=" + Identity.MallID + "&id=" + taskId);
            //}
            Response.Redirect("/OrderExport/ExportTaskList?mallID=" + Identity.MallID + "&id=" + taskId);
        }



        #endregion


        #region 成都远大定制会员权益


        /// <summary>
        /// 定制会员权益
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<ActionResult> CDYDMemberRightsSet(long parkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            ViewBag.rightsSet = rightsSet;

            ViewBag.mallID = Identity.MallID;
            ViewBag.parkID = parkID;
            return View();
        }

        /// <summary>
        /// 金茂定制会员权益、停车券POST
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> CDYDMemberRightsSetSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }

                    entity.JMRightSetO = model.JMRightSetO;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 重庆悦荟购物中心定制会员权益、停车券(20240423类似金茂)


        /// <summary>
        /// 重庆悦荟购物中心会员权益、停车券
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<ActionResult> CQHJMemberRightsSet(long parkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            ViewBag.rightsSet = rightsSet;

            ViewBag.mallID = Identity.MallID;
            ViewBag.parkID = parkID;
            return View();
        }

        /// <summary>
        /// 金茂定制会员权益、停车券POST
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> CQHJMemberRightsSetSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.JMRightSetO = model.JMRightSetO;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 宏伊国际广场定制停车券,单车牌每天使用次数限制


        /// <summary>
        /// 定制停车券
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<ActionResult> CouponMemberRightsSet(long parkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            ViewBag.rightsSet = rightsSet;

            ViewBag.mallID = Identity.MallID;
            ViewBag.parkID = parkID;
            return View();
        }

        /// <summary>
        /// 定制停车券POST
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> CouponMemberRightsSetSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.JMRightSetO = model.JMRightSetO;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 北京国贸

        /// <summary>
        /// 定制停车券
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> GuoMaoCouponRightsSet(long parkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            ViewBag.rightsSet = rightsSet;

            ViewBag.mallID = Identity.MallID;
            ViewBag.parkID = parkID;
            return View();
        }

        /// <summary>
        /// 定制停车券POST
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> GuoMaoCouponRightsSetSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.GuoMaoUpperSetO.CouponUpper = model.GuoMaoUpperSetO.CouponUpper;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }


        /// <summary>
        /// 定制积分
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> GuoMaoBonusRightsSet(long parkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(Identity.MallID, parkID);
            DZCommonRightSet rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            ViewBag.rightsSet = rightsSet;

            ViewBag.mallID = Identity.MallID;
            ViewBag.parkID = parkID;
            return View();
        }

        /// <summary>
        /// 定制积分POST
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> GuoMaoBonusRightsSetSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
            {
                return Json(new
                {
                    success = false,
                    err = CommonBLL.GetErrorMallIDRoleText()
                });
            }
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dzCommonRightSetRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (entity.MallID != model.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    entity.GuoMaoUpperSetO.BonusUpper = model.GuoMaoUpperSetO.BonusUpper;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dzCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 大宁定制积分，单车牌，手机号个数限制

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> FRBounsWithMobile(long mallId, long parkID)
        {
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest() { MallID = mallId });
            if (memberCardConfigList.Data != null)
            {
                ViewBag.CardLevels = memberCardConfigList.Data;
            }
            ViewBag.mallID = mallId;
            ViewBag.ParkID = parkID;

            var model = await bonusLimitSettingRepo.GetModel(mallId, parkID);
            ViewBag.model = model;
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(mallId, parkID);

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DoFRBounsWithMobile(string formData)
        {
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.BonusLimitSetting>(formData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    #region 
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑;
                    {
                        var entity = await bonusLimitSettingRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
                        if (entity != null)
                        {
                            var oldEntity = entity.ToBsonDocument();
                            entity.IsLimit = model.IsLimit;
                            entity.LimitType = model.LimitType;
                            entity.LimitValue = model.LimitValue;
                            entity.BonusLimitSettingConfigs = model.BonusLimitSettingConfigs;
                            entity.UpdateTime = DateTime.Now;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.Updator = Identity.CMSUser.Name;
                            await bonusLimitSettingRepo.UpdateAsync(entity.ID, entity.MallID, entity, oldEntity);
                        }
                    }
                    else//新增
                    {
                        model.CreatTime = DateTime.Now;
                        model.UpdateTime = DateTime.Now;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;
                        await bonusLimitSettingRepo.InsertAsync(model);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    err = ex.Message
                });
            }

            return Json(new
            {
                success = true
            });
        }

        #endregion

        #region 【雄峰城】【车场优惠定制】权益限定时间

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XFCMemberRight(long mallId, long parkID)
        {
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest() { MallID = mallId });
            if (memberCardConfigList.Data != null)
            {
                ViewBag.CardLevels = memberCardConfigList.Data;
            }
            ViewBag.mallID = mallId;
            ViewBag.ParkID = parkID;

            var model = await xFCMemberRightSetRepo.GetModel(mallId, parkID);
            ViewBag.model = model;
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(mallId, parkID);

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DoXFCMemberRight(string formData)
        {
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.XFCMemberRightRightSet>(formData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    #region 
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑;
                    {
                        var entity = await xFCMemberRightSetRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
                        if (entity != null)
                        {
                            var oldEntity = entity.ToBsonDocument();
                            entity.IsIntellegent = model.IsIntellegent;
                            entity.MemberRights = model.MemberRights;
                            entity.UpdateTime = DateTime.Now;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.Updator = Identity.CMSUser.Name;
                            await xFCMemberRightSetRepo.UpdateAsync(entity.ID, entity.MallID, entity, oldEntity);
                        }
                    }
                    else//新增
                    {
                        model.CreateTime = DateTime.Now;
                        model.CreateID = Identity.CMSUser.ID;
                        model.UpdateTime = DateTime.Now;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;
                        await xFCMemberRightSetRepo.InsertAsync(model);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    err = ex.Message
                });
            }

            return Json(new
            {
                success = true
            });
        }

        #endregion

        #region 旧版/新版积分，定制单车牌，手机号个数限制

        /// <summary>
        /// 只用到限制配置，  积分的使用规则，还是用标准版配置信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> BounsWithMobile(long mallId, long parkID)
        {
            if (parkID != 0 && !await ParkController.IsExsitsPark(mallId, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.mallID = mallId;
            ViewBag.ParkID = parkID;

            var model = await bonusLimitSettingRepo.GetModel(mallId, parkID);
            ViewBag.model = model;
            ViewBag.parkDiscountSetting = await DiscountCoreController.GetDiscountInfoWithConfig(mallId, parkID);

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DoBounsWithMobile(string formData)
        {
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.BonusLimitSetting>(formData, settings);
                    #region 
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑;
                    {
                        var entity = await bonusLimitSettingRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID && x.ParkID == model.ParkID);
                        if (entity != null)
                        {
                            var oldEntity = entity.ToBsonDocument();
                            entity.IsLimit = model.IsLimit;
                            entity.LimitType = model.LimitType;
                            entity.LimitValue = model.LimitValue;
                            entity.BonusLimitSettingConfigs = new List<BonusLimitSettingConfig>();
                            entity.UpdateTime = DateTime.Now;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.Updator = Identity.CMSUser.Name;
                            await bonusLimitSettingRepo.UpdateAsync(entity.ID, entity.MallID, entity, oldEntity);
                        }
                    }
                    else//新增
                    {
                        model.BonusLimitSettingConfigs = new List<BonusLimitSettingConfig>();
                        model.CreatTime = DateTime.Now;
                        model.UpdateTime = DateTime.Now;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;
                        await bonusLimitSettingRepo.InsertAsync(model);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    err = ex.Message
                });
            }

            return Json(new
            {
                success = true
            });
        }

        #endregion
    }
}