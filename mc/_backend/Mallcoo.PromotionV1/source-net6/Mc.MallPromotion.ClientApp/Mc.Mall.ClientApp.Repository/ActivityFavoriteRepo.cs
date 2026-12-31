using Mc.Mall.ClientApp.ActivityEntity;
using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动收藏
    /// </summary>
    public class ActivityFavoriteRepo : MallSPBaseRepository_Mongo<ActivityFavorite, long>
    {
        private readonly PromotionRepo promotionRepo;
        public ActivityFavoriteRepo(PromotionRepo promotionRepo) { this.promotionRepo = promotionRepo; }

        #region 判断是否已收藏
        /// <summary>
        /// 判断用户是否已收藏该活动
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="activityId">活动ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<bool> IsFavorited(long userId, long activityId, long mallId)
        {
            var filter = Filter.And(
                Filter.Eq(x => x.UserID, userId),
                Filter.Eq(x => x.ActivityID, activityId),
                Filter.Eq(x => x.MallID, mallId)
            );
            return await base.ExistsAsync(filter);
        }
        #endregion

        #region 新增收藏
        /// <summary>
        /// 新增收藏记录
        /// </summary>
        /// <param name="favorite">收藏实体</param>
        /// <returns></returns>
        public async Task Add(ActivityFavorite favorite)
        {
            favorite.CreateTime = DateTime.Now;
            await base.InsertAsync(favorite);
        }
        #endregion

        #region 删除收藏
        /// <summary>
        /// 删除收藏记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="activityId">活动ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task Delete(long userId, long activityId, long mallId)
        {
            var filter = Filter.And(
                Filter.Eq(x => x.UserID, userId),
                Filter.Eq(x => x.ActivityID, activityId),
                Filter.Eq(x => x.MallID, mallId)
            );
            await base.DeleteOneAsync(filter);
        }
        #endregion

        #region 获取收藏列表
        /// <summary>
        /// 分页获取用户收藏的活动列表
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="pageIndex">页码（从1开始）</param>
        /// <param name="pageSize">每页条数</param>
        /// <returns></returns>
        public async Task<List<ActivityFavorite>> GetList(long userId, long mallId, int pageIndex, int pageSize)
        {
            var filter = Filter.And(
                Filter.Eq(x => x.UserID, userId),
                Filter.Eq(x => x.MallID, mallId)
            );
            var sort = Sort.Descending(x => x.ID);
            var skip = (pageIndex - 1) * pageSize;
            return await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skip);
        }

        /// <summary>
        /// 获取用户收藏的活动总数
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<long> GetCount(long userId, long mallId)
        {
            var filter = Filter.And(
                Filter.Eq(x => x.UserID, userId),
                Filter.Eq(x => x.MallID, mallId)
            );
            return await base.CountAsync(filter);
        }

        /// <summary>
        /// 不分页查询用户所有收藏记录（仅返回活动ID集合）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<List<ActivityFavorite>> GetAllList(long userId, long mallId)
        {
            var filter = Filter.And(
                Filter.Eq(x => x.UserID, userId),
                Filter.Eq(x => x.MallID, mallId)
            );
            var projection = Projection.Include(x => x.ActivityID);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion
        #region 香港置地定制收藏列表
        /// <summary>关联有效活动后按收藏时间分页，计数与列表使用同一过滤。</summary>
        public async Task<(long TotalCount, List<(Promotion Activity, DateTime FavoriteTime)> Items)> GetXgzdFavoritePage(long userId, long mallId, int pageIndex, int pageSize)
        {
            var promotionCollection = promotionRepo.GetCollection((MongoCollectionSettings)null!).CollectionNamespace.CollectionName;
            var pipeline = BuildXgzdFavoritePipeline(promotionCollection, userId, mallId, pageIndex, pageSize);
            var result = await GetCollection((MongoCollectionSettings)null!).Aggregate<BsonDocument>(pipeline).FirstOrDefaultAsync();
            if (result == null) return (0, new List<(Promotion, DateTime)>());
            var total = result["Total"].AsBsonArray;
            var items = result["Data"].AsBsonArray.Select(x => (
                Activity: BsonSerializer.Deserialize<Promotion>(x["Activity"].AsBsonDocument),
                FavoriteTime: x["FavoriteTime"].AsBsonDateTime.ToLocalTime()
            )).ToList();
            return (total.Count == 0 ? 0 : total[0]["Count"].ToInt64(), items);
        }

        private static string GetBsonField<T>(string name) => BsonClassMap.LookupClassMap(typeof(T)).AllMemberMaps.Single(x => x.MemberName == name).ElementName;

        private static BsonDocument[] BuildXgzdFavoritePipeline(string promotionCollection, long userId, long mallId, int pageIndex, int pageSize)
        {
            var id = GetBsonField<ActivityFavorite>(nameof(ActivityFavorite.ID));
            var created = GetBsonField<ActivityFavorite>(nameof(ActivityFavorite.CreateTime));
            var activityId = GetBsonField<ActivityFavorite>(nameof(ActivityFavorite.ActivityID));
            var activeMatch = new BsonDocument
            {
                { "$expr", new BsonDocument("$eq", new BsonArray { "$" + GetBsonField<Promotion>(nameof(Promotion.ID)), "$$activityID" }) },
                { GetBsonField<Promotion>(nameof(Promotion.MallID)), mallId },
                { GetBsonField<Promotion>(nameof(Promotion.UsedForType)), (int)PromotionUsedForType.Activity },
                { GetBsonField<Promotion>(nameof(Promotion.Status)), new BsonDocument("$in", new BsonArray { (int)Status.Normal, (int)Status.Freezed }) }
            };
            return new[]
            {
                new BsonDocument("$match", new BsonDocument { { GetBsonField<ActivityFavorite>(nameof(ActivityFavorite.UserID)), userId }, { GetBsonField<ActivityFavorite>(nameof(ActivityFavorite.MallID)), mallId } }),
                new BsonDocument("$sort", new BsonDocument { { created, -1 }, { id, -1 } }),
                // 历史重复关系仍只显示一个活动，使用最新一次收藏时间。
                new BsonDocument("$group", new BsonDocument { { "_id", "$" + activityId }, { "Favorite", new BsonDocument("$first", "$$ROOT") } }),
                new BsonDocument("$replaceRoot", new BsonDocument("newRoot", "$Favorite")),
                new BsonDocument("$lookup", new BsonDocument
                {
                    { "from", promotionCollection },
                    { "let", new BsonDocument("activityID", "$" + activityId) },
                    { "pipeline", new BsonArray
                        {
                            new BsonDocument("$match", activeMatch),
                            new BsonDocument("$project", new BsonDocument { { "Article", 0 }, { "ArticleList", 0 }, { "WeixinRelay", 0 } })
                        }
                    },
                    { "as", "Activity" }
                }),
                // 默认不保留空关联：缺失、删除、非本商场或非活动用途都不会占据页码和总数。
                new BsonDocument("$unwind", "$Activity"),
                new BsonDocument("$facet", new BsonDocument
                {
                    { "Total", new BsonArray { new BsonDocument("$count", "Count") } },
                    { "Data", new BsonArray
                        {
                            new BsonDocument("$sort", new BsonDocument { { created, -1 }, { id, -1 } }),
                            new BsonDocument("$skip", ((long)pageIndex - 1) * pageSize),
                            new BsonDocument("$limit", pageSize),
                            new BsonDocument("$project", new BsonDocument { { "_id", 0 }, { "Activity", 1 }, { "FavoriteTime", "$" + created } })
                        }
                    }
                })
            };
        }
        #endregion
    }
}