using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service.Report;
using Mc.Custom.ClientApp.Service.ContractModel;
using System.Web.Http;
using System.Net.Http.Headers;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 报表处理
    /// </summary>
    public class ReportController : BaseApiController
    {
        Lazy<SeazenReportService> seazenReportService => new Lazy<SeazenReportService>();
        Lazy<WuYueReportService> wuyueReportService => new Lazy<WuYueReportService>();
        Lazy<CustomReportUpdateTaskService> customReportUpdateTaskService => new Lazy<CustomReportUpdateTaskService>();

        Lazy<XYTGHReportService> XYTGHReportService => new Lazy<XYTGHReportService>();

        Lazy<TaikooLiReportService> TaikooLiReportService => new Lazy<TaikooLiReportService>();

        Lazy<IKEAReportService> IKEAReportService = new Lazy<IKEAReportService>();

        Lazy<CustomReportTaskLogService> CustomReportTaskLogService = new Lazy<CustomReportTaskLogService>();

        Lazy<DYCReportService> DYCReportService = new Lazy<DYCReportService>();

        #region 新增更新报表任务
        /// <summary>
        /// 新增更新报表任务-日
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> NewDayJob(Service.ContractModel.Report.NewDayJobRequest request)
        {
            await customReportUpdateTaskService.Value.NewTask<object>(request.MallId, request.Type, request.ReportParam);
            return new ResponseModel() { Code = 1 };
        }

        #endregion

        #region 定时更新报表任务接口-每天

        /// <summary>
        /// 定时更新报表任务接口-每天
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ResponseModel> UpdateDayJob()
        {
            System.Threading.Thread thread = new System.Threading.Thread(async () =>
            {
                await customReportUpdateTaskService.Value.RunReportTask(UpdateDayJobFunc);
            });
            thread.Start();
            //异步更新报表
            var _ = Task.Run(async () =>
            {
                await XYTGHReportService.Value.DayJob();
            });
            var __ = Task.Run(async () =>
            {
                await TaikooLiReportService.Value.UpdateQTMonthMemberReport();
                if (DateTime.Now.Day > 1 && DateTime.Now.Day < 9)
                {
                    await TaikooLiReportService.Value.UpdateQTMonthMemberReport(date: new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1), isSkipAttribute: true);
                }
            });
            return new ResponseModel() { Code = 1 };
        }

        private async Task<bool> UpdateDayJobFunc(Entity.Report.CustomReportUpdateTask task)
        {
            switch (task.Type)
            {
                case "SeazenMallMemberConsumeReport":
                    await seazenReportService.Value.UpdateMemberConsumeReport(task.ReportParam);
                    return true;
            }
            return false;
        }

        private async Task<bool> UpdateDayJobFunc()
        {

            return false;
        }

        #endregion

        #region 定时更新报表任务接口-每月

        /// <summary>
        /// 定时更新报表任务接口-每月
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ResponseModel> UpdateMonthJob()
        {
            //异步更新报表
            Task.Run(() =>
            {
                UpdateMonthJobFunc();
            });
            return new ResponseModel() { Code = 1 };
        }
        private async Task UpdateMonthJobFunc()
        {
            //每月1日
            if (DateTime.Now.Day == 1)
            {
                await wuyueReportService.Value.BuildMonthlyBillReport(10985L, DateTime.Now.AddMonths(-1));
            }
        }



        #endregion

        #region 报表测试接口
        /// <summary>
        /// 尝试更新报表
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> TryUpdateCustomReportTask()
        {
            try
            {
                var result = await customReportUpdateTaskService.Value.RunFirstReportTask(UpdateDayJobFunc);
                return result;
            }
            catch (Exception ex)
            {
                return ex.Message + " | " + ex.StackTrace;
            }
        }

        /// <summary>
        /// 尝试更新新城会员封存表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> TrySeazenMallMemberConsumeReport(dynamic param)
        {
            long mallId = param.MallID;
            string seazenMallId = param.SeazenMallID;
            DateTime startDate = param.StartDate;
            DateTime endDate = param.EndDate;
            string reportId = param.ReportId;
            var result = await seazenReportService.Value.BuildMemberConsumeReport(mallId, seazenMallId, startDate, endDate, reportId);
            return result;
        }
        /// <summary>
        /// 尝试获取新城会员封存表
        /// </summary>
        /// <param name="reportId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> TryGetSeazenMallMemberConsumeReport(string reportId)
        {
            var result = await seazenReportService.Value.QueryReport(reportId);
            if (result == null)
            {
                return new ResponseModel { Code = 0, Message = "not found" };
            }
            return result;
        }

        /// <summary>
        /// 尝试更新吾悦会员月度消费报表
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> TryUpdateMonthlyBillReport(long? mallId)
        {
            var res = await wuyueReportService.Value.BuildMonthlyBillReport(10985L, DateTime.Now.AddMonths(-1), mallId);
            return new ResponseModel<int>() { Code = 1, Data = res };
        }

        /// <summary>
        /// 尝试更新前滩太古里月度会员报表
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> TryUpdateQTMonthlyMemberReport(long mallId, DateTime date, bool isSkipAttribute = true)
        {
            var _ = Task.Run(async () =>
            {
                await TaikooLiReportService.Value.UpdateQTMonthMemberReport(mallId, date, isSkipAttribute);
            });
            return new ResponseModel<int>() { Code = 1 };
        }

        /// <summary>
        /// 删除无效任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> RemoveReportJob(long id)
        {
            await customReportUpdateTaskService.Value.RemoveTask(id);
            return new ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 删除无效数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DeleteMemberReport(long id)
        {
            //await TaikooLiReportService.Value.DeleteMemberReport(id);
            return new ResponseModel() { Code = 1 };
        }


        /// <summary>
        /// 新城BI标签备份
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> TryGetSeazenBIUserTagTypeTree(long mallId)
        {
            await seazenReportService.Value.ClearBIUserTagReport(mallId);
            await seazenReportService.Value.SyncBIUserTagInfoAsync(mallId);
            return new ResponseModel() { Code = 1 };
        }
        /// <summary>
        /// 新城BI标签备份
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="csv"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> TrySeazenBIUserTagReport(long mallId, string csv)
        {
            //构建并同步数据
            await seazenReportService.Value.SyncBIUserTagReport(mallId, csv);
            return new ResponseModel() { Code = 1 };
        }

        [HttpPost]
        public async Task<object> TryIKEAOSSUpload(long mallId = 0)
        {
            return await IKEAReportService.Value.TestOSSUpload(mallId);
        }
        [HttpPost]
        public async Task<System.Net.Http.HttpResponseMessage> TryIKEAOSSDownload(long mallId = 0, string path = "")
        {
            using (var ms = new System.IO.MemoryStream())
            {
                var contentRes = await IKEAReportService.Value.TestOSSDownload(mallId, path, ms);
                if (contentRes.Item1)
                {
                    var content = new System.Net.Http.ByteArrayContent(ms.ToArray());
                    content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentRes.Item2);
                    content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment") { FileName = path };
                    var res = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK);
                    res.Content = content;
                    return res;
                }
            }
            return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.NotFound);
        }

        [HttpPost]
        public async Task<object> TryClearCustomReportTaskLog(long idStart, long idEnd = 0)
        {
            await CustomReportTaskLogService.Value.Delete(idStart, idEnd);
            return new ResponseModel() { Code = 1 };
        }
        #endregion

        #region 公开接口
        /// <summary>
        /// 合景报表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.Report.KWGShopAndCouponResponse> KWGShopAndCoupon(Service.ContractModel.Report.KWGShopAndCouponRequest request)
        {
            var res = await new KWGReportService().KWGShopAndCoupon(request.MallID, request.MallIds, request.CVRNos);
            return new Service.ContractModel.Report.KWGShopAndCouponResponse()
            {
                Data = res
            };
        }

        /// <summary>
        /// 新城BI标签备份
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> SeazenBIUserTagType(long mallId)
        {
            await seazenReportService.Value.SyncBIUserTagInfoAsync(mallId);
            return new ResponseModel() { Code = 1 };
        }
        /// <summary>
        /// 新城BI标签备份
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="csv"></param>
        /// <returns></returns>
        [HttpPost]
        public object SeazenBIUserTagReport(long mallId, string csv)
        {
            var _ = Task.Run(async () =>
            {
                //构建并同步数据
                await seazenReportService.Value.SyncBIUserTagReport(mallId, csv);
            });
            return new ResponseModel() { Code = 1 };
        }

#if DEBUG
        /// <summary>
        /// 本地输出标签报表
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="path"></param>
        /// <param name="excludeTitle"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> BuildBIUserTagReportToCsv(string mallIds, string path, string excludeTitle)
        {
            List<long> mallids = mallIds.Split(',').Select(o => long.Parse(o)).ToList();
            //构建并同步数据
            using (var file = System.IO.File.OpenRead(path))
            {
                using (var saveFile = System.IO.File.Open(path + ".report.csv", System.IO.FileMode.Create))
                {
                    await IKEAReportService.Value.BuildBIUserTagReportToCsv(mallids, file, excludeTitle, saveFile);
                }
            }
            return new ResponseModel() { Code = 1 };
        }
#endif

        /// <summary>
        /// 新城会员封存表MallID转换
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> IKEABIUserTagReport(string mallIds, string csv, string excludeTitle = "【联名会员】")
        {
            List<long> mallids = mallIds.Split(',').Select(o => long.Parse(o)).ToList();
            //构建并同步数据
            return await IKEAReportService.Value.SendBIUserTagReportToAliyunOSSAsync(mallids, excludeTitle, csv);
        }

        /// <summary>
        /// 新城会员封存表MallID转换
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ResponseModel SeazenWuyueReportMallIDConvertAsync()
        {
            var _ = Task.Run(async () =>
            {
                await seazenReportService.Value.WuyueReportMallIDConvert();
            });
            return new ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 大悦城C端历史报表
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> DYCTodayConsumeAsync(long mallId, DateTime? date = null)
        {
            return await DYCReportService.Value.GetDYCTodayConsumeData(mallId, date);
        }

        /// <summary>
        /// 大悦城C端历史报表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> DYCHistoryConsumeAsync(DYCReportService.DYCHistoryConsumeRequest request)
        {
            return await DYCReportService.Value.GetDYCHistoryConsumeData(request);
        }
    }
    #endregion
}