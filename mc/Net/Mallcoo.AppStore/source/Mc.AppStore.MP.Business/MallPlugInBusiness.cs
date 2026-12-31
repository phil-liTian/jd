using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.MP.Repository;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.AppStore.Entity;
using Mc.AppStore.Code;
using Mc.AppStore.Enum;
using Mc.Mall.Code;

namespace Mc.AppStore.MP.Business
{
    /// <summary>
    /// 商场插件基础信息
    /// </summary>
    public class MallPlugInBusiness
    {
        private static MallPluginRespository mallPlugInBaseInfoRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallPluginRespository>();
        private static PlugInRepository plugInRepository = MongoDB.Repository.RepositoryContainer.Resolve<PlugInRepository>();

        /// <summary>
        /// 查询商场的插件
        /// </summary>
        /// <param name="mallPluginID"></param>
        /// <returns></returns>
        public static async Task<MallPlugin> GetModel(long mallPluginID)
        {
            return await mallPlugInBaseInfoRepo.GetAsync(e=>e.ID == mallPluginID);
        }


        /// <summary>
        /// 判断商场是否已添加该插件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public static async Task<MallPlugin> GetPlugInBaseInfo(long mallID, long pid)
        {
            return await mallPlugInBaseInfoRepo.GetAsync(e => e.MallID == mallID && e.PID == pid && e.Status != MallPlugInStatus.Delete && e.Status != MallPlugInStatus.Canceled);
        }

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateModel(MallPlugin model)
        {
            var result = await mallPlugInBaseInfoRepo.UpdateOneAsync(MallPluginRespository.Filter.Where(e => e.ID == model.ID), model, writeConcern:WriteConcern.Acknowledged);
            return result.ModifiedCount > 0;
        }
        
        /// <summary>
        /// 添加信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task AddModel(MallPlugin model)
        {
            await mallPlugInBaseInfoRepo.InsertAsync(model);
        }

        /// <summary>
        /// 查询插件列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pID"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="isFree"></param>
        /// <param name="beginEndTime"></param>
        /// <param name="endEndTime"></param>
        /// <param name="sortBy"></param>
        /// <param name="sortDir"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<long,List<MallPlugin>>> GetList(long? mallID,long? pID,string name,MallPlugInStatus? status,bool? isFree, bool? isExpired, DateTime? beginEndTime, DateTime? endEndTime,string pluginTypeID,string sortBy,string sortDir,int pageIndex,int pageSize)
        {
            var filterdef = MallPluginRespository.Filter;
            var filter = filterdef.Where(e => e.Status != MallPlugInStatus.Delete);

            if (mallID.HasValue && mallID.Value > 0)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.MallID == mallID));
            }
            if (pID.HasValue && pID.Value > 0)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.PID == pID));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.PName.Contains(name.Trim())));
            }
            if (status.HasValue)
            {
                if(status.Value == MallPlugInStatus.Expired)
                {
                    filter = filterdef.And(filter, filterdef.Where(e => e.Status != MallPlugInStatus.Freezed && e.Status != MallPlugInStatus.Canceled && e.EndTime < DateTime.Now));
                }
                else if (status.Value == MallPlugInStatus.NotStarted)
                {
                    filter = filterdef.And(filter, filterdef.Where(e => e.Status != MallPlugInStatus.Freezed && e.Status != MallPlugInStatus.Canceled && e.StartTime > DateTime.Now));
                }
                else if (status.Value == MallPlugInStatus.Normal)
                {
                    filter = filterdef.And(filter, filterdef.Where(e => e.Status != MallPlugInStatus.Freezed && e.Status != MallPlugInStatus.Canceled && e.StartTime < DateTime.Now && e.EndTime > DateTime.Now));
                }
                else if (status.Value == MallPlugInStatus.Canceled)
                {
                    filter = filterdef.And(filter, filterdef.Where(e => e.Status == MallPlugInStatus.Canceled));

                }
                else if (status.Value == MallPlugInStatus.Freezed)
                {
                    filter = filterdef.And(filter, filterdef.Where(e => e.Status == MallPlugInStatus.Freezed));
                }
                //filter = filterdef.And(filter, filterdef.Where(e => e.Status == status));
            }
            if (isFree.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.IsFree == isFree));
            }

            if(isExpired.HasValue)
            {
                if(isExpired.Value)
                {
                    filter = filterdef.And(filter, filterdef.Where(e => e.EndTime < DateTime.Now.AddMonths(1) && e.EndTime >= DateTime.Now));
                }
                else
                {
                    filter = filterdef.And(filter, filterdef.Where(e => e.EndTime > DateTime.Now.AddMonths(1)));
                }
            }

            if (beginEndTime.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.EndTime >= beginEndTime));
            }
            if (endEndTime.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.EndTime <= endEndTime));
            }
            if(!string.IsNullOrEmpty(pluginTypeID))
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.PPlugInTypeID == pluginTypeID));
            }

            var sort = MallPluginRespository.Sort.Descending(e => e.CreateTime).Descending(e => e.Rank);
            if (!string.IsNullOrEmpty(sortBy) && !string.IsNullOrEmpty(sortDir))
            {
                sort = sortDir == "desc" ? MallPluginRespository.Sort.Descending(sortBy) : MallPluginRespository.Sort.Ascending(sortBy);
            }

            var list = await mallPlugInBaseInfoRepo.GetListAsync(filter,sort:sort,limit:pageSize,skip:(pageIndex-1)*pageSize);
            var count = await mallPlugInBaseInfoRepo.CountAsync(filter);
            return new Tuple<long,List<MallPlugin>>(count,list);
        }

        /// <summary>
        /// 更新过期状态
        /// </summary>
        /// <returns></returns>
        public static async Task UpdateExpiredPlugInBaseInfo()
        {
            await mallPlugInBaseInfoRepo.UpdateManyAsync(MallPluginRespository.Filter.Where(e => e.Status == MallPlugInStatus.NotStarted && e.StartTime <= DateTime.Now && e.EndTime >= DateTime.Now), MallPluginRespository.Update.Set(e => e.Status, MallPlugInStatus.Normal));
            await mallPlugInBaseInfoRepo.UpdateManyAsync(MallPluginRespository.Filter.Where(e => e.Status == MallPlugInStatus.Normal && e.EndTime < DateTime.Now), MallPluginRespository.Update.Set(e => e.Status, MallPlugInStatus.Expired));
            await mallPlugInBaseInfoRepo.UpdateManyAsync(MallPluginRespository.Filter.Where(e => e.Status == MallPlugInStatus.Normal && e.StartTime > DateTime.Now), MallPluginRespository.Update.Set(e => e.Status, MallPlugInStatus.NotStarted));
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateStatus(long id, MallPlugInStatus status, string remark)
        {
            var result = await mallPlugInBaseInfoRepo.UpdateOneAsync(MallPluginRespository.Filter.Where(e => e.ID == id), MallPluginRespository.Update.Set(e => e.Status, status).Set(e => e.Remark, remark),writeConcern:WriteConcern.Acknowledged);
            return result.ModifiedCount > 0;
        }   

        /// <summary>
        /// 查询商场所有的插件信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<MallPlugin>> GetMallPlugInListByMallID(long mallID)
        {
            return await mallPlugInBaseInfoRepo.GetListAsync(MallPluginRespository.Filter.Where(e => e.MallID == mallID && e.Status != MallPlugInStatus.Canceled && e.Status != MallPlugInStatus.Delete), sort: MallPluginRespository.Sort.Descending(e => e.Status));
        }


        /// <summary>
        /// 获取插件列表
        /// </summary>
        /// <param name="PID"></param>
        /// <returns></returns>
        public static async Task<List<MallPlugin>> GetMallPlugInListByPID(long PID)
        {
            return await mallPlugInBaseInfoRepo.GetListAsync(MallPluginRespository.Filter.Where(e => e.PID == PID && e.Status != MallPlugInStatus.Canceled && e.Status != MallPlugInStatus.Delete), sort: MallPluginRespository.Sort.Descending(e => e.Status));
        }

        /// <summary>
        /// 查询某插件是否正在被使用
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public static async Task<bool> PluginIsUsed(long pid)
        {
            return await mallPlugInBaseInfoRepo.ExistsAsync(MallPluginRespository.Filter.Where(e => e.PID == pid && e.PlugInStatus == PlugInStatus.Normal));
        }

        /// <summary>
        /// 修改插件地址
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateMallPlugInUrl(long pid,string nurl,long mallid = 0)
        {
            var filter = MallPluginRespository.Filter.Where(e => e.PID == pid);
            if (mallid > 0 )
            {
                filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.MallID == mallid));

            }
            var result = await mallPlugInBaseInfoRepo.UpdateManyAsync(filter, MallPluginRespository.Update.Set(e => e.PUrl, nurl), writeConcern: WriteConcern.Acknowledged);
            return result.ModifiedCount > 0;
        }

        /// <summary>
        /// 导出列表查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pID"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="isFree"></param>
        /// <param name="isExpired"></param>
        /// <param name="beginEndTime"></param>
        /// <param name="endEndTime"></param>
        /// <returns></returns>
        public static async Task<List<MallPlugin>> GetList(long? mallID, long? pID, string name, MallPlugInStatus? status, bool? isFree, bool? isExpired, DateTime? beginEndTime, DateTime? endEndTime,string pluginTypeID)
        {
            var filter = MallPluginRespository.Filter.Where(e => e.Status != MallPlugInStatus.Delete);

            if (mallID.HasValue && mallID.Value > 0)
            {
                filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.MallID == mallID));
            }
            if (pID.HasValue && pID.Value > 0)
            {
                filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.PID == pID));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.PName.Contains(name.Trim())));
            }
            if (status.HasValue)
            {
                if (status.Value == MallPlugInStatus.Expired)
                {
                    filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.Status != MallPlugInStatus.Freezed && e.Status != MallPlugInStatus.Canceled && e.EndTime < DateTime.Now));
                }
                else if (status.Value == MallPlugInStatus.NotStarted)
                {
                    filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.Status != MallPlugInStatus.Freezed && e.Status != MallPlugInStatus.Canceled && e.StartTime > DateTime.Now));
                }
                else if (status.Value == MallPlugInStatus.Normal)
                {
                    filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.Status != MallPlugInStatus.Freezed && e.Status != MallPlugInStatus.Canceled && e.StartTime < DateTime.Now && e.EndTime > DateTime.Now));
                }
                else if (status.Value == MallPlugInStatus.Canceled)
                {
                    filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.Status == MallPlugInStatus.Canceled));

                }
                else if (status.Value == MallPlugInStatus.Freezed)
                {
                    filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.Status == MallPlugInStatus.Freezed));
                }
                //filter = filterdef.And(filter, filterdef.Where(e => e.Status == status));
            }
            if (isFree.HasValue)
            {
                filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.IsFree == isFree));
            }

            if (isExpired.HasValue)
            {
                if (isExpired.Value)
                {
                    filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.EndTime < DateTime.Now.AddMonths(1) && e.EndTime >= DateTime.Now));
                }
                else
                {
                    filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.EndTime > DateTime.Now.AddMonths(1)));
                }
            }

            if (beginEndTime.HasValue)
            {
                filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.EndTime >= beginEndTime));
            }
            if (endEndTime.HasValue)
            {
                filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.EndTime <= endEndTime));
            }
            if (!string.IsNullOrEmpty(pluginTypeID))
            {
                filter = MallPluginRespository.Filter.And(filter, MallPluginRespository.Filter.Where(e => e.PPlugInTypeID == pluginTypeID));
            }

            var sort = MallPluginRespository.Sort.Descending(e => e.MallID).Descending(e => e.Rank);

            return await mallPlugInBaseInfoRepo.GetListAsync(filter, sort: sort);
        }

        /// <summary>
        /// 获取商场我的应用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<long, List<MallPlugin>>> GetMallPluginList(long mallID, Code.MallPlugInStatus? status, int pageIndex = 1, int pageSize = 10,string name="")
        {
            var pluginList = await plugInRepository.GetListAsync();
            Plugin plugin = null;
            if (!string.IsNullOrEmpty(name))
            {
                var res = await mallPlugInBaseInfoRepo.GetMallPluginList(mallID, status, 1, 99999999);
                foreach (var item in res.Item2)
                {
                    plugin = pluginList.Find(t => t.ID == item.PID);
                    item.PName = plugin.Name;
                    item.PPhoto = plugin.Photo;
                    item.ManualTitle = plugin.ManualTitle;
                    item.ManualVersionTime = plugin.ManualVersionTime;
                    item.ManualContent = plugin.ManualContent;
                }
                var list = res.Item2.Where(t => t.PName.Contains(name)).ToList();

                var mallPlugin = res.Item2.Where(t => t.PName.Contains(name)).Skip((pageIndex-1) * pageSize).Take(pageSize).ToList();

                return new Tuple<long, List<MallPlugin>>(list.Count, mallPlugin);
            }
            else 
            {
                var res = await mallPlugInBaseInfoRepo.GetMallPluginList(mallID, status, pageIndex, pageSize);
                foreach (var item in res.Item2)
                {
                    item.PName = pluginList.Find(t => t.ID == item.PID).Name;
                    item.PPhoto = pluginList.Find(t => t.ID == item.PID).Photo;
                    item.ManualTitle = pluginList.Find(t => t.ID == item.PID).ManualTitle;
                    item.ManualVersionTime = pluginList.Find(t => t.ID == item.PID).ManualVersionTime;
                    item.ManualContent = pluginList.Find(t => t.ID == item.PID).ManualContent;
                }

                return res;
            }
            
         
        }
    }
}
