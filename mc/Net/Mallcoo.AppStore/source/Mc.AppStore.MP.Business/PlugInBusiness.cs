using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.Code;
using Mc.AppStore.MP.Repository;
using Mc.AppStore.Entity;

namespace Mc.AppStore.MP.Business
{
    /// <summary>
    /// 插件基础信息业务逻辑操作
    /// </summary>
    public class PlugInBusiness
    {

        private static PlugInRepository plugInRepo = MongoDB.Repository.RepositoryContainer.Resolve<PlugInRepository>();

        /// <summary>
        /// 查询申请列表数据
        /// </summary>
        private static ApplyInfoRepository applyInfoRepository = MongoDB.Repository.RepositoryContainer.Resolve<ApplyInfoRepository>();

        /// <summary>
        /// 根据ID查询实体
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<Plugin> GetModelByID(long id)
        {
            return await plugInRepo.GetModelByID(id);
        }

        /// <summary>
        /// 创建ID
        /// </summary>
        /// <returns></returns>
        public static async Task<long> CreateIncIDAsync()
        {
            return await plugInRepo.CreateIncIDAsync();
        }

        /// <summary>
        /// 新增或者编辑
        /// </summary>
        /// <param name="model"></param>
        /// <param name="isAdd"></param>
        /// <returns></returns>
        public static async Task AddOrUpdate(Plugin model, bool isAdd = true)
        {
            if (isAdd)
            {
                await plugInRepo.Add(model);
            }
            else
            {
                await plugInRepo.Update(model);
            }
        }

        /// <summary>
        /// 获取插架列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<Plugin>> GetList()
        {
            return await plugInRepo.GetPlugInList();
        }

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<long, List<Plugin>>> GetPluginList(string twoPluginTypeID,string name, PlugInStatus? status, string pluginTypeID, string sortBy, string sortDir, int pageIndex = 1, int pageSize = 10)
        {
           return await plugInRepo.GetPluginList(twoPluginTypeID, name, status, pluginTypeID, sortBy, sortDir, pageIndex, pageSize);
        }

        /// <summary>
        /// 更新权重
        /// </summary>
        /// <param name="id"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        public static async Task UpdatePlugInRank(long id,int rank)
        {
            await plugInRepo.UpdatePlugInRank(id, rank);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task UpdatePlugInStatus(long id, PlugInStatus status, string remark)
        {
            await plugInRepo.UpdatePlugInStatus(id, status,remark);
        }


        public static async Task UpdateAllBuyDesc(string buyDesc)
        {
            await plugInRepo.UpdateAllBuyDesc(buyDesc);
        }

        /// <summary>
        /// 判断插件类型是否被使用
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public static async Task<bool> IsUsedPluginType(string typeId)
        {
            return await plugInRepo.IsUsedPluginType(typeId);
        }

        public static async Task<bool> IsUsedTwoPluginType(string typeId)
        {
            return await plugInRepo.IsUsedTwoPluginType(typeId);
        }

        



        /// <summary>
        /// 查询申请单信息
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<long, List<ApplyInfo>>> GetAppInfoList(int pageIndex,int pageSize)
        {
            var count = await applyInfoRepository.CountAsync(ApplyInfoRepository.Filter.Where(e => true));
            var list = await applyInfoRepository.GetListAsync(ApplyInfoRepository.Filter.Where(e => true), sort: ApplyInfoRepository.Sort.Descending(e => e.ApplyTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<ApplyInfo>>(count, list);
        }
    }
}
