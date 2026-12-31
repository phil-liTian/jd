using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.THGC;
using Mc.Custom.Entity.THGC;
using Mc.Custom.Util;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class THGCService : BaseBusiness
    {
        private static MLong_CustomRepostory<OnTrialProduct> OnTrialProductRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<OnTrialProduct>>();
        private static MLong_CustomRepostory<OnTrialProductOrder> OnTrialProductOrderRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<OnTrialProductOrder>>();
        private static MLong_CustomRepostory<TrialReportDetail> TrialReportDetailRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<TrialReportDetail>>();

        AutoIncrementedRepo autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepo>();

        /// <summary>
        /// 试用列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<OnTrialProductListResponse>> OnTrialProductConfigList(OnTrialProductListRequest request)
        {
            var list = await OnTrialProductRepostory.GetListAsync(x => !x.IsDel && x.MallID == request.Mallid && x.DataStatus == 1, null, x => x.Weight, SortType.Descending);
            return list.Where(x => x.Status > 2 && x.Status < 7).OrderByDescending(x => x.Weight).Select(x => new OnTrialProductListResponse()
            {
                Id = x.ID,
                EndTime = x.Condition.ExchangeEndTime.ToString("yyyy.MM.dd HH:mm 结束"),
                Img = x.Photo,
                Status = x.Status,
                Title = x.Name,
                txtStatus = x.txtStatus,
                ApplyNum = x.GrantNum
            }).ToList();
        }

        /// <summary>
        /// 申请详情页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OnTrialProductDetailResponse> GetOnTrialProductConfig(OnTrialProductRequest request)
        {
            var config = await OnTrialProductRepostory.GetAsync(x => x.ID == request.OnTrialProductId && !x.IsDel);
            if (config != null)
            {
                if (config.Status > 2 && config.Status < 7)
                {
                    bool CanTrial = true, IsReturn = false;
                    string CanotMsg = string.Empty;
                    if (config.Status != 4)
                    {
                        CanTrial = false;
                        CanotMsg = "当前试用商品状态不可兑换";
                    }
                    var datamallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = request.Mallid,
                        UserID = request.UID
                    });
                    if (datamallcard.Code != 1 && datamallcard.Data == null)
                    {
                        throw new MenberAuthException_Ext(datamallcard.Code, datamallcard.Message);
                    }
                    if (CanTrial && config.Condition.NeedMember)
                    {
                        if (!config.Condition.CardLevel.Contains(datamallcard.Data.CardTypeID.Value))
                        {
                            CanTrial = false;
                            CanotMsg = "不符合等级要求";
                        }
                    }
                    if (CanTrial && config.Condition.NeedMemberTag)
                    {
                        var tagresult = await BIAPIClient.APIClient.GetInstance.BITagsList(new BIAPIClient.ContractModel.BITagsRequest()
                        {
                            MallID = request.Mallid,
                            Uid = request.UID
                        });
                        if (tagresult.tags == null)
                        {
                            tagresult.tags = new List<BIAPIClient.ContractModel.BITagsModel>();
                        }
                        if (tagresult.tags.Count(x => config.Condition.MemberTags.Select(k => k.TagName).Contains(x.tag_name)) <= 0)
                        {
                            CanTrial = false;
                            CanotMsg = "不符合标签要求";
                        }
                    }

                    var order = await OnTrialProductOrderRepostory.GetAsync(x => x.UserId == request.UID && x.OnTrialProductId == request.OnTrialProductId && x.MallID == request.Mallid);
                    if (order != null)
                    {
                        CanTrial = false;
                        CanotMsg = "已经申请过试用";
                        if (order.OrderStatus == -1)
                        {
                            CanotMsg = "已退货";
                            IsReturn = true;
                        }
                    }
                    var report = await TrialReportDetailRepostory.GetAsync(x => x.UserId == request.UID && x.MallID == request.Mallid && x.OnTrialProductId == request.OnTrialProductId);
                    return new OnTrialProductDetailResponse()
                    {
                        ApplyNum = config.GrantNum,
                        Condition = config.Condition,
                        Status = config.Status,
                        Id = config.ID,
                        Img = config.Photo,
                        Limit = config.Limit,
                        Name = config.Name,
                        TrialReport = config.TrialReport,
                        Points = config.Condition.Points,
                        CanTrial = CanTrial,
                        CanotMsg = CanotMsg,
                        Sketch = config.Sketch,
                        UserHasReport = report != null,
                        IsReturn = IsReturn,
                        UserBonus = datamallcard.Data.Bonus,
                        txtReward = config.TrialReport.RewardDescription,
                        txtStatus = config.txtStatus
                    };
                }
                else
                {
                    throw new Exception("该试用商品状态不可用");
                }
            }
            else
            {
                throw new Exception("该试用商品不存在");
            }
        }

        /// <summary>
        /// 申请详情页【申请】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OnTrialProductApplyResponse> GetOnTrialProductApply(OnTrialProductRequest request)
        {
            var config = await OnTrialProductRepostory.GetAsync(x => x.ID == request.OnTrialProductId && !x.IsDel);
            if (config != null)
            {
                if (config.Status == 4)
                {
                    var datamallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = request.Mallid,
                        UserID = request.UID
                    });
                    if (datamallcard.Code != 1 && datamallcard.Data == null)
                    {
                        throw new MenberAuthException_Ext(datamallcard.Code, datamallcard.Message);
                    }
                    var report = await TrialReportDetailRepostory.GetAsync(x => x.UserId == request.UID && x.MallID == request.Mallid && x.OnTrialProductId == request.OnTrialProductId);
                    return new OnTrialProductApplyResponse()
                    {
                        Id = config.ID,
                        Img = config.Photo,
                        Limit = config.Limit,
                        Name = config.Name,
                        Points = config.Condition.Points,
                        Sketch = config.Sketch,
                        UserHasReport = report != null,
                        UserBonus = datamallcard.Data.Bonus
                    };
                }
                else
                {
                    throw new Exception("该试用商品状态不可用");
                }
            }
            else
            {
                throw new Exception("该试用商品不存在");
            }
        }

        /// <summary>
        /// 申请试用（创建订单）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> CreateOrder(ApplyOnTrialProductRequest request)
        {
            return await RedisServiceClient.Look($"OnTrialProductId_{request.OnTrialProductId}", async () =>
             {
                 var config = await OnTrialProductRepostory.GetAsync(x => x.ID == request.OnTrialProductId && !x.IsDel);
                 if (config != null)
                 {
                     if (config.Status > 2 && config.Status < 7)
                     {
                         if (request.Count <= config.Limit)
                         {
                             if (config.PutIncoupon.RemainCount < request.Count)
                             {
                                 throw new BaseCustomException("试用券不足");
                             }

                             var order = await OnTrialProductOrderRepostory.GetAsync(x => x.UserId == request.UID && x.OnTrialProductId == request.OnTrialProductId && x.MallID == request.Mallid);
                             if (order != null)
                             {
                                 throw new BaseCustomException("已经申请过试用", 0);
                             }

                             var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                             {
                                 MallID = request.Mallid,
                                 UID = request.UID
                             });
                             if (userdata.Code != 1 || userdata.Data == null)
                             {
                                 throw new UserAuthException_Ext(userdata.Code, userdata.Message);
                             }

                             var datamallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                             {
                                 MallID = request.Mallid,
                                 UserID = request.UID
                             });

                             if (config.Condition.NeedMember)
                             {
                                 if (datamallcard.Code != 1 || datamallcard.Data == null)
                                 {
                                     throw new MenberAuthException_Ext(datamallcard.Code, datamallcard.Message);
                                 }
                                 if (!config.Condition.CardLevel.Contains(datamallcard.Data.CardTypeID.Value))
                                 {
                                     throw new BaseCustomException("不符合等级要求", 0);
                                 }
                                 if (datamallcard.Data.Bonus <= request.Count * config.Condition.Points)
                                 {
                                     throw new BaseCustomException($"当前积分{datamallcard.Data.Bonus}不能兑换{request.Count}次");
                                 }
                             }

                             if (config.Condition.NeedMemberTag)
                             {
                                 var tagresult = await BIAPIClient.APIClient.GetInstance.BITagsList(new BIAPIClient.ContractModel.BITagsRequest()
                                 {
                                     MallID = request.Mallid,
                                     Uid = request.UID
                                 });
                                 if (tagresult.status != 1 || tagresult.tags == null)
                                 {
                                     throw new BaseCustomException(tagresult.msg, tagresult.status);
                                 }
                                 if (tagresult.tags.Count(x => config.Condition.MemberTags.Select(k => k.TagName).Contains(x.tag_name)) <= 0)
                                 {
                                     throw new BaseCustomException("不符合标签要求", 0);
                                 }
                             }

                             int successCount = 0;
                             List<OnTrialCoupon> onTrialCoupons = new List<OnTrialCoupon>();
                             List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo> temp = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                             for (var index = 0; index < request.Count; index++)
                             {
                                 for (var jindex = 0; jindex < config.PutIncoupon.RewardCount; jindex++)
                                 {
                                     temp.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                                     {
                                         CardNo = userdata.Data.ThirdCardNo,
                                         Mobile = userdata.Data.Mobile,
                                         PICMID = config.PutIncoupon.PutID,
                                         UserID = userdata.Data.ID,
                                         UserName = userdata.Data.UserName,
                                         TraceID = $"{config.OnTrialProductNo}_OnTrial_{config.PutIncoupon.PutID}_{userdata.Data.ID}_{index}_{jindex}_48",
                                         BussinessID = $"{config.OnTrialProductNo}_OnTrial_{config.PutIncoupon.PutID}_{userdata.Data.ID}_48",
                                     });
                                 }
                             }

                             var MSendCoupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam()
                             {
                                 ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.TrialProduct,
                                 ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                                 IsAllSuccess = true,
                                 MallID = request.Mallid,
                                 ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                                 UserList = temp,
                             });
                             string Errormsg = string.Empty;
                             int ErrorCode = 0;
                             if (MSendCoupon.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                             {
                                 foreach (var sendcoupon in MSendCoupon.Data)
                                 {
                                     if (sendcoupon.Code == Coupon.API.ClientCode.APIClientCode.Success)
                                     {
                                         successCount += 1;
                                         onTrialCoupons.Add(new OnTrialCoupon()
                                         {
                                             BussinessID = sendcoupon.BussinessID,
                                             Code = (int)sendcoupon.Code,
                                             CodeMsg = sendcoupon.CodeMsg,
                                             CVIID = sendcoupon.CVIID,
                                             CVRID = sendcoupon.CVRID,
                                             EnableTime = sendcoupon.EnableTime,
                                             MallID = sendcoupon.MallID,
                                             OverdueTime = sendcoupon.OverdueTime,
                                             PICMID = sendcoupon.PICMID,
                                             ShowType = (int)sendcoupon.ShowType,
                                             TraceID = sendcoupon.TraceID,
                                             VCode = sendcoupon.VCode,
                                             UseStatus = 0
                                         });
                                     }
                                     else
                                     {
                                         Errormsg = sendcoupon.CodeMsg;
                                         ErrorCode = (int)sendcoupon.Code;
                                     }
                                 }
                             }
                             int OnTrialCouponStatus = 0;
                             if (successCount == request.Count)
                             {
                                 OnTrialCouponStatus = 1;
                                 //扣除库存
                                 config.PutIncoupon.RemainCount -= request.Count;
                                 config.GrantNum += request.Count;
                                 config.SurplusStock -= request.Count;
                                 await OnTrialProductRepostory.FindOneAndUpdateAsync(x => x.ID == config.ID, config);

                                 var ModifyBonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                                 {
                                     Bonus = -config.Condition.Points * request.Count,
                                     MallID = request.Mallid,
                                     UserID = request.UID,
                                     //业务唯一单号
                                     RefID = $"{request.Mallid}_试用_{config.OnTrialProductNo}{request.UID}",
                                     BonusTime = DateTime.Now,
                                     BonusAction = ClientUser.Enum.BonusAction.Others,
                                     Reason = $"用户试用{config.Name}扣除{config.Condition.Points}积分"
                                 });
                                 bool kouchujifenresult = false;
                                 if (ModifyBonusResult.Code == 1)
                                 {
                                     kouchujifenresult = true;
                                 }
                                 var OrderNO = await autoIncrementedRepository.GetSerialNumberWidthMallID(nameof(OnTrialProductOrder), "OrderNO", request.Mallid);
                                 await OnTrialProductOrderRepostory.InsertAsync(new OnTrialProductOrder()
                                 {
                                     CardId = datamallcard.Data.CardTypeID.Value,
                                     CardName = datamallcard.Data.CardTitle,
                                     CardNo = datamallcard.Data.CardNo,
                                     ExchangeTime = DateTime.Now,
                                     IsDeduction = kouchujifenresult,
                                     MallID = request.Mallid,
                                     Mobile = userdata.Data.Mobile,
                                     Number = request.Count,
                                     OnTrialCouponStatus = OnTrialCouponStatus,
                                     OnTrialProductId = request.OnTrialProductId,
                                     OnTrialProductName = config.Name,
                                     OnTrialProductNo = config.OnTrialProductNo,
                                     OrderNO = OrderNO,
                                     OrderStatus = 1,
                                     PayPoints = config.Condition.Points * request.Count,
                                     UserId = userdata.Data.ID,
                                     UserName = userdata.Data.UserName,
                                     NeedReport = config.TrialReport.NeedReport,
                                     IsSubmitReport = false,
                                     Sketch = config.Sketch,
                                     OnTrialCoupons = onTrialCoupons
                                 });
                                 return true;
                             }
                             else
                             {
                                 throw new BaseCustomException(Errormsg, ErrorCode);
                             }
                         }
                         else
                         {
                             throw new BaseCustomException("申请份数超过限制");
                         }
                     }
                     else
                     {
                         throw new Exception("该试用商品状态不可用");
                     }
                 }
                 else
                 {
                     throw new Exception("该试用商品不存在");
                 }
             });
            

        }


        public async Task<bool> koujian(ApplyOnTrialProductRequest request)
        {
            var config = await OnTrialProductRepostory.GetAsync(x => x.ID == request.OnTrialProductId && !x.IsDel);
            //扣除库存
            config.PutIncoupon.RemainCount -= request.Count;
            config.GrantNum += request.Count;
            config.SurplusStock -= request.Count;
            await OnTrialProductRepostory.FindOneAndUpdateAsync(x => x.ID == config.ID, config);
            return true;
        }

        /// <summary>
        /// 订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PageResponseModel<List<TrialOrderListResponse>>> TrialOrderList(TrialOrderListRequest request)
        {
            Expression<Func<OnTrialProductOrder, bool>> filter = x => x.MallID == request.Mallid && x.UserId == request.UID;
            if (request.Status.HasValue && request.Status != 0)
            {
                if (request.Status == 3)
                {
                    filter = filter.And(x => x.OrderStatus == request.Status|| x.OrderStatus == 4);
                }
                else
                {
                    filter = filter.And(x => x.OrderStatus == request.Status);
                }
            }
            var data = await OnTrialProductOrderRepostory.GetListAsync(filter, null, x => x.ExchangeTime, SortType.Descending);
            var data2 = data.Where(x => x.OrderStatus == 4).ToList();
            data = data.Where(x => x.OrderStatus != 4).ToList();
            var ids = data.Select(x => x.OnTrialProductId).ToList();
            var configs =await OnTrialProductRepostory.GetListAsync(x => ids.Contains(x.ID));
            foreach(var item in data)
            {
                var config = configs.FirstOrDefault(x=>x.ID== item.OnTrialProductId);
                if (config != null && config.isSubmitExpired && item.OrderStatus == 2)
                {
                    item.OrderStatus = 3;
                    _ = OnTrialProductOrderRepostory.FindOneAndUpdateAsync(x => x.ID == item.ID, item);
                }
            }
            data.AddRange(data2);
            var orderNos = data.Select(k => k.OrderNO).ToList();
            var lisTrialReport = await TrialReportDetailRepostory.GetListAsync(x => x.MallID == request.Mallid && x.UserId == request.UID && orderNos.Contains(x.OrderNO));
            PageResponseModel<List<TrialOrderListResponse>> result = new PageResponseModel<List<TrialOrderListResponse>>()
            {
                Code = 1,
                Count = data.Count,
                Data = data.Select(x => new TrialOrderListResponse()
                {
                    ExchangeTime = x.ExchangeTime,
                    OnTrialProductName = x.OnTrialProductName,
                    Points = x.PayPoints,
                    Sketch = x.Sketch,
                    Status = x.OrderStatus,
                    OrderId = x.ID,
                    OnTrialProductId = x.OnTrialProductId,
                    TrialReportId = lisTrialReport.FirstOrDefault(k => k.OrderNO == x.OrderNO)?.ID,
                    CanTrialRepor = x.OnTrialCoupons.Count(k => k.UseStatus == 0) > 0 ? false : true
                }).ToList(),
                pageModel = request.pageinfo
            };
            return result;
        }
        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TrialOrderDetailResponse> TrialOrderDetail(TrialOrderDetailRequest request)
        {
            var order = await OnTrialProductOrderRepostory.GetAsync(x => x.MallID == request.Mallid && x.UserId == request.UID && x.ID == request.OrderId);
            if (order == null)
            {
                throw new BaseCustomException("未找到订单信息");
            }
            var TrialReport = await TrialReportDetailRepostory.GetAsync(x => x.MallID == request.Mallid && x.UserId == request.UID && order.OrderNO == x.OrderNO);
            //var useStatus = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetBatchUseStateByVCode_OP(new Coupon.API.ContractModel.DTO.V1.OpenAPI.GetBatchUseStateByVCodeParam()
            //{
            //    MallID = request.Mallid,
            //    VCodeList = order.OnTrialCoupons.Select(x => x.VCode).ToList()
            //});
            TrialOrderDetailResponse result = new TrialOrderDetailResponse()
            {
                ExchangeTime = order.ExchangeTime,
                Number = order.Number,
                OnTrialProductName = order.OnTrialProductName,
                OrderId = order.ID,
                OrderNo = order.OrderNO,
                Points = order.PayPoints,
                Sketch = order.Sketch,
                Status = order.OrderStatus,
                CouponDetailUseStatuses = order.OnTrialCoupons.Select(x => x.BussinessID).ToList(),
                CanTrialRepor = order.OnTrialCoupons.Count(k => k.UseStatus == 0) > 0 ? false : true,
                OnTrialProductId = order.OnTrialProductId,
                TrialReportId = TrialReport == null ? 0 : TrialReport.ID,
                UseStatus = order.UseStatus,
            };
            //if (useStatus.Code == Coupon.API.ClientCode.APIClientCode.Success)
            //{
            //    result.CouponDetailUseStatuses = useStatus.Data.Select(x => new TrialOrderDetailResponse.CouponDetailUseStatus()
            //    {
            //        UseStatus = (int)x.UseState,
            //        VCode = x.VCode,
            //        BussinessID=x.BussinessID
            //    }).ToList();
            //}
            return result;
        }



        public async Task<bool> ReturnProduct(ReturnTrialOrderRequest request)
        {
            try
            {
                var order = await OnTrialProductOrderRepostory.GetAsync(x => x.MallID == request.Mallid && x.ID == request.OrderId);
                if (order.UseStatus != 0)
                {
                    throw new BaseCustomException("试用券已被使用");
                }
                if (order.IsSubmitReport)
                {
                    throw new BaseCustomException("已提交试用报告的订单不能退货");
                }
                var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = order.MallID,
                    UID = order.UserId
                });
                if (userdata.Code == 1)
                {
                    var cancelCoupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByVCodesAsync(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByVCodesParam()
                    {
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.TrialProduct,
                        ChangePeople = userdata.Data.UserName,
                        ChangePeopleID = userdata.Data.ID,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                        MallID = request.Mallid,
                        UID = order.UserId,
                        VCodes = order.OnTrialCoupons.Select(x => x.VCode).ToList()
                    });
                    if (cancelCoupon.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        order.OnTrialCouponStatus = 2;
                        var returnBonus = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                        {
                            Bonus = order.PayPoints,
                            MallID = request.Mallid,
                            UserID = order.UserId,
                            //业务唯一单号
                            RefID = $"{request.Mallid}{order.OnTrialProductNo}{order.UserId}_return",
                            BonusTime = DateTime.Now,
                            BonusAction = ClientUser.Enum.BonusAction.Others,
                            Reason = $"用户：{order.UserId},退货：{order.OnTrialProductName}"
                        });
                        if (returnBonus.Code == 1)
                        {
                            order.OrderStatus = -1;
                            await OnTrialProductOrderRepostory.FindOneAndUpdateAsync(x => x.ID == order.ID, order);
                            var config = await OnTrialProductRepostory.GetAsync(x => x.ID == order.OnTrialProductId);
                            config.ReturnProductNum += 1;
                            await OnTrialProductRepostory.FindOneAndUpdateAsync(x => x.ID == config.ID, config);
                            return true;
                        }
                    }
                    else
                    {
                        throw new BaseCustomException("作废券失败：" + cancelCoupon.Message);
                    }
                }
                else
                {
                    throw new BaseCustomException(userdata.Message, userdata.Code);
                }
            }
            catch (Exception ex)
            {

                throw new BaseCustomException(ex.Message);
            }
            throw new BaseCustomException("未知异常");
        }



        /// <summary>
        /// 报告列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PageResponseModel<List<TrialReportListResponse>>> TrialReportList(TrialReportListRequest request)
        {
            var data = await TrialReportDetailRepostory.TupleList(x => x.MallID == request.Mallid && x.ApplyStatus == 1 && x.IsShow, null, x => x.Weight, SortType.Descending, null, null, request.pageinfo.PageIndex, request.pageinfo.PageSize);
            PageResponseModel<List<TrialReportListResponse>> result = new PageResponseModel<List<TrialReportListResponse>>()
            {
                Code = 1,
                Count = data.Item2,
                Data = data.Item1.Select(x => new TrialReportListResponse()
                {
                    TrialReportId = x.ID,
                    Avatar = x.Avatar,
                    Title = x.OnTrialProductName,
                    Photo = x.Photos.FirstOrDefault(),
                    UserName = x.UserName,

                }).ToList(),
                pageModel = request.pageinfo
            };
            return result;
        }

        /// <summary>
        /// 报告详情
        /// </summary>
        /// <returns></returns>
        public async Task<TrialReportDetailResponse> GetTrialReportDetail(TrialReportDetailRequest request)
        {
            var entity = await TrialReportDetailRepostory.GetAsync(x => x.MallID == request.Mallid && x.ID == request.TrialReportId);
            if (entity != null)
            {
                var config = await OnTrialProductRepostory.GetAsync(x => x.ID == entity.OnTrialProductId);
                var order = await OnTrialProductOrderRepostory.GetAsync(x => x.OrderNO == entity.OrderNO);

                return new TrialReportDetailResponse()
                {
                    Avatar = entity.Avatar,
                    CardLevelTitle = entity.CardName,
                    Content = entity.Content,
                    OnTrialImg = config.Photo,
                    Sketch = config.Sketch,
                    OnTrialName = entity.OnTrialProductName,
                    Photo = entity.Photos.FirstOrDefault(),
                    Photos = entity.Photos,
                    Title = entity.Title,
                    TrialReportId = entity.ID,
                    UserName = entity.UserName,
                    Points = order.PayPoints,
                    IsCsurrentUser = request.UID == entity.UserId,
                    SubmitTime = entity.SubmitTime,
                    CanShare = config.HasInvitationPortal ? ((DateTime.Now >= config.InvitationPortalBegin.Value && DateTime.Now < config.InvitationPortalEnd.Value) ? true : false) : false
                };
            }
            throw new BaseCustomException("未找到试用报告信息或试用报告不可展示");
        }

        /// <summary>
        /// 提交保存试用报告
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> SubmitTrialReport(SubmitTrialReportRequest request)
        {
            var config = await OnTrialProductRepostory.GetAsync(x => x.MallID == request.Mallid && x.ID == request.OnTrialProductId);
            var order = await OnTrialProductOrderRepostory.GetAsync(x => x.MallID == request.Mallid && x.ID == request.OrderId && x.UserId == request.UID && x.OnTrialProductId == request.OnTrialProductId);
            if (order == null)
            {
                throw new BaseCustomException("未找到当前试用商品的订单信息");
            }
            if (order.OnTrialCoupons.Count(x => x.UseStatus == 0) > 0)
            {
                throw new BaseCustomException("请先试用券");
            }
            var ReportDetail = await TrialReportDetailRepostory.GetAsync(x => x.MallID == request.Mallid && x.UserId == request.UID && x.OnTrialProductId == request.OnTrialProductId && x.OrderNO == order.OrderNO);
            if (ReportDetail != null && ReportDetail.Status == 1)
            {
                throw new BaseCustomException("已存在报告信息");
            }
            if (config.TrialReport.NeedReport)
            {
                if (config.TrialReport.DeadlineTime.HasValue && config.TrialReport.DeadlineTime.Value < DateTime.Now)
                {
                    throw new BaseCustomException("当前已超过报告提交截止时间");
                }
                var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.Mallid,
                    UID = request.UID
                });
                if (userdata.Code != 1 || userdata.Data == null)
                {
                    throw new BaseCustomException(userdata.Message, userdata.Code);
                }

                var mallcarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    UserID = request.UID,
                    MallID = request.Mallid
                });
                if (mallcarddata.Code != 1 || mallcarddata.Data == null)
                {
                    throw new BaseCustomException(mallcarddata.Message, mallcarddata.Code);
                }

                int CouponRewardStatus = 0, PointRewardStatus = 0;
                if (config.TrialReport.DeadlineTime >= DateTime.Now && config.TrialReport.HasReward && request.Status == 1)
                {
                    if (config.TrialReport.RewardCount > 0)
                    {
                        if (config.TrialReport.HasCoupon)
                        {
                            var UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                            config.TrialReport.CouponsReward.ForEach(item =>
                            {
                                for (var index = 0; index < item.RewardCount; index++)
                                {
                                    UserList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                                    {
                                        CardNo = userdata.Data.ThirdCardNo,
                                        Mobile = userdata.Data.Mobile,
                                        PICMID = item.PutID,
                                        UserID = userdata.Data.ID,
                                        UserName = userdata.Data.UserName,
                                        TraceID = $"{config.OnTrialProductNo}_OnTrialReward_{config.PutIncoupon.PutID}_{userdata.Data.ID}_{index}_49",
                                        BussinessID = $"{config.OnTrialProductNo}_OnTrialReward_{config.PutIncoupon.PutID}_{userdata.Data.ID}_49",
                                    });
                                }
                            });
                            var MSendCoupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam()
                            {
                                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.TrialAward,
                                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                                IsAllSuccess = true,
                                MallID = request.Mallid,
                                ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                                UserList = UserList
                            });
                            if (MSendCoupon.Code != Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                CouponRewardStatus = 1;
                            }
                            else
                            {
                                CouponRewardStatus = 2;
                            }
                        }
                        if (config.TrialReport.HasPoint)
                        {
                            var PointReward = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                            {
                                Bonus = config.TrialReport.Points,
                                MallID = request.Mallid,
                                UserID = request.UID,
                                //业务唯一单号
                                RefID = $"{request.Mallid}_奖励_{config.OnTrialProductNo}{request.UID}",
                                BonusTime = DateTime.Now,
                                BonusAction = ClientUser.Enum.BonusAction.Others,
                                Reason = $"提交试用报告奖励积分"
                            });
                            if (PointReward.Code == 1)
                            {
                                PointRewardStatus = 2;
                            }
                            else
                            {
                                PointRewardStatus = 1;
                            }

                        }
                    }
                }
                await TrialReportDetailRepostory.FindOneAndUpdateAsync(x => x.MallID == request.Mallid && x.UserId == request.UID && x.OnTrialProductId == request.OnTrialProductId, new TrialReportDetail()
                {
                    ApplyStatus = 0,
                    Avatar = userdata.Data.Avatar,
                    CardId = mallcarddata.Data.CardTypeID.Value,
                    CardName = mallcarddata.Data.CardTitle,
                    CardNo = mallcarddata.Data.CardNo,
                    Content = request.Content,
                    ExchangeTime = order.ExchangeTime,
                    IsShow = false,
                    MallID = request.Mallid,
                    Mobile = userdata.Data.Mobile,
                    OnTrialProductId = request.OnTrialProductId,
                    OnTrialProductName = config.Name,
                    OnTrialProductNo = config.OnTrialProductNo,
                    OrderNO = order.OrderNO,
                    Photos = request.Photos,
                    Status = request.Status,
                    SubmitTime = DateTime.Now,
                    Title = request.Title,
                    UserId = userdata.Data.ID,
                    UserName = userdata.Data.UserName,
                    CouponRewardStatus = CouponRewardStatus,
                    PointRewardStatus = PointRewardStatus
                }, true);
                if (request.Status == 1)
                {
                    config.ReportNum += 1;
                    await OnTrialProductRepostory.FindOneAndUpdateAsync(x => x.ID == config.ID, config);
                    order.IsSubmitReport = true;
                    order.OrderStatus = 3;
                    await OnTrialProductOrderRepostory.FindOneAndUpdateAsync(x => x.ID == order.ID, order);
                }
                return true;
            }
            else
            {
                throw new BaseCustomException("当前试用商品无法上传报告");
            }
        }

        public static async Task<ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(ContractModel.Coupons.MQCouponUseNotifyRequest request)
        {
            var userOrders = await OnTrialProductOrderRepostory.GetListAsync(x => x.MallID == request.Data.MallID && x.UserId == request.Data.UserID);
            var order = userOrders.FirstOrDefault(x => x.OnTrialCoupons.Count(k => k.TraceID == request.Data.TraceID) > 0);
            if (order != null)
            {
                if (order.NeedReport)
                {
                    order.OrderStatus = 2;
                }
                else
                {
                    order.OrderStatus = 3;
                }
                order.OnTrialCoupons.ForEach(item =>
                {
                    if (item.TraceID == request.Data.TraceID)
                    {
                        item.UseStatus = 1;
                    }
                });
                await OnTrialProductOrderRepostory.FindOneAndUpdateAsync(x => x.ID == order.ID, order);
                var config = await OnTrialProductRepostory.GetAsync(x => x.MallID == order.MallID && x.ID == order.OnTrialProductId);
                if (config.TrialReport.NeedReport && config.TrialReport.DeadlineTime > DateTime.Now)
                {
                    var parameters = new Dictionary<string, string>()
                    {
                        { "OnTrialName",order.OnTrialProductName},
                        { "DeadlineTime",config.TrialReport.DeadlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss")}
                    };
                    var smsRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                    {
                        MallId = (int)request.Data.MallID,
                        Mobile = order.Mobile,
                        UserId = order.UserId,
                        Channel = MessageCenter.Protocol.MessageChannel.Wechat,
                        // 业务模块编号
                        BusinessModuleId = "TrialReportNotice",
                        // 节点编号
                        BusinessNodeId = "TrialReportDetailToWrite",
                        // 参数s
                        Parameters = parameters,
                    });
                }
            }
            return ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
        }

        public static async Task<MQNoResultResponse> MQCouponExpireNotify(MQCouponExpireNotifyModel request)
        {
            var userOrders = await OnTrialProductOrderRepostory.GetListAsync(x => x.MallID == request.MallID && x.UserId == request.UserID);
            var order = userOrders.FirstOrDefault(x => x.OnTrialCoupons.Count(k => k.TraceID == request.TraceID) > 0);
            if (order != null)
            {
                order.OrderStatus = 4;
                order.OnTrialCoupons.ForEach(x =>
                {
                    if (x.TraceID == request.TraceID)
                    {
                        x.UseStatus = 2;
                    }
                });
                await OnTrialProductOrderRepostory.FindOneAndUpdateAsync(x => x.ID == order.ID, order);
            }
            return ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
        }
    }
}
