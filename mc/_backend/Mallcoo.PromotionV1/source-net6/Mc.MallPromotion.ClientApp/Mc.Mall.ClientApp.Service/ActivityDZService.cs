using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;
using PromotionOrder = Mc.Mall.ClientApp.ActivityEntity.PromotionOrder;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 活动定制需求业务
    /// </summary>
    public class ActivityDZService
    {
        #region 仓储与构造
        /// <summary>
        /// 活动订单
        /// </summary>
        private readonly PromotionOrderRepo orderRepo;
        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly PromotionRepo activityRepo;
        /// <summary>
        /// 场次
        /// </summary>
        private readonly PromotionSessionRepo sessionRep;
        /// <summary>
        /// 分类
        /// </summary>
        private readonly PromotionCategoryRepo categoryRepo;
        /// <summary>
        /// 活动报名记录
        /// </summary>
        private readonly PromotionSignRepo signRepo;
        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="orderRepo"></param>
        /// <param name="activityRepo"></param>
        /// <param name="sessionRep"></param>
        /// <param name="categoryRepo"></param>
        /// <param name="signRepo"></param>
        public ActivityDZService(PromotionOrderRepo orderRepo, PromotionRepo activityRepo, PromotionSessionRepo sessionRep,
            PromotionCategoryRepo categoryRepo, PromotionSignRepo signRepo)
        {
            this.orderRepo = orderRepo;
            this.activityRepo = activityRepo;
            this.sessionRep = sessionRep;
            this.categoryRepo = categoryRepo;
            this.signRepo = signRepo;
        }
        #endregion


        #region 根据分类id
        /// <summary>
        /// 根据分类id
        /// </summary>
        /// <param name="request">入参</param>
        /// <param name="userId">用户ID</param>
        /// <param name="minutus">过期时间</param>
        /// <returns></returns>
        public async Task<ActivitySignListResponse> GetSignOrderList(ActivityOrderDZReqeust request, long userId, int minutus)
        {
            var result = new ActivitySignListResponse();
            #region 参数判断
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.MallID < 1 || userId < 1 || request.CategoryID < 1 || request.PageIndex < 1 || request.PageSize < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 按分类查询活动
            var activityList = await activityRepo.GetActivityByCategoryID(mallID: request.MallID,
                                                                          categoryID: request.CategoryID,
                                                                          subCategoryID: request.SubCategoryID);
            if (activityList == null || activityList.Count < 1)
            {
                result.Data = new List<ActivitySignModel>();
                return result;
            }
            #endregion

            #region 获取订单数据
            var activityIdList = activityList.Select(o => o.ID).ToList();
            var orderList = await orderRepo.GetOrderListDZ(mallId: request.MallID, activityIdList: activityIdList,
                                                           userId: userId, searchType: request.SearchType,
                                                           pageIndex: request.PageIndex, pageSize: request.PageSize);
            var promotionList = new List<Mc.Mall.ClientApp.ActivityEntity.Promotion>();
            var sessionIDList = new List<long>();
            var sessionList = new List<PromotionSession>();
            if (orderList != null && orderList.Count > 0)
            {
                var promotionIdList = orderList.Select(o => o.PromotionID).ToList();
                promotionList = await activityRepo.GetPromotionListByIDList(idList: promotionIdList);
                sessionIDList = orderList.Select(o => o.SessionID).ToList();
                sessionList = await sessionRep.GetSessionListByIDList(sessionIDList);
            }
            #endregion

            #region 拼接数据

            var dataList = GetSignModelList(orderList: orderList, promotionList: promotionList, sessionList: sessionList, minutus: minutus);

            result.Data = dataList;

            #endregion

            return result;
        }
        #endregion

        #region 根据VCode查询数据
        /// <summary>
        /// 根据分类id
        /// </summary>
        /// <param name="request">入参</param>
        /// <param name="userId">用户ID</param>
        /// <param name="minutus">过期时间</param>
        /// <returns></returns>
        public async Task<ActivitySignListResponse> GetSignOrderListByCouponIds(ActivityOrderVCodeDZRequest request, long userId, int minutus)
        {
            var result = new ActivitySignListResponse();
            #region 参数判断
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.MallID < 1 || userId < 1 || request.CategoryID < 1 || request.CouponIDList == null ||
                request.CouponIDList.Count < 1 || request.PageIndex < 1 || request.PageSize < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 按分类查询活动
            var activityList = await activityRepo.GetActivityByCategoryID(mallID: request.MallID,
                                                                          categoryID: request.CategoryID,
                                                                          subCategoryID: request.SubCategoryID);
            if (activityList == null || activityList.Count < 1)
            {
                result.Data = new List<ActivitySignModel>();
                return result;
            }
            #endregion

            #region 通过券ID集合查询数据
            var signList = await signRepo.GetSignListByCouponIds(mallID: request.MallID, userID: userId, couponIDList: request.CouponIDList);
            if (signList == null || signList.Count < 1)
            {
                result.Data = new List<ActivitySignModel>();
                return result;
            }
            var signIDList = signList.Select(o => o.ID).ToList();
            #endregion
            #region 获取订单数据
            var activityIdList = activityList.Select(o => o.ID).ToList();
            var orderList = await orderRepo.GetOrderListDZ(mallId: request.MallID, activityIdList: activityIdList,
                                                           userId: userId, searchType: request.SearchType, signIdList: signIDList,
                                                           pageIndex: request.PageIndex, pageSize: request.PageSize);
            var promotionList = new List<Mc.Mall.ClientApp.ActivityEntity.Promotion>();
            var sessionIDList = new List<long>();
            var sessionList = new List<PromotionSession>();
            if (orderList != null && orderList.Count > 0)
            {
                var promotionIdList = orderList.Select(o => o.PromotionID).ToList();
                promotionList = await activityRepo.GetPromotionListByIDList(idList: promotionIdList);
                sessionIDList = orderList.Select(o => o.SessionID).ToList();
                sessionList = await sessionRep.GetSessionListByIDList(sessionIDList);
            }
            #endregion

            #region 拼接数据
            //var sessionList = await

            var dataList = GetSignModelList(orderList: orderList, promotionList: promotionList, sessionList: sessionList, minutus: minutus);

            result.Data = dataList;

            #endregion

            return result;
        }
        #endregion

        #region 拼接报名列表返回实体

        private List<ActivitySignModel> GetSignModelList(List<PromotionOrder> orderList, List<Mc.Mall.ClientApp.ActivityEntity.Promotion> promotionList, List<PromotionSession> sessionList, int minutus)
        {
            var list = new List<ActivitySignModel>();
            if (promotionList == null)
            {
                promotionList = new List<Mc.Mall.ClientApp.ActivityEntity.Promotion>();
            }
            DateTime currentTime = DateTime.Now.AddSeconds(1);
            ActivitySignModel signModel;
            foreach (var item in orderList)
            {
                signModel = new ActivitySignModel();
                signModel.MallID = item.MallID;
                signModel.PromotionID = item.PromotionID;
                signModel.SessionID = item.SessionID;
                signModel.OrderID = item.ID;
                signModel.CurrentTime = currentTime;
                signModel.RefundApplyTime = item.RefundApplyTime.HasValue ? item.RefundApplyTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                signModel.RefundComplateTime = item.RefundComplateTime.HasValue ? item.RefundComplateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                var promotionEn = promotionList.Find(o => o.ID == item.PromotionID);
                if (promotionEn != null)
                {
                    var choiseSessionCount = 1;
                    if (item.SignSessions != null && item.SignSessions.Count > 0)
                    {
                        choiseSessionCount = item.SignSessions.Sum(x => x.Count);
                    }
                    signModel.PromotionName = promotionEn.Name;
                    signModel.PayType = promotionEn.PayType;
                    signModel.PayAmount = promotionEn.PayAmount * choiseSessionCount;
                    signModel.PayBonus = promotionEn.DeductionBonus * choiseSessionCount;
                    signModel.Photo = GetSmallImg(promotionEn: promotionEn);
                    signModel.Version = promotionEn.Version < 2 ? 1 : 2;
                }
                signModel.OperationTime = item.UpdateTime;

                #region 报名状态
                if (item.OrderStatus == PromotionOrderStatus.AuditSuccess)
                {
                    signModel.SignStatus = 1;
                }
                else
                {
                    signModel.SignStatus = 2;
                }
                #endregion

                #region 订单状态

                if (item.PayStatus == PromotionPayState.Watting)
                {
                    signModel.OrderStatus = 1;
                    signModel.ExpireTime = item.CreateTime.AddMinutes(minutus);
                }
                else if (item.SignStatus == PromotionSignStatus.UnAudited)
                {
                    signModel.OrderStatus = 2;
                }
                else if (item.SignStatus == PromotionSignStatus.SignSuccess)
                {
                    signModel.OrderStatus = 3;
                    if (item.IsRefundRejection)
                    {
                        signModel.OrderStatus = 8;
                    }
                }
                else if (item.IsAudit == true && item.OrderStatus == PromotionOrderStatus.AuditFaile)
                {
                    //报名不通过置为报名失败
                    signModel.OrderStatus = 4;
                }
                else if (item.OrderStatus == PromotionOrderStatus.Expired)
                {
                    signModel.OrderStatus = 6;
                }
                else if (item.OrderStatus == PromotionOrderStatus.AuditFaile)
                {
                    signModel.OrderStatus = 4;
                }
                else
                {
                    signModel.OrderStatus = 6;
                }
                if (signModel.OrderStatus == 8)
                {
                    signModel.OrderStatus = 3;
                }
                #endregion

                if (signModel.OrderStatus == 3 && signModel.SignStatus == 1)
                {
                    if (sessionList != null && sessionList.Count > 0)
                    {
                        var sessionEn = sessionList.Find(x => x.ID == item.SessionID);
                        if (sessionEn != null && sessionEn.ID > 0 && sessionEn.EnterStartTime > DateTime.Now.AddSeconds(20))
                        {
                            signModel.CanChange = true;
                        }
                    }
                }
                signModel.ChangeQuantity = item.CancelQuantity;


                list.Add(signModel);
            }

            return list;
        }

        /// <summary>
        /// 有小图时返回小图
        /// </summary>
        /// <param name="promotionEn"></param>
        /// <returns></returns>
        private string GetSmallImg(Promotion promotionEn)
        {
            // 只要传了小图就返回小图
            return string.IsNullOrWhiteSpace(promotionEn.PhotoForList) ? promotionEn.Photo : promotionEn.PhotoForList;
        }

        /// <summary>
        /// 获取图片地址
        /// </summary>
        /// <param name="activityCategory"></param>
        /// <param name="promotionEn"></param>
        /// <returns></returns>
        private string GetImgUrl(PromotionCategory activityCategory, Promotion promotionEn)
        {
            #region 图片
            var showImg = "";
            switch (activityCategory.PromotionDisplayStyle)
            {
                case PromotionDisplayStyle.SmallGraphic:
                    showImg = string.IsNullOrWhiteSpace(promotionEn.PhotoForList) ? promotionEn.Photo : promotionEn.PhotoForList;
                    break;
                case PromotionDisplayStyle.BigGraphicVerlay:
                case PromotionDisplayStyle.BigImage:
                case PromotionDisplayStyle.BigGraphicSeparate:
                case PromotionDisplayStyle.BigGraphicSeparateWithCenterTitle:
                    showImg = promotionEn.Photo;
                    break;
                case PromotionDisplayStyle.TwoGraphic:
                    showImg = string.IsNullOrWhiteSpace(promotionEn.MidPhotoForList) ? promotionEn.Photo : promotionEn.MidPhotoForList;
                    break;
                default:
                    showImg = promotionEn.Photo;
                    break;
            }
            #endregion
            return showImg;
        }

        #endregion
    }
}
