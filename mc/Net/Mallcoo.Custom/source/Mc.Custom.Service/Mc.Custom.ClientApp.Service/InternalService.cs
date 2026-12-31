using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel.Internal;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.Entity;
using Mc.Gift.ClientApp.Service.ContractModel;
using Mc.Tuan.API.ContractModel.TuanList;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Linq;
using System.Threading.Tasks;
using TuanSort = Mc.Tuan.Enum.TuanSort;

namespace Mc.Custom.ClientApp.Service
{
    public class InternalService
    {
        public static ConsumptionInfoRepo consumptionInfoRepo => RepositoryContainer.Resolve<ConsumptionInfoRepo>();

        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> QrSendCoupon(QrSendCouponRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel();

            //检查是否是当天的码
            if (request.TradeTime.Date != DateTime.Today)
            {
                res.Code = 0;
                res.Message = "交易时间不合法";
                return res;
            }


            //查询会员
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest { CardNO = request.CardNo, MallID = request.MallID });
            if (mallCardRes.Code != 1)
            {
                res.Code = 0;
                res.Message = mallCardRes.Message;
                return res;
            }

            var consumptionInfo = await consumptionInfoRepo.GetAsync(e => e.MallID == request.MallID
                && e.TradeSerialNo == request.TradeSerialNo);
            if (consumptionInfo == null)
            {
                var updator = Builders<ConsumptionInfo>.Update
                    .Set(e => e.UID, mallCardRes.Data.UID).Set(e => e.UserName, mallCardRes.Data.UserName)
                    .Set(e => e.Mobile, mallCardRes.Data.Mobile).Set(e => e.CardID, mallCardRes.Data.RefID)
                    .Set(e => e.CardNo, mallCardRes.Data.CardNo).Set(e => e.RightTime, 120)
                    .Set(e => e.CreateTime, DateTime.Now).Set(e => e.MallID, request.MallID)
                    .Set(e => e.PosID, request.PosID).Set(e => e.ShopCode, request.ShopCode)
                    .Set(e => e.TradeAmount, request.TradeAmount).Set(e => e.TradeSerialNo, request.TradeSerialNo)
                    .Set(e => e.TradeTime, request.TradeTime);

                // 记录消费流水
                await consumptionInfoRepo.FindOneAndUpdateAsync(ConsumptionInfoRepo.Filter.Where(e => e.MallID == request.MallID
                        && e.TradeSerialNo == request.TradeSerialNo), updator, true);
            }

            //查询是否参加了满赠
            #region 满赠(废弃)
            //var relationreq = ObjectMapperManager.DefaultInstance.GetMapper<QrSendCouponRequest, GetForRelationParam>().Map(request);
            //var relationRes = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetForRelationAsync(relationreq);
            //if (relationRes.Code != Incentive.Service.Code.ServiceCode.Success)
            //{
            //    res.Code = 0;
            //    res.Message = relationRes.Message;
            //    return res;
            //}

            ////如果没有，则送券
            //if (!relationRes.Data)
            //{
            //    //投放ID
            //    var config = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "QrSendCoupon_PICMID" });
            //    var PICMID = -1L;
            //    if (config.Code != 1)
            //    {
            //        res.Code = 0;
            //        res.Message = config.Message;
            //        return res;
            //    }

            //    if (!long.TryParse(config.Data.ConfigValue, out PICMID))
            //    {
            //        res.Code = 0;
            //        res.Message = "不合法的投放ID";
            //        return res;
            //    }

            //    //发券
            //    var bussinessID = Guid.NewGuid().ToString("N");
            //    var sendCoupon = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
            //    {
            //        ChangeChannel = CouponChangeChannelV2.Promotion,
            //        IsAllSuccess = true,
            //        MallID = request.MallID,
            //        ReceiveState = ReceiveState.Receive,
            //        UserList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo> {
            //            new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo {
            //                                  BussinessID= bussinessID,
            //                                  CardNo =  mallCardRes?.Data?.CardNo,
            //                                  Mobile= mallCardRes?.Data?.Mobile,
            //                                  PICMID = PICMID ,
            //                                  TraceID = bussinessID,
            //                                  UserID=mallCardRes.Data.UID
            //                              }
            //        },
            //        ChangePlatform = CouponChangePlatformV2.WiXin
            //    };
            //    var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(sendCoupon);
            //    if (couponResult.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            //    {
            //        res.Code = 0;
            //        res.Message = couponResult.Message;
            //        return res;
            //    }

            //    //记录满赠
            //    var saveRelationReq = ObjectMapperManager.DefaultInstance.GetMapper<QrSendCouponRequest, SaveForRelationParam>().Map(request);

            //    var saveRelationRes = await Mc.Incentive.Service.Client.APIClient.GetInstance.SaveForRelationAsync(saveRelationReq);
            //    if (saveRelationRes.Code != Incentive.Service.Code.ServiceCode.Success)
            //    {
            //        res.Code = 0;
            //        res.Message = saveRelationRes.Message;
            //        return res;
            //    }
            //} 
            #endregion

            res.Code = 1;
            return res;
        }

        /// <summary>
        /// 查询商场商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetEShopGoodsModelResponse> GetEShopGoodsList(GetEShopGoodsModelRequest request)
        {
            var goodsListModel = new EShopGoodsListModel();

            request.PageSize = request.Type == 0 ? request.PageSize / 2 : request.PageSize;
            if (request.Type == 0 || request.Type == 1)
            {
                // var tuanListResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetTuanList", new List<string> { request.MallID.ToString(), request.CategoryID, (request.PageIndex - 1).ToString(), (request.PageSize).ToString() })).ConfigureAwait(false);

                long cid = 0;
                long.TryParse(request.CategoryID, out cid);

                var tuanListResult = await Tuan.Service.Client.APIClient.GetInstance.GetListAsync(new GetTuanList()
                {
                    MallID = request.MallID,
                    CategoryID = cid,
                    pageIndex = request.PageIndex,
                    pageSize = request.PageSize,
                    ShowLimit = request.ShowLimit
                });

                if (tuanListResult.Code == 1 && tuanListResult.Data != null && tuanListResult.Data.Count > 0)// && tuanListResult.Data.Tuans)// 成功
                {
                    goodsListModel.TuanList = tuanListResult.Data.Tuans.Select(e =>
                    {
                        return new EShopGoodsModel
                        {
                            ID = e.ID.ToString(),
                            Name = e.Name,
                            BigImage = string.IsNullOrEmpty(e.SmallImage) ? e.BigImage : e.SmallImage,
                            BImage = e.BigImage,
                            SmallImage = e.SmallImage,
                            Price = Convert.ToDouble(e.Price),
                            IsRemind = e.BeginTime > DateTime.Now,
                            StartTime = e.BeginTime.ToString("yyyy.MM.dd"),
                            EndTime = e.EndTime.ToString("yyyy.MM.dd"),
                            Weight = e.Weight
                        };
                    }).ToList();
                    goodsListModel.Count = goodsListModel.TuanList.Count;
                }
            }
            if (request.Type == 0 || request.Type == 2)
            {
                // var giftListResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetGiftInfoList", new List<string> { request.MallID.ToString(), request.CategoryID, request.PageIndex.ToString(), (request.PageSize).ToString() })).ConfigureAwait(false);
                long gid = 0;
                long.TryParse(request.CategoryID, out gid);
                var giftListResult = await Gift.Client.APIClient.GetInstance.GetListAsync(new GiftInfoListRequest()
                {
                    MallID = request.MallID,
                    CategoryID = gid,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                });

                if (giftListResult.Code == 1 && giftListResult.Data != null && giftListResult.Data.Count > 0)// 成功
                {
                    goodsListModel.GiftList = giftListResult.Data.Select(e =>
                    {
                        return new EShopGoodsModel
                        {
                            ID = e.ID.ToString(),
                            Name = e.Name,
                            BigImage = string.IsNullOrEmpty(e.Thumbnail) ? e.Photo : e.Thumbnail,
                            BImage = e.Photo,
                            SmallImage = e.Thumbnail,
                            Price = e.Bonus,
                            StartTime = e.OnlineTime.ToString().Split(' ')[0].Replace("/", "."),
                            EndTime = e.OfflineTime.ToString().Split(' ')[0].Replace("/", "."),
                            Weight = e.OrderRank,
                            IsGift = true,
                            ExchangeEndTime = e.ExchangeEndTime.ToString().Split(' ')[0].Replace("/", "."),
                            ExchangeStartTime = e.ExchangeStartTime.ToString().Split(' ')[0].Replace("/", ".")
                        };
                    }).ToList();
                    goodsListModel.Count += goodsListModel.GiftList.Count;
                }
            }
            if (request.Type == 0 || request.Type == 3)
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest
                {
                    MallID = request.MallID,
                    ConfigKey = "Hgy_GiftChildTypeID"
                });
                if (config.Code == 1 && config.Data != null)
                {
                    request.CategoryID = config.Data.ConfigValue;
                }
                var giftListResult = await Gift.Client.APIClient.GetInstance.GetListAsync(new GiftInfoListRequest()
                {
                    MallID = request.MallID,
                    CategoryID = request.CategoryID.ToLong(),
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                });

                if (giftListResult.Code == 1 && giftListResult.Data != null && giftListResult.Data.Count > 0)
                {
                    goodsListModel.GiftChildList = giftListResult.Data.Select(e =>
                    {
                        return new EShopGoodsModel
                        {
                            ID = e.ID.ToString(),
                            Name = e.Name,
                            BigImage = string.IsNullOrEmpty(e.Thumbnail) ? e.Photo : e.Thumbnail,
                            BImage = e.Photo,
                            SmallImage = e.Thumbnail,
                            Price = e.Bonus,
                            StartTime = e.OnlineTime.ToString().Split(' ')[0].Replace("/", "."),
                            EndTime = e.OfflineTime.ToString().Split(' ')[0].Replace("/", "."),
                            Weight = e.OrderRank,
                            IsGift = true,
                            ExchangeEndTime = e.ExchangeEndTime.ToString().Split(' ')[0].Replace("/", "."),
                            ExchangeStartTime = e.ExchangeStartTime.ToString().Split(' ')[0].Replace("/", ".")
                        };
                    }).ToList();
                    goodsListModel.Count += goodsListModel.GiftChildList.Count;
                }
            }
            return new GetEShopGoodsModelResponse
            {
                Code = 1,
                Data = goodsListModel,
            };
        }


        /// <summary>
        /// 线下使用优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> VerifyThirdPartyOfflineDiscount(VerifyThirdPartyDiscountOfflineRequest request)
        {
            var res = new ContractModel.ResponseModel { Code = 1 };
            var consumptionInfo = await consumptionInfoRepo.GetAsync(e => e.TradeSerialNo == request.SerialNo);
            if (consumptionInfo == null)
            {
                res.Code = 0;
                res.Message = "优惠不存在";
            }
            else if (consumptionInfo.IsVerify)
            {
                res.Code = 0;
                res.Message = "优惠已被使用";
            }
            else
            {
                var updator = Builders<ConsumptionInfo>.Update.Set(e => e.IsVerify, true).Set(e => e.UsedTime, DateTime.Now);
                await consumptionInfoRepo.FindOneAndUpdateAsync(e => e.TradeSerialNo == request.SerialNo, updator);
            }

            return res;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> GetOrAddThirdPartyDiscount(GetOrAddThirdPartyDiscountRequest request)
        {
            var res = new ContractModel.ResponseModel { Code = 1 };
            var consumptionInfo = await consumptionInfoRepo.GetAsync(e => e.TradeSerialNo == request.SerialNo);
            if (consumptionInfo == null)
            {
                var updator = Builders<ConsumptionInfo>.Update.Set(e => e.MallID, request.MallID == 0 ? 10221 : request.MallID)
                    .Set(e => e.TradeSerialNo, request.SerialNo).Set(e => e.RightTime, 120).Set(e => e.CreateTime, DateTime.Now);
                consumptionInfo = await consumptionInfoRepo.FindOneAndUpdateAsync(e => e.TradeSerialNo == request.SerialNo, updator, true);
                if (consumptionInfo.IsVerify)
                {
                    res.Code = 0;
                    res.Message = "优惠已被使用";
                }
            }
            if (consumptionInfo.IsVerify)
            {
                res.Code = 0;
                res.Message = "优惠已被使用";
            }
            return res;
        }

        /// <summary>
        /// 核销优惠信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> VerifyThirdPartyDiscount(VerifyThirdPartyDiscountRequest request)
        {
            var res = new ContractModel.ResponseModel
            {
                Code = 1
            };
            if (request.MallID == 0 || string.IsNullOrEmpty(request.DeduIds) || string.IsNullOrEmpty(request.CardID))
            {
                res.Code = 0;
                res.Message = "传入的参数不合法";
                return res;
            }
            var today = DateTime.Now.Date;
            var tomorrow = DateTime.Now.Date.AddDays(1);
            var filter = ConsumptionInfoRepo.Filter.Where(e => e.MallID == request.MallID && !e.IsVerify && e.CreateTime > today && e.CreateTime < tomorrow
                    && e.TradeSerialNo == request.DeduIds && e.CardID == request.CardID);
            if (!string.IsNullOrEmpty(request.PosID))
            {
                filter = ConsumptionInfoRepo.Filter.And(filter, ConsumptionInfoRepo.Filter.Where(e => e.PosID == request.PosID));
            }
            var updator = Builders<ConsumptionInfo>.Update.Set(e => e.IsVerify, true).Set(e => e.UsedTime, DateTime.Now);
            var rel = await consumptionInfoRepo.FindOneAndUpdateAsync(filter, updator);
            if (rel == null)
            {
                res.Code = 0;
                res.Message = "优惠不存在或已被使用";
                return res;
            }
            return res;
        }


        /// <summary>
        /// 查询优惠信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ThirdPartyDiscountResponse> GetThirdPartyDiscount(ThirdPartyDiscountRequest request)
        {
            var res = new ThirdPartyDiscountResponse();
            if (request.MallID == 0)
            {
                res.Code = 0;
                res.Message = "商场ID不正确";
                return res;
            }
            var today = DateTime.Now.Date;
            var tomorrow = DateTime.Now.Date.AddDays(1);
            var filter = ConsumptionInfoRepo.Filter.Where(e => e.MallID == request.MallID && !e.IsVerify && e.CreateTime > today && e.CreateTime < tomorrow);
            if (!string.IsNullOrEmpty(request.CardID))
            {
                filter = ConsumptionInfoRepo.Filter.And(filter, ConsumptionInfoRepo.Filter.Where(e => e.CardID == request.CardID));
            }
            else if (!string.IsNullOrEmpty(request.Mobile))
            {
                filter = ConsumptionInfoRepo.Filter.And(filter, ConsumptionInfoRepo.Filter.Where(e => e.Mobile == request.Mobile));
            }
            else if (request.UID > 0)
            {
                filter = ConsumptionInfoRepo.Filter.And(filter, ConsumptionInfoRepo.Filter.Where(e => e.UID == request.UID));
            }
            else
            {
                res.Code = 0;
                res.Message = "传入的参数不合法";
                return res;
            }

            var consumptionInfo = await consumptionInfoRepo.GetAsync(filter);
            if (consumptionInfo == null)
            {
                res.Code = 0;
                res.Message = "无有效的优惠信息";
                return res;
            }
            res.Data = new ThirdPartyDiscountModel
            {
                DeduIds = consumptionInfo.TradeSerialNo,
                DeduAmount = 0,
                DeduMinutes = consumptionInfo.RightTime,
                PosID = consumptionInfo.PosID
            };
            return res;
        }

        /// <summary>
        /// 查询团购分类信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<TuanCategoryListModelResponse> GetTuanCategory(ContractModel.Internal.TuanListRequest request)
        {
            var tuanCategoryListModel = new ContractModel.Internal.TuanCategoryListModel();

            var categoryListResult = await Tuan.Service.Client.APIClient.GetInstance.GetCategorysAsync(new GetCategoryList()
            {
                MallID = request.MallID
            });

            if (categoryListResult.Code == 1 && categoryListResult.Data != null && categoryListResult.Data.Count > 0)
            {
                tuanCategoryListModel.TuanCategoryList = categoryListResult.Data.Select(e =>
                {
                    return new TuanCategoryModel
                    {
                        Id = e.Id,
                        Name = e.Name,
                        Weight = e.Weight,
                    };
                }).ToList();
                tuanCategoryListModel.Count = tuanCategoryListModel.TuanCategoryList.Count;
            }

            return new TuanCategoryListModelResponse
            {
                Code = 1,
                Data = tuanCategoryListModel,
            };
        }

        /// <summary>
        /// 查询团购商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<TuanListModelResponse> GetTuanListByKeyWord(ContractModel.Internal.TuanListRequest request)
        {
            var goodsListModel = new ContractModel.Internal.TuanListModel();


            long cid = 0;
            long.TryParse(request.CategoryID, out cid);
            var tuanListResult = await Tuan.Service.Client.APIClient.GetInstance.GetListAsync(new GetTuanList()
            {
                MallID = request.MallID,
                CategoryID = cid,
                pageIndex = request.pageIndex,
                pageSize = request.pageSize,
                TuanName = request.KeyWord,
                ShowLimit = request.ShowLimit
            });

            if (tuanListResult.Code == 1 && tuanListResult.Data != null && tuanListResult.Data.Count > 0)// && tuanListResult.Data.Tuans)// 成功
            {

                goodsListModel.TuanList = tuanListResult.Data.Tuans.Select(e =>
                {
                    return new TuanModel
                    {
                        ID = e.ID.ToString(),
                        Name = e.Name,
                        BigImage = string.IsNullOrEmpty(e.SmallImage) ? e.BigImage : e.SmallImage,
                        BImage = e.BigImage,
                        SmallImage = e.SmallImage,
                        Price = Convert.ToDouble(e.Price),
                        IsRemind = e.BeginTime > DateTime.Now,
                        StartTime = e.BeginTime.ToString("yyyy.MM.dd"),
                        EndTime = e.EndTime.ToString("yyyy.MM.dd"),
                        Weight = e.Weight,
                        MarketPrice = Convert.ToDouble(e.MarketPrice),
                    };
                }).ToList();
                goodsListModel.Count = goodsListModel.TuanList.Count;
            }


            return new TuanListModelResponse
            {
                Code = 1,
                Data = goodsListModel,
            };
        }

        /// <summary>
        /// 查询团购商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<TuanListModelResponse> GetTuanListDetail(ContractModel.Internal.TuanListRequest request)
        {
            var goodsListModel = new ContractModel.Internal.TuanListModel();

            var catIds = request.CatIDs != null && request.CatIDs.Length != 0 ? request.CatIDs[0] : 0;//团购分类（目前只能选择一种）

            var tuanListResult = await Tuan.Service.Client.APIClient.GetInstance.GetListAsync(new GetTuanList()
            {
                MallID = request.MallID,
                CategoryID = catIds,
                pageIndex = request.pageIndex,
                pageSize = request.pageSize,
                TuanName = request.KeyWord,
                ShowLimit = request.ShowLimit,
                TuanSort = (TuanSort)request.TuanSort
            });

            if (tuanListResult.Code == 1 && tuanListResult.Data != null && tuanListResult.Data.Count > 0)
            {
                goodsListModel.TuanList = tuanListResult.Data.Tuans.Select(e => new TuanModel
                {
                    ID = e.ID.ToString(),
                    Name = e.Name,
                    BigImage = string.IsNullOrEmpty(e.SmallImage) ? e.BigImage : e.SmallImage,
                    BImage = e.BigImage,
                    SmallImage = e.SmallImage,
                    Price = Convert.ToDouble(e.Price),
                    IsRemind = e.BeginTime > DateTime.Now,
                    StartTime = e.BeginTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = e.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Weight = e.Weight,
                    MarketPrice = Convert.ToDouble(e.MarketPrice),
                    TotalSaled = e.Saled,
                    Type = e.Type.ToString()
                }).ToList();

                goodsListModel.Count = goodsListModel.TuanList.Count;
            }


            return new TuanListModelResponse
            {
                Code = 1,
                Data = goodsListModel,
            };
        }

    }
}
