using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using MongoDB.Driver;

namespace Mc.Incentive.ClientApp.Repository.Rule
{
    /// <summary>
    /// 满赠基础信息表-异步仓储
    /// </summary>
    public class IncentiveBaseRuleRepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<IncentiveBaseRule, long>
    {
        #region { 迁移到service层，TODO: 删除 }

        // /// <summary>
        // /// 获取还在展示时间内的满赠基本信息（分页）
        // /// </summary>
        // /// <param name="mid">MallID</param>
        // /// <param name="IncentiveType">数据类别（0：所有数据，1：即将开始，2：进行中，3：往期）</param>
        // /// <param name="pageSize">每页展示条数</param>
        // /// <param name="pageIndex">当前页码</param>
        // /// <returns></returns>
        // public async Task<List<IncentiveBaseRule>> GetList(long mid, int IncentiveType, int pageSize, int pageIndex)
        // {
        //     var nowTime = DateTime.Now;
        //     var filter = Filter.Where(x => x.MallID == mid && x.State == Enum.StateType.Normal && x.ShowBeginTime <= nowTime && x.ShowEndTime >= nowTime);
        //     switch (IncentiveType)
        //     {
        //         case 0: //所有数据（不区分是正常还是已结束）
        //             break;
        //         case 1: //即将开始数据
        //             filter = Filter.And(filter, Filter.Where(x => x.EnableBeginTime > nowTime));
        //             break;
        //         case 2: //进行中数据
        //             filter = Filter.And(filter, Filter.Where(x => x.EnableBeginTime <= nowTime && x.EnableEndTime >= nowTime));
        //             break;
        //         case 3: //往期数据
        //             filter = Filter.And(filter, Filter.Where(x => x.EnableEndTime < nowTime));
        //             break;
        //     }
        //
        //     var projection = Projection.Include(x => x.ID).Include(x => x.PictureOne).Include(x => x.PictureTow)
        //         .Include(x => x.Name).Include(x => x.EnableBeginTime).Include(x => x.EnableEndTime);
        //     var sort = Sort.Descending(x => x.Sort).Descending(x => x.ShowBeginTime);
        //     if (pageIndex <= 0)
        //     {
        //         pageIndex = 1;
        //     }
        //     return await GetListAsync(filter: filter, sort: sort, projection: projection, limit: pageSize, skip: ((pageIndex - 1) * pageSize));
        // }
        
        #endregion

        /// <summary>
        /// 根据ID获取当前商场下对应的满赠基础信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="state">状态（不需要此条件时请传None）</param>
        /// <returns></returns>
        public async Task<IncentiveBaseRule> GetByID(long mid, long id, Enum.StateType state = Enum.StateType.Normal)
        {
            var filter = Filter.Where(x => x.ID == id && x.JoinMallList.Any(m => m.ID == mid));
            if (state != Enum.StateType.None)
            {
                filter = Filter.And(filter, Filter.Where(x => x.State == state));
            }
            var projection = Projection.Exclude(x => x.CreateID).Exclude(x => x.CreateName).Exclude(x => x.CreateTime)
                .Exclude(x => x.Sort).Exclude(x => x.UpdateID).Exclude(x => x.UpdateName).Exclude(x => x.UpdateTime)
                .Exclude(x => x.ShowBeginTime).Exclude(x => x.ShowEndTime);
            return await GetAsync(filter: filter, projection: projection);
        }

        /// <summary>
        /// 根据ID集合获取其对应的实体集合
        /// </summary>
        /// <param name="ids">主键集合</param>
        /// <returns></returns>
        public async Task<List<IncentiveBaseRule>> GetListByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Exclude(x => x.Explain).Exclude(x => x.CreateID).Exclude(x => x.CreateName).Exclude(x => x.CreateTime)
                .Exclude(x => x.Sort).Exclude(x => x.UpdateID).Exclude(x => x.UpdateName).Exclude(x => x.UpdateTime)
                .Exclude(x => x.ShowBeginTime).Exclude(x => x.ShowEndTime);
            return await GetListAsync(filter: filter, projection: projection);
        }

        /// <summary>
        /// 获取当前在“展示时间”内的两条满赠基础数据实体
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveBaseRule>> GetTwoListByShowTime(long mid)
        {
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => x.JoinMallList.Any(m => m.ID == mid) && x.State == Enum.StateType.Normal && x.ShowBeginTime <= nowTime && x.ShowEndTime >= nowTime);
            var projection = Projection.Include(x => x.ID);

            return await GetListAsync(filter: filter, projection: projection, limit: 2);
        }
    }
}
