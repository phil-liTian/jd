using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository.Basic;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 投放渠道服务
    /// </summary>
    public class PutInChannelService
    {
        #region 初始化

        /// <summary>
        ///投放渠道-异步仓储
        /// </summary>
        private PutInChannelRepositoryAsync bsRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<PutInChannelRepositoryAsync>();
            }
        }
        #endregion

        #region 根据IDList查询列表

        ///// <summary>
        ///// 根据IDList查询列表
        ///// </summary>
        ///// <param name="idList">ID集合</param>
        ///// <returns></returns>
        //public async Task<List<PutInChannel>> GetChannelListByIDList(List<string> idList)
        //{
        //    return await bsRepAsync.GetListAsync(x => idList.Contains(x.ChannelNo));
        //}

        /// <summary>
        /// 根据IDList查询列表
        /// </summary>
        /// <param name="idList">ID集合</param>
        /// <returns></returns>
        public async Task<List<PutInChannel>> GetChannelListByIDs(IEnumerable<long> ids)
        {
            return await bsRepAsync.GetListAsync(x => ids.Contains(x.ID));
        }

        #endregion

        /// <summary>
        /// 根据IDList查询列表
        /// </summary>
        /// <param name="idList">ID集合</param>
        /// <returns></returns>
        public async Task<PutInChannel> GetChannelByID(long id)
        {
            return await bsRepAsync.GetAsync(x => x.ID == id);
        }


        /// <summary>
        /// 禁用
        /// </summary>
        /// <param name="idList">ID集合</param>
        /// <returns></returns>
        public async Task<Result> DisablePic(long id, State state, long uid, string uname)
        {
            await bsRepAsync.DisablePic(id, state, uid, uname);
            return new Result() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() };
        }



        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="pic"></param>
        /// <returns></returns>
        public async Task<Result> Add(PutInChannel pic)
        {
            pic.ChannelNo = CouponBusiness.GetPutInChannelRuleNo(await bsRepAsync.GetMaxRuleNo());

            await bsRepAsync.Add(pic);

            return new Result() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() };

        }

        #endregion

        #region 通过条件查询（后台）


        /// <summary>
        /// 分页查询(后台)
        /// </summary>
        /// <param name="pic">投放渠道实体</param>      
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<Result<List<PutInChannel>>> GetPageList(PutInChannel pic, int pageSize = 10, int pageIndex = 1)
        {
            var data = await bsRepAsync.GetPageList(pic, pageSize, pageIndex);
            return new Result<List<PutInChannel>>() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description(), Count = data.Item2, Data = data.Item1 };
        }

        #endregion

        /// <summary>
        /// 判断渠道名称是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name">name</param>
        /// <returns></returns>
        public Task<bool> IsNameExists(long? id, string name)
        {
            return bsRepAsync.IsNameExists(id: id, name: name);
        }

        /// <summary>
        /// 修改投放渠道信息
        /// </summary>      
        public async Task<Result> PicModify(long id, string channelNo, string name, CouponChangeChannelV2 channel, string desc, ChannelType channelType
            , List<long> mallIDList, long updateID, string updatorName, Mc.CardVoucher.Enum.State state)
        {
            await bsRepAsync.PicModify(id, channelNo, name, channel, desc, channelType, mallIDList, updateID, updatorName, state);

            return new Result() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() };
        }

        #region 得到所有的投放渠道

        /// <summary>
        /// 得到所有的投放渠道
        /// </summary>
        /// <returns></returns>
        public Task<List<PutInChannel>> GetAllPutInChannel()
        {
            var filter = PutInChannelRepositoryAsync.Filter.Eq(nameof(PutInChannel.State), State.Normal);
            var projection = PutInChannelRepositoryAsync.Projection.Include(nameof(PutInChannel.ID))
                .Include(nameof(PutInChannel.Name));

            return bsRepAsync.GetListAsync(filter, projection);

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
            return await bsRepAsync.GetListBySendBusiness(mallID);
        }
        #endregion

    }
}
