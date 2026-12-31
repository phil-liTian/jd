using Mc.Incentive.Entity;
using Mc.Incentive.Enum;
using Mc.Incentive.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Incentive.MP.ContractModel;

namespace Mc.Incentive.MP.Service
{
    /// <summary>
    /// 满赠活动基础规则表
    /// </summary>
    public class IncentiveBaseRuleService
    {
        #region 仓储
        /// <summary>
        /// 满赠活动基础规则表-异步仓储
        /// </summary>
        private IncentiveBaseRuleRepositoryAsync IncentiveRepAsync
        {
            get { return RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>(); }
        }

        #endregion

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">满赠活动基础规则表</param>
        /// <returns></returns>
        public async Task Insert_Async(IncentiveBaseRule entity)
        {
            await IncentiveRepAsync.InsertAsync(entity:entity);
        }

        #endregion

        #region 修改基础规则信息
        /// <summary>
        /// 修改除商场ID与ID的其他所有
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<IncentiveBaseRule> ModifyBaseRule(IncentiveBaseRule entity)
        {
            return await IncentiveRepAsync.ModifyBaseRule(entity: entity);
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="ruleId">规则ID</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public async Task<bool> ModifyStatus(long ruleId, StateType status, long updateID, string updator)
        {
            return await IncentiveRepAsync.ModifyStatus(ruleId: ruleId, status: status,updateID: updateID, updator:updator);
        }

        #endregion

        #region 修改状态信息
        /// <summary>
        /// 修改状态信息
        /// </summary>
        /// <param name="ibrId">主键</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="status">修改之后状态</param>
        /// <returns></returns>
        public async Task<IncentiveBaseRule> ModifyStatus(long ibrId, long mallID, StateType status)
        {
            return await IncentiveRepAsync.ModifyStatus(ibrId: ibrId, mallID: mallID, status: status);
        }

        #endregion

        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        public async Task<bool> DelBaseRule(long id)
        {
            return await IncentiveRepAsync.DelBaseRule(id: id);
        }

        #endregion 

        #region 查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<IncentiveBaseRule> GetByID(long id)
        {
            return await IncentiveRepAsync.GetAsync(id: id);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="levelType">活动层级</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="name">活动名称</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<IncentiveBaseRule>, long>> GetList_Async(LevelType levelType, long mallId, string name, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            return await IncentiveRepAsync.GetList_Async(levelType: levelType, mallId: mallId, name: name, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize);
        }

        /// <summary>
        /// 查询（集团）
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Tuple<List<IncentiveBaseRule>, long>> GetListForGroup_Async(SelRuleParam param)
        {
            return await IncentiveRepAsync.GetList_Async(groupId: param.MGroupID, mallId: param.MallID, name: param.Name, startTime: param.StartTime, endTime: param.EndTime, pageIndex: param.PageIndex, pageSize: param.PageSize);
        }

        #endregion
    }
}
