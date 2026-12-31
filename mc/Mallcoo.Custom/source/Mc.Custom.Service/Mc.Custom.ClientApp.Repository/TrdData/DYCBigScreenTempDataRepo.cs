using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.TrdData;
using Mc.Custom.Enum.TrdData;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.TrdData
{
    public class DYCBigScreenTempDataRepo : CustomBaseRepository_Mongo<DYCBigScreenTempData, long>
    {

        public async Task<List<DYCBigScreenTempData>> GetDayDatas(long mallId, DateTime date, DYCBigScreenTempDataTypeEnum type)
        {
            var endTime = date.AddDays(1);
            var datas = await GetListAsync(o => o.MallID == mallId && o.Time >= date && o.Time < endTime && o.Type == type);
            if (datas == null)
            {
                datas = new List<DYCBigScreenTempData>();
            }
            return datas;
        }
        public async Task<DYCBigScreenTempData> GetDayData(long mallId, DateTime date, DYCBigScreenTempDataTypeEnum type)
        {
            var data = await GetAsync(o => o.MallID == mallId && o.Time == date && o.Type == type);
            if (data == null)
            {
                data = new DYCBigScreenTempData();
            }
            return data;
        }

        public async Task<List<DYCBigScreenTempData>> GetMonthlyDatas(long mallId, DateTime date, DYCBigScreenTempDataTypeEnum type)
        {
            //当月01号
            var startTime = date.Date.AddDays(1 - date.Day);
            //今日0点
            var endTime = date.Date.AddDays(1);
            var datas = await GetListAsync(o => o.MallID == mallId && o.Time >= startTime && o.Time < endTime && o.Type == type);
            if (datas == null)
            {
                datas = new List<DYCBigScreenTempData>();
            }
            return datas;
        }

        public async Task Save(DYCBigScreenTempData entity)
        {
            var filter = Filter.Where(o => o.MallID == entity.MallID && o.Type == entity.Type && o.Time == entity.Time && o.ItemID == entity.ItemID && o.ItemCode == entity.ItemCode && o.ItemName == entity.ItemName);
            var flag = await ExistsAsync(filter);
            if (flag)
            {
                var updater = Update
                .Set(o => o.UpdateTime, entity.UpdateTime)
                .Set(o => o.Data, entity.Data)
                .Set(o => o.Data2, entity.Data2);
                await UpdateOneAsync(filter, updater);
            }
            else
            {
                await InsertAsync(entity);
            }
        }
        public async Task Inc(DYCBigScreenTempData entity)
        {
            var filter = Filter.Where(o => o.MallID == entity.MallID && o.Type == entity.Type && o.Time == entity.Time && o.ItemID == entity.ItemID && o.ItemCode == entity.ItemCode && o.ItemName == entity.ItemName);
            var flag = await ExistsAsync(filter);
            if (flag)
            {
                var updater = Update
                .Set(o => o.UpdateTime, entity.UpdateTime)
                .Inc(o => o.Data, entity.Data)
                .Inc(o => o.Data2, entity.Data2);
                await UpdateOneAsync(filter, updater);
            }
            else
            {
                await InsertAsync(entity);
            }
        }
    }
}
