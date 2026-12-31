using System;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.EBService.MpExportTacticCenter;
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
    public class TSPMpExportBusTaskService
    {
        private readonly string _defaultSuffix = "MpExportBusTask";
        private readonly string _defaultRouteUrl = "/MpExportBusTask/Dequeue";

        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly MpExportBusTaskRepo mpExportBusTaskRepo = RepositoryContainer.Resolve<MpExportBusTaskRepo>();

        /// <summary>
        /// 任务批量推送TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 10)
        {
            var response = new ResponseModel();

            if (await mpExportBusTaskRepo.ExistsAsync()) 
            {
                response.Code = 1;
                response.Message = "存在处理中任务";
                return response;
            }

            var item =await mpExportBusTaskRepo.DequeueAsync();
            if (item == null) 
            {
                response.Code = 1;
                response.Message = "无待执行任务";
                return response;
            }

            try
            {
                return await DequeueAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"MpExportBusTask|全局处理异常（{item.ID}）";
                _logger.Error(ex, response.Message);
                await mpExportBusTaskRepo.UnDequeueAsync(item.ID);
                return response;
            }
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
                var item = await mpExportBusTaskRepo.DequeueAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"MpExportBusTask|不存在（{id}）";
                    return response;
                }

                return await DequeueAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"MpExportBusTask|全局处理异常（{id}）";
                _logger.Error(ex, response.Message);
                await mpExportBusTaskRepo.UnDequeueAsync(id);
                return response;
            }
        }

        private static async Task<ResponseModel> ExecuteEventBusTask(Entity.Task.MpExportBusTask item)
        {
            var response = new ResponseModel();
            switch (item.BusinessType)
            {
                case 1:
                    response = await UserExportManager.Exec(item);
                    break;
                case 2:
                    response = await MallCardExportManager.Exec(item);
                    break;
                case 3:
                    response = await BonusHistoryUserExportManager.Exec(item);
                    break;
                case 4:
                    response = await ConsBonusHistoryExportManager.Exec(item);
                    break;
                case 5:
                    response = await PosTicketBonusExportManager.Exec(item);
                    break;
                case 6:
                    response = await CsTicketBonusExportManager.Exec(item);
                    break;
                case 7:
                    response = await ConsumeBonusCheckExportManager.Exec(item);
                    break;
                case 100:
                    await mpExportBusTaskRepo.FindOneAndDeleteAsync(t => t.ID == item.ID);
                    break;
                default:
                    break;
            }
            return response;
        }

        private static async Task<ResponseModel> DequeueAsync(Mc.ClientUser.Entity.Task.MpExportBusTask ebTask)
        {
            var response = new ResponseModel();

            try
            {
                //TODO 执行
                response = await ExecuteEventBusTask(ebTask);
                if (response.Code == CodeEnum.Success.GetValue())
                {
                    await mpExportBusTaskRepo.DeleteOneAsync(t => t.ID == ebTask.ID);
                }
                else
                {
                    // 结束状态返回给TSP相当于成功
                    response.Code = CodeEnum.Success.GetValue();
                    await mpExportBusTaskRepo.DequeueFailedAsync(ebTask.ID, response.Message);
                }
            }
            catch (Exception ex)
            {
                await mpExportBusTaskRepo.DequeueFailedAsync(ebTask.ID, "系统异常：" + ex.Message);
            }

            return response;
        }
    }
}
