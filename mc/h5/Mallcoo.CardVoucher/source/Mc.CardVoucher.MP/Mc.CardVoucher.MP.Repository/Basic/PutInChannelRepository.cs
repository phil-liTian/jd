using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.Enum;
using MongoDB.Repository;

namespace Mc.CardVoucher.MP.Repository.Basic
{
    /// <summary>
    /// 投放渠道仓储
    /// </summary>
    public class PutInChannelRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<PutInChannel, long>
    {

        #region 获取最大投放渠道编号

        /// <summary>
        /// 获取最大投放渠道编号
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetMaxRuleNo()
        {
            var picr = await this.GetAsync(filter: Filter.Gte(nameof(PutInChannel.ID), 0), projection: Projection.Include(nameof(PutInChannel.ChannelNo)), sort: Sort.Descending(p => p.ID));

            return picr == null ? null : picr.ChannelNo;
        }

        #endregion

        #region 获取投放渠道

        /// <summary>
        /// 获取投放渠道
        /// </summary>
        /// <param name="picID">投放渠道ID</param>
        /// <returns></returns>
        public Task<PutInChannel> Get(long picID)
        {
            return this.GetAsync(x => x.ID == picID);
        }

        #endregion

        #region 分页查询[后台]

        /// <summary>
        /// 分页查询[后台]
        /// </summary>
        /// <param name="cvi">投放渠道实体</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<Tuple<List<PutInChannel>, long>> GetPageList(PutInChannel pic, int pageSize = 10, int pageIndex = 1)
        {
            //取得查询条件
            var filter = GetSelectWhere(pic);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);

            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip);

            return new Tuple<List<PutInChannel>, long>(dataList, count);
        }

        #endregion

        #region 投放渠道新增

        /// <summary>
        /// 投放渠道新增
        /// </summary>
        /// <param name="pic"></param>
        /// <returns></returns>
        public Task Add(PutInChannel pic)
        {
            return this.InsertAsync(pic);
        }

        #endregion

        #region 获取查询条件

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="pic">投放渠道实体</param>     
        /// <returns></returns>
        private FilterDefinition<PutInChannel> GetSelectWhere(PutInChannel pic)
        {
            var filter = Filter.Empty;

            if (!string.IsNullOrEmpty(pic.ChannelNo))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(PutInChannel.ChannelNo), pic.ChannelNo));
            }

            if (!string.IsNullOrEmpty(pic.Name))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(PutInChannel.Name), pic.Name));
            }

            if (pic.State > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(PutInChannel.State), pic.State));
            }

            return filter;
        }



        #endregion

        #region 判断渠道名称是否存在

        /// <summary>
        /// 判断渠道名称是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name">name</param>
        /// <returns></returns>
        public async Task<bool> IsNameExists(long? id, string name)
        {
            var filter = Filter.Eq(nameof(PutInChannel.Name), name);
            if (id.HasValue && id.Value > 0)
            {
                filter = filter & Filter.Where(x => x.ID != id.Value);
                return await base.GetAsync(filter) != null;
            }
            else
            {
                return await base.GetAsync(filter) != null;
            }
        }

        #endregion 
        /// <summary>
        /// 修改渠信息
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="channelNo">渠道编号</param>
        /// <param name="name">渠道名称</param>
        /// <param name="channel">对应的枚举值</param>
        /// <param name="desc">描述</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updatorName">修改人</param>
        /// <param name="state">状态</param>
        /// <returns></returns>
        public Task PicModify(long id, string channelNo, string name, CouponChangeChannelV2 channel, string desc, ChannelType channelType
            , List<long> mallIDList, long updateID, string updatorName, State state)
        {
            return base.FindOneAndUpdateAsync((x => x.ID == id), u => u.Set(x => x.ChannelNo, channelNo).Set(x => x.Name, name).Set(x => x.Desc, desc)
            .Set(x => x.ChannelEnumValue, channel).Set(x => x.ChannelType, channelType).Set(x => x.MallIDList, mallIDList)
            .Set(x => x.UpdateID, updateID).Set(x => x.UpdateName, updatorName).Set(x => x.State, state).Set(x => x.UpdateTime, DateTime.Now));
        }

        public Task DisablePic(long id, State state, long uid, string uname)
        {
            return base.FindOneAndUpdateAsync((x => x.ID == id), u => u.Set(x => x.State, state).Set(x => x.UpdateID, uid).Set(x => x.UpdateName, uname).Set(x => x.UpdateTime, DateTime.Now));
        }

        #region 获取所有可用的投放渠道基础信息
        /// <summary>
        /// 获取所有可用的投放渠道基础信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<PutInChannel>> GetList()
        {
            var filter = Filter.Where(x => x.State == State.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.ChannelEnumValue);
            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 获取当前可以展示的渠道（发券业务渠道）
        /// <summary>
        /// 获取当前可以展示的渠道（发券业务渠道）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<PutInChannel>> GetListBySendBusiness(long mallID)
        {
            //标准业务，或者此商场的定制业务
            var filter = Filter.Where(x => x.ChannelType == ChannelType.Standard || (x.ChannelType == ChannelType.Custom && x.MallIDList.Contains(mallID)));
            var projection = Projection.Include(x => x.ID).Include(x => x.ChannelEnumValue).Include(x => x.Name);

            return await GetListAsync(filter, projection);
        }
        #endregion
    }
}
