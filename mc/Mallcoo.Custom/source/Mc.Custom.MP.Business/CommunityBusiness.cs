using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.Entity;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum;
using Mc.Custom.Enum.Community;
using Mc.Custom.Enum.Lease;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.Base;
using Mc.Custom.MP.Repository.Community;
using Mc.Mall.Code;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using RewardedCoupon = Mc.Custom.Entity.Community.RewardedCoupon;
using RewardedGame = Mc.Custom.Entity.Community.RewardedGame;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 社区
    /// </summary>
    public class CommunityBusiness : BaseBusiness
    {
        private static CircleRepository circleRepository = MongoDB.Repository.RepositoryContainer.Resolve<CircleRepository>();
        private static TopicRepository topicRepository = MongoDB.Repository.RepositoryContainer.Resolve<TopicRepository>();
        private static CommunityContentRepository communityContentRepository = MongoDB.Repository.RepositoryContainer.Resolve<CommunityContentRepository>();
        private static AutoIncrementedRepository autoIncrementedRepository = MongoDB.Repository.RepositoryContainer.Resolve<AutoIncrementedRepository>();
        private static CommunityConfigRepository communityConfigRepository = MongoDB.Repository.RepositoryContainer.Resolve<CommunityConfigRepository>();
        private static CommunityContentCommentRespository communityContentCommentRespository = MongoDB.Repository.RepositoryContainer.Resolve<CommunityContentCommentRespository>();
        private static CircleJoinRecordRepository circleJoinRecordRepository = MongoDB.Repository.RepositoryContainer.Resolve<CircleJoinRecordRepository>();
        private static CommunityWatermarkRepository communityWatermarkRepository = MongoDB.Repository.RepositoryContainer.Resolve<CommunityWatermarkRepository>();
        private static CommunityOwnerRepository communityOwnerRepository = MongoDB.Repository.RepositoryContainer.Resolve<CommunityOwnerRepository>();
        private static CommunityUserRespository communityUserRespository =
            MongoDB.Repository.RepositoryContainer.Resolve<CommunityUserRespository>();

        private static CommunityExtentionConfigRepository communityExtentionConfigRepository = MongoDB.Repository.RepositoryContainer.Resolve<CommunityExtentionConfigRepository>();
        private static CommunityRewardRecordRepository communityRewardRecordRepo = MongoDB.Repository.RepositoryContainer.Resolve<CommunityRewardRecordRepository>();
        private static AutoIncrementedRepository autoIncrementedRepo = MongoDB.Repository.RepositoryContainer.Resolve<AutoIncrementedRepository>();
        public async Task<Circle> GetOneCircleAsync(long id)
        {
            return await circleRepository.GetAsync(o => o.ID == id);
        }
        #region  圈子相关
        /// <summary>
        /// 获取圈子列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortType"></param>
        /// <param name="circleName"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Circle>, long>> GetCircleListAsync(long mallId, int pageIndex, int pageSize, LeaseItemListSortType sortType, string circleName = "")
        {
            return await circleRepository.GetListAsync(mallId, pageIndex, pageSize, sortType, circleName);
        }
        /// <summary>
        /// 获取圈子列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Circle> GetCircleAsync(long mallId, long id)
        {
            var circle = await circleRepository.GetAsync(o => o.MallID == mallId && o.ID == id);
            if (circle == null) { return null; }
            //查询实时库存
            if (circle.CouponList != null && circle.CouponList.Count > 0)
            {
                var rulesRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new GetCouponRuleListParam
                {
                    GetCouponRuleInList = circle.CouponList.Select(e =>
                    {
                        return new GetCouponRuleList_In
                        {
                            CVRID = e.RuleID,
                            PutInID = e.PutID
                        };
                    }).ToList()
                });
                if (rulesRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    foreach (var ruleCoupon in rulesRes.Data.GetCouponRuleOutList)
                    {
                        var circleItemCoupon = circle.CouponList.FirstOrDefault(e => e.RuleID == ruleCoupon.ID);
                        if (circleItemCoupon != null)
                        {
                            circleItemCoupon.StoreCount = ruleCoupon.StoreCount;
                            circleItemCoupon.StoreOverCount = ruleCoupon.StoreOverGount;
                            circleItemCoupon.Type = ruleCoupon.Type;
                        }
                    }
                }
            }
            return circle;
        }
        /// <summary>
        /// 更新圈子状态（上下线删除）
        /// 删除的时候会释放券库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">1：上线 0：下线  -1：删除</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ChangeCircleStatus(long id, int status)
        {
            var circle = await circleRepository.GetAsync(x => x.ID == id && x.IsDel == false);
            if (circle == null)
            {
                return new Tuple<bool, string>(false, "操作的数据不存在");
            }
            var update = Builders<Circle>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, CurrentUser.UserName).Set(x => x.UpdatorID, CurrentUser.UserId);
            if (status == -1)
            {
                var releaseResult = await ReleaseCouponStock(circle);
                if (releaseResult.Item1 == false)
                {
                    return new Tuple<bool, string>(false, releaseResult.Item2);
                }
                update = update.Set(x => x.IsDel, true);
            }
            else
            {
                update = update.Set(x => x.Status, (Enum.OnLineStatus)status);
            }
            await circleRepository.UpdateCircleAsync(id, update);
            return new Tuple<bool, string>(true, "操作成功");
        }
        /// <summary>
        /// 释放券库存
        /// </summary>
        /// <param name="package"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ReleaseCouponStock(Circle circle)
        {
            if (circle.CouponList != null && circle.CouponList.Count > 0)
            {
                var deletePutInCoupon = new List<PutInCouponEntity>();
                foreach (var coupon in circle.CouponList)
                {
                    if (coupon.PutID > 0)
                    {
                        deletePutInCoupon.Add(new PutInCouponEntity()
                        {
                            ID = coupon.PutID,
                            CardVoucherRuleID = coupon.RuleID,
                            ThirdPartyID = circle.CircleNo,
                            ThirdPartyItemID = $"{circle.CircleNo}_{coupon.RuleID}",
                            ThirdPartyName = $"{circle.Name}",
                            Type = (CouponCenter.Enum.CardVoucherType)coupon.Type,
                            PutInChannelID = 27,
                        });

                    }
                }
                // 券投放操作
                var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                {
                    DeletePutInCoupon = deletePutInCoupon,
                    MallID = circle.MallID,
                    UserID = CurrentUser.UserId,
                    UserName = CurrentUser.UserName,
                });
                if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                    {
                        return new Tuple<bool, string>(false, $"释放券库存失败{putInRes.Message}");
                    }
                }
                else
                {
                    return new Tuple<bool, string>(false, $"释放券库存失败{putInRes.Message}");
                }
            }
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 删除圈子（旧方法，只支持删除，不支持上下线）
        /// </summary>
        /// <param name="circle"></param>
        /// <returns></returns>
        public async Task UpdateCircleStatusAsync(Circle circle)
        {
            DefaultVal<Circle>(circle);
            circle.IsDel = true;
            await circleRepository.UpdateOneAsync(circle);
        }
        /// <summary>
        /// 插入圈子
        /// </summary>
        /// <param name="circle"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> InsertCircleAsync(Circle circle)
        {
            circle = DefaultVal<Circle>(circle);
            circle.CircleNo = await autoIncrementedRepository.GetSerialNumberWidthMallID("Circle", "CircleNo", circle.MallID);
            var putRes = await PutInCoupon(circle);
            if (!putRes.Item1)
            {
                return new Tuple<bool, string>(putRes.Item1, putRes.Item2);
            }
            await circleRepository.InsertAsync(circle);
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 更新圈子
        /// </summary>
        /// <param name="circle"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateCircleAsync(Circle circle)
        {
            var entity = DefaultVal<Circle>(circle);
            var old_circle = await circleRepository.GetAsync(circle.ID);
            entity.CircleNo = old_circle.CircleNo ?? await autoIncrementedRepository.GetSerialNumberWidthMallID("Circle", "CircleNo", circle.MallID);
            UpdateDefinition<Circle> update = Builders<Circle>.Update.Set(x => x.Name, entity.Name).Set(x => x.Desc, circle.Desc)
                .Set(x => x.SmallImage, circle.SmallImage).Set(x => x.BackGroundImage, entity.BackGroundImage)
                .Set(x => x.ListImage, circle.ListImage)
                .Set(x => x.BannerList, entity.BannerList)
                .Set(x => x.Label, circle.Label)
                .Set(x => x.Rank, circle.Rank)
                .Set(x => x.BaseJoinCount, circle.BaseJoinCount)
                .Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Updator, entity.Updator)
                .Set(x => x.UpdatorID, entity.UpdatorID)
                .Set(x => x.CircleNo, entity.CircleNo)
                .Set(x => x.EnglishName, circle.EnglishName)
                .Set(x => x.HomePageRecommend, circle.HomePageRecommend);
            var putRes = await PutInCoupon(entity);
            if (!putRes.Item1)
            {
                return new Tuple<bool, string>(putRes.Item1, putRes.Item2);
            }
            update = update.Set(x => x.CouponList, entity.CouponList);
            await circleRepository.UpdateCircleAsync(circle.ID, update);
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 圈子数据基本数据提交（不包括券）
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateCircleV2Async(Circle circle)
        {
            var entity = DefaultVal<Circle>(circle);
            var old_circle = await circleRepository.GetAsync(circle.ID);
            entity.CircleNo = old_circle.CircleNo ?? await autoIncrementedRepository.GetSerialNumberWidthMallID("Circle", "CircleNo", circle.MallID);
            UpdateDefinition<Circle> update = Builders<Circle>.Update.Set(x => x.Name, entity.Name).Set(x => x.Desc, circle.Desc)
                .Set(x => x.SmallImage, circle.SmallImage).Set(x => x.BackGroundImage, entity.BackGroundImage).Set(x => x.ListImage, circle.ListImage)
                .Set(x => x.BannerList, entity.BannerList).Set(x => x.Label, circle.Label).Set(x => x.Rank, circle.Rank).Set(x => x.BaseJoinCount, circle.BaseJoinCount)
                .Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, entity.Updator).Set(x => x.UpdatorID, entity.UpdatorID).Set(x => x.CircleNo, entity.CircleNo).Set(x => x.EnglishName, circle.EnglishName)
                .Set(x => x.HomePageRecommend, circle.HomePageRecommend);
            await circleRepository.UpdateCircleAsync(circle.ID, update);
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 投放券
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> PutInCoupon(Circle circle)
        {
            //券投放
            if (circle.CouponList != null && circle.CouponList.Count > 0)
            {
                #region 处理券
                //新增投放券
                var insertPutInCoupons = new List<PutInCouponEntity>();
                var updatePutInCoupons = new List<PutInCouponEntity>();
                foreach (var coupon in circle.CouponList)
                {
                    var putInCoupon = new PutInCouponEntity
                    {
                        CardVoucherRuleID = coupon.RuleID,
                        EDMaxGet = coupon.PutInCount,
                        EPMaxGet = coupon.PutInCount,
                        IsEDMaxGetInfinite = true,
                        IsEPMaxGetInfinite = true,
                        PutInChannelID = 27,
                        StoreCount = coupon.PutInCount,
                        ThirdPartyID = circle.CircleNo,
                        ThirdPartyItemID = $"{circle.CircleNo}_{coupon.RuleID}",
                        ThirdPartyName = $"{circle.Name}",
                        Type = (CouponCenter.Enum.CardVoucherType)coupon.Type,
                    };
                    if (coupon.PutID > 0 && coupon.UpdatePutInCount.HasValue && coupon.UpdatePutInCount != 0)
                    { //表示投放过
                        putInCoupon.StoreCount = coupon.UpdatePutInCount.Value;
                        putInCoupon.ID = coupon.PutID;
                        updatePutInCoupons.Add(putInCoupon);
                    }
                    else if (coupon.PutID <= 0)
                    {
                        insertPutInCoupons.Add(putInCoupon);
                    }
                }
                #endregion
                if (insertPutInCoupons.Count > 0 || updatePutInCoupons.Count > 0)
                {
                    // 券投放操作
                    var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                    {
                        AddPutInCoupon = insertPutInCoupons,
                        UpdatePutInCoupon = updatePutInCoupons,
                        MallID = circle.MallID,
                        UserID = CurrentUser.UserId,
                        UserName = CurrentUser.UserName,
                    });
                    if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                        {
                            return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                        }
                        foreach (var putInData in putInRes.Data.ItemResult.Values)
                        {
                            circle.CouponList.ForEach(o =>
                            {
                                if (o.RuleID == putInData.CardVoucherRuleID)
                                {
                                    o.PutID = putInData.PutInID;
                                    o.PushTime = DateTime.Now;
                                }
                            });
                        }
                    }
                    else
                    {
                        return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                    }

                }

            }
            return new Tuple<bool, string>(true, "");
        }
        #endregion


        /// <summary>
        /// 删除券
        /// </summary>
        /// <param name="circle"></param>
        /// <param name="putId"></param>
        /// <returns></returns>
        public async Task<string> DeleteCouponList(Circle circle, long putId)
        {
            var entity = DefaultVal<Circle>(circle);
            //券投放
            if (circle.CouponList != null && circle.CouponList.Count > 0)
            {
                var putInCoupons = circle.CouponList.Where(o => o.PutID == putId);
                var deletePutInCoupons = new List<PutInCouponEntity>();
                if (putInCoupons != null)
                {
                    deletePutInCoupons = GetPutInCouponEntity(putInCoupons.ToList(), circle, "Delete");
                }
                // 券投放操作
                var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                {
                    DeletePutInCoupon = deletePutInCoupons,
                    MallID = circle.MallID,
                    UserID = CurrentUser.UserId,
                    UserName = CurrentUser.UserName
                });
                if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                    {
                        return $"券和删除失败:{putInRes.Message}";
                    }
                    for (int i = 0; i < circle.CouponList.Count; i++)
                    {
                        if (circle.CouponList[i].PutID == putId)
                        {
                            circle.CouponList.Remove(circle.CouponList[i]);
                        }
                    }
                }
                else
                {
                    return $"券删除失败:{putInRes.Message}";
                }
            }
            await circleRepository.UpdateOneAsync(circle);
            return "";

        }

        public async Task<Topic> GetTopicCircleAsync(long id)
        {
            return await topicRepository.GetAsync(o => o.ID == id);
        }
        public async Task<Tuple<List<Topic>, long>> GetTopicListAsync(long mallId, int pageIndex, int pageSize, LeaseItemListSortType sortType, string circleName = "")
        {
            return await topicRepository.GetTopicListAsync(mallId, pageIndex, pageSize, sortType, circleName);
        }

        public async Task<Topic> GetTopicListAsync(long mallId, long id)
        {
            return await topicRepository.GetAsync(o => o.MallID == mallId && o.ID == id);
        }
        public async Task SaveTopicAsync(Topic topic)
        {
            DefaultVal<Topic>(topic);
            if (topic.ID <= 0)
            {
                await topicRepository.InsertAsync(topic);
                return;
            }
            await topicRepository.UpdateOneAsync(topic);
        }
        /// <summary>
        /// 更新话题状态（上下线删除）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">1：上线 0：下线  -1：删除</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ChangeTopicStatus(long id, int status)
        {
            var topic = await topicRepository.GetAsync(x => x.ID == id && x.IsDel == false);
            if (topic == null)
            {
                return new Tuple<bool, string>(false, "操作的数据不存在");
            }
            var update = Builders<Topic>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, CurrentUser.UserName).Set(x => x.UpdatorID, CurrentUser.UserId);
            if (status == -1)
            {
                update = update.Set(x => x.IsDel, true);
            }
            else
            {
                update = update.Set(x => x.Status, (Enum.OnLineStatus)status);
            }
            await topicRepository.UpdateTopicAsync(id, update);
            return new Tuple<bool, string>(true, "操作成功");
        }
        /// <summary>
        /// 删除话题（仅支持删除）
        /// </summary>
        /// <param name="topic"></param>
        /// <returns></returns>
        public async Task<bool> UpdateTopicStatusAsync(Topic topic)
        {
            DefaultVal<Topic>(topic);
            topic.IsDel = true;
            return await topicRepository.UpdateOneAsync(topic);
        }
        public async Task<Topic> GetOnTopicAsync(long id)
        {
            return await topicRepository.GetAsync(o => o.ID == id);
        }


        public async Task<Tuple<List<CommunityContent>, long>> GetContentListAsync(long mallId, int pageIndex, int pageSize, string sortType, string sortName, string contentName = "", string mobile = "", string circleName = "", string topicName = "", AuditStatus? auditStatus = null)
        {

            var res = await communityContentRepository.GetListAsync(mallId, pageIndex, pageSize, sortType, sortName, contentName, mobile, circleName, topicName, auditStatus);
            if (res.Item1 != null && res.Item1.Count > 0)
            {
                var ids = res.Item1.Select(x => x.ID).ToList();
                var countRes =await  GetCommentCountByContentIDs(mallId, ids);
                if (countRes!=null&& countRes.Count>0) {
                    foreach (var item in countRes)
                    {
                        var contentItem = res.Item1.FirstOrDefault(x => x.ID == item.ContentId);
                        if (contentItem!=null) {
                            contentItem.NotAuditCommentCount = item.Count;
                        }
                    }
                }
            }

            return res;
        }


        public async Task<bool> UpdateCommunityContentStatusAsync(CommunityContent communityContent)
        {
            DefaultVal<CommunityContent>(communityContent);
            return await communityContentRepository.UpdateOneAsync(communityContent);
        }


        private List<PutInCouponEntity> GetPutInCouponEntity(List<CircleCoupon> couponList, Circle circle, string type)
        {
            var list = new List<PutInCouponEntity>();
            foreach (var item in couponList)
            {
                var putInCouponEntity = new PutInCouponEntity
                {
                    CardVoucherRuleID = item.RuleID,
                    IsEPMaxGetInfinite = true,
                    IsEDMaxGetInfinite = true,
                    EDMaxGet = item.PutInCount,
                    EPMaxGet = item.PutInCount,
                    PutInChannelID = 27,
                    ThirdPartyName = circle.Name,
                    Type = CouponCenter.Enum.CardVoucherType.Coupon
                };
                if (type == "Insert")
                {
                    item.PushTime = DateTime.Now;
                    circle.CircleNo = circle.CircleNo;
                    putInCouponEntity.ThirdPartyItemID = item.RuleID;
                    putInCouponEntity.StoreCount = item.PutInCount;
                    putInCouponEntity.ThirdPartyID = circle.CircleNo;
                }
                else
                {
                    putInCouponEntity.ID = item.PutID;
                    putInCouponEntity.ThirdPartyItemID = item.RuleID;
                    putInCouponEntity.ThirdPartyID = circle.CircleNo;
                    putInCouponEntity.StoreCount = item.UpdatePutInCount.HasValue ? item.UpdatePutInCount.Value : 0;
                }
                list.Add(putInCouponEntity);
            }
            return list;
        }

        public async Task<bool> UpdateRankAsync(long mallID, long id, long rank)
        {
            var filter = CommunityContentRepository.Filter.Where(e => e.MallID == mallID && e.ID == id);
            var updator = Builders<CommunityContent>.Update.Set(e => e.Rank, rank).Set(e => e.UpdateTime, DateTime.Now)
                .Set(e => e.UpdatorID, CurrentUser.UserId).Set(e => e.Updator, CurrentUser.UserName);
            return await communityContentRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }

        public async Task<bool> UpdateContenStatusAsync(long mallID, long id, CommunityContentStatus status)
        {
            var filter = CommunityContentRepository.Filter.Where(e => e.MallID == mallID && e.ID == id);
            var updator = Builders<CommunityContent>.Update.Set(e => e.Status, status).Set(e => e.UpdateTime, DateTime.Now)
                .Set(e => e.UpdatorID, CurrentUser.UserId).Set(e => e.Updator, CurrentUser.UserName);
            return await communityContentRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }

        public async Task<bool> DeleteContentAsync(long mallID, long id)
        {
            var filter = CommunityContentRepository.Filter.Where(e => e.MallID == mallID && e.ID == id);
            var updator = Builders<CommunityContent>.Update.Set(e => e.IsDel, true).Set(e => e.UpdateTime, DateTime.Now)
                .Set(e => e.UpdatorID, CurrentUser.UserId).Set(e => e.Updator, CurrentUser.UserName);
            return await communityContentRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }
        #region 社群配置
        /// <summary>
        /// 获取社群配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>

        public async Task<CommunityConfig> GetConfigByMallID(long mallID)
        {
            var config = await communityConfigRepository.GetConfigByMallID(mallID);
            if (config == null)
            {

                config = new CommunityConfig()
                {
                    MallID = mallID
                };
            }
            // 查询券的实时剩余库存
            if (config.IsRewardCoupon)
            {
                if (config.CouponRuleList != null && config.CouponRuleList.Count > 0)
                {
                    var ruleidList = config.CouponRuleList.Select(e =>
                    {
                        return new GetCouponRuleList_In
                        {
                            CVRID = e.RuleID,
                        };
                    }).ToList();
                    var rulesRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new GetCouponRuleListParam
                    {
                        GetCouponRuleInList = ruleidList
                    });
                    if (rulesRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        foreach (var ruleCoupon in rulesRes.Data.GetCouponRuleOutList)
                        {
                            var inviteCoupon = config.CouponRuleList.FirstOrDefault(e => e.RuleID == ruleCoupon.ID);
                            if (inviteCoupon != null)
                            {
                                inviteCoupon.StoreCount = ruleCoupon.StoreCount;
                                inviteCoupon.StoreOverCount = ruleCoupon.StoreOverGount;
                                inviteCoupon.TypeName = ruleCoupon.Type.GetDesc();
                            }
                        }
                    }
                }

            }

            return config;
        }
        /// <summary>
        /// 更新社群配置
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateCommunityConfig(CommunityConfig model)
        {
            string redisKey = $"Community:Reward_{model.MallID}";
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, redisKey, TimeSpan.FromSeconds(10));
            var startTime = DateTime.Now;
            while (!isLock)//未获取锁
            {
                isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, model.MallID, TimeSpan.FromSeconds(10));
                if (!isLock && DateTime.Now.Subtract(startTime).TotalSeconds > 5)
                    return new Tuple<bool, string>(false, $"修改超时");
            }
            try
            {
                var config = await communityConfigRepository.GetConfigByMallID(model.MallID);
                if (model.UpdateType==3) 
                {
                    var putInCoupons = new List<PutInCouponEntity>();
                    var updateCoupons = new List<PutInCouponEntity>();
                    var deleteCoupons = new List<PutInCouponEntity>();
                    if (model.IsRewardCoupon && model.CouponRuleList != null && model.CouponRuleList.Count > 0)
                    {
                        for (int i = 0; i < model.CouponRuleList.Count; i++)
                        {
                            var item = model.CouponRuleList[i];
                            var putInCoupon = new PutInCouponEntity
                            {
                                CardVoucherRuleID = item.RuleID,
                                EDMaxGet = item.PutInCount,
                                EPMaxGet = item.PutInCount,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = 27,
                                ThirdPartyID = "RewardCoupon_" + model.MallID,
                                ThirdPartyItemID = item.RuleID,
                                ThirdPartyName = "发文奖励",
                                Type = (CouponCenter.Enum.CardVoucherType)item.Type
                            };
                            if (config != null && config.CouponRuleList != null && config.CouponRuleList.Count > 0)//之前有数据
                            {
                                var couponItem = config.CouponRuleList.FirstOrDefault(x => x.RuleID == item.RuleID);
                                if (couponItem == null)
                                {
                                    if (item.IsDel)
                                    {
                                        continue;
                                    }
                                    putInCoupon.StoreCount = item.PutInCount;
                                    putInCoupons.Add(putInCoupon);
                                }
                                else if (couponItem != null)
                                {
                                    putInCoupon.ID = couponItem.PutID;

                                    if (item.IsDel)
                                    {
                                        deleteCoupons.Add(putInCoupon);
                                    }
                                    else if (item.UpdatePutInCount.HasValue && item.UpdatePutInCount > 0)
                                    {
                                        putInCoupon.StoreCount = item.UpdatePutInCount.Value;
                                        updateCoupons.Add(putInCoupon);
                                    }
                                }

                            }
                            else
                            {
                                if (item.IsDel)
                                {
                                    continue;
                                }
                                putInCoupon.StoreCount = item.PutInCount;
                                putInCoupons.Add(putInCoupon);
                            }
                        }
                    }
                    if (!model.IsRewardCoupon && config.IsRewardCoupon && config.CouponRuleList != null && config.CouponRuleList.Count > 0)
                    {
                        for (int i = 0; i < config.CouponRuleList.Count; i++)
                        {
                            var item = config.CouponRuleList[i];
                            var putInCoupon = new PutInCouponEntity
                            {
                                ID = item.PutID,
                                CardVoucherRuleID = item.RuleID,
                                EDMaxGet = item.PutInCount,
                                EPMaxGet = item.PutInCount,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = 27,
                                ThirdPartyID = "RewardCoupon_" + model.MallID,
                                ThirdPartyItemID = item.RuleID,
                                ThirdPartyName = "发文奖励",
                                Type = (CouponCenter.Enum.CardVoucherType)item.Type
                            };
                            deleteCoupons.Add(putInCoupon);
                        }
                    }
                    if (putInCoupons.Count > 0 || updateCoupons.Count > 0 || deleteCoupons.Count > 0)
                    {
                        // 券投放操作
                        var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                        {
                            AddPutInCoupon = putInCoupons,
                            UpdatePutInCoupon = updateCoupons,
                            DeletePutInCoupon = deleteCoupons,
                            MallID = model.MallID,
                            UserID = CurrentUser.UserId,
                            UserName = CurrentUser.UserName,
                        });
                        if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                            {
                                return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                            }
                            foreach (var putInData in putInRes.Data.ItemResult.Values)
                            {
                                if (model.CouponRuleList != null && model.CouponRuleList.Count > 0)
                                {
                                    var putInCoupon = model.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                    if (putInCoupon != null)
                                    {
                                        putInCoupon.PutID = putInData.PutInID;
                                    }
                                }

                            }
                        }
                        else
                        {
                            return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                        }
                    }
                }

                if (config == null) //之前没有新增
                {
                    model.CreateTime = DateTime.Now;
                    model.Creator = CurrentUser.UserName;
                    model.CreatorID = CurrentUser.UserId;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = CurrentUser.UserId;
                    model.Updator = CurrentUser.UserName;
                    await communityConfigRepository.InsertAsync(model);
                }
                else
                {
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = CurrentUser.UserId;
                    model.Updator = CurrentUser.UserName;
                    await communityConfigRepository.UpdateComponentField(config.ID, model);
                }
                return new Tuple<bool, string>(true, "");
            }
            catch (Exception ex)
            {

                return new Tuple<bool, string>(false, $"操作异常:{ex.Message}");
            }
            finally
            {
                await RedisServiceClient.CacheInstance.Database.LockReleaseAsync(redisKey, redisKey);
            }

        }
        #endregion
        public async Task<Tuple<List<CommunityContentComment>, long>> GetContentCommentListAsync(long mallID, long communityContentID, string nickName, int pageIndex, int pageSize, LeaseItemListSortType sortType, AuditStatus? auditStatus = null)
        {
            return await communityContentCommentRespository.GetListAsync(mallID, communityContentID, nickName, pageIndex, pageSize, sortType, auditStatus);
        }
        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<CommunityContentComment> GetCommunityByID(long mallID, long ID)
        {
            return await communityContentCommentRespository.GetAsync(x => x.MallID == mallID && x.ID == ID);
        }

        public async Task<bool> DeleteCommentItem(long mallid, long id, int commentIndex)
        {
            var resutlt = await communityContentCommentRespository.FindOneAndUpdateAsync(o => o.MallID == mallid
              && o.ID == id, Builders<CommunityContentComment>.Update.Set(e => e.Comments[commentIndex].IsDel, true));
            if (resutlt == null) { return false; }
            //删除成功回复内容,查询发布内容数据,更新评论次数
            await communityContentRepository.FindOneAndUpdateAsync(o => o.ID == resutlt.CommunityContentID, Builders<CommunityContent>.Update.Inc(x => x.CommentCount, -1));
            return true;
        }


        public async Task<bool> DeleteCommentContent(long mallid, long id)
        {
            var resutlt = await communityContentCommentRespository.FindOneAndUpdateAsync(o => o.MallID == mallid
              && o.ID == id, Builders<CommunityContentComment>.Update.Set(x => x.IsDel, true).Set(x => x.Status, CommunityContentStatus.AdminDel));
            if (resutlt == null) { return false; }
            if (resutlt.Comments == null)
            {
                resutlt.Comments = new List<CommentItem>();
            }
            var index = resutlt.Comments.Where(x => x.IsDel == false).Count();
            //删除成功回复内容,查询发布内容数据,更新评论次数
            await communityContentRepository.FindOneAndUpdateAsync(o => o.ID == resutlt.CommunityContentID, Builders<CommunityContent>.Update.Inc(x => x.CommentCount, -(index + 1)));
            return true;
        }
        /// <summary>
        /// 根据idlist获取话题
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<Topic>> GetTopicListByIds(long mallid, List<long> ids)
        {
            return await topicRepository.GetListAsync(x => x.IsDel == false && ids.Contains(x.ID));
        }
        /// <summary>
        /// 获取圈子加入人列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<CircleJoinRecord>, long>> CircleUserList(long mallID, long circleID, int pageIndex, int pageSize)
        {
            var filter = Builders<CircleJoinRecord>.Filter.Where(x => x.MallID == mallID && x.CircleID == circleID);
            var list = new List<CircleJoinRecord>() { };
            var sort = CircleJoinRecordRepository.Sort.Descending(x => x.JoinTime);
            var count = await circleJoinRecordRepository.CountAsync(filter);
            if (pageSize == 0)
            {
                list = await circleJoinRecordRepository.GetListAsync(filter, null, sort);
            }
            else
            {
                list = await circleJoinRecordRepository.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            }
            return new Tuple<List<CircleJoinRecord>, long>(list, count);
        }
        #region 贴纸设置
        /// <summary>
        /// 获取贴纸列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="PageSize"></param>
        /// <returns></returns>

        public async Task<Tuple<List<CommunityWatermark>, long>> GetWatermarkList(long mallid, int pageIndex, int pageSize)

        {
            return await communityWatermarkRepository.TupleList(Builders<CommunityWatermark>.Filter.Where(x => x.MallID == mallid && !x.IsDel), Builders<CommunityWatermark>.Sort.Descending(x => x.Rank).Descending(x => x.CreateTime), pageIndex: pageIndex, pageSize: pageSize);
        }
        /// <summary>
        ///添加贴纸
        /// </summary>
        /// <returns></returns>
        public async Task InsertWatermark(CommunityWatermark watermark)
        {
            var entity = DefaultVal<CommunityWatermark>(watermark);
            await communityWatermarkRepository.InsertAsync(entity);
        }
        /// <summary>
        /// 删除贴纸
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> DeleteWatermark(long mallid, long id)
        {
            var entity = await communityWatermarkRepository.GetAsync(x => x.MallID == mallid && x.ID == id);
            if (entity == null)
            {
                return new Tuple<bool, string>(false, "该贴纸不存在");
            }
            entity = DefaultVal<CommunityWatermark>(entity);
            var result = await communityWatermarkRepository.UpdateWatermark(id, Builders<CommunityWatermark>.Update.Set(x => x.IsDel, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, entity.Updator).Set(x => x.UpdatorID, entity.UpdatorID));
            if (result)
            {
                return new Tuple<bool, string>(true, "");
            }
            return new Tuple<bool, string>(false, "删除失败");
        }
        /// <summary>
        /// 修改排序权重
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ChangeWatermarkRank(long mallid, long id, long rank)
        {
            var entity = await communityWatermarkRepository.GetAsync(x => x.MallID == mallid && x.ID == id);
            if (entity == null)
            {
                return new Tuple<bool, string>(false, "该贴纸不存在");
            }
            entity = DefaultVal<CommunityWatermark>(entity);
            var result = await communityWatermarkRepository.UpdateWatermark(id, Builders<CommunityWatermark>.Update.Set(x => x.Rank, rank).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, entity.Updator).Set(x => x.UpdatorID, entity.UpdatorID));
            if (result)
            {
                return new Tuple<bool, string>(true, "");
            }
            return new Tuple<bool, string>(false, "调整排序权重失败");
        }
        #endregion

        #region 主理人管理&&用户
        /// <summary>
        /// 主理人列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="status"></param>
        /// <param name="mobile"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<CommunityOwner>, long>> GetOwnerList(long mallid, UserStatus? status, string mobile, int pageSize, int pageIndex)
        {
            return await communityOwnerRepository.GetOwnerList(mallid, status, mobile, pageSize, pageIndex);
        }
        /// <summary>
        /// 添加或者编辑主理人
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> InsertOwner(long mallid, string mobile)
        {
            //获取用户
            var owner = new CommunityOwner();
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = mallid, Mobile = mobile });
            if (userRes.Code == 311)
            {
                return new Tuple<bool, string>(false, "还不是会员，请先注册");
            }
            else if (userRes.Code == 1)
            {
                owner = new CommunityOwner()
                {
                    UID = userRes.Data.ID,
                    Mobile = mobile,
                    MallID = mallid,
                    IsDel = false,
                    Status = UserStatus.Normal
                };
            }
            else
            {
                return new Tuple<bool, string>(false, userRes.Message);
            }
            //判断是否存在
            if (await communityOwnerRepository.ExistsAsync(x => x.UID == userRes.Data.ID && x.MallID == mallid && !x.IsDel))
            {
                return new Tuple<bool, string>(false, "该用户已经是主理人，不能重复添加");
            }
            //获取会员
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = mallid, UserID = owner.UID });
            if (cardRes.Code == 1)
            {
                owner.CardNo = cardRes.Data.CardNo;
            }
            owner = DefaultVal<CommunityOwner>(owner);
            await communityOwnerRepository.InsertAsync(owner);
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 更新主理人
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="status">-1：删除;0:禁用;1:启动</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateOwnerStatus(long mallid, long id, int status)
        {
            var owner = await communityOwnerRepository.GetAsync(x => x.MallID == mallid && x.ID == id);
            if (owner == null)
            {
                return new Tuple<bool, string>(false, "该主理人不存在");
            }
            owner = DefaultVal<CommunityOwner>(owner);
            var result = false;
            if (status == -1) //表示删除
            {
                result = await communityOwnerRepository.UpdateOwner(id, Builders<CommunityOwner>.Update.Set(x => x.IsDel, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, owner.Updator).Set(x => x.UpdatorID, owner.UpdatorID));
            }
            else if (status == 0 || status == 1)
            {
                result = await communityOwnerRepository.UpdateOwner(id, Builders<CommunityOwner>.Update.Set(x => x.Status, (UserStatus)status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, owner.Updator).Set(x => x.UpdatorID, owner.UpdatorID));
            }
            else
            {
                return new Tuple<bool, string>(false, "参数错误");
            }
            if (result)
            {

                return new Tuple<bool, string>(true, "");
            }
            else
            {
                return new Tuple<bool, string>(false, "操作失败");
            }
        }
        /// <summary>
        /// 获取用户
        /// </summary>
        public async Task<Tuple<List<CommunityUser>, long>> GetUserList(long mallid, string mobile, long? circleId, long? topicId, UserStatus? status, int pageSize, int pageIndex)
        {
            return await communityUserRespository.GetUserList(mallid, mobile, circleId, topicId, status, pageSize, pageIndex);
        }

        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="status">-1：删除;0:禁用;1:启动</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateUserStatus(long mallid, long id, int status)
        {
            var user = await communityUserRespository.GetAsync(x => x.MallID == mallid && x.ID == id);
            if (user == null)
            {
                return new Tuple<bool, string>(false, "该用户不存在");
            }
            user = DefaultVal<CommunityUser>(user);
            var result = false;
            if (status == -1) //表示删除
            {
                result = await communityUserRespository.UpdateOwner(id, Builders<CommunityUser>.Update.Set(x => x.IsDel, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, user.Updator).Set(x => x.UpdatorID, user.UpdatorID));
            }
            else if (status == 0 || status == 1)
            {
                result = await communityUserRespository.UpdateOwner(id, Builders<CommunityUser>.Update.Set(x => x.Status, (UserStatus)status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, user.Updator).Set(x => x.UpdatorID, user.UpdatorID));
            }
            else
            {
                return new Tuple<bool, string>(false, "参数错误");
            }
            if (result)
            {

                return new Tuple<bool, string>(true, "");
            }
            else
            {
                return new Tuple<bool, string>(false, "操作失败");
            }
        }
        /// <summary>
        /// 获取选择的话题
        /// </summary>
        /// <returns></returns>
        public async Task<List<JoinProject>> GetSelectTopics(long mallid)
        {
            var res = await topicRepository.GetListAsync(Builders<Topic>.Filter.Where(x => x.MallID == mallid && x.Status == OnLineStatus.OnLine && !x.IsDel), projection: Builders<Topic>.Projection.Include(x => x.ID).Include(x => x.Name));

            return res.Select(item => new JoinProject()
            {
                ID = item.ID,
                Name = item.Name
            }).ToList();
        }
        /// <summary>
        /// 获取选择的圈子
        /// </summary>
        /// <returns></returns>
        public async Task<List<JoinProject>> GetSelectCircle(long mallid)
        {
            var res = await circleRepository.GetListAsync(Builders<Circle>.Filter.Where(x => x.MallID == mallid && x.Status == OnLineStatus.OnLine && !x.IsDel), projection: Builders<Circle>.Projection.Include(x => x.ID).Include(x => x.Name));
            return res.Select(item => new JoinProject()
            {
                ID = item.ID,
                Name = item.Name
            }).ToList();
        }
        #endregion

        #region 社群研发配置
        /// <summary>
        /// 根据mallID获取研发配置
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<CommunityExtentionConfig> GetExtentionConfigByMallID(long MallID)
        {
            var config = await communityExtentionConfigRepository.GetExtentionConfigByMallID(MallID);
            if (config == null)
            {
                config = new CommunityExtentionConfig()
                {
                    MallID = MallID,
                    IsShowWatermark = false,
                    IsShowPublishBtnPhoto = false,
                    IsShowHotTopic = false,
                    CheckGreenTextSupplier = CheckGreenSupplier.None,
                    CheckGreenImageSupplier = CheckGreenSupplier.None
                };
            }
            return config;
        }
        /// <summary>
        /// 更新研发配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateExtentionConfig(CommunityExtentionConfig config)
        {
            var oldConfig = await communityExtentionConfigRepository.GetExtentionConfigByMallID(config.MallID);
            DefaultVal<CommunityExtentionConfig>(config);
            if (oldConfig == null) //新增
            {
                await communityExtentionConfigRepository.InsertAsync(config);
                if (!config.IsNeedAudit)
                {
                    await communityConfigRepository.UpdateNeedAudit(oldConfig.ID, config.UpdatorID);
                }
                return new Tuple<bool, string>(true, "添加成功");
            }
            else //编辑
            {
                var updator = Builders<CommunityExtentionConfig>.Update
                    .Set(e => e.UpdateTime, DateTime.Now)
              .Set(e => e.UpdatorID, CurrentUser.UserId)
              .Set(e => e.Updator, CurrentUser.UserName).Set(e => e.RewardRemarks, config.RewardRemarks)
              .Set(e => e.IsShowHotTopic, config.IsShowHotTopic).Set(e => e.IsShowPublishBtnPhoto, config.IsShowPublishBtnPhoto).Set(e => e.IsShowWatermark, config.IsShowWatermark).Set(e => e.CheckGreenTextSupplier, config.CheckGreenTextSupplier).Set(e => e.CheckGreenImageSupplier, config.CheckGreenImageSupplier).Set(e => e.HasTopic, config.HasTopic).Set(e => e.HasTitle, config.HasTitle).Set(e => e.HasMultiplePictures, config.HasMultiplePictures).Set(e => e.IsNeedAudit, config.IsNeedAudit)
              .Set(e => e.IsRewardCoupon, config.IsRewardCoupon)
               .Set(e => e.IsRewardGame, config.IsRewardGame)
               .Set(e => e.IsShowUserLike, config.IsShowUserLike);
                var update = await communityExtentionConfigRepository.UpdateExtentionConfig(oldConfig.ID, updator);
                if (update)
                {
                    if (!config.IsNeedAudit)
                    {
                        await communityConfigRepository.UpdateNeedAudit(oldConfig.ID, config.UpdatorID);
                    }
                    return new Tuple<bool, string>(true, "编辑成功");
                }
                else
                {
                    return new Tuple<bool, string>(true, "编辑失败");
                }
            }
        }
        #endregion

        #region 审核
        /// <summary>
        /// 审核内容
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> auditContent(long mallId, long id, AuditStatus status, string remarks)
        {
            if (status != AuditStatus.AuditYes&& status != AuditStatus.AuditNo) {
                return new Tuple<bool, string>(false, "参数异常");
            }
            var content = await communityContentRepository.GetAsync(x => x.ID == id && x.MallID == mallId);
            if (content == null || content.IsDel)
            {

                return new Tuple<bool, string>(false, "内容不存在");
            }
            if (content.AuditStatus != AuditStatus.NotAudit)
            {
                return new Tuple<bool, string>(false, "当前内容已审核");
            }
            var update = Builders<CommunityContent>.Update.Set(x => x.AuditStatus, status).Set(x => x.AuditInfo, new OperatorLog()
            {
                OperatorID = CurrentUser.UserId,
                OperatorName = CurrentUser.UserName,
                OperatorTime = DateTime.Now,
                Remarks = remarks

            }).Push(x => x.Logs, new OperatorLog()
            {
                OperatorID = CurrentUser.UserId,
                OperatorName = CurrentUser.UserName,
                OperatorTime = DateTime.Now,
                Remarks = "变更审核状态：" + status.GetDesc()

            }).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, CurrentUser.UserName).Set(x => x.UpdatorID, CurrentUser.UserId);
            if (status == AuditStatus.AuditYes)
            {
                update = update.Set(x => x.Status, CommunityContentStatus.Show).Set(x => x.FirstLaunchTime, DateTime.Now);
            }
            content = await communityContentRepository.FindOneAndUpdateAsync(
                Builders<CommunityContent>.Filter.Where(x => x.ID == id), update);
            var _ = Task.Run(async () =>
            {
                await RewardByContent(content);
                await RewardBonusByJoinTopic(content);
                #region 消息中心2.0
                try
                {
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("auditTime", content.AuditInfo.OperatorTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("title", content.Title);
                    parameters.Add("auditRemarks", content.AuditInfo.Remarks);
                    parameters.Add("id", content.ID.ToString());
                    parameters.Add("CreateTime", content.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    await Mc.MessageCenter2.Client.MessageService.Instance.SendMessage(new MessageCenter2.Client.contract.SendMessageRequest()
                    {
                        MallId = content.MallID,
                        Module = "custombusiness",
                        Event = status == AuditStatus.AuditYes?"content_audit_success":"content_audit_fail",
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.contract.UserAuth()
                        {
                            UserId = content.UID
                        }
                    });
                }
                catch (Exception ex)
                {
                }
                #endregion

            });
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 审核评论
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="remarks"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> auditComment(long mallId, long id, AuditStatus status, string remarks)
        {
            if (status != AuditStatus.AuditYes && status != AuditStatus.AuditNo)
            {
                return new Tuple<bool, string>(false, "参数异常");
            }
            var comment = await communityContentCommentRespository.GetAsync(x => x.ID == id && x.MallID == mallId);
            if (comment == null || comment.IsDel)
            {

                return new Tuple<bool, string>(false, "评论不存在");
            }
            if (comment.AuditStatus != AuditStatus.NotAudit)
            {
                return new Tuple<bool, string>(false, "当前评论已审核");
            }
            var update = Builders<CommunityContentComment>.Update.Set(x => x.AuditStatus, status).Set(x => x.AuditInfo, new OperatorLog()
            {
                OperatorID = CurrentUser.UserId,
                OperatorName = CurrentUser.UserName,
                OperatorTime = DateTime.Now,
                Remarks = remarks

            }).Push(x => x.Logs, new OperatorLog()
            {
                OperatorID = CurrentUser.UserId,
                OperatorName = CurrentUser.UserName,
                OperatorTime = DateTime.Now,
                Remarks = "变更审核状态：" + status.GetDesc()

            }).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, CurrentUser.UserName).Set(x => x.UpdatorID, CurrentUser.UserId);
            if (status == AuditStatus.AuditYes)
            {
                update = update.Set(x => x.Status, CommunityContentStatus.Show);
            }
            comment = await communityContentCommentRespository.FindOneAndUpdateAsync(
                Builders<CommunityContentComment>.Filter.Where(x => x.ID == id), update);
            CommunityContent content = new CommunityContent();
            if (comment.AuditStatus == AuditStatus.AuditYes)
            {
                //更新内容 表的数据
                content = await communityContentRepository.FindOneAndUpdateAsync(CommunityContentRepository.Filter.Where(x => x.ID == comment.CommunityContentID), CommunityContentRepository.Update.Inc(x => x.CommentCount, 1));
            }
            else {
                content = await communityContentRepository.GetAsync(x => x.ID == comment.CommunityContentID);
            }
            var _ = Task.Run(async () =>
            {
                await RewardBonusByComment(comment);
                await RewardBonusByCommented(comment);
                #region 消息中心2.0
                try
                {
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("auditTime", comment.AuditInfo.OperatorTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("comment", comment.Comment);
                    parameters.Add("contentTitle", content.Title);
                    parameters.Add("auditRemarks", comment.AuditInfo.Remarks);
                    parameters.Add("id", comment.ID.ToString());
                    parameters.Add("contentId", comment.CommunityContentID.ToString());
                    parameters.Add("CreateTime", comment.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    await Mc.MessageCenter2.Client.MessageService.Instance.SendMessage(new MessageCenter2.Client.contract.SendMessageRequest()
                    {
                        MallId = comment.MallID,
                        Module = "custombusiness",
                        Event = status == AuditStatus.AuditYes ? "comment_audit_success" : "comment_audit_fail",
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.contract.UserAuth()
                        {
                            UserId = comment.UID
                        }
                    });
                }
                catch (Exception ex)
                {
                }
                #endregion
            });
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 更新评论状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateCommentStatus(long mallId, long id, CommunityContentStatus status)
        {
            var filter = CommunityContentCommentRespository.Filter.Where(e => e.MallID == mallId && e.ID == id && !e.IsDel);
            var updator = Builders<CommunityContentComment>.Update.Set(e => e.Status, status).Set(e => e.UpdateTime, DateTime.Now)
                .Set(e => e.UpdatorID, CurrentUser.UserId).Set(e => e.Updator, CurrentUser.UserName).Push(x => x.Logs, new OperatorLog()
                {
                    OperatorID = CurrentUser.UserId,
                    OperatorName = CurrentUser.UserName,
                    OperatorTime = DateTime.Now,
                    Remarks = "变更状态：" + status.GetDesc()

                });
            var comment = await communityContentCommentRespository.FindOneAndUpdateAsync(filter, update: updator);
            if (comment == null)
            {
                return new Tuple<bool, string>(false, "评论不存在");
            }
            if (comment.Status == CommunityContentStatus.Show)
            {
                //更新内容 表的数据
                await communityContentRepository.FindOneAndUpdateAsync(CommunityContentRepository.Filter.Where(x => x.ID == comment.CommunityContentID), CommunityContentRepository.Update.Inc(x => x.CommentCount, comment.Comments == null ? 1 : comment.Comments.Count + 1));
            }
            else
            {
                //更新内容 表的数据
                await communityContentRepository.FindOneAndUpdateAsync(CommunityContentRepository.Filter.Where(x => x.ID == comment.CommunityContentID), CommunityContentRepository.Update.Inc(x => x.CommentCount, comment.Comments == null ? -1 : -(comment.Comments.Count + 1)));
            }
            return new Tuple<bool, string>(true, "");

        }
        #endregion

        #region 奖励
        /// <summary>
        /// 发布文章奖励
        /// </summary>
        /// <returns></returns>
        public static async Task RewardByContent(CommunityContent content)
        {
            if (content.AuditStatus != AuditStatus.AuditYes)
            {
                return;
            }
            string redisKey = $"Community:Reward_{content.MallID}";
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, redisKey, TimeSpan.FromSeconds(10));
            var startTime = DateTime.Now;
            while (!isLock)//未获取锁
            {
                isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, redisKey, TimeSpan.FromSeconds(10));
                if (!isLock && DateTime.Now.Subtract(startTime).TotalSeconds > 5)
                {
                    var rewardLog = new CommunityRewardRecord
                    {
                        MallID = content.MallID,
                        UID = content.UID,
                        //RewardType = Enum.RewardType.Bonus,
                        BusinessID = content.ContentNo,
                        BusinessType = RewardBusinessType.Content,
                        // RewardBonus = config.RewardBonus,
                        RewardTime = DateTime.Now,
                        RewardStatus = RewardStatus.WaitReward,
                        Remarks = "发送奖励超时"
                    };
                    await communityRewardRecordRepo.InsertAsync(rewardLog);
                    return;
                }
            }
            try
            {
                var config = await communityConfigRepository.GetAsync(x => x.MallID == content.MallID);
                #region 发布圈子内容
                if (config != null && (config.IsRewardBonus || config.IsRewardCoupon || config.IsRewardGame))
                {
                    if (config.RewardLimit.HasValue && config.RewardLimit != 0)
                    {

                        var rewardCount = await communityRewardRecordRepo.GetRewardCountByUserId(content.MallID, RewardBusinessType.Content, content.UID);
                        if (rewardCount >= config.RewardLimit)
                        {
                            return;
                        }
                    }
                    if (config.IsRewardBonus && config.RewardBonus > 0)
                    {
                        var rewardLog = new CommunityRewardRecord
                        {
                            MallID = content.MallID,
                            UID = content.UID,
                            RewardType = Enum.RewardType.Bonus,
                            BusinessID = content.ContentNo,
                            BusinessType = RewardBusinessType.Content,
                            RewardBonus = config.RewardBonus,
                            RewardTime = DateTime.Now,
                            RewardStatus = RewardStatus.NotReward,
                        };
                        if (config.RewardAllBonusLimit.HasValue && config.RewardAllBonusLimit != 0)
                        {
                            var rewardBonus = await communityRewardRecordRepo.GetRewardBonusByUserId(content.MallID, content.UID);
                            if (rewardBonus < config.RewardAllBonusLimit)
                            {
                                await RewardBonus(rewardLog);
                            }
                        }
                        else {
                            await RewardBonus(rewardLog);
                        }
                    
                    }
                    if (config.IsRewardCoupon && config.CouponRuleList != null && config.CouponRuleList.Count > 0) //发券
                    {
                        for (int i = 0; i < config.CouponRuleList.Count; i++)
                        {
                            var item = config.CouponRuleList[i];
                            var rewardLog = new CommunityRewardRecord
                            {
                                MallID = content.MallID,
                                UID = content.UID,
                                RewardType = Enum.RewardType.Coupon,
                                BusinessID = content.ContentNo,
                                BusinessType = RewardBusinessType.Content,
                                RewardedCoupon = new RewardedCoupon()
                                {
                                    RuleID = item.RuleID,
                                    PutID = item.PutID,
                                    Name = item.Name,
                                    Count = item.RewardCount,
                                },
                                RewardTime = DateTime.Now,
                            };
                            await RewardCoupon(rewardLog);
                            if (rewardLog.RewardStatus == RewardStatus.Success)
                            {
                                // 减库存
                                await communityConfigRepository.FindOneAndUpdateAsync(e => e.ID == config.ID, Builders<CommunityConfig>.Update.Inc(e => e.CouponRuleList[i].RemainCount, -item.RewardCount));
                            }
                        }
                    }
                    if (config.IsRewardGame && config.RewardGameList != null && config.RewardGameList.Count > 0)
                    {
                        for (int i = 0; i < config.RewardGameList.Count; i++)
                        {
                            var item = config.RewardGameList[i];
                            var rewardLog = new CommunityRewardRecord
                            {
                                MallID = content.MallID,
                                UID = content.UID,
                                RewardType = Enum.RewardType.Game,
                                BusinessID = content.ContentNo,
                                BusinessType = RewardBusinessType.Content,
                                RewardedGame = new RewardedGame()
                                {
                                    ID = item.ID,
                                    Name = item.Name,
                                    Count = item.RewardCount,
                                    TypeId = item.TypeId
                                },
                                RewardTime = DateTime.Now,
                            };
                            await RewardGames(rewardLog);
                        }
                    }
                }
                #endregion
            }
            finally
            {
                await RedisServiceClient.CacheInstance.Database.LockReleaseAsync(redisKey, redisKey);
            }

        }
        /// <summary>
        /// 参与话题奖励
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public static async Task RewardBonusByJoinTopic(CommunityContent content)
        {
            if (content.AuditStatus != AuditStatus.AuditYes)
            {
                return;
            }
            var config = await communityConfigRepository.GetAsync(x => x.MallID == content.MallID);
            #region 参与官方话题
            if (content.TopicID > 0 && config != null && config.RewardRule != null && config.RewardRule.IsRewardByJoinTopic && config.RewardRule.RewardByJoinTopic != null && config.RewardRule.RewardByJoinTopic.RewardBonus > 0)
            {
                var startTime = DateTime.Now.Date;
                var endTime = startTime.AddDays(1);
                var rewardByJoinTopic = config.RewardRule.RewardByJoinTopic;
                if (config.RewardAllBonusLimit.HasValue && config.RewardAllBonusLimit == 0)
                {
                    var rewardBonus = await communityRewardRecordRepo.GetListAsync(x => x.RewardStatus == RewardStatus.Success
                    && x.UID == content.UID && x.RewardTime >= startTime && x.RewardTime < endTime, readPreference: ReadPreference.Primary);
                    if (rewardBonus.Sum(x => x.RewardBonus) >= config.RewardAllBonusLimit)
                    {
                        return;
                    }
                }
                if (rewardByJoinTopic.RewardLimit.HasValue && rewardByJoinTopic.RewardLimit != 0)
                {

                    var rewardCount = await communityRewardRecordRepo.CountAsync(x => x.BusinessType == RewardBusinessType.JoinTopic && x.RewardStatus == RewardStatus.Success && x.UID == content.UID && x.RewardTime >= startTime && x.RewardTime < endTime, readPreference: ReadPreference.Primary);
                    if (rewardCount >= rewardByJoinTopic.RewardLimit)
                    {
                        return;
                    }
                }
                var rewardLog = new CommunityRewardRecord
                {
                    MallID = content.MallID,
                    UID = content.UID,
                    RewardType = Enum.RewardType.Bonus,
                    BusinessID = content.ContentNo,
                    SubBusinessID = content.TopicID.ToString(),
                    BusinessType = RewardBusinessType.JoinTopic,
                    RewardBonus = rewardByJoinTopic.RewardBonus,
                    RewardTime = DateTime.Now,
                    RewardStatus = RewardStatus.NotReward,
                };
                await RewardBonus(rewardLog);
            }
            #endregion
        }

        /// <summary>
        /// 评论
        /// </summary>
        /// <returns></returns>
        public static async Task RewardBonusByComment(CommunityContentComment record)
        {
            if (record.AuditStatus != AuditStatus.AuditYes)
            {
                return;
            }
            var startTime = DateTime.Now.Date;
            var endTime = startTime.AddDays(1);
            var config = await communityConfigRepository.GetAsync(x => x.MallID == record.MallID);
            #region 评论人奖励
            if (config != null && config.RewardRule != null && config.RewardRule.IsRewardByComment && config.RewardRule.RewardByComment != null && config.RewardRule.RewardByComment.RewardBonus > 0)
            {
                #region 全局积分上线
                if (config.RewardAllBonusLimit.HasValue && config.RewardAllBonusLimit != 0)
                {
                    var rewardBonus = await communityRewardRecordRepo.GetListAsync(x => x.RewardStatus == RewardStatus.Success
                    && x.UID == record.UID && x.RewardTime >= startTime && x.RewardTime < endTime, readPreference: ReadPreference.Primary);
                    if (rewardBonus.Sum(x => x.RewardBonus) >= config.RewardAllBonusLimit)
                    {
                        return;
                    }
                }
                #endregion
                #region 判断上限
                var rewardByComment = config.RewardRule.RewardByComment;
                if (rewardByComment.RewardLimit.HasValue && rewardByComment.RewardLimit != 0)
                {
                    var rewardCount = await communityRewardRecordRepo.CountAsync(x => x.BusinessType == RewardBusinessType.Comment && x.RewardStatus == RewardStatus.Success && x.UID == record.UID && x.RewardTime >= startTime && x.RewardTime < endTime, readPreference: ReadPreference.Primary);
                    if (rewardCount >= rewardByComment.RewardLimit)
                    {
                        return;
                    }
                }
                #endregion
                var rewardLog = new CommunityRewardRecord
                {
                    MallID = record.MallID,
                    UID = record.UID,
                    RewardType = Enum.RewardType.Bonus,
                    BusinessID = record.CommunityContentID.ToString(),
                    SubBusinessID = record.ID.ToString(),
                    BusinessType = RewardBusinessType.Comment,
                    RewardBonus = rewardByComment.RewardBonus,
                    RewardTime = DateTime.Now,
                    RewardStatus = RewardStatus.NotReward,
                };
                await RewardBonus(rewardLog);
            }
            #endregion
        }
        /// <summary>
        /// 被评论奖励
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public static async Task RewardBonusByCommented(CommunityContentComment record)
        {
            if (record.AuditStatus != AuditStatus.AuditYes)
            {
                return;
            }
            var startTime = DateTime.Now.Date;
            var endTime = startTime.AddDays(1);
            var config = await communityConfigRepository.GetAsync(x => x.MallID == record.MallID);
            #region 被评论奖励
            if (config != null && config.RewardRule != null && config.RewardRule.IsRewardByCommented && config.RewardRule.RewardByCommented != null && config.RewardRule.RewardByCommented.RewardBonus > 0)
            {
                var rewardByCommented = config.RewardRule.RewardByCommented;
                var content = await communityContentRepository.GetAsync(x => x.ID == record.CommunityContentID);
                if (!content.FirstLaunchTime.HasValue || content.FirstLaunchTime == null)
                {
                    return;
                }
                //if (rewardByCommented.TimeLimit.HasValue && rewardByCommented.TimeLimit != 0 && content.FirstLaunchTime.Value.AddSeconds(Double.Parse(rewardByCommented.TimeLimit.Value.ToString())) < DateTime.Now)
                //{
                //    return;
                //}
                if (config.RewardAllBonusLimit.HasValue && config.RewardAllBonusLimit != 0)
                {
                    var rewardBonus = await communityRewardRecordRepo.GetListAsync(x => x.RewardStatus == RewardStatus.Success
                    && x.UID == content.UID && x.RewardTime >= startTime && x.RewardTime < endTime, readPreference: ReadPreference.Primary);
                    if (rewardBonus.Sum(x => x.RewardBonus) >= config.RewardAllBonusLimit)
                    {
                        return;
                    }
                }
                var rewardRecord = await communityRewardRecordRepo.GetListAsync(filter:
                    Builders<CommunityRewardRecord>.Filter.Where(x => x.BusinessType == RewardBusinessType.Commented
                    && x.RewardStatus == RewardStatus.Success && x.BusinessID == content.ID.ToString()
                    && x.RewardTime >= startTime && x.RewardTime < endTime), projection: Builders<CommunityRewardRecord>.Projection.Include(x => x.SubBusinessID), readPreference: ReadPreference.Primary);
                if (rewardByCommented.RewardLimit.HasValue && rewardByCommented.RewardLimit != 0)
                {
                    if ((rewardRecord?.Count ?? 0) >= rewardByCommented.RewardLimit)
                    {
                        return;
                    }
                }
                var rewarduIds = "";
                foreach (var item in rewardRecord ?? new List<CommunityRewardRecord>())
                {
                    rewarduIds = rewarduIds + "," + item.SubBusinessID;
                }
                var uidList = new List<long>();
                var rewarduIdList = string.IsNullOrEmpty(rewarduIds) ? new List<long>() : rewarduIds.Split(',').ToList().Select(x => long.Parse(x)).ToList();
                if (rewardByCommented.TimeLimit.HasValue && rewardByCommented.TimeLimit != 0)
                {
                    var recordEndTime = content.FirstLaunchTime.Value.AddSeconds(Double.Parse(rewardByCommented.TimeLimit.Value.ToString()));
                    uidList = (await communityContentCommentRespository.GetListAsync(x =>
           x.CommunityContentID == content.ID
                && !rewarduIdList.Contains(x.UID) && x.AuditStatus == AuditStatus.AuditYes
                && x.CreateTime < recordEndTime)).Select(x => x.UID).ToList();
                }
                else
                {
                    uidList = (await communityContentCommentRespository.GetListAsync(x =>
                x.CommunityContentID == content.ID && x.AuditStatus == AuditStatus.AuditYes && !rewarduIdList.Contains(x.UID)
                     )).Select(x => x.UID).ToList();
                }
                var groupList = new List<List<long>>();
                var groupItemList = new List<long>();
                foreach (var item in uidList ?? new List<long>())
                {
                    groupItemList.Add(item);
                    if (groupItemList.Count == rewardByCommented.CumulativeNumber)
                    {
                        groupList.Add(groupItemList);
                        groupItemList = new List<long>();
                    }
                }
                foreach (var item in groupList)
                {

                    var rewardLog = new CommunityRewardRecord
                    {
                        MallID = content.MallID,
                        UID = content.UID,
                        RewardType = Enum.RewardType.Bonus,
                        BusinessID = record.CommunityContentID.ToString(),
                        SubBusinessID = String.Join(",", item),
                        BusinessType = RewardBusinessType.Commented,
                        RewardBonus = rewardByCommented.RewardBonus,
                        RewardTime = DateTime.Now,
                        RewardStatus = RewardStatus.NotReward,
                    };
                    await RewardBonus(rewardLog);
                }
            }
            #endregion
        }
        /// <summary>
        /// 发送积分
        /// </summary>
        /// <returns></returns>
        public static async Task RewardBonus(CommunityRewardRecord record)
        {
            var recordNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("CommunityRewardRecord", "ContentNo", record.MallID);
            record.RecordNo = recordNo;
            try
            {
                var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest
                {
                    Bonus = record.RewardBonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    Reason = await GetRewardBonusReason(record.BusinessType, record.MallID),
                    BonusTime = DateTime.Now,
                    CreatorID = record.UID,
                    MallID = record.MallID,
                    UserID = record.UID,
                    RefID = $"DZCommunity_{recordNo}"
                });
                if (modifyRes.Code == 1)
                {
                    record.RewardStatus = RewardStatus.Success;
                }
                else
                {
                    record.Remarks = "发送积分失败：" + modifyRes.Message;
                    record.RewardStatus = RewardStatus.Fail;
                }
                await communityRewardRecordRepo.InsertAsync(record);
            }
            catch (Exception ex)
            {

                record.Remarks = "发送积分异常：" + ex.Message;
                record.RewardStatus = RewardStatus.Fail;
                await communityRewardRecordRepo.InsertAsync(record);
            }
        }
        /// <summary>
        /// 获取添加积分备注
        /// </summary>
        /// <param name="BusinessType"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>

        public static async Task<string> GetRewardBonusReason(RewardBusinessType BusinessType, long mallId)
        {

            var extConfig = await communityExtentionConfigRepository.GetAsync(x => x.MallID == mallId);
            var reason = "Aha!一刻 积分奖励";
            if (extConfig != null && !string.IsNullOrEmpty(extConfig.RewardRemarks))
            {
                try
                {
                    reason = extConfig.RewardRemarks.GetJsonString($"RewardRemarksBy{BusinessType.ToString()}");
                }
                catch
                {
                }
            }
            return string.IsNullOrEmpty(reason) ? "Aha!一刻 积分奖励" : reason;
        }
        /// <summary>
        ///奖励游戏
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public static async Task RewardGames(CommunityRewardRecord record)
        {
            try
            {
                if (record.RewardedGame.TypeId == 0)
                {
                    var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam()
                    {
                        BiID = record.RewardedGame.ID,
                        ChanceType = Lottery.Enum.ChanceType.Largess,
                        Count = record.RewardedGame.Count,
                        MallID = record.MallID,
                        UserID = record.UID,
                    });
                    if (lotteryRes.Code == Lottery.Enum.Code.Success)
                    {
                        record.RewardStatus = RewardStatus.Success;
                    }
                    else
                    {
                        record.RewardStatus = RewardStatus.Fail;
                        record.Remarks = $"失败：{lotteryRes.Message}:{Newtonsoft.Json.JsonConvert.SerializeObject(lotteryRes)}";
                    }
                }
                else
                {
                    var lotteryRes = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.SendUserChance(new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.UserAddChanceParam()
                    {
                        SendUserChances = new List<Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChance>()
                     {
                         new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChance()
                         {
                              SendUserChanceItems=new List<Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChanceItem>(){
                                  new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChanceItem(){
                                       Count=record.RewardedGame.Count,
                                        LotteryID=record.RewardedGame.ID,
                                         LotteryType=record.RewardedGame.TypeId
                                      }
                                  },
                               UserID=record.UID
                         }
                     },
                        ChannelBusinessID = "Community_" + record.BusinessID.ToString() + '-' + record.BusinessType.GetValue() + "-" + record.RewardedGame.ID,
                        ChannelBusinessName = await GetRewardBonusReason(record.BusinessType, record.MallID),
                        ChannelNo = 27,
                        MallID = record.MallID,
                        TracID = "Community_" + record.BusinessID.ToString() + '-' + record.BusinessType.GetValue() + "-" + record.RewardedGame.ID
                    });
                    if (lotteryRes.Code == 1)
                    {
                        record.RewardStatus = RewardStatus.Success;
                    }
                    else
                    {
                        record.RewardStatus = RewardStatus.Fail;
                        record.Remarks = $"失败：{lotteryRes.Message}:{Newtonsoft.Json.JsonConvert.SerializeObject(lotteryRes)}";
                    }
                }
            }
            catch (Exception ex)
            {
                record.RewardStatus = RewardStatus.Fail;
                record.Remarks = $"失败：{ex.Message}";
            }
            finally
            {
                await communityRewardRecordRepo.InsertAsync(record);
            }
        }

        /// <summary>
        /// 奖励券
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public static async Task RewardCoupon(CommunityRewardRecord record)
        {
            try
            {
                var userCouponList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                for (int i = 0; i < record.RewardedCoupon.Count; i++)
                {
                    userCouponList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                    {
                        PICMID = record.RewardedCoupon.PutID,
                        UserID = record.UID,
                        TraceID = "Community_" + record.BusinessID.ToString() + '-' + record.BusinessType.GetValue() + "-" + record.RewardedCoupon.RuleID + "-" + i,
                        BussinessID = "Community_" + record.BusinessID.ToString() + '-' + record.BusinessType.GetValue() + "-" + record.RewardedCoupon.RuleID + "-" + i
                    });
                }
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                {
                    MallID = record.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.CommunityCircle,
                    IsAllSuccess = true,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                    UserList = userCouponList
                });
                if (sendRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    record.RewardStatus = RewardStatus.Success;
                    record.RewardedCoupon.CouponList = sendRes.Data.Select(e => new Mc.Custom.Entity.Community.Coupon
                    {
                        ID = e.CVIID,
                        VCode = e.VCode,
                        EnableTime = e.EnableTime,
                        ExpiredTime = e.OverdueTime
                    }).ToList();
                    //// 减库存
                    //await invitingActivityRepo.FindOneAndUpdateAsync(e => e.ID == activity.ID, Builders<InvitingActivity>.Update.Inc(e => e.InviteRewardRuleList[inviteRuleIndex].CouponRuleList[ruleIndex].RemainCount, -couponRule.RewardCount));
                }
                else
                {
                    record.RewardStatus = RewardStatus.Fail;
                    record.Remarks = $"失败：{sendRes.Message}:{Newtonsoft.Json.JsonConvert.SerializeObject(sendRes)}";
                }
            }
            catch (Exception ex)
            {
                record.RewardStatus = RewardStatus.Fail;
                record.Remarks = $"失败：{ex.Message}";
            }
            finally
            {
                await communityRewardRecordRepo.InsertAsync(record);
            }
        }
        #endregion

        #region
        /// <summary>
        /// 根据内容id查询有多少条未审核的评论
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="communityContentIDs"></param>
        /// <returns></returns>
        public async Task<List<CommentCountModel>> GetCommentCountByContentIDs(long mallID, List<long> communityContentIDs)
        {
            return await  communityContentCommentRespository.GetCommentCountByContentIDs(mallID, communityContentIDs);
        }
        #endregion
    }
}

