using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MinFa;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity.MinFa;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 民发集团
    /// </summary>
    public class MinFaService
    { 
        #region 大会员同步相关接口
        /// <summary>
        /// 民发集团同步数据记录
        /// </summary>
        public static MLong_CustomRepostory<MinFaMemberSyncRecord> minFaMemberSyncRecordRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<MinFaMemberSyncRecord>>();

        /// <summary>
        /// 民发集团同步数据记录
        /// </summary>
        public static MLong_CustomRepostory<MinFaSalesDataSyncRecord> minFaSalesDataSyncRecordRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<MinFaSalesDataSyncRecord>>();
        /// <summary>
        /// 会员同步增量数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> MinFaBind(MinFaBindRequest request)
        {
            #region 大会员数据同步
            var Record = new MinFaMemberSyncRecord
            {
                MallID = request.Mallid,
                UID = request.UID,
                Mobile = request.Mobile,
            };
            #region 查询会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID
            });
            if (cardRes.Code!=1) 
            {
                Record.Remarks = $"获取会员信息失败：{cardRes.Message}";
                await minFaMemberSyncRecordRepo.InsertAsync(Record);
            }
            #endregion
            #region 获取用户信息
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Mallid,
                UID = request.UID
            });
            if (userRes.Code != 1)
            {
                Record.Remarks = $"获取用户信息失败：{userRes.Message}";
                await minFaMemberSyncRecordRepo.InsertAsync(Record);
            }
            #endregion
            long? tagID;
            //查询配置
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "MinFa_MemberSyncTagID",
                MallID = request.Mallid
            });
            if (config.Code == 1 && config.Data != null)
            {
                try
                {
                    tagID = long.Parse(config.Data.ConfigValue);
                }
                catch (Exception)
                {
                    tagID = null;
                }
            }
            else
            {
                tagID = null;
            }
            await MemberSync(new MemberSyncRequest()
            {
                MallID = Record.MallID,
                UID = Record.UID,
                IDNum = userRes.Data.IDNum,
                RealName = userRes.Data.UserName,
                NickName = userRes.Data.NickName,
                Gender = userRes.Data.Gender_New .HasValue? userRes.Data.Gender_New.Value == Mc.Mall.Enum.GenderType.Male ? "男" : userRes.Data.Gender_New.Value == Mc.Mall.Enum.GenderType.Female ? "女" : "未知" : "",
                Birthday = userRes.Data.Birthday.HasValue ? userRes.Data.Birthday.Value.ToString("yyyy-MM-dd") : "",
                Mobile = cardRes.Data.Mobile,
                CardNo = cardRes.Data.CardNo,
                MallTagID = tagID,
                CardTitle = cardRes.Data.CardTitle,
                OpenTime = cardRes.Data.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                BindTime = cardRes.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                Bonus = cardRes.Data.Bonus
            });
            #endregion
            return new ResponseModel();
        }
        /// <summary>
        /// 会员同步存量数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> MemberSync(MemberSyncRequest request)
        {
            #region 数据
            var Record = new MinFaMemberSyncRecord
            {
                MallID = request.MallID,
                UID = request.UID,
                Mobile = request.Mobile,
            };
            #endregion
            Record.Birthday = request.Birthday;
            Record.RealName = request.RealName;
            Record.NickName = request.NickName;
            Record.Gender = request.Gender;
            Record.IDNum = request.IDNum;
            Record.CardNo = request.CardNo;
            Record.MallTagID = request.MallTagID;
            var dic = new Dictionary<string, string>()
                {
                    {"outer_user_id", Record.CardNo},
                    {"nickname", Record.NickName},
                    {"phone",Record.Mobile},
                };
            if (!string.IsNullOrEmpty(Record.RealName))
            {
                dic.Add("realname", Record.RealName);
            }
            if (!string.IsNullOrEmpty(Record.Gender))
            {
                dic.Add("gender", Record.Gender == "男" ? "1" : Record.Gender == "女" ? "2" : "0");
            }
            if (!string.IsNullOrEmpty(Record.IDNum))
            {
                dic.Add("id_card", Record.IDNum);
            }
            if (!string.IsNullOrEmpty(Record.Birthday))
            {
                dic.Add("birthday", Record.Birthday);
            }

            #region 商管公司  扩展字段
            var expand_feild = new Dictionary<string, string>()
            {
                    {"mem_card_no", Record.CardNo},//卡号
                    {"mem_card level", request.CardTitle},//会员卡等级
                    {"card_opening_time",request.OpenTime},//开卡时间
                    {"bind_time",request.BindTime},//绑定时间
                    {"current_integral",request.Bonus.ToString()},//绑定时间
                    {"mem_status", "正常" },
                    {"mem_source", "猫酷" },
            };
            dic.Add("expand_feild", Newtonsoft.Json.JsonConvert.SerializeObject(expand_feild));
            #endregion
            var thirdRes = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = request.MallID == 10008 ? 11982: request.MallID,
                Method = "CreateMembers",
                Args = new List<string>()
                    {
                        Newtonsoft.Json.JsonConvert.SerializeObject(dic)
                    }
            });
            var remarks = "";
            if (thirdRes.Code == 1)
            {
                var success = thirdRes.Data.GetJsonString("success");
                var error_message = thirdRes.Data.GetJsonString("error_message");
                var data = thirdRes.Data.GetJsonString("data");
                if (success == "True")
                {
                    remarks = $"会员同步成功；";
                    Record.ThirdMemberID = data;
                    #region 更新备注字段1
                    var userInfo = new
                    {
                        Remark1 = Record.ThirdMemberID,
                    };
                    var  reqPUser = new ClientUser.Service.ContractModel.UserPostRequestV2()
                    {
                        UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel()
                        {
                            ID = Record.UID,
                            MallID = request.MallID,
                        },
                        UserInfo = userInfo.ToJson(),
                    };
                    var updateRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(reqPUser);
                    if (updateRes.Code != 1)
                    {
                        remarks=$"{remarks}更新用户大会员ID失败：{updateRes.Message}；";
                    }
                    else 
                     {
                        remarks = $"{remarks}更新用户大会员ID成功；";
                    }
                    #endregion
                    if (Record.MallTagID.HasValue)
                    {
                        if (Record.MallTagID > 0)
                        {
                            var addTagRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new Mc.ClientUser.Service.ContractModel.AddMemberTagRequest()
                            {
                                MemberTagIDList = new List<long>() { Record.MallTagID.Value },
                                MallID = Record.MallID,
                                Mobile = Record.Mobile
                            }); ;
                            if (addTagRes.Code == 1)
                            {
                                Record.Remarks = $"{remarks}标签添加成功";
                                await minFaMemberSyncRecordRepo.InsertAsync(Record);
                            }
                            else
                            {

                                Record.Remarks = $"{remarks}标签添加失败:{addTagRes.Message}";
                                await minFaMemberSyncRecordRepo.InsertAsync(Record);
                            }
                        }
                        else
                        {
                            Record.Remarks = $"{remarks}标签为无效标签";
                            await minFaMemberSyncRecordRepo.InsertAsync(Record);
                        }
                    }
                    else 
                    {
                        Record.Remarks = $"{remarks}";
                        await minFaMemberSyncRecordRepo.InsertAsync(Record);
                    }
                }
                else
                {
                    if (request.PostIndex < 3)
                    {
                        request.PostIndex++;
                        new Task(async () => {
                            await MemberSync(request);
                        }).Start();
                    }
                    Record.Remarks = $"调用第三方接口失败：{error_message}";
                    await minFaMemberSyncRecordRepo.InsertAsync(Record);
                }
            }
            else
            {
                if (request.PostIndex < 3)
                {
                    request.PostIndex++;
                    new Task(async () => {
                        await MemberSync(request);
                    }).Start();
                }
                Record.Remarks = $"调用第三方接口失败：{thirdRes.Message}";
                await minFaMemberSyncRecordRepo.InsertAsync(Record);
            }
            return new ResponseModel() { };

        }
        /// <summary>
        /// 删除同步记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> DeleteMemberSyncRecord(BaseMallIdRequest request) 
        {
            await minFaMemberSyncRecordRepo.UpdateManyAsync(x => x.MallID == request.Mallid, Builders<MinFaMemberSyncRecord>.Update.Set(x => x.IsDel, true));
            return new ResponseModel();
        }
        #endregion

        #region 数据上报
        /// <summary>
        /// 消费积分数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ConsumeBonus(SubMQConsumeBonus request)
        {
            try
            {
                var minFaSalesDataSyncRecord = new MinFaSalesDataSyncRecord()
                {
                    MallID = request.MallID,
                    MallName = request.MallName,
                    ShopID = request.ShopID,
                    ShopName = request.ShopName,
                    ShopCode = request.ShopCode,
                    UserID = request.UserID,
                    UserName = request.UserName,
                    CardNo = request.CardNo,
                    Mobile = request.Mobile,
                    Amount = request.Amount,
                    TradeID = request.TradeID,
                    TradeNo = request.TradeNo,
                    TradeSerialNo = request.TradeSerialNo,
                    TradeTime = request.TradeTime,
                    PayType = request.PayType,
                    Logs = new List<string>()
                };

                if (await minFaSalesDataSyncRecordRepo.ExistsAsync(x=>x.MallID==request.MallID&&x.TradeID==request.TradeID)) 
                {
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = "该订单号已同步过"
                    };
                }
                await minFaSalesDataSyncRecordRepo.InsertAsync(minFaSalesDataSyncRecord);
                #region 查询商场名称
                var mallRes =  Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest {

                    MallID = request.MallID
                   }
                );
                if (mallRes.Code==1&& mallRes.Data!=null) 
                {
                    minFaSalesDataSyncRecord.MallName = mallRes.Data.MallName;
                }

                #endregion
                #region 查询openid
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UserID

                });
                if (userRes.Code != 1)
                {
                    await minFaSalesDataSyncRecordRepo.FindOneAndUpdateAsync(x => x.ID == minFaSalesDataSyncRecord.ID, Builders<MinFaSalesDataSyncRecord>.Update.Push(x => x.Logs, "获取用户信息失败：" + userRes.Message));
                    return new MQNoResultResponse()
                    {
                        Code= userRes.Code,
                        Message=userRes.Message
                    };               
                }
                minFaSalesDataSyncRecord.ThirdOpendID = userRes.Data.Remark1;
                if (string.IsNullOrEmpty(minFaSalesDataSyncRecord.UserName)) 
                {
                    minFaSalesDataSyncRecord.UserName = userRes.Data.NickName;
                }
                #endregion
                return await ConsumeBonus(minFaSalesDataSyncRecord);
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 0, Message = ex.Message };
            }
        }
        /// <summary>
        /// 消费数据
        /// </summary>
        /// <param name="record"></param>
        /// <param name="index"></param>
        /// <returns></returns>

        public static async Task<MQNoResultResponse> ConsumeBonus(MinFaSalesDataSyncRecord record,int index=0)
        {
            var dic = new Dictionary<string, string>()
                {
                    {"open_id", record.ThirdOpendID},
                    {"user_name", string.IsNullOrEmpty(record.UserName)?record.Mobile:record.UserName},
                    {"pay_time",record.TradeTime?.ToString("yyyy-MM-dd HH:mm:ss")??""},
                    {"order_time",record.TradeTime?.ToString("yyyy-MM-dd HH:mm:ss")??""},
                    {"order_amount",(record.Amount*100).ToString()},
                    {"order_no",!string.IsNullOrEmpty(record.TradeSerialNo)?record.TradeSerialNo:record.TradeID+"_"+record.MallID},
                    {"shop_id",record.ShopID.ToString()},
                    {"shop_name",record.ShopName},
                    {"store_name",record.MallName},
                    {"pay_method", !System.Enum.IsDefined(typeof(ClientUser.Enum.PayType),record.PayType)?"":record.PayType.GetDesc()},
                    {"transaction_id",!string.IsNullOrEmpty(record.TradeSerialNo)?record.TradeSerialNo:record.TradeID+"_"+record.MallID}
                };
            var thirdRes = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = record.MallID == 10008 ? 11982 : record.MallID,
                Method = "UserOrderAdd",
                Args = new List<string>()
                    {
                        Newtonsoft.Json.JsonConvert.SerializeObject(dic)
                    }
            });
            if (thirdRes.Code == 1)
            {
                var success = thirdRes.Data.GetJsonString("success");
                var error_message = thirdRes.Data.GetJsonString("error_message");
                var data = thirdRes.Data.GetJsonString("data");
                if (success == "True")
                {
                    await minFaSalesDataSyncRecordRepo.FindOneAndUpdateAsync(x => x.ID == record.ID, 
                        Builders<MinFaSalesDataSyncRecord>.Update.Push(x => x.Logs, "消费数据同步成功，会员系统订单ID为"+ data)
                        .Set(x=>x.UserName,record.UserName)
                        .Set(x=>x.ThirdOpendID,record.ThirdOpendID)
                        .Set(x => x.ThirdTradeID, data)
                     );
                }
                else
                {
                    await minFaSalesDataSyncRecordRepo.FindOneAndUpdateAsync(x => x.ID == record.ID,
                        Builders<MinFaSalesDataSyncRecord>.Update.Push(x => x.Logs, "消费数据同步失败:" + error_message)
                        .Set(x => x.UserName, record.UserName)
                        .Set(x => x.ThirdOpendID, record.ThirdOpendID)
                     );
                }
            }
            else
            {
                await minFaSalesDataSyncRecordRepo.FindOneAndUpdateAsync(x => x.ID == record.ID,
                       Builders<MinFaSalesDataSyncRecord>.Update.Push(x => x.Logs, "调用第三方接口失败:" + thirdRes.Message)
                       .Set(x => x.UserName, record.UserName)
                       .Set(x => x.ThirdOpendID, record.ThirdOpendID)
                    );
                if (thirdRes.Message.Contains("第三方接口超时"))//超时
                {
                    if (index < 2)
                    {
                        index++;
                        new Task(async () => {
                            await ConsumeBonus(record, index);
                        }).Start();
                    }
                }
            }
            return new MQNoResultResponse()
            {
                Code=1
            };
        }
        /// <summary>
        /// 退货退积分
        /// </summary>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ReturnConsumeBonus(MQReturnConsumeBonusRequest request)
        {
            var minFaSalesDataSyncRecord =await minFaSalesDataSyncRecordRepo.GetAsync(x=>x.MallID==request.Data.MallID&&x.TradeID==request.Data.TradeID);
            if (minFaSalesDataSyncRecord==null) 
            {
                return new MQNoResultResponse()
                {
                    Code=0,
                    Message="未查询到消费订单"

                };
            }
            if (string.IsNullOrEmpty(minFaSalesDataSyncRecord.ThirdTradeID))
            {
                return new MQNoResultResponse()
                {
                    Code = 0,
                    Message = "未查询到同步成功消费订单"

                };
            }
            minFaSalesDataSyncRecord=await minFaSalesDataSyncRecordRepo.FindOneAndUpdateAsync(x => x.ID == minFaSalesDataSyncRecord.ID,
                      Builders<MinFaSalesDataSyncRecord>.Update.Push(x => x.Logs, "退货信息金额"+ request.Data.ReturnAmount.ToString("F2")+",退货单号："+ request.Data.ReturnSerialNo)
                      .Set(x => x.ReturnAmount, request.Data.ReturnAmount)
                      .Set(x => x.ReturnSerialNo, request.Data.ReturnSerialNo)
                   );
            return await ReturnConsumeBonus(minFaSalesDataSyncRecord);
        }
        /// <summary>
        /// 退货数据
        /// </summary>
        /// <param name="record"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ReturnConsumeBonus(MinFaSalesDataSyncRecord record, int index = 0)
        {
            var dic = new Dictionary<string, string>()
                {
                    {"shop_id",record.ShopID.ToString()},
                    {"shop_name",record.ShopName},
                    {"open_id", record.ThirdOpendID},
                    {"mem_order_id", record.ThirdTradeID},
                    {"order_amount",(record.ReturnAmount*100).ToString()},
                    {"order_no",!string.IsNullOrEmpty(record.ReturnSerialNo)?record.ReturnSerialNo:record.TradeID+"_"+record.MallID+"_"+"return"},
                    {"parent_order_no",!string.IsNullOrEmpty(record.TradeSerialNo)?record.TradeSerialNo:record.TradeID+"_"+record.MallID},
                    {"transaction_id",!string.IsNullOrEmpty(record.TradeSerialNo)?record.ReturnSerialNo:record.TradeID+"_"+record.MallID+"_"+"return"}
                };
            var thirdRes = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = record.MallID == 10008 ? 11982 : record.MallID,
                Method = "UserOrderRefund",
                Args = new List<string>()
                    {
                        Newtonsoft.Json.JsonConvert.SerializeObject(dic)
                    }
            });
            if (thirdRes.Code == 1)
            {
                var success = thirdRes.Data.GetJsonString("success");
                var error_message = thirdRes.Data.GetJsonString("error_message");
                var data = thirdRes.Data.GetJsonString("data");
                if (success == "True")
                {
                    await minFaSalesDataSyncRecordRepo.FindOneAndUpdateAsync(x => x.ID == record.ID,
                        Builders<MinFaSalesDataSyncRecord>.Update.Push(x => x.Logs, "退货数据同步成功，会员系统订单ID为" + data)
                        .Set(x => x.ThirdReturnTradeID, data)
                     );
                }
                else
                {
                    await minFaSalesDataSyncRecordRepo.FindOneAndUpdateAsync(x => x.ID == record.ID,
                        Builders<MinFaSalesDataSyncRecord>.Update.Push(x => x.Logs, "消费数据同步失败:" + error_message)
                     );
                }
            }
            else
            {
                await minFaSalesDataSyncRecordRepo.FindOneAndUpdateAsync(x => x.ID == record.ID,
                       Builders<MinFaSalesDataSyncRecord>.Update.Push(x => x.Logs, "调用第三方接口失败:" + thirdRes.Message)
                    );
                if (thirdRes.Message.Contains("第三方接口超时"))//超时
                {
                    if (index < 2)
                    {
                        index++;
                        new Task(async () => {
                            await ReturnConsumeBonus(record, index);
                        }).Start();
                    }
                }
            }
            return new MQNoResultResponse()
            {
                Code = 1
            };
        }
        #endregion
        #region  券核销通知
        /// <summary>
        /// 券核销处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(ContractModel.Coupons.MQCouponUseNotifyModel notify)
        {
            try
            {
                #region 查询配置
                var MFProjectId = "12820002";
                //查询配置
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    ConfigKey = "MFProjectId",
                    MallID = notify.MallID
                });
                if (config.Code == 1 && config.Data != null)
                {
                    MFProjectId = config.Data.ConfigValue;
                }
                #endregion
                #region 查询会员信息
                var open_id = "";
                var phone = "";
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = notify.MallID,
                    UID = notify.UserID
                });
                if (cardRes.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = cardRes.Code,
                        Message = cardRes.Message
                    };
                }
                else
                {
                    open_id = cardRes.Data.Remark1;
                    phone = cardRes.Data.Mobile;
                }
                if (string.IsNullOrEmpty(open_id)) {
                    return new MQNoResultResponse()
                    {
                        Code =1,
                        Message = "没有查询到openid"
                    };
                }
                #endregion
                #region 获取券信息
                var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                {
                    MallID = notify.MallID,
                    VCode = notify.VCode
                });
                if (couponRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new MQNoResultResponse()
                    {
                        Code = couponRes.Code.GetValue(),
                        Message = couponRes.Message
                    };
                }
                #endregion
                var objs = new List<object>();
                IDictionary<string, string> obj = new Dictionary<string, string>() {
                        { "open_id",open_id},
                        {"name",notify.Name },
                        { "verification_mall_id",MFProjectId},
                        { "verification_mall",notify.OperatorMallName},
                        { "give_time",notify.SendTime.ToString("yyyy-MM-dd HH:mm:ss")},
                        { "verification_time", notify.OperatorTime.ToString("yyyy-MM-dd HH:mm:ss")},
                        { "coupon_no", notify.VCode},
                        { "phone",phone},
                        {"valid_begin_time",couponRes.Data.EnableTime.ToString("yyyy-MM-dd HH:mm:ss") },
                        {"valid_end_time",couponRes.Data.OverdueTime.ToString("yyyy-MM-dd HH:mm:ss") },
                };
                if (notify.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
                {
                    obj.Add("verification_store_id", notify.OperatorShopID.ToString());
                    obj.Add("verification_store", notify.OperatorShopName);
                }
                if (couponRes.Data.Type == Mc.CouponCenter.Enum.CardVoucherType.Coupon)
                {
                    obj.Add("subsidy", (couponRes.Data.Subsidy * 100).ToString());
                    obj.Add("cost", (couponRes.Data.SingleCosts * 100).ToString());
                }
                objs.Add(obj);
                var thirdRes = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = notify.MallID == 10008 ? 11982 : notify.MallID,
                    Method = "CouponBatchInsert",
                    Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(new Dictionary<string, object>()
                        {
                            { "coupon_list", objs}
                        }
                    )}
                });
                if (thirdRes.Code == 1)
                {
                    var success = thirdRes.Data.GetJsonString("success");
                    var error_message = thirdRes.Data.GetJsonString("error_message");
                    var data = thirdRes.Data.GetJsonString("data");
                    if (success == "True")
                    {
                        return new MQNoResultResponse();
                    }
                    else
                    {

                        return new MQNoResultResponse()
                        {

                            Code = 0,
                            Message = error_message
                        };
                    }
                }
                else
                {
                    return new MQNoResultResponse()
                    {
                        Code = thirdRes.Code,
                        Message = thirdRes.Message
                    };
                }
            }
            catch (Exception ex)
            {

                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }

        }
        #endregion 

    }
}
