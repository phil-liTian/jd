using Mc.ClientUser.Service.ContractModel;
//using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.Business;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Newtonsoft.Json;

using MongoDB.Bson;
using System.Threading;
using MongoDB.Driver;
using Mc.Mall.Service.ContractModel;
using Mc.Park.DiscountService.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Mc.Coupon.API.ContractModel;
using Mc.Web.Util;
using Mallcoo.LiteApp.Service.ContractModel.Std.DTO;
using Mallcoo.LiteApp.API.Client.Std;
using LiteAppStd = Mallcoo.LiteApp.Code.Std;
using LiteAppDTO = Mallcoo.LiteApp.Service.ContractModel.Std.DTO;
using Nest;
using Microsoft.AspNetCore.Mvc.Filters;
using NPOI.SS.Formula.Functions;
using Mc.Park.MP.WebSite.Filter;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class ParkExtendController : BaseController
    {
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        //private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static InterfaceConfigRepo configRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        private static ParkingButtonDictRepo buttonRepo = RepositoryContainer.Resolve<ParkingButtonDictRepo>();
        private static ParkDemoInfoRepo parkDemoInfoRepo = RepositoryContainer.Resolve<ParkDemoInfoRepo>();
        private static ParkAuthConfigRepo parkAuthConfigRepo = RepositoryContainer.Resolve<ParkAuthConfigRepo>();
        private static ParkPurchaseBenefitsRepo parkPurchaseBenefitsRepo = RepositoryContainer.Resolve<ParkPurchaseBenefitsRepo>();
        private static VerSionConfigRepo verSionConfigRepo = RepositoryContainer.Resolve<VerSionConfigRepo>();
        private static ParkOfflineDeductionTypesRepo parkOfflineDeductionTypesRepo = RepositoryContainer.Resolve<ParkOfflineDeductionTypesRepo>();
        private static ParkDiscountSettingDicRepo parkDiscountSettingDicRepo = RepositoryContainer.Resolve<ParkDiscountSettingDicRepo>();
        private static ParkDiscountSettingRepo parkDiscountSettingRepo = RepositoryContainer.Resolve<ParkDiscountSettingRepo>();
        private static ParkCouponWhiteListRepo parkCouponWhiteListRepo = RepositoryContainer.Resolve<ParkCouponWhiteListRepo>();

        private static DiscountSettingRepo discountSettingRepo = RepositoryContainer.Resolve<DiscountSettingRepo>();
        private static DiscountSettingDicRepo discountSettingDicRepo = RepositoryContainer.Resolve<DiscountSettingDicRepo>();
        /// <summary>
        /// 停车场列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [MallPermission]
        public async Task<ActionResult> List(long mallID)
        {
            //ViewBag.hasPermission = Util.CheckLoginUtil.IsHasPermission(ParkPermission.DiscountManage.ToString());
            ViewBag.hasIndexPermission = Util.CheckLoginUtil.IsHasPermission(ParkPermission.MallParkList.ToString());
            if (ViewBag.hasIndexPermission)
            {
                Dictionary<string, string> urlList = new Dictionary<string, string>();
                // 三个链接，三个码
                var defaultBusiness = await GetBusinessDefault(mallID);
                if (defaultBusiness != null)
                {
                    var linkOld = $"https://m{(WebConfig.ParkMPEnvironmentType == "2" ? "" : "-t")}.mallcoo.cn/a/parking/{mallID}";
                    var linkPeace = $"https://m{(WebConfig.ParkMPEnvironmentType == "2" ? "" : "-t")}.mallcoo.cn/a/parking/{mallID}?mode=peace";
                    var linkPeaceV = $"https://m{(WebConfig.ParkMPEnvironmentType == "2" ? "" : "-t")}.mallcoo.cn/v/park/{mallID}/peaceCode/index?mid={mallID}";
                    var linkPeaceV_H5 = $"https://m{(WebConfig.ParkMPEnvironmentType == "2" ? "" : "-t")}.mallcoo.cn/v/park/peaceCode/index?mid={mallID}";
                    List<GetCommonCodeUrlEntity> GetCommonCodeUrlEntities = new List<GetCommonCodeUrlEntity>();
                    GetCommonCodeUrlEntities.Add(new GetCommonCodeUrlEntity()
                    {
                        Key = "linkOld",
                        Url = linkOld
                    });
                    GetCommonCodeUrlEntities.Add(new GetCommonCodeUrlEntity()
                    {
                        Key = "linkPeace",
                        Url = linkPeace
                    });
                    GetCommonCodeUrlEntities.Add(new GetCommonCodeUrlEntity()
                    {
                        Key = "linkPeaceV",
                        Url = linkPeaceV
                    });
                    var tempResUrl = await LiteAppServiceClient.GetInstance.GetCommonCodeAsync(
                        new Mallcoo.LiteApp.Service.ContractModel.Std.DTO.GetCommonCodeRequest()
                        {
                            MallId = mallID,
                            CommonCodeBussiness = Mallcoo.LiteApp.Enum.Std.CommonCodeBussiness.Park,
                            GetCommonCodeUrlEntities = GetCommonCodeUrlEntities
                        }
                        );
                    if (tempResUrl.Code == LiteAppStd.ApiReponseCode.Success && tempResUrl.Data != null)
                    {
                        var dataUrl = tempResUrl.Data.GetCommonCodeUrlResponseModels;
                        dataUrl.ForEach(item =>
                        {
                            if (item.Url == linkPeaceV)
                            {
                                item.Url = linkPeaceV_H5;
                            }
                            urlList.Add(item.Key, item.Url);
                        });
                    }
                    ViewBag.urlList = urlList;
                }
                ViewBag.defaultBusiness = defaultBusiness;
                var appIdList = await GetAppIdList(mallID);
                ViewBag.appIdList = appIdList;
            }
            
            return View();
        }

        #region

        /// <summary>
        /// 获取已设置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected async Task<GetBusinessDefaultAppModel> GetBusinessDefault(long mallID)
        {
            try
            {
                var tempRes = await LiteAppServiceClient.GetInstance.GetBusinessDefaultAppAsync(new GetBusinessDefaultAppRequest() { MallId = mallID, CommonCodeBussiness = Mallcoo.LiteApp.Enum.Std.CommonCodeBussiness.Park });
                if (tempRes.Code == LiteAppStd.ApiReponseCode.Success && tempRes.Data != null)
                {
                   return tempRes.Data;
                }
            }
            catch (Exception ex)
            {
            }
            return null;
        }

        protected async Task<List<LiteAppDTO.WxMiniAppModel>> GetAppIdList(long MallID)
        {
            try
            {
                var tempRes = await LiteAppServiceClient.GetInstance.AcquireWxMiniAppListAsync(new LiteAppDTO.GetWxMiniAppRequest() { MallID = MallID });
                if (tempRes.Code == LiteAppStd.ApiReponseCode.Success && tempRes.Data?.Count > 0)
                {
                   return tempRes.Data;
                }
            }
            catch (Exception ex) { }

            return null;
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<JsonResult> SetIndex(long mallID, long MiniId, int EnvironmentId)
        {
            var flag = false;
            string msg = string.Empty;
            Dictionary<string, string> urlList = new Dictionary<string, string>();
            try
            {
                var UseEnvironmentType = (Mallcoo.LiteApp.Enum.Std.UseEnvironmentType)EnvironmentId;
                var tempRes = await LiteAppServiceClient.GetInstance.SetBusinessDefaultAppAsync(
                    new Mallcoo.LiteApp.Service.ContractModel.Std.DTO.SetBusinessDefaultAppRequest()
                    {
                        MallId = mallID,
                        MiniId = MiniId,
                        UseEnvironmentType = UseEnvironmentType,
                        CommonCodeBussiness = Mallcoo.LiteApp.Enum.Std.CommonCodeBussiness.Park,
                        Updator = Identity.CMSUser.Name
                    });
                flag = tempRes.Code == LiteAppStd.ApiReponseCode.Success;
                msg = tempRes.Message;
                // 设置成功后要生成三个码
                var urlPrefix = "";
                var linkOld = $"https://m{(WebConfig.ParkMPEnvironmentType == "2" ? "" : "-t")}.mallcoo.cn/a/parking/{mallID}";
                var linkPeace = $"https://m{(WebConfig.ParkMPEnvironmentType == "2" ? "" : "-t")}.mallcoo.cn/a/parking/{mallID}?mode=peace";
                var linkPeaceV = $"https://m{(WebConfig.ParkMPEnvironmentType == "2" ? "" : "-t")}.mallcoo.cn/v/park/{mallID}/peaceCode/index?mid={mallID}";
                var linkPeaceV_H5 = $"https://m{(WebConfig.ParkMPEnvironmentType == "2" ? "" : "-t")}.mallcoo.cn/v/park/peaceCode/index?mid={mallID}";
                List<GetCommonCodeUrlEntity> GetCommonCodeUrlEntities = new List<GetCommonCodeUrlEntity>();
                GetCommonCodeUrlEntities.Add(new GetCommonCodeUrlEntity()
                {
                    Key = "linkOld",
                    Url = linkOld
                });
                GetCommonCodeUrlEntities.Add(new GetCommonCodeUrlEntity()
                {
                    Key = "linkPeace",
                    Url = linkPeace
                });
                GetCommonCodeUrlEntities.Add(new GetCommonCodeUrlEntity()
                {
                    Key = "linkPeaceV",
                    Url = linkPeaceV
                });
                var tempResUrl = await LiteAppServiceClient.GetInstance.GetCommonCodeAsync(
                    new Mallcoo.LiteApp.Service.ContractModel.Std.DTO.GetCommonCodeRequest()
                    {
                        MallId = mallID,
                        CommonCodeBussiness = Mallcoo.LiteApp.Enum.Std.CommonCodeBussiness.Park,
                        GetCommonCodeUrlEntities = GetCommonCodeUrlEntities
                    }
                    );
                if (tempResUrl.Code == LiteAppStd.ApiReponseCode.Success && tempResUrl.Data != null)
                {
                    var dataUrl = tempResUrl.Data.GetCommonCodeUrlResponseModels;
                    dataUrl.ForEach(item =>
                    {
                        if (item.Url == linkPeaceV)
                        {
                            item.Url = linkPeaceV_H5;
                        }
                        urlList.Add(item.Key, item.Url);
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag, err = msg, data = Newtonsoft.Json.JsonConvert.SerializeObject(urlList)  });
        }

        #endregion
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
        /// 停车场基础配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> ParkEdit(long mallID, long? id)
        {
            var provinceList = new List<string> { "京", "沪", "浙", "苏", "鲁", "粤", "晋", "冀", "豫", "川", "渝", "辽", "吉", "黑", "皖", "鄂", "湘", "赣", "闽", "陕", "甘", "宁", "蒙", "津", "贵", "云", "桂", "琼", "青", "新", "藏" };

            if (id.HasValue)//编辑
            {
                var park = await parkRepo.GetAsync(id.Value);
                ViewBag.Park = park;
                if (park.MallID != Identity.MallID)
                {
                    CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
                }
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

                        await parkRepo.UpdateAsync(park.ID, park, oldPark);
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
        [MallPermission]
        public async Task<ActionResult> SaveParkBonusRules(long mallID, BonusConvertTimeType bonusConvertTimeType, DateTime? startTime, DateTime? endTime, int deductionType, double newBonusConvertRules,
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
                            if (park.MallID != mallID)
                            {
                                return Json(new
                                {
                                    success = !flag,
                                    err = Util.CommonBLL.GetErrorParkText()
                                });
                            }
                            var count = 0;
                            var oldPark = park.ToBsonDocument();
                            if (park.ParkBonusRulesList == null || park.ParkBonusRulesList.Count == 0)
                                park.ParkBonusRulesList = new List<ParkBonusRules>();
                            count = park.ParkBonusRulesList.Count + 1;
                            ParkBonusRules parkBonusRules = new ParkBonusRules(bonusRulesID: count, bonusConvertTimeType: bonusConvertTimeType, planStartTime: startTime, planEndTime: endTime,
                                maxBonbus: maxBonbus, leastBonus: leastBonus, newBonusConvertTime: newBonusConvertTime, newBonusConvertRules: newBonusConvertRules,
                                deductionType: deductionType, newBonusConvertUnit: newBonusConvertUnit, newIsOpenBonusUnit: newIsOpenBonusUnit, bonusLimitType: bonusLimitType, number: number, newBonusConvertTimeUnit: newBonusConvertTimeUnit);
                            park.ParkBonusRulesList.Add(parkBonusRules);

                            await parkRepo.UpdateAsync(park.ID, park, oldPark);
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

        #region 优惠规则辅助


        #region 字典表

        /// <summary>
        /// 根据指定的“优惠规则名称”添加修改字典表的标准规则
        /// </summary>
        /// <param name="test"></param>
        /// <param name="disCountName"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkDiscountEdit(string test = "", string disCountName = "")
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
        [CheckPermission(ParkPermission.MallParkEdit)]

        [HttpPost]
        public async Task<JsonResult> DoParkDiscountEdit(string formData, bool isFresh = false)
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
                        .Set(m=>m.DefaultCheck,model.DefaultCheck)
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

                    if (isFresh)
                    {
                        var parkList = await parkRepo.GetListAsync(x => x.Status == Enum.Status.Normal);
                        foreach (var item in parkList)
                        {

                            var old = await parkDiscountSettingRepo.GetList(model.DiscountName, null, item.ID);
                            if (old != null && old.Count > 0)
                            {
                                await parkDiscountSettingDicRepo.UpdateOneAsync(x => x.DiscountName == model.DiscountName
                                , x => x.Set(f => f.QueryUrl, model.QueryUrl)
                                .Set(f => f.DeductUrl, model.DeductUrl)
                                .Set(f => f.RollbackUrl, model.RollbackUrl)
                                , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                            }
                            else
                            {
                                ParkDiscountSetting entity = new ParkDiscountSetting();
                                entity.MallID = item.MallID;
                                entity.PID = item.ID;
                                entity.IsOpen = true;
                                entity.IsStandard = true;
                                entity.SortWeight = model.SortWeight;
                                entity.QueryUrl = model.QueryUrl;
                                entity.DeductUrl = model.DeductUrl;
                                entity.RollbackUrl = model.RollbackUrl;
                                entity.OrderRecord = model.OrderRecord;
                                entity.DiscountName = model.DiscountName;
                                entity.DefaultCheck = model.DefaultCheck;
                                entity.UpdateID = Identity.CMSUser.ID;
                                entity.UpdateUserName = Identity.CMSUser.Name;
                                await parkDiscountSettingRepo.InsertAsync(entity);
                            }

                            
                        }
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



        private static List<ParkDiscountSettingDic> ParkDiscountSettingDicDefault = new List<ParkDiscountSettingDic>()
        {
            new ParkDiscountSettingDic()
            {
               DiscountName = "商场补贴",
               QueryUrl="StandardQuery/MallAllowance",
               DeductUrl="StandardDeduction/MallAllowance",
               RollbackUrl="StandardRollback/MallAllowance",
               OrderRecord ="1",
               SortWeight =400.0,
               DefaultCheck = true
            },
             new ParkDiscountSettingDic()
            {
               DiscountName = "会员权益",
               QueryUrl="StandardQuery/MemberRights",
               DeductUrl="StandardDeduction/MemberRights",
               RollbackUrl="StandardRollback/MemberRights",
               OrderRecord ="2",
               SortWeight =300.0,
                DefaultCheck = true
            },
              new ParkDiscountSettingDic()
            {
               DiscountName = "商场停车券",
               QueryUrl="StandardQuery/ParkCoupon",
               DeductUrl="StandardDeduction/ParkCoupon",
               RollbackUrl="StandardRollback/ParkCoupon",
               OrderRecord ="3",
               SortWeight =200.0,
                DefaultCheck = false
            },
               new ParkDiscountSettingDic()
            {
               DiscountName = "商场积分",
               QueryUrl="StandardQuery/BonusRights",
               DeductUrl="StandardDeduction/BonusRights",
               RollbackUrl="StandardRollback/BonusRights",
               OrderRecord ="4",
               SortWeight =100.0,
                DefaultCheck = false
            }
        };

        /// <summary>
        /// 添加默认规则字典内容
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpGet]
        public async Task<string> ParkDiscountSettingsDictAdd(string urlPrefix = "https://localhost:8377/")
        {
            string result = string.Empty;
            try
            {
                #region 默认优惠
                {
                    string url = urlPrefix;
                    foreach (var item in ParkDiscountSettingDicDefault)
                    {
                        var old = await parkDiscountSettingDicRepo.GetList(item.DiscountName);
                        if (old != null && old.Count > 0)
                        {
                            await parkDiscountSettingDicRepo.UpdateOneAsync(x => x.DiscountName == item.DiscountName
                            , x => x.Set(f => f.QueryUrl, (!string.IsNullOrWhiteSpace(item.QueryUrl) ? (urlPrefix + item.QueryUrl) : ""))
                            .Set(f => f.DeductUrl, (!string.IsNullOrWhiteSpace(item.DeductUrl) ? (urlPrefix + item.DeductUrl) : ""))
                            .Set(f => f.RollbackUrl, (!string.IsNullOrWhiteSpace(item.RollbackUrl) ? (urlPrefix + item.RollbackUrl) : ""))
                            , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
                        else
                        {
                            await parkDiscountSettingDicRepo.InsertAsync(new Entity.ParkDiscountSettingDic()
                            {
                                DiscountName = item.DiscountName,
                                QueryUrl = (!string.IsNullOrWhiteSpace(item.QueryUrl) ? (urlPrefix + item.QueryUrl) : ""),
                                DeductUrl = (!string.IsNullOrWhiteSpace(item.DeductUrl) ? (urlPrefix + item.DeductUrl) : ""),
                                RollbackUrl = (!string.IsNullOrWhiteSpace(item.RollbackUrl) ? (urlPrefix + item.RollbackUrl) : ""),
                                OrderRecord = item.OrderRecord,
                                SortWeight = item.SortWeight,
                                DefaultCheck = item.DefaultCheck
                            });
                        }
                    }
                    result = "Success";
                }
                #endregion
            }
            catch (Exception ex)
            {
                result = ex.Message;
            }

            return result;
        }

        #endregion

        #region 现有车场进行优惠核心规则添加
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpGet]
        public async Task<string> ParkDiscountSettingRefersh(string test = "")
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            string result = string.Empty;
            try
            {
                #region 
                {
                    var parkList = await parkRepo.GetListAsync();//x => x.Status == Mall.Enum.Status.Normal
                    var parkDiscountSettingDicList = await parkDiscountSettingDicRepo.GetListAsync();
                    foreach (var park in parkList)
                    {
                        foreach (var item in parkDiscountSettingDicList)
                        {
                            var old = await parkDiscountSettingRepo.GetList(item.DiscountName, parkID: park.ID);
                            if (old != null && old.Count > 0)
                            {
                                await parkDiscountSettingRepo.UpdateOneAsync(x => x.DiscountName == item.DiscountName
                                , x => x.Set(f => f.MallID, park.MallID)
                                .Set(f => f.QueryUrl, item.QueryUrl)
                                .Set(f => f.DeductUrl, item.DeductUrl)
                                .Set(f => f.RollbackUrl, item.RollbackUrl)
                                , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                            }
                            else
                            {
                                await parkDiscountSettingRepo.InsertAsync(new Entity.ParkDiscountSetting()
                                {
                                    MallID = park.MallID,
                                    DiscountName = item.DiscountName,
                                    QueryUrl = item.QueryUrl,
                                    DeductUrl = item.DeductUrl,
                                    RollbackUrl = item.RollbackUrl,
                                    OrderRecord = item.OrderRecord,
                                    IsOpen = true,
                                    IsStandard = true,
                                    PID = park.ID,
                                    SortWeight = item.SortWeight
                                });
                            }
                        }
                    }


                    result = "Success";
                }
                #endregion
            }
            catch (Exception ex)
            {
                result = ex.Message;
            }

            return result;
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpGet]
        public async Task<string> ParkThirdDiscountSettingRefersh(string test = "")
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            string result = string.Empty;
            try
            {
                #region 
                {
                    string service = "https://park.discount{env}.mallcoo.cn/";
                    string env = GetPlaceHolder();
                    service = service.Replace("{env}", env);

                    var parkList = await parkRepo.GetListAsync();//x => x.Status == Mall.Enum.Status.Normal
                    foreach (var park in parkList)
                    {
                        if (park.MallID > 0 && park.IsHaveThirdPrivilege)
                        {
                            string action = "";
                            switch (park.MallID)
                            {
                                case 10071:
                                case 10070:
                                    action = "LsgjDiscount";
                                    break;
                                case 212:
                                    action = "YgxyDiscount";
                                    break;
                                case 10501:
                                case 10502:
                                case 10571:
                                case 10570:
                                    action = "CdWxcDiscount";
                                    break;
                                default:
                                    action = "DefaultDiscount";
                                    break;
                            }
                            //await parkDiscountSettingRepo.InsertAsync(new Entity.ParkDiscountSetting()
                            //{
                            //    DiscountName = "第三方优惠",
                            //    QueryUrl = service + "ThirdQuery/" + action,
                            //    DeductUrl = service + "ThirdDeduction/" + action,
                            //    RollbackUrl = "",
                            //    OrderRecord = "11",
                            //    IsOpen = true,
                            //    IsStandard = false,
                            //    PID = park.ID
                            //});
                            result += park.MallID + "|" + park.ID + ",";
                        }
                    }

                    result += "Success";
                }
                #endregion
            }
            catch (Exception ex)
            {
                result = ex.Message;
            }

            return result;
        }
        #endregion

        #region 车场商场权益添加（优惠过滤器）

        private MallRightsRepo mallRightsRepo = RepositoryContainer.Resolve<MallRightsRepo>();

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpGet]
        public async Task<string> MallRightRefersh(string test = "")
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            string result = string.Empty;
            try
            {
                #region 
                {
                    var parkList = await parkRepo.GetListAsync(x => x.Status == Enum.Status.Normal);
                    var temp = parkList.GroupBy(x => new { x.MallID }).Select(x => x.First().MallID).ToList();
                    List<long> MallIDList = new List<long>();
                    foreach (var park in parkList)
                    {
                        if (MallIDList.Contains(park.MallID)) { continue; }
                        MallIDList.Add(park.MallID);
                        var mallList = parkList.Where(x => x.MallID == park.MallID).ToList();
                        var mallRights = await mallRightsRepo.GetAsync(x => x.mallID == park.MallID);
                        if (mallRights == null)
                        {
                            MallRights model = new MallRights();
                            model.Standard = new List<MallRightsItem>();
                            model.Nosec = new List<MallRightsItem>();
                            model.mallID = park.MallID;
                            #region 主动缴费

                            var IsHaveMallAllowance = mallList.Exists(x => x.IsHaveMallAllowance == true);
                            var IsMemberRight = true;
                            var IsBouns = mallList.Exists(x => x.PaymentSupportTypes.Contains(PaymentSupporType.Bonus) || x.PaymentSupportTypes.Contains(PaymentSupporType.NewBonus));
                            var IsCoupon = mallList.Exists(x => x.PaymentSupportTypes.Contains(PaymentSupporType.Coupon));
                            var AuthConfig = await parkAuthConfigRepo.GetListAsync(x => x.MallID == park.MallID);
                            var IsRightsUsedOnlyByMember = false;
                            if (AuthConfig != null)
                            {
                                IsRightsUsedOnlyByMember = AuthConfig.Exists(x => x.IsRightsUsedOnlyByMember == true);
                            }
                            model.IsRightsUsedOnlyByMember = IsRightsUsedOnlyByMember;
                            model.Standard.Add(new MallRightsItem()
                            {
                                OrderRecord = "1",
                                isOpen = IsHaveMallAllowance
                            });
                            model.Standard.Add(new MallRightsItem()
                            {
                                OrderRecord = "2",
                                isOpen = IsMemberRight
                            });
                            model.Standard.Add(new MallRightsItem()
                            {
                                OrderRecord = "3",
                                isOpen = IsCoupon
                            });
                            model.Standard.Add(new MallRightsItem()
                            {
                                OrderRecord = "4",
                                isOpen = IsBouns
                            });
                            #endregion

                            #region 免密支付
                            var parkD = mallList.Where(x => x.DeduContent != "" && x.DeduContent != null).FirstOrDefault();
                            if (parkD != null)
                            {
                                model.DeduContent = parkD.DeduContent;
                            }

                            IsHaveMallAllowance = false;
                            IsMemberRight = false;
                            IsBouns = false;
                            IsCoupon = false;
                            List<DeductionType> DeductionTypeList = new List<DeductionType>();
                            var parkOffline = mallList.Select(x => x.OfflineDeductionTypes).ToList();
                            if (parkOffline != null)
                            {
                                foreach (var oItem in parkOffline)
                                {
                                    DeductionTypeList.AddRange(oItem);
                                }
                                DeductionTypeList = DeductionTypeList.Distinct().ToList();
                                foreach (var dItem in DeductionTypeList)
                                {
                                    switch (dItem)
                                    {
                                        case DeductionType.Allowance:
                                            IsHaveMallAllowance = true;
                                            break;
                                        case DeductionType.Right:
                                            IsMemberRight = true;
                                            break;
                                        case DeductionType.Coupon:
                                            IsCoupon = true;
                                            break;
                                        case DeductionType.Bonus:
                                            IsBouns = true;
                                            break;
                                    }
                                }
                            }
                            model.Nosec.Add(new MallRightsItem()
                            {
                                OrderRecord = "1",
                                isOpen = IsHaveMallAllowance
                            });
                            model.Nosec.Add(new MallRightsItem()
                            {
                                OrderRecord = "2",
                                isOpen = IsMemberRight
                            });
                            model.Nosec.Add(new MallRightsItem()
                            {
                                OrderRecord = "3",
                                isOpen = IsCoupon
                            });
                            model.Nosec.Add(new MallRightsItem()
                            {
                                OrderRecord = "4",
                                isOpen = IsBouns
                            });
                            #endregion

                            await mallRightsRepo.InsertAsync(model);
                        }
                    }
                    result = "Success";
                }
                #endregion
            }
            catch (Exception ex)
            {
                result = ex.Message;
            }

            return result;
        }
        #endregion


        /// <summary>
        /// 为指定车场“优惠核心规则”添加标准优惠规则（供添加车场的时候调用）
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task ParkDiscountSettingsEdit(long parkID)
        {

            var list = await parkDiscountSettingDicRepo.GetListAsync();
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    var old = await parkDiscountSettingRepo.GetList(item.DiscountName);
                    if (old == null || old.Count == 0)
                    {
                        await parkDiscountSettingRepo.InsertAsync(new Entity.ParkDiscountSetting()
                        {
                            DiscountName = item.DiscountName,
                            QueryUrl = item.QueryUrl,
                            DeductUrl = item.DeductUrl,
                            RollbackUrl = item.RollbackUrl,
                            UpdateID = Identity.CMSUser.ID,
                            UpdateUserName = Identity.CMSUser.Name,
                            MallID = Identity.MallID,
                            OrderRecord = item.OrderRecord,
                            DefaultCheck = item.DefaultCheck,
                            PID = parkID
                        });
                    }
                }
            }
        }

        #endregion

        /// <summary>
        /// 停车场缴费配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> ParkFeeEdit(long mallID, string ids = "")
        {
            if (!string.IsNullOrWhiteSpace(ids))
            {
                var Ids = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                if (Ids.Count == 1)
                {
                    var park = await parkRepo.GetAsync(Ids[0]);
                    ViewBag.Park = park;
                    if (park.MallID != mallID)
                    {
                        CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
                    }
                    //添加字典表的标准优惠规则
                    await ParkDiscountSettingsEdit(Ids[0]);

                    //add by wulefu 2018-01-17
                    var purchaseBenefit = await parkPurchaseBenefitsRepo.GetAsync(x => x.MallID == park.MallID && x.ParkID == park.ID && x.Status == Enum.Status.Normal);
                    ViewBag.PurchaseBenefit = purchaseBenefit;
                    var discountList = await DiscountCoreController.GetDiscountInfo(park.MallID, park.ID);
                    if (discountList?.Count > 0)
                    {
                        var bonusConfig = discountList.FirstOrDefault(n => n.OrderRecord == "4" && n.DiscountName == "商场积分");
                        ViewBag.isOpen = (bonusConfig == null) || bonusConfig.IsOpen;

                        var bonusConfigMember = discountList.FirstOrDefault(n => n.OrderRecord == "2" && n.DiscountName == "会员权益");
                        ViewBag.isOpenMember = (bonusConfigMember == null) || bonusConfigMember.IsOpen;
                    }
                    else
                    {
                        ViewBag.isOpen = false;
                        ViewBag.isOpenMember = false;
                    }
                    var discountListT = await DiscountCoreController.GetDiscountInfoWithConfig(park.MallID, park.ID);
                    ViewBag.parkDiscountSetting = discountListT;
                }
            }

            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
            {
                ViewBag.CardLevels = memberCardConfigList.Data;
            }
                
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
            var verSionNumber = await verSionConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
            ViewBag.verSionNumber = verSionNumber != null ? (verSionNumber.VerSion == VerSionNumber.VerSion_3 ? 1 : 0) : 0;//默认为2.0，如果有数据，并且配了3.0则为1

            if (ID != 0)
            {
                var park = await parkRepo.GetAsync(ID.Value);
                if (park.MallID != Identity.MallID)
                {
                    CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
                }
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
                                    var subFuctionIDXC = 10;
                                    var subFuctionNameXC = "车位寻车";
                                    var subPageAttributeIDXC = 21;
                                    var subPageAttributeNameXC = "蓝牙寻车";

                                    item.SubFunction = new ParkingButtonDict()
                                    {
                                        ID = park.RemeberSpaceType == 1 ? 12 : 10,
                                        ParentID = item.Function.ID,
                                        Name = park.RemeberSpaceType == 1 ? "视频寻车" : "车位寻车",
                                    };
                                    if (park.RemeberSpaceType == 3)
                                    {
                                        subFuctionIDXC = 58;  //数据库新增数据的ID
                                        subFuctionNameXC = "无地图视频寻车";
                                        subPageAttributeIDXC = (park.IsSupportCarSnapshot ? 20 : 21);
                                        subPageAttributeNameXC = (park.IsSupportCarSnapshot ? "展示列表图片" : "不展示列表图片");
                                    }
                                    else if (park.RemeberSpaceType == 1)
                                    {
                                        subFuctionIDXC = 12;
                                        subFuctionNameXC = "视频寻车";
                                        subPageAttributeIDXC = (park.IsSupportCarSnapshot ? 20 : 21);
                                        subPageAttributeNameXC = (park.IsSupportCarSnapshot ? "展示列表图片" : "不展示列表图片");
                                    }
                                    else if (park.RemeberSpaceType == 0)
                                    {
                                        subPageAttributeIDXC = (park.RemeberSpaceType == 0 ? 18 : 19);
                                        subPageAttributeNameXC = (park.RemeberSpaceType == 0 ? "蓝牙寻车" : "手动寻车");
                                    }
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
                        if (verSionNumber?.VerSion == VerSionNumber.VerSion_3)
                        {
                            if (park.ParkingButtonList?.Count > 0)
                            {
                                foreach (var item in park.ParkingButtonList)
                                {
                                    if (item.Function.Name == "缴费")
                                    {
                                        if (item.SubFunction.Name == "车牌缴费" && item.ButtonIcon == "mc/59/q8/x6/e4-2d57-4b57-aa8f-2695c3ed900d.png")
                                        {
                                            item.ButtonIcon = "mc/63/08/h8/e8-7e66-46b1-a1f2-f0b13479497b.png";
                                        }
                                        else if (item.SubFunction.Name == "扫码缴费" && item.ButtonIcon == "mc/59/q8/x6/e4-2d57-4b57-aa8f-2695c3ed900d.png")
                                        {
                                            item.ButtonIcon = "mc/6b/04/ha/5e-8d6a-4339-87eb-b14af7117613.png";
                                        }
                                    }
                                    else if (item.Function.Name == "记车位" && item.ButtonIcon == "mc/58/q6/x6/41-bac2-495b-b418-1d004b980637.png")
                                    {
                                        item.ButtonIcon = "mc/6a/03/ha/91-4c80-4aa4-923d-3cb43663edce.png";
                                    }
                                    else if (item.Function.Name == "寻车" && item.ButtonIcon == "mc/5a/q8/x0/8d-b559-4060-b6a2-8b472d49c865.png")
                                    {
                                        item.ButtonIcon = "mc/62/02/h1/57-aee9-4afb-a9b4-70780a488e86.png";
                                    }
                                    else if (item.Function.Name == "车辆管理" && item.ButtonIcon == "mc/52/ta/u2/09-c28f-44c9-9685-13d7e94ad73b.png")
                                    {
                                        item.ButtonIcon = "mc/69/03/hd/32-0ca4-4162-8960-ac01f8d8ddec.png";
                                    }
                                    else if (item.Function.Name == "缴费记录" && item.ButtonIcon == "mc/6d/0b/fe/7a-457b-4be9-a6bf-163be22b8c0d.png")
                                    {
                                        item.ButtonIcon = "mc/6d/0b/fe/7a-457b-4be9-a6bf-163be22b8c0d.png";
                                    }
                                    else if (item.Function.Name == "自定义链接" && item.ButtonIcon == "mc/35/ca/b8/7c-dd16-4cca-8890-1d3f12ccd7f8.png")
                                    {
                                        item.ButtonIcon = "mc/6b/00/hf/ed-9a5e-4b58-8666-018def3fed3c.png";
                                    }
                                }
                            }
                        }
                        ViewBag.ParkingButtonList = park.ParkingButtonList;
                    }
                }

            }

            //停车场功能按钮
            ViewBag.ParkingBuutonDict = DataDict.ParkingBuutonDict;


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
            // 无地图视频寻车与视频寻车使用同样的子系统
            if (id == 58)
            {
                id = 12;
            }
            var buttonList = await buttonRepo.GetList(id);
            var versionConfig = await verSionConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
            if (versionConfig?.VerSion == VerSionNumber.VerSion_3)
            {
                if (buttonList?.Count > 0)
                {
                    foreach (var item in buttonList)
                    {
                        if (item.Name == "车牌缴费")
                        {
                            item.DefaultIcon = "mc/63/08/h8/e8-7e66-46b1-a1f2-f0b13479497b.png";
                        }
                        else if (item.Name == "扫码缴费")
                        {
                            item.DefaultIcon = "mc/6b/04/ha/5e-8d6a-4339-87eb-b14af7117613.png";
                        }
                        else if (item.Name == "记车位")
                        {
                            item.DefaultIcon = "mc/6a/03/ha/91-4c80-4aa4-923d-3cb43663edce.png";
                        }
                        else if (item.Name == "寻车")
                        {
                            item.DefaultIcon = "mc/62/02/h1/57-aee9-4afb-a9b4-70780a488e86.png";
                        }
                        else if (item.Name == "车辆管理")
                        {
                            item.DefaultIcon = "mc/69/03/hd/32-0ca4-4162-8960-ac01f8d8ddec.png";
                        }
                        else if (item.Name == "缴费记录")
                        {
                            item.DefaultIcon = "mc/6d/0b/fe/7a-457b-4be9-a6bf-163be22b8c0d.png";
                        }
                        else if (item.Name == "自定义链接")
                        {
                            item.DefaultIcon = "mc/6b/00/hf/ed-9a5e-4b58-8666-018def3fed3c.png";
                        }
                    }
                }
            }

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
                //var mall = mallRepo.Get(Identity.MallID);
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.Park>(formData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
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
                        config.FuseConfig = new Entity.FuseConfig(60, 10, config.NotifyPerson);
                        config.UpdateTime = DateTime.Now;
                        config.UpdatorID = Identity.CMSUser.ID;
                        config.Updator = Identity.CMSUser.Name;
                        await configRepo.InsertAsync(config);
                    }
                    else
                    {
                        if (config.FuseConfig == null)
                            config.FuseConfig = new Entity.FuseConfig(60, 10, config.NotifyPerson);

                        var oldConfig = config.ToBsonDocument();
                        config.FuseConfig.NotifyPerson = string.IsNullOrWhiteSpace(notifyPerson) ? "" : notifyPerson.Replace("，", ",");
                        config.UpdateTime = DateTime.Now;
                        config.UpdatorID = Identity.CMSUser.ID;
                        config.Updator = Identity.CMSUser.Name;
                        await configRepo.UpdateAsync(config.ID, config, oldConfig);

                    }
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
                            park.IsSupportSpecailRegion = model.IsSupportSpecailRegion;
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
                            park.Updator = Identity.CMSUser.Name + " _rightdata";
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
                            park.ParkIndexLogoHref = model.ParkIndexLogoHref;
                            park.IsShowCarBindGuide = model.IsShowCarBindGuide;
                            park.IsShowParkZeroPay = model.IsShowParkZeroPay;

                            await parkRepo.UpdateAsync(park.ID, park, oldPark);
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

                            await parkRepo.UpdateAsync(model.ID, model, oldPark);

                            #region 新建默认的标准版优惠规则核心，并开启标准版

                            var list = await discountSettingDicRepo.GetAllList(0);
                            if (list != null && list.Count > 0)
                            {
                                foreach (var item in list)
                                {
                                    //
                                    var old = await discountSettingRepo.GetList(item.DiscountName, null, 0, model.ID.ToString());
                                    if (old == null || old.Count == 0)
                                    {
                                        await discountSettingRepo.InsertAsync(new Entity.DiscountSetting()
                                        {
                                            DiscountName = item.DiscountName,
                                            QueryUrl = item.QueryUrl,
                                            DeductUrl = item.DeductUrl,
                                            RollbackUrl = item.RollbackUrl,
                                            UpdateID = Identity.CMSUser.ID,
                                            UpdateUserName = Identity.CMSUser.Name,
                                            MallID = Identity.MallID,
                                            OrderRecord = item.OrderRecord,
                                            BusiType = item.BusiType,
                                            BusiID = model.ID.ToString(),
                                            IsOpen = !((item.OrderRecord == "4" && item.DiscountName == "商场积分") || (item.OrderRecord == "2" && item.DiscountName == "会员权益")),
                                            IsStandard = true,
                                            SortWeight = item.SortWeight,
                                            BackUrl = string.IsNullOrWhiteSpace(item.BackUrl) ? "" : item.BackUrl.Replace("{mallid}", model.MallID.ToString()),
                                            DiscountType = item.DiscountType
                                        });
                                    }

                                    //兼容1.0
                                    var oldT = await parkDiscountSettingRepo.GetList(item.DiscountName, null, model.ID);
                                    if (oldT == null || oldT.Count == 0)
                                    {
                                        await parkDiscountSettingRepo.InsertAsync(new Entity.ParkDiscountSetting()
                                        {
                                            DiscountName = item.DiscountName,
                                            QueryUrl = item.QueryUrl,
                                            DeductUrl = item.DeductUrl,
                                            RollbackUrl = item.RollbackUrl,
                                            UpdateID = Identity.CMSUser.ID,
                                            UpdateUserName = Identity.CMSUser.Name,
                                            MallID = Identity.MallID,
                                            OrderRecord = item.OrderRecord,
                                            PID = model.ID,
                                            IsOpen = !((item.OrderRecord == "4" && item.DiscountName == "商场积分") || (item.OrderRecord == "2" && item.DiscountName == "会员权益")),
                                            IsStandard = true,
                                            SortWeight = item.SortWeight,
                                            BackUrl = string.IsNullOrWhiteSpace(item.BackUrl) ? "" : item.BackUrl.Replace("{mallid}", model.MallID.ToString())
                                        });
                                    }
                                }
                            }


                            #endregion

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
                                    parkAuthConfig.IsOnlyBind = newAuthConfig.IsOnlyBind;
                                    parkAuthConfig.RightIsRefundWhenNoPwdPay = newAuthConfig.RightIsRefundWhenNoPwdPay;
                                    parkAuthConfig.IsEnterNotify = newAuthConfig.IsEnterNotify;
                                    parkAuthConfig.IsExitNotify = newAuthConfig.IsExitNotify;
                                    parkAuthConfig.AuthChannels = newAuthConfig.AuthChannels;
                                    parkAuthConfig.IsRightsUsedOnlyByMember = newAuthConfig.IsRightsUsedOnlyByMember;


                                    parkAuthConfig.UpdateTime = DateTime.Now;
                                    parkAuthConfig.UpdatorID = Identity.CMSUser.ID;
                                    parkAuthConfig.Updator = Identity.CMSUser.Name;

                                    await parkAuthConfigRepo.UpdateAsync(parkAuthConfig.ID, parkAuthConfig, oldParkAuthConfig);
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

                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }

                    var idList = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                    var errorIds = new List<long>();

                    foreach (var id in idList)
                    {
                        if (id > 0)//编辑
                        {
                            var park = await parkRepo.GetAsync(id);
                            if (park.MallID != model.MallID)
                            {
                                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
                            }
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
                            park.CouponUseNumberEveryTime = model.CouponUseNumberEveryTime;

                            park.PaidMemberTitle = model.PaidMemberTitle;
                            park.PaidMemberRight = model.PaidMemberRight;
                            park.PaidMemberLimitType = model.PaidMemberLimitType;
                            park.PaidMemberNumber = model.PaidMemberNumber;

                            //优惠开关
                            park.MallAllowanceIsIntellegent = model.MallAllowanceIsIntellegent;
                            park.PaidMemberIsIntellegent = model.PaidMemberIsIntellegent;
                            park.MemberRightsIsIntellegent = model.MemberRightsIsIntellegent;
                            park.BonusIsIntellegent = model.BonusIsIntellegent;
                            park.BonusZeroLimit = model.BonusZeroLimit;
                            park.CouponIsIntellegent = model.CouponIsIntellegent;
                            park.CouponCanExceed = park.CouponIsIntellegent ? model.CouponCanExceed : false;

                            await parkRepo.UpdateAsync(park.ID, park, oldPark);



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
        [MallPermission]
        public async Task<ActionResult> ChangeParkStatus(long mallID, long id, Enum.Status status)
        {
            var flag = false;

            try
            {
                var park = await parkRepo.GetAsync(id);
                if (park.MallID != mallID)
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                var oldPark = park.ToBsonDocument();
                if (park != null)
                {
                    park.Status = status;
                    park.UpdateTime = DateTime.Now;
                    park.UpdatorID = Identity.CMSUser.ID;
                    park.Updator = Identity.CMSUser.Name;

                    await parkRepo.UpdateAsync(park.ID, park, oldPark);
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
        [MallPermission]
        public async Task<ActionResult> ChangeBonusRulesStatus(long mallID, long id, long bonusRulesId, Enum.Status status)
        {
            var flag = false;

            try
            {
                List<ParkBonusRules> list = new List<ParkBonusRules>();
                var park = await parkRepo.GetAsync(id);
                if (park.MallID != mallID)
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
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

                    await parkRepo.UpdateAsync(park.ID, park, oldPark);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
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
                    await parkDemoInfoRepo.UpdateAsync(parkDemoInfo.ID, parkDemoInfo, parkDemoInfo.ToBsonDocument());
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

        [HttpGet]
        public async Task<ActionResult> BrushDataDefaultLink()
        {
            var buttondict = await buttonRepo.GetAsync(9);//记车位
            buttondict.DefaultLink = "//m{env}.mallcoo.cn/a/map/{mallid}/shop/p0#parkfn=markcar";
            await buttonRepo.UpdateOneAsync(x => x.ID == buttondict.ID, buttondict);

            var buttondict1 = await buttonRepo.GetAsync(10);//车位寻车
            buttondict1.DefaultLink = "//m{env}.mallcoo.cn/a/map/{mallid}/shop/p0#parkfn=findcar&payurl={payurl}";
            await buttonRepo.UpdateOneAsync(x => x.ID == buttondict1.ID, buttondict1);
            return Json(new { success = true });
        }

        #region 无感停车权益配置(201807旧)

        /// <summary>
        /// 无感停车权益配置
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> OfflineDeductionTypes(long mallID)
        {
            var model = await parkOfflineDeductionTypesRepo.GetByMallID(mallID);
            ViewBag.model = model;
            ViewBag.MallID = mallID;
            return View();
        }


        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoEditOfflinedeductiontype(string formData)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.ParkOfflineDeductionTypes>(formData, settings);

                    #region 
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑
                    {
                        var parkOfflineDeductionTypes = await parkOfflineDeductionTypesRepo.GetAsync(model.ID);
                        var oldPark = parkOfflineDeductionTypes.ToBsonDocument();
                        parkOfflineDeductionTypes.DeduContent = model.DeduContent;
                        parkOfflineDeductionTypes.OfflineDeductionTypes = model.OfflineDeductionTypes;
                        parkOfflineDeductionTypes.UpdateTime = DateTime.Now;
                        parkOfflineDeductionTypes.UpdatorID = Identity.CMSUser.ID;
                        parkOfflineDeductionTypes.Updator = Identity.CMSUser.Name + " _rightdata";
                        await parkOfflineDeductionTypesRepo.UpdateAsync(parkOfflineDeductionTypes.ID, parkOfflineDeductionTypes, oldPark);
                    }
                    else//新增
                    {
                        model.CreateTime = DateTime.Now;
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        await parkOfflineDeductionTypesRepo.InsertAsync(model);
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

        //public ActionResult ParkCouponWhiteList_bak()
        //{
        //    return View();
        //}

        //public async Task<ActionResult> ParkCouponWhiteList(long mallID, long parkID)//已废弃
        //{
        //    var parkCouponWhite = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
        //    ViewBag.parkCouponWhite = parkCouponWhite;
        //    ViewBag.parkID = parkID;
        //    return View();
        //}

        //public async Task<ActionResult> SaveParkCouponWhiteList(string formData)
        //{
        //    bool success = false;
        //    string err = "错误，操作失败！";

        //    ParkCouponWhiteList rechargeRule = JsonConvert.DeserializeObject<ParkCouponWhiteList>(formData, settings);

        //    //var l = ids.Split(',').Where(x => rechargeRulesList.Exists(y => y.ID.ToString() == x));
        //    //var l1 = ids.Split(',').Where(x => !rechargeRulesList.Exists(y => y.ID.ToString() == x));
        //    //return null;
        //    if (rechargeRule != null)
        //    {
        //        if (rechargeRule.ID > 0)
        //        {
        //            var parkCouponWhite = await parkCouponWhiteListRepo.GetAsync(rechargeRule.ID);
        //            parkCouponWhite.RuleIds = rechargeRule.RuleIds;
        //            parkCouponWhite.MultiCouponLimitType = rechargeRule.MultiCouponLimitType;
        //            parkCouponWhite.MultiCouponUseNumber = rechargeRule.MultiCouponUseNumber;
        //            parkCouponWhite.CouponLimitType = rechargeRule.CouponLimitType;
        //            parkCouponWhite.CouponUseNumber = rechargeRule.CouponUseNumber;
        //            await parkCouponWhiteListRepo.UpdateOneAsync(x => x.ID == parkCouponWhite.ID, parkCouponWhite);
        //        }
        //        else
        //        {
        //            await parkCouponWhiteListRepo.InsertAsync(rechargeRule);
        //        }
        //    }

        //    return Json(new { success = true, err = err });
        //}

        /// <summary>
        /// 不可叠加券 1.新城；2.BFC外滩金融中心
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="mallName"></param>
        /// <returns></returns>
        [CheckPermission(19,ParkPermission.DJTCQ_Config)]//19|定制站点
        public async Task<ActionResult> ParkCouponWhiteListV2(long mallID,long parkID,string mallName ="")
        {
            var parkCouponWhite = await parkCouponWhiteListRepo.GetAsync(x=>x.MallID == mallID && x.ParkID == parkID && x.Type ==2);
            ViewBag.parkCouponWhite = parkCouponWhite;
            ViewBag.parkID = parkID;
            ViewBag._mallName = mallName;
            return View();
        }

        /// <summary>
        /// 可叠加券 1.新城；2.BFC外滩金融中心
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="mallName"></param>
        /// <returns></returns>
        [CheckPermission(19,ParkPermission.DJTCQ_Config)]//19|定制站点
        public async Task<ActionResult> ParkCouponWhiteListMulti(long mallID, long parkID, string mallName = "")
        {
            var parkCouponWhite = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID && x.Type == 1);
            ViewBag.parkCouponWhite = parkCouponWhite;
            ViewBag.parkID = parkID;
            ViewBag._mallName = mallName;
            return View();
        }

        /// <summary>
        /// 保存 不可叠加券、可叠加券
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(19,ParkPermission.DJTCQ_Config)]
        [HttpPost]
        public async Task<ActionResult> SaveParkCouponWhiteListV2(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            ParkCouponWhiteList rechargeRule = JsonConvert.DeserializeObject<ParkCouponWhiteList>(formData, settings);

            //var l = ids.Split(',').Where(x => rechargeRulesList.Exists(y => y.ID.ToString() == x));
            //var l1 = ids.Split(',').Where(x => !rechargeRulesList.Exists(y => y.ID.ToString() == x));
            //return null;
            if (rechargeRule != null)
            {
                var other = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == rechargeRule.MallID && x.ParkID == rechargeRule.ParkID && x.Type != rechargeRule.Type);
                if (other != null && rechargeRule.RuleIds != null)
                {
                    var sames = other.RuleIds.Where(x => rechargeRule.RuleIds.Contains(x));
                    if (sames != null && sames.Count() > 0)
                    {
                        return Json(new { success = false, err = $"{(rechargeRule.Type == 2 ? "可叠加券" : "不可叠加券")}中已有如下券规则", sames = string.Join("，", sames) });
                    }
                }
                if (rechargeRule.ID > 0)
                {
                    var parkCouponWhite = await parkCouponWhiteListRepo.GetAsync(rechargeRule.ID);
                    parkCouponWhite.RuleIds = rechargeRule.RuleIds;
                    parkCouponWhite.RuleString = rechargeRule.RuleString;
                    parkCouponWhite.MultiCouponLimitType = rechargeRule.MultiCouponLimitType;
                    parkCouponWhite.MultiCouponUseNumber = rechargeRule.MultiCouponUseNumber;
                    parkCouponWhite.CouponLimitType = rechargeRule.CouponLimitType;
                    parkCouponWhite.CouponUseNumber = rechargeRule.CouponUseNumber;
                    parkCouponWhite.CouponUseNumberEveryTime = rechargeRule.CouponUseNumberEveryTime;
                    await parkCouponWhiteListRepo.UpdateOneAsync(x => x.ID == parkCouponWhite.ID, parkCouponWhite);
                }
                else
                {
                    await parkCouponWhiteListRepo.InsertAsync(rechargeRule);
                }
            }

            return Json(new { success = true, err = err });
        }

        //[CheckPermission(ParkPermission.MallParkList)]
        //public async Task<ActionResult> ParkCouponWhiteListView(long mallID,DateTime? startTime, DateTime? endTime, Mall.Enum.Status? status, string keyword, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        //{
        //    var parkList = await parkCouponWhiteListRepo.GetList(mallID, startTime, endTime, status, keyword, pageIndex, pageSize);
        //    var count = await parkCouponWhiteListRepo.GetCount(mallID, startTime, endTime, status, keyword);
        //    var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

        //    ViewBag.ParkList = parkList;
        //    ViewBag.pager = pager;

        //    return View();
        //}

        //[CheckPermission(ParkPermission.MallParkEdit)]
        //public async Task<ActionResult> DoEditParkCouponWhiteList(long mallID,string rules)
        //{
        //    try
        //    {
        //        var ruleArray = rules.Replace("，",",").Split(',');

        //        for (int i = 0; i < ruleArray.Length; i++)
        //        {
        //            var parkCouponWhite = new ParkCouponWhiteList
        //            {
        //                MallID = mallID,
        //                RuleId = ruleArray[i],
        //            };
        //            await new ParkCouponWhiteListRepo().InsertAsync(parkCouponWhite);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, err = ex.Message });
        //    }

        //    return Json(new { success = true });
        //}

        //[HttpPost]
        //[CheckPermission(PermissionList.CMSUserAudit)]
        //public async Task<ActionResult> SaveParkCouponWhiteList1(string cardfielddata, string ids)
        //{
        //    bool success = false;
        //    string err = "错误，操作失败！";

        //    List<ParkCouponWhiteList> rechargeRulesList = JsonConvert.DeserializeObject<List<ParkCouponWhiteList>>(cardfielddata, settings);

        //    //var l = ids.Split(',').Where(x => rechargeRulesList.Exists(y => y.ID.ToString() == x));
        //    //var l1 = ids.Split(',').Where(x => !rechargeRulesList.Exists(y => y.ID.ToString() == x));
        //    //return null;
        //    if (rechargeRulesList != null)
        //    {
        //        if (!string.IsNullOrEmpty(ids))
        //        {
        //            var l = ids.Split(',').Where(x => !rechargeRulesList.Exists(y => y.ID == x)).ToList();
        //            foreach (var item in l)
        //            {
        //                await new ParkCouponWhiteListRepo().DeleteOneAsync(item);
        //            }
        //        }
        //        foreach (var item in rechargeRulesList)
        //        {
        //            if (!string.IsNullOrEmpty(item.ID))
        //            {
        //                var entity = await new ParkCouponWhiteListRepo().GetAsync(item.ID);
        //                entity.RuleIds = item.RuleIds;

        //                await new ParkCouponWhiteListRepo().UpdateOneAsync(x=>x.ID == item.ID,entity);
        //            }
        //            else
        //            {
        //                var rule = new ParkCouponWhiteList
        //                {
        //                    MallID = item.MallID,
        //                    RuleIds = item.RuleIds
        //                };
        //                await new ParkCouponWhiteListRepo().InsertAsync(rule);
        //            }
        //        }
        //    }

        //    return Json(new { success = true, err = err });
        //}

        //[CheckPermission(ParkPermission.MallParkEdit)]
        //public async Task<ActionResult> ChangeParkCouponWhiteStatus(string id,Mall.Enum.Status status)
        //{
        //    var flag = false;

        //    try
        //    {
        //        List<ParkBonusRules> list = new List<ParkBonusRules>();
        //        var park = await new ParkCouponWhiteListRepo().GetAsync(id);
        //        park.Status = status;
        //        await new ParkCouponWhiteListRepo().UpdateOneAsync(x => x.ID == park.ID, park);
        //        flag = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = flag, err = ex.Message });
        //    }

        //    return Json(new { success = flag });
        //}

    }
}