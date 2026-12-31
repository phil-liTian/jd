using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.EBService
{
    /// <summary>
    /// 
    /// </summary>
    public class TSPBatchUpLoadEBTaskService
    {
        private readonly string _defaultSuffix = "BatchUpLoadEBTask";
        private readonly string _defaultRouteUrl = "/MemberTool/Dequeue";

        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly BatchUpLoadTaskRepo batchUpLoadTaskRepo = RepositoryContainer.Resolve<BatchUpLoadTaskRepo>();
        private static readonly BatchUpLoadTaskLogRepo batchUpLoadTaskLogRepo = RepositoryContainer.Resolve<BatchUpLoadTaskLogRepo>();
        private static readonly BatchUpLoadSubTaskRepo batchUpLoadSubTaskRepo = RepositoryContainer.Resolve<BatchUpLoadSubTaskRepo>();

        /// <summary>
        /// 任务生成
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GenerateAsync()
        {
            var response = new ResponseModel();

            //DateTime curTime = DateTime.Now;
            //DateTime handleMaxTime = curTime.Date.AddHours(6);
            ////批量任务只支持晚上12点后，第二天早上6点之前操作。
            //if (curTime >= handleMaxTime)
            //{
            //    return response;
            //}

            List<int> businessType = new List<int>() { 1, 2, 3, 4 };
            foreach (var busType in businessType)
            {

                //存在正在处理中的Task的相同的MallID、BusinessType的任务不执行
                List<long> mallIDList = new List<long>();
                var processingTaskList = await batchUpLoadTaskRepo.GetListAsync(t => t.BusinessType == busType && t.ProcessState == Enum.BatchUploadProcessState.Processing);
                if (processingTaskList?.Count > 0)
                {
                    mallIDList = processingTaskList.Select(t => t.MallID).ToList();
                }

                var ebTask = await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => (t.ProcessState == Enum.BatchUploadProcessState.LineUp) && !mallIDList.Contains(t.MallID) && t.CreateTime < DateTime.Now.AddSeconds(-2) && t.BusinessType == busType, BatchUpLoadTaskRepo.Update.Set(t => t.RunTime, (DateTime.Now.AddSeconds(1))).Inc(t => t.RunNumber, 1).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "系统").Set(t => t.ProcessState, Enum.BatchUploadProcessState.Processing), sortExp: t => t.CreateTime, sortType: SortType.Ascending);

                if (ebTask == null)
                {
                    continue;
                    //return;
                }

                ///写入状态为开始处理状态的任务Log
                await batchUpLoadTaskLogRepo.InsertAsync(new Entity.Task.BatchUploadTaskLog()
                {
                    MallID = ebTask.MallID,
                    RefID = ebTask.ID,
                    BusinessType = ebTask.BusinessType,
                    HandleType = BatchUploadHandleType.Processing,
                    ExecuteBeforeTime = DateTime.Now,
                    ExecuteAfterTime = DateTime.Now,
                    Creator = "系统",
                    Updator = "系统",
                    IsSucess = true,
                    Code = "1"
                });

                await CreateTask(ebTask);
            }

            return response;
        }

        private static async Task CreateTask(Entity.Task.BatchUploadTask ebTask)
        {
            var response = new ResponseModel();
            var batchUploadTaskLog = new Entity.Task.BatchUploadTaskLog();
            batchUploadTaskLog.MallID = ebTask.MallID;
            batchUploadTaskLog.BusinessType = ebTask.BusinessType;
            batchUploadTaskLog.RefID = ebTask.ID;
            batchUploadTaskLog.ExecuteBeforeTime = DateTime.Now;
            batchUploadTaskLog.IsSucess = true;
            batchUploadTaskLog.Creator = "系统";
            batchUploadTaskLog.Updator = "系统";

            try
            {
                switch (ebTask.BusinessType)
                {
                    case 1://批量修改会员信息
                        response = await EBService.BatchUploadUpdateMemberTacticCenter.BatchUploadUpdateMemberManager.Exec(ebTask);
                        break;
                    case 2://批量打标签
                        response = await EBService.BatchUploadMemberTagTacticCenter.BatchUploadMemberTagManager.Exec(ebTask);
                        break;
                    case 3://批量开卡
                        response = await EBService.BatchUploadOpenCardTacticCenter.BatchUploadOpenCardManager.Exec(ebTask);
                        break;
                    case 4://批量调整等级
                        response = await EBService.BatchUploadUpdateLevelTacticCenter.BatchUploadUpdateLevelManager.Exec(ebTask);
                        break;
                    case 10:
                        System.Threading.Thread.Sleep(100);
                        await batchUpLoadTaskRepo.FindOneAndDeleteAsync(t => t.ID == ebTask.ID);
                        break;
                    default:
                        break;
                }

                if (response.Code != CodeEnum.Success.GetValue())
                {

                    batchUploadTaskLog.IsSucess = false;
                    batchUploadTaskLog.Code = response.Code.ToString();
                    batchUploadTaskLog.ErrMessage = response.Message;

                    await SetBatchUploadTask(batchUploadTaskLog, ebTask);
                }
            }
            catch (Exception ex)
            {
                batchUploadTaskLog.IsSucess = false;
                batchUploadTaskLog.Code = "-1";
                batchUploadTaskLog.ErrMessage = "系统异常：" + ex.Message;

                await SetBatchUploadTask(batchUploadTaskLog, ebTask);
            }
        }

        /// <summary>
        /// 设置批量上传任务最终状态
        /// </summary>
        /// <param name="batchUploadTaskLog"></param>
        /// <param name="ebTask"></param>
        /// <returns></returns>
        private static async Task SetBatchUploadTask(Entity.Task.BatchUploadTaskLog batchUploadTaskLog, Entity.Task.BatchUploadTask ebTask)
        {
            DateTime curTime = DateTime.Now;
            if (batchUploadTaskLog.IsSucess)
            {
                batchUploadTaskLog.Code = "1";
                batchUploadTaskLog.HandleType = BatchUploadHandleType.Success;
                //batchUploadTaskLog.ErrMessage = "";
                batchUploadTaskLog.ExecuteAfterTime = curTime;

                await batchUpLoadTaskLogRepo.InsertAsync(batchUploadTaskLog);

                await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => t.ID == ebTask.ID, BatchUpLoadTaskRepo.Update
                    .Set(t => t.ExecutedNumber, ebTask.ExecutedNumber)
                    .Set(t => t.ProcessState, BatchUploadProcessState.Success)
                    .Set(t => t.ErrMessage, batchUploadTaskLog.ErrMessage)
                    .Set(t => t.UpdateTime, curTime)
                    .Set(t => t.UpdatorID, 0)
                    .Set(t => t.Updator, "系统")
                    );
            }
            else
            {
                batchUploadTaskLog.Code = "-1";
                batchUploadTaskLog.HandleType = BatchUploadHandleType.Fail;
                batchUploadTaskLog.ExecuteAfterTime = curTime;

                await batchUpLoadTaskLogRepo.InsertAsync(batchUploadTaskLog);

                await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => t.ID == ebTask.ID, BatchUpLoadTaskRepo.Update
                    .Set(t => t.ProcessState, BatchUploadProcessState.Fail)
                    .Set(t => t.ErrMessage, batchUploadTaskLog.ErrMessage)
                    .Set(t => t.UpdateTime, curTime)
                    .Set(t => t.UpdatorID, 0)
                    .Set(t => t.Updator, "系统")
                    );
            }
        }

        /// <summary>
        /// 任务生成
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> Checked()
        {
            var response = new ResponseModel();
            var list = await batchUpLoadTaskRepo.GetListAsync(t => t.ProcessState == Enum.BatchUploadProcessState.Processing && t.SumNumber > 0);

            foreach (var item in list)
            {
                var failCount = await batchUpLoadSubTaskRepo.CountAsync(t => t.BatchUploadTaskID == item.ID && t.ProcessState == BatchUploadProcessState.Fail);
                var successCount = await batchUpLoadSubTaskRepo.CountAsync(t => t.BatchUploadTaskID == item.ID && t.ProcessState == BatchUploadProcessState.Success);
                int exeCount = (int)(failCount + successCount);
                if (exeCount < item.SumNumber)
                {
                    await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => t.ID == item.ID,
                        BatchUpLoadTaskRepo.Update.Set(t => t.ExecutedNumber, exeCount)
                        .Set(t => t.UpdateTime, DateTime.Now));

                    continue;
                }

                if (failCount == 0)
                {
                    await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => t.ID == item.ID,
                    BatchUpLoadTaskRepo.Update.Set(t => t.ExecutedNumber, exeCount)
                    .Set(t => t.ProcessState, BatchUploadProcessState.Success)
                    .Set(t => t.UpdateTime, DateTime.Now));

                    ///写入状态为开始处理状态的任务Log
                    await batchUpLoadTaskLogRepo.InsertAsync(new Entity.Task.BatchUploadTaskLog()
                    {
                        MallID = item.MallID,
                        RefID = item.ID,
                        BusinessType = item.BusinessType,
                        HandleType = BatchUploadHandleType.Success,
                        ExecuteBeforeTime = DateTime.Now,
                        ExecuteAfterTime = DateTime.Now,
                        Creator = "系统",
                        Updator = "系统",
                        IsSucess = true,
                        Code = "1"
                    });

                    continue;
                }

                var failSubTaskList = await batchUpLoadSubTaskRepo.GetListAsync(t => t.BatchUploadTaskID == item.ID && t.ProcessState == BatchUploadProcessState.Fail, includeFieldExp: t => new { t.FileDataDict });
                if (failSubTaskList == null || failSubTaskList.Count == 0)
                {
                    continue;
                }
                var fileDataDict = failSubTaskList[0].FileDataDict;
                if (fileDataDict == null || fileDataDict.Count == 0)
                {
                    continue;
                }

                DataTable dt = new DataTable();
                foreach (var dict in fileDataDict)
                {
                    dt.Columns.Add(dict.Key, typeof(string));
                }

                foreach (var subTask in failSubTaskList)
                {
                    DataRow dr = dt.NewRow();
                    foreach (var dc in subTask.FileDataDict)
                    {
                        dr[dc.Key] = dc.Value;
                    }

                    dt.Rows.Add(dr);
                }

                //文件上传oss
                var uploadFileRes = Mc.ClientUser.Business.MemberToolBusiness.UploadFileToOss(dt, item.BusinessType);
                if (uploadFileRes.Code == 1)
                {
                    await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => t.ID == item.ID,
                            BatchUpLoadTaskRepo.Update.Set(t => t.ExecutedNumber, exeCount)
                            .Set(t => t.ProcessState, BatchUploadProcessState.Success)
                            .Set(t => t.FailFlieUrl, uploadFileRes.Data)
                            .Set(t => t.UpdateTime, DateTime.Now));
                }
                else
                {
                    await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => t.ID == item.ID,
                            BatchUpLoadTaskRepo.Update.Set(t => t.ExecutedNumber, exeCount)
                            .Set(t => t.ProcessState, BatchUploadProcessState.Success)
                            .Set(t => t.ErrMessage, uploadFileRes.Message)
                            .Set(t => t.UpdateTime, DateTime.Now));
                }

                ///写入状态为开始处理状态的任务Log
                await batchUpLoadTaskLogRepo.InsertAsync(new Entity.Task.BatchUploadTaskLog()
                {
                    MallID = item.MallID,
                    RefID = item.ID,
                    BusinessType = item.BusinessType,
                    HandleType = BatchUploadHandleType.Success,
                    ExecuteBeforeTime = DateTime.Now,
                    ExecuteAfterTime = DateTime.Now,
                    Creator = "系统",
                    Updator = "系统",
                    IsSucess = true,
                    Code = "1"
                });


            }
            return response;
        }
        /// <summary>
        /// 子任务批量推送TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 200)
        {
            var response = new ResponseModel();
            var list = await batchUpLoadSubTaskRepo.GetListAsync(batchLimit);
            if (list == null || list.Count == 0)
            {
                response.Code = 1;
                response.Message = "无待执行任务";
                return response;
            }

            var requests = list.Select(x => new StagingRequestInt64
            {
                Data = x.ID,
                Suffix = GetBusinessTypeSuffixForTSP(x.BusinessType),
                MallID = x.MallID,
                RouteUrl = _defaultRouteUrl,
                AppID = ConfigurationManager.AppSettings["TSP.AppID.MemberTool"]
            });

            var result = await StagingServiceFactory.Instance.SendBatchWithParallelAsync(requests);
            if (result.HasFailed())
            {
                // 失败不需要重试，因为IsLock不设置，所以下次会继续推送
                _logger.Error(string.Join(", ", result.GetFailedResults().Select(x => x.Exception)));
                var failedIds = result.GetFailedRequests().Select(x => x.Data).ToList();
                await batchUpLoadSubTaskRepo.EnqueueFailAsync(failedIds);
            }
            var successIds = list.Where(x => result.GetFailedRequests().All(f => f.Data != x.ID)).Select(x => x.ID).ToList();
            await batchUpLoadSubTaskRepo.EnqueueSuccessAsync(successIds);
            response.Code = 1;
            response.Message = $"推送待执行任务，成功: {result.SucceededCount}, 失败: {result.FailedCount()}";
            return response;
        }

        /// <summary>
        /// TSP单任务回调
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DequeueAsync(long id)
        {
            var response = new ResponseModel();
            try
            {
                var item = await batchUpLoadSubTaskRepo.DequeueAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"BatchUpLoadSubTask|不存在（{id}）";
                    return response;
                }

                return await DequeueAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"BatchUpLoadSubTask|全局处理异常（{id}）";
                _logger.Error(ex, response.Message);
                await batchUpLoadSubTaskRepo.UnDequeueAsync(id);
                return response;
            }
        }

        /// <summary>
        /// 根据BusinessType转换为对应的TSP的业务编码（和TSP约定）
        /// </summary>
        /// <param name="businessType"></param>
        /// <returns></returns>
        private string GetBusinessTypeSuffixForTSP(int businessType)
        {
            switch (businessType)
            {
                case 1: return $"{_defaultSuffix}_UpdateMember";
                case 2: return $"{_defaultSuffix}_MemberTag";
                case 3: return $"{_defaultSuffix}_OpenCard";
                case 4: return $"{_defaultSuffix}_UpdateLevel";
                default: return _defaultSuffix;
            }
        }

        private static async Task<ResponseModel> DequeueAsync(Mc.ClientUser.Entity.Task.BatchUploadSubTask buTask)
        {
            var response = new ResponseModel();

            try
            {
                //TODO 执行
                switch (buTask.BusinessType)
                {
                    case 1://批量修改会员信息
                        response = await EBService.BatchUploadUpdateMemberTacticCenter.BatchUploadUpdateMemberManager.ExecuteSubTask(buTask);
                        break;
                    case 2://批量打标签
                        response = await EBService.BatchUploadMemberTagTacticCenter.BatchUploadMemberTagManager.ExecuteSubTask(buTask);
                        break;
                    case 3://批量开卡
                        response = await EBService.BatchUploadOpenCardTacticCenter.BatchUploadOpenCardManager.ExecuteSubTask(buTask);
                        break;
                    case 4://批量调整等级
                        response = await EBService.BatchUploadUpdateLevelTacticCenter.BatchUploadUpdateLevelManager.ExecuteSubTask(buTask);
                        break;
                    default:
                        break;
                }

            }
            catch (Exception ex)
            {
                response.Code = -1;
                response.Message = "系统异常：" + ex.Message;
            }

            //修改子任务状态（成功或者失败）
            var processState = BatchUploadProcessState.Success;
            if (response.Code != 1)
            {
                processState = BatchUploadProcessState.Fail;

                if (buTask.FileDataDict?.Count > 0)
                {
                    if (!buTask.FileDataDict.ContainsKey("错误信息提示"))
                    {
                        buTask.FileDataDict.Add("错误信息提示", response.Message);
                    }
                    else
                    {
                        buTask.FileDataDict["错误信息提示"] = response.Message;
                    }
                }
            }

            await batchUpLoadSubTaskRepo.FindOneAndUpdateAsync(t => t.ID == buTask.ID,
                BatchUpLoadSubTaskRepo.Update
                .Set(t => t.ProcessState, processState)
                .Set(t => t.ErrMessage, response.Message)
                .Set(t => t.FileDataDict, buTask.FileDataDict)
                .Set(t => t.UpdateTime, DateTime.Now));

            return response;
        }
    }
}
