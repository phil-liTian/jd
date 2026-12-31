using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Repository;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Custom.Entity;
using Mc.ClientUser.Service.ContractModel;
using System.Globalization;
using Mc.MallCardHelper;
using Newtonsoft.Json;

namespace Mc.Custom.ClientApp.Service
{
    public class ParkService
    {
        private static SCParkCouponRecordRepo SCParkCouponRecordRepo => RepositoryContainer.Resolve<SCParkCouponRecordRepo>();

        /// <summary>
        /// 送停车券
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<string>> BindParkCoupon(BindParkCouponRequest request, long UID)
        {
            // 绑定车牌
           var bindRes = await Mc.Park.Client.APIClient.GetInstance.BindCarAsync(new Park.Service.ContractModel.BindCarRequest
            {
                MallID = request.MallID,
                PlateNo = request.CarNo,
                UID = UID
            });

            if (request.Channel == 2)
            {
                return await BindParkCouponForCardLevel(request, UID);
            }

            var couponRes = await QueryConsume(new CommonRequest
            {
                MallID = request.MallID,
                UID = UID
            });
            if (couponRes.Code != 1)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = couponRes.Message
                };
            }
            var couponData = couponRes.Data;
            // 判断是否已领取
            if (await SCParkCouponRecordRepo.ExistsAsync(e => e.CID == couponData.CID && e.UID == UID && e.IsSuccess))
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "领取失败,请刷新页面重试"
                };
            }


            // 记录奖励信息
            var serialNo = DateTime.Now.Date.Ticks + couponData.CID + (int)Enum.RewardChannel.Conusme;
            var insert = Builders<SCParkCouponRecord>.Update.Set(g => g.Amount, couponData.Amount)
                .Set(g => g.Channel, Enum.RewardChannel.Conusme)
                .Set(g => g.CreateTime, DateTime.Now)
                .Set(g => g.CarNo, request.CarNo)
                .Set(g => g.Hours, couponData.Hours)
                .Set(g => g.MallID, request.MallID)
                .Set(g => g.CID, couponData.CID)
                .Set(g => g.UID, UID)
                .Set(g => g.SerialNo, serialNo.ToString())
                .Set(g => g.Timestap, DateTime.Now.Date.Ticks);
            var record = await SCParkCouponRecordRepo.FindOneAndUpdateAsync(e => e.SerialNo == serialNo.ToString(), insert, true);
            if (!record.IsSuccess)
            {
                // 送券逻辑
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "SendParkCoupon",
                    Args = new List<string> { request.CarNo, serialNo.ToString(), couponData.Hours.ToString(), DateTime.Now.Date.AddDays(2).AddSeconds(-1).ToString("yyyyMMddHHmmss") }
                })).ConfigureAwait(false);
                if (result.Code == 1)
                {
                    await SCParkCouponRecordRepo.FindOneAndUpdateAsync(e => e.ID == record.ID, Builders<SCParkCouponRecord>.Update.Set(g => g.IsSuccess, true));
                    return new ContractModel.ResponseModel<string>
                    {
                        Data = $"你本次消费获取：停车券（{couponData.Hours}小时）,有效期：自然天2日有效"
                    };
                }
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"停车券领取失败," + result.Message
                };
            }
            return new ContractModel.ResponseModel<string>
            {
                Code = 0,
                Message = "当日消费已领取过停车券"
            };
        }

        public async Task<QueryParkInfoResponse> QueryParkInfo(QueryParkInfoRequest request)
        {
            // 停车信息
            var parkRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetParkFee",
                Args = new List<string> { request.CarNo }
            })).ConfigureAwait(false);
            if (parkRes.Code != 1)
            {
                return new QueryParkInfoResponse
                {
                    Code = 0,
                    Message = "查询停车信息失败"
                };
            }
            var parkInfo = JsonConvert.DeserializeObject<ParkDetailRes>(parkRes.Data);
            if(!string.IsNullOrEmpty(parkInfo.err_code))
            {
                return new QueryParkInfoResponse
                {
                    Code = 0,
                    Message = parkInfo.err_code_des
                };
            }
            parkInfo.carno = request.CarNo;
            // 查询优惠券信息
            var couponRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetParkCoupons",
                Args = new List<string> { request.CarNo }
            })).ConfigureAwait(false);
            var couponList = new List<CouponDetail>();
            if (couponRes.Code == 1)
            {
                couponList = JsonConvert.DeserializeObject<CouponRes>(couponRes.Data).data;
            }
            return new QueryParkInfoResponse
            {
                Data = new QueryParkInfoModel
                {
                    ParkDetail = parkInfo,
                    CouponList = couponList.Where(e => e.status == "可用").ToList()
                }
            };
        }

        public async Task<QueryConsumeResponse> QueryConsume(CommonRequest request)
        {
            // 查询当日是否已有奖励
            //if (await SCParkCouponRecordRepo.ExistsAsync(e => e.UID == request.UID && e.IsSuccess
            //    && e.Channel == Enum.RewardChannel.Conusme && e.Timestap == DateTime.Now.Date.Ticks))
            //{
            //    return new QueryConsumeResponse
            //    {
            //        Code = 0,
            //        Message = "此券您已领取"
            //    };
            //}
            // 会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new QueryConsumeResponse
                {
                    Code = 0,
                    Message = cardRes.Message
                };
            }

           var consumeListRes = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(new Consume.Service.ContractModel.GetConsumeListRequest
            {
                MallID = request.MallID,
                UserID = request.UID,
                PageIndex = 1,
                PageSize = 20,
                ConsumeStartTime = DateTime.Now.Date,
                ConsumeEndTime = DateTime.Now.Date.AddDays(1),
            });
            if (consumeListRes.Code == 1 && consumeListRes.Data != null && consumeListRes.Data.consumeHistoryList != null)
            {
                // 总消费金额
                var consume = consumeListRes.Data.consumeHistoryList.OrderByDescending(e=>e.CreateTime).FirstOrDefault();
                if (consume == null) 
                {
                    return new QueryConsumeResponse
                    {
                        Code = 0,
                        Message = "当日单笔消费未达到停车券领取额度"// 200元
                    };
                }
               
                if (await SCParkCouponRecordRepo.ExistsAsync(e => e.UID == request.UID && e.IsSuccess
                    && e.Channel == Enum.RewardChannel.Conusme && e.CID == consume.ID))
                {
                    return new QueryConsumeResponse
                    {
                        Code = 0,
                        Message = "此券您已领取"
                    };
                }
                var maxAmount = consume.Amount;
                var couponHours = 0;
                // 银卡VIP消费满200元至600元（不含）赠送2小时免停机会，消费600元及以上赠送4小时免停机会
                // 铂金卡VIP、星钻卡VIP消费满200元及以上赠送4小时停车机会
                if (cardRes.Data.CardTitle.Contains("星钻卡") || (cardRes.Data.CardTitle.Contains("铂金卡")&& maxAmount >= 200))
                {
                    couponHours = 4;
                }
                if (cardRes.Data.CardTitle.Contains("银卡") && maxAmount >= 200)
                {
                    couponHours = 2;
                    if (maxAmount >= 600)
                        couponHours = 4;
                    //var currentDate = DateTime.Now;
                    //// 银卡》600 4小时
                    //return new QueryConsumeResponse
                    //{
                    //    Data = new QueryConsumeModel
                    //    {
                    //        CID = consume.ID,
                    //        Amount = maxAmount,
                    //        Hours = couponHours,
                    //        CouponType = "停车券",
                    //        CouponExp = $"{couponHours}小时抵扣券",
                    //        UsefulTime = currentDate.ToString("yyyy-MM-dd") + "~" + currentDate.AddDays(1).ToString("yyyy-MM-dd")
                    //    }
                    //};
                }
                if (couponHours > 0)
                {
                    var currentDate = DateTime.Now;
                    // 普通会员消费满200元 赠2小时停车券1张（自然天2日有效）
                    return new QueryConsumeResponse
                    {
                        Data = new QueryConsumeModel
                        {
                            CID = consume.ID,
                            Amount = maxAmount,
                            Hours = couponHours,
                            CouponType = "停车券",
                            CouponExp = $"{couponHours}小时抵扣券",
                            UsefulTime = currentDate.ToString("yyyy-MM-dd") + "~" + currentDate.AddDays(1).ToString("yyyy-MM-dd")
                        }
                    };
                }
                return new QueryConsumeResponse
                {
                    Code = 0,
                    Message = $"{cardRes.Data.CardTitle}会员消息暂无停车优惠"
                };
            }
            return new QueryConsumeResponse
            {
                Code = 0,
                Message = "当日单笔消费未达到停车券领取额度"
            };
        }

        /// <summary>
        /// 会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CardLevelRightResponse> QueryRight(CommonRequest request)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new CardLevelRightResponse
                {
                    Code = 0,
                    Message = cardRes.Message
                };
            }

            var model = new CardLevelRightModel
            {
                CardLevel = cardRes.Data.CardTitle,
                CouponType = "停车券",
                Hours = 4
            };
            var filter = SCParkCouponRecordRepo.Filter.Where(e => e.UID == request.UID && e.IsSuccess
                    && e.Channel == Enum.RewardChannel.CardLevel && e.CardLevel == cardRes.Data.CardTitle);
            // 每月一张 4小时的
            var current = DateTime.Now;
            if (cardRes.Data.CardTitle.Contains("银卡"))
            {
                var startDate = new DateTime(current.Year, current.Month, 1);
                model.UsefulTime = startDate.ToString("yyyy-MM-dd") + "~" + startDate.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
                filter = SCParkCouponRecordRepo.Filter.And(filter, SCParkCouponRecordRepo.Filter.Where(e => e.Timestap == DateTime.Now.Month));
            }
            // 每周一张 4小时的
            else if (cardRes.Data.CardTitle.Contains("铂金卡"))
            {
                model.UsefulTime = GetMondayDate(current).ToString("yyyy-MM-dd") + "~" + GetSundayDate(current).ToString("yyyy-MM-dd");
                filter = SCParkCouponRecordRepo.Filter.And(filter, SCParkCouponRecordRepo.Filter.Where(e => e.Timestap == GetWeekOfYear(DateTime.Now)));
            }
            else
            {
                return new CardLevelRightResponse
                {
                    Code = 0,
                    Message = "银卡或者铂金卡可享受该会员权益"
                };
            }

            // 查询是否已有奖励
            if (await SCParkCouponRecordRepo.ExistsAsync(filter))
            {
                return new CardLevelRightResponse
                {
                    Code = 0,
                    Message = "此券您已领取"
                };
            }

            return new CardLevelRightResponse
            {
                Data = model
            };
        }

        private async Task<ContractModel.ResponseModel<string>> BindParkCouponForCardLevel(BindParkCouponRequest request, long UID)
        {
            var rightRule = await QueryRight(new CommonRequest
            {
                MallID = request.MallID,
                UID = UID
            });
            if (rightRule.Code != 1)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = rightRule.Message
                };
            }
            // 记录奖励信息
            var timestap = GetWeekOfYear(DateTime.Now);
            var endTime = GetSundayDate(DateTime.Now);
            if (rightRule.Data.CardLevel.Contains("银卡"))
            {
                endTime = LastDayOfMonth(DateTime.Now);
                timestap = DateTime.Now.Month;
            }
            var serialNo = DateTime.Now.Date.Ticks + UID + (int)Enum.RewardChannel.CardLevel;
            var insert = Builders<SCParkCouponRecord>.Update
                .Set(g => g.Channel, Enum.RewardChannel.CardLevel)
                .Set(g => g.Hours, 4)
                .Set(g => g.CardLevel, rightRule.Data.CardLevel)
                .Set(g => g.CreateTime, DateTime.Now)
                .Set(g => g.CarNo, request.CarNo)
                .Set(g => g.MallID, request.MallID)
                .Set(g => g.UID, UID)
                .Set(g => g.SerialNo, serialNo.ToString())
                .Set(g => g.Timestap, timestap);
            var record = await SCParkCouponRecordRepo.FindOneAndUpdateAsync(e => e.SerialNo == serialNo.ToString(), insert, true);
            if (!record.IsSuccess)
            {
                // 送券逻辑
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "SendParkCoupon",
                    Args = new List<string> { request.CarNo, serialNo.ToString(), record.Hours.ToString(), endTime.Date.AddDays(1).AddSeconds(-1).ToString("yyyyMMddHHmmss") }
                })).ConfigureAwait(false);
                if (result.Code == 1)
                
                await SCParkCouponRecordRepo.FindOneAndUpdateAsync(e => e.ID == record.ID, Builders<SCParkCouponRecord>.Update.Set(g => g.IsSuccess, true));
                return new ContractModel.ResponseModel<string>
                {
                    Data = $"你本次获取：停车券（4小时）",
                    Message = endTime.ToString("yyyy-MM-dd HH:mm:ss")
                };
            }

            return new ContractModel.ResponseModel<string>
            {
                Code = 0,
                Message = "此券您已领取"
            };
        }

        //// <summary>
        /// 取得某月的最后一天
        /// <param name="datetime">要取得月份最后一天的时间</param>
        /// <returns></returns>
        /// </summary>
        public DateTime LastDayOfMonth(DateTime datetime)
        {
            return datetime.AddDays(1 - datetime.Day).AddMonths(1).AddDays(-1);
        }

        private int GetWeekOfYear(DateTime dt)
        {
            GregorianCalendar gc = new GregorianCalendar();
            int weekOfYear = gc.GetWeekOfYear(dt, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
            return weekOfYear;
        }

        /// <summary> 
        /// 计算某日起始日期（礼拜一的日期） 
        /// </summary> 
        /// <param name="someDate">该周中任意一天</param> 
        /// <returns>返回礼拜一日期，后面的具体时、分、秒和传入值相等</returns> 
        public DateTime GetMondayDate(DateTime someDate)
        {
            int i = someDate.DayOfWeek - DayOfWeek.Monday;
            if (i == -1) i = 6;// i值 > = 0 ，因为枚举原因，Sunday排在最前，此时Sunday-Monday=-1，必须+7=6。 
            TimeSpan ts = new TimeSpan(i, 0, 0, 0);
            return someDate.Subtract(ts);
        }

        /// <summary> 
        /// 计算某日结束日期（礼拜日的日期） 
        /// </summary> 
        /// <param name="someDate">该周中任意一天</param> 
        /// <returns>返回礼拜日日期，后面的具体时、分、秒和传入值相等</returns> 
        public DateTime GetSundayDate(DateTime someDate)
        {
            int i = someDate.DayOfWeek - DayOfWeek.Sunday;
            if (i != 0) i = 7 - i;// 因为枚举原因，Sunday排在最前，相减间隔要被7减。 
            TimeSpan ts = new TimeSpan(i, 0, 0, 0);
            return someDate.Add(ts);
        }
    }
}
