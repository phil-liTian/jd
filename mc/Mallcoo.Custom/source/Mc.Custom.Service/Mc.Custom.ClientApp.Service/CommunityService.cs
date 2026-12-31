using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.Community;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Community;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum;
using Mc.Custom.Enum.Community;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 社群营销
    /// </summary>
    public class CommunityService
    {
        #region 仓储
        /// <summary>
        /// 圈子
        /// </summary>
        private static CircleRepo circleRepo => RepositoryContainer.Resolve<CircleRepo>();
        /// <summary>
        /// 内容
        /// </summary>
        private static CommunityContentRepo communityContentRepo => RepositoryContainer.Resolve<CommunityContentRepo>();
        /// <summary>
        /// 圈子加入
        /// </summary>
        private static CircleJoinRecordRepo circleJoinRecordRepo => RepositoryContainer.Resolve<CircleJoinRecordRepo>();
        /// <summary>
        /// 话题
        /// </summary>
        private static TopicRepo topicRepo => RepositoryContainer.Resolve<TopicRepo>();
        /// <summary>
        /// 内容
        /// </summary>
        private static CommunityConfigRepo communityConfigRepo => RepositoryContainer.Resolve<CommunityConfigRepo>();
        /// <summary>
        /// 领取圈子券的仓储
        /// </summary>
        private static CollectCircleCouponRecordRepo collectCircleCouponRecordRepo =>
            RepositoryContainer.Resolve<CollectCircleCouponRecordRepo>();
        /// <summary>
        /// 内容点赞关系
        /// </summary>
        public static CommunityLikeRecordRepo communityLikeRecordRepo => RepositoryContainer.Resolve<CommunityLikeRecordRepo>();
        /// <summary>
        /// 内容评论
        /// </summary>
        public static CommunityContentCommentRepo communityContentCommentRepo => RepositoryContainer.Resolve<CommunityContentCommentRepo>();
        /// <summary>
        /// 获取自增的值
        /// </summary>
        public static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();
        /// <summary>
        ///奖励记录
        /// </summary>
        public static CommunityRewardRecordRepo communityRewardRecordRepo => RepositoryContainer.Resolve<CommunityRewardRecordRepo>();
        /// <summary>
        /// 贴纸设置
        /// </summary>
        public static MLong_CustomRepostory<CommunityWatermark> communityWatermarkRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<CommunityWatermark>>();

        /// <summary>
        /// 主理人设置
        /// </summary>
        public static MLong_CustomRepostory<CommunityOwner> communityOwnerRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<CommunityOwner>>();

        /// <summary>
        /// 社群用户
        /// </summary>
        public static MLong_CustomRepostory<CommunityUser> communityUserRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<CommunityUser>>();


        /// <summary>
        /// 研发配置
        /// </summary>
        public static MLong_CustomRepostory<CommunityExtentionConfig> communityExtentionConfigRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<CommunityExtentionConfig>>();
        private static readonly string LockStockRedisKey = "Community:CollectCoupon_{0}_{1}";
        #endregion
        /// <summary>
        /// 获取广场配置
        /// </summary>
        /// <returns></returns>
        public static async Task<CommunityConfigResponse> GetCommunityConfig(CommunityConfigRequest request)
        {
            var extConfig = await communityExtentionConfigRepo.GetAsync(x => x.MallID == request.MallID);
            var resultData = new CommunityConfigModel();
            var config = await communityConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (config == null)
            {
                config = new Entity.Community.CommunityConfig();
                config.IsShowPublishBtn = false;
            }
            resultData.BannerList = Mc.Util.ModelConverter.ConvertObject<List<Banner>, List<BannerModel>>(config.BannerList);
            resultData.PublishBtnPhoto = config.PublishBtnPhoto;
            resultData.IsShowPublishBtn = config.IsShowPublishBtn;
            if (config.TopicIDList != null)
            {
                var now = DateTime.Now;
                var topic = await topicRepo.GetListAsync(x => x.MallID == request.MallID && config.TopicIDList.Contains(x.ID) && x.IsDel == false && x.StartTime <= now && x.EndTime > now && x.Status == OnLineStatus.OnLine);
                resultData.TopicList = topic.Select(item => new TopicItem()
                {
                    ID = item.ID,
                    Name = item.Name
                }).ToList();
                resultData.TopicList.Sort((a, b) => config.TopicIDList.IndexOf(a.ID) - config.TopicIDList.IndexOf(b.ID));
            }
            resultData.IsShowHotTopic = config.IsShowHotTopic;
            resultData.HotTopic = Mc.Util.ModelConverter.ConvertObject<HotTopic, HotTopicModel>(config.HotTopic);
            resultData.ShareContent = Mc.Util.ModelConverter.ConvertObject<ShareContent, ShareContentModel>(config.ShareContent);
            resultData.IsNeedAuditComment = config.IsNeedAuditComment;
            resultData.IsNeedAuditContent = config.IsNeedAuditContent;
            resultData.Introduction = config.Introduction;
            if (extConfig!=null) 
            {
                resultData.IsShowUserLike = extConfig.IsShowUserLike;
            }
            return new CommunityConfigResponse()
            {
                Code = 1,
                Data = resultData,
            };
        }
        /// <summary>
        /// 获取我的圈子
        /// </summary>
        /// <returns></returns>
        public static async Task<RecommendCircleResponse> GetRecommendCircle(RecommendCircleRequest request)
        {
            var circles = new List<Circle>();
            var resultData = new List<RecommendCircleModel>();
            if (request.UID == 0)//未登录
            {
                circles = await circleRepo.GetListAsync(filter: CircleRepo.Filter.Where(x => x.MallID == request.MallID && x.IsDel == false && x.Status != OnLineStatus.OffLine), projection: CircleRepo.Projection.Include(x => x.ID).Include(x => x.JoinCount).Include(x => x.BaseJoinCount).Include(x => x.Name).Include(x => x.SmallImage), sort: CircleRepo.Sort.Descending(x => x.Rank), limit: 6, skip: 0);
                resultData.AddRange(circles.Select(item => new RecommendCircleModel()
                {
                    ID = item.ID,
                    Name = item.Name,
                    JoinCount = item.JoinCount + item.BaseJoinCount,
                    IsJoin = false,
                    SmallImage = item.SmallImage
                }).ToList());
            }
            else//已经 登录
            {

                var joinRecord = await circleJoinRecordRepo.GetListAsync(filter: CircleJoinRecordRepo.Filter.Where(x => x.UID == request.UID && x.MallID == request.MallID), projection: CircleJoinRecordRepo.Projection.Include(x => x.CircleID));
                var isList = joinRecord.Select(x => x.CircleID).ToList();
                if (joinRecord != null && joinRecord.Count >= 0)
                {
                    circles = await circleRepo.GetListAsync(filter: CircleRepo.Filter.Where(x => x.MallID == request.MallID && x.IsDel == false && isList.Contains(x.ID) && x.Status != OnLineStatus.OffLine), projection: CircleRepo.Projection.Include(x => x.ID).Include(x => x.JoinCount).Include(x => x.BaseJoinCount).Include(x => x.Name).Include(x => x.SmallImage), sort: CircleRepo.Sort.Descending(x => x.Rank), limit: 6, skip: 0);
                    resultData.AddRange(circles.Select(item => new RecommendCircleModel()
                    {
                        ID = item.ID,
                        Name = item.Name,
                        JoinCount = item.JoinCount + item.BaseJoinCount,
                        IsJoin = true,
                        SmallImage = item.SmallImage
                    }).ToList());
                }
                if (resultData.Count <= 0)
                {
                    circles = await circleRepo.GetListAsync(filter: CircleRepo.Filter.Where(x => x.MallID == request.MallID && x.IsDel == false && x.Status != OnLineStatus.OffLine), projection: CircleRepo.Projection.Include(x => x.ID).Include(x => x.JoinCount).Include(x => x.BaseJoinCount).Include(x => x.Name).Include(x => x.SmallImage), sort: CircleRepo.Sort.Descending(x => x.Rank), limit: 6, skip: 0);
                    resultData.AddRange(circles.Select(item => new RecommendCircleModel()
                    {
                        ID = item.ID,
                        Name = item.Name,
                        JoinCount = item.JoinCount + item.BaseJoinCount,
                        IsJoin = false,
                        SmallImage = item.SmallImage
                    }).ToList());
                }
                else if (resultData.Count > 0 && resultData.Count < 6)
                {
                    circles = await circleRepo.GetListAsync(filter: CircleRepo.Filter.Where(x => x.MallID == request.MallID && x.IsDel == false && !isList.Contains(x.ID) && x.Status != OnLineStatus.OffLine), projection: CircleRepo.Projection.Include(x => x.ID).Include(x => x.JoinCount).Include(x => x.BaseJoinCount).Include(x => x.Name).Include(x => x.SmallImage), sort: CircleRepo.Sort.Descending(x => x.Rank), limit: 6 - resultData.Count, skip: 0);
                    resultData.AddRange(circles.Select(item => new RecommendCircleModel()
                    {
                        ID = item.ID,
                        Name = item.Name,
                        JoinCount = item.JoinCount + item.BaseJoinCount,
                        IsJoin = false,
                        SmallImage = item.SmallImage
                    }).ToList());
                }

            }
            return new RecommendCircleResponse()
            {
                Code = 1,
                Data = resultData
            };

        }
        /// <summary>
        /// 获取圈子详情页的券
        /// </summary>
        public static async Task<CircleCouponListResponse> GetCircleCoupon(CircleRequest request)
        {
            //获取圈子
            var circle = await circleRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.ID && x.IsDel == false && x.Status != OnLineStatus.OffLine);
            if (circle == null)
            {
                return new CircleCouponListResponse()
                {
                    Code = 0,
                    Message = "圈子不存在"
                };
            }
            var result = new List<CircleCouponModel>();
            //获取
            var puts = await collectCircleCouponRecordRepo.GetCouponPutIdByCircleAndUID(request.ID, request.UID);
            if (circle.CouponList != null)
            {
                var couponList = circle.CouponList;
                for (int i = 0; i < couponList.Count; i++)
                {
                    var item = couponList[i];
                    result.Add(new CircleCouponModel()
                    {
                        Photo = item.Photo,
                        PutID = item.PutID,
                        Name = item.Name,
                        IsCollect = puts == null ? false : puts.Exists(x => x.PutID == item.PutID),
                        ValidityPeriod = item.ValidityPeriod,
                        CVIID = puts.Find(x => x.PutID == item.PutID)?.CVIID ?? 0,
                        Rank = item.Rank,
                        RemainCount = item.RemainCount
                    });
                }
            }
            var collectResult = result.Where(x => x.IsCollect == false).ToList();//没有领取的
            var RemainResult = collectResult.Where(x => x.RemainCount > 0).OrderByDescending(x => x.Rank).ToList();//没有领取有剩余的
            var NotRemainResult = collectResult.Where(x => x.RemainCount <= 0).OrderByDescending(x => x.Rank).ToList();//没有领取没有剩余的
            result = result.Where(x => x.IsCollect == true).OrderByDescending(x => x.Rank).ToList();//领取过的
            if (RemainResult.Count < 3)//没有领取且有剩余大于等于3则直接显示
            {
                result = result.Take(3 - RemainResult.Count).ToList();//取立即使用的补全三条
                RemainResult.AddRange(result);
            }
            if (RemainResult.Count < 3)
            {
                NotRemainResult = NotRemainResult.Take(3 - RemainResult.Count).ToList();//取立即使用的补全三条
                RemainResult.AddRange(NotRemainResult);
            }
            return new CircleCouponListResponse()
            {
                Data = RemainResult.Take(3).ToList()//按照权重排序取三条
            };
        }
        /// <summary>
        /// 分页获取圈子列表
        /// </summary>
        /// <typeparam name=""></typeparam>
        /// <returns></returns>
        public static async Task<CircleListResponse> GetCircleList(CircleListRequest request)
        {
            var circles = await circleRepo.GetCircleList(request.MallID, request.PageIndex, request.PageSize);
            var circleIds = circles.Select(x => x.ID).ToList();
            List<long> circleIdsByUid = null;
            if (request.UID > 0)
            {
                circleIdsByUid = await circleJoinRecordRepo.GetJoinIdByUID(request.UID, request.MallID, circleIds);
            }
            var userAvatars = await circleJoinRecordRepo.GetJoinUserAvatarByCircleIds(request.MallID, circleIds);
            var result = new List<CircleListModel>();
            #region 方法一  备用
            result = circles.Select(item => new CircleListModel()
            {
                ID = item.ID,
                Name = item.Name,
                JoinCount = item.JoinCount + item.BaseJoinCount,
                Desc = item.Desc,
                BackGroundImage = item.ListImage,
                IsJoin = circleIdsByUid == null ? false : circleIdsByUid.Contains(item.ID),
                UserAvatars = userAvatars.Find(x => x.CircleID == item.ID)?.UserAvatars?.Take(3)?.ToList() ?? new List<string>(),
                EnglishName = item.EnglishName,
                HomePageRecommend = item.HomePageRecommend
            }).ToList();
            #endregion 
            return new CircleListResponse() { Data = result };
        }
        /// <summary>
        /// 加入圈子
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> JoinCircle(JoinCircleRequest request)
        {
            var circle = await circleRepo.GetAsync(x => x.ID == request.CircleID && x.IsDel == false && x.Status != OnLineStatus.OffLine);
            if (circle == null)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "圈子不存在"
                };
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = request.MallID, UID = request.UID });
            if (userRes.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = userRes.Code,
                    Message = userRes.Message
                };
            }
            // 查询会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }
            if (await circleJoinRecordRepo.ExistsAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.CircleID == request.CircleID))
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = $"不能重复加入圈子【{circle.Name}】"
                };
            }
            //插入记录表的数据
            var record = new CircleJoinRecord()
            {
                MallID = request.MallID,
                UID = request.UID,
                UserAvatar = userRes.Data.Avatar,
                NickName = userRes.Data.NickName,
                Mobile = userRes.Data.Mobile,
                CardNo = cardRes.Data.CardNo,
                CircleID = circle.ID,
                CircleName = circle.Name,
                JoinTime = DateTime.Now
            };
            await circleJoinRecordRepo.InsertAsync(record);
            //更新圈子 表的数据
            await circleRepo.FindOneAndUpdateAsync(CircleRepo.Filter.Where(x => x.ID == circle.ID), CircleRepo.Update.Inc(x => x.JoinCount, 1));
            var __ = Task.Run(async () =>
            {
                await RewardBonusByJoinCircle(record);
            });
            AddUser(new CommunityUser()
            {
                UID = request.UID,
                MallID = request.MallID,
                JoinCircles = new List<JoinProject>() {
                new JoinProject(){
                      ID = circle.ID,
                Name = circle.Name,
                }
                }
            });
            return new ResponseModel();
        }        /// <summary>
                 /// 领取圈子券
                 /// </summary>
        public static async Task<CollectCircleCouponResponse<long>> CollectCircleCoupon(CollectCircleCouponRequest request)
        {
            //判断用户
            var checkRes = await CheckCommunityUser(new BaseMallIdUIDRequest() { Mallid = request.MallID, UID = request.UID });
            if (checkRes.Code != 1)
            {
                return new CollectCircleCouponResponse<long>()
                {
                    Code = checkRes.Code,
                    Message = checkRes.Message
                };
            }
            string redisKey = string.Format(LockStockRedisKey, request.MallID, request.PutID);
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, request.PutID, TimeSpan.FromSeconds(5));
            var startTime = DateTime.Now;
            while (!isLock)//未获取锁
            {
                isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, request.PutID, TimeSpan.FromSeconds(5));
                if (!isLock && DateTime.Now.Subtract(startTime).TotalSeconds > 3)
                    return new CollectCircleCouponResponse<long>
                    {
                        Code = -1,
                        Message = "请求失败,请重试",
                    };
            }
            try
            {

                var circle = await circleRepo.GetAsync(x => x.ID == request.CircleID && x.IsDel == false && x.Status != OnLineStatus.OffLine);
                if (circle == null)
                {
                    return new CollectCircleCouponResponse<long>
                    {
                        Code = -1,
                        Message = "圈子不存在"
                    };
                }
                if (circle.CouponList == null)
                {
                    return new CollectCircleCouponResponse<long>
                    {
                        Code = -1,
                        Message = "没有可领取的券"
                    };
                }
                var coupon = circle.CouponList.Find(x => x.PutID == request.PutID);
                var index = circle.CouponList.IndexOf(coupon);
                if (coupon == null)
                {
                    return new CollectCircleCouponResponse<long>
                    {
                        Code = -1,
                        Message = "没有可领取的券"
                    };
                }
                if (coupon.RemainCount <= 0)
                {
                    return new CollectCircleCouponResponse<long>
                    {
                        Code = 0,
                        Message = "券库存不足",
                        RemainCount = coupon.RemainCount
                    };
                }
                #region 判断是否加入圈子 没有则加入圈子
                if (!await circleJoinRecordRepo.ExistsAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.CircleID == request.CircleID))
                {
                    var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = request.MallID, UID = request.UID });
                    if (userRes.Code != 1)
                    {
                        return new CollectCircleCouponResponse<long>
                        {
                            Code = -1,
                            Message = userRes.Message
                        };
                    }
                    //插入记录表的数据
                    await circleJoinRecordRepo.InsertAsync(new CircleJoinRecord()
                    {
                        MallID = request.MallID,
                        UID = request.UID,
                        UserAvatar = userRes.Data.Avatar,
                        NickName = userRes.Data.NickName,
                        CircleID = circle.ID,
                        CircleName = circle.Name,
                        JoinTime = DateTime.Now
                    });
                    //更新圈子 表的数据
                    await circleRepo.FindOneAndUpdateAsync(CircleRepo.Filter.Where(x => x.ID == circle.ID), CircleRepo.Update.Inc(x => x.JoinCount, 1));
                }
                #endregion
                #region 判断券是否已经领取过了
                if (await collectCircleCouponRecordRepo.ExistsAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.CircleID == request.CircleID && x.PutID == request.PutID))
                {
                    return new CollectCircleCouponResponse<long>()
                    {
                        Code = 0,
                        Message = "不能重复领取",
                        RemainCount = coupon.RemainCount
                    };
                }
                #endregion
                var TraceID = Guid.NewGuid().ToString("N");
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                {
                    MallID = request.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.CommunityCircle,
                    IsAllSuccess = true,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                    UserList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>()
                {
                    new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo(){
                         TraceID = TraceID,
                         PICMID=coupon.PutID,
                         UserID=request.UID,
                    }
                }
                });
                if (sendRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    await collectCircleCouponRecordRepo.InsertAsync(new CollectCircleCouponRecord()
                    {
                        MallID = request.MallID,
                        UID = request.UID,
                        CircleID = circle.ID,
                        PutID = coupon.PutID,
                        VCode = sendRes.Data.FirstOrDefault().VCode,
                        TraceID = TraceID,
                        CollectTime = DateTime.Now,
                        CVIID = sendRes.Data.FirstOrDefault().CVIID
                    });
                    // 减库存
                    var circleResult = await circleRepo.FindOneAndUpdateAsync(e => e.ID == circle.ID, Builders<Circle>.Update.Inc(e => e.CouponList[index].RemainCount, -1));
                    //添加用户
                    AddUser(new CommunityUser()
                    {
                        UID = request.UID,
                        MallID = request.MallID
                    });
                    return new CollectCircleCouponResponse<long>()
                    {

                        Data = sendRes.Data.FirstOrDefault().CVIID,
                        RemainCount = coupon.RemainCount - 1
                    };

                }
                else
                {
                    return new CollectCircleCouponResponse<long>()
                    {
                        Code = sendRes.Code.GetValue(),
                        Message = sendRes.Message,
                        RemainCount = coupon.RemainCount
                    };
                }
            }
            finally
            {
                await RedisServiceClient.CacheInstance.Database.LockReleaseAsync(redisKey, request.PutID);
            }
        }
        /// <summary>
        /// 获取圈子选择列表
        /// </summary>
        /// <returns></returns>
        public static async Task<SelectCircleResponse> GetSelectCircleList(SelectCircleRequest request)
        {
            var result = new List<SelectCircleListModel>();
            var circleIdsByUid = new List<long>();
            if (request.UID > 0)
            {
                if (request.PageIndex == 1)
                {
                    await RedisServiceClient.CacheInstance.RemoveAsync($"Community:SelectCircle_{request.MallID}_{request.UID}");
                }
                circleIdsByUid = await GetRedisCircleByUid(request.UID, request.MallID);
            }
            if (request.PageIndex == 1 && circleIdsByUid.Count > 0)
            { //第一页
                var taskRes = await Task.WhenAll(
                  circleRepo.GetSelectCircleListByCircleIds(request.MallID, circleIdsByUid),
                  circleRepo.GetSelectCircleList(request.MallID, request.PageIndex, request.PageSize, circleIdsByUid)
               );
                for (int i = 0; i < taskRes.Count(); i++)
                {
                    var circles = taskRes[i];
                    var userAvatars = await circleJoinRecordRepo.GetJoinUserAvatarByCircleIds(request.MallID, circles.Select(x => x.ID).ToList());
                    result.AddRange(circles.Select(item => new SelectCircleListModel()
                    {
                        ID = item.ID,
                        Name = item.Name,
                        JoinCount = item.JoinCount + item.BaseJoinCount,
                        BackGroundImage = item.ListImage,
                        ContentCount = item.ContentCount,
                        IsJoin = i == 0 ? true : false,
                        UserAvatars = userAvatars.Find(x => x.CircleID == item.ID)?.UserAvatars?.Take(3)?.ToList() ?? new List<string>(),
                        Label = item.Label
                    }).ToList());
                }
            }
            else
            {
                var circles = await circleRepo.GetSelectCircleList(request.MallID, request.PageIndex, request.PageSize, circleIdsByUid);
                var userAvatars = await circleJoinRecordRepo.GetJoinUserAvatarByCircleIds(request.MallID, circles.Select(x => x.ID).ToList());
                result.AddRange(circles.Select(item => new SelectCircleListModel()
                {
                    ID = item.ID,
                    Name = item.Name,
                    JoinCount = item.JoinCount + item.BaseJoinCount,
                    BackGroundImage = item.ListImage,
                    ContentCount = item.ContentCount,
                    IsJoin = false,
                    UserAvatars = userAvatars.Find(x => x.CircleID == item.ID)?.UserAvatars?.Take(3)?.ToList() ?? new List<string>(),
                    Label = item.Label
                }).ToList());
            }
            return new SelectCircleResponse() { Data = result };
        }
        /// <summary>
        /// 获取加入圈子
        /// </summary>
        /// <returns></returns>
        public static async Task<List<long>> GetRedisCircleByUid(long UID, long MallID)
        {
            string redisKey = $"Community:SelectCircle_{MallID}_{UID}";
            var circleIdsByUid = new List<long>();
            if (!await RedisServiceClient.CacheInstance.ExistsAsync(redisKey))
            {
                circleIdsByUid = await circleJoinRecordRepo.GetJoinIdByUID(UID, MallID);
                await RedisServiceClient.CacheInstance.SetAsync(redisKey, circleIdsByUid, TimeSpan.FromMinutes(5));
            }
            if (circleIdsByUid.Count <= 0)
            {
                circleIdsByUid = await RedisServiceClient.CacheInstance.GetAsync<List<long>>(redisKey);
            }
            return circleIdsByUid;
        }
        /// <summary>
        /// 获取圈子详情
        /// </summary>
        /// <returns></returns>
        public static async Task<CircleResponse> GetCircle(CircleRequest request)
        {
            //获取圈子
            var circle = await circleRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.ID && x.IsDel == false && x.Status != OnLineStatus.OffLine);
            if (circle == null)
            {
                return new CircleResponse()
                {
                    Code = 0,
                    Message = "圈子不存在"
                };
            }
            //获取
            var puts = await collectCircleCouponRecordRepo.GetCouponPutIdByCircleAndUID(request.ID, request.UID);
            var result = new CircleModel()
            {
                ID = circle.ID,
                Name = circle.Name,
                JoinCount = circle.JoinCount + circle.BaseJoinCount,
                IsJoin = await circleJoinRecordRepo.ExistsAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.CircleID == circle.ID),
                Desc = circle.Desc,
                BackGroundImage = circle.BackGroundImage,
                UserAvatars = await circleJoinRecordRepo.GetJoinUserAvatarByCircleId(request.MallID, circle.ID),
                // CouponList = new List<CircleCouponModel>(),
                BannerList = Mc.Util.ModelConverter.ConvertObject<List<Banner>, List<BannerModel>>(circle.BannerList),
                SmallImage = circle.SmallImage,
            };
            //if (circle.CouponList != null)
            //{
            //    var couponList = circle.CouponList.OrderByDescending(x => x.RemainCount).ToList();
            //    for (int i = 0; i < 3 && i < couponList.Count; i++)
            //    {
            //        var item = couponList[i];
            //        result.CouponList.Add(new CircleCouponModel()
            //        {
            //            Photo = item.Photo,
            //            PutID = item.PutID,
            //            Name = item.Name,
            //            IsCollect = puts == null ? false : puts.Exists(x => x.PutID == item.PutID),
            //            ValidityPeriod = item.ValidityPeriod,
            //            CVIID = puts.Find(x=>x.PutID== item.PutID)?.CVIID??0,
            //        });
            //    }
            //}
            return new CircleResponse()
            {
                Data = result
            };
        }
        /// <summary>
        /// 获取话题详情
        /// </summary>
        /// <returns></returns>
        public static async Task<TopicResponse> GetTopic(TopicRequest request)
        {
            //获取圈子
            var topic = await topicRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.ID && x.IsDel == false && x.Status != OnLineStatus.OffLine);
            if (topic == null)
            {
                return new TopicResponse()
                {
                    Code = 0,
                    Message = "话题不存在"
                };
            }
            var now = DateTime.Now;
            if (topic.StartTime > now)
            {
                return new TopicResponse()
                {
                    Code = 0,
                    Message = "该话题还未开始"
                };
            }
            if (topic.EndTime < now)
            {
                return new TopicResponse()
                {
                    Code = 0,
                    Message = "该话题已经结束"
                };
            }

            var resultData = new TopicModel()
            {
                ID = topic.ID,
                Name = topic.Name,
                Desc = topic.Desc,
                SmallImage = topic.SmallImage,
                BackGroundImage = topic.BackGroundImage,
                JoinCount = topic.JoinCount + topic.BaseJoinCount,
            };
            try
            {
                resultData.UserAvatars = communityContentRepo.GetJoinUserAvatarByTopicId(request.ID);
            }
            catch (Exception)
            {
                resultData.UserAvatars = new List<string>();
            }
            return new TopicResponse() { Data = resultData };
        }
        /// <summary>
        /// 获取选择话题列表
        /// </summary>
        /// <returns></returns>
        public static async Task<SelectTopicResponse> GetSelectTopicList(SelectTopicRequest request)
        {
            var topics = await topicRepo.GetSelectTopics(request.MallID, request.PageIndex, request.PageSize);
            var resultData = topics.Select(item => new BaseTopicModel()
            {
                ID = item.ID,
                Name = item.Name,
                SmallImage = item.SmallImage
            }).ToList();
            return new SelectTopicResponse()
            {
                Data = resultData
            };
        }
        /// <summary>
        /// 获取动态列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public static async Task<CommunityContentListResponse> GetCommunityContentList(CommunityContentListRequest request, long UID)
        {
            var contents = await communityContentRepo.GetCommunityContents(request.MallID, request.PageIndex, request.PageSize, request.TopicID, request.CircleID, request.CurrentSize, request.Type, request.ShopID, request.IsRecommend,null,request.Keyword);
            #region  处理主理人
            //获取主理人uis
            var UIDs = contents.Where(x => x.Type != CommunityContentType.OA_PGC).Select(x => x.UID).Distinct().ToList();

            var contentIds = contents.Select(x => x.ID.ToString()).ToList();

            var ownerUIDs = (await communityOwnerRepo.GetListAsync(x => UIDs.Contains(x.UID) && x.MallID == request.MallID && x.Status == UserStatus.Normal && !x.IsDel)).Select(x => x.UID).ToList() ?? new List<long>();
            if (UID > 0)
            {
                contentIds = (await communityLikeRecordRepo.GetListAsync(x => contentIds.Contains(x.BusinessID) && x.UID == UID && x.MallID == request.MallID && x.BusinessType == BusinessType.CommunityContent)).Select(x => x.BusinessID).ToList() ?? new List<string>();

            }
            else
            {
                contentIds = new List<string>();
            }

            #endregion 
            var resultData = contents.Select(item => new CommunityContentListModel
            {
                ID = item.ID,
                NickName = item.Type == CommunityContentType.OA_PGC ? item.ShopName : item.NickName,
                UserAvatar = item.Type == CommunityContentType.OA_PGC ? (String.IsNullOrEmpty(item.ShopLogo) ? item.ShopPhoto : item.ShopLogo) : item.UserAvatar,
                CircleName = item.CircleName,
                TopicName = item.TopicName,
                ShopName = item.ShopName,
                OriginalPhoto = (item.Pictures != null && item.Pictures.Count > 0) ? item.Pictures[0] : item.OriginalPhoto,
                Content = item.Content,
                IsOwnerPublish = item.Type == CommunityContentType.OA_PGC ? false : ownerUIDs.Exists(x => x == item.UID),
                LikeCount = item.LikeCount + item.BaseLikeCount,
                IsLike = item.Type == CommunityContentType.OA_PGC ? false : contentIds.Exists(x => x == item.ID.ToString()),
                Title = item.Title,
                UID = item.Type == CommunityContentType.OA_PGC ? item.ShopID : item.UID,
                Type = item.Type
            }).ToList();
            return new CommunityContentListResponse()
            {
                Data = resultData
            };
        }
        /// <summary>
        /// 获取动态详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CommunityContentResponse> GetCommunityContent(CommunityContentRequest request)
        {
            var content = await communityContentRepo.GetAsync(x => x.ID == request.ID);
            if (content == null)
            {
                return new CommunityContentResponse()
                {
                    Code = 0,
                    Message = "内容不存在"
                };
            }
            if (content.UID != request.UID)
            {
                if (content.Status != CommunityContentStatus.Show)
                {
                    return new CommunityContentResponse()
                    {
                        Code = 0,
                        Message = "内容不存在"
                    };
                }
            }
            else if (content.Status == CommunityContentStatus.Draft)
            {
                return new CommunityContentResponse()
                {
                    Code = 0,
                    Message = "内容不存在"
                };
            }

            #region 处理图片
            content.OriginalPhoto = (content.Pictures != null && content.Pictures.Count > 0) ? content.Pictures[0] : content.OriginalPhoto;
            content.Pictures = (content.Pictures != null && content.Pictures.Count > 0) ? content.Pictures : !string.IsNullOrEmpty(content.OriginalPhoto) ? new List<string> { content.OriginalPhoto } : content.Pictures;
            #endregion
            var resultData = new CommunityContentModel()
            {
                ID = content.ID,
                UID = content.Type == CommunityContentType.OA_PGC ? content.ShopID : content.UID,
                NickName = content.Type == CommunityContentType.OA_PGC ? content.ShopName : content.NickName,
                UserAvatar = content.Type == CommunityContentType.OA_PGC ? (String.IsNullOrEmpty(content.ShopLogo) ? content.ShopPhoto : content.ShopLogo) : content.UserAvatar,
                CircleID = content.CircleID,
                CircleName = content.CircleName,
                TopicID = content.TopicID,
                TopicName = content.TopicName,
                ShopID = content.ShopID,
                OriginalPhoto = content.OriginalPhoto,
                Content = content.Content,
                LikeCount = content.LikeCount + content.BaseLikeCount,
                logoColor = content.logoColor,
                IsPublish = content.Type == CommunityContentType.OA_PGC ? false : (content.UID == request.UID),
                JoinCircleUserAvatars = await circleJoinRecordRepo.GetJoinUserAvatarByCircleId(request.MallID, content.CircleID),
                IsLike = await communityLikeRecordRepo.ExistsAsync(x => x.UID == request.UID && x.BusinessID == request.ID.ToString() && x.BusinessType == BusinessType.CommunityContent),
                CreateTime = content.CreateTime,
                IsJoinCircle = await circleJoinRecordRepo.ExistsAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.CircleID == content.CircleID),
                Comments = await GetComments(request.ID, request.MallID, request.UID),
                CommentCount = content.CommentCount,
                WatermarkPhoto = string.IsNullOrEmpty(content.WatermarkPhoto)? content.OriginalPhoto: content.WatermarkPhoto,
                IsOld = content.logoColor != LogoColor.Discard,
                Pictures = content.Pictures,
                Title = content.Title,
                AuditInfo = Mc.Util.ModelConverter.ConvertObject<OperatorLog, OperatorLogModel>(content.AuditInfo),
                AuditStatus = content.AuditStatus,
                Type = content.Type
            };
            #region 判断圈子是否删除
            var circle = await circleRepo.GetAsync(x => x.MallID == request.MallID && x.ID == resultData.CircleID);
            if (circle == null || circle.IsDel == true || circle.Status == OnLineStatus.OffLine)
            {

                resultData.CircleID = 0;
            }
            #endregion
            #region 判断话题是否删除
            var topic = await topicRepo.GetAsync(x => x.MallID == request.MallID && x.ID == resultData.TopicID);
            if (topic == null || topic.IsDel == true || topic.StartTime > DateTime.Now || topic.EndTime <= DateTime.Now || topic.Status == OnLineStatus.OffLine)
            {
                resultData.TopicID = 0;
            }
            #endregion
            #region 判断商户
            if (resultData.ShopID > 0)
            {
                //获取商户
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                {
                    MallID = request.MallID,
                    ShopID = resultData.ShopID
                });
                if (shopRes.Code == 1)
                {
                    resultData.ShopName = shopRes.Data.ShopName;
                    resultData.ShopAddress = shopRes.Data.Address;
                    resultData.ShopPhone = shopRes.Data.Phone;
                    resultData.ShopPhoto = string.IsNullOrEmpty(shopRes.Data.Logo) ? shopRes.Data.Photo : shopRes.Data.Logo;
                    if (shopRes.Data.Photo == null)
                    {
                        shopRes.Data.Photo = "";
                    }
                    if (shopRes.Data.Logo == null)
                    {
                        shopRes.Data.Logo = "";
                    }
                    if (content.ShopPhoto==null) 
                    {
                        content.ShopPhoto = "";
                    }
                    if (content.ShopLogo == null)
                    {
                        content.ShopLogo = "";
                    }
                    //更新商户信息
                    if (!resultData.ShopName.Equals(content.ShopName) || !shopRes.Data.Photo.Equals(content.ShopPhoto) || !shopRes.Data.Logo.Equals(content.ShopLogo))
                    {
                        content = await communityContentRepo.UpdateShopInfo(content.ID, content.ShopName, shopRes.Data.Logo, shopRes.Data.Photo);
                    }
                    if (content.Type == CommunityContentType.OA_PGC)
                    {
                        resultData.NickName = content.ShopName;
                        resultData.UserAvatar = (String.IsNullOrEmpty(content.ShopLogo) ? content.ShopPhoto : content.ShopLogo);
                    }
                }
            }
            #endregion
            #region  判断是否是主理人发布
            if (content.Type != CommunityContentType.OA_PGC)
            {
                if (await communityOwnerRepo.ExistsAsync(x => x.MallID == request.MallID && x.UID == content.UID && !x.IsDel && x.Status == UserStatus.Normal))
                {
                    resultData.IsOwnerPublish = true;
                }
            }
            #endregion
            #region  判断当前登录人是不是主理人
            if (request.UID != 0)
            {
                if (await communityOwnerRepo.ExistsAsync(x => x.MallID == request.MallID && x.UID == request.UID && !x.IsDel && x.Status == UserStatus.Normal))
                {
                    resultData.IsOwner = true;
                }
            }
            #endregion
            return new CommunityContentResponse()
            {
                Data = resultData
            };
        }
        /// <summary>
        /// 发布内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<long>> PublishContent(PublishContentRequest request)
        {
            string lockKey = $"Community:PublishContent_{request.MallID}_{request.UID}_{request.ID}";
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(lockKey, lockKey, TimeSpan.FromSeconds(5));
            var startTime = DateTime.Now;
            while (!isLock)//未获取锁
            {
                isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(lockKey, lockKey, TimeSpan.FromSeconds(5));
                if (!isLock && DateTime.Now.Subtract(startTime).TotalSeconds > 3)
                {
                    return new ResponseModel<long>()
                    {
                        Code = 0,
                        Message = "正在发布中，请稍后再试。。。"
                    };
                }
            }
            try
            {
                CommunityContent oldContent = null;
                if (request.ID > 0)
                {
                    oldContent = await communityContentRepo.GetAsync(x => x.ID == request.ID);
                    if (oldContent == null)
                    {
                        return new ResponseModel<long>()
                        {
                            Code = 0,
                            Message = "内容不存在"
                        };
                    }
                    if (oldContent.AuditStatus == AuditStatus.AuditYes || oldContent.UID != request.UID)
                    {
                        return new ResponseModel<long>()
                        {
                            Code = 0,
                            Message = "该内容不支持编辑"
                        };
                    }
                }
                #region 检测文字
                var textScan = await ALiGreenTextScan(new ALiGreenTextScanRequest()
                {
                    MallID = request.MallID,
                    Text = request.Content,

                });
                if (textScan.Code != 1)
                {
                    return new ResponseModel<long>()
                    {
                        Code = textScan.Code,
                        Message = textScan.Message
                    };
                }
                #endregion
                #region 判断用户是否有权限
                //判断用户
                var checkRes = await CheckCommunityUser(new BaseMallIdUIDRequest() { Mallid = request.MallID, UID = request.UID });
                if (checkRes.Code != 1)
                {
                    return new ResponseModel<long>()
                    {
                        Code = checkRes.Code,
                        Message = checkRes.Message
                    };
                }
                #endregion
                #region 获取用户&会员信息
                //获取用户
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = request.MallID, UID = request.UID });
                if (userRes.Code != 1)
                {
                    return new ResponseModel<long>()
                    {
                        Code = userRes.Code,
                        Message = userRes.Message
                    };
                }

                // 查询会员信息
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (cardRes.Code != 1)
                {
                    return new ResponseModel<long>()
                    {
                        Code = cardRes.Code,
                        Message = cardRes.Message
                    };
                }
                #endregion
                //初始化数据
                var content = new CommunityContent()
                {
                    MallID = request.MallID,
                    UID = request.UID,
                    NickName = userRes.Data.NickName,
                    UserAvatar = userRes.Data.Avatar,
                    Mobile = userRes.Data.Mobile,
                    OriginalPhoto = request.OriginalPhoto,
                    Content = request.Content,
                    logoColor = request.logoColor,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    Status = Enum.Community.CommunityContentStatus.Show,
                    AuditStatus = Enum.Community.AuditStatus.AuditYes,
                    AuditInfo = new OperatorLog
                    {
                        Remarks = "无需审核",
                        OperatorTime = DateTime.Now,
                    },
                    FirstLaunchTime = DateTime.Now,
                    Type = Enum.Community.CommunityContentType.UGC,
                    WatermarkPhoto = request.WatermarkPhoto,
                    Pictures = request.Pictures,
                    Logs = new List<OperatorLog>() {

                  new OperatorLog(){
                      OperatorTime=DateTime.Now,
                      OperatorName="",

                     Remarks="发布"
                  },
                },
                    Title = request.Title,
                    CardNo = cardRes.Data.CardNo
                };
                #region 判断是否审核
                //判断是否需要审核
                var config = await communityConfigRepo.GetAsync(x => x.MallID == content.MallID);
                if (config != null && config.IsNeedAuditContent)
                { //需要审核
                    content.AuditStatus = Enum.Community.AuditStatus.NotAudit;
                    content.AuditInfo = null;
                    content.Status = Enum.Community.CommunityContentStatus.Hide;
                    content.FirstLaunchTime = null;
                }
                #endregion
                //用户
                var cUser = new CommunityUser()
                {
                    UID = request.UID,
                    UserAvatar = userRes.Data.Avatar,
                    NickName = userRes.Data.NickName,
                    Mobile = userRes.Data.Mobile,
                    CardNo = cardRes.Data.CardNo,
                    JoinCircles = new List<JoinProject>(),
                    JoinTopics = new List<JoinProject>(),
                    Type=CommunityContentType.UGC
                };
                //商户判断
                if (request.ShopID > 0)
                {
                    //获取商户
                    var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoByIDAsync(new Mall.Service.ContractModel.GetShopInfoByIDRequest()
                    {
                        ShopID = request.ShopID
                    });
                    if (shopRes.Code != 1)
                    {
                        return new ResponseModel<long>()
                        {
                            Code = shopRes.Code,
                            Message = shopRes.Message
                        };

                    }
                    content.ShopID = shopRes.Data.ShopID;
                    content.ShopName = shopRes.Data.ShopName;
                }
                //圈子判断
                if (request.CircleID > 0)
                {
                    var circle = await circleRepo.GetAsync(x => x.ID == request.CircleID && x.IsDel == false);
                    if (circle == null)
                    {
                        return new ResponseModel<long>()
                        {
                            Code = 0,
                            Message = "圈子不存在"
                        };
                    }
                    content.CircleID = circle.ID;
                    content.CircleName = circle.Name;
                    #region 判断是否加入圈子 没有则加入圈子
                    if (!await circleJoinRecordRepo.ExistsAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.CircleID == request.CircleID))
                    {
                        //插入记录表的数据
                        var record = new CircleJoinRecord()
                        {
                            MallID = request.MallID,
                            UID = request.UID,
                            UserAvatar = userRes.Data.Avatar,
                            NickName = userRes.Data.NickName,
                            Mobile = userRes.Data.Mobile,
                            CardNo = cardRes.Data.CardNo,
                            CircleID = circle.ID,
                            CircleName = circle.Name,
                            JoinTime = DateTime.Now
                        };
                        await circleJoinRecordRepo.InsertAsync(record);
                        //更新圈子 表的数据
                        await circleRepo.FindOneAndUpdateAsync(CircleRepo.Filter.Where(x => x.ID == circle.ID), CircleRepo.Update.Inc(x => x.JoinCount, 1));
                        var _ = Task.Run(async () =>
                        {
                            await RewardBonusByJoinCircle(record);
                        });
                        cUser.JoinCircles.Add(new JoinProject() { ID = circle.ID, Name = circle.Name });
                    }
                    #endregion
                }
                //话题判断
                if (request.TopicID > 0)
                {
                    //获取话题
                    var topic = await topicRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.TopicID && x.IsDel == false);
                    if (topic == null)
                    {
                        return new ResponseModel<long>()
                        {
                            Code = 0,
                            Message = "话题不存在"
                        };
                    }

                    content.TopicID = topic.ID;
                    content.TopicName = topic.Name;
                    cUser.JoinTopics.Add(new JoinProject() { ID = topic.ID, Name = topic.Name });
                }
                if (request.ID <= 0)
                {
                    content.ContentNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("CommunityContent", "ContentNo", request.MallID);
                    //插入内容
                    await communityContentRepo.InsertAsync(content);
                }
                else
                {
                    content.ID = oldContent.ID;
                    content.CreateTime = oldContent.CreateTime;
                    oldContent.Logs = oldContent.Logs ?? new List<OperatorLog>();
                    oldContent.Logs.Add(new OperatorLog()
                    {
                        OperatorTime = DateTime.Now,
                        OperatorName = "",

                        Remarks = "编辑内容"
                    });
                    content.Logs = oldContent.Logs;
                    content.ContentNo = oldContent.ContentNo;
                    //插入内容
                    content = await communityContentRepo.UpdateCommunityContent(content);

                }
                //更新圈子和话题的数量
                if (request.TopicID > 0)
                {
                    await topicRepo.FindOneAndUpdateAsync(x => x.ID == request.TopicID, TopicRepo.Update.Inc(x => x.JoinCount, 1));
                }
                if (request.CircleID > 0)
                {
                    await circleRepo.FindOneAndUpdateAsync(x => x.ID == request.CircleID, CircleRepo.Update.Inc(x => x.ContentCount, 1));
                }
                #region  发奖励
                var __ = Task.Run(async () =>
                {
                    await RewardByContent(content);
                    await RewardBonusBByJoinTopic(content);
                });
                #endregion
                #region 用户处理
                AddUser(cUser);
                #endregion
                return new ResponseModel<long>() { Data = content.ID };
            }
            catch (Exception ex)
            {
                return new ResponseModel<long>()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
            finally
            {
                await RedisServiceClient.CacheInstance.Database.LockReleaseAsync(lockKey, lockKey);
            }

        }
        /// <summary>
        /// 获取券列表
        /// </summary>
        /// <returns></returns>
        public static async Task<CircleCouponListResponse> GetCircleCouponList(CircleCouponListRequest request)
        {

            //获取圈子
            var circle = await circleRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.CircleID && x.IsDel == false && x.Status != OnLineStatus.OffLine);
            if (circle == null)
            {
                return new CircleCouponListResponse()
                {
                    Code = 0,
                    Message = "圈子不存在"
                };
            }
            if (circle.CouponList == null)
            {

                return new CircleCouponListResponse()
                {
                    Data = new List<CircleCouponModel>()
                };
            }
            var couponList = circle.CouponList;
            //筛选
            if (request.Type != null && request.Type.Count > 0)
            {
                couponList = couponList.Where(x => request.Type.Contains(x.Type)).ToList();
            }
            //排序
            if (!string.IsNullOrEmpty(request.SortBy) && couponList.Count > 0)
            {
                if (request.SortBy == "PushTime")
                {
                    couponList = couponList.OrderByDescending(x => x.PushTime).ToList();
                }
                if (request.SortBy == "Rank")
                {
                    couponList = couponList.OrderByDescending(x => x.Rank).ToList();
                }

            }
            ///获取领取的圈子券
            var puts = await collectCircleCouponRecordRepo.GetCouponPutIdByCircleAndUID(request.CircleID, request.UID);
            return new CircleCouponListResponse()
            {
                Data = couponList.Select(item => new CircleCouponModel()
                {
                    Photo = item.Photo,
                    PutID = item.PutID,
                    Name = item.Name,
                    IsCollect = puts == null ? false : puts.Exists(x => x.PutID == item.PutID),
                    ValidityPeriod = item.ValidityPeriod,
                    CVIID = puts.Find(x => x.PutID == item.PutID)?.CVIID ?? 0,
                    Rank = item.Rank,
                    RemainCount = item.RemainCount
                }).ToList(),
            };
        }
        /// <summary>
        /// 获取按钮图标
        /// </summary>
        public static async Task<ResponseModel<string>> GetBtnIcon(BtnIconRequest request)
        {
            var config = await communityConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (config == null)
            {
                return new ResponseModel<string>()
                {
                    Data = ""
                };
            }
            else
            {
                return new ResponseModel<string>()
                {
                    Data = config.PublishBtnPhoto
                };
            }
        }
        /// <summary>
        /// 获取发布按钮配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<BtnConfigModel>> GetBtnConfig(BtnIconRequest request)
        {
            var result = new BtnConfigModel()
            {
                IsShowPublishBtn = false
            };
            var config = await communityConfigRepo.GetAsync(filter: Builders<CommunityConfig>.Filter.Where(x => x.MallID == request.MallID), projection: Builders<CommunityConfig>.Projection.Include(x => x.IsShowPublishBtn).Include(x => x.PublishBtnPhoto));
            if (config == null)
            {
                return new ResponseModel<BtnConfigModel>()
                {
                    Data = result
                };
            }
            else
            {
                result.IsShowPublishBtn = config.IsShowPublishBtn;
                result.PublishBtnPhoto = config.PublishBtnPhoto;
                return new ResponseModel<BtnConfigModel>()
                {
                    Data = result
                };
            }
        }


        /// <summary>
        ///点赞内容
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> LaudContent(LaudContentRequest request)
        {
            var content = await communityContentRepo.GetAsync(x => x.ID == request.ContentID && x.Status == Enum.Community.CommunityContentStatus.Show);
            if (content == null)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "内容不存在"
                };
            }
            //判断用户
            var checkRes = await CheckCommunityUser(new BaseMallIdUIDRequest() { Mallid = request.MallID, UID = request.UID });
            if (checkRes.Code != 1)
            {
                return new ResponseModel<long>()
                {
                    Code = checkRes.Code,
                    Message = checkRes.Message
                };
            }
            if (request.IsLike)//点赞
            {
                if (await communityLikeRecordRepo.ExistsAsync(x => x.UID == request.UID && x.BusinessID == request.ContentID.ToString() && x.BusinessType == BusinessType.CommunityContent))
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = $"不能重复点赞"
                    };
                }
                var record = new CommunityLikeRecord()
                {
                    MallID = request.MallID,
                    UID = request.UID,
                    BusinessID = request.ContentID.ToString(),
                    BusinessType = BusinessType.CommunityContent,
                    CreateTime = DateTime.Now
                };
                //插入记录表的数据
                await communityLikeRecordRepo.InsertAsync(record);
                //更新内容 表的数据
                await communityContentRepo.FindOneAndUpdateAsync(CommunityContentRepo.Filter.Where(x => x.ID == request.ContentID), CommunityContentRepo.Update.Inc(x => x.LikeCount, 1));
                #region  发奖励
                var __ = Task.Run(async () =>
                {
                    await RewardBonusByLiked(record);
                });
                #endregion
                AddUser(new CommunityUser()
                {
                    UID = request.UID,
                    MallID = request.MallID
                });
            }
            else//去除点赞
            {
                if (await communityLikeRecordRepo.ExistsAsync(x => x.UID == request.UID && x.BusinessID == request.ContentID.ToString() && x.BusinessType == BusinessType.CommunityContent))
                {
                    //删除数据
                    await communityLikeRecordRepo.FindOneAndDeleteAsync(x => x.UID == request.UID && x.BusinessID == request.ContentID.ToString() && x.BusinessType == BusinessType.CommunityContent);
                    //更新内容 表的数据
                    await communityContentRepo.FindOneAndUpdateAsync(CommunityContentRepo.Filter.Where(x => x.ID == request.ContentID), CommunityContentRepo.Update.Inc(x => x.LikeCount, -1));
                }
                else
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = $"没有点赞"
                    };
                }
            }
            #region 
            try
            {
                var filter = Builders<CommunityUser>.Filter.Where(x => x.MallID == content.MallID);
                if (content.Type == CommunityContentType.UGC)
                {
                    filter = Builders<CommunityUser>.Filter.And(filter, Builders<CommunityUser>.Filter.Where(
                        x => x.Type != CommunityContentType.PGC && x.Type != CommunityContentType.OA_PGC&& x.UID == content.UID));
                }
                else
                {
                    filter = Builders<CommunityUser>.Filter.And(filter, Builders<CommunityUser>.Filter.Where(x => x.Type == content.Type && x.UID == content.ShopID));
                }
                var user = await communityUserRepo.FindOneAndUpdateAsync(filter, Builders<CommunityUser>.Update.Inc(x=>x.LikeCount, request.IsLike?1:-1));
            }
            catch (Exception ex)
            {
            }
         
            #endregion
            return new ResponseModel();
        }
        /// <summary>
        /// 退出圈子
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> SecedeCircle(SecedeCircleRequest request)
        {
            //判断圈子
            if (!await circleJoinRecordRepo.ExistsAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.CircleID == request.CircleID))
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = $"没有加入过该圈子"
                };
            }
            //删除记录表的数据
            await circleJoinRecordRepo.FindOneAndDeleteAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.CircleID == request.CircleID);
            //更新圈子 表的数据
            await circleRepo.FindOneAndUpdateAsync(CircleRepo.Filter.Where(x => x.ID == request.CircleID), CircleRepo.Update.Inc(x => x.JoinCount, -1));
            return new ResponseModel() { };
        }
        /// <summary>
        /// 阿里云文件图片安全检测
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> ALiGreenImageScan(ALiGreenImageScanRequest request)
        {
            var extConfig = await communityExtentionConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (extConfig != null && extConfig.CheckGreenImageSupplier == CheckGreenSupplier.ALi)//判断是否配置阿里云检测
            {
                if (string.IsNullOrEmpty(request.ImageUrl))
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = $"参数错误"
                    };
                }
                var scanRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "ALiGreenImageScan",
                    Args = new List<string> { request.ImageUrl, "porn,terrorism,ad,live,qrcode" }
                })).ConfigureAwait(false);
                if (scanRes.Code != 1)
                {
                    return new ResponseModel()
                    {
                        Code = scanRes.Code,
                        Message = scanRes.Message
                    };
                }
                var AliResList = JsonConvert.DeserializeObject<List<ALiGreenImageScanModel>>(scanRes.Data);
                if (AliResList == null)
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = "参数异常"
                    };
                }
                var AliRes = AliResList[0];
                if (AliRes.code == "200")//成功
                {
                    if (AliRes.results == null)
                    {
                        return new ResponseModel()
                        {
                            Code = 0,
                            Message = "参数异常"
                        };

                    }
                    foreach (var item in AliRes.results)
                    {
                        if (item.label != "normal")//正常，
                        {

                            return GetLabelNamebyCode(item.scene, item.label);
                        }

                    }
                }
                else//失败直接返回阿里云给的返回信息
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = AliRes.msg
                    };
                }
            }
            return new ResponseModel() { };
        }
        /// <summary>
        /// 阿里云文件文件安全检测
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> ALiGreenTextScan(ALiGreenTextScanRequest request)
        {
            var extConfig = await communityExtentionConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (extConfig != null && extConfig.CheckGreenTextSupplier == CheckGreenSupplier.ALi) //判断是否配置阿里云检测
            {
                if (string.IsNullOrEmpty(request.Text))
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = $"参数错误"
                    };
                }
                var scanRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "ALiGreenTextScan",
                    Args = new List<string> { request.Text, "antispam" }
                })).ConfigureAwait(false);
                if (scanRes.Code != 1)
                {
                    return new ResponseModel()
                    {
                        Code = scanRes.Code,
                        Message = scanRes.Message
                    };
                }
                var AliResList = JsonConvert.DeserializeObject<List<ALiGreenImageScanModel>>(scanRes.Data);
                if (AliResList == null)
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = "参数异常"
                    };
                }
                var AliRes = AliResList[0];
                if (AliRes.code == "200")//成功
                {
                    if (AliRes.results == null)
                    {
                        return new ResponseModel()
                        {
                            Code = 0,
                            Message = "参数异常"
                        };

                    }
                    foreach (var item in AliRes.results)
                    {
                        if (item.label != "normal")//正常，
                        {

                            return GetLabelNamebyCode(item.scene, item.label, 2);
                        }

                    }
                }
                else//失败直接返回阿里云给的返回信息
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = AliRes.msg
                    };
                }
            }
            return new ResponseModel() { };
        }
        /// <summary>
        /// 获取label的名称，来源阿里云的文档
        /// </summary>
        /// <param name="scene"></param>
        /// <param name="label"></param>
        /// <param name="type">检测类型 1：图片 2：文字</param>
        /// <returns></returns>
        private static ResponseModel GetLabelNamebyCode(string scene, string label, long type = 1)
        {
            IDictionary<string, IDictionary<string, string>> scenDic = new Dictionary<string, IDictionary<string, string>>() {
            { "porn",  new Dictionary<string,string>{
                { "normal", "正常图片" },
                { "sexy", "性感" },
                { "porn", "色情" },
                }
            },
            { "terrorism",  new Dictionary<string,string>{
                { "normal", "正常图片" },
                { "bloody", "血腥" },
                { "explosion", "爆炸烟光" },
                { "outfit", "特殊装束" },
                { "logo", "特殊标识" },
                { "weapon", "武器" },
                { "politics", "涉政" },
                { "violence", "打斗" },
                { "crowd", "聚众" },
                { "parade", "游行" },
                { "carcrash", "车祸现场" },
                { "flag", "旗帜" },
                { "location", "地标" },
                { "others", "其他" }}
            },
            { "ad",  new Dictionary<string,string>{
                { "normal", "正常图片" },
                { "politics", "文字含涉政内容" },
                { "porn", "文字含涉黄内容" },
                { "abuse", "文字含辱骂内容" },
                { "terrorism", "文字含暴恐内容" },
                { "contraband", "文字含违禁内容" },
                { "spam", "文字含其他垃圾内容" },
                { "npx", "牛皮藓广告" },
                { "qrcode", "包含二维码" },
                { "programCode", "包含小程序码" },
                { "ad", "其他广告" }}
            },
            { "qrcode",  new Dictionary<string,string>{
                { "normal", "正常图片" },
                { "qrcode", "二维码" },
                { "programCode", "小程序码" }}
            },
            { "live",  new Dictionary<string,string>{
                { "normal", "正常图片" },
                { "meaningless", "无意义" },
                { "PIP", "画中画" },
                { "smoking", "吸烟" },
                { "drivelive", "车内直播" } }
            },
            { "logo",  new Dictionary<string,string>{
                { "normal", "正常图片" },
                { "TV", "带有管控logo" },
                { "trademark", "商标" }}
            },
            { "antispam",  new Dictionary<string,string>{
                { "normal", "正常文本" },
                { "spam", "垃圾信息" },
                { "ad", "广告" },
                { "politics", "涉政" },
                { "terrorism","暴恐"},
                { "abuse","辱骂"},
                { "porn","辱骂"},
                { "flood","灌水"},
                { "contraband","违禁"},
                { "meaningless","无意义"},
                { "customized","自定义（例如命中自定义关键词）"}}
            }
            };
            if (scenDic.Keys.Contains(scene))//存在
            {
                var labelDic = scenDic[scene];
                if (labelDic.Keys.Contains(label))//存在
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = type == 1 ? $"图片涉及{labelDic[label]}" : $"内容涉及{labelDic[label]}"
                    };
                }
                else
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = "无效的label"
                    };
                }
            }
            else//不存在
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "无效的scene"
                };
            }
        }
        /// <summary>
        /// 添加评论
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> AddComment(AddCommentRequest request)
        {
            #region 检测文字
            var textScan = await ALiGreenTextScan(new ALiGreenTextScanRequest()
            {
                MallID = request.MallID,
                Text = request.Comment,

            });
            if (textScan.Code != 1)
            {
                return new ResponseModel<long>()
                {
                    Code = textScan.Code,
                    Message = textScan.Message
                };
            }
            #endregion
            var content = await communityContentRepo.GetAsync(x => x.ID == request.ContentID && x.Status == Enum.Community.CommunityContentStatus.Show);
            if (content == null)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "内容不存在"
                };
            }
            //判断用户
            var checkRes = await CheckCommunityUser(new BaseMallIdUIDRequest() { Mallid = request.MallID, UID = request.UID });
            if (checkRes.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = checkRes.Code,
                    Message = checkRes.Message
                };
            }
            //获取用户
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest()
            {
                UID = request.UID,
                MallID = request.MallID
            });
            if (userRes.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = userRes.Code,
                    Message = userRes.Message
                };
            }
            if (request.CommentID != 0)//不等于说明是回复
            {
                var comment = await communityContentCommentRepo.GetAsync(x => x.ID == request.CommentID && x.IsDel == false);
                if (comment == null)
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = "回复的评论不存在"
                    };
                }
                var CommentItem = new CommentItem()
                {
                    ID = comment.Comments.Count + 1,
                    IsDel = false,
                    UID = request.UID,
                    NickName = userRes.Data.NickName,
                    UserAvatar = userRes.Data.Avatar,
                    Mobile = userRes.Data.Mobile,
                    CardNo = userRes.Data.CardNo,
                    Comment = request.Comment,
                    CreateTime = DateTime.Now
                };
                //comment.Comments.Add(new CommentItem()
                //{
                //    ID = comment.Comments.Count+1,
                //    IsDel = false,
                //    UID = request.UID,
                //    NickName = userRes.Data.NickName,
                //    UserAvatar = userRes.Data.Avatar,
                //    Mobile = userRes.Data.Mobile,
                //    CardNo = userRes.Data.CardNo,
                //    Comment = request.Comment,
                //    CreateTime = DateTime.Now
                //});
                //if (!await communityContentCommentRepo.ExistsAsync(x => x.ID == request.CommentID && x.IsDel == false))
                //{

                //    return new ResponseModel()
                //    {
                //        Code = 0,
                //        Message = "回复的评论不存在"
                //    };
                //}
                //更新内容 表的数据
                await communityContentCommentRepo.FindOneAndUpdateAsync(CommunityContentCommentRepo.Filter.Where(x => x.ID == request.CommentID), CommunityContentCommentRepo.Update.Push(x => x.Comments, CommentItem));
                //更新内容 表的数据
                await communityContentRepo.FindOneAndUpdateAsync(CommunityContentRepo.Filter.Where(x => x.ID == request.ContentID), CommunityContentRepo.Update.Inc(x => x.CommentCount, 1));
                return new ResponseModel() { };
            }
            var record = new CommunityContentComment()
            {
                IsDel = false,
                MallID = request.MallID,
                UID = request.UID,
                NickName = userRes.Data.NickName,
                UserAvatar = userRes.Data.Avatar,
                Mobile = userRes.Data.Mobile,
                CardNo = userRes.Data.CardNo,
                CommunityContentID = request.ContentID,
                Comment = request.Comment,
                Comments = new List<CommentItem>(),
                CreateTime = DateTime.Now,
                Creator = userRes.Data.NickName,
                CreatorID = request.UID,
                UpdatorID = request.UID,
                UpdateTime = DateTime.Now,
                Updator = userRes.Data.NickName,
                AuditStatus = Enum.Community.AuditStatus.AuditYes,
                AuditInfo = new OperatorLog()
                {
                    Remarks = "自动审核"
                },
                Status = Enum.Community.CommunityContentStatus.Show,
                Logs = new List<OperatorLog>() {

                  new OperatorLog(){
                      OperatorTime=DateTime.Now,
                      OperatorName="",

                     Remarks="评论"
                  },
                },
            };
            //判断是否需要审核
            var config = await communityConfigRepo.GetAsync(x => x.MallID == content.MallID);
            if (config != null && config.IsNeedAuditComment)
            { //需要审核
                record.AuditStatus = Enum.Community.AuditStatus.NotAudit;
                record.AuditInfo = null;
                record.Status = Enum.Community.CommunityContentStatus.Hide;
            }
            await communityContentCommentRepo.InsertAsync(record);
            if (record.AuditStatus == AuditStatus.AuditYes)
            {
                //更新内容 表的数据
                await communityContentRepo.FindOneAndUpdateAsync(CommunityContentRepo.Filter.Where(x => x.ID == request.ContentID), CommunityContentRepo.Update.Inc(x => x.CommentCount, 1));
            }
            #region  发奖励
            var __ = Task.Run(async () =>
            {
                await RewardBonusByComment(record);
                await RewardBonusByCommented(record);
            });
            #endregion
            AddUser(new CommunityUser()
            {
                UID = request.UID,
                MallID = request.MallID
            });
            return new ResponseModel() { };
        }
        /// <summary>
        ///点赞评论
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> LaudComment(LaudCommentRequest request)
        {
            var content = await communityContentCommentRepo.GetAsync(x => x.ID == request.CommentID && x.IsDel == false);
            if (content == null)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "评论不存在"
                };
            }
            //判断用户
            var checkRes = await CheckCommunityUser(new BaseMallIdUIDRequest() { Mallid = request.MallID, UID = request.UID });
            if (checkRes.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = checkRes.Code,
                    Message = checkRes.Message
                };
            }
            if (request.IsLike)//点赞
            {
                if (await communityLikeRecordRepo.ExistsAsync(x => x.UID == request.UID && x.BusinessID == request.CommentID.ToString() && x.BusinessType == BusinessType.CommunityComment))
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = $"不能重复点赞"
                    };
                }
                //插入记录表的数据
                await communityLikeRecordRepo.InsertAsync(new CommunityLikeRecord()
                {
                    MallID = request.MallID,
                    UID = request.UID,
                    BusinessID = request.CommentID.ToString(),
                    BusinessType = BusinessType.CommunityComment,
                    CreateTime = DateTime.Now
                });
                //更新评论表的数据
                await communityContentCommentRepo.FindOneAndUpdateAsync(CommunityContentCommentRepo.Filter.Where(x => x.ID == request.CommentID), CommunityContentCommentRepo.Update.Inc(x => x.LikeCount, 1));

                AddUser(new CommunityUser()
                {
                    UID = request.UID,
                    MallID = request.MallID
                });
            }
            else//去除点赞
            {
                if (await communityLikeRecordRepo.ExistsAsync(x => x.UID == request.UID && x.BusinessID == request.CommentID.ToString() && x.BusinessType == BusinessType.CommunityComment))
                {
                    //删除数据
                    await communityLikeRecordRepo.FindOneAndDeleteAsync(x => x.UID == request.UID && x.BusinessID == request.CommentID.ToString() && x.BusinessType == BusinessType.CommunityComment);
                    //更新内容 表的数据
                    await communityContentCommentRepo.FindOneAndUpdateAsync(CommunityContentCommentRepo.Filter.Where(x => x.ID == request.CommentID), CommunityContentCommentRepo.Update.Inc(x => x.LikeCount, -1));
                }
                else
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = $"没有点赞"
                    };
                }
            }
            return new ResponseModel();
        }
        /// <summary>
        /// 根据内容获取评论
        /// </summary>
        /// <returns></returns>
        public static async Task<CommentResponse> GetCommentsByContentId(CommentRequest request)
        {
            var content = await communityContentRepo.GetAsync(x => x.ID == request.ContentID);
            if (content == null)
            {
                return new CommentResponse()
                {
                    Code = 0,
                    Message = "内容不存在"
                };
            }
            return new CommentResponse()
            {
                Data = await GetComments(request.ContentID, request.MallID, request.UID, request.PageIndex, request.PageSize),
                Count = content.CommentCount
            };
        }
        /// <summary>
        /// 获取评论
        /// </summary>
        /// <returns></returns>
        private static async Task<List<CommentModel>> GetComments(long contentID, long mallID, long uid, int pageIndex = 1, int pageSize = 2)
        {
            //获取评论
            var comments = await communityContentCommentRepo.GetCommentsAsync(contentID, mallID, pageIndex, pageSize);
            //获取是否点赞
            var commentIds = await communityLikeRecordRepo.GetCommentsIDByUID(mallID, uid, comments.Select(x => x.ID.ToString()).ToList
                ());
            #region  处理主理人
            //获取主理人uis
            var UIDs = comments.Select(x => x.UID).Distinct().ToList();

            var ownerUIDs = (await communityOwnerRepo.GetListAsync(x => UIDs.Contains(x.UID) && x.MallID == mallID && x.Status == UserStatus.Normal && !x.IsDel)).Select(x => x.UID).ToList() ?? new List<long>();
            #endregion 

            return comments.Select(item => new CommentModel()
            {
                ID = item.ID,
                NickName = item.NickName,
                UserAvatar = item.UserAvatar,
                Comment = item.Comment,
                CreateTime = item.CreateTime,
                LikeCount = item.LikeCount,
                Comments = item.Comments?.OrderByDescending(x => x.CreateTime)?.Where(x => x.IsDel == false)?.Select(x => new CommentItemModel()
                {
                    NickName = x.NickName,
                    CreateTime = x.CreateTime,
                    Comment = x.Comment,
                })?.ToList() ?? new List<CommentItemModel>(),
                IsLike = commentIds.Exists(x => x == item.ID.ToString()),
                IsOwnerPublish = ownerUIDs.Exists(x => x == item.UID)
            }).ToList();
        }
        /// <summary>
        /// 删除内容
        /// </summary>
        public static async Task<ResponseModel> DelCommunityContent(DelCommunityContentResquest request)
        {
            var content = await communityContentRepo.GetAsync(x => x.ID == request.ID);
            if (content == null)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "内容不存在"
                };
            }
            if (content.Status != CommunityContentStatus.Hide && content.Status != CommunityContentStatus.Show)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "该内容不支持删除"
                };
            }
            var Owner = await communityOwnerRepo.GetAsync(x => x.UID == request.UID && x.Status == UserStatus.Normal && !x.IsDel);
            if (content.UID != request.UID && Owner == null)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "不能删除其他人发布的内容"
                };
            }
            //用户删除
            if (content.UID == request.UID)
            {
                await communityContentRepo.FindOneAndUpdateAsync(x => x.ID == request.ID, CommunityContentRepo.Update.Set(x => x.Status, CommunityContentStatus.UserDel));
            }
            else if (Owner != null)
            {
                await communityContentRepo.FindOneAndUpdateAsync(x => x.ID == request.ID, CommunityContentRepo.Update.Set(x => x.Status, CommunityContentStatus.OwnerDel).Set(x => x.UpdatorID, request.UID));
            }
            else
            {

                return new ResponseModel()
                {
                    Code = 0,
                    Message = "参数错误"
                };
            }
            //更新圈子和话题的数量
            await topicRepo.FindOneAndUpdateAsync(x => x.ID == content.TopicID, TopicRepo.Update.Inc(x => x.JoinCount, -1));
            await circleRepo.FindOneAndUpdateAsync(x => x.ID == content.CircleID, CircleRepo.Update.Inc(x => x.ContentCount, -1));
            return new ResponseModel() { };
        }

        #region 处理数据
        /// <summary>
        /// 处理圈子数据
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> HandleCircle()
        {
            #region 处理旧数据，之前的数据没有上下线状态
            await circleRepo.UpdateManyAsync(Builders<Circle>.Filter.Exists(x => x.Status, false), Builders<Circle>.Update.Set(x => x.Status, OnLineStatus.OnLine));
            #endregion 
            return new ResponseModel();
        }

        /// <summary>
        /// 处理话题数据
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> HandleTopic()
        {
            #region 处理旧数据，之前的数据没有上下线状态
            await topicRepo.UpdateManyAsync(Builders<Topic>.Filter.Exists(x => x.Status, false), Builders<Topic>.Update.Set(x => x.Status, OnLineStatus.OnLine));
            #endregion
            return new ResponseModel();
        }
        /// <summary>
        /// 处理内容数据
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> HandleContent(BaseMallIdRequest request)
        {
            //之前的旧数据没有存储发布人的手机号和会员卡号
            var contentList = await communityContentRepo.GetListAsync(Builders<CommunityContent>.Filter.Where(x => x.MallID == request.Mallid), Builders<CommunityContent>.Projection.Include(x => x.UID));
            var idList = contentList.Select(x => x.UID).Distinct().ToList();
            var resList = GetGroupList(idList, request.Mallid, 3);
            foreach (var item in resList)
            {
                #region 获取更新数据
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest() { GetList = item });
                if (userRes.Code == 1 && userRes.Data != null && userRes.Data != null)
                {
                    foreach (var userItem in userRes.Data.UserBatchDic)
                    {

                        try
                        {
                            var uid = Int64.Parse(userItem.Key);
                            var userInfo = userItem.Value;
                            if (userInfo != null)
                            {
                                await communityContentRepo.UpdateManyAsync(x => x.UID == uid, Builders<CommunityContent>.Update.Set(x => x.Mobile, userInfo.Mobile).Set(x => x.CardNo, userInfo.CardNo));
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                }
                #endregion
            }
            return new ResponseModel();
        }
        /// <summary>
        /// 转化list
        /// </summary>
        /// <param name="list"></param>
        /// <param name="blockSize"></param>
        /// <returns></returns>
        private static List<List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>> GetGroupList(List<long> list, long mallid, int blockSize = 10)
        {
            List<List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>> result = new List<List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>>();
            var temp = new List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>();
            for (int i = 0; i < list.Count; i++)
            {
                temp.Add(new ClientUser.Service.ContractModel.GetUserBatchModel()
                {
                    ParaType = 1,
                    ParaValue = list[i].ToString(),
                    MallID = mallid,
                    RefID = list[i].ToString(),

                });
                if ((i + 1) % blockSize == 0 && i > 0)
                {
                    result.Add(temp);
                    temp = new List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>();
                }
                if (i == list.Count - 1)
                {
                    result.Add(temp);
                }
            }
            return result;
        }
        /// <summary>
        /// 处理加入圈子的记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> HandleCircleJoinRecord(BaseMallIdRequest request)
        {
            //之前的旧数据没有存储发布人的手机号和会员卡号
            var contentList = await circleJoinRecordRepo.GetListAsync(Builders<CircleJoinRecord>.Filter.Where(x => x.MallID == request.Mallid), Builders<CircleJoinRecord>.Projection.Include(x => x.UID));
            var idList = contentList.Select(x => x.UID).Distinct().ToList();
            var resList = GetGroupList(idList, request.Mallid, 3);
            foreach (var item in resList)
            {
                #region 获取更新数据
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest() { GetList = item });
                if (userRes.Code == 1 && userRes.Data != null && userRes.Data != null)
                {
                    foreach (var userItem in userRes.Data.UserBatchDic)
                    {

                        try
                        {
                            var uid = Int64.Parse(userItem.Key);
                            var userInfo = userItem.Value;
                            if (userInfo != null)
                            {
                                await circleJoinRecordRepo.UpdateManyAsync(x => x.UID == uid, Builders<CircleJoinRecord>.Update.Set(x => x.Mobile, userInfo.Mobile).Set(x => x.CardNo, userInfo.CardNo));
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                }
                #endregion
            }
            return new ResponseModel();
        }

        /// <summary>
        /// 处理文章的评论数
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel<long>> HandleContentComment(IdRequest request)
        {
            var fieldExistsFilter = Builders<CommunityContentComment>.Filter.Exists("AuditStatus", false);
            var or = Builders<CommunityContentComment>.Filter.Or(fieldExistsFilter, Builders<CommunityContentComment>.Filter.Where(x => x.AuditStatus == AuditStatus.AuditYes));
            var filter = Builders<CommunityContentComment>.Filter.And(or, Builders<CommunityContentComment>.Filter.Where(x => x.CommunityContentID == request.Id && x.Status == CommunityContentStatus.Show));
            var list = await communityContentCommentRepo.GetListAsync(filter);
            var count = 0;
            if (list != null && list.Count > 0)
            {
                count = list.Count;
                foreach (var item in list)
                {
                    count += (item.Comments == null ? 0 : item.Comments.Count);
                }
                //更新内容 表的数据
                await communityContentRepo.FindOneAndUpdateAsync(CommunityContentRepo.Filter.Where(x => x.ID == request.Id), CommunityContentRepo.Update.Set(x => x.CommentCount, count));
            }
            return new ResponseModel<long>()
            {

                Data = count
            };
        }
        #endregion
        #region 贴纸
        /// <summary>
        /// 获取贴纸
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<WatermarkModel>>> GetWatermarks(BaseMallIdRequest request)
        {
            var watermarkList = await communityWatermarkRepo.GetListAsync(Builders<CommunityWatermark>.Filter.Where(x => x.MallID == request.Mallid && !x.IsDel), sort: Builders<CommunityWatermark>.Sort.Descending(x => x.Rank));
            return new ResponseModel<List<WatermarkModel>>()
            {
                Code = 1,
                Data = watermarkList.Select(item => new WatermarkModel()
                {
                    ID = item.ID,
                    Title = item.Title,
                    Watermark = item.Watermark,
                    OptionPhoto = item.OptionPhoto
                }).ToList()
            };
        }
        #endregion
        #region 用户&主理人
        /// <summary>
        /// 验证用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<CheckUserModel>> CheckUser(BaseMallIdUIDRequest request)
        {
            if (await communityUserRepo.ExistsAsync(x => x.UID == request.UID && x.MallID == request.Mallid && x.Status == UserStatus.Freezed))
            {
                return new ResponseModel<CheckUserModel>()
                {
                    Code = 1,
                    Data = new CheckUserModel()
                    {
                        IsUser = false
                    }
                };
            }
            else
            {

                return new ResponseModel<CheckUserModel>()
                {
                    Code = 1,
                    Data = new CheckUserModel()
                    {
                        IsUser = true
                    }
                };
            }

        }
        /// <summary>
        /// 处理用户数据
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> HandleUser(BaseMallIdRequest request)
        {
            var mallCircles = await circleRepo.GetListAsync(filter: Builders<Circle>.Filter.Where(x => x.MallID == request.Mallid), projection: Builders<Circle>.Projection.Include(x => x.ID).Include(x => x.Name));
            var mallTopics = await topicRepo.GetListAsync(filter: Builders<Topic>.Filter.Where(x => x.MallID == request.Mallid), projection: Builders<Topic>.Projection.Include(x => x.ID).Include(x => x.Name));
            #region 发布的用户//话题用户
            var list = await communityContentRepo.AggregateAsync(filter: Builders<CommunityContent>.Filter.Where(x => x.MallID == request.Mallid&& x.Type != CommunityContentType.OA_PGC && x.Type != CommunityContentType.PGC), id: x => x.UID, group: x => new HandleUserModel()
            {
                UID = x.Key,
                Ids = x.Select(b => b.TopicID).ToList(),
            });
            foreach (var item in list)
            {
                if (await communityUserRepo.ExistsAsync(x => x.UID == item.UID && x.MallID == request.Mallid))
                {
                    await communityUserRepo.FindOneAndUpdateAsync(x => x.UID == item.UID && x.MallID == request.Mallid, Builders<CommunityUser>.Update.Set(x => x.UID, item.UID).Set(x => x.MallID, request.Mallid).Set(x => x.JoinTopics, mallTopics.Where(t => item.Ids.Contains(t.ID)).Select(m => new JoinProject()
                    {
                        ID = m.ID,
                        Name = m.Name
                    }).ToList()));
                }
                else
                {
                    await communityUserRepo.InsertAsync(new CommunityUser()
                    {
                        UID = item.UID,
                        MallID = request.Mallid,
                        JoinTopics = mallTopics.Where(t => item.Ids.Contains(t.ID)).Select(m => new JoinProject()
                        {
                            ID = m.ID,
                            Name = m.Name
                        }).ToList(),
                        Status = UserStatus.Normal
                    });
                }
            }
            #endregion

            #region 点赞的用户
            list = await communityLikeRecordRepo.AggregateAsync(filter: Builders<CommunityLikeRecord>.Filter.Where(x => x.MallID == request.Mallid), id: x => x.UID, group: x => new HandleUserModel()
            {
                UID = x.Key
            });
            foreach (var item in list)
            {
                if (!await communityUserRepo.ExistsAsync(x => x.UID == item.UID && x.MallID == request.Mallid))
                {
                    await communityUserRepo.InsertAsync(new CommunityUser()
                    {
                        UID = item.UID,
                        MallID = request.Mallid,
                        Status = UserStatus.Normal
                    });
                }

            }
            #endregion
            #region 领取的用户
            list = await collectCircleCouponRecordRepo.AggregateAsync(filter: Builders<CollectCircleCouponRecord>.Filter.Where(x => x.MallID == request.Mallid), id: x => x.UID, group: x => new HandleUserModel()
            {
                UID = x.Key
            });
            foreach (var item in list)
            {
                if (!await communityUserRepo.ExistsAsync(x => x.UID == item.UID && x.MallID == request.Mallid))
                {
                    await communityUserRepo.InsertAsync(new CommunityUser()
                    {
                        UID = item.UID,
                        MallID = request.Mallid,
                        Status = UserStatus.Normal
                    });
                }
            }
            #endregion
            #region 圈子的用户
            list = await circleJoinRecordRepo.AggregateAsync(filter: Builders<CircleJoinRecord>.Filter.Where(x => x.MallID == request.Mallid), id: x => x.UID, group: x => new HandleUserModel()
            {
                UID = x.Key,
                Ids = x.Select(item => item.CircleID).ToList()
            }); ;
            foreach (var item in list)
            {
                if (await communityUserRepo.ExistsAsync(x => x.UID == item.UID && x.MallID == request.Mallid))
                {
                    await communityUserRepo.FindOneAndUpdateAsync(x => x.UID == item.UID && x.MallID == request.Mallid, Builders<CommunityUser>.Update.Set(x => x.UID, item.UID).Set(x => x.MallID, request.Mallid).Set(x => x.JoinCircles, mallCircles.Where(t => item.Ids.Contains(t.ID)).Select(m => new JoinProject()
                    {
                        ID = m.ID,
                        Name = m.Name
                    }).ToList()));
                }
                else
                {
                    await communityUserRepo.InsertAsync(new CommunityUser()
                    {
                        UID = item.UID,
                        MallID = request.Mallid,
                        Status = UserStatus.Normal,
                        JoinCircles = mallCircles.Where(t => item.Ids.Contains(t.ID)).Select(m => new JoinProject()
                        {
                            ID = m.ID,
                            Name = m.Name
                        }).ToList()
                    });
                }
            }
            #endregion

            #region 评论的用户
            list = await communityContentCommentRepo.AggregateAsync(filter: Builders<CommunityContentComment>.Filter.Where(x => x.MallID == request.Mallid), id: x => x.UID, group: x => new HandleUserModel()
            {
                UID = x.Key
            });
            foreach (var item in list)
            {
                if (!await communityUserRepo.ExistsAsync(x => x.UID == item.UID && x.MallID == request.Mallid))
                {
                    await communityUserRepo.InsertAsync(new CommunityUser()
                    {
                        UID = item.UID,
                        MallID = request.Mallid,
                        Status = UserStatus.Normal
                    });
                }
            }
            #endregion
            #region  更新用户信息
            //之前的旧数据没有存储发布人的手机号和会员卡号
            var userlist = await communityUserRepo.AggregateAsync(filter: Builders<CommunityUser>.Filter.Where(x => x.MallID == request.Mallid), id: x => x.UID, group: x => new HandleUserModel()
            {
                UID = x.Key
            });
            var idList = userlist.Select(x => x.UID).Distinct().ToList();
            var resList = GetGroupList(idList, request.Mallid, 3);
            foreach (var item in resList)
            {
                #region 获取更新数据
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest() { GetList = item });
                if (userRes.Code == 1 && userRes.Data != null && userRes.Data != null)
                {
                    foreach (var userItem in userRes.Data.UserBatchDic)
                    {

                        try
                        {
                            var uid = Int64.Parse(userItem.Key);
                            var userInfo = userItem.Value;
                            if (userInfo != null)
                            {
                                await communityUserRepo.UpdateManyAsync(x => x.UID == uid, Builders<CommunityUser>.Update.Set(x => x.Mobile, userInfo.Mobile).Set(x => x.CardNo, userInfo.CardNo).Set(x => x.NickName, userInfo.NickName).Set(x => x.UserAvatar, userInfo.Avatar));
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
                #endregion
            }
            #endregion
            return new ResponseModel();
        }
        /// <summary>
        /// 添加用户
        /// </summary>
        public static void AddUser(CommunityUser user)
        {
            Task.Run(async () =>
            {
                if (user.UID <= 0)
                {
                    return;
                }
                //获取用户
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest()
                {
                    UID = user.UID,
                    MallID = user.MallID
                });
                if (userRes.Code != 1)
                {
                    return;
                }
                user.UserAvatar = userRes.Data.Avatar;
                user.NickName = userRes.Data.NickName;
                user.Mobile = userRes.Data.Mobile;
                user.CardNo = userRes.Data.CardNo;
                var oldUser = await communityUserRepo.GetAsync(x => x.UID == user.UID && x.MallID == user.MallID&& x.Type != CommunityContentType.OA_PGC && x.Type != CommunityContentType.PGC , readPreference: ReadPreference.Primary);
                if (oldUser == null)
                {
                    user.Status = UserStatus.Normal;
                    user.CreateTime = DateTime.Now;
                    user.UpdateTime = DateTime.Now;
                    await communityUserRepo.InsertAsync(user);
                    return;
                }
                UpdateDefinition<CommunityUser> update = Builders<CommunityUser>.Update.Set(x => x.NickName, user.NickName).Set(x => x.Mobile, user.Mobile).Set(x => x.UserAvatar, user.UserAvatar).Set(x => x.CardNo, user.CardNo);
                if (user.JoinCircles != null && user.JoinCircles.Count == 1)
                {
                    var circle = oldUser.JoinCircles.Find(x => x.ID == user.JoinCircles[0].ID);
                    if (circle != null)
                    {
                        circle.Name = user.JoinCircles[0].Name;
                    }
                    else
                    {

                        oldUser.JoinCircles.Add(user.JoinCircles[0]);
                    }
                    update = update.Set(x => x.JoinCircles, oldUser.JoinCircles);
                }
                if (user.JoinTopics != null && user.JoinTopics.Count == 1)
                {
                    var topic = oldUser.JoinTopics.Find(x => x.ID == user.JoinTopics[0].ID);
                    if (topic != null)
                    {
                        topic.Name = user.JoinTopics[0].Name;
                    }
                    else
                    {

                        oldUser.JoinTopics.Add(user.JoinTopics[0]);
                    }
                    update = update.Set(x => x.JoinTopics, oldUser.JoinTopics);
                }
                update.Set(x => x.Type, CommunityContentType.UGC);
                await communityUserRepo.FindOneAndUpdateAsync(x => x.UID == user.UID && x.MallID == user.MallID&&x.Type!=CommunityContentType.OA_PGC&&x.Type!=CommunityContentType.PGC, update);

            });

        }

        /// <summary>
        ///验证用户
        ///code  :20001
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> CheckCommunityUser(BaseMallIdUIDRequest request)
        {
            if (await communityUserRepo.ExistsAsync(x => x.UID == request.UID && x.MallID == request.Mallid && x.Status == UserStatus.Freezed))
            {
                return new ResponseModel()
                {
                    Code = 20001,
                    Message = "该用户在社群板块没有操作权限"
                };
            }
            else
            {

                return new ResponseModel()
                {
                    Code = 1,
                };
            }
        }
        #endregion
        #region  分享相关
        /// <summary>
        /// 获取分享数据
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel<ShareModel>> GetShareContent(BaseMallIdRequest request, long UID)
        {
            var resultData = new ShareModel();
            var config = await communityConfigRepo.GetAsync(x => x.MallID == request.Mallid);
            if (config != null && config.ShareContent != null)
            {
                resultData.Title = config.ShareContent.Title;
                resultData.Photo = config.ShareContent.Photo;
                if (UID > 0)
                { //有用户
                  //获取用户
                    var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest()
                    {
                        UID = UID,
                        MallID = request.Mallid
                    });
                    if (userRes.Code == 1 && userRes.Data != null && userRes.Data != null)
                    {
                        resultData.NickName = userRes.Data.NickName;
                        resultData.UserName = userRes.Data.UserName;
                    }
                }
            }
            return new ResponseModel<ShareModel>()
            {
                Data = resultData
            };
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
                var config = await communityConfigRepo.GetAsync(x => x.MallID == content.MallID);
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
                        else
                        {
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
                                await communityConfigRepo.FindOneAndUpdateAsync(e => e.ID == config.ID, Builders<CommunityConfig>.Update.Inc(e => e.CouponRuleList[i].RemainCount, -item.RewardCount));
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
        public static async Task RewardBonusBByJoinTopic(CommunityContent content)
        {
            if (content.AuditStatus != AuditStatus.AuditYes)
            {
                return;
            }
            var config = await communityConfigRepo.GetAsync(x => x.MallID == content.MallID);
            #region 参与官方话题
            if (content.TopicID > 0 && config != null && config.RewardRule != null && config.RewardRule.IsRewardByJoinTopic && config.RewardRule.RewardByJoinTopic != null && config.RewardRule.RewardByJoinTopic.RewardBonus > 0)
            {
                var startTime = DateTime.Now.Date;
                var endTime = startTime.AddDays(1);
                var rewardByJoinTopic = config.RewardRule.RewardByJoinTopic;
                if (config.RewardAllBonusLimit.HasValue && config.RewardAllBonusLimit != 0)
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
        /// 加入圈子奖励
        /// </summary>
        /// <returns></returns>
        public static async Task RewardBonusByJoinCircle(CircleJoinRecord record)
        {
            var config = await communityConfigRepo.GetAsync(x => x.MallID == record.MallID);
            if (config != null && config.RewardRule != null && config.RewardRule.IsRewardByJoinCircle && config.RewardRule.RewardByJoinCircle != null && config.RewardRule.RewardByJoinCircle.RewardBonus > 0)
            {
                var rewardByJoinCircle = config.RewardRule.RewardByJoinCircle;
                var startTime = DateTime.Now.Date;
                var endTime = startTime.AddDays(1);
                if (await communityRewardRecordRepo.ExistsAsync(x => x.BusinessType == RewardBusinessType.JoinCircle && x.RewardStatus == RewardStatus.Success && x.UID == record.UID && x.BusinessID == record.CircleID.ToString(), readPreference: ReadPreference.Primary))
                {
                    return;
                }
                if (config.RewardAllBonusLimit.HasValue && config.RewardAllBonusLimit != 0)
                {
                    var rewardBonus = await communityRewardRecordRepo.GetListAsync(x => x.RewardStatus == RewardStatus.Success
                    && x.UID == record.UID && x.RewardTime >= startTime && x.RewardTime < endTime, readPreference: ReadPreference.Primary);
                    if (rewardBonus.Sum(x => x.RewardBonus) >= config.RewardAllBonusLimit)
                    {
                        return;
                    }
                }
                if (rewardByJoinCircle.RewardLimit.HasValue && rewardByJoinCircle.RewardLimit != 0)
                {

                    var rewardCount = await communityRewardRecordRepo.CountAsync(x => x.BusinessType == RewardBusinessType.JoinCircle && x.RewardStatus == RewardStatus.Success && x.UID == record.UID, readPreference: ReadPreference.Primary);
                    if (rewardCount >= rewardByJoinCircle.RewardLimit)
                    {
                        return;
                    }
                }
                var rewardLog = new CommunityRewardRecord
                {
                    MallID = record.MallID,
                    UID = record.UID,
                    RewardType = Enum.RewardType.Bonus,
                    BusinessID = record.CircleID.ToString(),
                    BusinessType = RewardBusinessType.JoinCircle,
                    RewardBonus = rewardByJoinCircle.RewardBonus,
                    RewardTime = DateTime.Now,
                    RewardStatus = RewardStatus.NotReward,
                };
                await RewardBonus(rewardLog);
            }
        }

        /// <summary>
        /// 被点赞
        /// </summary>
        /// <returns></returns>
        public static async Task RewardBonusByLiked(CommunityLikeRecord record)
        {
            var startTime = DateTime.Now.Date;
            var endTime = startTime.AddDays(1);
            var config = await communityConfigRepo.GetAsync(x => x.MallID == record.MallID);
            if (config != null && config.RewardRule != null && config.RewardRule.IsRewardByLiked && config.RewardRule.RewardByLiked != null && config.RewardRule.RewardByLiked.RewardBonus > 0)
            {
                var rewardByLiked = config.RewardRule.RewardByLiked;
                var content = await communityContentRepo.GetAsync(x => x.ID == long.Parse(record.BusinessID));
                if (!content.FirstLaunchTime.HasValue || content.FirstLaunchTime == null)
                {
                    return;
                }
                //if (rewardByLiked.TimeLimit.HasValue&& rewardByLiked.TimeLimit!=0&& content.FirstLaunchTime.Value.AddSeconds(Double.Parse(rewardByLiked.TimeLimit.Value.ToString())) < DateTime.Now) {
                //    return;
                //}
                var rewardRecord = await communityRewardRecordRepo.GetListAsync(filter: Builders<CommunityRewardRecord>.Filter.Where(x => x.BusinessType == RewardBusinessType.Liked && x.RewardStatus == RewardStatus.Success && x.BusinessID == content.ID.ToString() && x.RewardTime >= startTime && x.RewardTime < endTime), projection: Builders<CommunityRewardRecord>.Projection.Include(x => x.SubBusinessID), readPreference: ReadPreference.Primary);
                if (rewardByLiked.RewardLimit.HasValue && rewardByLiked.RewardLimit != 0)
                {
                    // var rewardCount = await communityRewardRecordRepo.CountAsync(x => x.BusinessType == RewardBusinessType.Liked && x.RewardStatus == RewardStatus.Success && x.BusinessID == content.ID.ToString() && x.RewardTime >= startTime && x.RewardTime < endTime, readPreference: ReadPreference.Primary);
                    if ((rewardRecord?.Count ?? 0) >= rewardByLiked.RewardLimit)
                    {
                        return;
                    }
                }
                if (config.RewardAllBonusLimit.HasValue && config.RewardAllBonusLimit != 0)
                {
                    var rewardBonus = await communityRewardRecordRepo.GetListAsync(x => x.RewardStatus == RewardStatus.Success
                    && x.UID == record.UID && x.RewardTime >= startTime && x.RewardTime < endTime, readPreference: ReadPreference.Primary);
                    if (rewardBonus.Sum(x => x.RewardBonus) >= config.RewardAllBonusLimit)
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
                if (rewardByLiked.TimeLimit.HasValue && rewardByLiked.TimeLimit != 0)
                {
                    var recordEndTime = content.FirstLaunchTime.Value.AddSeconds(Double.Parse(rewardByLiked.TimeLimit.Value.ToString()));
                    uidList = (await communityLikeRecordRepo.GetListAsync(x =>
       x.BusinessID == content.ID.ToString()
            && x.BusinessType == BusinessType.CommunityContent && !rewarduIdList.Contains(x.UID)
            && x.CreateTime < recordEndTime)).Select(x => x.UID).ToList();
                }
                else
                {
                    uidList = (await communityLikeRecordRepo.GetListAsync(x =>
                x.BusinessID == content.ID.ToString() && !rewarduIds.Contains(x.UID + ",")
                     && x.BusinessType == BusinessType.CommunityContent)).Select(x => x.UID).ToList();
                }
                var groupList = new List<List<long>>();
                var groupItemList = new List<long>();
                foreach (var item in uidList ?? new List<long>())
                {
                    groupItemList.Add(item);
                    if (groupItemList.Count == rewardByLiked.CumulativeNumber)
                    {
                        groupList.Add(groupItemList);
                        groupItemList = new List<long>();
                    }
                }
                foreach (var item in groupList)
                {
                    var rewardLog = new CommunityRewardRecord
                    {
                        MallID = record.MallID,
                        UID = content.UID,
                        RewardType = Enum.RewardType.Bonus,
                        BusinessID = content.ID.ToString(),
                        SubBusinessID = String.Join(",", item),
                        BusinessType = RewardBusinessType.Liked,
                        RewardBonus = rewardByLiked.RewardBonus,
                        RewardTime = DateTime.Now,
                        RewardStatus = RewardStatus.NotReward,
                    };
                    await RewardBonus(rewardLog);
                }
            }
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
            var config = await communityConfigRepo.GetAsync(x => x.MallID == record.MallID);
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
            var config = await communityConfigRepo.GetAsync(x => x.MallID == record.MallID);
            #region 被评论奖励
            if (config != null && config.RewardRule != null && config.RewardRule.IsRewardByCommented && config.RewardRule.RewardByCommented != null && config.RewardRule.RewardByCommented.RewardBonus > 0)
            {
                var rewardByCommented = config.RewardRule.RewardByCommented;
                var content = await communityContentRepo.GetAsync(x => x.ID == record.CommunityContentID);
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
                    uidList = (await communityContentCommentRepo.GetListAsync(x =>
           x.CommunityContentID == content.ID && x.AuditStatus == AuditStatus.AuditYes
                && !rewarduIdList.Contains(x.UID)
                && x.CreateTime < recordEndTime)).Select(x => x.UID).ToList();
                }
                else
                {
                    uidList = (await communityContentCommentRepo.GetListAsync(x =>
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

            var extConfig = await communityExtentionConfigRepo.GetAsync(x => x.MallID == mallId);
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
        #region 获取当前登录人发布的帖子
        /// <summary>
        ///获取我的文章
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<PublishContentModel>>> GetPublishContentList(PublishContentListRequest request, long userId)
        {
            var contents = await communityContentRepo.GetCommunityContents(request.Mallid, request.PageIndex, request.PageSize, userId);
            var resultData = contents.Select(item => new PublishContentModel
            {
                ID = item.ID,
                OriginalPhoto = (item.Pictures != null && item.Pictures.Count > 0) ? item.Pictures[0] : item.OriginalPhoto,
                Content = item.Content,
                Title = item.Title,
                AuditStatus = item.AuditStatus,
                LikeCount = item.LikeCount + item.BaseLikeCount,
                CommentCount = item.CommentCount,
            }).ToList();
            return new ResponseModel<List<PublishContentModel>>()
            {
                Data = resultData
            };
        }
        #endregion
        #region 获取我的赞
        /// <summary>
        ///获取我的赞列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static async Task<LikeContentListResponse> GetListContentList(LikeContentListRequest request, long userId)
        {
            var likeRecords = await communityLikeRecordRepo.GetLikeContentIds(request.Mallid, userId, request.PageIndex, request.PageSize, request.LastDataId);
            if (likeRecords == null || likeRecords.Count <= 0) {
                return new LikeContentListResponse()
                {
                    Data = new List<ListContentModel>()
                };
            }
            List<ListContentModel> result = new List<ListContentModel>();
            var contentsId = likeRecords?.Select(x => long.Parse(x.BusinessID))?.ToList();
            var contents = await communityContentRepo.GetCommunityContents(request.Mallid, request.PageIndex, request.PageSize, 0, 0, 0, null, 0, false, contentsId);
            #region  处理主理人
            //获取主理人uis
            var UIDs = contents.Where(x => x.Type != CommunityContentType.OA_PGC).Select(x => x.UID).Distinct().ToList();

            var contentIds = contents.Select(x => x.ID.ToString()).ToList();

            var ownerUIDs = (await communityOwnerRepo.GetListAsync(x => UIDs.Contains(x.UID) && x.MallID == request.Mallid && x.Status == UserStatus.Normal && !x.IsDel)).Select(x => x.UID).ToList() ?? new List<long>();

            #endregion 
            foreach (var record in likeRecords)
            {
                request.LastDataId = record.ID;
                var content = contents.FirstOrDefault(x => x.ID == long.Parse(record.BusinessID));
                if (content != null)
                {
                    result.Add(new ListContentModel
                    {
                        ID = content.ID,
                        NickName = content.Type == CommunityContentType.OA_PGC ? content.ShopName : content.NickName,
                        UserAvatar = content.Type == CommunityContentType.OA_PGC ? (String.IsNullOrEmpty(content.ShopLogo) ? content.ShopPhoto : content.ShopLogo) : content.UserAvatar,
                        CircleName = content.CircleName,
                        TopicName = content.TopicName,
                        ShopName = content.ShopName,
                        OriginalPhoto = (content.Pictures != null && content.Pictures.Count > 0) ? content.Pictures[0] : content.OriginalPhoto,
                        Content = content.Content,
                        IsOwnerPublish = content.Type == CommunityContentType.OA_PGC ? false : ownerUIDs.Exists(x => x == content.UID),
                        LikeCount = content.LikeCount + content.BaseLikeCount,
                        IsLike = true,
                        Title = content.Title,
                        UID = content.Type == CommunityContentType.OA_PGC ? content.ShopID : content.UID,
                        Type = content.Type,
                        DataId = record.ID
                    }) ;
                }
            }
            if (request.LastDataId.HasValue)
            {
                if (result.Count < request.PageSize&& likeRecords.Count >= request.PageSize)
                {
                    request.PageSize = request.PageSize - result.Count;
                    var res=await GetListContentList(request, userId);
                    if (res.Data!=null&&res.Data.Count>0) {
                        result.AddRange(res.Data);
                    }
                }
            }
            return new LikeContentListResponse()
            {
                Data= result
            };
        }
        #endregion

        #region 获取社群用户详情
        /// <summary>
        /// 获取社群用户详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CommunityUserResponse> GetCommunityUser(CommunityUserRequest request)
        {
            CommunityUserModel result = new CommunityUserModel() {
                UID = request.CommunityUserID,
                Type = request.Type,
                LikeCount = 0
           };
            var filter = Builders<CommunityUser>.Filter.Where(x => x.MallID == request.Mallid && x.UID == request.CommunityUserID);
            if (request.Type == CommunityContentType.UGC)
            {
                filter = Builders<CommunityUser>.Filter.And(filter, Builders<CommunityUser>.Filter.Where(
                    x => x.Type != CommunityContentType.PGC && x.Type != CommunityContentType.OA_PGC));
            }
            else
            {
                filter = Builders<CommunityUser>.Filter.And(filter, Builders<CommunityUser>.Filter.Where(x => x.Type == request.Type));
            }
            var user = await communityUserRepo.GetAsync(filter, readPreference: ReadPreference.Primary);
            if (user!=null) {
                result.UID = user.UID;
                result.NickName = user.NickName;
                result.UserAvatar = user.UserAvatar;
                result.LikeCount = user.LikeCount;
            }
            if (request.Type == CommunityContentType.UGC)
            {
                //获取用户
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = request.Mallid, UID = request.CommunityUserID });
                if (userRes.Code != 1)
                {
                    return new CommunityUserResponse()
                    {
                        Code = userRes.Code,
                        Message = userRes.Message
                    };
                }
                result.NickName = userRes.Data.NickName;
                result.UserAvatar = userRes.Data.Avatar;
            }
            else if (request.Type == CommunityContentType.OA_PGC)
            {
                //获取商户
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                {
                    ShopID = request.CommunityUserID,
                    MallID = request.Mallid
                });
                if (shopRes.Code != 1)
                {
                    return new CommunityUserResponse()
                    {
                        Code = shopRes.Code,
                        Message = shopRes.Message
                    };
                }
                result.NickName = shopRes.Data.ShopName;
                result.UserAvatar = string.IsNullOrEmpty(shopRes.Data.Logo)? shopRes.Data.Phone:shopRes.Data.Logo;
            }
            else if(user==null)
            {
                return new CommunityUserResponse()
                {
                    Code = 0,
                    Message = "未查询到用户"
                };
            }
            return new CommunityUserResponse()
            {
                Data=result
            };
        }
        #endregion
    }
}
