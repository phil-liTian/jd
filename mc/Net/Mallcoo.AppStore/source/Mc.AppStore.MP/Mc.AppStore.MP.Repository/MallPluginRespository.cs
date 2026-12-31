using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.BaseRepository.Mongo;
using Mc.AppStore.Code;
using Mc.AppStore.Entity;
using MongoDB.Driver;


namespace Mc.AppStore.MP.Repository
{
    public class MallPluginRespository : AppStoreBaseRepository_Mongo<MallPlugin, long>
    {
        /// <summary>
        /// 插件是否可用
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MallPlugin> GrantedMallPlugin(long? pid,string serialNo,long mallID)
        {
            if (pid.HasValue && pid.Value > 0)
            {
                return await base.GetAsync(e => e.PID == pid && e.MallID == mallID && e.Status != Code.MallPlugInStatus.Canceled && e.Status != Code.MallPlugInStatus.Delete);
            }
            if(!string.IsNullOrEmpty(serialNo))
            {
                return await base.GetAsync(e => e.PSerialNo == serialNo && e.MallID == mallID && e.Status != Code.MallPlugInStatus.Canceled && e.Status != Code.MallPlugInStatus.Delete);
            }
            return null;
        }

        /// <summary>
        /// 插件是否可用【多商场】
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MallPlugin>> GrantedMallListPlugin(long? pid, string serialNo, List<long> mallIDList)
        {
            if (pid.HasValue && pid.Value > 0)
            {
                return await base.GetListAsync(e => e.PID == pid && mallIDList.Contains(e.MallID) && e.Status != Code.MallPlugInStatus.Canceled && e.Status != Code.MallPlugInStatus.Delete);
            }
            if (!string.IsNullOrEmpty(serialNo))
            {
                return await base.GetListAsync(e => e.PSerialNo == serialNo && mallIDList.Contains(e.MallID) && e.Status != Code.MallPlugInStatus.Canceled && e.Status != Code.MallPlugInStatus.Delete);
            }
            return null;
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task UpdateMallPlugInStatus(long id, Code.MallPlugInStatus status)
        {
            var updator = Builders<MallPlugin>.Update.Set(e => e.Status, status);
            await base.UpdateOneAsync(e => e.ID == id, updator);
        }

        /// <summary>
        /// 获取商场我的应用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<long, List<MallPlugin>>> GetMallPluginList(long mallID, Code.MallPlugInStatus? status, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(e => e.MallID == mallID);
            filter = Filter.And(filter, Filter.Where(e => e.Status != MallPlugInStatus.Canceled && e.Status != MallPlugInStatus.Delete));

            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status));
            }
            var sort = Sort.Descending(e=>e.Status).Ascending(e=>e.EndTime).Descending(e => e.Rank);
            var count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return new Tuple<long, List<MallPlugin>>(count, list);

        }

        public async Task<List<MallPlugin>> GetMallPluginListByID(long? pid, string serialNo)
        {
            if (pid.HasValue && pid.Value > 0)
            {
                return await base.GetListAsync(e => e.PID == pid && e.Status != Code.MallPlugInStatus.Canceled && e.Status != Code.MallPlugInStatus.Delete);
            }
            if (!string.IsNullOrEmpty(serialNo))
            {
                return await base.GetListAsync(e => e.PSerialNo == serialNo && e.Status != Code.MallPlugInStatus.Canceled && e.Status != Code.MallPlugInStatus.Delete);
            }
            return null;
        }

        #region 根据商场ID与插件ID集合查询商场购买过的插件列表
        /// <summary>
        /// 根据商场ID与插件ID集合查询商场购买过的插件列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pIDList">应用ID集合</param>
        /// <returns></returns>
        public async Task<List<MallPlugin>> GetMallPluginListByPids(long mallID,List<long> pIDList)
        {
            var filter = Filter.And(
                         Filter.Eq(x => x.MallID,mallID),
                         Filter.In(x => x.PID, pIDList)
                );
            var projection = Projection.Include(x => x.PID)
                                       .Include(x => x.Status)
                                       .Include(x => x.PName);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 获取商场购买插件详情
        /// <summary>
        /// 获取商场购买插件详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pID"></param>
        /// <returns></returns>
        public async Task<MallPlugin> GetMallPluginDetail(long mallID, long? pID,string pSerialNo)
        {
            var filter = Filter.Where(e => e.MallID == mallID);
            if (pID.HasValue) {
                filter = Filter.And(filter, Filter.Where(e => e.PID == pID));
            }
            if (!string.IsNullOrEmpty(pSerialNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.PSerialNo == pSerialNo));
            }
            var sort = Sort.Descending(e => e.CreateTime);

            return await base.GetAsync(filter: filter, sort: sort);
        }
        #endregion
    }
}
