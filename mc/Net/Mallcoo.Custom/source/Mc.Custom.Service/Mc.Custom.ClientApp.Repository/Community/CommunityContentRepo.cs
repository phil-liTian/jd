using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel.Community;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum.Community;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Community
{
    public class CommunityContentRepo : CustomBaseRepository_Mongo<CommunityContent, long>
    {
        /// <summary>
        /// 获取话题参与者的头像
        /// </summary>
        /// <param name="topicId"></param>
        /// <returns></returns>
        public List<string> GetJoinUserAvatarByTopicId (long topicId)
        {
            //var list = await base.AggregateAsync<string, string>(filter: Filter.Where(x => x.TopicID == topicId), id: x => x.UserAvatar, group: x =>x.Key);
            var list =  Database.GetCollection<CommunityContent>("CommunityContent").AsQueryable().Where(x => x.TopicID == topicId).GroupBy(x =>  x.UserAvatar ).Select(x => x.Key).ToList();
            return list;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommunityContent>> GetCommunityContents(long mallID, int pageIndex, int pageSize, long topicId, long circleId,int skipSize, CommunityContentType? type , long shopId,bool IsRecommend=false,List<long> contentIds=null,string keyword="")
        {
            var filter = Filter.Where(x => x.MallID == mallID&&x.IsDel==false&&x.Status== CommunityContentStatus.Show);
            if (contentIds!=null&& contentIds.Count>0) {
                filter = Filter.And(filter, Filter.Where(x => contentIds.Contains(x.ID)));
            }
            if (topicId > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.TopicID == topicId));
            }
            if (circleId > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CircleID == circleId));
            }
            if (shopId > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopID == shopId));
            }
            if (type.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.Type == type));
            }
            if (type.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.Type == type));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Content.Contains(keyword) || x.Title.Contains(keyword)));
            }
            if (skipSize==0)
            {
                skipSize = (pageIndex - 1) * pageSize;
            }
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.CreateTime).Descending(x => x.LikeCount).Descending(x => x.CommentCount).Descending(x => x.Pictures);
            if (IsRecommend) {
                sort = Sort.Descending(x => x.Rank).Descending(x => x.LikeCount).Descending(x => x.CommentCount).Descending(x => x.CreateTime).Descending(x => x.Pictures);
            }
            var list = await base.GetListAsync(filter: filter, projection: Projection.Include(x => x.ID).Include(x => x.Content).Include(x => x.OriginalPhoto).Include(x => x.ShopID).Include(x => x.ShopName).Include(x => x.ShopLogo).Include(x => x.ShopPhoto).Include(x => x.UserAvatar).Include(x => x.TopicName).Include(x => x.CircleName).Include(x => x.UID).Include(x=>x.Pictures).Include(x => x.LikeCount).Include(x => x.BaseLikeCount).Include(x=>x.NickName).Include(x => x.Type).Include(x => x.Title), sort: sort, limit: pageSize, skip:skipSize);
            return list;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommunityContent>> GetCommunityContents(long mallID, int pageIndex, int pageSize, long userId)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.IsDel == false && x.UID == userId&&(x.Status== CommunityContentStatus.Hide|| x.Status == CommunityContentStatus.Show));
           
            var sort = Sort.Descending(x => x.CreateTime);
            var list = await base.GetListAsync(filter: filter, projection: Projection.Include(x => x.ID).Include(x => x.Content).Include(x => x.OriginalPhoto).Include(x => x.Pictures).Include(x => x.LikeCount).Include(x => x.BaseLikeCount).Include(x => x.AuditStatus).Include(x => x.Title).Include(x => x.CommentCount).Include(x => x.AuditInfo), sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }
        /// <summary>
        /// 获取发布内容的所有用户
        /// </summary>
        /// <returns></returns>
        public List<HandleUserModel> GetPublishUser(long mallid) 
        {
            var list = Database.GetCollection<CommunityContent>("CommunityContent").AsQueryable().Where(x => x.MallID == mallid).GroupBy(x => x.UID).Select(x => new HandleUserModel() { UID=x.Key,Ids=x.Select(item=> item.TopicID).ToList()}).ToList();
            return list;
        }
        /// <summary>
        /// 更新文章内容
        /// </summary>
        /// <returns></returns>
        public async Task<CommunityContent> UpdateCommunityContent(CommunityContent content) 
        {
            return await base.FindOneAndUpdateAsync(x=>x.ID==content.ID, content);
        }

        /// <summary>
        /// 更新商户信息
        /// </summary>
        /// <returns></returns>
        public async Task<CommunityContent> UpdateShopInfo(long id,string shopName,string shopLogo,string shopPhone)
        {
            return await base.FindOneAndUpdateAsync(x => x.ID == id, Update.Set(x=>x.ShopLogo, shopLogo).Set(x=>x.ShopName,shopName).Set(x=>x.ShopPhoto, shopPhone));
        }
    }

    public class CommunityLikeRecordRepo : CustomBaseRepository_Mongo<CommunityLikeRecord, long>
    {
        /// <summary>
        /// 获取uid是否点赞了评论
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="businessIDs"></param>
        /// <returns></returns>
        public async Task<List<string>> GetCommentsIDByUID(long mallID,long uid,List<string> businessIDs)
        {
            if (uid == 0 || businessIDs == null|| businessIDs.Count<=0)
            {
                return new List<string>();
            }
            var list = await base.GetListAsync(x => x.MallID == mallID && x.UID == uid && businessIDs.Contains(x.BusinessID)&&x.BusinessType== BusinessType.CommunityComment);
            return list.Select(x => x.BusinessID).ToList();
        }
        /// <summary>
        /// 获取点赞数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<CommunityLikeRecord>> GetLikeContentIds(long mallID,long userId, int pageIndex, int pageSize,long? lastDataId)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UID == userId&& x.BusinessType == BusinessType.CommunityContent);
            if (lastDataId.HasValue)
            {
                pageIndex = 1;
                filter = Filter.And(filter, Filter.Where(x => x.ID > lastDataId));
            }
            var list = await base.GetListAsync(filter: filter , projection:Projection.Include(x => x.ID).Include(x => x.BusinessID),sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

    }

    public class CommunityContentCommentRepo : CustomBaseRepository_Mongo<CommunityContentComment, long>
    {
        public async Task<List<CommunityContentComment>> GetCommentsAsync(long contentID,long mallID, int pageIndex=1, int pageSize=2)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.IsDel == false && x.CommunityContentID == contentID
            &&x.Status!= CommunityContentStatus.AdminDel && x.Status != CommunityContentStatus.Draft && x.Status != CommunityContentStatus.Hide
             && x.Status != CommunityContentStatus.OwnerDel && x.Status != CommunityContentStatus.UserDel);

            var list = await base.GetListAsync(filter: filter,sort:Sort.Descending(x=>x.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return list;
        }

    }
}
