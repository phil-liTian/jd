using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    /// <summary>
    /// 事件
    /// </summary>
    public class EventHandleService : BasicParkService
    {

        public async Task NodeTask()
        {
            var taskList = await eventUnitRepo.getListByTime(DateTime.Now);
            foreach (var item in taskList)
            {
                var curItem = await eventUnitRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Status == Park.Enum.Status.Normal
                , x => x.Set(m => m.Status, Park.Enum.Status.Freezed)
                .Set(m => m.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                if (curItem == null)
                {
                    continue;
                }

                var iEventHandle = await EventUnitFactory.CreateEventHandle(curItem.Type);
                if (iEventHandle != null)
                {
                    await iEventHandle.EventHandle(curItem);
                }

                await eventUnitRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Status == Park.Enum.Status.Freezed
                , x => x.Set(m => m.Status, Park.Enum.Status.Deleted)
                .Set(m => m.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                //await eventUnitRepo.FindOneAndDeleteAsync(x => x.ID == item.ID, writeConcern: WriteConcern.Acknowledged);
            }
        }


        public async Task NodeTaskInOut()
        {
            var taskList = await eventUnitRepo.getListByTimeAndType(DateTime.Now, 1);
            foreach (var item in taskList)
            {
                var curItem = await eventUnitRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Status == Park.Enum.Status.Normal
                , x => x.Set(m => m.Status, Park.Enum.Status.Freezed)
                .Set(m => m.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                if (curItem == null)
                {
                    continue;
                }

                var iEventHandle = await EventUnitFactory.CreateEventHandle(curItem.Type);
                if (iEventHandle != null)
                {
                    await iEventHandle.EventHandle(curItem);
                }

                await eventUnitRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Status == Park.Enum.Status.Freezed
                , x => x.Set(m => m.Status, Park.Enum.Status.Deleted)
                .Set(m => m.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                //await eventUnitRepo.FindOneAndDeleteAsync(x => x.ID == item.ID, writeConcern: WriteConcern.Acknowledged);
            }
        }

        public static BaseRepository.ParkExternCallRepo parkExternCallRepo =RepositoryContainer.Resolve<BaseRepository.ParkExternCallRepo>();
        public async Task NodeTaskOther()
        {
            var taskList = await eventUnitRepo.getListByTimeAndType(DateTime.Now, 0);
            foreach (var item in taskList)
            {
                var curItem = await eventUnitRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Status == Park.Enum.Status.Normal
                , x => x.Set(m => m.Status, Park.Enum.Status.Freezed)
                .Set(m => m.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                if (curItem == null)
                {
                    continue;
                }

                var iEventHandle = await EventUnitFactory.CreateEventHandle(curItem.Type);
                if (iEventHandle != null)
                {
                    await iEventHandle.EventHandle(curItem);
                }

                await eventUnitRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Status == Park.Enum.Status.Freezed
                , x => x.Set(m => m.Status, Park.Enum.Status.Deleted)
                .Set(m => m.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                //await eventUnitRepo.FindOneAndDeleteAsync(x => x.ID == item.ID, writeConcern: WriteConcern.Acknowledged);
            }
        }

        /// <summary>
        /// 清理已完成订单
        /// </summary>
        /// <returns></returns>
        public async Task NodeTaskClear()
        {
            var taskList = await eventUnitRepo.GetClearNodeList(DateTime.Now.AddDays(-3));
            if (taskList?.Count > 0)
            {
                var ids = taskList.Select(x => x.ID).ToList();
                await eventUnitRepo.DeleteManyAsync(x => ids.Contains(x.ID));
            }
        }

    }
}
