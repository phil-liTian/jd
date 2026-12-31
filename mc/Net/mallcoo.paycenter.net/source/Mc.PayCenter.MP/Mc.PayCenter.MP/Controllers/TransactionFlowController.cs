using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.DICT;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.PayCenter.MP.Controllers
{
    public class TransactionFlowController : BaseController
    {

        static readonly TransactionFlowService _service=new TransactionFlowService();
        /// <summary>
        /// 应用类型
        /// </summary>
        private static  readonly AppAccountService _appAcountService = AppAccountService.Instance;
        /// <summary>
        /// 任务
        /// </summary>
        private static readonly ExportTaskService _exportTaskSer = new ExportTaskService();
        /// <summary>
        /// 查询列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> List(long mallId)
        {
            ViewBag.MallID = mallId;
            ViewBag.AppAccountList = await _appAcountService.GetMallAppAccountList(mallId);
            ViewBag.PayChannels = await PayCenter_DICT.GetChannelsByMallId(mallId);
            return View();
        }

        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="searchModel">交易成功流水实体</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <param name="queryAmount">是否需要查询金额信息，只有页面载入或点击查询时需要查询</param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(Entity.Models.SearchTransactionFlowModel searchModel, string jsFunc, int pageIndex = 1, int pageSize = 10,bool queryAmount=true)
        {
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallId))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }

            if (searchModel.EndTime == null)
                searchModel.EndTime = DateTime.Now.Date;
            var tupleItem = await _service.GetListAsync(searchModel, pageIndex, pageSize,queryAmount);
            var list = tupleItem.Item1;
            ViewBag.List = list;
            ViewBag.TotalIncomeAmount = tupleItem.Item3;
            ViewBag.PaymentAmount = tupleItem.Item4;
            ViewBag.InconmeAmount = tupleItem.Item3 - tupleItem.Item4;
            if (list.Count > 0)
            {
                //查询应用类型数据
                var idlist = list.Select(x => x.PayTarget).ToList();
                ViewBag.AppAcountList = await _appAcountService.GetListByIDList_Async(idlist: idlist);
            }
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 成功交易流水下载
        /// </summary>
        /// <param name="model">支付单实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> Export(Mc.PayCenter.Entity.Models.SearchTransactionFlowModel model)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0 && model.MallId > 0)
            {
                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(model.MallId))
                {
                    return Json(new { success = false, mess = "没有此权限" });
                }

                if (model.EndTime == null)
                    model.EndTime = DateTime.Now.Date;
                if (model.StartTime == null)
                    model.StartTime = model.EndTime.Value.AddYears(-1);
                var timediff = (model.EndTime - model.StartTime).Value.TotalDays;
                if (timediff > 366)
                {
                    return Json(new { success = false, mess = "导出数据时间段不能超过一年！" });
                }
                var minute = WebConfig.Search_Minute;
                var _minute = Convert.ToInt32(minute);
                if (CheckLoginUtil.IsInt(minute))
                {
                    var isExists = await _exportTaskSer.IsExists(mallid: model.MallId, uid: Identity.CMSUser.ID, exportType: ExportTaskType.TransactionFlowList, minute: _minute, FilterExp: JsonConvert.SerializeObject(model));
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.TransactionFlowList;
                        exportTask.FilterExp = JsonConvert.SerializeObject(model);
                        exportTask.MallID = model.MallId;
                        exportTask.Status = ExportTaskStatus.Queue;
                        exportTask.UID = Identity.CMSUser.ID;
                        await _exportTaskSer.InsertAsync(entity: exportTask);
                        return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
                    }
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }
    }
}