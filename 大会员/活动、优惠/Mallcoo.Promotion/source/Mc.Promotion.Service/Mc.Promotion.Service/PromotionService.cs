using Mc.HF.ContractModels;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Extensions;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Code;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.Service.ContractModel.Promotion;
using Mc.Tuan.Entity;
using Mc.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Configuration;
using PromotionEntity = Mc.Mall.Entity;
using DiscountTaskService = Mc.Park.DiscountService;
using Mc.Park.DiscountService.ContractModel.DiscountCore;
using Mc.Park.Enum.QualificationDiscount;
using Mc.Mall.Repository;
using Mc.Promotion.Service.ContractModel.Activity;
using Mc.Promotion.Repository.PromotionSendCoupnTask;
using MongoDB.Driver;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 活动优惠服务
    /// </summary>
    public class PromotionService
    {
        #region 初始化
        /// <summary>
        /// 活动优惠分类
        /// </summary>
        private PromotionCategoryRepo promotionCategoryRepo => RepositoryContainer.Resolve<PromotionCategoryRepo>();
        /// <summary>
        /// 活动优惠
        /// </summary>
        private PromotionRepo promotionRepo => RepositoryContainer.Resolve<PromotionRepo>();
        private static ShopPromotionRepo shopPRepo = RepositoryContainer.Resolve<ShopPromotionRepo>();
        private static ShopGrouponRepo shopGRepo = RepositoryContainer.Resolve<ShopGrouponRepo>();

        private static PromotionEDReceiveRecordRepo promotionEDReceiveRecordRepo = RepositoryContainer.Resolve<PromotionEDReceiveRecordRepo>();
        private static PromotionUserReceiveRecordRepo promotionUserReceiveRecordRepo = RepositoryContainer.Resolve<PromotionUserReceiveRecordRepo>();
        private static PromotionUserEDReceiveRecordRepo promotionUserEDReceiveRecordRepo = RepositoryContainer.Resolve<PromotionUserEDReceiveRecordRepo>();

        private static PromotionUserReceiveOrderRepo promotionUserReceiveOrderRepo = RepositoryContainer.Resolve<PromotionUserReceiveOrderRepo>();

        private static UserGiftPackageRepo userGiftPackageRepo = RepositoryContainer.Resolve<UserGiftPackageRepo>();

        private static PromotionUserReceiveDetailRepo promotionUserReceiveDetailRepo = RepositoryContainer.Resolve<PromotionUserReceiveDetailRepo>();

        private static PromotionResetDiscountTaskRepo discountTaskRepo = RepositoryContainer.Resolve<PromotionResetDiscountTaskRepo>();
        private static PromotionSessionRepo_Redis proSessionRepo_Redis = RepositoryContainer.Resolve<PromotionSessionRepo_Redis>();
        /// <summary>
        /// 商场仓储
        /// </summary>
        private MallRepo mallRepo => RepositoryContainer.Resolve<MallRepo>();


        private static ShopActivityRepo shopActivityRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopActivityRepo>();
            }
        }

        #endregion

        /// <summary>
        /// 获取活动优惠分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionCategoryListResponse> GetCategoryList(PromotionCategoryListRequest request)
        {
            PromotionCategoryListResponse result = new PromotionCategoryListResponse();
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            List<PromotionCategoryModel> listModel = new List<PromotionCategoryModel>();
            var list = await promotionCategoryRepo.GetList(request.MallID, request.ParentID, request.UsedForType);
            if (list.Any())
            {
                listModel = ModelConverter.ConvertObject<List<PromotionEntity.PromotionCategory>, List<PromotionCategoryModel>>(list);
            }
            result.Data = listModel;
            return result;
        }

        /// <summary>
        /// 获取活动优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionListResponse> GetList(PromotionListRequest request)
        {
            PromotionListResponse result = new PromotionListResponse();
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            List<ContractModel.PromotionModel> listModel = new List<ContractModel.PromotionModel>();
            var list = await promotionRepo.GetList(request.MallID, request.UsedForType, request.CategoryID, request.SubCategoryID, request.SortField, 
                                                   request.PageIndex, request.PageSize, request.State, request.ShowState,request.ShowInListType);
            if (list.Any())
            {
                listModel = ModelConverter.ConvertObject<List<PromotionEntity.Promotion>, List<ContractModel.PromotionModel>>(list);
                //将state正确赋值为活动状态
                foreach (var model in listModel)
                {
                    if (model.StartTime > DateTime.Now)
                    {
                        model.State = 1;//即将开始
                    }
                    else if (model.EndTime < DateTime.Now)
                    {
                        model.State = 3;//已结束
                    }
                    else if (model.StartTime <= DateTime.Now && model.EndTime > DateTime.Now)
                    {
                        model.State = 2;//进行中
                    }
                }
            }
            result.Data = listModel;
            return result;
        }

        /// <summary>
        /// 获取活动优惠详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionResponse> Get(PromotionRequest request)
        {
            PromotionResponse result = new PromotionResponse();
            if (request.ID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            ContractModel.PromotionModel pModel = null;
            var entity = await promotionRepo.Get(request.ID, request.MallID);
            if (entity != null)
            {
                pModel = ModelConverter.ConvertObject<PromotionEntity.Promotion, ContractModel.PromotionModel>(entity);
            }
            result.Data = pModel;
            return result;
        }

        /// <summary>
        /// 获取活动优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionListWithTotalResponse> GetListWithTotal(PromotionListWithTotalRequest request)
        {
            PromotionListWithTotalResponse result = new PromotionListWithTotalResponse();
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            List<PromotionMPModel> listModel = new List<PromotionMPModel>();

            var list = await promotionRepo.GetListWithTotal(request.UsedForType, request.MallID, request.Status, request.StartTime, request.EndTime, request.Name, request.ID, request.CategoryID, request.SubCategoryID, request.NotShowInList, request.Plane, request.keyword);
            if (list.Item1.Any())
            {
                listModel = ModelConverter.ConvertObject<List<PromotionEntity.Promotion>, List<PromotionMPModel>>(list.Item1);

            }

            result.Data = new PromotionListModel()
            {
                PromotionList = listModel,
                Count = list.Item2
            };

            //result.Data = listModel;
            return result;
        }

        #region 商户详情展示最新的团购和优惠

        /// <summary>
        /// 商户详情展示最新的团购和优惠
        /// </summary>
        /// <param name="shopRequest"></param>
        /// <returns></returns>
        public async Task<ActListResponse> GetPG_ByShop(GetActListRequest shopRequest)
        {
            ActListResponse response = new ActListResponse();
            response.Data = new ActListModel();
            #region 获取该商户对应的所有优惠信息（即将开始和正在进行中的）
            var pIDList = await shopPRepo.GetShopPIDList(shopRequest.MallID, shopRequest.ID);
            if (pIDList != null && pIDList.Count > 0)
            {
                var promoList = await promotionRepo.GetPromotionList(shopRequest.MallID, pIDList.ToList(), PromotionUsedForType.Promotion);
                if (promoList != null && promoList.Count > 0)
                {
                    response.Data.SPModelList = new List<SPModel>();
                    foreach (var promo in promoList)
                    {
                        response.Data.SPModelList.Add(new SPModel()
                        {
                            ID = promo.ID,
                            Photo = !string.IsNullOrWhiteSpace(promo.PhotoForList) ? promo.PhotoForList : promo.Photo,
                            Name = promo.Name,
                            StartTime = promo.StartTime,
                            EndTime = promo.EndTime
                        });
                    }
                }
            }
            #endregion
            #region 获取该商户对应的所有活动信息（即将开始和正在进行中的）
            var aIDList = await shopActivityRepo.GetActivityIDList(shopRequest.MallID, shopRequest.ID);
            if (aIDList != null && aIDList.Count > 0)
            {
                var aList = await promotionRepo.GetPromotionList(shopRequest.MallID, aIDList.ToList(), PromotionUsedForType.Activity);
                if (aList != null && aList.Count > 0)
                {
                    response.Data.SAModelList = new List<SPModel>();
                    foreach (var acti in aList)
                    {
                        response.Data.SAModelList.Add(new SPModel()
                        {
                            ID = acti.ID,
                            Photo = !string.IsNullOrWhiteSpace(acti.PhotoForList) ? acti.PhotoForList : acti.Photo,
                            Name = acti.Name,
                            StartTime = acti.StartTime,
                            EndTime = acti.EndTime

                        });
                    }
                }
            }
            #endregion

            return response;
        }

        #endregion


        /// <summary>
        /// 根据优惠ID列表或集团ID获取优惠
        /// </summary>
        /// <param name="promotionIDList">优惠ID列表</param>
        /// <param name="groupMallID">集团ID</param>
        /// <returns></returns>
        public async Task<PromotionBatchResponse> GetPromotionListByIDList(List<long> promotionIDList, long? groupMallID)
        {
            if (promotionIDList == null || promotionIDList.Count == 0)
            {
                //不传参你查什么
                return new ContractModel.Promotion.PromotionBatchResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            if (promotionIDList != null && promotionIDList.Count > 100)
            {
                //太多了查不了
                return new PromotionBatchResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = "请求不能超过一百"
                };
            }
            var mallIDList = new List<long>();
            if (groupMallID != null)
            {
                //查集团下的所有商场
                mallIDList = await mallRepo.GetMallIDByGroupID(groupMallID.Value);
            }
            var promotionList = await promotionRepo.GetPromotionListByIDList(promotionIDList, mallIDList);

            if (promotionList.Count == 0)
            {
                return new ContractModel.Promotion.PromotionBatchResponse
                {
                    Code = CodeEnum.DataIsNull.GetValue(),
                    Message = CodeEnum.DataIsNull.GetDesc(),
                };
            }
            var data = new List<ContractModel.Promotion.PromotionNewModel>();
            foreach (var prom in promotionList)
            {
                data.Add(ModelConverter.ConvertObject<Mall.Entity.Promotion, ContractModel.Promotion.PromotionNewModel>(prom));
            }
            return new ContractModel.Promotion.PromotionBatchResponse
            {
                Code = CodeEnum.Success.GetValue(),
                Message = CodeEnum.Success.GetDesc(),
                Data = data
            };

        }


        #region 优惠异步发券
        /// <summary>
        /// 优惠异步发券
        /// </summary>
        /// <returns></returns>
        public async Task PromotionSendCoupon()
        {
            var list = await promotionUserReceiveOrderRepo.GetPromotionUserReceiveOrderList();
            if(list.Count>0)
            {
                await promotionUserReceiveOrderRepo.ModifyManyAsync(orderIDList: list.Select(o => o.ID).ToList());
                var timeStamp = GetTimestamp();
                foreach (var orderEn in list)
                {
                    #region 把领取的详细状态改为发放中
                    //await promotionUserReceiveDetailRepo.ModifyUserReceiveStatus(orderId: orderEn.ID,receiveStatus: PromotionExecuteStatus.Executing);
                    await promotionUserReceiveDetailRepo.ModifyReceiveStatusQueryToExecuting(orderId: orderEn.ID);
                    #endregion

                    #region 拼接发券参数
                    var couponParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                    couponParam.IsAllSuccess = false;
                    couponParam.MallID = orderEn.MallID;
                    couponParam.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Promotion;
                    couponParam.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
                    couponParam.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
                    couponParam.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                    foreach (var item in orderEn.PICMIDList)
                    {
                        couponParam.UserList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                        {
                            BussinessID = orderEn.BussinessID,
                            NickName = orderEn.NickName,
                            UserName = orderEn.UserName,
                            CardNo = orderEn.CardNo,
                            Mobile = orderEn.Mobile,
                            PICMID = item,
                            TraceID = $"{orderEn.BussinessID}{orderEn.ID}{item}",
                            UserID = orderEn.UserID,
                        });
                    }

                    #endregion

                    #region 判断领取的是单券还是多券
                    if (orderEn.PICMIDList.Count == 1)
                    {
                        #region 发单张券 成功只存在两种情况，外层成功,且里层成功或重复发券
                        //couponParam.IsAllSuccess = true;
                        try
                        {
                            var sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(couponParam);
                            if (sendResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                #region 外层成功
                                var sendResult1 = sendResult.Data.FirstOrDefault();
                                if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.Success ||
                                   sendResult1.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                                {
                                    var isSuccess = await ChangeReceiveResult(orderEn: orderEn, executeStatus: PromotionExecuteStatus.Success,
                                                                              isRepeatReceive: sendResult1.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive);

                                    if (isSuccess)
                                    {
                                        /// 单券领取成功 增加券限制统计
                                        await AddReceiveLimit(mallID: orderEn.MallID, promotionID: orderEn.PromotionID, picmID: orderEn.PICMIDList[0], userID: orderEn.UserID, timeStamp: timeStamp);
                                    }
                                    continue;
                                }
                                else
                                {
                                    var errMess = "领取失败";
                                    #region 失败获取失败原因
                                    if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage)
                                    {
                                        // 已达当日领取上限
                                        errMess = "券已领光";
                                    }
                                    else if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage)
                                    {
                                        // 已达用户领取上限
                                        errMess = "已达领取上限";
                                    }
                                    else if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.UserEDGetInventoryShortage)
                                    {
                                        // 已达用户当日领取上限
                                        errMess = "已达单日领取上限";
                                    }
                                    else if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.StockNotEnough)
                                    {
                                        // 已达用户当日领取上限
                                        errMess = "券已领光";
                                    }
                                    else
                                    {
                                        errMess = $"领取失败[{sendResult1.CodeMsg}]";
                                    }
                                    #endregion
                                    await ChangeReceiveResult(orderEn: orderEn, executeStatus: PromotionExecuteStatus.Failure, errMess: errMess);
                                    continue;
                                }
                                #endregion
                            }
                            else
                            {
                                #region 经确认若进入此处一般为参数方面的错误 未进入到发券操作 正常情况不会经过此处
                                // 若进入此处 则重新进入
                                await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
                                continue;
                                #endregion
                            }
                        }
                        catch
                        {
                            await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
                            continue;
                        }
                        #endregion
                    }
                    else
                    {
                        #region 发多张券
                        try
                        {
                            var sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(couponParam);
                            if (sendResult.Code == Coupon.API.ClientCode.APIClientCode.Success ||
                                sendResult.Code == Coupon.API.ClientCode.APIClientCode.PartOfTheSuccessOfTheFailure)
                            {
                                #region 外层成功或部分成功 其他为数据参数问题
                                #region 多张券是循环查询结果
                                foreach (var picmid in orderEn.PICMIDList)
                                {
                                    #region 通过投放ID查询数据
                                    var sendCouponResultEn = sendResult.Data.Find(x => x.PICMID == picmid);
                                    if (sendCouponResultEn == null)
                                    {
                                        #region 与券那边确认 正常这种情况是不会出现的，传入多少个返回就是多少个
                                        // 若进入此处 直接判定为领取失败
                                        /// 更改领取的详细信息状态
                                        await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
                                                                                                     promotionId: orderEn.PromotionID,
                                                                                                     userId: orderEn.UserID,
                                                                                                     picmID: picmid,
                                                                                                     errorMess: "领取失败",
                                                                                                     receiveStatus: PromotionExecuteStatus.Failure);
                                        #endregion
                                    }
                                    else
                                    {
                                        #region 判断状态
                                        if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.Success ||
                                            sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                                        {
                                            #region 领取成功或重复领取时
                                            bool isSuccess = false;
                                            if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.Success)
                                            {
                                                isSuccess = true;
                                                await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
                                                                                                         promotionId: orderEn.PromotionID,
                                                                                                         userId: orderEn.UserID,
                                                                                                         picmID: picmid,
                                                                                                         errorMess: "领取成功",
                                                                                                         receiveStatus: PromotionExecuteStatus.Success);
                                            }
                                            else
                                            {
                                                isSuccess = await promotionUserReceiveDetailRepo.ModifyUserReceiveDetailByStatus(orderId: orderEn.ID,
                                                                                                     promotionId: orderEn.PromotionID,
                                                                                                     userId: orderEn.UserID,
                                                                                                     picmID: picmid,
                                                                                                     errorMess: "领取成功",
                                                                                                     receiveStatus: PromotionExecuteStatus.Success);
                                            }
                                            #endregion

                                            #region 需要增加券限制统计
                                            if (isSuccess)
                                            {
                                                /// 单券领取成功 增加券限制统计
                                                await AddReceiveLimit(mallID: orderEn.MallID, promotionID: orderEn.PromotionID, picmID: picmid, userID: orderEn.UserID, timeStamp: timeStamp);
                                            }
                                            #endregion
                                        }
                                        else
                                        {
                                            var errMess = "";
                                            #region 领取失败 获取失败原因
                                            if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage)
                                            {
                                                // 已达当日领取上限
                                                errMess = "券已领光";
                                            }
                                            else if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage)
                                            {
                                                // 已达用户领取上限
                                                errMess = "已达领取上限";
                                            }
                                            else if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.UserEDGetInventoryShortage)
                                            {
                                                // 已达用户当日领取上限
                                                errMess = "已达单日领取上限";
                                            }
                                            else if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.StockNotEnough)
                                            {
                                                // 券已领光
                                                errMess = "券已领光";
                                            }
                                            else
                                            {
                                                errMess = $"领取失败[{sendCouponResultEn.CodeMsg}]";
                                            }
                                            #endregion

                                            #region 修改领取详细
                                            await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
                                                                                                         promotionId: orderEn.PromotionID,
                                                                                                         userId: orderEn.UserID,
                                                                                                         picmID: picmid,
                                                                                                         errorMess: errMess,
                                                                                                         receiveStatus: PromotionExecuteStatus.Failure);
                                            #endregion
                                        }
                                        #endregion
                                    }
                                    #endregion
                                }
                                #endregion

                                #region 券详细更改后 把订单改为完成
                                await promotionUserReceiveOrderRepo.ExecuteComplate(id: orderEn.ID, executeStatus: PromotionExecuteStatus.Success);
                                continue;
                                #endregion
                                #endregion
                            }
                            else
                            {
                                #region 经确认若进入此处一般为参数方面的错误 未进入到发券操作 正常情况不会经过此处 
                                // 若进入则重新拉起任务 若任务重试次数超过3次则认定为领取超时
                                await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
                                continue;
                                #endregion
                            }
                        }
                        catch
                        {
                            #region 进入此处一般为超时 更改任务状态重新拉起任务 若任务重试次数超过3次则认定为领取超时
                            await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
                            continue;
                            #endregion
                        }
                        #endregion
                    }
                    #endregion
                }
            }
            // 找到一条待处理的任务数据[先删除]
            #region 先注释
            //var orderEn = await promotionUserReceiveOrderRepo.GetReceiveOrder();
            //if(orderEn!=null)
            //{
            //    var timeStamp = GetTimestamp();

            //    #region 把领取的详细状态改为发放中
            //    await promotionUserReceiveDetailRepo.ModifyUserReceiveStatus(orderId: orderEn.ID,
            //                                                                 receiveStatus: PromotionExecuteStatus.Executing);
            //    #endregion

            //    #region 拼接发券参数
            //    var couponParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
            //    couponParam.IsAllSuccess = false;
            //    couponParam.MallID = orderEn.MallID;
            //    couponParam.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Promotion;
            //    couponParam.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
            //    couponParam.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
            //    couponParam.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
            //    foreach (var item in orderEn.PICMIDList)
            //    {
            //        couponParam.UserList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
            //        {
            //            BussinessID = orderEn.BussinessID,
            //            NickName = orderEn.NickName,
            //            UserName = orderEn.UserName,
            //            CardNo = orderEn.CardNo,
            //            Mobile = orderEn.Mobile,
            //            PICMID = item,
            //            TraceID =$"{orderEn.BussinessID}{orderEn.ID}{item}", 
            //            UserID = orderEn.UserID,
            //        });
            //    }

            //    #endregion

            //    #region 判断领取的是单券还是多券
            //    if(orderEn.PICMIDList.Count==1)
            //    {
            //        #region 发单张券 成功只存在两种情况，外层成功,且里层成功或重复发券
            //        //couponParam.IsAllSuccess = true;
            //        try
            //        {
            //            var sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(couponParam);
            //            if (sendResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
            //            {
            //                #region 外层成功
            //                var sendResult1 = sendResult.Data.FirstOrDefault();
            //                if(sendResult1.Code== Coupon.API.ClientCode.APIClientCode.Success || 
            //                   sendResult1.Code== Coupon.API.ClientCode.APIClientCode.CouponReceive)
            //                {
            //                    var isSuccess = await ChangeReceiveResult(orderEn: orderEn, executeStatus: PromotionExecuteStatus.Success,
            //                                                              isRepeatReceive: sendResult1.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive);

            //                    if (isSuccess)
            //                    {
            //                        /// 单券领取成功 增加券限制统计
            //                        await AddReceiveLimit(mallID: orderEn.MallID, promotionID: orderEn.ID, picmID: orderEn.PICMIDList[0], userID: orderEn.UserID, timeStamp: timeStamp);
            //                    }
            //                    return;
            //                }
            //                else
            //                {
            //                    var errMess = "领取失败";
            //                    #region 失败获取失败原因
            //                    if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage)
            //                    {
            //                        // 已达当日领取上限
            //                        errMess = "券已领光";
            //                    }
            //                    else if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage)
            //                    {
            //                        // 已达用户领取上限
            //                        errMess = "已达领取上限";
            //                    }
            //                    else if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.UserEDGetInventoryShortage)
            //                    {
            //                        // 已达用户当日领取上限
            //                        errMess = "已达单日领取上限";
            //                    }
            //                    else if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.StockNotEnough)
            //                    {
            //                        // 已达用户当日领取上限
            //                        errMess = "券已领光";
            //                    }
            //                    else
            //                    {
            //                        errMess = $"领取失败{sendResult1.Code}";
            //                    }
            //                    #endregion
            //                    await ChangeReceiveResult(orderEn: orderEn, executeStatus: PromotionExecuteStatus.Failure, errMess: errMess);
            //                    return;
            //                }
            //                #endregion
            //            }
            //            else
            //            {
            //                #region 经确认若进入此处一般为参数方面的错误 未进入到发券操作 正常情况不会经过此处
            //                // 若进入此处 则重新进入
            //                await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
            //                return;
            //                #endregion
            //            }
            //        }
            //        catch
            //        {
            //            await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
            //            return;
            //        }
            //        #endregion
            //    }
            //    else
            //    {
            //        #region 发多张券
            //        try
            //        {
            //            var sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(couponParam);
            //            if (sendResult.Code == Coupon.API.ClientCode.APIClientCode.Success || 
            //                sendResult.Code == Coupon.API.ClientCode.APIClientCode.PartOfTheSuccessOfTheFailure)
            //            {
            //                #region 外层成功或部分成功 其他为数据参数问题
            //                #region 多张券是循环查询结果
            //                foreach (var picmid in orderEn.PICMIDList)
            //                {
            //                    #region 通过投放ID查询数据
            //                    var sendCouponResultEn = sendResult.Data.Find(x => x.PICMID == picmid);
            //                    if(sendCouponResultEn==null)
            //                    {
            //                        #region 与券那边确认 正常这种情况是不会出现的，传入多少个返回就是多少个
            //                        // 若进入此处 直接判定为领取失败
            //                        /// 更改领取的详细信息状态
            //                        await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
            //                                                                                     promotionId: orderEn.PromotionID,
            //                                                                                     userId: orderEn.UserID,
            //                                                                                     picmID: picmid,
            //                                                                                     errorMess: "领取失败",
            //                                                                                     receiveStatus: PromotionExecuteStatus.Failure);
            //                        #endregion
            //                    }
            //                    else
            //                    {
            //                        #region 判断状态
            //                        if(sendCouponResultEn.Code== Coupon.API.ClientCode.APIClientCode.Success ||
            //                            sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
            //                        {
            //                            #region 领取成功或重复领取时
            //                            bool isSuccess = false;
            //                            if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.Success)
            //                            {
            //                                isSuccess = true;
            //                                await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
            //                                                                                         promotionId: orderEn.PromotionID,
            //                                                                                         userId: orderEn.UserID,
            //                                                                                         picmID: picmid,
            //                                                                                         errorMess: "领取成功",
            //                                                                                         receiveStatus: PromotionExecuteStatus.Success);
            //                            }else
            //                            {
            //                                isSuccess = await promotionUserReceiveDetailRepo.ModifyUserReceiveDetailByStatus(orderId: orderEn.ID,
            //                                                                                     promotionId: orderEn.PromotionID,
            //                                                                                     userId: orderEn.UserID,
            //                                                                                     picmID: picmid,
            //                                                                                     errorMess: "领取成功",
            //                                                                                     receiveStatus: PromotionExecuteStatus.Success);
            //                            }
            //                            #endregion

            //                            #region 需要增加券限制统计
            //                            if (isSuccess)
            //                            {
            //                                /// 单券领取成功 增加券限制统计
            //                                await AddReceiveLimit(mallID: orderEn.MallID, promotionID: orderEn.ID, picmID: picmid, userID: orderEn.UserID, timeStamp: timeStamp);
            //                            }
            //                            #endregion
            //                        }
            //                        else
            //                        {
            //                            var errMess = "";
            //                            #region 领取失败 获取失败原因
            //                            if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage)
            //                            {
            //                                // 已达当日领取上限
            //                                errMess = "券已领光";
            //                            }
            //                            else if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage)
            //                            {
            //                                // 已达用户领取上限
            //                                errMess = "已达领取上限";
            //                            }
            //                            else if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.UserEDGetInventoryShortage)
            //                            {
            //                                // 已达用户当日领取上限
            //                                errMess = "已达单日领取上限";
            //                            }
            //                            else if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.StockNotEnough)
            //                            {
            //                                // 券已领光
            //                                errMess = "券已领光";
            //                            }
            //                            else
            //                            {
            //                                errMess = $"领取失败{sendCouponResultEn.Code}";
            //                            }
            //                            #endregion

            //                            #region 修改领取详细
            //                            await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
            //                                                                                         promotionId: orderEn.PromotionID,
            //                                                                                         userId: orderEn.UserID,
            //                                                                                         picmID: picmid,
            //                                                                                         errorMess: errMess,
            //                                                                                         receiveStatus: PromotionExecuteStatus.Failure);
            //                            #endregion
            //                        }
            //                        #endregion
            //                    }
            //                    #endregion
            //                }
            //                #endregion

            //                #region 券详细更改后 把订单改为完成
            //                await promotionUserReceiveOrderRepo.ExecuteComplate(id: orderEn.ID, executeStatus: PromotionExecuteStatus.Success);
            //                return;
            //                #endregion
            //                #endregion
            //            }
            //            else
            //            {
            //                #region 经确认若进入此处一般为参数方面的错误 未进入到发券操作 正常情况不会经过此处 
            //                // 若进入则重新拉起任务 若任务重试次数超过3次则认定为领取超时
            //                await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
            //                return;
            //                #endregion
            //            }
            //        }
            //        catch
            //        {
            //            #region 进入此处一般为超时 更改任务状态重新拉起任务 若任务重试次数超过3次则认定为领取超时
            //            await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
            //            return;
            //            #endregion
            //        }
            //        #endregion
            //    }
            //    #endregion

            //}
            #endregion
        }

        #endregion

        #region 增加领券限制数据
        /// <summary>
        /// 增加领券限制统计数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="timeStamp">时间戳</param>
        /// <returns></returns>
        private async Task AddReceiveLimit(long mallID, long promotionID, long picmID, long userID, long timeStamp)
        {
            // 每日库存
            await promotionEDReceiveRecordRepo.UpdateGetCount(mallID: mallID, promotionID: promotionID, picmID: picmID, timeStamp: timeStamp);
            // 每人库存
            await promotionUserReceiveRecordRepo.UpdateUserGetCount(mallID: mallID, promotionID: promotionID, picmID: picmID, userID: userID);
            // 每人每日
            await promotionUserEDReceiveRecordRepo.UdpateUserGetCountByDay(mallID: mallID, promotionID: promotionID, picmID: picmID, userID: userID, timeStamp: timeStamp);
        }

        #endregion

        #region 获取时间戳
        /// <summary>
        /// 时间戳
        /// </summary>
        /// <returns></returns>
        internal static long GetTimestamp()
        {
            TimeSpan ts = DateTime.Now.Date - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.Days);
        }
        #endregion

        #region 修改领取结果
        /// <summary>
        /// 修改领取结果[仅单券领取调用,返回值仅再重复领取时有作用]
        /// </summary>
        /// <param name="orderEn"></param>
        /// <param name="executeStatus"></param>
        /// <param name="errMess"></param>
        /// <returns></returns>
        public async Task<bool>  ChangeReceiveResult(PromotionUserReceiveOrder orderEn, PromotionExecuteStatus executeStatus,string errMess="领取成功",bool isRepeatReceive=false)
        {

            var isSuccess = false;
            if (executeStatus == PromotionExecuteStatus.Success)
            {
                if (!isRepeatReceive)
                {
                    isSuccess = true;
                    /// 更改领取的详细信息状态
                    await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
                                                                                 promotionId: orderEn.PromotionID,
                                                                                 userId: orderEn.UserID,
                                                                                 picmID: orderEn.PICMIDList[0],
                                                                                 errorMess: errMess,
                                                                                 receiveStatus: executeStatus);
                }
                else
                {
                    isSuccess = await promotionUserReceiveDetailRepo.ModifyUserReceiveDetailByStatus(orderId: orderEn.ID,
                                                                                                 promotionId: orderEn.PromotionID,
                                                                                                 userId: orderEn.UserID,
                                                                                                 picmID: orderEn.PICMIDList[0],
                                                                                                 errorMess: "成功",
                                                                                                 receiveStatus: PromotionExecuteStatus.Success);

                }
            }
            else
            {
                /// 更改领取的详细信息状态
                await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
                                                                             promotionId: orderEn.PromotionID,
                                                                             userId: orderEn.UserID,
                                                                             picmID: orderEn.PICMIDList[0],
                                                                             errorMess: errMess,
                                                                             receiveStatus: executeStatus);
            }

            // 领取完成
            await promotionUserReceiveOrderRepo.ExecuteComplate(id: orderEn.ID, executeStatus: executeStatus);

            return isSuccess;
        }

        #endregion

        #region 超时
        /// <summary>
        /// 领取超时【重试3次，再超时直接改为超时失败】
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="errMess">超时</param>
        /// <returns></returns>
        private async Task ModifyUserReceiveStatusByOverTime(long orderId,string errMess)
        {
            // 一般只会是再超时时出现  如果出现超时 则让任务重新再跑一次
            var findEn = await promotionUserReceiveOrderRepo.ResetSendCoupon(id: orderId);
            if (findEn != null)
            {
                //await promotionUserReceiveDetailRepo.ModifyUserReceiveStatus(orderId: orderId,receiveStatus: PromotionExecuteStatus.Queue);
                await promotionUserReceiveDetailRepo.ModifyReceiveStatusExecutingToQuery(orderId: orderId);
            }
            else
            {
                await promotionUserReceiveOrderRepo.ExecuteComplate(id: orderId, executeStatus: PromotionExecuteStatus.Failure);
                // 直接改为领取超时 
                await promotionUserReceiveDetailRepo.ModifyReceiveStatusByOverTime(orderId: orderId, errMess: errMess);
            }
        }

        #endregion

        #region 可能由于某种原因导致任务停在了执行中 比如说 10分钟了 券还没发送
        /// <summary>
        /// 可能由于某种原因导致任务停在了执行中 比如说 10分钟了 券还没发送
        /// </summary>
        /// <returns></returns>
        public async Task ResetTask()
        {
            /// 找到一条待处理的任务数据
            var orderTuple = await promotionUserReceiveOrderRepo.GetResetReceiveOrder();
            if(orderTuple.Item1!=null && !orderTuple.Item2)
            {
                // 进入此处表示  有订单数据，但是订单重试次数不够 那么直接判断订单 超时异常
                await promotionUserReceiveOrderRepo.ExecuteComplate(id: orderTuple.Item1.ID, executeStatus: PromotionExecuteStatus.Failure);
                // 直接改为领取超时 
                await promotionUserReceiveDetailRepo.ModifyUserReceiveStatusByOverTime(orderId: orderTuple.Item1.ID, errMess: "领取超时");
            }

        }


        #endregion



        #region 写入HangFire
        /// <summary>
        /// 查询数据写入HangFire
        /// </summary>
        /// <returns></returns>
        public async Task WriteToHangFire()
        {
            var findEnList= await promotionUserReceiveOrderRepo.GetWriteHangFireOrderList();
            if(findEnList != null && findEnList.Count>0)
            {
                // 把待处理状态改为执行中状态
                await promotionUserReceiveOrderRepo.ModifyWriteHangfireStatusManyAsync(orderIDList: findEnList.Select(o => o.ID).ToList());

                #region 拼接调用hangfire的参数
                var request = new List<StagingRequestInt64>();
                StagingRequestInt64 model;
                foreach (var item in findEnList)
                {
                    model = new StagingRequestInt64()
                    {
                        MallID=item.MallID,
                        Data=item.ID
                    };
                    request.Add(model);
                }
                #endregion

                var result =await StagingServiceFactory.Instance.SendBatchWithParallelAsync(request);
                // 如果失败则重试一次
                result = await result.RetryOnFailedAsync(1);
                if(result.HasFailed())
                {
                  var faileEnList=  result.GetFailedRequests().ToList();
                    // 更改状态 
                    if (faileEnList != null && faileEnList.Count > 0)
                    {
                        await promotionUserReceiveOrderRepo.ResetModifyWriteHangfireStatusManyAsync(orderIDList: faileEnList.Select(o => o.Data).ToList());
                    }
                }
            }
        }

        #endregion

        #region hangfire回调
        /// <summary>
        /// hangfire回调发券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JobResponse> HangFireCallSendCoupon(JobRequestInt64  request)
        {
            var res = new JobResponse();

            #region 入参判断
            if (request is null || request.Data <= 0)
            {
                res.Code = -1;
                res.Message = "参数错误";
                return res;
            }
            #endregion

            var orderEn = await promotionUserReceiveOrderRepo.ChangeExecuteStatusById(orderId: request.Data);
            if(orderEn != null)
            {
                var promotionEn = await promotionRepo.Get(id: orderEn.PromotionID, mallID: orderEn.MallID);

                var timeStamp = GetTimestamp();

                #region 根据这个订单发券
                #region 把领取的详细状态改为发放中
                //await promotionUserReceiveDetailRepo.ModifyUserReceiveStatus(orderId: orderEn.ID,receiveStatus: PromotionExecuteStatus.Executing);
                await promotionUserReceiveDetailRepo.ModifyReceiveStatusQueryToExecuting(orderId: orderEn.ID);
                #endregion

                #region 拼接发券参数
                var couponParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                couponParam.IsAllSuccess = false;
                couponParam.MallID = orderEn.MallID;
                couponParam.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Promotion;
                couponParam.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
                couponParam.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
                couponParam.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                foreach (var item in orderEn.PICMIDList)
                {
                    couponParam.UserList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                    {
                        BussinessID = orderEn.BussinessID,
                        NickName = orderEn.NickName,
                        UserName = orderEn.UserName,
                        CardNo = orderEn.CardNo,
                        Mobile = orderEn.Mobile,
                        PICMID = item,
                        TraceID = $"{orderEn.BussinessID}{orderEn.ID}{item}",
                        UserID = orderEn.UserID,
                    });
                }

                #endregion

                #region 判断领取的是单券还是多券
                if (orderEn.PICMIDList.Count == 1)
                {
                    var cvrId = 0l;
                    try
                    {
                        cvrId = promotionEn.RewardPlanList.Find(x => x.RefID == orderEn.PICMIDList[0]).CardVoucherID;
                    }
                    catch
                    {
                        
                    }
                    #region 发单张券 成功只存在两种情况，外层成功,且里层成功或重复发券
                    try
                    {
                        var sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(couponParam);
                        if (sendResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            #region 外层成功
                            var sendResult1 = sendResult.Data.FirstOrDefault();
                            if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.Success ||
                               sendResult1.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                            {
                                var isSuccess = await ChangeReceiveResult(orderEn: orderEn, executeStatus: PromotionExecuteStatus.Success,
                                                                          isRepeatReceive: sendResult1.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive);

                                if (isSuccess)
                                {
                                    /// 单券领取成功 增加券限制统计
                                    await AddReceiveLimit(mallID: orderEn.MallID, promotionID: orderEn.PromotionID, picmID: orderEn.PICMIDList[0], userID: orderEn.UserID, timeStamp: timeStamp);

                                    await UpdateUserGiftPackage(orderEn.MallID, orderEn.UserID, orderEn.PromotionID, orderEn.GiftPackageID);
                                }
                                
                            }
                            else
                            {
                                var errMess = "领取失败";
                                #region 失败获取失败原因
                                if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage)
                                {
                                    // 已达当日领取上限
                                    errMess = "券已领光";
                                }
                                else if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage)
                                {
                                    // 已达用户领取上限
                                    errMess = "已达领取上限";
                                }
                                else if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.UserEDGetInventoryShortage)
                                {
                                    // 已达用户当日领取上限
                                    errMess = "已达单日领取上限";
                                }
                                else if (sendResult1.Code == Coupon.API.ClientCode.APIClientCode.StockNotEnough)
                                {
                                    // 已达用户当日领取上限
                                    errMess = "券已领光";
                                }
                                else
                                {
                                    errMess = $"领取失败[{sendResult1.CodeMsg}]";
                                }
                                #endregion
                                try
                                {
                                    // 这个key是 最外层控制
                                    var key = $"YH_Entrance_Day_{orderEn.MallID}_{orderEn.PromotionID}";
                                    // 回退时直接增加就可以了
                                    proSessionRepo_Redis.IsOperationSessionCount(key: key, value: 1);

                                    var dayLimitCountKey = $"YH_DayLimit_{orderEn.MallID}_{orderEn.PromotionID}_{(cvrId >0 ? cvrId: sendResult.Data[0].CVRID)}";
                                    proSessionRepo_Redis.IsOperationSessionCount(key: dayLimitCountKey, value: 1);

                                    var userDayLimitCountKey = $"YH_UserDay_{orderEn.MallID}_{orderEn.PromotionID}_{(cvrId > 0 ? cvrId : sendResult.Data[0].CVRID)}_{orderEn.UserID}";
                                    proSessionRepo_Redis.IsOperationSessionCount(key: userDayLimitCountKey, value: 1);
                                }
                                catch
                                {

                                }
                                await ChangeReceiveResult(orderEn: orderEn, executeStatus: PromotionExecuteStatus.Failure, errMess: errMess);                               
                            }
                            #endregion
                        }
                        else
                        {
                            #region 经确认若进入此处一般为参数方面的错误 未进入到发券操作 正常情况不会经过此处
                            // 若进入此处 则重新进入
                            await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
                            #endregion
                        }
                    }
                    catch
                    {
                        await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
                    }
                    #endregion
                }
                else
                {
                    #region 发多张券
                    try
                    {
                        var sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(couponParam);
                        if (sendResult.Code == Coupon.API.ClientCode.APIClientCode.Success ||
                            sendResult.Code == Coupon.API.ClientCode.APIClientCode.PartOfTheSuccessOfTheFailure)
                        {
                            #region 外层成功或部分成功 其他为数据参数问题
                            #region 多张券是循环查询结果
                            foreach (var picmid in orderEn.PICMIDList)
                            {
                                #region 通过投放ID查询数据
                                var sendCouponResultEn = sendResult.Data.Find(x => x.PICMID == picmid);
                                if (sendCouponResultEn == null)
                                {
                                    #region 与券那边确认 正常这种情况是不会出现的，传入多少个返回就是多少个
                                    // 若进入此处 直接判定为领取失败
                                    /// 更改领取的详细信息状态
                                    await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
                                                                                                 promotionId: orderEn.PromotionID,
                                                                                                 userId: orderEn.UserID,
                                                                                                 picmID: picmid,
                                                                                                 errorMess: "领取失败",
                                                                                                 receiveStatus: PromotionExecuteStatus.Failure);
                                    #endregion
                                }
                                else
                                {
                                    #region 判断状态
                                    if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.Success ||
                                        sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                                    {

                                        await UpdateUserGiftPackage(orderEn.MallID, orderEn.UserID, orderEn.PromotionID, orderEn.GiftPackageID);

                                        #region 领取成功或重复领取时
                                        bool isSuccess = false;
                                        if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.Success)
                                        {
                                            isSuccess = true;
                                            await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
                                                                                                     promotionId: orderEn.PromotionID,
                                                                                                     userId: orderEn.UserID,
                                                                                                     picmID: picmid,
                                                                                                     errorMess: "领取成功",
                                                                                                     receiveStatus: PromotionExecuteStatus.Success);
                                        }
                                        else
                                        {
                                            isSuccess = await promotionUserReceiveDetailRepo.ModifyUserReceiveDetailByStatus(orderId: orderEn.ID,
                                                                                                 promotionId: orderEn.PromotionID,
                                                                                                 userId: orderEn.UserID,
                                                                                                 picmID: picmid,
                                                                                                 errorMess: "领取成功",
                                                                                                 receiveStatus: PromotionExecuteStatus.Success);
                                        }
                                        #endregion

                                        #region 需要增加券限制统计
                                        if (isSuccess)
                                        {
                                            /// 单券领取成功 增加券限制统计
                                            await AddReceiveLimit(mallID: orderEn.MallID, promotionID: orderEn.PromotionID, picmID: picmid, userID: orderEn.UserID, timeStamp: timeStamp);
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        var errMess = "";
                                        #region 领取失败 获取失败原因
                                        if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage)
                                        {
                                            // 已达当日领取上限
                                            errMess = "券已领光";
                                        }
                                        else if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage)
                                        {
                                            // 已达用户领取上限
                                            errMess = "已达领取上限";
                                        }
                                        else if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.UserEDGetInventoryShortage)
                                        {
                                            // 已达用户当日领取上限
                                            errMess = "已达单日领取上限";
                                        }
                                        else if (sendCouponResultEn.Code == Coupon.API.ClientCode.APIClientCode.StockNotEnough)
                                        {
                                            // 券已领光
                                            errMess = "券已领光";
                                        }
                                        else
                                        {
                                            errMess = $"领取失败[{sendCouponResultEn.Code}]";
                                        }
                                        #endregion
                                        try
                                        {
                                            // 这个key是 最外层控制
                                            var key = $"YH_Entrance_Day_{orderEn.MallID}_{orderEn.PromotionID}";
                                            // 回退时直接增加就可以了
                                            proSessionRepo_Redis.IsOperationSessionCount(key: key, value: 1);

                                            var dayLimitCountKey = $"YH_DayLimit_{orderEn.MallID}_{orderEn.PromotionID}_{sendCouponResultEn.CVRID}";
                                            proSessionRepo_Redis.IsOperationSessionCount(key: dayLimitCountKey, value: 1);

                                            var userDayLimitCountKey = $"YH_UserDay_{orderEn.MallID}_{orderEn.PromotionID}_{sendCouponResultEn.CVRID}_{orderEn.UserID}";
                                            proSessionRepo_Redis.IsOperationSessionCount(key: userDayLimitCountKey, value: 1);
                                        }
                                        catch
                                        {

                                        }
                                        #region 修改领取详细
                                        await promotionUserReceiveDetailRepo.ModifyUserReceiveDetail(orderId: orderEn.ID,
                                                                                                     promotionId: orderEn.PromotionID,
                                                                                                     userId: orderEn.UserID,
                                                                                                     picmID: picmid,
                                                                                                     errorMess: errMess,
                                                                                                     receiveStatus: PromotionExecuteStatus.Failure);
                                        #endregion
                                    }
                                    #endregion
                                }
                                #endregion
                            }
                            #endregion

                            #region 券详细更改后 把订单改为完成
                            await promotionUserReceiveOrderRepo.ExecuteComplate(id: orderEn.ID, executeStatus: PromotionExecuteStatus.Success);
                            
                            #endregion
                            #endregion
                        }
                        else
                        {
                            #region 经确认若进入此处一般为参数方面的错误 未进入到发券操作 正常情况不会经过此处 
                            // 若进入则重新拉起任务 若任务重试次数超过3次则认定为领取超时
                            await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");                            ;
                            #endregion
                        }
                    }
                    catch
                    {
                        #region 进入此处一般为超时 更改任务状态重新拉起任务 若任务重试次数超过3次则认定为领取超时
                        await ModifyUserReceiveStatusByOverTime(orderId: orderEn.ID, errMess: "领取超时");
                        #endregion
                    }
                    #endregion
                }
                #endregion
                #endregion
            }
            res.Code = 1;
            return res;
        }

        #endregion

        #region hangfire调用-优惠核心回滚
        /// <summary>
        /// 优惠核心回滚
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> DiscountReset()
        {
            var res = new JobResponse();
            var isExists = await discountTaskRepo.IsExists();
            if(isExists)
            {
                var queueTaskEn = await discountTaskRepo.GetQueueTask();
                if(queueTaskEn!=null)
                {
                    var msg = "";
                    var request = new DeductRequest()
                    {
                        BusinessID = queueTaskEn.BusinessID,
                        BusiType = (BusiType)queueTaskEn.BusiType,
                        SceneID = (SceneType)queueTaskEn.SceneID,
                        SerialNo = queueTaskEn.SerialNo,
                        MallID = queueTaskEn.MallID,
                        UID = queueTaskEn.UserID,
                        RightID = queueTaskEn.RightsID
                    };
                    try
                    {
                        var commPageOffResult = await DiscountTaskService.Client.ServiceClient.GetInstance.DiscountDeduct(request);
                        if(commPageOffResult.Code==1 && commPageOffResult.Data!=null && commPageOffResult.Data.IsSuc)
                        {
                            await discountTaskRepo.ExecuteComplete(id: queueTaskEn.ID);

                            res.Code = 1;
                            return res;
                        }
                        else
                        {
                            msg = commPageOffResult.Message;
                            if(commPageOffResult.Data != null && !string.IsNullOrEmpty(commPageOffResult.Data.Msg))
                            {
                                msg = commPageOffResult.Data.Msg;
                            }
                        }
                    }
                    catch
                    {
                        msg = "回滚优惠核心超时";
                    }

                    // 进入这里就改状态 下次重新执行 
                    await discountTaskRepo.ResetTask(id: queueTaskEn.ID, msg: msg);

                }
            }
            res.Code = 1;
            return res;
        }
        #endregion


        #region 查询活动与优惠数据【定制--仅返回ID与状态】
        /// <summary>
        /// 查询活动与优惠数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionBatchDZResponse> GetBatchByIDList(GetBatchByIDListRequest request)
        {
            if (request == null)
            {
                return new PromotionBatchDZResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            if (request.PromotionIDList == null || request.PromotionIDList.Count == 0)
            {
                //不传参你查什么
                return new PromotionBatchDZResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            if (request.PromotionIDList.Count > 100)
            {
                //太多了查不了
                return new PromotionBatchDZResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = "请求ID不能超过一百"
                };
            }
            var promotionList = await promotionRepo.GetPromotions(idList: request.PromotionIDList, usedForType: request.UsedForType);
            if(promotionList == null || promotionList.Count < 1)
            {
                return new PromotionBatchDZResponse
                {
                    Code = CodeEnum.DataIsNull.GetValue(),
                    Message = "查询没有数据"
                };
            }
            var list = new List<PromotionBatchModel>();
            PromotionBatchModel model;
            foreach(var item in promotionList)
            {
                model = new PromotionBatchModel();
                model.ID = item.ID;
                model.Name = item.Name;
                model.Status = item.Status;
                if (item.StartTime > DateTime.Now)
                {
                    model.Stage = 1;
                }
                else if (item.StartTime <= DateTime.Now && item.EndTime > DateTime.Now)
                {
                    model.Stage = 2;
                }
                else
                {
                    model.Stage = 3;
                }
                if (request.UsedForType == PromotionUsedForType.Activity)
                {
                    if(model.Stage == 1 && item.IsNeedSign && item.SignStartTime.HasValue && item.SignEndTime.HasValue)
                    {
                        if(item.SignStartTime.Value<=DateTime.Now && item.SignEndTime.Value > DateTime.Now)
                        {
                            model.Stage = 2;
                        }
                    }
                }
                list.Add(model);
            }
            return new PromotionBatchDZResponse
            {
                Code = CodeEnum.Success.GetValue(),
                Message = CodeEnum.Success.GetDesc(),
                Data = list
            };
        }
        #endregion

        public async Task<UserGiftPackage> UpdateUserGiftPackage(long MallID, long UID, long GiftPackageRefID, long giftPackageID)
        {
            UserGiftPackage userGiftPackage = new UserGiftPackage();
            if (giftPackageID > 0)
            {
                userGiftPackage = await userGiftPackageRepo.FindOneAndUpdateAsync(t => t.MallID == MallID && t.UserID == UID && t.GiftPackageRefID == GiftPackageRefID && t.GiftPackageID == giftPackageID && t.IsGet == false, UserGiftPackageRepo.Update.Set("IsGet", true).Set("GetTime", DateTime.Now));
            }
            else
            {
                userGiftPackage = await userGiftPackageRepo.FindOneAndUpdateAsync(t => t.MallID == MallID && t.UserID == UID && t.GiftPackageRefID == GiftPackageRefID && t.IsGet == false, UserGiftPackageRepo.Update.Set("IsGet", true).Set("GetTime", DateTime.Now));
            }

            return userGiftPackage;
        }
    }
}
