using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 拼团信息仓储
    /// </summary>
    public interface IGroupFoundRepository
    {
        /// <summary>
        /// 回滚参团人数
        /// </summary>
        /// <param name="groupId"></param>
        void DeductOfferedNumberSync(long groupId);
        /// <summary>
        /// 更改拼团结果
        /// </summary>
        /// <param name="group"></param>
        void UpdateGroupResultSync(GroupFound group);
        /// <summary>
        /// 同步获取单个拼团记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        GroupFound GetGroupFoundSync(long mallId, long tuanId, long groupId);


        /// <summary>
        /// 获取该团购多个拼主信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        Task<List<GroupFound>> GetGroupMasterInfos(long mallID, List<long> tuanIds);

        /// <summary>
        /// 获取拼主头像
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="Count"></param>
        /// <returns></returns>
        Task<List<GroupFound>> GetGroupFoundList(long mallID, long tuanId, int pageIndex, int Count);

        /// <summary>
        /// 新增记录
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        Task InsertGroupFound(GroupFound group);
        /// <summary>
        /// 更改拼团开团信息
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        Task UpdateOpenGroupInfo(GroupFound group);
        /// <summary>
        /// 参加拼团，增加参团人数
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task UpdateGroupOfferedNumber(long groupId, long mallId, long tuanId);
        /// <summary>
        /// 参加拼团，增加参团人数
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task<bool> UpdateGroupOfferedNumberInc(long groupId, long mallId, long tuanId, int groupPeopleNumber);
        /// <summary>
        /// 获取正在拼单人数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task<List<GroupFound>> GetSpellingOrderList(long mallId, long tuanId);
        /// <summary>
        /// 异步获取拼单记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        Task<GroupFound> GetGroupDetail(long mallID, long tuanId, long groupId);
        /// <summary>
        /// 获取已经参加的正在拼单列表(拼单中,拼团人数未满)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupOrderId"></param>
        /// <param name="Count"></param>
        /// <param name="groupPeopleNum"></param>
        /// <returns></returns>
        Task<List<GroupFound>> GetOfferedGroupList(long mallID, long tuanId, List<long> groupOrderId, int Count, int groupPeopleNum);   
        /// <summary>
        /// 获取正在拼单列表(拼单中,拼团人数未满)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="Count"></param>
        /// <param name="groupIds"></param>
        /// <param name="groupPeopleNum"></param>
        /// <returns></returns>
        Task<List<GroupFound>> GetGroupList(long mallID, long tuanId, int Count, List<long> groupIds, int groupPeopleNum);

        /// <summary>
        /// 查询拼单导出数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageIndex"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        Task<List<GroupFound>> GetGroupOrdersByQueryModel(GroupOrderQueryModel model, int pageIndex, int limit);
    }
}
