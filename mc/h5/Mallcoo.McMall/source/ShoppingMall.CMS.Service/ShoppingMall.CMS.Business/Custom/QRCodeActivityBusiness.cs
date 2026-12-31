using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 酒鬼酒私定二维码 活动
    /// </summary>
    public class QRCodeActivityBusiness
    {
        #region GetInstance

        private static Lazy<QRCodeActivityBusiness> _instance = new Lazy<QRCodeActivityBusiness>(() => new QRCodeActivityBusiness());
        public static QRCodeActivityBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region repo

        /// <summary>
        /// 酒鬼酒私定二维码 活动
        /// </summary>
        QRCodeActivityRepository qRCodeActivityRep => RepositoryContainer.Resolve<QRCodeActivityRepository>();

        /// <summary>
        /// 酒鬼酒私定二维码 活动 Item
        /// </summary>
        QRCodeActivityItemRepository cQRCodeActivityItemRep => RepositoryContainer.Resolve<QRCodeActivityItemRepository>();
        #endregion

        /// <summary>
        /// 获取二维码活动列表
        /// </summary>
        /// <param name="request"></param>

        public PageResult<List<GetQRCodeActivityDto>> GetPageList(QRCodeActivityRequest request)
        {
            var result = new PageResult<List<GetQRCodeActivityDto>>();
            result.Data = new List<GetQRCodeActivityDto>();

            Tuple<List<QRCodeActivity>, int> tuple = GetQRCodeActivity(request);
            result.Count = tuple.Item2;
            if (result.Count == 0) { return result; }
            var actIds = tuple.Item1.Select(x => x.ID).ToList();
            List<QRCodeActivityItem> activityItemList = GetQRCodeActivityItem(request.MallID, actIds);
            var couponExpDateDict = GetCouponExpDate(activityItemList);
            foreach (var act in tuple.Item1)
            {
                var item = activityItemList.FirstOrDefault(x => x.QRCodeActivityID == act.ID);
                if (item == null) { continue; }
                var expDate = "";
                if (couponExpDateDict.ContainsKey(item.CouponID))
                {
                    expDate = couponExpDateDict[item.CouponID];
                }
                result.Data.Add(new GetQRCodeActivityDto
                {
                    ID = act.ID,
                    StartTime = act.StartTime,
                    EndTime = act.EndTime,
                    Name = act.Name,
                    IsOnline = act.IsOnline,
                    BatchNum = act.BatchNum,
                    CouponCode = item.CouponCode,
                    CouponName = item.CouponName,
                    CouponTypeDesc = item.CouponTypeDesc,
                    StockCount = item.StockCount,
                    StockOverCount = item.StockOverCount,
                    CouponYXQ = expDate,
                });
            }
            return result;
        }

        private Dictionary<long, string> GetCouponExpDate(List<QRCodeActivityItem> list)
        {
            var cvrSearchList = list.Select(o => new Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRSearch
            {
                MallID = o.MallID,
                CVRID = o.CouponID
            }).ToList();
            if (cvrSearchList != null && cvrSearchList.Count > 0)
            {
                var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDs(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRByMallIDAndIDsParam { CVRSearchList = cvrSearchList });
                if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    if (couponResponse.Data.CVRModelList != null && couponResponse.Data.CVRModelList.Count > 0)
                    {
                        return couponResponse.Data.CVRModelList.ToDictionary(x => x.CVRID, x => x.ExpDate);
                    }
                }
            }
            return new Dictionary<long, string>();
        }

        /// <summary>
        /// 获取二维码活动 券相关信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actIds"></param>
        /// <returns></returns>
        private List<QRCodeActivityItem> GetQRCodeActivityItem(long mallID, List<long> actIds)
        {
            var filter = QRCodeActivityItemRepository.Filter.Where(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && actIds.Contains(x.QRCodeActivityID));
            var project = QRCodeActivityItemRepository.Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                 .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.Status);
            return cQRCodeActivityItemRep.GetList(filter: filter, projection: project);
        }

        /// <summary>
        ///  分页获取 二维码活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Tuple<List<QRCodeActivity>, int> GetQRCodeActivity(QRCodeActivityRequest request)
        {
            var filter = QRCodeActivityRepository.Filter.Where(x => x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                filter = QRCodeActivityRepository.Filter.And(filter, QRCodeActivityRepository.Filter.Where(x => x.Name.Contains(request.Name)));
            }
            if (!string.IsNullOrWhiteSpace(request.BatchNum))
            {
                filter = QRCodeActivityRepository.Filter.And(filter, QRCodeActivityRepository.Filter.Where(x => x.BatchNum == request.BatchNum));
            }
            if (request.IsOnline.HasValue)
            {
                filter = QRCodeActivityRepository.Filter.And(filter, QRCodeActivityRepository.Filter.Where(x => x.IsOnline == request.IsOnline.Value));
            }
            long count = qRCodeActivityRep.Count(filter: filter);
            var sort = QRCodeActivityRepository.Sort.Descending(x => x.ID);
            var project = QRCodeActivityRepository.Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                 .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.Status);
            var list = qRCodeActivityRep.GetList(filter: filter, projection: project, sort: sort, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);

            return new Tuple<List<QRCodeActivity>, int>(list, (int)count);
        }

        /// <summary>
        /// 保存 私定二维码活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result SaveQRCodeActivity(SaveQRCodeActivityRequest request, CMSUserSModel user)
        {
            var result = new Result();
            Result<QRCodeActivity> res = CheckRequest(request);
            if (res.Code != CodeEnum.Success)
            {
                result.SetError(res.Message);
                return result;
            }
            QRCodeActivity act = res.Data;
            if (act == null) { act = new QRCodeActivity(); }
            if (request.ID == 0)
            {
                return AddActivity(act, request, user);
            }
            else
            {
                return UpdateActivity(act, request, user);
            }
        }

        /// <summary>
        /// 更新活动
        /// </summary>
        /// <param name="act"></param>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private Result UpdateActivity(QRCodeActivity act, SaveQRCodeActivityRequest request, CMSUserSModel user)
        {
            var result = new Result();
            var qRCodeActivityItem = cQRCodeActivityItemRep.Get(x => x.QRCodeActivityID == request.ID && x.CouponID == request.CouponID);
            if (qRCodeActivityItem == null)
            {
                result.SetError("未找到券信息");
                return result;
            }
            var updStock = (int)(request.StockCount - qRCodeActivityItem.StockCount);
            if (updStock < 0 && updStock + qRCodeActivityItem.StockOverCount < 0)
            {
                result.SetError("调整投放库存调整不能低于可用库存");
                return result;
            }
            qRCodeActivityRep.UpdateOne(x => x.ID == act.ID, x => x.Set(t => t.Name, request.Name)
             .Set(t => t.StartTime, request.StartTime).Set(t => t.EndTime, request.EndTime).Set(t => t.Desc, request.Desc)
             .Set(t => t.BatchNum, request.BatchNum).Set(t => t.UpdateTime, DateTime.Now)
             .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            //券的投放库存没有调整 则不需要更新
            if (qRCodeActivityItem.StockCount == request.StockCount)
            {
                return result;
            }
            var putInParams = new List<PutInCouponEntity>();
            var putInParam = new PutInCouponEntity
            {
                ID = qRCodeActivityItem.PutInID,
                CardVoucherRuleID = request.CouponID,
                Type = (Mc.CouponCenter.Enum.CardVoucherType)request.CouponType,
                PutInChannelID = 25,
                StoreCount = updStock,
                IsEPMaxGetInfinite = false,//是否开启每人无限领取
                IsEDMaxGetInfinite = false,//是否开启每日无限领取
                IsEPEDMaxGetInfinite = false,//否开启每人每日无限领取
                ThirdPartyID = act.ID,//活动ID，作为一级ID
                ThirdPartyName = act.ID.ToString(),//商品ID
                ThirdPartyItemID = qRCodeActivityItem.ID,//规格ID+CVRID，作为二级ID
            };
            putInParams.Add(putInParam);
            var res = PutInCoupon(act.MallID, user.ID, user.Name, null, putInParams, null);
            if (res.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.SetError(res.Message);
                return result;
            }
            string key = $"{act.ID}{qRCodeActivityItem.ID}";
            var putInID = res.Data.ItemResult[key].PutInID;
            cQRCodeActivityItemRep.UpdateOne(x => x.ID == qRCodeActivityItem.ID, x => x
             .Inc(t => t.StockOverCount, updStock).Inc(t => t.StockCount, updStock).Set(t => t.PutInID, putInID)
             .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));

            return result;
        }

        /// <summary>
        /// 新增私定二维码活动
        /// </summary>
        /// <param name="act"></param>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private Result AddActivity(QRCodeActivity act, SaveQRCodeActivityRequest request, CMSUserSModel user)
        {
            var result = new Result();
            act.Name = request.Name;
            act.MallID = request.MallID;
            act.StartTime = request.StartTime;
            act.EndTime = request.EndTime;
            act.BatchNum = request.BatchNum;
            act.Desc = request.Desc;
            act.Creator = user.Name;
            act.CreatorID = user.ID;
            act.Updator = user.Name;
            act.UpdatorID = user.ID;
            act.Status = request.StockCount > 0 ? Mallcoo.Lib.Enum.Status.Freezed : Mallcoo.Lib.Enum.Status.Normal;
            qRCodeActivityRep.Insert(act);
            QRCodeActivityItem actItem = new QRCodeActivityItem();
            actItem.QRCodeActivityID = act.ID;
            actItem.MallID = request.MallID;
            actItem.CouponCode = request.CouponCode;
            actItem.CouponID = request.CouponID;
            actItem.CouponName = request.CouponName;
            actItem.CouponType = request.CouponType;
            actItem.CouponTypeDesc = request.CouponTypeDesc;
            actItem.StockCount = request.StockCount;
            actItem.StockOverCount = request.StockCount;
            actItem.Creator = user.Name;
            actItem.CreatorID = user.ID;
            actItem.Updator = user.Name;
            actItem.UpdatorID = user.ID;
            actItem.Status = request.StockCount > 0 ? Mallcoo.Lib.Enum.Status.Freezed : Mallcoo.Lib.Enum.Status.Normal;
            cQRCodeActivityItemRep.Insert(actItem);
            if (request.StockCount <= 0) { return result; }
            var putInParams = new List<PutInCouponEntity>();
            var putInParam = new PutInCouponEntity
            {
                ID = 0,
                CardVoucherRuleID = request.CouponID,
                Type = (Mc.CouponCenter.Enum.CardVoucherType)request.CouponType,
                PutInChannelID = 25,
                StoreCount = (int)request.StockCount,
                IsEPMaxGetInfinite = false,//是否开启每人无限领取
                IsEDMaxGetInfinite = false,//是否开启每日无限领取
                IsEPEDMaxGetInfinite = false,//否开启每人每日无限领取
                ThirdPartyID = act.ID,//活动ID，作为一级ID
                ThirdPartyName = act.ID.ToString(),//商品ID
                ThirdPartyItemID = actItem.ID,//规格ID+CVRID，作为二级ID
            };
            putInParams.Add(putInParam);
            var res = PutInCoupon(act.MallID, user.ID, user.Name, putInParams, null, null);
            ///如投放失败则删除保存的数据
            if (res.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.SetError(res.Message);
                qRCodeActivityRep.DeleteOne(x => x.ID == act.ID && x.Status == Mallcoo.Lib.Enum.Status.Freezed);
                cQRCodeActivityItemRep.DeleteOne(x => x.ID == actItem.ID && x.Status == Mallcoo.Lib.Enum.Status.Freezed);
                return result;
            }
            string key = $"{act.ID}{actItem.ID}";
            actItem.PutInID = res.Data.ItemResult[key].PutInID;
            qRCodeActivityRep.UpdateOne(x => x.ID == act.ID, x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Normal));
            cQRCodeActivityItemRep.UpdateOne(x => x.ID == actItem.ID, x => x
            .Set(t => t.Status, Mallcoo.Lib.Enum.Status.Normal).Set(t => t.PutInID, actItem.PutInID));
            return result;
        }

        /// <summary>
        /// 券投放
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <param name="addPutInCoupon"></param>
        /// <param name="updatePutInCoupon"></param>
        /// <param name="deletePutInCoupon"></param>
        /// <returns></returns>
        private APIResponse<PutInCouponBatchModel> PutInCoupon(long mallID, long userID, string userName, List<PutInCouponEntity> addPutInCoupon, List<PutInCouponEntity> updatePutInCoupon, List<PutInCouponEntity> deletePutInCoupon)
        {
            return Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(new PutInCouponsParam
            {
                AddPutInCoupon = addPutInCoupon ?? new List<PutInCouponEntity>(),
                UpdatePutInCoupon = updatePutInCoupon ?? new List<PutInCouponEntity>(),
                DeletePutInCoupon = deletePutInCoupon ?? new List<PutInCouponEntity>(),
                MallID = mallID,
                ShopID = 0,
                UserID = userID,
                UserName = userName,

            });
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result<QRCodeActivity> CheckRequest(SaveQRCodeActivityRequest request)
        {
            var result = new Result<QRCodeActivity>();
            if (request.MallID <= 10000 || request.StartTime == default(DateTime) || request.EndTime == default(DateTime) || string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.BatchNum))
            {
                result.SetError("私定二维码活动参数错误");
                return result;
            }
            if (request.CouponID <= 0 || request.CouponType <= 0 || string.IsNullOrWhiteSpace(request.CouponCode) || string.IsNullOrWhiteSpace(request.CouponName) || string.IsNullOrWhiteSpace(request.CouponTypeDesc))
            {
                result.SetError("请选择券");
                return result;
            }
            if (request.Name.Trim().Length > 20)
            {
                result.SetError("规则名称仅限20个字");
                return result;

            }
            if (request.StockCount < 0) { request.StockCount = 0; }
            if (request.StartTime >= request.EndTime)
            {
                result.SetError("券投放有效期开始时间不能大于结束时间");
                return result;
            }
            long count = qRCodeActivityRep.Count(x => x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal
            && x.ID != request.ID && x.StartTime <= request.EndTime && x.EndTime >= request.StartTime);
            if (count > 0) {
                result.SetError("券投放有效期时间不能重叠");
                return result;
            }
            if (request.ID > 0)
            {
                result.Data = qRCodeActivityRep.Get(request.ID);
                if (result.Data == null)
                {
                    result.SetError("参数错误");
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 更新二维码规则活动上下线
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isOnline"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdateOnline(QRCodeUpdateRequest request, bool isOnline, CMSUserSModel user)
        {
            var result = new Result();
            var act = qRCodeActivityRep.Get(x => x.MallID == request.MallID && x.ID == request.ActID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (act == null)
            {
                result.SetError("未找到对应的二维码规则");
                return result;
            }
            if (act.IsOnline == isOnline)
            {
                result.SetError($"当前已{(act.IsOnline ? "已上线" : "已下线")}");
                return result;
            }
            qRCodeActivityRep.UpdateOne(x => x.ID == request.ActID, x => x.Set(t => t.IsOnline, isOnline).Set(t => t.UpdateTime, DateTime.Now)
                  .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            return result;
        }

        /// <summary>
        /// 获取活动信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public Result<GetQRActivityDto> GetActivity(long mallID, long actID)
        {
            var result = new Result<GetQRActivityDto>();
            result.Data = new GetQRActivityDto();
            var act = qRCodeActivityRep.Get(x => x.MallID == mallID && x.ID == actID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (act == null)
            {
                result.SetError("未找到对应的二维码规则");
                return result;
            }
            result.Data.ID = act.ID;
            result.Data.Name = act.Name;
            result.Data.StartTime = act.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
            result.Data.EndTime = act.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
            result.Data.Desc = act.Desc;
            result.Data.BatchNum = act.BatchNum;
            var item = GetQRCodeActivityItem(mallID, new List<long>() { act.ID }).FirstOrDefault();
            result.Data.CouponName = item.CouponName;
            result.Data.CouponID = item.CouponID;
            result.Data.CouponType = item.CouponType;
            result.Data.CouponTypeDesc = item.CouponTypeDesc;
            result.Data.CouponCode = item.CouponCode;
            result.Data.Stock = 0;
            result.Data.StockCount = item.StockCount;
            result.Data.StockOverCount = item.StockOverCount;
            List<CVRSearch> cvrSearchList = new List<CVRSearch> { new CVRSearch { MallID = mallID, CVRID = item.CouponID } };
            if (cvrSearchList != null && cvrSearchList.Count > 0)
            {
                var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDs(new CVRByMallIDAndIDsParam { CVRSearchList = cvrSearchList });
                if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    var coupon = couponResponse.Data.CVRModelList?.FirstOrDefault(x => x.CVRID == item.CouponID) ?? new CVRByMallIDAndIDs();
                    result.Data.Stock = coupon.StoreOverCount;
                    result.Data.CouponYXQ = coupon.ExpDate;
                }
                else
                {
                    result.SetError("获取券信息失败：" + couponResponse.Message);
                    return result;
                }
            }
            var couponExpDict = GetCouponExpDate(new List<QRCodeActivityItem> { item });
            if (couponExpDict.ContainsKey(item.CouponID))
            {
                result.Data.CouponYXQ = couponExpDict[item.CouponID];
            }
            return result;
        }
    }
}
