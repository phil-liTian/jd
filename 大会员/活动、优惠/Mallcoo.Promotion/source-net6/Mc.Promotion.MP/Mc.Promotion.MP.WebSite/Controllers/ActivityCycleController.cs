using Mc.Mall.Enum;
using Mc.Promotion.MP.Repository;
using Mc.Promotion.MP.WebSite.Models;
using Mc.Promotion.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client.Impl;

namespace Mc.Promotion.MP.WebSite.Controllers
{
    public class ActivityCycleController : BaseController
    {
        /// <summary>
        /// 添加循环周期场次
        /// </summary>
        /// <param name="cycleSessionModel"></param>
        /// <param name="cycleSessionItems"></param>
        /// <returns></returns>
        public ActionResult AddCycleSession(CycleSessionModel cycleSessionModel, List<ActivityCycleSessionModelList> cycleSessionItems)
        {
            var item = new ActivityCycleSessionModelList()
            {
                CycleActID = Guid.NewGuid().ToString("N"),// await AutoIncrementedBusiness.GetIncValue("Activity", "ActivityCycleSessionID",def:1),
                WeekNameList = cycleSessionModel.WeekNameList,
                WeekList = cycleSessionModel.WeekIdList,
                WeekIdStr = cycleSessionModel.WeekIdStr,
                CycleName = cycleSessionModel.CycleName,
            };
            var sessionModel = new ActivityCycleSessionModel()
            {
                SessionID = cycleSessionModel.SessionID,
                WeekList = cycleSessionModel.WeekIdList,
                WeekIdStr = cycleSessionModel.WeekIdStr,
                SessionTime = cycleSessionModel.SessionStartTime + "~" + cycleSessionModel.SessionEndTime,
                EnterTime = cycleSessionModel.EnterStartTime + "~" + cycleSessionModel.EnterEndTime,
                SingleCount = cycleSessionModel.SingleCount,
                CycleTotalCount = cycleSessionModel.TotalCount,
                CycleRemainCount = cycleSessionModel.TotalRemaindCount,
                UseRemaindCount = cycleSessionModel.TotalRemaindCount,
                NotUseCount = cycleSessionModel.SingleCount,
                Name = cycleSessionModel.CycleName
            };
            if (sessionModel.SessionID == 0)
            {
                sessionModel.ActivityCycleID = Guid.NewGuid().ToString("N");// await AutoIncrementedBusiness.GetIncValue("Activity", "CycleSessionID", def: 1);
            }
            if (cycleSessionItems == null || cycleSessionItems.Count < 1)
            {
                item.SessionList.Add(sessionModel);
                cycleSessionItems = new List<ActivityCycleSessionModelList>();

                cycleSessionItems.Add(item);
            }
            else
            {
                var findEn = cycleSessionItems.Find(x => x.WeekNameList.Equals(cycleSessionModel.WeekNameList));
                if (findEn != null)
                {
                    findEn.SessionList.Add(sessionModel);
                }
                else
                {
                    item.SessionList.Add(sessionModel);
                    cycleSessionItems.Add(item);
                }
            }
            cycleSessionItems = cycleSessionItems.OrderBy(x => x.WeekIdStr).ToList();
            ViewBag.CycleItems = cycleSessionItems;

            var sessionTupleItem = ExtractAssigned(cycleSessionItems);
            ViewBag.totalCount = sessionTupleItem.Item2;

            return PartialView("SessionCycleList", cycleSessionItems);
        }

        /// <summary>
        /// 删除场次数据
        /// </summary>
        /// <param name="parentCycleID"></param>
        /// <param name="sessionID"></param>
        /// <param name="actCycleID"></param>
        /// <param name="cycleSessionItems"></param>
        /// <returns></returns>
        public ActionResult DelCycleSession(string parentCycleID, long sessionID, string actCycleID, List<ActivityCycleSessionModelList> cycleSessionItems)
        {
            var findEn = cycleSessionItems.Find(x => x.CycleActID == parentCycleID && x.IsDel == false);
            if (findEn != null)
            {
                var delEn = findEn.SessionList.Find(x => x.SessionID == sessionID && x.ActivityCycleID == actCycleID);
                if (sessionID == 0)
                {
                    findEn.SessionList.Remove(delEn);
                    if (findEn.SessionList == null || findEn.SessionList.Count < 1)
                    {
                        cycleSessionItems.Remove(findEn);
                    }
                    if (cycleSessionItems == null || cycleSessionItems.Count < 1)
                    {
                        cycleSessionItems = new List<ActivityCycleSessionModelList>();
                    }
                }
                else
                {
                    delEn.IsDel = true;
                    var sessionModelList = findEn.SessionList.FindAll(x => x.IsDel == false);
                    if (sessionModelList == null || sessionModelList.Count < 1)
                    {
                        findEn.IsDel = true;
                    }
                }
            }
            cycleSessionItems = cycleSessionItems.OrderBy(x => x.WeekIdStr).ToList();
            ViewBag.CycleItems = cycleSessionItems;

            var sessionTupleItem = ExtractAssigned(cycleSessionItems);
            ViewBag.totalCount = sessionTupleItem.Item2;


            return PartialView("SessionCycleList", cycleSessionItems);
        }

        /// <summary>
        /// 修改单个场次数据
        /// </summary>
        /// <param name="parentCycleID"></param>
        /// <param name="sessionID"></param>
        /// <param name="actCycleID"></param>
        /// <param name="isOperateTotal">是否操作场次总名额，True:是；False:否</param>
        /// <param name="operateCount">操作名额【加用正数；减用负数】</param>
        /// <param name="cycleSessionItems"></param>
        /// <returns></returns>
        public ActionResult EditSingleCycleSession(string parentCycleID, long sessionID, string actCycleID, bool isOperateTotal, int operateCount, List<ActivityCycleSessionModelList> cycleSessionItems)
        {
            var findEn = cycleSessionItems.Find(x => x.CycleActID == parentCycleID && x.IsDel == false);
            if (findEn != null)
            {
                var editEn = findEn.SessionList.Find(x => x.SessionID == sessionID && x.ActivityCycleID == actCycleID);
                if (isOperateTotal)
                {
                    editEn.CycleTotalCount = editEn.CycleTotalCount + operateCount;
                    editEn.CycleOperateTotalCount = editEn.CycleOperateTotalCount + operateCount;
                    editEn.CycleRemainCount = editEn.CycleRemainCount + operateCount;
                    editEn.UseRemaindCount = editEn.UseRemaindCount + operateCount;
                }
                else
                {
                    editEn.SingleCount = editEn.SingleCount + operateCount;
                    editEn.SingleOperateCount = editEn.SingleOperateCount + operateCount;
                    editEn.NotUseCount = editEn.NotUseCount + operateCount;
                }
            }
            cycleSessionItems = cycleSessionItems.OrderBy(x => x.WeekIdStr).ToList();
            ViewBag.CycleItems = cycleSessionItems;

            var sessionTupleItem = ExtractAssigned(cycleSessionItems);
            ViewBag.totalCount = sessionTupleItem.Item2;


            return PartialView("SessionCycleList", cycleSessionItems);
        }

        public ActionResult EditCycleSessionName(string parentCycleID, long sessionID, string actCycleID,string cycleName, List<ActivityCycleSessionModelList> cycleSessionItems)
        {
            var findEn = cycleSessionItems.Find(x => x.CycleActID == parentCycleID && x.IsDel == false);
            if (findEn != null)
            {
                var editEn = findEn.SessionList.Find(x => x.SessionID == sessionID && x.ActivityCycleID == actCycleID);
                editEn.Name = cycleName;
            }
            cycleSessionItems = cycleSessionItems.OrderBy(x => x.WeekIdStr).ToList();
            ViewBag.CycleItems = cycleSessionItems;

            var sessionTupleItem = ExtractAssigned(cycleSessionItems);
            ViewBag.totalCount = sessionTupleItem.Item2;


            return PartialView("SessionCycleList", cycleSessionItems);
        }


        #region 提取名额数据
        /// <summary>
        /// 提取名额数据
        /// </summary>
        /// <param name="cycleSessionItemList"></param>
        /// <returns></returns>
        private Tuple<bool, int> ExtractAssigned(List<ActivityCycleSessionModelList> cycleSessionItemList)
        {
            bool isNewAdd = false;
            var totalCount = 0;
            var modelList = new List<ActivityCycleSessionModel>();
            if (cycleSessionItemList != null && cycleSessionItemList.Count > 0)
            {
                modelList = cycleSessionItemList.SelectMany(x => x.SessionList).ToList();
                isNewAdd = modelList.Exists(x => x.SessionID > 0);
                if (isNewAdd)
                {
                    totalCount = modelList.FindAll(x => x.IsDel == false).Sum(x => x.CycleTotalCount);
                }
                else
                {
                    // 找之前存在且删除的数据
                    var delCycleSessionList = modelList.FindAll(x => x.SessionID > 0 && x.IsDel);
                    if (delCycleSessionList != null && delCycleSessionList.Count > 0)
                    {
                        totalCount -= delCycleSessionList.Sum(x => x.CycleRemainCount);
                    }
                    // 找到新增的
                    var newAddCycleSessionList = modelList.FindAll(x => x.SessionID == 0 && !x.IsDel);
                    if (newAddCycleSessionList != null && newAddCycleSessionList.Count > 0)
                    {
                        totalCount += newAddCycleSessionList.Sum(x => x.CycleTotalCount);
                    }
                    // 找到之前的且未删除的
                    var modifyCycleSessionList = modelList.FindAll(x => x.SessionID > 0 && !x.IsDel);
                    if (modifyCycleSessionList != null && modifyCycleSessionList.Count > 0)
                    {
                        totalCount += modifyCycleSessionList.Sum(x => x.CycleOperateTotalCount);
                    }
                }
            }
            return new Tuple<bool, int>(isNewAdd, totalCount);
        }
        #endregion


    }
}
