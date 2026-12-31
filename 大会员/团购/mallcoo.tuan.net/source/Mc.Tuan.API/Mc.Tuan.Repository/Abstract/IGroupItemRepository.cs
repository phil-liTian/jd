using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    public interface IGroupItemRepository
    {
        /// <summary>
        /// 参团失败处理
        /// </summary>
        /// <param name="groupItem"></param>
        void UpdateOfferedGroupFailedResult(GroupItem groupItem);

        /// <summary>
        /// 新增参团记录
        /// </summary>
        /// <param name="groupItem"></param>
        /// <returns></returns>
        Task InsertGroupItem(GroupItem groupItem);
        /// <summary>
        /// 更改参团信息
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        Task UpdateOfferedGroupInfo(GroupItem group);
        /// <summary>
        /// 获取用户已参团的拼单记录(参团中和参团成功)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="Count"></param>
        /// <returns></returns>
        Task<List<GroupItem>> GetGroupItemList(long mallID, long tuanId, long userId);
        /// <summary>
        /// 异步获取多个拼团参团成员拼单记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupIds"></param>
        /// <returns></returns>
        Task<List<GroupItem>> GetItemListByGroupIds(long mallID, long tuanId, List<long> groupIds);

        /// <summary>
        /// 异步获取拼团参团成员拼单记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        Task<List<GroupItem>> GetItemListByGroupId(long mallID, long tuanId, long groupId);

        /// <summary>
        /// 获取用户参团信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<GroupItem> GetUserGroupItemByGroupId(long mallID, long tuanId, long groupId,long userId);
        /// <summary>
        /// 获取正在参团信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        GroupItem GetGroupItemSync(long mallId, long tuanId, long groupId, string orderId);
        /// <summary>
        /// 同步获取参团记录列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="offeredStatus"></param>
        /// <returns></returns>
        List<GroupItem> GetGroupItemListSync(long mallId, long tuanId, long groupId, OfferedGroupStatus offeredStatus);
        /// <summary>
        /// 同步获取该团正在参团和参团成功的记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="offeredStatusList"></param>
        /// <returns></returns>
        List<GroupItem> GetGroupItemListSync(long mallId, long tuanId, long groupId, List<OfferedGroupStatus> offeredStatusList);



    }
}
