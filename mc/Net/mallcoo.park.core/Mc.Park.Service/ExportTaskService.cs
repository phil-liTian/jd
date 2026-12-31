using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using MongoDB.Driver;

namespace Mc.Park.Service
{
    public class ExportTaskService : BasicParkService
    {
        /// <summary>
        /// 获取导出列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="business"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>

        public async Task<ExportTaskResponse> GetExportTaskList(long mallID, string business, int statu, int pageIndex, int pageSize)
        {
            ExportTaskResponse result = new ExportTaskResponse();
            result.Data = new TaskModel()
            {
                list = new List<ExportTask>(),
                total = 0
            };

            try
            {
                ExportStatus status = ExportStatus.NotExport;
                var isTrue = System.Enum.IsDefined(typeof(ExportStatus), statu);
                if(isTrue)
                {
                    status = (ExportStatus)(statu);
                }
                var list = await orderExportTaskRepo.GetList(mallID, business, status, pageIndex, pageSize);
                var count = await orderExportTaskRepo.GetCount(mallID, business, status);
                result.Data.total = count;
                if(list.Count > 0)
                {
                    foreach(var item in list)
                    {
                        result.Data.list.Add(new ExportTask()
                        {
                            ID = item.ID,
                            FileName = item.FileName,
                            DownLoadCount = item.DownLoadCount,
                            Author = item.Author,
                            CreateTime = item.CreateTime,
                            ExportStatus = item.ExportStatus,
                            DownLoadUrl = item.DownLoadUrl
                        });
                    }
                }

            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }

        public async Task<ExportAddResponse> ExportAdd(ExportAddRequest task)
        {
            ExportAddResponse result = new ExportAddResponse();

            try
            {
                var taskTemp = Mc.Util.ModelConverter.ConvertObject<ExportAddRequest, OrderExportTask>(task);
                taskTemp.CreateTime = DateTime.Now;
                taskTemp.ExportStatus = Enum.ExportStatus.PrepareExport;
                await orderExportTaskRepo.InsertAsync(taskTemp, WriteConcern.Acknowledged);
                result.Data = new ExportModel()
                {
                    TaskId = taskTemp.ID
                };
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }

        public async Task<ExportByIdResponse> ExportById(string taskId)
        {
            ExportByIdResponse result = new ExportByIdResponse();
            result.Code = 0;
            string desc = string.Empty;
            int Code = 0;
            var task = await orderExportTaskRepo.GetAsync(taskId);
            if (task == null)
            {
                desc = string.Format("未找到ID为{0}的导出任务", taskId);
                await orderExportTaskLogRepo.InsertAsync(new OrderExportTaskLog(taskId, desc));
                result.Message = desc;
                result.Code = 1;
                return result;
            }

            switch (task.ExportStatus)
            {
                case Enum.ExportStatus.Exporting:
                    desc = string.Format("ID为{0}的导出任务正在导出中", taskId);
                    await orderExportTaskLogRepo.InsertAsync(new OrderExportTaskLog(taskId, desc));
                    Code = 2;
                    break;
                case Enum.ExportStatus.ExportedFail:
                    desc = string.Format("ID为{0}的导出任务导出失败", taskId);
                    await orderExportTaskLogRepo.InsertAsync(new OrderExportTaskLog(taskId, desc));
                    Code = 3;
                    break;
                case Enum.ExportStatus.ExportedSuccess:
                    desc = string.Format("ID为{0}的导出任务导出成功", taskId);
                    await orderExportTaskLogRepo.InsertAsync(new OrderExportTaskLog(taskId, desc));
                    Code = 4;
                    break;
                case Enum.ExportStatus.OutDate:
                    desc = string.Format("ID为{0}的导出任务已过期", taskId);
                    await orderExportTaskLogRepo.InsertAsync(new OrderExportTaskLog(taskId, desc));
                    Code = 5;
                    break;
                default:
                    break;
            }
            if (Code != 0)
            {
                result.Message = desc;
                result.Code = Code;
                return result;
            }
            // 更新导出状态
            await orderExportTaskRepo.FindOneAndUpdateAsync(x => x.ID == task.ID, u => u.Set(x => x.ExportStatus, Enum.ExportStatus.PrepareExport).Set(x => x.StartTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

            result.Code = 1;
            return result;
        }
    }
}
