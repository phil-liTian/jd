using Aliyun.OSS;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Enum;
using Mc.Park.Enum.QualificationDiscount;
using Mc.Park.MP.Repository;
using Mc.Park.MP.Repository.QualificationDiscount;
using Mc.Park.MP.WebSite.Filter;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class DiscountCoreController : BaseController
    {
        private static MemberProSettingRepo memberProSettingRepo = RepositoryContainer.Resolve<MemberProSettingRepo>();

        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        private static DiscountSettingRepo discountSettingRepo = RepositoryContainer.Resolve<DiscountSettingRepo>();
        private static DiscountSettingDicRepo discountSettingDicRepo = RepositoryContainer.Resolve<DiscountSettingDicRepo>();
        private static DiscountRuleSettingRepo discountRuleSettingRepo = RepositoryContainer.Resolve<DiscountRuleSettingRepo>();
        private static DiscountMallRightsRepo discountMallRightsRepo = RepositoryContainer.Resolve<DiscountMallRightsRepo>();

        private static ParkDiscountSettingRepo parkDiscountSettingRepo = RepositoryContainer.Resolve<ParkDiscountSettingRepo>();
        private static MallRightsRepo mallRightsRepo = RepositoryContainer.Resolve<MallRightsRepo>();

        private static GreenCarSettingRepo greenCarSettingRepo = RepositoryContainer.Resolve<GreenCarSettingRepo>();

        private static BonusProSettingRepo bonusProSettingRepo = RepositoryContainer.Resolve<BonusProSettingRepo>();
        private static DZCommonRightSetRepo dZCommonRightSetRepo = RepositoryContainer.Resolve<DZCommonRightSetRepo>();
        private static XTDParkBonusSettingRepo dzParkBonusSettingRepo = RepositoryContainer.Resolve<XTDParkBonusSettingRepo>();
        private static CustomizedMemberRightSetRepo customizedMemberRightSetRepo = RepositoryContainer.Resolve<CustomizedMemberRightSetRepo>();

        private static TimeLimitBonusProSettingRepo timeLimitBonusProSettingRepo = RepositoryContainer.Resolve<TimeLimitBonusProSettingRepo>();
        private static LimitRightSetRepo limitRightSetRepo = RepositoryContainer.Resolve<LimitRightSetRepo>();

        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> Index()
        {
            ViewBag.mallID = Identity.MallID;
            Dictionary<string, List<SceneRecordRegistry>> dic = new Dictionary<string, List<SceneRecordRegistry>>();
            var list = await sceneRecordRegistryRepo.GetList(null, null);
            if (list?.Count > 0)
            {
                var tempList = list.OrderBy(x => x.BusiType).GroupBy(x => x.BusiType);
                tempList.ToList().ForEach(item =>
                {
                    dic.Add(item.Key.GetDesc(), item.ToList());
                });
            }
            ViewBag.dic = dic;
            return View();
        }

        #region 资格

        private class TempEntityQD
        {
            /// <summary>
            /// 名称
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// 对应ID
            /// </summary>
            public SceneType ID { get; set; }

            /// <summary>
            /// 对应ID
            /// </summary>
            public int IDValue { get; set; }
        }

        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<JsonResult> GetDiscountZG(long mallID, int busiType)
        {
            try
            {
                BusiType busiTypePass = (BusiType)busiType;
                Dictionary<string, List<QDSetting>> result = new Dictionary<string, List<QDSetting>>();
                Dictionary<string, List<QDSetting>> resultR = new Dictionary<string, List<QDSetting>>();
                List<QDSetting> reslutList = new List<QDSetting>();
                List<QDSetting> list = await qdSettingRepo.GetSortList(mallID, busiTypePass, null);
                var dic = await qdSettingDicRepo.GetAllList(busiTypePass);
                List<TempEntityQD> IDList = new List<TempEntityQD>();
                var sceneRecord = await sceneRecordRegistryRepo.GetListAsync(x => !x.IsDel);
                sceneRecord.OrderBy(x => x.BusiType).ThenBy(x => x.SceneType).ToList().ForEach(item =>
                {
                    if (item.BusiType == busiTypePass)
                    {
                        IDList.Add(new TempEntityQD()
                        {
                            ID = item.SceneType,
                            Name = item.SceneType.GetDesc(),
                            IDValue = item.SceneType.GetValue(),
                        });
                    }
                });

                foreach (var item in IDList)
                {
                    List<QDSetting> temp = new List<QDSetting>();
                    temp = list.Where(x => x.SceneType == item.ID).OrderByDescending(x => x.IsStandard).ThenByDescending(x => x.SortWeight).ToList();

                    reslutList = new List<QDSetting>();
                    foreach (var itemDic in dic.OrderByDescending(x => x.SortWeight))
                    {
                        var isIn = temp.Where(x => x.DiscountName == itemDic.DiscountName).FirstOrDefault();
                        if (isIn != null)
                        {
                            reslutList.Add(isIn);
                        }
                        else
                        {
                            QDSetting tempItem = new QDSetting();
                            tempItem.IsStandard = true;
                            tempItem.IsOpen = true;
                            tempItem.BusiType = (BusiType)busiType;
                            tempItem.MallID = mallID;
                            tempItem.SceneType = item.ID;
                            tempItem.DiscountName = itemDic.DiscountName;
                            tempItem.QueryUrl = itemDic.QueryUrl;
                            tempItem.DeductUrl = itemDic.DeductUrl;
                            tempItem.RollbackUrl = itemDic.RollbackUrl;
                            tempItem.OrderRecord = itemDic.OrderRecord;
                            tempItem.SortWeight = itemDic.SortWeight;
                            tempItem.BackUrl = string.IsNullOrWhiteSpace(itemDic.BackUrl) ? "" : itemDic.BackUrl.Replace("{mallid}", mallID.ToString());
                            reslutList.Add(tempItem);
                        }

                    }

                    if (temp.Count > 0)
                    {
                        var isNoStandard = temp.Where(x => x.IsStandard == false);
                        reslutList.AddRange(isNoStandard);
                    }

                    string key = $"{item.Name}&&&&{item.IDValue}";
                    if (!result.Keys.Contains(key))
                    {
                        result.Add(key, reslutList);
                    }
                    string key1 = $"{item.IDValue}";
                    if (!resultR.Keys.Contains(key1))
                    {
                        resultR.Add(key1, temp);
                    }

                }
                return Json(new
                {
                    success = true,
                    data = JsonConvert.SerializeObject(result)
                    ,
                    dataR = JsonConvert.SerializeObject(resultR)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

        }

        [CheckPermission(ParkPermission.DiscountManage)]
        [HttpPost]
        public async Task<JsonResult> SaveDiscountZG(int busiType, List<QDSetting> list)
        {
            try
            {
                BusiType busiTypePass = (BusiType)busiType;
                if (list != null && list.Count > 0)
                {
                    foreach (var model in list)
                    {
                        if (model.DiscountName == "delete")
                        {
                            await qdSettingRepo.DeleteOneAsync(model.ID);
                            continue;
                        }
                        #region 
                        if (!string.IsNullOrEmpty(model.ID))//编辑;
                        {
                            var entity = await qdSettingRepo.GetAsync(model.ID);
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
                                entity.BackUrl = model.BackUrl;
                            }
                            entity.UpdateID = Identity.CMSUser.ID;
                            entity.UpdateUserName = Identity.CMSUser.Name;

                            await qdSettingRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, entity);

                        }
                        else//新增
                        {
                            if (!model.IsStandard)
                            {
                                List<QDSetting> temp = await qdSettingRepo.GetSortList(model.MallID, busiTypePass, null);
                                temp = temp.Where(x => !x.IsStandard).OrderByDescending(x => x.SortWeight).ToList();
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

                            await qdSettingRepo.InsertAsync(model, writeConcern: WriteConcern.Acknowledged);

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


        #endregion

        private class TempEntity
        {
            /// <summary>
            /// 名称
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// 对应ID
            /// </summary>
            public string ID { get; set; }
        }

        [CheckPermission(ParkPermission.DiscountManage)]
        [MallPermission]
        public async Task<JsonResult> GetDiscount(long mallID, int busiType)
        {
            try
            {
                const string defaultID = "defaultID";
                Dictionary<string, List<DiscountSetting>> result = new Dictionary<string, List<DiscountSetting>>();
                Dictionary<string, List<DiscountSetting>> resultR = new Dictionary<string, List<DiscountSetting>>();
                Dictionary<string, DiscountRuleSetting> drs = new Dictionary<string, DiscountRuleSetting>();
                List<DiscountSetting> reslutList = new List<DiscountSetting>();
                List<DiscountSetting> list = await discountSettingRepo.GetSortList(mallID, busiType, "");
                var dic = await discountSettingDicRepo.GetAllList(busiType);
                List<TempEntity> IDList = new List<TempEntity>();
                if (busiType == 0)
                {
                    //如果拆库，需要通过api形式来获取
                    var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Enum.Status.Normal);
                    parkList.ForEach(item =>
                    {
                        IDList.Add(new TempEntity()
                        {
                            ID = item.ID.ToString(),
                            Name = item.ParkName
                        });
                    });
                }
                else if (busiType == 1)
                {
                    IDList.Add(new TempEntity()
                    {
                        ID = $"{defaultID}_{busiType}",
                        Name = "电商优惠"
                    });
                }
                else
                {
                    IDList.Add(new TempEntity()
                    {
                        ID = $"{defaultID}_{busiType}",
                        Name = $"优惠_{busiType}"
                    });
                }

                foreach (var item in IDList)
                {
                    var tempID = item.ID.Replace($"{defaultID}_{busiType}", "");
                    List<DiscountSetting> temp = new List<DiscountSetting>();
                    if (!string.IsNullOrWhiteSpace(tempID))
                    {
                        temp = list.Where(x => x.BusiID == item.ID.Replace($"{defaultID}_{busiType}", "")).OrderByDescending(x => x.IsStandard).ThenByDescending(x => x.SortWeight).ToList();
                    }
                    else
                    {
                        temp = list.OrderByDescending(x => x.IsStandard).ThenByDescending(x => x.SortWeight).ToList();
                    }

                    reslutList = new List<DiscountSetting>();
                    foreach (var itemDic in dic.OrderByDescending(x => x.SortWeight))
                    {
                        var isIn = temp.Where(x => x.DiscountName == itemDic.DiscountName).FirstOrDefault();
                        if (isIn != null)
                        {
                            reslutList.Add(isIn);
                        }
                        else
                        {
                            DiscountSetting tempItem = new DiscountSetting();
                            tempItem.IsStandard = true;
                            //默认老商场积分、会员权益关闭
                            tempItem.IsOpen = !((itemDic.OrderRecord == "4" && itemDic.DiscountName == "商场积分") || (itemDic.OrderRecord == "2" && itemDic.DiscountName == "会员权益"));
                            tempItem.MallID = mallID;
                            tempItem.BusiID = item.ID;
                            tempItem.DiscountName = itemDic.DiscountName;
                            tempItem.QueryUrl = itemDic.QueryUrl;
                            tempItem.DeductUrl = itemDic.DeductUrl;
                            tempItem.RollbackUrl = itemDic.RollbackUrl;
                            tempItem.OrderRecord = itemDic.OrderRecord;
                            tempItem.SortWeight = itemDic.SortWeight;
                            tempItem.BackUrl = string.IsNullOrWhiteSpace(itemDic.BackUrl) ? "" : itemDic.BackUrl.Replace("{mallid}", mallID.ToString());
                            tempItem.DiscountType = itemDic.DiscountType;
                            reslutList.Add(tempItem);
                        }

                    }

                    if (temp.Count > 0)
                    {
                        var isNoStandard = temp.Where(x => x.IsStandard == false);
                        reslutList.AddRange(isNoStandard);
                    }

                    string key = $"{item.Name}&&&&{item.ID}";
                    if (!result.Keys.Contains(key))
                    {
                        result.Add(key, reslutList);
                    }
                    string key1 = $"{item.ID}";
                    if (!resultR.Keys.Contains(key1))
                    {
                        resultR.Add(key1, temp);
                    }

                    var tempM = await discountRuleSettingRepo.GetModel(mallID, busiType, item.ID.Replace($"{defaultID}_{busiType}", ""));
                    string key2 = $"{item.ID}";
                    if (!drs.Keys.Contains(key2) && tempM != null)
                    {
                        drs.Add(key2, tempM);
                    }
                }
                return Json(new
                {
                    success = true,
                    data = JsonConvert.SerializeObject(result)
                    ,
                    dataR = JsonConvert.SerializeObject(resultR),
                    drs = JsonConvert.SerializeObject(drs)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

        }

        [CheckPermission(ParkPermission.DiscountManage)]
        [HttpPost]
        public async Task<JsonResult> SaveDiscount(int busiType, List<DiscountSetting> list, List<DiscountRuleSetting> listR)
        {
            try
            {
                if (list != null && list.Count > 0)
                {
                    var mallidList = list.Select(x => x.MallID).Distinct().ToList();
                    if (mallidList == null || mallidList?.Count != 1)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    else
                    {
                        var mallID = mallidList[0];
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID, Identity.CMSUser))
                        {
                            return Json(new
                            {
                                success = false,
                                err = CommonBLL.GetErrorMallIDRoleText()
                            });
                        }
                    }
                    foreach (var model in list)
                    {
                        if (model.DiscountName == "delete")
                        {
                            await discountSettingRepo.DeleteOneAsync(model.ID);
                            continue;
                        }
                        #region 
                        if (!string.IsNullOrEmpty(model.ID))//编辑;
                        {
                            var entity = await discountSettingRepo.GetAsync(model.ID);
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
                                entity.DiscountType = model.DiscountType;
                            }
                            else
                            {
                                entity.SortWeight = model.SortWeight;
                                entity.BackUrl = model.BackUrl;
                                entity.DiscountType = model.DiscountType;
                            }
                            entity.UpdateID = Identity.CMSUser.ID;
                            entity.UpdateUserName = Identity.CMSUser.Name;

                            await discountSettingRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, entity);

                            //兼容1.0
                            if (model.BusiType == 0)
                            {
                                long pid = long.Parse(model.BusiID);
                                var entityTemp = await parkDiscountSettingRepo.GetAsync(x => x.MallID == model.MallID && x.PID == pid && x.OrderRecord == model.OrderRecord);
                                if (entityTemp != null)
                                {
                                    if (!model.IsStandard)
                                    {
                                        entityTemp.QueryUrl = model.QueryUrl;
                                        entityTemp.DeductUrl = model.DeductUrl;
                                        entityTemp.RollbackUrl = model.RollbackUrl;
                                        entityTemp.OrderRecord = model.OrderRecord;
                                        entityTemp.DiscountName = model.DiscountName;
                                        entityTemp.SortWeight = model.SortWeight;
                                        entityTemp.BackUrl = model.BackUrl;
                                    }
                                    else
                                    {
                                        entityTemp.SortWeight = model.SortWeight;
                                        entityTemp.BackUrl = model.BackUrl;
                                    }
                                    await parkDiscountSettingRepo.FindOneAndUpdateAsync(x => x.MallID == model.MallID && x.PID == pid && x.OrderRecord == model.OrderRecord, entityTemp, writeConcern: WriteConcern.Acknowledged);
                                }
                                else
                                {
                                    ParkDiscountSetting itemP = new ParkDiscountSetting()
                                    {
                                        MallID = model.MallID,
                                        PID = !string.IsNullOrWhiteSpace(model.BusiID) ? long.Parse(model.BusiID) : 0,
                                        IsStandard = model.IsStandard,
                                        IsOpen = model.IsOpen,
                                        QueryUrl = model.QueryUrl,
                                        DeductUrl = model.DeductUrl,
                                        RollbackUrl = model.RollbackUrl,
                                        OrderRecord = model.OrderRecord,
                                        DiscountName = model.DiscountName,
                                        BackUrl = model.BackUrl,
                                        SortWeight = model.SortWeight,
                                        UpdateID = Identity.CMSUser.ID,
                                        UpdateUserName = Identity.CMSUser.Name
                                    };
                                    await parkDiscountSettingRepo.InsertAsync(itemP, writeConcern: WriteConcern.Acknowledged);
                                }
                            }
                        }
                        else//新增
                        {
                            ////验证停车场ID是否已经存在
                            //if (await parkRepo.IsExsitsParkID(model.MallID, model.ParkID))
                            //{
                            //    return Json(new { success = !flag, err = "该停车场ID已经存在，不能重复添加" });
                            //}
                            model.BusiID = string.IsNullOrWhiteSpace(model.BusiID) ? "" : model.BusiID;
                            if (!model.IsStandard)
                            {
                                List<DiscountSetting> temp = await discountSettingRepo.GetSortList(model.MallID, busiType, model.BusiID);
                                temp = temp.Where(x => !x.IsStandard).OrderByDescending(x => x.SortWeight).ToList();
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

                            await discountSettingRepo.InsertAsync(model, writeConcern: WriteConcern.Acknowledged);

                            //兼容1.0
                            if (model.BusiType == 0)
                            {
                                ParkDiscountSetting itemP = new ParkDiscountSetting()
                                {
                                    MallID = model.MallID,
                                    PID = !string.IsNullOrWhiteSpace(model.BusiID) ? long.Parse(model.BusiID) : 0,
                                    IsStandard = model.IsStandard,
                                    IsOpen = model.IsOpen,
                                    QueryUrl = model.QueryUrl,
                                    DeductUrl = model.DeductUrl,
                                    RollbackUrl = model.RollbackUrl,
                                    OrderRecord = model.OrderRecord,
                                    DiscountName = model.DiscountName,
                                    BackUrl = model.BackUrl,
                                    SortWeight = model.SortWeight,
                                    UpdateID = Identity.CMSUser.ID,
                                    UpdateUserName = Identity.CMSUser.Name
                                };
                                await parkDiscountSettingRepo.InsertAsync(itemP, writeConcern: WriteConcern.Acknowledged);
                            }
                        }
                        #endregion
                    }
                }

                if (listR != null && listR.Count > 0)
                {
                    var mallidList = listR.Select(x => x.MallID).Distinct().ToList();
                    if (mallidList == null || mallidList?.Count != 1)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    else
                    {
                        var mallID = mallidList[0];
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID, Identity.CMSUser))
                        {
                            return Json(new
                            {
                                success = false,
                                err = CommonBLL.GetErrorMallIDRoleText()
                            });
                        }
                    }
                    foreach (var model in listR)
                    {
                        #region 
                        model.BusiID = string.IsNullOrWhiteSpace(model.BusiID) ? "" : model.BusiID;
                        var tempM = await discountRuleSettingRepo.GetModel(model.MallID, model.BusiType, model.BusiID);
                        if (!string.IsNullOrEmpty(model.ID) || (tempM != null && !string.IsNullOrEmpty(tempM.ID)))//编辑;
                        {
                            var ID = !string.IsNullOrEmpty(model.ID) ? model.ID : tempM.ID;
                            var entity = await discountRuleSettingRepo.GetAsync(ID);
                            var oldEntity = entity.ToBsonDocument();
                            entity.BusiID = model.BusiID;

                            entity.BusiType = model.BusiType;
                            entity.MallID = model.MallID;
                            entity.MutexList = model.MutexList;
                            entity.UpperList = model.UpperList;
                            entity.UpdateID = Identity.CMSUser.ID;
                            entity.UpdateUserName = Identity.CMSUser.Name;
                            entity.UpdateTime = DateTime.Now;

                            await discountRuleSettingRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, entity);
                        }
                        else//新增
                        {
                            model.UpdateID = Identity.CMSUser.ID;
                            model.UpdateUserName = Identity.CMSUser.Name;
                            model.UpdateTime = DateTime.Now;

                            await discountRuleSettingRepo.InsertAsync(model, writeConcern: WriteConcern.Acknowledged);
                        }
                        #endregion
                    }
                }
                else
                {

                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> GetClone(string ID)
        {
            try
            {
                DiscountSetting result = new DiscountSetting();
                result = await discountSettingRepo.GetAsync(ID);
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

        [HttpPost]
        public async Task<JsonResult> DelMutex(string ID, DiscountRuleSetting resultRule)
        {
            try
            {
                DiscountRuleSetting result = new DiscountRuleSetting();
                result = await discountRuleSettingRepo.GetAsync(ID);
                if (result != null)
                {
                    result.MutexList = resultRule.MutexList;
                    result.UpperList = resultRule.UpperList;
                    result.UpdateID = Identity.CMSUser.ID;
                    result.UpdateUserName = Identity.CMSUser.Name;
                    result.UpdateTime = DateTime.Now;
                    await discountRuleSettingRepo.FindOneAndUpdateAsync(x => x.ID == ID, result);
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, err = "请刷新后重新删除！" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> RightsSet(int busiType = 0)
        {
            //var item = await discountMallRightsRepo.GetAsync(x => x.MallID == Identity.MallID && x.BusiType == busiType);
            //List<long> IDList = new List<long>();
            //if(0 == busiType)
            //{
            //    var parkList = await parkRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Mall.Enum.Status.Normal);
            //    if (parkList != null)
            //    {
            //        IDList = parkList.Select(x => x.ID).ToList();
            //    }
            //}
            //var discount = await discountSettingRepo.GetSortList(Identity.MallID, busiType);
            //ViewBag.busiType = busiType;
            //ViewBag.model = item;
            //ViewBag.list = discount;
            //ViewBag.IDList = IDList;
            ViewBag.MallID = Identity.MallID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> GetRithsSet(long MallID, int busiType = 0)
        {
            var item = await discountMallRightsRepo.GetAsync(x => x.MallID == MallID && x.BusiType == busiType);
            List<string> IDList = new List<string>();
            if (0 == busiType)
            {
                var parkList = await parkRepo.GetListAsync(x => x.MallID == MallID && x.Status == Enum.Status.Normal);
                if (parkList != null)
                {
                    IDList = parkList.Select(x => x.ID.ToString()).ToList();
                }
                var itemT = await mallRightsRepo.GetAsync(x => x.mallID == MallID);
                ViewBag.modelPark = itemT;
            }
            var discount = await discountSettingRepo.GetSortList(MallID, busiType);
            if (discount?.Count > 0)
            {
                if (0 == busiType)
                {
                    discount = discount.Where(x => IDList.Contains(x.BusiID) && x.IsOpen).ToList();
                }
                else
                {
                    discount = discount.Where(x => x.IsOpen).ToList();
                }
                var orderRecordList = discount.Select(x => x.OrderRecord).Distinct().ToList();
                if (item != null)
                {
                    List<DiscountMallRightsItem> Standard = new List<DiscountMallRightsItem>();
                    List<DiscountMallRightsItem> Nosec = new List<DiscountMallRightsItem>();
                    // 主动
                    if (item.Standard?.Count > 0)
                    {
                        item.Standard.ForEach(itemS =>
                        {
                            if (orderRecordList.Contains(itemS.OrderRecord))
                            {
                                Standard.Add(itemS);
                            }
                        });
                    }
                    item.Standard = Standard;

                    // 免密，暂时车场独有
                    if (item.Nosec?.Count > 0)
                    {
                        item.Nosec.ForEach(itemS =>
                        {
                            if (orderRecordList.Contains(itemS.OrderRecord))
                            {
                                Nosec.Add(itemS);
                            }
                        });
                    }
                    item.Nosec = Nosec;
                }
            }
            ViewBag.busiType = busiType;
            ViewBag.model = item;
            ViewBag.list = discount;
            ViewBag.IDList = IDList;

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> EVRightsSet(long ParkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await greenCarSettingRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = Identity.MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, ParkID);
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveEVRights(string formData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<GreenCarSetting>(formData);
                if (model.EVConfig.Exists(n => n.FreeTargetConfigs.Exists(m => m.MallAllowanceType == MallAllowanceType.Cash && m.FreeAmount <= 0)))
                {
                    return Json(new { success = false, err = "选择金额优惠时，停车费优惠必须大于0" });
                }
                if (model.EVConfig.Exists(n => n.FreeTargetConfigs.Exists(m => m.MallAllowanceType == MallAllowanceType.Time && m.FreeTime <= 0)))
                {
                    return Json(new { success = false, err = "选择时长优惠时，停车减免时长必须大于0" });
                }

                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }

                if (model.ID > 0)
                {
                    var oldModel = await greenCarSettingRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
                    if (oldModel == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await greenCarSettingRepo.UpdateAsync(model.ID, model);
                }
                else
                {
                    model.CreateTime = DateTime.Now;
                    await greenCarSettingRepo.InsertAsync(model);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 商场积分定制pro
        /// </summary>
        /// <param name="ParkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> BonusProRightsSet(long ParkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await bonusProSettingRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = Identity.MallID;
            ViewBag.ParkID = ParkID;
            List<GetDiscountSettingListModel> parkDiscountSetting = new List<GetDiscountSettingListModel>();
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, ParkID);
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> BonusProConfig(long mallID, string formData)
        {

            if (!string.IsNullOrEmpty(formData))
            {
                var model = JsonConvert.DeserializeObject<BonusProConfig>(formData);
                ViewBag.model = model;
            }
            // 获取会员等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallID });
            if (memberCardConfigList.Data != null)
                ViewBag.MemberCardConfigList = memberCardConfigList.Data;

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveBonusProRights(string formData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<BonusProSetting>(formData);
                if (model.BonusProConfigs != null)
                {
                    model.BonusProConfigs.ForEach(n => {
                        if (string.IsNullOrEmpty(n.ConfigID))
                        {
                            n.ConfigID = Guid.NewGuid().ToString().Replace("-", "");
                        }
                    });
                }
                if (model.ID > 0)
                {
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await bonusProSettingRepo.UpdateAsync(model.ID, model);
                }
                else
                {
                    model.CreateTime = DateTime.Now;
                    await bonusProSettingRepo.InsertAsync(model);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveRights(string formData)
        {
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.DiscountMallRights>(formData, settings);

                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }

                    #region 
                    if (model.ID > 0)//编辑;
                    {
                        var entity = await discountMallRightsRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
                        if (entity != null)
                        {
                            entity.BusiType = model.BusiType;
                            entity.IsRightsUsedOnlyByMember = model.IsRightsUsedOnlyByMember;
                            entity.DeduContent = model.DeduContent;
                            entity.Standard = model.Standard;
                            entity.Nosec = model.Nosec;
                            entity.UpdateTime = DateTime.Now;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.Updator = Identity.CMSUser.Name;
                            //await discountMallRightsRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, entity);
                            await discountMallRightsRepo.UpdateAsync(entity.ID, entity);

                            //兼容1.0
                            var entityTemp = await mallRightsRepo.GetAsync(x => x.mallID == entity.MallID);
                            List<MallRightsItem> StandardTemp = new List<MallRightsItem>();
                            model.Standard.ForEach(x => StandardTemp.Add(new MallRightsItem()
                            {
                                OrderRecord = x.OrderRecord,
                                isOpen = x.IsOpen
                            }));
                            List<MallRightsItem> NosecTemp = new List<MallRightsItem>();
                            model.Nosec.ForEach(x => NosecTemp.Add(new MallRightsItem()
                            {
                                OrderRecord = x.OrderRecord,
                                isOpen = x.IsOpen
                            }));
                            if (entityTemp != null)
                            {
                                entityTemp.Standard = StandardTemp;
                                entityTemp.Nosec = NosecTemp;
                                entityTemp.IsRightsUsedOnlyByMember = model.IsRightsUsedOnlyByMember;
                                entityTemp.DeduContent = model.DeduContent;
                                entityTemp.UpdateTime = DateTime.Now;
                                entityTemp.Updator = Identity.CMSUser.Name;
                                entityTemp.UpdatorID = Identity.CMSUser.ID;
                                await mallRightsRepo.FindOneAndUpdateAsync(x => x.mallID == entity.MallID, entityTemp, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                            }
                            else
                            {
                                MallRights entityTempAdd = new MallRights()
                                {
                                    mallID = entity.MallID,
                                    Standard = StandardTemp,
                                    Nosec = NosecTemp,
                                    IsRightsUsedOnlyByMember = model.IsRightsUsedOnlyByMember,
                                    DeduContent = model.DeduContent,
                                    UpdateTime = DateTime.Now,
                                    UpdatorID = Identity.CMSUser.ID,
                                    Updator = Identity.CMSUser.Name
                                };
                                await mallRightsRepo.InsertAsync(entityTempAdd, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                            }
                        }
                        else
                        {
                            return Json(new { success = false, err = "参数有误" });
                        }
                    }
                    else//新增
                    {
                        model.UpdateTime = DateTime.Now;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;
                        await discountMallRightsRepo.InsertAsync(model);
                        //兼容1.0
                        var entityTemp = await mallRightsRepo.GetAsync(x => x.mallID == model.MallID);
                        List<MallRightsItem> StandardTemp = new List<MallRightsItem>();
                        model.Standard.ForEach(x => StandardTemp.Add(new MallRightsItem()
                        {
                            OrderRecord = x.OrderRecord,
                            isOpen = x.IsOpen
                        }));
                        List<MallRightsItem> NosecTemp = new List<MallRightsItem>();
                        model.Nosec.ForEach(x => NosecTemp.Add(new MallRightsItem()
                        {
                            OrderRecord = x.OrderRecord,
                            isOpen = x.IsOpen
                        }));
                        if (entityTemp != null)
                        {
                            entityTemp.Standard = StandardTemp;
                            entityTemp.Nosec = NosecTemp;
                            entityTemp.IsRightsUsedOnlyByMember = model.IsRightsUsedOnlyByMember;
                            entityTemp.DeduContent = model.DeduContent;
                            entityTemp.UpdateTime = DateTime.Now;
                            entityTemp.UpdatorID = Identity.CMSUser.ID;
                            entityTemp.Updator = Identity.CMSUser.Name;
                            await mallRightsRepo.FindOneAndUpdateAsync(x => x.mallID == model.MallID, entityTemp, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
                        else
                        {
                            MallRights entityTempAdd = new MallRights()
                            {
                                mallID = model.MallID,
                                Standard = StandardTemp,
                                Nosec = NosecTemp,
                                IsRightsUsedOnlyByMember = model.IsRightsUsedOnlyByMember,
                                DeduContent = model.DeduContent,
                                UpdateTime = DateTime.Now,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name
                            };
                            await mallRightsRepo.InsertAsync(entityTempAdd, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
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

        #region 会员停车优惠Pro

        /// <summary>
        /// 会员停车优惠Pro
        /// </summary>
        /// <param name="ParkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> MemberProRightsSet(long ParkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await memberProSettingRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = Identity.MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, ParkID);
            ViewBag.MemberCardConfigList = await GetMemberCardInfo(Identity.MallID);

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> MemberProConfig(long mallID, string formData)
        {

            if (!string.IsNullOrEmpty(formData))
            {
                var model = JsonConvert.DeserializeObject<MemberProConfig>(formData);
                ViewBag.model = model;
            }
            // 获取会员等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallID });
            if (memberCardConfigList.Data != null)
                ViewBag.MemberCardConfigList = memberCardConfigList.Data;

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveMemberProRights(string formData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<MemberProSetting>(formData);
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (model.ID > 0)
                {
                    var oldModel = await memberProSettingRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
                    if (oldModel == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await memberProSettingRepo.UpdateAsync(model.ID, model);
                }
                else
                {
                    model.CreateTime = DateTime.Now;
                    await memberProSettingRepo.InsertAsync(model);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        #endregion

        #region 定制分类会员权益

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ParkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DZMemberConfig(long ParkID = 0)
        {
            if (ParkID != 0 && !await ParkController.IsExsitsPark(Identity.MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await dZCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = Identity.MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, ParkID);
            ViewBag.MemberCardConfigList = await GetMemberCardInfo(Identity.MallID);

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DZMemberConfigSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dZCommonRightSetRepo.GetAsync(model.ID);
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
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldEntity = entity.ToBsonDocument();
                    entity.MemberConfigSet = model.MemberConfigSet;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dZCommonRightSetRepo.UpdateAsync(x => x.ID == entity.ID, entity, oldEntity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dZCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 定制商场补贴

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ParkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DZMallallowancesConfig(long ParkID = 0)
        {
            if (ParkID != 0 && !await ParkController.IsExsitsPark(Identity.MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await dZCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = Identity.MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, ParkID);

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DZMallallowancesConfigSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dZCommonRightSetRepo.GetAsync(model.ID);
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
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    model.MallAllowanceSetO.MallAllowanceStart = model.MallAllowanceSetO.MallAllowanceStart.HasValue ? model.MallAllowanceSetO.MallAllowanceStart.Value.Date : DateTime.Now.Date;
                    model.MallAllowanceSetO.MallAllowanceEnd = model.MallAllowanceSetO.MallAllowanceEnd.HasValue ? model.MallAllowanceSetO.MallAllowanceEnd.Value.Date.AddSeconds(86399) : DateTime.Now.Date.AddSeconds(86399);
                    model.UpdateTime = DateTime.Now;
                    model.UpdateID = Identity.CMSUser.ID;
                    model.UpdateName = Identity.CMSUser.Name;
                    var oldEntity = entity.ToBsonDocument();
                    await dZCommonRightSetRepo.UpdateAsync(x => x.ID == entity.ID, model, oldEntity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dZCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 定制积分规则，类标准积分规则配置（武商集团）

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DzParkBonus(long mallID, long parkID)
        {
            var xTDParkBonusSetting = await dzParkBonusSettingRepo.GetAsync(n => n.MallID == mallID && n.ParkID == parkID);
            ViewBag.model = xTDParkBonusSetting;
            ViewBag.MallID = mallID;
            ViewBag.ParkID = parkID;
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DzParkBonusRulesEdit()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formData"></param>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> SaveDzParkBonusRules(string formData, long id, long mallID, long parkID)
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
                var config = await dzParkBonusSettingRepo.GetAsync(id);
                if (config == null)
                {
                    config = new XTDParkBonusSetting()
                    {
                        MallID = mallID,
                        ParkID = parkID,
                        CreateTime = DateTime.Now,
                        IsIntellegent = true,
                        BonusZeroLimit = true,
                        UpdatorID = Identity.CMSUser.ID,
                        Updator = Identity.CMSUser.Updator
                    };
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
                if (config.ID == 0)
                {
                    await dzParkBonusSettingRepo.InsertAsync(config);
                }
                else
                {
                    await dzParkBonusSettingRepo.UpdateAsync(config.ID, config, true);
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
            return Json(new { success = true });
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<JsonResult> GetTimeTypeList(long id)
        {
            List<int> list = new List<int>();
            var config = await dzParkBonusSettingRepo.GetAsync(id);
            if (config != null && config.ParkBonusRulesList != null && config.ParkBonusRulesList.Count > 0)
            {
                config.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList().ForEach(y => list.Add((int)y.BonusConvertTimeType));
            }
            return Json(list);
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoEditDzParkBonus(string formData)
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
                    var config = await dzParkBonusSettingRepo.GetAsync(model.ID);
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
                    config.UpdateTime = DateTime.Now;
                    config.UpdatorID = Identity.CMSUser.ID;
                    config.Updator = Identity.CMSUser.Name;
                    await dzParkBonusSettingRepo.UpdateAsync(model.ID, config);
                }
                else
                {
                    model.CreateTime = DateTime.Now;
                    await dzParkBonusSettingRepo.InsertAsync(model);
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
        public async Task<ActionResult> ChangeDzBonusRulesStatus(long id, long bonusRulesId, Status status)
        {
            var flag = false;
            try
            {
                List<ParkBonusRules> list = new List<ParkBonusRules>();
                var config = await dzParkBonusSettingRepo.GetAsync(id);
                if (config == null)
                {
                    return Json(new
                    {
                        success = false,
                        err = "参数异常"
                    });
                }
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(config.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (config != null)
                {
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
                    await dzParkBonusSettingRepo.UpdateOneAsync(n => n.ID == config.ID, config);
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
        public async Task<ActionResult> DzParkBonusRulesView(string jsFunc, long id, int pageIndex = 1, int pageSize = 5)
        {
            var config = await dzParkBonusSettingRepo.GetAsync(id);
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

        #endregion

        #region 定制会员停车优惠Pro,添加车牌定制限制

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> MemberProRightsSetWithPlateNo(long ParkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await customizedMemberRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = Identity.MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, ParkID);
            ViewBag.MemberCardConfigList = await GetMemberCardInfo(Identity.MallID);

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> DoEditMemberProRightsSetWithPlateNo(string formData)
        {
            string err = "错误，操作失败！";

            CustomizedMemberRightSet dzMemberRight = JsonConvert.DeserializeObject<CustomizedMemberRightSet>(formData, settings);
            if (dzMemberRight != null)
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(dzMemberRight.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (!string.IsNullOrWhiteSpace(dzMemberRight.ID))
                {
                    var dzMemberRightModel = await customizedMemberRightSetRepo.GetAsync(x => x.ID == dzMemberRight.ID);
                    if (dzMemberRightModel == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (dzMemberRightModel.MallID != dzMemberRight.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldEntity = dzMemberRightModel.ToBsonDocument();
                    dzMemberRight.UpdateID = Identity.CMSUser.ID;
                    dzMemberRight.UpdateTime = DateTime.Now;
                    await customizedMemberRightSetRepo.UpdateAsync(x => x.ID == dzMemberRight.ID, dzMemberRight, oldEntity);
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

        #region 定制积分Pro，小时限制使用

        /// <summary>
        /// 定制积分Pro
        /// </summary>
        /// <param name="ParkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> TimeLimitBonusProRightsSet(long ParkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await timeLimitBonusProSettingRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = Identity.MallID;
            ViewBag.ParkID = ParkID;
            List<GetDiscountSettingListModel> parkDiscountSetting = new List<GetDiscountSettingListModel>();
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, ParkID);
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> TimeLimitBonusProConfig(long mallID, string formData)
        {

            if (!string.IsNullOrEmpty(formData))
            {
                var model = JsonConvert.DeserializeObject<TimeLimitBonusProConfig>(formData);
                ViewBag.model = model;
            }
            // 获取会员等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallID });
            if (memberCardConfigList.Data != null)
                ViewBag.MemberCardConfigList = memberCardConfigList.Data;

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveTimeLimitBonusProRights(string formData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<TimeLimitBonusProSetting>(formData);
                if (model.BonusProConfigs != null)
                {
                    model.BonusProConfigs.ForEach(n => {
                        if (string.IsNullOrEmpty(n.ConfigID))
                        {
                            n.ConfigID = Guid.NewGuid().ToString().Replace("-", "");
                        }
                    });
                }
                if (model == null)
                {
                    return Json(new
                    {
                        success = false,
                        err = "参数异常"
                    });
                }
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (model.ID > 0)
                {
                    var entity = await timeLimitBonusProSettingRepo.GetAsync(x => x.MallID == model.MallID && x.ID == model.ID);
                    if (entity == null)
                    {
                        return Json(new { success = false, err = "指定商场" });
                    }
                    var oldEntity = entity.ToBsonDocument();
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await timeLimitBonusProSettingRepo.UpdateAsync(model.ID, model, oldEntity);
                }
                else
                {
                    model.CreateTime = DateTime.Now;
                    await timeLimitBonusProSettingRepo.InsertOneAsync(model);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        #endregion

        #region 定制积分Pro，上海新天地  XTD

        /// <summary>
        /// 定制积分Pro
        /// </summary>
        /// <param name="ParkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XTDParkBonusPro(long mallID, long parkID)
        {
            if (!await ParkController.IsExsitsPark(mallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await timeLimitBonusProSettingRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
            ViewBag.model = item;
            ViewBag.MallID = mallID;
            ViewBag.ParkID = parkID;
            List<GetDiscountSettingListModel> parkDiscountSetting = new List<GetDiscountSettingListModel>();
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(mallID, parkID);
            ViewBag.MemberCardConfigList = await GetMemberCardInfo(mallID);
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XTDBonusProConfig(long mallID, string formData)
        {

            if (!string.IsNullOrEmpty(formData))
            {
                var model = JsonConvert.DeserializeObject<TimeLimitBonusProConfig>(formData);
                ViewBag.model = model;
            }
            // 获取会员等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallID });
            if (memberCardConfigList.Data != null)
                ViewBag.MemberCardConfigList = memberCardConfigList.Data;

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoEditXTDParkBonus(string formData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<TimeLimitBonusProSetting>(formData);
                if (model.BonusProConfigs != null)
                {
                    model.BonusProConfigs.ForEach(n => {
                        if (string.IsNullOrEmpty(n.ConfigID))
                        {
                            n.ConfigID = Guid.NewGuid().ToString().Replace("-", "");
                        }
                    });
                }
                if (model.ID > 0)
                {
                    var entity = await timeLimitBonusProSettingRepo.GetAsync(x => x.MallID == model.MallID && x.ID == model.ID);
                    if (entity == null)
                    {
                        return Json(new { success = false, err = "指定商场" });
                    }
                    var oldEntity = entity.ToBsonDocument();
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    // 限制条件不进行需要修改
                    #region 限制条件

                    model.IsLimitRight = entity.IsLimitRight;
                    model.IsLimitByCardRight = entity.IsLimitByCardRight;
                    model.LimitUserRightsNum = entity.LimitUserRightsNum;
                    model.XTDParkBonusCardRuleSetList = entity.XTDParkBonusCardRuleSetList;
                    model.IsLimitPlateNoRight = entity.IsLimitPlateNoRight;
                    model.IsUsedPlateNoDailyLimit = entity.IsUsedPlateNoDailyLimit;
                    model.UsedPlateNoDailyLimit = entity.UsedPlateNoDailyLimit;
                    model.IsLimitPlateNoDailyLimit = entity.IsLimitPlateNoDailyLimit;
                    model.LimitPlateNoDailyLimit = entity.LimitPlateNoDailyLimit;
                    model.LimitPlateNoMonthLimit = entity.LimitPlateNoMonthLimit;

                    #endregion
                    await timeLimitBonusProSettingRepo.UpdateAsync(model.ID, model, oldEntity);
                }
                else
                {
                    model.CreateTime = DateTime.Now;
                    await timeLimitBonusProSettingRepo.InsertOneAsync(model);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoEditXTDParkBonusLimit(string formData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<TimeLimitBonusProSetting>(formData);
                if (model.ID > 0)
                {
                    var entity = await timeLimitBonusProSettingRepo.GetAsync(x => x.MallID == model.MallID && x.ID == model.ID);
                    if (entity == null)
                    {
                        return Json(new { success = false, err = "指定商场" });
                    }
                    var oldEntity = entity.ToBsonDocument();
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    // 限制条件进行需要修改
                    #region 限制条件其他不变

                    model.IsIntellegent = entity.IsIntellegent;
                    model.BonusZeroLimit = entity.BonusZeroLimit;
                    model.BonusProConfigs = entity.BonusProConfigs;
                    model.Status = entity.Status;

                    #endregion
                    await timeLimitBonusProSettingRepo.UpdateAsync(model.ID, model, oldEntity);
                }
                else
                {
                    return Json(new { success = false, err = "请刷新页面后重试！" });
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        #endregion

        #region 绑车使用权益按钮控制

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ParkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> BindRightsConfig(long mallID, long ParkID = 0)
        {
            var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.ID == ParkID);
            if (park == null)
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.park = park;
            ViewBag.MallID = mallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(mallID, ParkID);

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> BindRightsConfigSave(string formData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<Entity.Park>(formData);

                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }

                if (model.ID > 0)
                {
                    var park = await parkRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
                    if (park == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldPark = park.ToBsonDocument();
                    park.IsMemberRightsBindNeed = model.IsMemberRightsBindNeed;
                    park.MemberRightsBindNeedDesc = model.IsMemberRightsBindNeed ? model.MemberRightsBindNeedDesc : "";
                    park.IsCouponBindNeed = model.IsCouponBindNeed;
                    park.CouponBindNeedDesc = model.IsCouponBindNeed ? model.CouponBindNeedDesc : "";
                    park.IsBonusBindNeed = model.IsBonusBindNeed;
                    park.BonusBindNeedDesc = model.IsBonusBindNeed ? model.BonusBindNeedDesc : "";
                    park.IsBonusProBindNeed = model.IsBonusProBindNeed;
                    park.BonusProBindNeedDesc = model.IsBonusProBindNeed ? model.BonusProBindNeedDesc : "";
                    park.UpdateTime = DateTime.Now;
                    park.UpdatorID = Identity.CMSUser.ID;
                    park.Updator = Identity.CMSUser.Name;
                    // 只保存几个按钮，从数据库读取数据，然后赋值按钮值进行操作
                    await parkRepo.UpdateAsync(park.ID, park, oldPark);
                }
                else
                {
                    return Json(new { success = false, err = "车场不存在" });
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        #endregion

        #region 定制车牌限制

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> LimitRightSetIndex(long mallID, long ParkID)
        {
            if (!await ParkController.IsExsitsPark(mallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await limitRightSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = mallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(mallID, ParkID);

            return View();
        }

        [HttpPost]
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DoEditLimitRightSet(string formData)
        {
            string err = "错误，操作失败！";

            var right = JsonConvert.DeserializeObject<LimitRightSet>(formData, settings);
            if (right != null)
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(right.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (!string.IsNullOrWhiteSpace(right.ID))
                {
                    var rightModel = await limitRightSetRepo.GetAsync(x => x.ID == right.ID);
                    if (rightModel == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (rightModel.MallID != right.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldEntity = rightModel.ToBsonDocument();
                    right.UpdateID = Identity.CMSUser.ID;
                    right.UpdateTime = DateTime.Now;
                    await limitRightSetRepo.UpdateAsync(x => x.ID == right.ID, right, oldEntity);
                }
                else
                {
                    right.CreateID = Identity.CMSUser.ID;
                    await limitRightSetRepo.InsertAsync(right);
                }
            }
            else
            {
                err = "参数有误";
            }

            return Json(new { success = true, err = err });
        }

        #endregion


        #region 车牌限制,券和积分pro

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> PlateNoOrderSetIndex(long mallID, long ParkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await timeLimitBonusProSettingRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = Identity.MallID;
            ViewBag.ParkID = ParkID;
            List<GetDiscountSettingListModel> parkDiscountSetting = new List<GetDiscountSettingListModel>();
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, ParkID);
            return View();
        }


        [HttpPost]
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DoEditPlateNoOrder(string formData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<TimeLimitBonusProSetting>(formData);
                if (model == null)
                {
                    return Json(new
                    {
                        success = false,
                        err = "参数异常"
                    });
                }
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (model.ID > 0)
                {
                    var entity = await timeLimitBonusProSettingRepo.GetAsync(x => x.MallID == model.MallID && x.ID == model.ID);
                    if (entity == null)
                    {
                        return Json(new { success = false, err = "指定商场" });
                    }
                    var oldEntity = entity.ToBsonDocument();
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.Status = Status.Normal;
                    await timeLimitBonusProSettingRepo.UpdateAsync(model.ID, model, oldEntity);
                }
                else
                {
                    model.CreateTime = DateTime.Now;
                    model.Status = Status.Normal;
                    await timeLimitBonusProSettingRepo.InsertOneAsync(model);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        #endregion

        #region 优惠规则辅助

        #region  指定名称优惠规则修改

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DiscountCoreEdit(string test = "", string disCountName = "", string BusiID = "", int BusiType = 0)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            DiscountSetting model = new DiscountSetting();
            if (!string.IsNullOrWhiteSpace(disCountName))
            {
                model = await discountSettingRepo.GetAsync(x => x.DiscountName == disCountName && x.MallID == Identity.MallID && x.BusiID == BusiID && x.BusiType == BusiType);
            }
            ViewBag.model = model;
            ViewBag.BusiID = BusiID;
            ViewBag.BusiType = BusiType;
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
                    var model = JsonConvert.DeserializeObject<Entity.DiscountSetting>(formData, settings);
                    #region
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑
                    {
                        var entity = await discountSettingRepo.GetAsync(model.ID);
                        await discountSettingRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, x => x.Set(m => m.DiscountName, model.DiscountName)
                        .Set(m => m.OrderRecord, model.OrderRecord).Set(m => m.QueryUrl, model.QueryUrl).Set(m => m.DeductUrl, model.DeductUrl)
                        .Set(m => m.RollbackUrl, model.RollbackUrl).Set(m => m.BackUrl, model.BackUrl).Set(m => m.SortWeight, model.SortWeight)
                        .Set(m => m.DiscountType, model.DiscountType)
                        );
                    }
                    else//新增
                    {
                        var entity = await discountSettingRepo.GetAsync(x => x.MallID == model.MallID && x.BusiID == model.BusiID && x.BusiType == model.BusiType && x.DiscountName == model.DiscountName);
                        if (entity != null)
                        {
                            return Json(new { success = !flag, err = "已经存在，不能重复添加" });
                        }
                        model.CreateTime = DateTime.Now;
                        await discountSettingRepo.InsertAsync(model);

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
                    var model = JsonConvert.DeserializeObject<Entity.DiscountSetting>(formData, settings);
                    #region
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑
                    {
                        await discountSettingRepo.DeleteOneAsync(model.ID, writeConcern: WriteConcern.Acknowledged);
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

        #region 字典表

        /// <summary>
        /// 根据指定的“优惠规则名称”添加修改字典表的标准规则
        /// </summary>
        /// <param name="test"></param>
        /// <param name="disCountName"></param>
        /// <returns></returns>
        public async Task<ActionResult> DiscountEdit(string test = "", string disCountName = "", int busiType = 0)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            DiscountSettingDic model = new DiscountSettingDic();
            if (!string.IsNullOrWhiteSpace(disCountName))
            {
                model = await discountSettingDicRepo.GetAsync(x => x.DiscountName == disCountName && x.BusiType == busiType);
            }
            ViewBag.model = model;
            ViewBag.BusiType = busiType;
            return View();
        }

        /// <summary>
        /// 优惠规则标准版添加
        /// </summary>
        /// <param name="formData">有值的时候才操作</param>
        /// <param name="isFresh">决定是否要进行车场的优惠规则刷数据</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> DoDiscountEdit(string formData, bool isFresh = false)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.DiscountSettingDic>(formData, settings);
                    #region
                    if (model.ID > 0)//编辑
                    {
                        var entity = await discountSettingDicRepo.GetAsync(model.ID);
                        await discountSettingDicRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, x => x.Set(m => m.DiscountName, model.DiscountName)
                        .Set(m => m.OrderRecord, model.OrderRecord).Set(m => m.QueryUrl, model.QueryUrl).Set(m => m.DeductUrl, model.DeductUrl)
                        .Set(m => m.RollbackUrl, model.RollbackUrl).Set(m => m.SortWeight, model.SortWeight)
                        .Set(m => m.DefaultCheck, model.DefaultCheck).Set(m => m.BusiType, model.BusiType)
                        .Set(m => m.BackUrl, model.BackUrl).Set(m => m.DiscountType, model.DiscountType)
                        );
                    }
                    else//新增
                    {
                        var entity = await discountSettingDicRepo.GetAsync(x => x.DiscountName == model.DiscountName && x.BusiType == model.BusiType);
                        if (entity != null)
                        {
                            return Json(new { success = !flag, err = "已经存在，不能重复添加" });
                        }
                        model.CreateTime = DateTime.Now;
                        await discountSettingDicRepo.InsertAsync(model);

                    }

                    if (isFresh)
                    {
                        var parkList = await parkRepo.GetListAsync(x => x.Status == Enum.Status.Normal);
                        foreach (var item in parkList)
                        {

                            var old = await discountSettingRepo.GetList(model.DiscountName, null, 0, item.ID.ToString());
                            if (old != null && old.Count > 0)
                            {
                                await discountSettingDicRepo.UpdateOneAsync(x => x.DiscountName == model.DiscountName
                                , x => x.Set(f => f.QueryUrl, model.QueryUrl)
                                .Set(f => f.DeductUrl, model.DeductUrl)
                                .Set(f => f.RollbackUrl, model.RollbackUrl)
                                , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                            }
                            else
                            {
                                DiscountSetting entity = new DiscountSetting();
                                entity.MallID = item.MallID;
                                entity.BusiID = item.ID.ToString();
                                entity.BusiType = 0;
                                entity.IsOpen = true;
                                entity.IsStandard = true;
                                entity.SortWeight = model.SortWeight;
                                entity.QueryUrl = model.QueryUrl;
                                entity.DeductUrl = model.DeductUrl;
                                entity.RollbackUrl = model.RollbackUrl;
                                entity.OrderRecord = model.OrderRecord;
                                entity.DiscountName = model.DiscountName;
                                entity.DiscountType = model.DiscountType;
                                entity.UpdateID = Identity.CMSUser.ID;
                                entity.UpdateUserName = Identity.CMSUser.Name;
                                await discountSettingRepo.InsertAsync(entity);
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



        private static List<DiscountSettingDic> DiscountSettingDicDefault = new List<DiscountSettingDic>()
        {
            new DiscountSettingDic()
            {
               DiscountName = "商场补贴",
               QueryUrl="StandardQuery/MallAllowance",
               DeductUrl="StandardDeduction/MallAllowance",
               RollbackUrl="StandardRollback/MallAllowance",
               OrderRecord ="1",
               SortWeight =400.0,
               DefaultCheck = true
            },
             new DiscountSettingDic()
            {
               DiscountName = "会员权益",
               QueryUrl="StandardQuery/MemberRights",
               DeductUrl="StandardDeduction/MemberRights",
               RollbackUrl="StandardRollback/MemberRights",
               OrderRecord ="2",
               SortWeight =300.0,
                DefaultCheck = true
            },
              new DiscountSettingDic()
            {
               DiscountName = "商场停车券",
               QueryUrl="StandardQuery/ParkCoupon",
               DeductUrl="StandardDeduction/ParkCoupon",
               RollbackUrl="StandardRollback/ParkCoupon",
               OrderRecord ="3",
               SortWeight =200.0,
                DefaultCheck = false
            },
               new DiscountSettingDic()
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
        [HttpGet]
        public async Task<string> DiscountSettingsDictAdd(int busiType = 0, string urlPrefix = "https://localhost:8377/")
        {
            string result = string.Empty;
            try
            {
                #region 默认优惠
                {
                    string url = urlPrefix;
                    foreach (var item in DiscountSettingDicDefault)
                    {
                        var old = await discountSettingDicRepo.GetList(item.DiscountName);
                        if (old != null && old.Count > 0)
                        {
                            await discountSettingDicRepo.UpdateOneAsync(x => x.DiscountName == item.DiscountName
                            , x => x.Set(f => f.QueryUrl, (!string.IsNullOrWhiteSpace(item.QueryUrl) ? (urlPrefix + item.QueryUrl) : ""))
                            .Set(f => f.DeductUrl, (!string.IsNullOrWhiteSpace(item.DeductUrl) ? (urlPrefix + item.DeductUrl) : ""))
                            .Set(f => f.RollbackUrl, (!string.IsNullOrWhiteSpace(item.RollbackUrl) ? (urlPrefix + item.RollbackUrl) : ""))
                            , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
                        else
                        {
                            await discountSettingDicRepo.InsertAsync(new Entity.DiscountSettingDic()
                            {
                                DiscountName = item.DiscountName,
                                QueryUrl = (!string.IsNullOrWhiteSpace(item.QueryUrl) ? (urlPrefix + item.QueryUrl) : ""),
                                DeductUrl = (!string.IsNullOrWhiteSpace(item.DeductUrl) ? (urlPrefix + item.DeductUrl) : ""),
                                RollbackUrl = (!string.IsNullOrWhiteSpace(item.RollbackUrl) ? (urlPrefix + item.RollbackUrl) : ""),
                                OrderRecord = item.OrderRecord,
                                SortWeight = item.SortWeight,
                                DefaultCheck = item.DefaultCheck,
                                BusiType = busiType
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
                    var parkDiscountSettingDicList = await discountSettingDicRepo.GetListAsync();
                    foreach (var park in parkList)
                    {
                        foreach (var item in parkDiscountSettingDicList)
                        {
                            var old = await discountSettingRepo.GetList(item.DiscountName, null, 0, park.ID.ToString());
                            if (old != null && old.Count > 0)
                            {
                                await discountSettingRepo.UpdateOneAsync(x => x.DiscountName == item.DiscountName
                                , x => x.Set(f => f.MallID, park.MallID)
                                .Set(f => f.QueryUrl, item.QueryUrl)
                                .Set(f => f.DeductUrl, item.DeductUrl)
                                .Set(f => f.RollbackUrl, item.RollbackUrl)
                                , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                            }
                            else
                            {
                                await discountSettingRepo.InsertAsync(new Entity.DiscountSetting()
                                {
                                    MallID = park.MallID,
                                    DiscountName = item.DiscountName,
                                    QueryUrl = item.QueryUrl,
                                    DeductUrl = item.DeductUrl,
                                    RollbackUrl = item.RollbackUrl,
                                    OrderRecord = item.OrderRecord,
                                    IsOpen = true,
                                    IsStandard = true,
                                    BusiID = park.ID.ToString(),
                                    SortWeight = item.SortWeight,
                                    BusiType = 0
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

        #endregion


        #endregion


        #region 资格配置

        private static BaseConfigInfoDraftRepo baseConfigInfoDraftRepo = RepositoryContainer.Resolve<BaseConfigInfoDraftRepo>();
        private static BaseConfigInfoRepo baseConfigInfoRepo = RepositoryContainer.Resolve<BaseConfigInfoRepo>();

        private class TempQualificationBaseInfo
        {
            public string BackUrl { get; set; }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="busiType"></param>
        /// <param name="sceneID"></param>
        /// <returns></returns>
        [HttpPost]
        [CustomConfig]
        public async Task<JsonResult> GetQualificationBaseInfo(long mallID, int busiType, int sceneID)
        {
            QDSetting tempEntity = null;
            try
            {
                var BusitTypeEnum = (BusiType)busiType;
                var SceneTypeEnum = (SceneType)sceneID;
                List<QDSetting> list = await qdSettingRepo.GetSortList(mallID, BusitTypeEnum, SceneTypeEnum);
                if (list?.Count > 0)
                {
                    var first = list.FirstOrDefault(x => !x.IsStandard && x.IsOpen);
                    if (first != null)
                    {
                        tempEntity = new QDSetting()
                        {
                            IsStandard = true
                        };
                        tempEntity.ID = first.ID;
                        tempEntity.IsStandard = false;
                        tempEntity.BackUrl = first.BackUrl;
                    }
                }

            }
            catch (Exception)
            {

            }
            return Json(new { m = 1, e = "成功", d = tempEntity });
        }


        private class TempEntityTitle
        {
            /// <summary>
            /// 业务名称
            /// </summary>
            public string BusiTypeName { get; set; }

            /// <summary>
            /// 业务场景
            /// </summary>
            public string SceneName { get; set; }
        }

        /// <summary>
        /// 获取业务名称-业务场景
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CustomConfig]
        public async Task<JsonResult> GetQualificationTitle(int busiType, int sceneID)
        {
            TempEntityTitle tempEntityTitle = new TempEntityTitle()
            {
                BusiTypeName = "暂无结果，请联系配置",
                SceneName = "暂无结果，请联系配置"
            };

            try
            {
                var BusitTypeEnum = (BusiType)busiType;
                tempEntityTitle.BusiTypeName = BusitTypeEnum.GetDesc();
                var result = await sceneRecordRegistryRepo.GetList(busiType);
                if (result?.Count > 0)
                {
                    var SceneTypeEnum = (SceneType)sceneID;
                    var model = result.FirstOrDefault(x => x.SceneType == SceneTypeEnum && !x.IsDel);
                    if (model != null)
                    {
                        tempEntityTitle.SceneName = SceneTypeEnum.GetDesc();
                    }
                }
            }
            catch (Exception)
            {

            }
            return Json(new { m = 1, e = "成功", d = tempEntityTitle });
        }

        /// <summary>
        /// 编辑草稿
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CustomConfig]
        public async Task<JsonResult> SaveQualification(BaseConfigInfoDraft baseConfigInfo)
        {
            if (string.IsNullOrWhiteSpace(baseConfigInfo.ID))
            {
                //检查一下业务和业务场景ID baseConfigInfo.BusiType baseConfigInfo.SceneID  
                if (baseConfigInfo.SceneID == SceneType.NULL)
                {
                    return Json(new { m = -1, e = "新增失败", d = new { ID = baseConfigInfo.ID } });
                }
                // 获取最新的草稿进行编辑
                if (!string.IsNullOrWhiteSpace(baseConfigInfo.BusinessID))
                {
                    var model = await baseConfigInfoDraftRepo.GetAsync(x => x.BusinessID == baseConfigInfo.BusinessID
                && x.SceneID == baseConfigInfo.SceneID && x.BusiType == baseConfigInfo.BusiType, sortExp: x => x.ID, sortType: SortType.Descending);
                    if (model != null)
                    {
                        if (baseConfigInfo.SceneID == SceneType.NULL)
                        {
                            baseConfigInfo.SceneID = model.SceneID;
                        }
                        baseConfigInfo.IsDel = model.IsDel;
                        baseConfigInfo.UpdateTime = DateTime.Now;
                        baseConfigInfo.Updator = Identity.CMSUser.Name;
                        baseConfigInfo.UpdatorID = Identity.CMSUser.ID;
                        await baseConfigInfoDraftRepo.UpdateOneAsync(x => x.ID == model.ID, baseConfigInfo);

                        return Json(new { m = 1, e = "成功", d = new { ID = model.ID } });
                        //return Json(new { m = -1, e = "新增失败，已存在", d = new { ID = model.ID } });
                    }
                }
                if (baseConfigInfo.AdvancedTerms?.Count > 0)
                {
                    baseConfigInfo.AdvancedTerms.ForEach(item =>
                    {
                        item.TermList = item.TermList ?? new List<long>();
                        item.TermNameList = item.TermNameList ?? new List<string>();
                    });
                }
                baseConfigInfo.IsDel = false;
                baseConfigInfo.CreateTime = DateTime.Now;
                baseConfigInfo.UpdateTime = DateTime.Now;
                baseConfigInfo.Updator = Identity.CMSUser.Name;
                baseConfigInfo.UpdatorID = Identity.CMSUser.ID;
                await baseConfigInfoDraftRepo.InsertAsync(baseConfigInfo);
            }
            else
            {
                var model = await baseConfigInfoDraftRepo.GetAsync(x => x.ID == baseConfigInfo.ID);
                if (model != null && model.BusinessID == baseConfigInfo.BusinessID)
                {
                    if (baseConfigInfo.SceneID == SceneType.NULL)
                    {
                        baseConfigInfo.SceneID = model.SceneID;
                    }
                    baseConfigInfo.IsDel = model.IsDel;
                    baseConfigInfo.UpdateTime = DateTime.Now;
                    baseConfigInfo.Updator = Identity.CMSUser.Name;
                    baseConfigInfo.UpdatorID = Identity.CMSUser.ID;
                    await baseConfigInfoDraftRepo.UpdateOneAsync(x => x.ID == baseConfigInfo.ID, baseConfigInfo);
                }
                else
                {
                    return Json(new { m = -1, e = "更新失败", d = new { ID = baseConfigInfo.ID } });
                }
            }
            return Json(new { m = 1, e = "成功", d = new { ID = baseConfigInfo.ID } });
        }

        /// <summary>
        /// 获取草稿
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="BusinessID"></param>
        /// <returns></returns>
        [HttpPost]
        [CustomConfig]
        public async Task<JsonResult> GetQualification(long MallID, string BusinessID, string ID, int SceneID = 0, int BusiType = 0)
        {
            BaseConfigInfoDraft model = null;
            if (!string.IsNullOrWhiteSpace(ID))
            {
                model = await baseConfigInfoDraftRepo.GetAsync(x => x.ID == ID);
                if (model != null)
                {
                    if (model.AdvancedTerms?.Count > 0)
                    {
                        var modelExist = model.AdvancedTerms.Where(x => x.Type == AdvancedType.UserTag).FirstOrDefault();
                        if (modelExist == null)
                        {
                            for (int i = 0; i < model.AdvancedTerms.Count; i++)
                            {
                                var itemC = model.AdvancedTerms[i];
                                if (itemC.Type == AdvancedType.PaidMember)
                                {
                                    AdvancedTerm item = new AdvancedTerm()
                                    {
                                        Type = AdvancedType.UserTag,
                                        Enabled = false,
                                        TermList = new List<long>(),
                                        TermNameList = new List<string>(),
                                        MedalCheckType = 0
                                    };
                                    model.AdvancedTerms.Insert(i + 1, item);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                BaseConfigInfo model_base = null;
                StringBuilder msg = new StringBuilder();
                msg.Append("成功:");
                if (SceneID > 0 && BusiType > 0)
                {
                    model_base = await baseConfigInfoRepo.GetAsync(x => x.MallID == MallID && x.BusinessID == BusinessID
                    && x.SceneID == (SceneType)SceneID && x.BusiType == (Enum.QualificationDiscount.BusiType)BusiType && !x.IsDel, sortExp: x => x.ID, sortType: SortType.Descending);
                }
                else
                {
                    model_base = await baseConfigInfoRepo.GetAsync(x => x.MallID == MallID && x.BusinessID == BusinessID && !x.IsDel, sortExp: x => x.ID, sortType: SortType.Descending);
                }
                if (model_base != null)
                {
                    if (model_base.AdvancedTerms?.Count > 0)
                    {
                        var modelExist = model_base.AdvancedTerms.Where(x => x.Type == AdvancedType.UserTag).FirstOrDefault();
                        if (modelExist == null)
                        {
                            for (int i = 0; i < model_base.AdvancedTerms.Count; i++)
                            {
                                var itemC = model_base.AdvancedTerms[i];
                                if (itemC.Type == AdvancedType.PaidMember)
                                {
                                    AdvancedTerm item = new AdvancedTerm()
                                    {
                                        Type = AdvancedType.UserTag,
                                        Enabled = false,
                                        TermList = new List<long>(),
                                        TermNameList = new List<string>(),
                                        MedalCheckType = 0
                                    };
                                    model_base.AdvancedTerms.Insert(i + 1, item);
                                    break;
                                }
                            }
                        }
                    }
                    msg.Append(model_base.ID);
                    // 用于前端生成新的模板，ID重置未空
                    model_base.ID = "";
                }
                return Json(new { m = 1, e = msg, d = model_base });
            }
            return Json(new { m = 1, e = "成功", d = model });
        }


        private class TempEntityLong
        {
            /// <summary>
            /// 名称
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// 对应ID
            /// </summary>
            public long ID { get; set; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CustomConfig]
        public async Task<JsonResult> GetHighConfig(long MallID)
        {
            List<TempEntityLong> memberCard = new List<TempEntityLong>();
            #region 会员卡等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = MallID });
            if (memberCardConfigList.Data != null)
            {
                memberCardConfigList.Data.ForEach(item =>
                {
                    memberCard.Add(new TempEntityLong()
                    {
                        ID = item.ID,
                        Name = item.Title
                    });
                });
            }
            #endregion
            List<TempEntityLong> paiedMemberCard = new List<TempEntityLong>();
            #region 付费会员
            var paiedMemberCardConfigList = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
            {
                MallID = MallID
            });
            if (paiedMemberCardConfigList.Data != null && paiedMemberCardConfigList.Data.CardLevelList != null)
            {
                paiedMemberCardConfigList.Data.CardLevelList.ForEach(item =>
                {
                    paiedMemberCard.Add(new TempEntityLong()
                    {
                        ID = item.ID,
                        Name = item.CardLevelName
                    });
                });
            }
            #endregion
            List<TempEntityLong> medalList = new List<TempEntityLong>();
            #region 勋章
            var medalRes = await Mc.Medal.Service.Client.ServiceClient.GetInstance.GetMedalListAsync(new Medal.Service.ContractModel.GetMedalListRequest()
            {
                mallID = MallID,
                name = "",
                status = 1,
                pageIndex = 1,
                pageSize = 1000
            });
            if (medalRes.Code == 1 && medalRes.Data != null && medalRes.Data.data != null)
            {
                medalRes.Data.data.ForEach(item =>
                {
                    medalList.Add(new TempEntityLong()
                    {
                        ID = item.id,
                        Name = item.name
                    });
                });
            }
            #endregion

            List<TempEntityLong> userTagList = new List<TempEntityLong>();
            #region 用户标签

            var userTag = await GetUserTag(MallID);
            if (userTag.code == 1 && userTag.tags != null && userTag.tags.Count > 0)
            {
                #region 

                //var list = new List<TagInfo>();
                //list.Add(new TagInfo()
                //{
                //    ExecuteCount = 1,
                //    Name = "生日",
                //    Group = "生日"
                //});
                //userTag.tags[0].CustomTags = list;

                //var listA = new List<TagInfo>();
                //listA.Add(new TagInfo()
                //{
                //    ExecuteCount = 1,
                //    Name = "一级品类偏好:运动健身",
                //    Group = "一级业态偏好"
                //});
                //listA.Add(new TagInfo()
                //{
                //    ExecuteCount = 1,
                //    Name = "男性",
                //    Group = "性别"
                //});
                //userTag.tags[0].DefaultTags = listA;

                //var listB = new List<TagInfo>();
                //listB.Add(new TagInfo()
                //{
                //    ExecuteCount = 1,
                //    Name = "CRM:首次消费：MQD"
                //});
                //userTag.tags[0].ThirdPartyTags = listB;

                #endregion

                long idIndex = 1;
                // 自定义标签 (item.Group + ":" + item.Name)
                userTag.tags[0].CustomTags.ForEach(item =>
                {
                    // 是否包含英文冒号，含有就是有分组
                    // 有分组，用冒号切割Name,左边tag_group,右边tag_name,无分组,左边tag_group=右边tag_name=Name
                    var nameGroup = item.Name.IndexOf(':') > -1 ? (item.Name) : (item.Name + ":" + item.Name);
                    userTagList.Add(new TempEntityLong()
                    {
                        ID = idIndex++,
                        Name = nameGroup
                    });
                });

                // 预设标签
                userTag.tags[0].DefaultTags.ForEach(item =>
                {
                    var nameGroup = item.Name.IndexOf(':') > -1 ? (item.Name) : (item.Name + ":" + item.Name);
                    userTagList.Add(new TempEntityLong()
                    {
                        ID = idIndex++,
                        Name = nameGroup
                    });
                });

                // 第三方标签
                userTag.tags[0].ThirdPartyTags.ForEach(item =>
                {
                    userTagList.Add(new TempEntityLong()
                    {
                        ID = idIndex++,
                        Name = item.Name
                    });
                });
            }

            #endregion

            return Json(new
            {
                m = 1,
                e = "成功",
                d = new
                {
                    memberCard = memberCard,
                    paiedMemberCard = paiedMemberCard,
                    medal = medalList,
                    userTag = userTagList
                }
            });
        }
        #region
        class QueryModel
        {
            public long mallID { get; set; }

            public long uid { get; set; }
        }

        class UserTagResponseModel
        {
            public int code { get; set; }

            public List<tag> tags { get; set; }
        }

        class tag
        {
            public long ProjectID { get; set; }

            public string ProjectName { get; set; }

            public int ProjectType { get; set; }

            public List<TagInfo> CustomTags { get; set; }

            public List<TagInfo> DefaultTags { get; set; }

            public List<TagInfo> ThirdPartyTags { get; set; }
        }

        class TagInfo
        {
            public long ExecuteCount { get; set; }

            public string Name { get; set; }

            public string Group { get; set; }
        }


        class UserTagInfoResponseModel
        {
            public int status { get; set; }

            public string msg { get; set; }

            public List<userTag> tags { get; set; }
        }

        class userTag
        {
            public string tag_name { get; set; }

            public string tag_group { get; set; }

            public string tag_category { get; set; }

        }
        #endregion
        private static async Task<UserTagResponseModel> GetUserTag(long MallID)
        {
            UserTagResponseModel resT = new UserTagResponseModel();
            var url = $"{WebConfig.SiteDomain_BI_Service}";
            try
            {
                var queryModel = new QueryModel()
                {
                    mallID = MallID,
                    uid = 1776206
                };

                var request = new Raven.Rpc.HttpProtocol.RpcHttpClient(url, timeout: 6 * 1000);
                var res = request.Post<QueryModel, UserTagResponseModel>("Query/GetMallTags", queryModel, timeout: 6 * 1000);

                // var resTemp = request.Post<QueryModel, UserTagInfoResponseModel>("Query/GetUserTags", queryModel, timeout: 6 * 1000);

                return res;
            }
            catch (Exception ex)
            {

            }
            resT.code = -1;
            resT.tags = null;
            return resT;
        }

        /// <summary>
        /// 记录表
        /// </summary>
        /// <returns></returns>
        public ActionResult SceneRecordRegistry()
        {
            ViewBag.MallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> DeleteSceneRecordRegistry(string ID)
        {
            try
            {
                if (!string.IsNullOrEmpty(ID))
                {
                    await sceneRecordRegistryRepo.DeleteOneAsync(x => x.ID == ID);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        private static QDSettingRepo qdSettingRepo = RepositoryContainer.Resolve<QDSettingRepo>();
        private static QDSettingDicRepo qdSettingDicRepo = RepositoryContainer.Resolve<QDSettingDicRepo>();
        private static SceneRecordRegistryRepo sceneRecordRegistryRepo = RepositoryContainer.Resolve<SceneRecordRegistryRepo>();

        /// <summary>
        /// 记录表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> SceneRecordRegistryList(int? BusiType = null, int? SceneType = null
            , string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.MallID = Identity.MallID;
            var list = await sceneRecordRegistryRepo.GetList(BusiType, SceneType);
            ViewBag.List = list;
            return View();
        }

        /// <summary>
        /// 记录表
        /// </summary>
        /// <returns></returns>
        public ActionResult SceneRecordRegistryEdit()
        {
            ViewBag.MallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SaveSceneRecordRegistry(string formData)
        {
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<SceneRecordRegistry>(formData, settings);
                    #region 
                    //新增
                    var entity = await sceneRecordRegistryRepo.GetAsync(x => x.BusiType == model.BusiType &&
                    x.SceneType == model.SceneType && !x.IsDel);
                    if (entity != null)
                    {
                        return Json(new { success = false, err = "该业务下改业务场景已存在" });
                    }
                    model.IsDel = false;
                    model.CreateTime = DateTime.Now;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await sceneRecordRegistryRepo.InsertAsync(model);
                    #endregion
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        #region 资格-字典表

        /// <summary>
        /// 根据指定的“优惠规则名称”添加修改字典表的标准规则
        /// </summary>
        /// <param name="test"></param>
        /// <param name="disCountName"></param>
        /// <returns></returns>
        public async Task<ActionResult> DiscountZGEdit(string test = "", string disCountName = "", int busiType = 0)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            QDSettingDic model = new QDSettingDic();
            if (!string.IsNullOrWhiteSpace(disCountName))
            {
                model = await qdSettingDicRepo.GetAsync(x => x.DiscountName == disCountName && x.BusiType == (BusiType)busiType);
            }
            ViewBag.model = model;
            ViewBag.BusiType = busiType;
            return View();
        }

        /// <summary>
        /// 优惠规则标准版添加
        /// </summary>
        /// <param name="formData">有值的时候才操作</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> DoDiscountZGEdit(string formData)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<QDSettingDic>(formData, settings);
                    #region
                    if (model.ID > 0)//编辑
                    {
                        var entity = await qdSettingDicRepo.GetAsync(model.ID);
                        await qdSettingDicRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, x => x.Set(m => m.DiscountName, model.DiscountName)
                        .Set(m => m.OrderRecord, model.OrderRecord).Set(m => m.QueryUrl, model.QueryUrl).Set(m => m.DeductUrl, model.DeductUrl)
                        .Set(m => m.RollbackUrl, model.RollbackUrl).Set(m => m.SortWeight, model.SortWeight)
                        .Set(m => m.DefaultCheck, model.DefaultCheck).Set(m => m.BusiType, model.BusiType)
                        .Set(m => m.BackUrl, model.BackUrl)
                        );
                    }
                    else//新增
                    {
                        var entity = await qdSettingDicRepo.GetAsync(x => x.DiscountName == model.DiscountName && x.BusiType == model.BusiType);
                        if (entity != null)
                        {
                            return Json(new { success = !flag, err = "已经存在，不能重复添加" });
                        }
                        model.CreateTime = DateTime.Now;
                        await qdSettingDicRepo.InsertAsync(model);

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

        #region  资格-指定名称优惠规则修改

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DiscountCoreZGEdit(string test = "", string disCountName = "", int SceneType = 0, int BusiType = 0)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            QDSetting model = new QDSetting();
            if (!string.IsNullOrWhiteSpace(disCountName))
            {
                model = await qdSettingRepo.GetAsync(x => x.DiscountName == disCountName && x.MallID == Identity.MallID && x.SceneType == (SceneType)SceneType && x.BusiType == (BusiType)BusiType);
            }
            ViewBag.model = model;
            ViewBag.BusiID = "";
            ViewBag.SceneType = SceneType;
            ViewBag.BusiType = BusiType;
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoDiscountCorZGeEdit(string formData, bool isFresh = false)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<QDSetting>(formData, settings);
                    #region
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑
                    {
                        var entity = await qdSettingRepo.GetAsync(model.ID);
                        await qdSettingRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, x => x.Set(m => m.DiscountName, model.DiscountName)
                        .Set(m => m.OrderRecord, model.OrderRecord).Set(m => m.QueryUrl, model.QueryUrl).Set(m => m.DeductUrl, model.DeductUrl)
                        .Set(m => m.RollbackUrl, model.RollbackUrl).Set(m => m.BackUrl, model.BackUrl).Set(m => m.SortWeight, model.SortWeight)
                        );
                    }
                    else//新增
                    {
                        var entity = await qdSettingRepo.GetAsync(x => x.MallID == model.MallID && x.SceneType == model.SceneType && x.BusiType == model.BusiType && x.DiscountName == model.DiscountName);
                        if (entity != null)
                        {
                            return Json(new { success = !flag, err = "已经存在，不能重复添加" });
                        }
                        model.CreateTime = DateTime.Now;
                        await qdSettingRepo.InsertAsync(model);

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
        public async Task<ActionResult> DiscountCoreZGDelete(string test = "")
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
        public async Task<JsonResult> DoDiscountCoreZGDelete(string formData, bool isFresh = false)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<QDSetting>(formData, settings);
                    #region
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑
                    {
                        await qdSettingRepo.DeleteOneAsync(model.ID, writeConcern: WriteConcern.Acknowledged);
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


        #region 定制资格优惠

        private static TGBaseConfigInfoDraftRepo TGbaseConfigInfoDraftRepo = RepositoryContainer.Resolve<TGBaseConfigInfoDraftRepo>();
        private static TGBaseConfigInfoRepo TGbaseConfigInfoRepo = RepositoryContainer.Resolve<TGBaseConfigInfoRepo>();

        #region 前滩太古里
        /// <summary>
        /// 前滩太古里
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CustomConfig]
        public async Task<JsonResult> GetHighConfigTGL(long MallID)
        {
            List<TempEntityLong> memberCard = new List<TempEntityLong>();
            #region 会员卡等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = MallID });
            if (memberCardConfigList.Data != null)
            {
                memberCardConfigList.Data.ForEach(item =>
                {
                    memberCard.Add(new TempEntityLong()
                    {
                        ID = item.ID,
                        Name = item.Title
                    });
                });
            }
            #endregion
            List<TempEntityLong> paiedMemberCard = new List<TempEntityLong>();
            #region 付费会员
            var paiedMemberCardConfigList = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
            {
                MallID = MallID
            });
            if (paiedMemberCardConfigList.Data != null && paiedMemberCardConfigList.Data.CardLevelList != null)
            {
                paiedMemberCardConfigList.Data.CardLevelList.ForEach(item =>
                {
                    paiedMemberCard.Add(new TempEntityLong()
                    {
                        ID = item.ID,
                        Name = item.CardLevelName
                    });
                });
            }
            #endregion
            List<TempEntityLong> medalList = new List<TempEntityLong>();
            #region 勋章
            var medalRes = await Mc.Medal.Service.Client.ServiceClient.GetInstance.GetMedalListAsync(new Medal.Service.ContractModel.GetMedalListRequest()
            {
                mallID = MallID,
                name = "",
                status = 1,
                pageIndex = 1,
                pageSize = 1000
            });
            if (medalRes.Code == 1 && medalRes.Data != null && medalRes.Data.data != null)
            {
                medalRes.Data.data.ForEach(item =>
                {
                    medalList.Add(new TempEntityLong()
                    {
                        ID = item.id,
                        Name = item.name
                    });
                });
            }
            #endregion

            List<TempEntityLong> userTagList = new List<TempEntityLong>();
            #region 用户标签(本地BI标签)

            userTagList = await GetUserTagTGL(MallID);

            #endregion

            return Json(new
            {
                m = 1,
                e = "成功",
                d = new
                {
                    memberCard = memberCard,
                    paiedMemberCard = paiedMemberCard,
                    medal = medalList,
                    userTag = userTagList
                }
            });
        }

        private static BIServiceUtil bIServiceUtil = RepositoryContainer.Resolve<BIServiceUtil>();

        private static async Task<List<TempEntityLong>> GetUserTagTGL(long MallID)
        {
            List<TempEntityLong> userTagList = new List<TempEntityLong>();
            Dictionary<string, string> nameList = new Dictionary<string, string>();
            try
            {
                var tempUserTag = await bIServiceUtil.SPLBIProjectGetMallTagsV2(new Model.BIService.SPLBIProjectGetUserTagsByMemberIDRequestV2()
                {
                    OtherData = JsonConvert.SerializeObject(new
                    {
                        AppId = "f03a32a5ab304885997d8d76d5db8779",
                        Secret = "lJE%hgltZXfRDswc",
                        IV = "JclAH%UfR*unH#iq",
                    }),
                    projectId = 17,
                    Url = "https://dataaccesstkl.spl-bi.com/",
                    biAction = "v2/api/Tag/30004"
                });
                if (tempUserTag.Code == 1 && tempUserTag.Data != null)
                {
                    long idIndex = 1;
                    try
                    {
                        var thirdParties = tempUserTag.Data.thirdParties;
                        if (thirdParties != null && thirdParties.Count > 0)
                        {
                            foreach (var thirdPartie in thirdParties)
                            {
                                thirdPartie.categories?.ForEach(category => {
                                    var tags = category.tags?.Select(e => e.value).ToList();
                                    if (tags != null)
                                    {
                                        tags.ForEach(item =>
                                        {
                                            if (!nameList.ContainsKey(item))
                                            {
                                                var tempNameArr = item.Split(new string[] { "CRM:" }, StringSplitOptions.None);
                                                if (tempNameArr.Length == 2)
                                                {
                                                    item = tempNameArr[1];
                                                }
                                                else if (tempNameArr.Length > 2)
                                                {

                                                    item = item.Substring(4);
                                                }
                                                userTagList.Add(new TempEntityLong()
                                                {
                                                    ID = idIndex++,
                                                    Name = item
                                                });
                                                nameList.Add(item, item);
                                            }
                                        });
                                    }
                                });
                            }
                        }
                        var customeTags = tempUserTag.Data.customs;
                        if (customeTags != null && customeTags.Count > 0)
                        {
                            foreach (var customeTag in customeTags)
                            {
                                customeTag.categories?.ForEach(category => {
                                    var tags = category.tags?.Select(e => e.value).ToList();
                                    if (tags != null)
                                    {
                                        tags.ForEach(item =>
                                        {
                                            if (!nameList.ContainsKey(item))
                                            {
                                                var tempNameArr = item.Split(new string[] { "CRM:" }, StringSplitOptions.None);
                                                if (tempNameArr.Length == 2)
                                                {
                                                    item = tempNameArr[1];
                                                }
                                                else if (tempNameArr.Length > 2)
                                                {

                                                    item = item.Substring(4);
                                                }
                                                userTagList.Add(new TempEntityLong()
                                                {
                                                    ID = idIndex++,
                                                    Name = item
                                                });
                                                nameList.Add(item, item);
                                            }
                                        });
                                    }
                                });
                            }
                        }
                        var defaultTags = tempUserTag.Data.defaults;
                        if (defaultTags != null && defaultTags.Count > 0)
                        {
                            foreach (var defaultTag in defaultTags)
                            {
                                defaultTag.categories?.ForEach(category => {
                                    var tags = category.tags?.Select(e => e.value).ToList();
                                    if (tags != null)
                                    {
                                        tags.ForEach(item =>
                                        {
                                            if (!nameList.ContainsKey(item))
                                            {
                                                var tempNameArr = item.Split(new string[] { "CRM:" }, StringSplitOptions.None);
                                                if (tempNameArr.Length == 2)
                                                {
                                                    item = tempNameArr[1];
                                                }
                                                else if (tempNameArr.Length > 2)
                                                {

                                                    item = item.Substring(4);
                                                }
                                                userTagList.Add(new TempEntityLong()
                                                {
                                                    ID = idIndex++,
                                                    Name = item
                                                });
                                                nameList.Add(item, item);
                                            }
                                        });
                                    }
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        return new List<TempEntityLong>(); ;
                    }
                }
            }
            catch (Exception ex)
            {
                return new List<TempEntityLong>(); ;
            }
            return userTagList;
        }

        #endregion


        #region  北京颐堤港

        /// <summary>
        /// 北京颐堤港
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CustomConfig]
        public async Task<JsonResult> GetHighConfigYDG(long MallID)
        {
            List<TempEntityLong> memberCard = new List<TempEntityLong>();
            #region 会员卡等级
            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = MallID });
            if (memberCardConfigList.Data != null)
            {
                memberCardConfigList.Data.ForEach(item =>
                {
                    memberCard.Add(new TempEntityLong()
                    {
                        ID = item.ID,
                        Name = item.Title
                    });
                });
            }
            #endregion
            List<TempEntityLong> paiedMemberCard = new List<TempEntityLong>();
            #region 付费会员
            var paiedMemberCardConfigList = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
            {
                MallID = MallID
            });
            if (paiedMemberCardConfigList.Data != null && paiedMemberCardConfigList.Data.CardLevelList != null)
            {
                paiedMemberCardConfigList.Data.CardLevelList.ForEach(item =>
                {
                    paiedMemberCard.Add(new TempEntityLong()
                    {
                        ID = item.ID,
                        Name = item.CardLevelName
                    });
                });
            }
            #endregion
            List<TempEntityLong> medalList = new List<TempEntityLong>();
            #region 勋章
            var medalRes = await Mc.Medal.Service.Client.ServiceClient.GetInstance.GetMedalListAsync(new Medal.Service.ContractModel.GetMedalListRequest()
            {
                mallID = MallID,
                name = "",
                status = 1,
                pageIndex = 1,
                pageSize = 1000
            });
            if (medalRes.Code == 1 && medalRes.Data != null && medalRes.Data.data != null)
            {
                medalRes.Data.data.ForEach(item =>
                {
                    medalList.Add(new TempEntityLong()
                    {
                        ID = item.id,
                        Name = item.name
                    });
                });
            }
            #endregion

            List<TempEntityLong> userTagList = new List<TempEntityLong>();
            #region 用户标签

            var userTag = await GetUserTag(MallID);
            if (userTag.code == 1 && userTag.tags != null && userTag.tags.Count > 0)
            {
                long idIndex = 1;
                // 自定义标签 (item.Group + ":" + item.Name)
                userTag.tags[0].CustomTags.ForEach(item =>
                {
                    // 是否包含英文冒号，含有就是有分组
                    // 有分组，用冒号切割Name,左边tag_group,右边tag_name,无分组,左边tag_group=右边tag_name=Name
                    var nameGroup = item.Name.IndexOf(':') > -1 ? (item.Name) : (item.Name + ":" + item.Name);
                    userTagList.Add(new TempEntityLong()
                    {
                        ID = idIndex++,
                        Name = nameGroup
                    });
                });

                // 预设标签
                userTag.tags[0].DefaultTags.ForEach(item =>
                {
                    var nameGroup = item.Name.IndexOf(':') > -1 ? (item.Name) : (item.Name + ":" + item.Name);
                    userTagList.Add(new TempEntityLong()
                    {
                        ID = idIndex++,
                        Name = nameGroup
                    });
                });

                // 第三方标签
                userTag.tags[0].ThirdPartyTags.ForEach(item =>
                {
                    userTagList.Add(new TempEntityLong()
                    {
                        ID = idIndex++,
                        Name = item.Name
                    });
                });
            }

            #endregion

            return Json(new
            {
                m = 1,
                e = "成功",
                d = new
                {
                    memberCard = memberCard,
                    paiedMemberCard = paiedMemberCard,
                    medal = medalList,
                    userTag = userTagList
                }
            });
        }

        #endregion

        /// <summary>
        /// 编辑草稿
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CustomConfig]
        public async Task<JsonResult> SaveQualificationTGL(TGBaseConfigInfoDraft baseConfigInfo)
        {
            List<DailyPartTime> dptList = new List<DailyPartTime>();
            DailyPartTime dpt;
            if (string.IsNullOrWhiteSpace(baseConfigInfo.ID))
            {
                //检查一下业务和业务场景ID baseConfigInfo.BusiType baseConfigInfo.SceneID  
                if (baseConfigInfo.SceneID == SceneType.NULL)
                {
                    return Json(new { m = -1, e = "新增失败", d = new { ID = baseConfigInfo.ID } });
                }
                // 获取最新的草稿进行编辑
                if (!string.IsNullOrWhiteSpace(baseConfigInfo.BusinessID))
                {
                    var model = await TGbaseConfigInfoDraftRepo.GetAsync(x => x.BusinessID == baseConfigInfo.BusinessID
                && x.SceneID == baseConfigInfo.SceneID && x.BusiType == baseConfigInfo.BusiType, sortExp: x => x.ID, sortType: SortType.Descending);
                    if (model != null)
                    {
                        if (baseConfigInfo.SceneID == SceneType.NULL)
                        {
                            baseConfigInfo.SceneID = model.SceneID;
                        }
                        baseConfigInfo.IsDel = model.IsDel;
                        baseConfigInfo.UpdateTime = DateTime.Now;
                        baseConfigInfo.Updator = Identity.CMSUser.Name;
                        baseConfigInfo.UpdatorID = Identity.CMSUser.ID;
                        if (baseConfigInfo.IsSupportWeek)
                        {
                            model.WeekLimit = baseConfigInfo.WeekLimit;
                            if (baseConfigInfo.IsSupportWeekTime)
                            {
                                foreach (var item in baseConfigInfo.DailyPartTimeList)
                                {
                                    dpt = new DailyPartTime();

                                    dpt.Week = item.Week;
                                    dpt.TimeBegin = new TimeSpan(item.TimeBegin.Hours, item.TimeBegin.Minutes, 0);
                                    dpt.TimeEnd = new TimeSpan(item.TimeEnd.Hours, item.TimeEnd.Minutes, 59);
                                    dptList.Add(dpt);
                                }
                            }
                        }
                        else
                        {
                            baseConfigInfo.WeekLimit = new List<int>();
                        }
                        baseConfigInfo.DailyPartTimeList = dptList;
                        if (!baseConfigInfo.IsSupportTime)
                        {
                            baseConfigInfo.TimeStart = null;
                            baseConfigInfo.TimeEnd = null;
                        }
                        else
                        {
                            if (baseConfigInfo.TimeEnd.HasValue)
                            {
                                baseConfigInfo.TimeEnd = baseConfigInfo.TimeEnd.Value.AddMinutes(1).AddSeconds(-1);
                            }
                        }
                        await TGbaseConfigInfoDraftRepo.UpdateOneAsync(x => x.ID == model.ID, baseConfigInfo);

                        return Json(new { m = 1, e = "成功", d = new { ID = model.ID } });
                        //return Json(new { m = -1, e = "新增失败，已存在", d = new { ID = model.ID } });
                    }
                }
                if (baseConfigInfo.AdvancedTerms?.Count > 0)
                {
                    baseConfigInfo.AdvancedTerms.ForEach(item =>
                    {
                        item.TermList = item.TermList ?? new List<long>();
                        item.TermNameList = item.TermNameList ?? new List<string>();
                    });
                }
                baseConfigInfo.IsDel = false;
                baseConfigInfo.CreateTime = DateTime.Now;
                baseConfigInfo.UpdateTime = DateTime.Now;
                baseConfigInfo.Updator = Identity.CMSUser.Name;
                baseConfigInfo.UpdatorID = Identity.CMSUser.ID;
                if (baseConfigInfo.IsSupportWeek)
                {
                    if (baseConfigInfo.IsSupportWeekTime)
                    {
                        foreach (var item in baseConfigInfo.DailyPartTimeList)
                        {
                            dpt = new DailyPartTime();

                            dpt.Week = item.Week;
                            dpt.TimeBegin = new TimeSpan(item.TimeBegin.Hours, item.TimeBegin.Minutes, 0);
                            dpt.TimeEnd = new TimeSpan(item.TimeEnd.Hours, item.TimeEnd.Minutes, 59);
                            dptList.Add(dpt);
                        }
                    }
                }
                else
                {
                    baseConfigInfo.WeekLimit = new List<int>();
                }
                baseConfigInfo.DailyPartTimeList = dptList;
                if (!baseConfigInfo.IsSupportTime)
                {
                    baseConfigInfo.TimeStart = null;
                    baseConfigInfo.TimeEnd = null;
                }
                else
                {
                    if (baseConfigInfo.TimeEnd.HasValue)
                    {
                        baseConfigInfo.TimeEnd = baseConfigInfo.TimeEnd.Value.AddMinutes(1).AddSeconds(-1);
                    }
                }
                await TGbaseConfigInfoDraftRepo.InsertAsync(baseConfigInfo);
            }
            else
            {
                var model = await TGbaseConfigInfoDraftRepo.GetAsync(x => x.ID == baseConfigInfo.ID);
                if (model != null && model.BusinessID == baseConfigInfo.BusinessID)
                {
                    if (baseConfigInfo.SceneID == SceneType.NULL)
                    {
                        baseConfigInfo.SceneID = model.SceneID;
                    }
                    baseConfigInfo.IsDel = model.IsDel;
                    baseConfigInfo.UpdateTime = DateTime.Now;
                    baseConfigInfo.Updator = Identity.CMSUser.Name;
                    baseConfigInfo.UpdatorID = Identity.CMSUser.ID;
                    if (baseConfigInfo.IsSupportWeek)
                    {
                        if (baseConfigInfo.IsSupportWeekTime)
                        {
                            foreach (var item in baseConfigInfo.DailyPartTimeList)
                            {
                                dpt = new DailyPartTime();

                                dpt.Week = item.Week;
                                dpt.TimeBegin = new TimeSpan(item.TimeBegin.Hours, item.TimeBegin.Minutes, 0);
                                dpt.TimeEnd = new TimeSpan(item.TimeEnd.Hours, item.TimeEnd.Minutes, 59);
                                dptList.Add(dpt);
                            }
                        }
                    }
                    else
                    {
                        baseConfigInfo.WeekLimit = new List<int>();
                    }
                    baseConfigInfo.DailyPartTimeList = dptList;
                    if (!baseConfigInfo.IsSupportTime)
                    {
                        baseConfigInfo.TimeStart = null;
                        baseConfigInfo.TimeEnd = null;
                    }
                    else
                    {
                        if (baseConfigInfo.TimeEnd.HasValue)
                        {
                            baseConfigInfo.TimeEnd = baseConfigInfo.TimeEnd.Value.AddMinutes(1).AddSeconds(-1);
                        }
                    }
                    await TGbaseConfigInfoDraftRepo.UpdateOneAsync(x => x.ID == baseConfigInfo.ID, baseConfigInfo);
                }
                else
                {
                    return Json(new { m = -1, e = "更新失败", d = new { ID = baseConfigInfo.ID } });
                }
            }
            return Json(new { m = 1, e = "成功", d = new { ID = baseConfigInfo.ID } });
        }

        /// <summary>
        /// 获取草稿
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="BusinessID"></param>
        /// <returns></returns>
        [HttpPost]
        [CustomConfig]
        public async Task<JsonResult> GetQualificationTGL(long MallID, string BusinessID, string ID, int SceneID = 0, int BusiType = 0)
        {
            TGBaseConfigInfoDraft model = null;
            if (!string.IsNullOrWhiteSpace(ID))
            {
                model = await TGbaseConfigInfoDraftRepo.GetAsync(x => x.ID == ID);
                if (model != null)
                {
                    if (model.AdvancedTerms?.Count > 0)
                    {
                        var modelExist = model.AdvancedTerms.Where(x => x.Type == AdvancedType.UserTag).FirstOrDefault();
                        if (modelExist == null)
                        {
                            for (int i = 0; i < model.AdvancedTerms.Count; i++)
                            {
                                var itemC = model.AdvancedTerms[i];
                                if (itemC.Type == AdvancedType.PaidMember)
                                {
                                    AdvancedTerm item = new AdvancedTerm()
                                    {
                                        Type = AdvancedType.UserTag,
                                        Enabled = false,
                                        TermList = new List<long>(),
                                        TermNameList = new List<string>(),
                                        MedalCheckType = 0
                                    };
                                    model.AdvancedTerms.Insert(i + 1, item);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                TGBaseConfigInfo model_base = null;
                StringBuilder msg = new StringBuilder();
                msg.Append("成功:");
                if (SceneID > 0 && BusiType > 0)
                {
                    model_base = await TGbaseConfigInfoRepo.GetAsync(x => x.MallID == MallID && x.BusinessID == BusinessID
                    && x.SceneID == (SceneType)SceneID && x.BusiType == (Enum.QualificationDiscount.BusiType)BusiType && !x.IsDel, sortExp: x => x.ID, sortType: SortType.Descending);
                }
                else
                {
                    model_base = await TGbaseConfigInfoRepo.GetAsync(x => x.MallID == MallID && x.BusinessID == BusinessID && !x.IsDel, sortExp: x => x.ID, sortType: SortType.Descending);
                }
                if (model_base != null)
                {
                    if (model_base.AdvancedTerms?.Count > 0)
                    {
                        var modelExist = model_base.AdvancedTerms.Where(x => x.Type == AdvancedType.UserTag).FirstOrDefault();
                        if (modelExist == null)
                        {
                            for (int i = 0; i < model_base.AdvancedTerms.Count; i++)
                            {
                                var itemC = model_base.AdvancedTerms[i];
                                if (itemC.Type == AdvancedType.PaidMember)
                                {
                                    AdvancedTerm item = new AdvancedTerm()
                                    {
                                        Type = AdvancedType.UserTag,
                                        Enabled = false,
                                        TermList = new List<long>(),
                                        TermNameList = new List<string>(),
                                        MedalCheckType = 0
                                    };
                                    model_base.AdvancedTerms.Insert(i + 1, item);
                                    break;
                                }
                            }
                        }
                    }
                    msg.Append(model_base.ID);
                    // 用于前端生成新的模板，ID重置未空
                    model_base.ID = "";
                }

                var temp = Newtonsoft.Json.JsonConvert.SerializeObject(model_base);
                Mc.Park.MP.WebSite.Model.DZBaseConfigInfo temRes = Newtonsoft.Json.JsonConvert.DeserializeObject<Mc.Park.MP.WebSite.Model.DZBaseConfigInfo>(temp);
                if (model_base.TimeStart.HasValue)
                {
                    temRes.TimeStart = model_base.TimeStart.Value.ToString("yyyy-MM-dd HH:mm");
                    temRes.TimeEnd = model_base.TimeEnd.Value.ToString("yyyy-MM-dd HH:mm");
                }
                if (model_base.DailyPartTimeList?.Count > 0)
                {
                    temRes.DailyPartTimeList.ForEach(item =>
                    {
                        item.TimeBegin = item.TimeBegin.Substring(0, 5);
                        item.TimeEnd = item.TimeEnd.Substring(0, 5);
                    });
                }
                return Json(new { m = 1, e = msg, d = temRes });
            }
            var tempM = Newtonsoft.Json.JsonConvert.SerializeObject(model);
            Mc.Park.MP.WebSite.Model.DZBaseConfigInfo temResM = Newtonsoft.Json.JsonConvert.DeserializeObject<Mc.Park.MP.WebSite.Model.DZBaseConfigInfo>(tempM);
            if (model.TimeStart.HasValue)
            {
                temResM.TimeStart = model.TimeStart.Value.ToString("yyyy-MM-dd HH:mm");
                temResM.TimeEnd = model.TimeEnd.Value.ToString("yyyy-MM-dd HH:mm");
            }
            if (model.DailyPartTimeList?.Count > 0)
            {
                temResM.DailyPartTimeList.ForEach(item =>
                {
                    item.TimeBegin = item.TimeBegin.Substring(0, 5);
                    item.TimeEnd = item.TimeEnd.Substring(0, 5);
                });
            }
            return Json(new { m = 1, e = "成功", d = temResM });
        }



        #endregion

        #endregion

        #region 恒隆集团配置页, 添加权限

        private HengLongLimitRightRepo hengLongLimitRightRepo = RepositoryContainer.Resolve<HengLongLimitRightRepo>();
        private HengLongMallSetRepo hengLongMallSetRepo = RepositoryContainer.Resolve<HengLongMallSetRepo>();

        /// <summary>
        /// 定制会员权益
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.HengLongRight)]
        public async Task<ActionResult> HLLimitRightsSet()
        {
            long mallID = 10210;
            if (WebConfig.ParkMPEnvironmentType != "2")
            {
                mallID = 10296;
            }
            ViewBag.MemberCardConfigList = await GetMemberCardInfo(mallID);

            var list = await hengLongLimitRightRepo.GetListAsync(limit: 1, sortExp: x => x.CreatTime, sortType: SortType.Descending);
            HengLongLimitRight rightsSet = list.FirstOrDefault();
            if (rightsSet == null)
            {
                rightsSet = new HengLongLimitRight() { CardLimitSettingConfigs = new List<CardLimitSettingConfig>() };
            }
            ViewBag.rightsSet = rightsSet;

            return View();
        }

        /// <summary>
        /// 定制会员权益POST
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.HengLongRight)]
        public async Task<ActionResult> HLLimitRightsSetSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            HengLongLimitRight model = JsonConvert.DeserializeObject<HengLongLimitRight>(formData, settings);
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.ID))
                {
                    var entity = await hengLongLimitRightRepo.GetAsync(model.ID);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (model.UserLimitType != 1)
                    {
                        model.UserLimitValue = 0;
                    }
                    if (model.CardLimitSettingConfigs?.Count > 0)
                    {
                        model.CardLimitSettingConfigs.ForEach(item =>
                        {
                            if (item.LimitType != 1)
                            {
                                item.LimitValue = 0;
                            }
                        });
                    }
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    await hengLongLimitRightRepo.UpdateAsync(entity.ID, model, entity.ToBsonDocument());
                }
                else
                {
                    model.CreatTime = DateTime.Now;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await hengLongLimitRightRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 恒隆集团 MallID配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.HengLongRight)]
        public async Task<ActionResult> HLLimitMallSet(string id)
        {
            HengLongMallSet model = new HengLongMallSet();
            if (!string.IsNullOrWhiteSpace(id))
            {
                model = await hengLongMallSetRepo.GetModel(id);
            }
            else
            {
                var list = await hengLongMallSetRepo.GetListAsync();
                model = list.FirstOrDefault();
            }
            if (model == null)
            {
                model = new HengLongMallSet()
                { MallIDList = new List<long>() };
            }
            ViewBag.model = model;

            return View();
        }

        [HttpPost]
        [CheckPermission(ParkPermission.HengLongRight)]
        public async Task<ActionResult> HLLimitMallSetSave(HengLongMallSet model)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrWhiteSpace(model.ID))
                {
                    var entity = await hengLongMallSetRepo.GetModel(model.ID);
                    if (entity != null)
                    {
                        var old = entity.ToBsonDocument();
                        await hengLongMallSetRepo.UpdateAsync(model.ID, model, old);

                    }
                }
                else
                {
                    HengLongMallSet info = new HengLongMallSet();
                    info.MallIDList = model.MallIDList;
                    await hengLongMallSetRepo.InsertAsync(info);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion


        #region 丽宝乐园 停车场权益定制

        private PlateNoAndUserLimitRightRepo plateNoAndUserLimitRightRepo = RepositoryContainer.Resolve<PlateNoAndUserLimitRightRepo>();

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> LBLimitRightsSet(long MallID, long ParkID)
        {
            if (!await ParkController.IsExsitsPark(MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await plateNoAndUserLimitRightRepo.GetAsync(x => x.MallID == MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(MallID, ParkID);
            ViewBag.MemberCardConfigList = await GetMemberCardInfo(MallID);

            return View();
        }


        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> LBLimitRightsSetSave(string formData)
        {
            string err = "错误，操作失败！";

            PlateNoAndUserLimitRight dzMemberRight = JsonConvert.DeserializeObject<PlateNoAndUserLimitRight>(formData, settings);
            if (dzMemberRight != null)
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(dzMemberRight.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (!string.IsNullOrWhiteSpace(dzMemberRight.ID))
                {
                    var dzMemberRightModel = await plateNoAndUserLimitRightRepo.GetAsync(x => x.ID == dzMemberRight.ID);
                    if (dzMemberRightModel == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (dzMemberRightModel.MallID != dzMemberRight.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldEntity = dzMemberRightModel.ToBsonDocument();
                    dzMemberRight.UpdatorID = Identity.CMSUser.ID;
                    dzMemberRight.Updator = Identity.CMSUser.Name;
                    dzMemberRight.UpdateTime = DateTime.Now;
                    await plateNoAndUserLimitRightRepo.UpdateAsync(x => x.ID == dzMemberRight.ID, dzMemberRight, oldEntity);
                }
                else
                {
                    dzMemberRight.CreatTime = DateTime.Now;
                    dzMemberRight.UpdatorID = Identity.CMSUser.ID;
                    dzMemberRight.Updator = Identity.CMSUser.Name;
                    await plateNoAndUserLimitRightRepo.InsertAsync(dzMemberRight);
                }
                err = "";
            }

            return Json(new { success = true, err = err });
        }

        #endregion


        #region 荟聚定制会员权益、积分pro 

        private HJLimitRightSetRepo hjLimitRightSetRepo = RepositoryContainer.Resolve<HJLimitRightSetRepo>();

        #region 描述
        //一个车牌一天可使用x次会员权益（会员权益基于此限制）
        //一个车牌一天可使用x次积分pro（积分基于此限制）（注意这个新增维度和积分本身自带的每天次数限制不是一个维度这个是车牌，原本的是基于人）
        //一辆车x天内可以被x个会员缴费使用（会员权益、积分基于此限制，两个规则联合判断，一笔订单只要使用过任意一个优惠规则都算是该会员与该车牌建立了关系）
        #endregion
        /// <summary>
        /// 定制会员权益配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> HJLimitRightsSet(long mallID, long ParkID)
        {
            if (!await ParkController.IsExsitsPark(mallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await hjLimitRightSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = mallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(mallID, ParkID);

            return View();
        }

        [HttpPost]
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DoEditHJLimitRightSet(string formData)
        {
            string err = "错误，操作失败！";

            var right = JsonConvert.DeserializeObject<HJLimitRightSet>(formData, settings);
            if (right != null)
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(right.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (!string.IsNullOrWhiteSpace(right.ID))
                {
                    var rightModel = await hjLimitRightSetRepo.GetAsync(x => x.ID == right.ID);
                    if (rightModel == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (rightModel.MallID != right.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldEntity = rightModel.ToBsonDocument();
                    right.UpdateID = Identity.CMSUser.ID;
                    right.UpdateTime = DateTime.Now;
                    await hjLimitRightSetRepo.UpdateAsync(x => x.ID == right.ID, right, oldEntity);
                }
                else
                {
                    right.CreateID = Identity.CMSUser.ID;
                    await hjLimitRightSetRepo.InsertAsync(right);
                }
            }
            else
            {
                err = "参数有误";
            }

            return Json(new { success = true, err = err });
        }

        JMRightUseInfoRepo jMRightUseInfoRepo = RepositoryContainer.Resolve<JMRightUseInfoRepo>();
        /// <summary>
        /// 根据车牌号，mallid来重置车牌使用次数
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> HJPlateNoLimitReset(long mallID, long parkID, string plateNo)
        {
            bool success = false;
            string err = "错误，操作失败！";
            try
            {
                await jMRightUseInfoRepo.UpdateManyAsync(x => x.MallID == mallID && x.ParkID == parkID && x.PlateNo == plateNo,
                    x => x.Set(m => m.IsExclude, true)
                    .Set(m => m.OperateID, Identity.CMSUser.ID)
                    .Set(m => m.OperateName, Identity.CMSUser.Name)
                    .Set(m => m.UpdateExcludeTime, DateTime.Now));
                success = true;
                err = "";
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = success, err = err });
        }

        #endregion

        #region 加购立享福利

        private JDCarCouponRightSetRepo jdCarCouponRightSetRepo = RepositoryContainer.Resolve<JDCarCouponRightSetRepo>();

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> JDCarCouponLimitRightsSet(long mallID, long ParkID)
        {
            if (!await ParkController.IsExsitsPark(mallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await jdCarCouponRightSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == ParkID);

            try
            {
                if (null != item && item.VoucherCoupons?.Count > 0)
                {
                    var picMIDList = item.VoucherCoupons.Select(x => long.Parse(x.CardVoucherRealID)).ToList();
                    var CardVoucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(new Coupon.API.ContractModel.DTO.V1.PutIn.GetPutListByIDsParam()
                    {
                        MallID = item.MallID,
                        PICMIDList = picMIDList
                    });
                    if (CardVoucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        item.VoucherCoupons.ForEach(x =>
                        {
                            var itemCard = CardVoucherRes.Data.FirstOrDefault(m => m.ID == long.Parse(x.CardVoucherRealID));
                            if (null != itemCard)
                            {
                                x.StoreCount = itemCard.StoreCount.ToString();
                                x.StoreOverCount = itemCard.StoreOverGount.ToString();
                            }
                        });
                    }
                }
            }
            catch (Exception)
            {
            }

            ViewBag.model = item;
            ViewBag.MallID = mallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(mallID, ParkID);

            return View();
        }

        // 券模板【等分配】
        private static long putInChannelID = 60;
        private static Mc.CouponCenter.Enum.CardVoucherType cardVoucherType = Mc.CouponCenter.Enum.CardVoucherType.None;
        private static string JDCarRuleName = "停车缴费加购";

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> JDCarCouponLimitRightsSetSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var putInCoupons = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            var deletCoupons = new List<PutInCouponEntity>();

            JDCarCouponRightSet model = JsonConvert.DeserializeObject<JDCarCouponRightSet>(formData, settings);
            if (model != null)
            {
                try
                {
                    if (!string.IsNullOrEmpty(model.ID))
                    {
                        var entity = await jdCarCouponRightSetRepo.GetAsync(model.ID);
                        if (entity == null)
                        {
                            return Json(new
                            {
                                success = false,
                                err = "参数异常"
                            });
                        }
                        var entityDoc = entity.ToBsonDocument();

                        // 如果修改类型为活动期间，设置下计算时间
                        if (entity.LimitType != model.LimitType && model.LimitType == 2)
                        {
                            entity.LimitBuyTime = DateTime.Now;
                            entity.LimitBuyUpdator = Identity.CMSUser.Name;
                            entity.LimitBuyUpdatorID = Identity.CMSUser.ID;
                        }
                        // 检查券投放规则是否改变,【查看编辑前和编辑后的ID是否存在差异】
                        // 对新保存的列表进行遍历检查
                        // 如果oldCouponID已存在的不进行操作,记录包含的id
                        // 如果oldCouponID不包含进行新增
                        // 最后检查oldCouponID与记录id有差异，则进行删除
                        var oldCouponID = entity.VoucherCoupons?.Count > 0 ? entity.VoucherCoupons.Select(x => x.ID).ToList() : new List<string>();
                        var newCouponID = model.VoucherCoupons?.Count > 0 ? model.VoucherCoupons.Select(x => x.ID).ToList() : new List<string>();
                        bool isEqual = oldCouponID.OrderBy(s => s).SequenceEqual(newCouponID.OrderBy(s => s));
                        if (!isEqual)
                        {
                            #region 券投放逻辑
                            List<string> listAdd = new List<string>();
                            #region 券数据准备
                            // 库存，以选择中最小库存为算
                            int StoreCount = int.MaxValue;
                            foreach (var coupon in model.VoucherCoupons)
                            {
                                var StoreOverCount = int.Parse(coupon.StoreOverCount);
                                StoreCount = Math.Min(StoreCount, StoreOverCount);
                                if (!oldCouponID.Contains(coupon.ID))
                                {
                                    putInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                                    {
                                        CardVoucherRuleID = long.Parse(coupon.ID),
                                        EDMaxGet = StoreOverCount,
                                        EPMaxGet = StoreOverCount,
                                        IsEPMaxGetInfinite = true,
                                        IsEDMaxGetInfinite = true,
                                        PutInChannelID = putInChannelID,
                                        StoreCount = StoreOverCount,
                                        ThirdPartyID = model.ID,
                                        ThirdPartyItemID = coupon.ID + model.ID,
                                        ThirdPartyName = JDCarRuleName,
                                        Type = (Mc.CouponCenter.Enum.CardVoucherType)coupon.Type,
                                    });
                                }
                                else
                                {
                                    listAdd.Add(coupon.ID);
                                }
                            }
                            foreach (var coupon in entity.VoucherCoupons)
                            {
                                if (!listAdd.Contains(coupon.ID))
                                {
                                    var StoreOverCount = int.Parse(coupon.StoreOverCount);
                                    deletCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                                    {
                                        ID = long.Parse(coupon.CardVoucherRealID),
                                        CardVoucherRuleID = long.Parse(coupon.ID),
                                        EDMaxGet = StoreOverCount,
                                        EPMaxGet = StoreOverCount,
                                        IsEPMaxGetInfinite = true,
                                        IsEDMaxGetInfinite = true,
                                        PutInChannelID = putInChannelID,
                                        StoreCount = StoreOverCount,
                                        ThirdPartyID = model.ID,
                                        ThirdPartyItemID = coupon.ID + model.ID,
                                        ThirdPartyName = JDCarRuleName,
                                        Type = (Mc.CouponCenter.Enum.CardVoucherType)coupon.Type,
                                    });
                                }
                            }

                            #endregion
                            var CardVoucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                            {
                                DeletePutInCoupon = deletCoupons,
                                AddPutInCoupon = putInCoupons,
                                MallID = model.MallID,
                                UserID = Identity.CMSUser.ID,
                                UserName = Identity.CMSUser.Name,
                            });

                            if (CardVoucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                foreach (var coupon in model.VoucherCoupons)
                                {
                                    var idTemp = model.ID + coupon.ID + model.ID;
                                    if (CardVoucherRes.Data.ItemResult != null && CardVoucherRes.Data.ItemResult.Keys.Contains(idTemp))
                                    {
                                        var voucher = CardVoucherRes.Data.ItemResult[idTemp];
                                        coupon.CardVoucherRealID = voucher.PutInID.ToString();
                                    }
                                }
                                entity.StoreCount = StoreCount;
                                entity.VoucherCoupons = model.VoucherCoupons;
                            }
                            else
                            {
                                err = "券投放失败：" + CardVoucherRes.Message;
                                success = false;
                                return Json(new { success = success, err = err });
                            }

                            #endregion
                        }

                        entity.LimitType = model.LimitType;
                        if (entity.LimitType == 1)
                        {
                            entity.DayLimitValue = model.DayLimitValue;
                            entity.LimitValue = 0;
                        }
                        else if (entity.LimitType == 2)
                        {
                            entity.DayLimitValue = 0;
                            entity.LimitValue = model.LimitValue;
                        }
                        entity.IsIntellegent = model.IsIntellegent;
                        entity.IsHighLight = model.IsHighLight;
                        entity.Desc = model.Desc;
                        entity.StartTime = model.StartTime;
                        entity.EndTime = model.EndTime;
                        entity.Price = model.Price;
                        entity.LimitBuyUpdatorID = Identity.CMSUser.ID;
                        model.LimitBuyUpdator = Identity.CMSUser.Name;
                        entity.UpdateTime = DateTime.Now;
                        entity.UpdatorID = Identity.CMSUser.ID;
                        entity.Updator = Identity.CMSUser.Name;
                        await jdCarCouponRightSetRepo.UpdateAsync(entity.ID, entity, entityDoc);
                    }
                    else
                    {
                        // 新增
                        model.LimitBuyTime = DateTime.Now;
                        model.CreatTime = DateTime.Now;
                        model.UpdateTime = DateTime.Now;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;
                        await jdCarCouponRightSetRepo.InsertAsync(model);
                        // 库存，以选择中最小库存为算
                        int StoreCount = int.MaxValue;
                        // 新增后再进行券投放
                        foreach (var coupon in model.VoucherCoupons)
                        {
                            var StoreOverCount = int.Parse(coupon.StoreOverCount);
                            StoreCount = Math.Min(StoreCount, StoreOverCount);
                            putInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                            {
                                CardVoucherRuleID = long.Parse(coupon.ID),
                                EDMaxGet = StoreOverCount,
                                EPMaxGet = StoreOverCount,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = putInChannelID,
                                StoreCount = StoreOverCount,
                                ThirdPartyID = model.ID,
                                ThirdPartyItemID = coupon.ID + model.ID,
                                ThirdPartyName = JDCarRuleName,
                                Type = (Mc.CouponCenter.Enum.CardVoucherType)coupon.Type,
                            });
                        }
                        // 初始化投放券
                        var CardVoucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                        {
                            DeletePutInCoupon = deletCoupons,
                            AddPutInCoupon = putInCoupons,
                            MallID = model.MallID,
                            UserID = Identity.CMSUser.ID,
                            UserName = Identity.CMSUser.Name,
                        });

                        if (CardVoucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            foreach (var coupon in model.VoucherCoupons)
                            {
                                var idTemp = model.ID + coupon.ID + model.ID;
                                if (CardVoucherRes.Data.ItemResult != null && CardVoucherRes.Data.ItemResult.Keys.Contains(idTemp))
                                {
                                    var voucher = CardVoucherRes.Data.ItemResult[idTemp];
                                    coupon.CardVoucherRealID = voucher.PutInID.ToString();
                                }
                            }
                            await jdCarCouponRightSetRepo.UpdateOneAsync(m => m.ID == model.ID, m => m.Set(x => x.VoucherCoupons, model.VoucherCoupons).Set(x => x.StoreCount, StoreCount));
                        }
                        else
                        {
                            await jdCarCouponRightSetRepo.UpdateOneAsync(m => m.ID == model.ID, m => m.Set(x => x.VoucherCoupons, new List<MutiVoucherCoupon>()));
                            err = "券投放失败：" + CardVoucherRes.Message;
                            success = false;
                            return Json(new { success = success, err = err });
                        }
                    }
                    success = true;
                    err = "";
                }
                catch (Exception ex)
                {
                    err = ex.Message;
                }
            }

            return Json(new { success = success, err = err });
        }


        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> JDCarCouponLimitRightsSetReset(long mallID, long parkID, string id)
        {
            bool success = false;
            string err = "错误，操作失败！";
            try
            {
                var model = await jdCarCouponRightSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID && x.ID == id);
                if (null == model)
                {
                    return Json(new { success = success, err = "参数有误！" });
                }
                else if (model.LimitType != 2)
                {
                    return Json(new { success = success, err = "限制类型不需要重置！" });
                }
                var entity = model.ToBsonDocument();
                model.LimitBuyUpdatorID = Identity.CMSUser.ID;
                model.LimitBuyUpdator = Identity.CMSUser.Name;
                model.LimitBuyTime = DateTime.Now;
                await jdCarCouponRightSetRepo.UpdateAsync(x => x.MallID == mallID && x.ParkID == parkID && x.ID == id, model, entity);
                success = true;
                err = "";
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = success, err = err });
        }

        #endregion

        #region 新鸿基 权益定制

        private XHJMemberRightSetRepo xhjMemberRightSetRepo = RepositoryContainer.Resolve<XHJMemberRightSetRepo>();
        private XHJBonusRightSetRepo xhjBonusRightSetRepo = RepositoryContainer.Resolve<XHJBonusRightSetRepo>();
        private XHJParkCouponSetRepo xhjParkCouponSetRepo = RepositoryContainer.Resolve<XHJParkCouponSetRepo>();
        private XHJBlankRecordRepo xhjBlankRecordRepo = RepositoryContainer.Resolve<XHJBlankRecordRepo>();


        #region 会员权益

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> XHJMemberRightSet(long MallID, long ParkID)
        {
            if (!await ParkController.IsExsitsPark(MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await xhjMemberRightSetRepo.GetAsync(x => x.MallID == MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(MallID, ParkID);
            ViewBag.MemberCardConfigList = await GetMemberCardInfo(MallID);

            return View();
        }


        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> XHJMemberRightSetSave(string formData)
        {
            string err = "错误，操作失败！";

            XHJMemberRightSet dzMemberRight = JsonConvert.DeserializeObject<XHJMemberRightSet>(formData, settings);
            if (dzMemberRight != null)
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(dzMemberRight.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (!string.IsNullOrWhiteSpace(dzMemberRight.ID))
                {
                    var dzMemberRightModel = await xhjMemberRightSetRepo.GetAsync(x => x.ID == dzMemberRight.ID);
                    if (dzMemberRightModel == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (dzMemberRightModel.MallID != dzMemberRight.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldEntity = dzMemberRightModel.ToBsonDocument();
                    dzMemberRight.UpdateID = Identity.CMSUser.ID;
                    dzMemberRight.Updator = Identity.CMSUser.Name;
                    dzMemberRight.UpdateTime = DateTime.Now;
                    await xhjMemberRightSetRepo.UpdateAsync(x => x.ID == dzMemberRight.ID, dzMemberRight, oldEntity);
                }
                else
                {
                    dzMemberRight.CreateTime = DateTime.Now;
                    dzMemberRight.CreateID = Identity.CMSUser.ID;
                    dzMemberRight.UpdateID = Identity.CMSUser.ID;
                    dzMemberRight.Updator = Identity.CMSUser.Name;
                    await xhjMemberRightSetRepo.InsertAsync(dzMemberRight);
                }
                err = "";
            }

            return Json(new { success = true, err = err });
        }

        #endregion

        #region 积分

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> XHJBonusRightSet(long MallID, long ParkID)
        {
            if (!await ParkController.IsExsitsPark(MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await xhjBonusRightSetRepo.GetAsync(x => x.MallID == MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(MallID, ParkID);
            ViewBag.MemberCardConfigList = await GetMemberCardInfo(MallID);

            return View();
        }

        /// <summary>
        /// 新版积分规则编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XHJParkBonusRulesEdit()
        {
            return View();
        }

        /// <summary>
        /// 新版积分兑换规则视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XHJParkBonusRulesView(string jsFunc, string ids = "", int pageIndex = 1, int pageSize = 5)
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

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> XHJBonusRightSetSave(string formData)
        {
            string err = "错误，操作失败！";

            XHJBonusRightSet dzMemberRight = JsonConvert.DeserializeObject<XHJBonusRightSet>(formData, settings);
            if (dzMemberRight != null)
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(dzMemberRight.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (!string.IsNullOrWhiteSpace(dzMemberRight.ID))
                {
                    var dzMemberRightModel = await xhjBonusRightSetRepo.GetAsync(x => x.ID == dzMemberRight.ID);
                    if (dzMemberRightModel == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (dzMemberRightModel.MallID != dzMemberRight.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldEntity = dzMemberRightModel.ToBsonDocument();
                    dzMemberRight.UpdateID = Identity.CMSUser.ID;
                    dzMemberRight.Updator = Identity.CMSUser.Name;
                    dzMemberRight.UpdateTime = DateTime.Now;
                    await xhjBonusRightSetRepo.UpdateAsync(x => x.ID == dzMemberRight.ID, dzMemberRight, oldEntity);
                }
                else
                {
                    dzMemberRight.CreateTime = DateTime.Now;
                    dzMemberRight.CreateID = Identity.CMSUser.ID;
                    dzMemberRight.UpdateID = Identity.CMSUser.ID;
                    dzMemberRight.Updator = Identity.CMSUser.Name;
                    await xhjBonusRightSetRepo.InsertAsync(dzMemberRight);
                }
                err = "";
            }

            return Json(new { success = true, err = err });
        }

        #endregion

        #region 券

        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> XHJParkCouponSet(long MallID, long ParkID)
        {
            if (!await ParkController.IsExsitsPark(MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await xhjParkCouponSetRepo.GetAsync(x => x.MallID == MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(MallID, ParkID);
            ViewBag.MemberCardConfigList = await GetMemberCardInfo(MallID);

            return View();
        }


        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<ActionResult> XHJParkCouponSetSave(string formData)
        {
            string err = "错误，操作失败！";

            XHJParkCouponSet dzMemberRight = JsonConvert.DeserializeObject<XHJParkCouponSet>(formData, settings);
            if (dzMemberRight != null)
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(dzMemberRight.MallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }
                if (!string.IsNullOrWhiteSpace(dzMemberRight.ID))
                {
                    var dzMemberRightModel = await xhjParkCouponSetRepo.GetAsync(x => x.ID == dzMemberRight.ID);
                    if (dzMemberRightModel == null)
                    {
                        return Json(new
                        {
                            success = false,
                            err = "参数异常"
                        });
                    }
                    if (dzMemberRightModel.MallID != dzMemberRight.MallID)
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldEntity = dzMemberRightModel.ToBsonDocument();
                    dzMemberRight.UpdateID = Identity.CMSUser.ID;
                    dzMemberRight.Updator = Identity.CMSUser.Name;
                    dzMemberRight.UpdateTime = DateTime.Now;
                    await xhjParkCouponSetRepo.UpdateAsync(x => x.ID == dzMemberRight.ID, dzMemberRight, oldEntity);
                }
                else
                {
                    dzMemberRight.CreateTime = DateTime.Now;
                    dzMemberRight.CreateID = Identity.CMSUser.ID;
                    dzMemberRight.UpdateID = Identity.CMSUser.ID;
                    dzMemberRight.Updator = Identity.CMSUser.Name;
                    await xhjParkCouponSetRepo.InsertAsync(dzMemberRight);
                }
                err = "";
            }

            return Json(new { success = true, err = err });
        }

        #endregion


        #region 导入白名单   手机号，卡等级

        public async Task<JsonResult> UploadExcelMobile(long MallID, long ParkID, int dataType)
        {
            try
            {
                if (MallID <= 0)
                {
                    MallID = Identity.MallID;
                }
                if (!await ParkController.IsExsitsPark(MallID, ParkID))
                {
                    CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
                }

                var upLoadFile = Request.Form.Files["Filedata"];
                string strFileName = upLoadFile.FileName;
                string file = Request.GetServerMapPath(string.Format("~\\Temp\\{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
                upLoadFile.SaveAs(file);
                var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, null, true);
                //清除临时文件
                if (System.IO.File.Exists(file)) System.IO.File.Delete(file);

                if (dt == null) return Json(new { IsSuccess = false, err = "表格数据格式有误，无法读取到相关的数据,请查看表的格式再上传" });

                if (dt.Rows.Count == 0) return Json(new { IsSuccess = false, err = "不存在任何数据" });

                //if (dt.Columns.Count != 2) return Json(new { IsSuccess = false, err = "Excel格式错误，请查看表的格式再上传" });

                if (dt.Columns[0].ToString() != "Mobile" || dt.Columns[1].ToString() != "CardTitle")
                {
                    return Json(new { IsSuccess = false, err = "Excel格式错误，请查看表的格式再上传" });
                }

                long i = 0;
                long errorLength = 0;
                StringBuilder sbError = new StringBuilder();
                foreach (DataRow dr in dt.Rows)
                {
                    if (errorLength == 10) break;
                    i++;

                    #region Excel 验证
                    if (string.IsNullOrEmpty(dr["Mobile"].ToString()))
                    {
                        sbError.Append($"第 {i} 行错误“Mobile”必须填写;");
                        errorLength++;
                        continue;
                    }
                    //if (string.IsNullOrEmpty(dr["CardTitle"].ToString()))
                    //{
                    //    sbError.Append($"第 {i} 行错误“CardTitle”必须填写;");
                    //    errorLength++;
                    //    continue;
                    //}
                    #endregion
                }

                if (errorLength > 0)
                {
                    return this.Json(new { IsSuccess = false, err = $"{sbError.ToString()}请修改数据后重新上传" });
                }

                i = 0;
                int j = 0;
                List<XHJBlankRecord> listBlank = new List<XHJBlankRecord>();
                foreach (DataRow dr in dt.Rows)
                {
                    i++;
                    var mobile = dr["Mobile"].ToString();
                    var cardTitle = dr["CardTitle"].ToString();
                    var cardTypeIdStr = dr["CardTypeId"].ToString();
                    long cardTypId = 0;
                    long.TryParse(cardTypeIdStr, out cardTypId);

                    var model = await xhjBlankRecordRepo.GetAsync(x => x.MallID == MallID && x.ParkID == ParkID && x.Mobile == mobile && x.RecordType == dataType && x.Status == Status.Normal);
                    if (model == null)
                    {
                        if (listBlank.FirstOrDefault(x => x.MallID == MallID && x.ParkID == ParkID && x.Mobile == mobile && x.RecordType == dataType && x.Status == Status.Normal) == null)
                        {
                            // 添加数据
                            listBlank.Add(new XHJBlankRecord()
                            {
                                MallID = MallID,
                                ParkID = ParkID,
                                Mobile = mobile,
                                CardTitle = cardTitle,
                                CardTypeID = cardTypId,
                                RecordType = dataType,
                                CreateTime = DateTime.Now,
                                UpdateTime = DateTime.Now,
                                Updator = Identity.CMSUser.Name,
                                UpdatorID = Identity.CMSUser.ID,
                                Status = Status.Normal
                            });
                        }
                        else
                        {
                            j++;
                        }
                    }
                    else
                    {
                        j++;
                    }
                }
                if (listBlank.Count > 0)
                {
                    await xhjBlankRecordRepo.InsertBatchAsync(listBlank);
                }
                return this.Json(new { IsSuccess = true, err = $"共{dt.Rows.Count}成功执行 {i} 条;重复{j}条" });
            }
            catch (Exception e)
            {
                return this.Json(new { IsSuccess = false, err = e.Message });
            }
        }

        /// <summary>
        /// 白名单列表
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="ParkID"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [MallPermission]
        public async Task<ActionResult> XHJBlankRecord(long MallID, long ParkID, int dataType)
        {
            if (!await ParkController.IsExsitsPark(MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.mallID = MallID;
            ViewBag.parkID = ParkID;
            ViewBag.dataType = dataType;
            return View();
        }

        /// <summary>
        /// 白名单列表
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="ParkID"></param>
        /// <param name="mobile"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> XHJBlankRecordView(long MallID, long ParkID, string mobile, int dataType, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var blankList = await xhjBlankRecordRepo.GetList(MallID, ParkID, mobile, dataType, pageIndex: pageIndex, pageSize: pageSize);
            var count = await xhjBlankRecordRepo.GetCount(MallID, ParkID, mobile, dataType);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.BlankList = blankList;
            ViewBag.pager = pager;
            ViewBag.pageSize = pageSize;
            return View();
        }

        /// <summary>
        /// 删除白名单手机号
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> DelteXHJBlankRecord(long mallID, string id, int dataType)
        {
            var flag = false;

            try
            {
                var entity = await xhjBlankRecordRepo.GetAsync(id);
                if (entity != null && entity.MallID != mallID)
                {
                    return Json(new { success = false, err = CommonBLL.GetErrorMallIDRoleText() });
                }
                entity.Status = Status.Deleted;
                entity.UpdateTime = DateTime.Now;
                entity.Updator = Identity.CMSUser.Name;
                entity.UpdatorID = Identity.CMSUser.ID;
                await xhjBlankRecordRepo.UpdateModelAsync(entity.ID, entity, entity.ToBsonDocument());

                flag = true;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        #endregion

        #endregion

        #region 标准权益后台核销

        static ParkMemberRightsRepo parkMemberRightsRepo = RepositoryContainer.Resolve<ParkMemberRightsRepo>();

        [CheckPermission(ParkPermission.MPParkMemberRightDeduct)]
        [MallPermission]
        public async Task<ActionResult> ParkMemberRightView(long mallID, long? ParkID)
        {
            if (ParkID.HasValue)
            {
                if (!await ParkController.IsExsitsPark(mallID, ParkID.Value))
                {
                    CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
                }
            }
            ViewBag.placeholder = GetPlaceHolder();
            ViewBag.MallID = mallID;
            ViewBag.ParkID = ParkID.HasValue ? ParkID.Value : 0;
            return View();
        }

        [CheckPermission(ParkPermission.MPParkMemberRightDeduct)]
        public async Task<ActionResult> ParkMemberRightListView(string plateNo, string mobile, int? status, DateTime? startTime, DateTime? endTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var count = await parkMemberRightsRepo.GetMPRightCount(Identity.MallID, plateNo?.ToUpper(), mobile, status, startTime, endTime);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.pager = pager;
            ViewBag.list = await parkMemberRightsRepo.GetMPRight(Identity.MallID, plateNo?.ToUpper(), mobile, status, startTime, endTime, pageIndex, pageSize);
            return View();
        }

        [CheckPermission(ParkPermission.MPParkMemberRightDeduct)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> DeductParkMemberRight(long mallID, long parkID, string plateNo, string mobile)
        {
            var flag = false;

            try
            {
                Entity.Park park = null;
                // 没传parkID,获取第一个正常的park
                if (parkID == 0)
                {
                    park = await parkRepo.GetParkModel(mallID);
                }
                else
                {
                    park = await parkRepo.GetAsync(x => x.ID == parkID);
                }
                if (park == null)
                {
                    CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
                }

                var entity = await parkMemberRightsRepo.GetAsync(x => x.MallID == mallID && x.Mobile == mobile && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date) && x.Status == Status.Freezed);
                if (entity != null)
                {
                    return Json(new { success = false, err = "该手机号没有可使用的权益", typeNum = 1 });
                }
                // 查询手机号是否存在用户会员
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = mallID,
                    Mobile = mobile
                });
                if (null == user || user.Code != 1 || user.Data == null)
                {
                    return Json(new { success = false, err = "该手机号尚未注册用户", typeNum = 1 });
                }
                MallCardCModel mallCardRes = null;
                //获取会员卡
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = mallID, UserID = user.Data.ID, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;

                var refID = mallCardRes != null ? mallCardRes.RefID : "";
                var cardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                var cardTitle = mallCardRes != null ? mallCardRes.CardTitle : "";
                var cardTypeID = mallCardRes != null ? (mallCardRes.CardTypeID.HasValue ? mallCardRes.CardTypeID.Value : 0) : 0;

                var parkMember = park.MemberRights.FirstOrDefault(x => x.CardTypeID == cardTypeID);
                if (parkMember == null)
                {
                    return Json(new { success = false, err = "该手机号所属会员等级无相关配置" });
                }
                //与之前的区别在于，这里不再重复取会员数据,同时不判断卡等级
                ParkMemberRight memberRight = new Entity.ParkMemberRight(mallID, user.Data.ID, mobile, refID, cardNo);
                memberRight.Right.MemberLevel = cardTitle;
                memberRight.Right.CardTypeID = cardTypeID;
                memberRight.Right.RightType = parkMember.RightType;
                memberRight.Right.MemberAmount = parkMember.MemberAmount;
                memberRight.Right.MemberTime = parkMember.MemberTime;
                memberRight.DeductType = 1;
                memberRight.PlateNo = plateNo;
                memberRight.DeductUserId = Identity.CMSUser.ID;
                memberRight.DeductUserName = Identity.CMSUser.Name;
                memberRight.Status = Status.Freezed;
                await parkMemberRightsRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);
                // 同时将已生成的C端的记录设置为删除
                await parkMemberRightsRepo.UpdateManyAsync(x => x.MallID == mallID && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date) && x.UID == user.Data.ID && x.Status == Status.Normal, x => x.Set(m => m.Status, Status.Deleted));

                flag = true;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }


        #endregion

        #region 崇邦集团下属四项目-防黑产优惠规则定制开发

        #region 描述
        //定制车场优惠规则

        //1.同一车牌每日且每月最多被X会员使用停车优惠（优惠类型包含积分和券）抵扣停车费，支持每日和每月叠加，支持手机号个数可配置，比如同一车牌每日最多1个手机号可使用停车优惠（优惠类型包含积分、券），且每月最多3个手机号可使用停车优惠（优惠类型包含积分、券）

        //2.此次定制涉及崇邦集团下属4个项目：桥国际商业广场，上滨生活广场，滨港商业中心，大宁国际商业广场，后续如其他项目切换猫酷停车缴费，该定制可免费上线
        #endregion


        public async Task<ActionResult> CBLimitDiscountEdit(long ParkID = 0)
        {
            if (ParkID != 0 && !await ParkController.IsExsitsPark(Identity.MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await dZCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = Identity.MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, ParkID);

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> CBLimitDiscountEditSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dZCommonRightSetRepo.GetAsync(model.ID);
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
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldEntity = entity.ToBsonDocument();
                    entity.CBMobileSet = model.CBMobileSet;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dZCommonRightSetRepo.UpdateAsync(x => x.ID == entity.ID, entity, oldEntity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dZCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 优惠规则每日上限

        public async Task<ActionResult> DayLimitDiscountEdit(long ParkID = 0)
        {
            if (ParkID != 0 && !await ParkController.IsExsitsPark(Identity.MallID, ParkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            var item = await dZCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == ParkID);
            ViewBag.model = item;
            ViewBag.MallID = Identity.MallID;
            ViewBag.ParkID = ParkID;
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, ParkID);

            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> DayLimitDiscountEditSave(string formData)
        {
            bool success = false;
            string err = "错误，操作失败！";

            DZCommonRightSet model = JsonConvert.DeserializeObject<DZCommonRightSet>(formData, settings);
            if (model != null)
            {
                if (model.ID > 0)
                {
                    var entity = await dZCommonRightSetRepo.GetAsync(model.ID);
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
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    var oldEntity = entity.ToBsonDocument();
                    entity.DayLimitSets = model.DayLimitSets;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dZCommonRightSetRepo.UpdateAsync(x => x.ID == entity.ID, entity, oldEntity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dZCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region  停车券,周月年为自然周月年限制

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> CouponCycleSet(long parkID)
        {
            if (!await ParkController.IsExsitsPark(Identity.MallID, parkID))
            {
                CommonBLL.GotoError(msg: Util.CommonBLL.GetErrorParkText());
            }
            ViewBag.parkDiscountSetting = await GetDiscountInfoWithConfig(Identity.MallID, parkID);
            DZCommonRightSet rightsSet = await dZCommonRightSetRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkID);
            ViewBag.rightsSet = rightsSet;

            ViewBag.mallID = Identity.MallID;
            ViewBag.parkID = parkID;
            return View();
        }

        /// <summary>
        ///  
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> CouponCycleSetSave(string formData)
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
                    var entity = await dZCommonRightSetRepo.GetAsync(model.ID);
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
                    entity.CycleLimitSetModel = model.CycleLimitSetModel;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdateID = Identity.CMSUser.CreatorID;
                    await dZCommonRightSetRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    model.CreateID = Identity.CMSUser.CreatorID;
                    await dZCommonRightSetRepo.InsertAsync(model);
                }
                success = true;
                err = "";
            }

            return Json(new { success = success, err = err });
        }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取可用并有后台配置的优惠项
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="ParkID"></param>
        /// <returns></returns>
        public static async Task<List<GetDiscountSettingListModel>> GetDiscountInfoWithConfig(long MallID, long ParkID)
        {
            List<GetDiscountSettingListModel> parkDiscountSetting = new List<GetDiscountSettingListModel>();
            try
            {
                //获取优惠配置列表,直接读库
                var discountlistT = await discountSettingRepo.GetListAsync(x => x.MallID == MallID && x.BusiType == 0 && x.BusiID == ParkID.ToString());
                if (discountlistT?.Count > 0)
                {
                    var listTs = discountlistT.Where(x => x.BackUrl != null && x.BackUrl != "" && x.IsOpen).OrderByDescending(x => x.SortWeight).ToList();
                    if (listTs?.Count > 0)
                    {
                        listTs.ForEach(itemT =>
                        {
                            parkDiscountSetting.Add(new GetDiscountSettingListModel()
                            {
                                IsStandard = itemT.IsStandard,
                                DiscountName = itemT.DiscountName,
                                QueryUrl = itemT.QueryUrl,
                                DeductUrl = itemT.DeductUrl,
                                RollbackUrl = itemT.RollbackUrl,
                                IsOpen = itemT.IsOpen,
                                OrderRecord = itemT.OrderRecord,
                                SortWeight = itemT.SortWeight,
                                BackUrl = itemT.BackUrl,
                                BusiType = itemT.BusiType,
                                BusiID = itemT.BusiID
                            });
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return parkDiscountSetting;
        }

        /// <summary>
        /// 获取后台配置优惠项
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="ParkID"></param>
        /// <returns></returns>
        public static async Task<List<GetDiscountSettingListModel>> GetDiscountInfo(long MallID, long ParkID)
        {
            List<GetDiscountSettingListModel> parkDiscountSetting = new List<GetDiscountSettingListModel>();
            try
            {
                //获取优惠配置列表,直接读库
                var discountlistT = await discountSettingRepo.GetListAsync(x => x.MallID == MallID && x.BusiType == 0 && x.BusiID == ParkID.ToString());
                if (discountlistT?.Count > 0)
                {
                    var listTs = discountlistT.OrderByDescending(x => x.SortWeight).ToList();
                    if (listTs?.Count > 0)
                    {
                        listTs.ForEach(itemT =>
                        {
                            parkDiscountSetting.Add(new GetDiscountSettingListModel()
                            {
                                IsStandard = itemT.IsStandard,
                                DiscountName = itemT.DiscountName,
                                QueryUrl = itemT.QueryUrl,
                                DeductUrl = itemT.DeductUrl,
                                RollbackUrl = itemT.RollbackUrl,
                                IsOpen = itemT.IsOpen,
                                OrderRecord = itemT.OrderRecord,
                                SortWeight = itemT.SortWeight,
                                BackUrl = itemT.BackUrl,
                                BusiType = itemT.BusiType,
                                BusiID = itemT.BusiID
                            });
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return parkDiscountSetting;
        }

        /// <summary>
        /// 获取会员卡信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<MemberCardConfigModel>> GetMemberCardInfo(long mallID)
        {
            List<MemberCardConfigModel> memberCardConfigList = new List<MemberCardConfigModel>();
            try
            {
                // 获取会员等级
                var memberCardConfigListT = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallID });
                if (memberCardConfigListT.Data != null)
                    memberCardConfigList = memberCardConfigListT.Data;
            }
            catch
            {
            }
            return memberCardConfigList;
        }
        #endregion
    }
}