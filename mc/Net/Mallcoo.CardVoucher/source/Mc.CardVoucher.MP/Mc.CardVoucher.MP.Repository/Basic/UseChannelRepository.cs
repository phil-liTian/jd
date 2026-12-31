using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository.Basic
{
    /// <summary>
    /// 核销业务仓储
    /// </summary>
    public class UseChannelRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<UseChannel, long>
    {
        #region 获取核销业务渠道【核销业务专用】
        /// <summary>
        /// 获取核销业务渠道【核销业务专用】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<UseChannel>> GetListByUseBusiness(long mallID)
        {
            //标准业务，或者此商场的定制业务
            var filter = Filter.Where(x => x.ChannelType == ChannelType.Standard || (x.ChannelType == ChannelType.Custom && x.MallIDList.Contains(mallID)));
            var projection = Projection.Include(x => x.ID).Include(x => x.ChannelEnumValue).Include(x => x.Name);

            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 获取所有核销业务渠道
        /// <summary>
        /// 获取所有核销业务渠道
        /// </summary>
        /// <returns></returns>
        public async Task<List<UseChannel>> GetAll()
        {
            return await GetListAsync(x => true);
        }
        #endregion

        #region 核销业务渠道列表及配置
        /// <summary>
        /// 核销业务渠道列表及配置分页
        /// </summary>
        /// <param name="useChannel"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<List<UseChannel>> GetPage(UseChannel useChannel, int pageSize, int pageIndex)
        {
            var filter = GetPageFilter(useChannel);
            var sort = Sort.Descending(x => x.ID);
            int skipCount = (pageIndex - 1) * pageSize;

            return await GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skipCount);
        }

        /// <summary>
        /// 核销业务渠道列表及配置总数量
        /// </summary>
        /// <param name="useChannel"></param>
        /// <returns></returns>
        public async Task<long> GetPageCount(UseChannel useChannel)
        {
            var filter = GetPageFilter(useChannel);

            return await CountAsync(filter);
        }

        /// <summary>
        /// 获取分页查询条件
        /// </summary>
        /// <param name="useChannel"></param>
        /// <returns></returns>
        private FilterDefinition<UseChannel> GetPageFilter(UseChannel useChannel)
        {
            var filter = Filter.Empty;

            if (!string.IsNullOrEmpty(useChannel.Name))
            {
                filter &= Filter.Where(x => x.Name.Contains(useChannel.Name));
            }

            return filter;
        }
        #endregion

        /// <summary>
        /// 获取ID对应的实体信息
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<UseChannel> GetByID(long id)
        {
            return await GetAsync(id);
        }

        #region 新增核销渠道
        /// <summary>
        /// 新增核销渠道
        /// </summary>
        /// <param name="uc"></param>
        /// <returns></returns>
        public async Task Add(UseChannel uc)
        {
            await InsertAsync(uc);
        }
        #endregion

        #region 修改渠道信息
        /// <summary>
        /// 修改渠道信息
        /// </summary>
        /// <param name="uc"></param>
        /// <returns></returns>
        public async Task UpdateEntity(UseChannel uc)
        {
            var filter = Filter.Where(x => x.ID == uc.ID);
            var update = Update.Set(x => x.Name, uc.Name).Set(x => x.ChannelEnumValue, uc.ChannelEnumValue).Set(x => x.ChannelType, uc.ChannelType)
                .Set(x => x.Desc, uc.Desc).Set(x => x.MallIDList, uc.MallIDList);

            await UpdateOneAsync(filter, update);
        }
        #endregion
    }
}
