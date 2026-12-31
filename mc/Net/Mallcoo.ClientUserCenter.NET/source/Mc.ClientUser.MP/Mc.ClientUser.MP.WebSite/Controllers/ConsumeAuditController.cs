using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System.Data;
using System.Web;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class ConsumeAuditController : BaseController
    {
        #region 自定义实体
        public class ConsBonusAuditCalculationResult
        {
            /// <summary>
            /// Code
            /// </summary>
            public int Code { get; set; }
            /// <summary>
            /// Message
            /// </summary>
            public string Message { get; set; }
            /// <summary>
            /// 消费积分历史记录
            /// </summary>
            public List<ConsBonusHistory> ConsBonusHistoryList { get; set; }
            /// <summary>
            /// 消费积分审计总数
            /// </summary>
            public long AuditCount { get; set; }
            /// <summary>
            /// 消费积分总数
            /// </summary>
            public long ConsBonusCount { get; set; }
            /// <summary>
            /// 变更总数(增加、减少或者不变的消费积分审计记录数量)
            /// </summary>
            public long ChangeCount { get; set; }
            //构造函数
            public ConsBonusAuditCalculationResult()
            {
                //默认为成功
                Code = 1;
            }
        }
        #endregion
        #region 仓储
        private ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static Mc.ClientUser.ESRepository.ConsBonusHistoryRepo_ES consBonusHistoryRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.ConsBonusHistoryRepo_ES>();
            }
        }
        private static ConsumeBonusAuditTaskRepo consumeBonusAuditTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBonusAuditTaskRepo>();
            }
        }
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static ConsumeBonusAuditRecordRepo consumeBonusAuditRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBonusAuditRecordRepo>();
            }
        }

        private static ConsBonusAuditBaseErrorTypeRepo consBonusAuditBaseErrorTypeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusAuditBaseErrorTypeRepo>();
            }
        }
        private static ConsBonusAuditErrorTypeConfigRepo consBonusAuditErrorTypeConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusAuditErrorTypeConfigRepo>();
            }
        }
        private static ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }
        private static ConsumePayRepo consumePayRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePayRepo>();
            }
        }

        private static ConsumePromotionRepo consumePromotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePromotionRepo>();
            }
        }
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 消费积分审计任务新增编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ConsumeBonusAuditTaskEdit)]
        public async Task<ActionResult> ConsumeBonusAuditTaskEdit(long? id,long mallID)
        {
            if (id.HasValue)
            {
                var consBonusAuditTask = await consumeBonusAuditTaskRepo.GetAsync(t => t.ID == id.Value && t.MallID== mallID);
                ViewBag.ConsumeBonusAuditTask = consBonusAuditTask;
            }

            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 消费积分审计任务新增编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusAuditTaskEdit)]
        public async Task<JsonResult> DoConsumeBonusAuditTaskEdit(string postData)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<ConsumeBonusAuditTask>(postData, settings);
                    
                    if (model.ID > 0)
                    {
                        //调用代理
                        var entity = await consumeBonusAuditTaskRepo.GetAsync(x => x.ID == model.ID);
                        //var oldentity = entity.ToBsonDocument();
                        if (entity == null)
                        {
                            return Json(new { success = false, err = "查找不到这笔消费积分审计任务单" });
                        }
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }
                        //修改的审计目标百分比与旧值相同不做修改操作
                        if (model.AuditTargetPercentage == entity.AuditTargetPercentage)
                        {
                            return Json(new { success = true });
                        }
                        //已审计百分比
                        var auditedPercentage = (double)Math.Floor(((decimal)entity.AuditedCount / entity.AuditCount) * 100) / 100 * entity.AuditTargetPercentage;
                        //已审计百分比大于等于审计目标百分比
                        if (auditedPercentage >= model.AuditTargetPercentage)
                        {
                            return Json(new { success = false, err = "修改的目标比例不能低于当前已审计比例" });
                        }
                        entity.AuditTargetPercentage = model.AuditTargetPercentage;
                        //消费积分审核任务需要审核的消费积分数据计算配置
                        var res = await ConsumeBonusAuditTaskCalculation(entity);
                        if (res.Code != 1)
                        {
                            return Json(new { success = false, err = res.Message });
                        }

                        model.ConsBonusCount = res.ConsBonusCount;
                        model.AuditCount = res.AuditCount;

                        await consumeBonusAuditTaskRepo.FindOneAndUpdateAsync(t => t.ID == entity.ID,
                            ConsumeBonusAuditTaskRepo.Update.Set(t => t.AuditTargetPercentage, model.AuditTargetPercentage)
                            .Set(t => t.ConsBonusCount, model.ConsBonusCount)
                            .Set(t => t.AuditCount, model.AuditCount)
                            .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                            .Set(t => t.Updator, Identity.CMSUser.Name)
                            .Set(t => t.UpdateTime, DateTime.Now));

                        //初始化消费积分审计记录
                        await InitConsumeBonusAuditRecord(model, true, res.ChangeCount, res.ConsBonusHistoryList);
                    }
                    else
                    {
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }
                        //消费积分审核任务需要审核的消费积分数据计算配置
                        var res = await ConsumeBonusAuditTaskCalculation(model);
                        if (res.Code != 1)
                        {
                            return Json(new { success = false, err = res.Message });
                        }

                        model.ConsBonusCount = res.ConsBonusCount;
                        model.AuditCount = res.AuditCount;
                        model.Updator = Identity.CMSUser.Name;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.UpdateTime = DateTime.Now;
                        model.Creator = Identity.CMSUser.Name;
                        model.CreatorID = Identity.CMSUser.ID;
                        model.CreateTime = DateTime.Now;
                        await consumeBonusAuditTaskRepo.InsertAsync(model);
                        //初始化消费积分审计记录
                        await InitConsumeBonusAuditRecord(model, false, res.ChangeCount, res.ConsBonusHistoryList);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }
        /// <summary>
        /// 根据ID获取消费积分审计任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetConsBonusAuditTaskByID(long id,long mallID)
        {
            var task = await consumeBonusAuditTaskRepo.GetAsync(t => t.ID == id && t.MallID== mallID && t.Status == Status.Normal);
            return Json(new { success = true, data = task });
        }
        /// <summary>
        /// 初始化消费积分审计记录
        /// </summary>
        /// <param name="task">消费积分审计任务</param>
        /// <param name="isUpdate">是否是修改操作</param>
        /// <param name="changeCount">变更数</param>
        /// <param name="consBonusHistoryList">消费积分历史记录集合</param>
        /// <returns></returns>
        private async Task InitConsumeBonusAuditRecord(ConsumeBonusAuditTask task, bool isUpdate, long changeCount, List<ConsBonusHistory> consBonusHistoryList)
        {
            if (task == null)
            {
                return;
            }
            //修改操作&&修改的总数等于零
            if (isUpdate && changeCount == 0)
            {
                return;
            }
            //新增操作&&需要新增的消费积分记录单数为零
            if (!isUpdate && consBonusHistoryList?.Count == 0)
            {
                return;
            }

            if (isUpdate)
            {
                //变更数量为减
                if (changeCount < 0)
                {
                    //待审计数量
                    var waitAuditCount = await consumeBonusAuditRecordRepo.CountAsync(t => t.TaskID == task.ID && t.AuditStatus == ConsumeBonusAuditStatus.WaitAudit && t.Status == Status.Normal);
                    //待审计数量为零或者待审计数量小于要减去的数量
                    if (waitAuditCount == 0 || waitAuditCount < Math.Abs(changeCount))
                    {
                        return;
                    }

                    var delList = await consumeBonusAuditRecordRepo.GetListAsync(filterExp: t => t.TaskID == task.ID && t.AuditStatus == ConsumeBonusAuditStatus.WaitAudit && t.Status == Status.Normal, sortExp: t => t.ID, sortType: SortType.Descending, limit: (int)Math.Abs(changeCount), includeFieldExp: t => new { t.ID });
                    var delIDList = delList.Select(t => t.ID).ToList();
                    await consumeBonusAuditRecordRepo.DeleteManyAsync(t => delIDList.Contains(t.ID));

                    //待审计数量
                    waitAuditCount = await consumeBonusAuditRecordRepo.CountAsync(t => t.TaskID == task.ID && t.AuditStatus == ConsumeBonusAuditStatus.WaitAudit && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    //删除后待审核的数量为0或者已审计的数量等于审计总数时直接设置为已完成
                    if (waitAuditCount == 0 || task.AuditedCount == task.AuditCount)
                    {
                        //修改消费积分审计任务
                        await consumeBonusAuditTaskRepo.FindOneAndUpdateAsync(t => t.ID == task.ID,
                            ConsumeBonusAuditTaskRepo.Update
                            .Set(t => t.TaskCompleteTime, DateTime.Now)
                            .Set(t => t.TaskStatus, ConsumeBonusAuditTaskStatus.Completed)
                            .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                             .Set(t => t.Updator, Identity.CMSUser.Name)
                             .Set(t => t.UpdateTime, DateTime.Now));
                    }
                    return;
                }
                else //变更数量为加
                {
                    var consBonusIDList = consBonusHistoryList.Select(t => t.ID).ToList();
                    //存在于消费积分审计记录单的消费积分记录
                    var existConsList = await consumeBonusAuditRecordRepo.GetListAsync(t => t.TaskID == task.ID && consBonusIDList.Contains(t.ConsBonusHistoryID) && t.Status == Status.Normal, includeFieldExp: t => new { t.ConsBonusHistoryID });
                    var existConsIDList = existConsList.Select(t => t.ConsBonusHistoryID).ToList();
                    //排除重复的消费积分记录
                    consBonusHistoryList = consBonusHistoryList.Where(t => !existConsIDList.Contains(t.ID)).Take((int)changeCount).ToList();
                }
            }

            List<ConsumeBonusAuditRecord> auditRecordList = new List<ConsumeBonusAuditRecord>();
            foreach (var cons in consBonusHistoryList)
            {
                ConsumeBonusAuditRecord auditRecord = new ConsumeBonusAuditRecord()
                {
                    MallID = task.MallID,
                    TaskID = task.ID,
                    ConsBonusHistoryID = cons.ID,
                    UserID = cons.UserID,
                    UserName = cons.UserName,
                    CardNo = cons.CardNo,
                    Mobile = cons.Mobile,
                    CardTypeID = cons.CardTypeID,
                    TradeTime = cons.TradeTime,
                    BonusTime = cons.CreateTime,
                    ConsBonusOrigin = cons.ConsBonusOrigin,
                    Bonus = cons.Bonus,
                    Amount = cons.Amount,
                    ShopID = cons.ShopID,
                    ShopName = cons.ShopName,
                    TradeSerialNo = cons.TradeSerialNo,
                    DeviceID = cons.DeviceID,
                    Desc = cons.Desc,
                    PayType = cons.PayType,
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name,
                };

                auditRecordList.Add(auditRecord);
                if (auditRecordList.Count >= 10000)
                {
                    await consumeBonusAuditRecordRepo.InsertBatchAsync(auditRecordList);
                    auditRecordList.Clear();
                }
            }

            if (auditRecordList.Count > 0)
            {
                await consumeBonusAuditRecordRepo.InsertBatchAsync(auditRecordList);
                auditRecordList.Clear();
            }
        }

        /// <summary>
        /// 消费积分审计任务需要审核的消费积分数据配置
        /// </summary>
        /// <returns></returns>
        private async Task<ConsBonusAuditCalculationResult> ConsumeBonusAuditTaskCalculation(ConsumeBonusAuditTask task)
        {
            ConsBonusAuditCalculationResult res = new ConsBonusAuditCalculationResult();
            if (task == null)
            {
                res.Code = -1;
                res.Message = "消费积分审计任务单不存在";
                return res;
            }

            //根据相关条件获取消费积分历史数据数量
            var data = await consBonusHistoryRepoEs.GetAuditList(task.MallID, task.BonusStartTime, task.BonusEndTime, task.ConsumeStartTime, task.ConsumeEndTime, task.MaxAmount, task.MinAmount, task.MaxBonus, task.MinBonus, task.ConsBonusOriginList, task.ShopIDList, 1, null);
            var count = data.Item2;
            if (count == 0)
            {
                res.Code = 2;
                res.Message = "很抱歉，您选中的审计范围太小，暂无法创建审计任务！";
                return res;
            }

            //消费积分单数量大于100000
            //if (count > 100000)
            //{
            //    res.Code = 3;
            //    res.Message = "很抱歉，您选中的审计消费积分大于100000，暂无法创建审计任务！";
            //    return res;
            //}
            //消费积分单数量大于100000
            if (count > 300000)
            {
                res.Code = 3;
                res.Message = "审计任务最大抽样范围不可超过30w条";
                return res;
            }

            //审核的消费积分历史总数大于10w
            var auditSumNum = Convert.ToInt32(Math.Floor(Convert.ToDouble(count) / 100 * task.AuditTargetPercentage));
            if (auditSumNum > 100000)
            {
                res.Code = 3;
                res.Message = "审计任务最大可包含10w条消费积分记录";
                return res;
            }

            ///审核的消费积分历史总数
            var auditConsumeSumNum = 0;
            var changeCount = 0;
            if (task.ID > 0)
            {
                var auditTask = await consumeBonusAuditTaskRepo.GetAsync(t => t.ID == task.ID && t.Status == Status.Normal);
                if (auditTask == null)
                {
                    res.Code = -1;
                    res.Message = "查找不到这笔消费积分审计任务单";
                    return res;
                }

                //审核的消费积分历史总数
                auditConsumeSumNum = Convert.ToInt32(Math.Floor(Convert.ToDouble(auditTask.ConsBonusCount) / 100 * task.AuditTargetPercentage));
                changeCount = Convert.ToInt32(auditConsumeSumNum - auditTask.AuditCount);

                //消费积分审计记录单的数量减少或者不变
                if (changeCount <= 0)
                {
                    res.ConsBonusCount = auditTask.ConsBonusCount;
                    res.AuditCount = auditConsumeSumNum;
                    res.ChangeCount = changeCount;
                    return res;
                }
            }

            //分页数
            int pageSize = 2000;
            int pageCount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pageSize));
            List<ConsBonusHistory> list;
            //根据相关条件获取消费积分历史数据分页获取
            var dataList = await consBonusHistoryRepoEs.GetAuditList(task.MallID, task.BonusStartTime, task.BonusEndTime, task.ConsumeStartTime, task.ConsumeEndTime, task.MaxAmount, task.MinAmount, task.MaxBonus, task.MinBonus, task.ConsBonusOriginList, task.ShopIDList, pageSize, null);
            list = dataList.Item1;
            if (list == null || list.Count == 0)
            {
                res.Code = 2;
                res.Message = "很抱歉，您选中的审计范围太小，暂无法创建审计任务！";
                return res;
            }
            //查询到的数据数大于等于分页数
            if (list.Count >= pageSize)
            {
                var tempId = list[list.Count - 1].ID;
                for (int i = 1; i < pageCount; i++)
                {
                    //根据相关条件获取消费积分历史数据分页获取
                    var _dataList = await consBonusHistoryRepoEs.GetAuditList(task.MallID, task.BonusStartTime, task.BonusEndTime, task.ConsumeStartTime, task.ConsumeEndTime, task.MaxAmount, task.MinAmount, task.MaxBonus, task.MinBonus, task.ConsBonusOriginList, task.ShopIDList, pageSize, tempId);
                    var _list = _dataList.Item1;
                    if (_list == null || _list.Count == 0)
                    {
                        break;
                    }
                    list.AddRange(_list);
                    tempId = _list[_list.Count - 1].ID;
                }
            }

            //添加一个连续有序的集合
            SortedList<long, ConsBonusHistory> sList = new SortedList<long, ConsBonusHistory>();
            //最终结果集合(消费积分记录ID集合)
            List<ConsBonusHistory> finalDataList = new List<ConsBonusHistory>();
            //配置的审计百分比为100%直接赋值
            if (task.AuditTargetPercentage == 100)
            {
                finalDataList = list;
                auditConsumeSumNum = list.Count;
            }
            else
            {
                var index = 1;
                foreach (var item in list)
                {
                    sList.Add(index, item);
                    index++;
                }
            }

            //最终结果没有数据时计算
            if (finalDataList.Count == 0)
            {
                //审核的消费积分历史总数
                auditConsumeSumNum = Convert.ToInt32(Math.Floor(Convert.ToDouble(count) / 100 * task.AuditTargetPercentage));
                //需要审核的消费数量小于等于零
                if (auditConsumeSumNum <= 0)
                {
                    res.Code = 2;
                    res.Message = "很抱歉，您选中的审计范围太小，暂无法创建审计任务！";
                    return res;
                }
                //分组数
                var groupNum = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(100) / task.AuditTargetPercentage));
                //每个组的数据数(根据需要审核的总数)
                var subGroupNum = Convert.ToInt32(Math.Floor(Convert.ToDouble(auditConsumeSumNum) / groupNum));
                //每组的总数据数(根据总数)
                var groupSumNum = Convert.ToInt32(Math.Floor(Convert.ToDouble(count) / groupNum));

                //最小随机数值
                int minValue = 1;
                //最大随机数值
                int maxValue = groupSumNum;
                List<long> finalDataIDList = new List<long>();
                for (int i = 0; i < groupNum; i++)
                {
                    //最终结果数量等于"审核的消费积分历史总数"直接跳出循环
                    if (finalDataIDList.Count == auditConsumeSumNum)
                    {
                        break;
                    }
                    //随机数
                    Random random = new Random();
                    //循环次数
                    var forNum = 0;
                    //循环次数小于"每个组的数据数(根据需要审核的总数)"
                    while (forNum < subGroupNum)
                    {
                        //最终结果数量等于"审核的消费积分历史总数"直接跳出循环
                        if (finalDataIDList.Count == auditConsumeSumNum)
                        {
                            break;
                        }
                        //随机数
                        long rdValue = random.Next(minValue, maxValue);
                        //去重 不在集合中的随机数才会添加
                        if (!finalDataIDList.Contains(rdValue))
                        {
                            finalDataIDList.Add(rdValue);
                            forNum++;
                        }
                    }
                    //最小最大随机数范围递增
                    minValue = maxValue;
                    maxValue = maxValue + groupSumNum;
                }

                //最终算出来的数据量小于"审核的消费积分历史总数"继续补充
                while (finalDataIDList.Count < auditConsumeSumNum)
                {
                    //随机数
                    Random random = new Random();
                    //随机数
                    long rdValue = random.Next(1, sList.Count);
                    //去重 不在集合中的随机数才会添加
                    if (!finalDataIDList.Contains(rdValue))
                    {
                        finalDataIDList.Add(rdValue);
                    }
                }

                finalDataList = sList.Where(t => finalDataIDList.Contains(t.Key)).Select(t => t.Value).ToList();
            }

            res.ConsBonusHistoryList = finalDataList;
            //由于计算取舍差异所以审计总值改为消费积分记录数
            res.AuditCount = auditConsumeSumNum;
            res.ConsBonusCount = count;
            res.ChangeCount = changeCount;
            return res;
        }

        #region 消费积分审计商户
        /// <summary>
        /// 动态生成消费积分审计商户列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ConsumeBonusAuditShopList(long? id, long mallID)
        {
            string myShopIDs = "";

            List<Shop> list = new List<Shop>();
            list = await shopRepo.GetShopList(mallID, null);

            if (id.HasValue && id.Value > 0)
            {
                var cons = await consumeBonusAuditTaskRepo.GetAsync(t => t.ID == id.Value && t.MallID==mallID);
                if (cons != null && cons.ShopIDList?.Count > 0)
                {
                    cons.ShopIDList.ForEach(t => myShopIDs += t.ToString() + ",");
                    if (myShopIDs.Length > 0)
                    {
                        myShopIDs = myShopIDs.Substring(0, myShopIDs.Length - 1);
                    }
                }
            }

            //独有业态
            List<MallCommercialTypeViewModel> MCList = new List<MallCommercialTypeViewModel>();
            List<ShopViewModel> SList = new List<ShopViewModel>();
            //通过一级业态ID分组
            var query = list.GroupBy(p => p.CommercialTypeID);

            //循环取得分组后的业态数据
            foreach (var item in query)
            {
                MCList.Add(new MallCommercialTypeViewModel() { ID = item.ToList()[0].CommercialTypeID, ParentId = 0, Name = item.ToList()[0].CommercialTypeName });
            }

            int forNum = 0;
            //循环生成传输实体
            foreach (var item in list)
            {
                if (!id.HasValue || id.Value == 0)
                {
                    if (forNum != 0 && myShopIDs.Length > 0)
                    {
                        myShopIDs += ",";
                    }
                    myShopIDs += item.ID;
                    forNum++;
                }

                SList.Add(new ShopViewModel() { ID = item.ID, Name = item.Name, Logo = item.Logo, MCT = new MallCommercialTypeViewModel() { ID = item.CommercialTypeID, Name = item.CommercialTypeName, ParentId = 0 } });
            }

            return Json(new { success = true, data = SList, data2 = MCList, data3 = myShopIDs });
        }
        #endregion

        /// <summary>
        /// 消费积分审计任务列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ConsumeBonusAuditTaskList)]
        public ActionResult ConsumeBonusAuditTaskList()
        {
            ViewBag.MallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 消费积分审计任务列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ConsumeBonusAuditTaskList)]
        public async Task<ActionResult> ConsumeBonusAuditTaskListView(long? mallID, string taskName, Enum.ConsumeBonusAuditTaskStatus? taskStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            mallID = Identity.MallID;
            if (!mallID.HasValue || mallID.Value == 0)
            {
                return View();
            }

            var list = await consumeBonusAuditTaskRepo.GetList(mallID, taskName, taskStatus, pageIndex, pageSize);
            var count = await consumeBonusAuditTaskRepo.GetCount(mallID, taskName, taskStatus);

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 消费积分审计
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ConsumeBonusAudit)]
        public async Task<ActionResult> ConsumeBonusAudit(long? mallID, long taskID)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }

            var consBonusAuditTask = await consumeBonusAuditTaskRepo.GetAsync(t => t.ID == taskID && t.MallID == mallID.Value && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (consBonusAuditTask == null)
            {
                return Util.CommonBLL.GotoError(1, "消费积分审计任务不存在");
            }
            if (consBonusAuditTask.TaskStatus == ConsumeBonusAuditTaskStatus.Completed)
            {
                return Redirect(WebConfig.SiteDomain_Current + "/ConsumeAudit/ConsumeBonusAuditComplete?mallID=" + mallID + "&taskID=" + taskID);
                //TODO 跳转到完成提示页
                //Util.CommonBLL.GotoError(1, "消费积分审计任务已完成");
            }

            //解锁当前任务所以锁定超时的记录数据(10分钟)
            await consumeBonusAuditRecordRepo.UpdateManyAsync(t => t.TaskID == taskID
            && t.AuditStatus == ConsumeBonusAuditStatus.WaitAudit
            && t.Status == Status.Normal
            && t.IsLock
            && t.LockTime <= DateTime.Now.AddMinutes(-10), ConsumeBonusAuditRecordRepo.Update
            .Set(t => t.IsLock, false)
            .Set(t => t.LockPeopleID, 0)
            .Set(t => t.LockPeopleor, "")
            .Set(t => t.LockTime, null)
            .Set(t => t.UpdatorID, Identity.CMSUser.ID)
            .Set(t => t.Updator, Identity.CMSUser.Name)
            .Set(t => t.UpdateTime, DateTime.Now));

            //查询锁定的消费积分审计记录单
            var record = await consumeBonusAuditRecordRepo.GetAsync(t => t.TaskID == taskID
            && t.AuditStatus == ConsumeBonusAuditStatus.WaitAudit
            && t.Status == Status.Normal
            && t.IsLock
            && t.LockPeopleID == Identity.CMSUser.ID);

            if (record == null)
            {
                //分配消费积分审计记录单
                record = await consumeBonusAuditRecordRepo.FindOneAndUpdateAsync(t => t.TaskID == taskID
              && t.AuditStatus == ConsumeBonusAuditStatus.WaitAudit
              && t.Status == Status.Normal
              && !t.IsLock,
              ConsumeBonusAuditRecordRepo.Update
              .Set(t => t.IsLock, true)
              .Set(t => t.LockPeopleID, Identity.CMSUser.ID)
              .Set(t => t.LockPeopleor, Identity.CMSUser.Name)
              .Set(t => t.LockTime, DateTime.Now)
              .Set(t => t.UpdatorID, Identity.CMSUser.ID)
            .Set(t => t.Updator, Identity.CMSUser.Name)
            .Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

            }

            if (record == null)
            {
                return Redirect(WebConfig.SiteDomain_Current + "/ConsumeAudit/ConsumeBonusAuditComplete?mallID=" + mallID + "&taskID=" + taskID);
                //TODO 跳转到完成页面
                //Util.CommonBLL.GotoError(1, "没有消费积分审计任务的审计记录");
            }

            //查询消费积分记录数据
            var consBonus = await consBonusHistoryRepo.GetAsync(t => t.ID == record.ConsBonusHistoryID);
            if (consBonus != null)
            {
                //消费积分记录相关消费信息
                var consume = await consumeRepo.GetAsync(t => t.MallID == mallID && t.TradeID == consBonus.TradeID);
                var consumePayList = await consumePayRepo.GetListAsync(t => t.TradeID == consBonus.TradeID && t.MallID == mallID);
                var consumePromotionList = await consumePromotionRepo.GetListAsync(t => t.TradeID == consBonus.TradeID && t.MallID == mallID);
                if (consume != null)
                {
                    record.ConsumePhotoList = consume.ConsumePhotoList;
                    record.OrderTotalAmount = consume.TotalAmount;
                    record.PromotionTotalAmount = consume.PromotionAmount;
                    long refid = 0;
                    //消费表上小票图片为空
                    //&&消费积分来源是客服台积分或者拍照积分
                    //&&RefID有值能转换
                    if ((consume.ConsumePhotoList == null || consume.ConsumePhotoList.Count == 0)
                        && (consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord || consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                        && !string.IsNullOrEmpty(consume.RefID)
                        && long.TryParse(consume.RefID, out refid))
                    {
                        //查询客服台积分表获取小票集合
                        if (consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord)
                        {
                            var csTicketBonus = await csTicketBonusRepo.GetAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID);
                            if (csTicketBonus != null && csTicketBonus.CsTicketPhotoList?.Count > 0)
                            {
                                record.ConsumePhotoList = csTicketBonus.CsTicketPhotoList;
                            }
                        }
                        //查询拍照积分表获取小票集合
                        else if (consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                        {
                            var posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == refid);
                            if (posTicketBonus != null && posTicketBonus.PosTicketPhotoList?.Count > 0)
                            {
                                record.ConsumePhotoList = new List<string>();
                                foreach (var posPhoto in posTicketBonus.PosTicketPhotoList)
                                {
                                    record.ConsumePhotoList.Add("sp_mall/" + posPhoto);
                                }
                            }
                        }
                    }
                }
                if (consumePayList?.Count > 0)
                {
                    record.ConsumePayList = new List<ConsumePayModel>();
                    foreach (var item in consumePayList)
                    {
                        record.ConsumePayList.Add(new ConsumePayModel()
                        {
                            PayType = item.PayType,
                            Amount = item.Amount,
                            PayNo = item.PayNo
                        });
                    }
                }
                if (consumePromotionList?.Count > 0)
                {
                    record.ConsumePromotionList = new List<ConsumePromotionModel>();
                    foreach (var item in consumePromotionList)
                    {
                        record.ConsumePromotionList.Add(new ConsumePromotionModel()
                        {
                            PromotionType = item.PromotionType,
                            Amount = item.Amount,
                            Desc = item.Desc
                        });
                    }
                }
            }
            var consBonusAuditErrorTypeList = await consBonusAuditErrorTypeConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
            ViewBag.ConsBonusAuditErrorTypeList = consBonusAuditErrorTypeList;
            //当天审核单数
            DateTime currentTime = DateTime.Now;
            var auditCount = await consumeBonusAuditRecordRepo.CountAsync(t => t.MallID == mallID && t.TaskID == taskID && t.AuditStatus == ConsumeBonusAuditStatus.Audited && t.LockPeopleID == Identity.CMSUser.ID && t.LockTime >= currentTime.Date && t.LockTime <= currentTime, readPreference: ReadPreference.PrimaryPreferred);
            ViewBag.AuditCount = auditCount;
            ViewBag.ConsumeBonusAuditRecord = record;
            ViewBag.ConsumeBonusAuditTask = consBonusAuditTask;
            ViewBag.mallID = Identity.MallID;
            ViewBag.CurrentUser = Identity.CMSUser.Name;
            return View();
        }

        /// <summary>
        /// 消费积分审计
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusAudit)]
        public async Task<JsonResult> DoConsumeBonusAudit(string postData)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<ConsumeBonusAuditRecord>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                    if (model.ID > 0)
                    {
                        //调用代理
                        var entity = await consumeBonusAuditRecordRepo.GetAsync(x => x.ID == model.ID && x.Status == Status.Normal);
                        if (entity == null)
                        {
                            return Json(new { success = false, err = "查找不到这笔消费积分审计记录单" });
                        }
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }
                        if (entity.AuditStatus == ConsumeBonusAuditStatus.Audited)
                        {
                            return Json(new { success = false, err = "当前这笔消费审计记录单已被处理" });
                        }
                        var consTask = await consumeBonusAuditTaskRepo.GetAsync(t => t.ID == entity.TaskID);
                        if (consTask == null)
                        {
                            //Util.CommonBLL.GotoError(1, "消费积分审计任务不存在");
                            return Json(new { success = false, err = "消费积分审计任务不存在" });
                        }
                        if (consTask.TaskStatus == ConsumeBonusAuditTaskStatus.Completed)
                        {
                            return Json(new { success = false, isGotoComplate = true, err = "消费积分审计任务已完成" });
                            //TODO 跳转到完成提示页
                            //Util.CommonBLL.GotoError(1, "消费积分审计任务已完成");
                        }

                        model.ShopIsEqual = model.AuditShopID.HasValue && model.AuditShopID.Value > 0 && entity.ShopID != model.AuditShopID ? false : true;
                        model.TradeTimeIsEqual = model.AuditTradeTime.HasValue && model.AuditTradeTime.Value > DateTime.MinValue && entity.TradeTime != model.AuditTradeTime ? false : true;
                        model.AmountIsEqual = model.AuditAmount > 0 && entity.Amount != model.AuditAmount ? false : true;
                        model.TradeSerialNoIsEqual = !string.IsNullOrEmpty(model.AuditTradeSerialNo) && entity.TradeSerialNo != model.AuditTradeSerialNo ? false : true;
                        var auditResult = ConsumeBonusAuditResult.NoPass;
                        if (model.ShopIsEqual
                            && model.TradeTimeIsEqual
                            && model.AmountIsEqual
                            && model.TradeSerialNoIsEqual
                            && (model.AuditErrorTypeNameList == null || model.AuditErrorTypeNameList.Count == 0))
                        {
                            auditResult = ConsumeBonusAuditResult.Pass;
                        }
                        await consumeBonusAuditRecordRepo.FindOneAndUpdateAsync(t => t.ID == entity.ID,
                             ConsumeBonusAuditRecordRepo.Update
                             .Set(t => t.AuditStatus, ConsumeBonusAuditStatus.Audited)
                             .Set(t => t.ShopIsEqual, model.ShopIsEqual)
                             .Set(t => t.AuditShopID, model.AuditShopID)
                             .Set(t => t.AuditShopName, model.AuditShopName)
                             .Set(t => t.TradeTimeIsEqual, model.TradeTimeIsEqual)
                             .Set(t => t.AuditTradeTime, model.AuditTradeTime)
                             .Set(t => t.AmountIsEqual, model.AmountIsEqual)
                             .Set(t => t.AuditAmount, model.AuditAmount)
                             .Set(t => t.TradeSerialNoIsEqual, model.TradeSerialNoIsEqual)
                             .Set(t => t.AuditTradeSerialNo, model.AuditTradeSerialNo)
                             .Set(t => t.AuditErrorTypeNameList, model.AuditErrorTypeNameList)
                             .Set(t => t.ConsumePayList, model.ConsumePayList)
                             .Set(t => t.ConsumePromotionList, model.ConsumePromotionList)
                             .Set(t => t.ConsumePhotoList, model.ConsumePhotoList)
                             .Set(t => t.AuditorID, Identity.CMSUser.ID)
                             .Set(t => t.Auditor, Identity.CMSUser.Name)
                             .Set(t => t.AuditTime, DateTime.Now)
                             .Set(t => t.AuditResult, auditResult)
                             .Set(t => t.AuditorID, Identity.CMSUser.ID)
                             .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                             .Set(t => t.Updator, Identity.CMSUser.Name)
                             .Set(t => t.UpdateTime, DateTime.Now));

                        DateTime? taskCompleteTime = null;
                        var taskStatus = ConsumeBonusAuditTaskStatus.Processing;
                        //已审计消费积分审计记录数+1等于审计总数修改为已完成
                        if (consTask.AuditCount == consTask.AuditedCount + 1)
                        {
                            taskStatus = ConsumeBonusAuditTaskStatus.Completed;
                            taskCompleteTime = DateTime.Now;
                        }
                        //修改消费积分审计任务
                        await consumeBonusAuditTaskRepo.FindOneAndUpdateAsync(t => t.ID == entity.TaskID,
                            ConsumeBonusAuditTaskRepo.Update
                            .Inc(t => t.AuditedCount, 1)
                            .Set(t => t.TaskCompleteTime, taskCompleteTime)
                            .Set(t => t.TaskStatus, taskStatus)
                            .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                             .Set(t => t.Updator, Identity.CMSUser.Name)
                             .Set(t => t.UpdateTime, DateTime.Now));
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }
        /// <summary>
        /// 退出消费积分审计
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusAudit)]
        public async Task<JsonResult> ReturnConsumeBonusAudit(long id, long mallID)
        {

            var record = await consumeBonusAuditRecordRepo.FindOneAndUpdateAsync(t => t.ID == id &&t.MallID==mallID
            && t.AuditStatus == ConsumeBonusAuditStatus.WaitAudit && t.Status == Status.Normal,
                     ConsumeBonusAuditRecordRepo.Update.Set(t => t.IsLock, false)
                     .Set(t => t.LockPeopleID, 0)
                     .Set(t => t.LockPeopleor, "")
                     .Set(t => t.LockTime, null)
                     .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                     .Set(t => t.Updator, Identity.CMSUser.Name)
                     .Set(t => t.UpdateTime, DateTime.Now));

            if (record == null)
            {
                return Json(new { success = false, e = "你当前消费积分的审计任务已被处理！" });
            }

            return Json(new { success = true });
        }
        /// <summary>
        /// 消费积分审计完成页
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> ConsumeBonusAuditComplete(long? mallID, long taskID)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }

            var consBonusAuditTask = await consumeBonusAuditTaskRepo.GetAsync(t => t.ID == taskID && t.MallID == mallID.Value && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (consBonusAuditTask == null)
            {
                return Util.CommonBLL.GotoError(1, "消费积分审计任务不存在");
            }

            //当天审核单数
            DateTime currentTime = DateTime.Now;
            var auditCount = await consumeBonusAuditRecordRepo.CountAsync(t => t.MallID == mallID && t.TaskID == taskID && t.AuditStatus == ConsumeBonusAuditStatus.Audited && t.LockPeopleID == Identity.CMSUser.ID && t.LockTime >= currentTime.Date && t.LockTime <= currentTime, readPreference: ReadPreference.PrimaryPreferred);
            ViewBag.ConsumeBonusAuditTask = consBonusAuditTask;
            ViewBag.AuditCount = auditCount;
            ViewBag.mallID = Identity.MallID;
            ViewBag.CurrentUser = Identity.CMSUser.Name;
            return View();
        }
        /// <summary>
        /// 消费积分审计记录列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ConsumeBonusAuditRecordList)]
        public async Task<ActionResult> ConsumeBonusAuditRecordList(long taskID,long mallID)
        {
            var task = await consumeBonusAuditTaskRepo.GetAsync(t => t.ID == taskID && t.MallID == mallID && t.Status == Status.Normal);
            if (task != null)
            {
                //获取商场商户信息
                var shopList = await shopRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                if (shopList?.Count > 0)
                {
                    //消费积分审计任务审计商户集合
                    if (task.ShopIDList?.Count > 0)
                    {
                        var canAuditShopList = shopList.Where(t => task.ShopIDList.Contains(t.ID)).ToList();
                        ViewBag.CanAuditShopList = canAuditShopList;
                        var noAuditShopList = shopList.Where(t => !task.ShopIDList.Contains(t.ID)).ToList();
                        ViewBag.NoAuditShopList = noAuditShopList;
                    }
                    else
                    {
                        ViewBag.NoAuditShopList = shopList;
                    }
                }
            }
            ViewBag.ConsumeBonusAuditTask = task;
            ViewBag.MallID = mallID;
            return View();
        }

        /// <summary>
        /// 消费积分审计记录列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ConsumeBonusAuditRecordList)]
        public async Task<ActionResult> ConsumeBonusAuditRecordListView(long? mallID, long? taskID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            mallID = Identity.MallID;
            if (!mallID.HasValue || mallID.Value == 0)
            {
                return View();
            }

            var list = await consumeBonusAuditRecordRepo.GetList(mallID, taskID, pageIndex, pageSize);
            var count = await consumeBonusAuditRecordRepo.GetCount(mallID, taskID);

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;

            return View();
        }
        /// <summary>
        /// 消费积分审计记录列表导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="taskID"></param>
        /// <param name="exportCount"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ConsumeBonusAuditRecordListExcel)]
        public async Task<JsonResult> ConsBonusAuditRecordExpor(long? mallID, long? taskID, int exportCount = 200000)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }

            var count = await consumeBonusAuditRecordRepo.GetCount(mallID, taskID);
            if (count == 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

            var search = new
            {
                MallID = mallID,
                TaskID = taskID
            };

            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = Identity.MallID;
            exportexcel.ExportExcelType = ExportExcelType.ConsBonusAuditRecordList;
            exportexcel.FilterExp = search.ToJson();
            exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportexcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportexcel);

            try
            {
                int pageSize = 2000;
                int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pageSize));

                DataTable filedt = new DataTable();

                var list = await consumeBonusAuditRecordRepo.GetListExport(mallID, taskID, pageSize, null);

                if (list != null && list.Count > 0)
                {
                    //导出Excel文件
                    var title = "消费积分审计记录列表";
                    DateTime dt = DateTime.Now;
                    string filePath = Request.GetServerMapPath("~/Temp/ConsumeBonusAuditRecord/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

                    if (list.Count < pageSize)
                    {
                        string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetConsBonusAuditRecordDataTable(list), filePath, fileName);
                    }
                    else
                    {
                        var firstdt = DownExcelBLL.GetConsBonusAuditRecordDataTable(list);
                        filedt.Merge(firstdt);
                        var tempid = list[list.Count - 1].ID;
                        int fileindex = 1;
                        for (int i = 1; i < pagecount; i++)
                        {

                            var _list = await consumeBonusAuditRecordRepo.GetListExport(mallID, taskID, pageSize, tempid);

                            if (_list != null && _list.Count() > 0)
                            {
                                tempid = _list[_list.Count() - 1].ID;
                                var tempdt = DownExcelBLL.GetConsBonusAuditRecordDataTable(_list);
                                filedt.Merge(tempdt);

                                if (filedt.Rows.Count == exportCount)
                                {
                                    string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                    fileindex++;
                                    filedt.Clear();
                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                        if (filedt.Rows.Count > 0)
                        {
                            string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                            filedt.Clear();
                        }
                    }
                    if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                    {
                        string errStr = "";
                        bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/ConsumeBonusAuditRecord/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                        if (!issure)
                        {
                            var itemDesc = "压缩文件出错";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //删除临时导出目录
                        if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                        {
                            System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                        }

                        var path = Request.GetServerMapPath("~/Temp/ConsumeBonusAuditRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                        //var dpath = "ConsumeBonusAuditRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                        //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                        var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                        var uploadUrl = WebConfig.Site_Upload;
                        //var ossUrl = WebConfig.Site_Oss;
                        var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "ConsumeBonusAuditRecord", path);
                        if (System.IO.File.Exists(path))
                        {
                            System.IO.File.Delete(path);
                        }
                        if (string.IsNullOrEmpty(uploadResult.Item1))
                        {
                            //修改下载地址以及状态
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                            .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                            .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        }
                        else
                        {
                            //修改下载地址以及状态
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                            .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                            .Set(x => x.Desc, "文件上传OSS失败"));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //if (isFlag)
                        //{
                        //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
                        //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                        //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        //}
                        //else
                        //{
                        //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                        //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        //}
                    }
                    else
                    {
                        var itemDesc = "生成失败，异常原因：【服务器异常】";
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                else
                {
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            catch (Exception ex)
            {
                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            }
        }
        /// <summary>
        /// 获取商场消费积分审计错误类型集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>

        public async Task<JsonResult> GetConsBonusAuditErrorTypeList(long mallID)
        {
            var list = await consBonusAuditErrorTypeConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
            if (list == null || list.Count == 0)
            {
                var baseList = await consBonusAuditBaseErrorTypeRepo.GetListAsync();
                if (baseList?.Count > 0)
                {
                    list = new List<ConsBonusAuditErrorTypeConfig>();
                    foreach (var item in baseList)
                    {
                        list.Add(new ConsBonusAuditErrorTypeConfig()
                        {
                            Name = item.Name,
                            IsBase = true
                        });
                    }
                }
            }

            return Json(new { success = true, data = list });
        }
        /// <summary>
        /// 消费积分审计错误类型新增编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="errorTypeData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ConsBonusAuditErrorTypeEdit)]
        public async Task<JsonResult> DoConsBonusAuditErrorTypeEdit(long mallID, string errorTypeData)
        {
            try
            {
                if (mallID <= 0)
                {
                    return Json(new { success = false, err = "商场信息错误" });
                }

                if (!string.IsNullOrEmpty(errorTypeData))
                {
                    var errorTypeList = JsonConvert.DeserializeObject<List<ConsBonusAuditErrorTypeConfig>>(errorTypeData, settings);
                    if (errorTypeList?.Count > 0)
                    {
                        var updateList = errorTypeList.Where(t => t.ID > 0).ToList();
                        var insertList = errorTypeList.Where(t => t.ID == 0).ToList();

                        if (updateList != null && updateList.Count > 0)
                        {
                            var updateIDList = updateList.Select(t => t.ID).ToList();
                            await consBonusAuditErrorTypeConfigRepo.DeleteManyAsync(t => t.MallID == mallID && !updateIDList.Contains(t.ID) && t.Status == Status.Normal);
                            foreach (var item in updateList)
                            {
                                var posUpdate = ConsBonusAuditErrorTypeConfigRepo.Update.Set(t => t.Name, item.Name)
                                    .Set(t => t.IsBase, item.IsBase)
                                    .Set(t => t.UpdateTime, DateTime.Now)
                                    .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                                    .Set(t => t.Updator, Identity.CMSUser.Name);

                                await consBonusAuditErrorTypeConfigRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, posUpdate);
                            }
                        }

                        if (insertList != null && insertList.Count > 0)
                        {
                            foreach (var item in insertList)
                            {
                                item.CreatorID = Identity.CMSUser.ID;
                                item.Creator = Identity.CMSUser.Name;
                                item.UpdatorID = Identity.CMSUser.ID;
                                item.Updator = Identity.CMSUser.Name;
                                await consBonusAuditErrorTypeConfigRepo.InsertAsync(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }

        /// <summary>
        /// 删除消费积分审计任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusAuditTaskEdit)]
        public async Task<JsonResult> DoDelConsBonusAuditTask(long id, long mallID)
        {
            var task = await consumeBonusAuditTaskRepo.FindOneAndUpdateAsync(t => t.ID == id &&t.MallID==mallID && t.Status == Status.Normal,
                ConsumeBonusAuditTaskRepo.Update.Set(t => t.Status, Status.Deleted)
                .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                .Set(t => t.Updator, Identity.CMSUser.Name)
                .Set(t => t.UpdateTime, DateTime.Now));

            if (task == null)
            {
                return Json(new { success = false, err = "没有找到这笔消费积分审计任务" });
            }
            return Json(new { success = true });
        }

        /// <summary>
        /// 终止消费积分审计任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusAuditTaskEdit)]
        public async Task<JsonResult> DoEndConsBonusAuditTask(long id, long mallID)
        {
            var task = await consumeBonusAuditTaskRepo.FindOneAndUpdateAsync(t => t.ID == id &&t.MallID==mallID && t.Status == Status.Normal,
                ConsumeBonusAuditTaskRepo.Update.Set(t => t.TaskStatus, ConsumeBonusAuditTaskStatus.Completed)
                .Set(t => t.TaskCompleteTime, DateTime.Now)
                .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                .Set(t => t.Updator, Identity.CMSUser.Name)
                .Set(t => t.UpdateTime, DateTime.Now));

            if (task == null)
            {
                return Json(new { success = false, err = "没有找到这笔消费积分审计任务" });
            }
            return Json(new { success = true });
        }
        /// <summary>
        /// 根据ID查询消费积分审计记录信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetConsBonusHistoryByID(long id, long mallID)
        {
            var cons = await consumeBonusAuditRecordRepo.GetAsync(t => t.ID == id &&t.MallID==mallID && t.Status == Status.Normal);
            return Json(new { data = cons });
        }
    }
}