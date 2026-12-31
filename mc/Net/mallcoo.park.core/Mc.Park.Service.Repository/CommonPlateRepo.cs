using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 常用车牌
    /// </summary>
    public class CommonPlateRepo : BaseRepository<Entity.CommonPlate, string>
    {
        public CommonPlateRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 车牌类型，非常规类型集合
        /// </summary>
        public static List<int> CarInputTypeList = new List<int>()
        {
            1
        };

        public async Task AddorUpdate(Entity.CommonPlate plate)
        {
            //await FindOneAndUpdateAsync(x => x.MallID == plate.MallID /*&& x.ParkID == plate.ParkID*/ && x.UID == plate.UID && x.OpenId == plate.OpenId && x.PlateNo == plate.PlateNo, plate, true);
            //await FindOneAndUpdateAsync(x => x.MallID == plate.MallID /*&& x.ParkID == plate.ParkID*/ && (x.UID == plate.UID || x.OpenId == plate.OpenId || x.UUID == plate.UUID) && x.PlateNo == plate.PlateNo && x.IsPayed == plate.IsPayed, plate, true);
            var filter = GetAddFilter(plate);
            await FindOneAndUpdateAsync(filter, plate, true);
        }

        public FilterDefinition<Entity.CommonPlate> GetAddFilter(Entity.CommonPlate plate)
        {
            List<FilterDefinition<Entity.CommonPlate>> filterList = new List<FilterDefinition<Entity.CommonPlate>>();
            filterList.Add(Filter.Where(x => x.MallID == plate.MallID && x.PlateNo == plate.PlateNo && x.IsPayed == plate.IsPayed));
            if (plate.CarInputType > 0)
            {
                filterList.Add(Filter.Where(x => x.CarInputType == plate.CarInputType));
            }
            else
            {
                filterList.Add(Filter.Where(x => !CarInputTypeList.Contains(x.CarInputType)));
            }
            if (plate.UID > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == plate.UID));
            }
            else if (!string.IsNullOrWhiteSpace(plate.UUID))
            {
                filterList.Add(Filter.Where(x => x.UUID == plate.UUID));
            }
            else if (!string.IsNullOrWhiteSpace(plate.OpenId))
            {
                filterList.Add(Filter.Where(x => x.OpenId == plate.OpenId));
            }
            
            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<CommonPlate>> GetPlateNoListByUIDOrOpenId(long mallID, long parkId, long uid, string openId, string uuid, int carInputType, int pageSizeC = 10)
        {
            int pageIndex = 1, pageSize = Math.Min(1000, pageSizeC);
            if (uid > 0 || !string.IsNullOrWhiteSpace(openId) || !string.IsNullOrWhiteSpace(uuid))
            {
                var filter = GetFilter(mallID, parkId, uid, openId, uuid, carInputType);
                return await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            } 
            else
            {
                return new List<CommonPlate>();
            }
        }

        public FilterDefinition<Entity.CommonPlate> GetFilter(long mallId, long parkId, long uid, string openId, string uuid, int carInputType)
        {
            List<FilterDefinition<Entity.CommonPlate>> filterList = new List<FilterDefinition<Entity.CommonPlate>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId));
            if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }
            else if (!string.IsNullOrWhiteSpace(openId))
            {
                filterList.Add(Filter.Where(x => x.OpenId == openId));
            }
            else if (!string.IsNullOrWhiteSpace(uuid))
            {
                filterList.Add(Filter.Where(x => x.UUID == uuid));
            }

            if (parkId > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkId));
            }
            filterList.Add(Filter.Where(x => x.Status == Status.Normal));
            if (carInputType > 0)
            {
                filterList.Add(Filter.Where(x => x.CarInputType == carInputType));
            }
            else // 支持旧数据查询
            {
                filterList.Add(Filter.Where(x => !CarInputTypeList.Contains(x.CarInputType)));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

        //public async Task<List<string>> GetPlateNoListByUIDOrOpenId(long mallID, long parkId, long uid, string openId)
        //{
        //    if (uid > 0)
        //        return await DistinctAsync(fieldExp: x => x.PlateNo, filterExp: x => x.MallID == mallID /*&& x.ParkID == parkId*/ && x.UID == uid && x.Status == Status.Normal);
        //    else if (!string.IsNullOrWhiteSpace(openId))
        //        return await DistinctAsync(fieldExp: x => x.PlateNo, filterExp: x => x.MallID == mallID /*&& x.ParkID == parkId*/ && x.OpenId == openId && x.Status == Status.Normal);
        //    else
        //        return new List<string>();
        //}

        public async Task DelPlateNoListByUIDOrOpenId(long mallID, long parkId, long uid, string openId, string uuid, int carInputType)
        {
            //if (uid > 0)
            //    await UpdateManyAsync(filterExp: x => x.MallID == mallID /*&& x.ParkID == parkId*/ && x.UID == uid && x.Status == Status.Normal, updateExp: x => x.Set(p => p.Status, Status.Deleted));
            //else if (!string.IsNullOrWhiteSpace(openId))
            //    await UpdateManyAsync(filterExp: x => x.MallID == mallID /*&& x.ParkID == parkId*/ && x.OpenId == openId && x.Status == Status.Normal, updateExp: x => x.Set(p => p.Status, Status.Deleted));
            if(carInputType > 0)
            {
                if (uid > 0)
                    await DeleteManyAsync(filterExp: x => x.MallID == mallID && x.UID == uid && x.CarInputType == carInputType);
                if (!string.IsNullOrWhiteSpace(uuid))
                    await DeleteManyAsync(filterExp: x => x.MallID == mallID && x.UUID == uuid && x.CarInputType == carInputType);
                if (!string.IsNullOrWhiteSpace(openId))
                    await DeleteManyAsync(filterExp: x => x.MallID == mallID && x.OpenId == openId && x.CarInputType == carInputType);
            }
            else
            {
                if (uid > 0)
                    await DeleteManyAsync(filterExp: x => x.MallID == mallID && x.UID == uid && !CarInputTypeList.Contains(x.CarInputType));
                if (!string.IsNullOrWhiteSpace(uuid))
                    await DeleteManyAsync(filterExp: x => x.MallID == mallID && x.UUID == uuid && !CarInputTypeList.Contains(x.CarInputType));
                if (!string.IsNullOrWhiteSpace(openId))
                    await DeleteManyAsync(filterExp: x => x.MallID == mallID && x.OpenId == openId && !CarInputTypeList.Contains(x.CarInputType));
            }
        }


    }
}
