using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel.Community;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Community
{
    /// <summary>
    /// 圈子仓储
    /// </summary>
    public class CircleRepo : CustomBaseRepository_Mongo<Circle, long>
    {
        /// <summary>
        /// 获取圈子列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Circle>> GetCircleList(long mallID, int pageIndex, int pageSize)
        {
            var list = await base.GetListAsync(filter: 
                Filter.Where(x => x.MallID == mallID&&x.IsDel==false && x.Status != OnLineStatus.OffLine),
                projection: Projection.Include(x=>x.ID)
                .Include(x=>x.Desc).Include(x => x.Name)
                .Include(x => x.SmallImage).Include(x=>x.JoinCount)
                .Include(x => x.BaseJoinCount).Include(x => x.BackGroundImage)
                .Include(x => x.Label).Include(x => x.ListImage).Include(x=>x.HomePageRecommend).Include(x => x.EnglishName), 
                sort: Sort.Descending(x=>x.Rank).Descending(x=>x.JoinCount),
                limit: pageSize,skip:(pageIndex - 1) * pageSize);
            return list;
        }
        /// <summary>
        ///获取圈子选择列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<Circle>> GetSelectCircleList(long mallID, int pageIndex, int pageSize, List<long> CircleIds)
        {
            var filter = Builders<Circle>.Filter.Where(x => x.MallID == mallID && x.IsDel == false && x.Status != OnLineStatus.OffLine);
            if (CircleIds!=null&& CircleIds.Count>0) 
            {

                filter = Builders<Circle>.Filter.And(filter, Builders<Circle>.Filter.Where(x => !CircleIds.Contains(x.ID)));
            }
            var list = await base.GetListAsync(filter: filter, projection: Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.BackGroundImage).Include(x => x.ListImage).Include(x => x.JoinCount).Include(x => x.BaseJoinCount).Include(x => x.Label), sort: Sort.Descending(x => x.Rank).Descending(x => x.CreateTime).Descending(x => x.JoinCount), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<List<Circle>> GetSelectCircleListByCircleIds(long mallID,List<long> CircleIds)
        {
            var list = await base.GetListAsync(filter: Filter.Where(x => x.MallID == mallID && x.IsDel == false&&CircleIds.Contains(x.ID) && x.Status != OnLineStatus.OffLine), projection: Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.BackGroundImage).Include(x => x.ListImage).Include(x => x.JoinCount).Include(x => x.BaseJoinCount).Include(x => x.Label), sort: Sort.Descending(x => x.Rank).Descending(x => x.CreateTime).Descending(x => x.JoinCount));
            return list;
        }

    }
    /// <summary>
    /// 加入圈子仓储
    /// </summary>
    public class CircleJoinRecordRepo : CustomBaseRepository_Mongo<CircleJoinRecord, long>
    {
        /// <summary>
        /// 获取用户加入的圈子
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<long>> GetJoinIdByUID(long uid, long mallID) 
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && x.UID == uid);
            return list.Select(x => x.CircleID).ToList();
        }
        /// <summary>
        /// 获取uid是否加入圈子列表
        /// </summary>
        /// <param name="UID"></param>
        /// <returns></returns>
        public async Task<List<long>> GetJoinIdByUID(long uid,long mallID,List<long> circleIDs)
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && x.UID == uid&& circleIDs.Contains(x.CircleID));
            return list.Select(x => x.CircleID).ToList();
        }
        /// <summary>
        /// 获取加入圈子的前几个头像（根据Circle）
        /// </summary>
        /// <param name="circleID"></param>
        /// <param name="mallID"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<List<string>> GetJoinUserAvatarByCircleId(long mallID, long circleID, int count=3)
        {
            var list = await base.GetListAsync(filter: Filter.Where(x => x.MallID == mallID && x.CircleID == circleID), projection: Projection.Include(x => x.UserAvatar), sort: Sort.Descending(x => x.JoinTime),limit:count, skip:0);
            return list.Select(x => x.UserAvatar).ToList();
        }
        /// <summary>
        /// 获取加入圈子的前几个头像（根据CircleIds）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="circleIDs"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<List<UserAvatarModel>> GetJoinUserAvatarByCircleIds(long mallID, List<long> circleIDs)
        {
            var list = await base.AggregateAsync<UserAvatarModel, long>(filter: Filter.Where(x => x.MallID == mallID && circleIDs.Contains(x.CircleID)), id: x => x.CircleID, group: x => new UserAvatarModel() {
                CircleID=x.Key,
                UserAvatars=x.Select(b=>b.UserAvatar).ToList(),
            },sortExp:x=>x.JoinTime,sortType: MongoDB.Repository.SortType.Descending);
            return list;
        }
    }
    /// <summary>
    ///领取圈子券的仓储
    /// </summary>
    public class CollectCircleCouponRecordRepo : CustomBaseRepository_Mongo<CollectCircleCouponRecord, long>
    {

        public async Task<List<CollectCircleCouponRecord>> GetCouponPutIdByCircleAndUID(long circleID, long UID)
        {
            var list = await base.GetListAsync(filter: Filter.Where(x => x.UID == UID && x.CircleID == circleID), projection: Projection.Include(x => x.PutID).Include(x => x.CVIID));
            return list;
        }
    }
}
