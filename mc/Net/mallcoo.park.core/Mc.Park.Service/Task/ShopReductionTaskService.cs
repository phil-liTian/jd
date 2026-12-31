using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class ShopReductionTaskService: BasicParkService
    {
        /// <summary>
        /// 停车费减免task
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task AddTask(ShopReduction model, int Action = 0)
        {
            try
            {
                if (model != null)
                {
                    await shopReductionStatisticTaskRepo.InsertAsync(new ShopReductionStatisticTask
                    {
                        MallID = model.MallID,
                        ShopID = model.ShopID,
                        ShopReductionID = model.ID,
                        ProcessState = Enum.Task.ProcessState.Wait,
                        Action = Action,
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now
                    }, writeConcern: WriteConcern.Acknowledged);
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 统计周期任务
        /// </summary>
        /// <returns></returns>
        public async Task OrderNodeTask()
        {
            var taskList = await shopReductionStatisticTaskRepo.GetWaitList();
            foreach (var item in taskList)
            {
                var curItem = await shopReductionStatisticTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID
                , x => x.Set(m => m.ProcessState, Enum.Task.ProcessState.Running)
                , writeConcern: WriteConcern.Acknowledged);
                if (curItem == null)
                {
                    continue;
                }
                try
                {
                    var model = await shopReductionFactoryRepo.GetAsync(x => x.ID == item.ShopReductionID);
                    if (model != null)
                    {
                        await UpsertStatistic(model, item.Action);
                    }
                    await shopReductionStatisticTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.ProcessState, Enum.Task.ProcessState.Completed), writeConcern: WriteConcern.Acknowledged);
                }
                catch (Exception ex)
                {
                    await shopReductionStatisticTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.ProcessState == Enum.Task.ProcessState.Running
                                    , x => x.Set(m => m.ProcessState, Enum.Task.ProcessState.NeedRetry)
                                    , writeConcern: WriteConcern.Acknowledged);
                }
            }
        }

        /// <summary>
        /// 更新统计表
        /// </summary>
        /// <param name="order"></param>
        /// <param name="Amount"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task UpsertStatistic(ShopReduction model, int Action)
        {
            if (model == null)
                return;
            try
            {
                if (Action == 0)
                {
                    var entity = await shopReductionDayStatisticRepo.FindOneAndUpdateAsync(x => x.MallID == model.MallID && x.ShopID == model.ShopID && x.CreateDate == model.CreateTime.Date, x => x
                                       .Inc(u => u.TotalCount, 1)
                                       .Inc(u => u.TotalOrderPrice, model.Amount)
                                       .Set(u => u.UpdateTime, DateTime.Now));
                    if (entity == null)
                    {
                        entity = new ShopReductionDayStatistic
                        {
                            MallID = model.MallID,
                            ShopID = model.ShopID,
                            TotalCount = 1,
                            TotalOrderPrice = model.Amount,
                        };
                        await shopReductionDayStatisticRepo.InsertAsync(entity);
                    }
                }
                else
                {
                    var entity = await shopReductionDayStatisticRepo.GetAsync(x => x.MallID == model.MallID && x.ShopID == model.ShopID && x.CreateDate == model.CreateTime.Date);
                    await shopReductionDayStatisticRepo.FindOneAndUpdateAsync(x => x.MallID == model.MallID && x.ShopID == model.ShopID && x.CreateDate == model.CreateTime.Date, x => x
                             .Set(u => u.TotalCount, entity.TotalCount - 1)
                             .Set(u => u.TotalOrderPrice, entity.TotalOrderPrice - model.Amount)
                             .Set(u => u.UpdateTime, DateTime.Now));
                }
            }
            catch { }
        }
    }
}
