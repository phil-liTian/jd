using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.IFS;
using Mc.Custom.Code;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class IFSService
    {
        #region 个人中心定制组件

        public async Task<IFSGetUserInfoResponse> GetUserInfo(IFSGetUserInfoRequest request)
        {
            var result = new IFSGetUserInfoResponse();
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.mid,
                UID = request.uid,
            });
            if (userRes.Code != 1)
            {
                result.Code = userRes.Code;
                result.Message = userRes.Message;
                return result;
            }
            result.Data.UserName = userRes.Data.NickName;
            result.Data.Avatar = userRes.Data.Avatar;
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.mid,
                UserID = request.uid,
            });
            if (mallcardRes.Code != 1)
            {
                result.Code = mallcardRes.Code;
                result.Message = mallcardRes.Message;
                return result;
            }
            result.Data.CardNo = mallcardRes.Data.CardNo;
            result.Data.CardTitle = mallcardRes.Data.CardTitle;
            result.Data.CardPic = mallcardRes.Data.CardPhoto;
            result.Data.CardLevel = (int)mallcardRes.Data.CardLevel;
            result.Data.Bonus = mallcardRes.Data.Bonus;

            //钻石卡 - 邀请制
            if (mallcardRes.Data.CardLevel == ClientUser.Enum.CardLevel.Level5)
            {
                //暂时计算全部消费金额
                Mc.Consume.Service.ContractModel.GetConsumeListResponse consumeList;
                int _pageSize = 100;
                int _pageIndex = 1;
                do
                {
                    consumeList = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(new Consume.Service.ContractModel.GetConsumeListRequest()
                    {
                        MallID = request.mid,
                        UserID = request.uid,
                        PageSize = _pageSize,
                        PageIndex = _pageIndex,
                        ConsumeStartTime = new DateTime(2010, 01, 01),
                        ConsumeEndTime = DateTime.Now,
                    });
                    if (consumeList.Code == 1 && consumeList.Data.Count > 0 && consumeList.Data.consumeHistoryList != null)
                    {
                        foreach (var item in consumeList.Data.consumeHistoryList)
                        {
                            result.Data.ConsumeAmount += item.Amount;
                        }
                    }
                    _pageIndex++;
                } while (consumeList.Data != null && consumeList.Data.consumeHistoryList != null && consumeList.Data.consumeHistoryList.Count == _pageSize);
            }
            else
            {
                //白金卡使用保级计算 - 等级有效期也使用CRM结果
                if (mallcardRes.Data.CardLevel == ClientUser.Enum.CardLevel.Level4)
                {
                    var mallcardSaveRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardPreDeConditionAsync(new GetMallCardPreDeConditionRequest()
                    {
                        MallID = request.mid,
                        UserID = request.uid,
                    });
                    //存在 code:6 暂无数据
                    if (mallcardSaveRes.Code == 1 && mallcardSaveRes.Data != null)
                    {
                        result.Data.UpCardTitle = mallcardSaveRes.Data.TitleBefore;
                        result.Data.ConsumeAmount = mallcardSaveRes.Data.MallCardConditionValue;
                        result.Data.UpConsumeAmount = mallcardSaveRes.Data.ConditionValue;
                        result.Data.ExpirationDate = mallcardSaveRes.Data.EndTime.ToString("yyyy年MM月dd日");
                    }
                    else
                    {
                        result.Data.UpCardTitle = mallcardRes.Data.CardTitle;
                    }
                    //result.Code = mallcardSaveRes.Code;
                    //result.Message = mallcardSaveRes.Message;
                    //return result;
                }
                else
                {
                    //白金卡以下 - 使用升降级记录计算
                    var mallCardUpRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new GradeMarginConditionModelRequest
                    {
                        MallID = request.mid,
                        UserID = request.uid,
                    });
                    if (mallCardUpRes.Code != 1)
                    {
                        result.Code = mallCardUpRes.Code;
                        result.Message = mallCardUpRes.Message;
                        return result;
                    }
                    if (mallCardUpRes.Data.GradeConditionList != null)
                    {
                        if (mallCardUpRes.Data.GradeConditionList.Count > 0)
                        {
                            var res = mallCardUpRes.Data.GradeConditionList[0];
                            result.Data.UpCardTitle = mallCardUpRes.Data.MemberCardName;
                            result.Data.ConsumeAmount = res.CurrentConditionValue;
                            result.Data.UpConsumeAmount = res.ConditionSumValue;
                            //var info = new GetMallCardUpConditionModel
                            //{
                            //    MemberCardName = mallCardUpRes.Data.MemberCardName,
                            //    MemberCardID = mallCardUpRes.Data.MemberCardID,
                            //    CurrentMemberCardID = mallCardUpRes.Data.CurrentMemberCardID,
                            //    CurrentMemberCardName = mallCardUpRes.Data.CurrentMemberCardName,
                            //    ConditionSumValue = res.ConditionSumValue,
                            //    ConditionValue = res.ConditionValue,
                            //    CurrentConditionValue = res.CurrentConditionValue
                            //};
                        }
                    }
                }
            }

            //没有等级有效期时，使用升降级记录计算，展示为未来(不含今日)最接近【最近升降级记录】的日期。例：2020-12-25升级。今天为2021-12-24，则展示为2021-12-25；今天为2021-12-25，则展示2022-12-25；今天为2021-12-26，则展示2022-12-25。
            if (string.IsNullOrWhiteSpace(result.Data.ExpirationDate))
            {
                //默认到期时间
                DateTime expirationDate = new DateTime(DateTime.Now.Year, 12, 31);
                //获取最近升降级记录
                var gradeRecordRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeRecordAsync(new GetGradeRecordRequest()
                {
                    MallID = request.mid,
                    UserID = request.uid,
                });
                if (gradeRecordRes.Code != 1)
                {
                    result.Code = gradeRecordRes.Code;
                    result.Message = gradeRecordRes.Message;
                    return result;
                }
                if (gradeRecordRes.Data != null && gradeRecordRes.Data.Where(e=>e.CreateTime.HasValue).Count() > 0)
                {
                    expirationDate = gradeRecordRes.Data.Where(e => e.CreateTime.HasValue)
                            .Max(o => o.CreateTime.Value);
                }
                if (expirationDate.Year < DateTime.Now.Year)
                {
                    expirationDate = expirationDate.AddYears(DateTime.Now.Year - expirationDate.Year);
                }
                if (expirationDate.DayOfYear <= DateTime.Now.DayOfYear)
                {
                    expirationDate = expirationDate.AddYears(1);
                }
                result.Data.ExpirationDate = expirationDate.Date.ToString("yyyy年MM月dd日");
            }
            return result;
        }




        #endregion

        #region 我的积分
        /// <summary>
        /// 获取积分信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<IFSGetPointInfoResponse> GetPointInfo(IFSGetPointInfoRequest request)
        {
            var result = new IFSGetPointInfoResponse();
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.mid,
                UID = request.uid,
            });
            if (userRes.Code != 1)
            {
                result.Code = userRes.Code;
                result.Message = userRes.Message;
                return result;
            }
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.mid,
                UserID = request.uid,
            });
            if (mallcardRes.Code != 1)
            {
                result.Code = mallcardRes.Code;
                result.Message = mallcardRes.Message;
                return result;
            }
            result.Data.Bonus = mallcardRes.Data.Bonus;

            var clearBonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsAsync(new UserExpiredBounsRequest()
            {
                MallID = request.mid,
                UserID = request.uid,
            });
            if (clearBonusRes.Code != 1)
            {
                result.Code = clearBonusRes.Code;
                result.Message = clearBonusRes.Message;
                return result;
            }

            result.Data.ClearBonus = clearBonusRes.Data.Bonus;
            result.Data.ClearTime = clearBonusRes.Data.ClearTime;

            //var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsync(new BonusHistoryCModelRequest()
            //{
            //    MallID = request.mid,
            //    UserID = request.uid,

            //});

            return result;
        }

        /// <summary>
        /// 获取积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<IFSGetPointListResponse> GetPointList(IFSGetPointListRequest request)
        {
            var result = new IFSGetPointListResponse();
            var bonusListRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(new BonusHistoryCModelRequest()
            {
                MallID = request.mid,
                UserID = request.uid,
                PageIndex = request.pageIndex,
                PageSize = request.pageSize,
            });
            if (bonusListRes.Code != 1)
            {
                result.Code = bonusListRes.Code;
                result.Message = bonusListRes.Message;
                return result;
            }
            result.Data = bonusListRes.Data.BonusHistoryList.Select(o => new IFSPointListItemModel()
            {
                Bonus = o.Bonus,
                IsConsume = o.BonusAction == ClientUser.Enum.BonusAction.Cost,
                BonusType = o.BonusType,
                BonusTime = o.BonusTime,
                ShopName = o.Remark2,
                Desc = o.Desc,
            });
            return result;
        }
        #endregion

        public async Task<GetMallCardUpConditionResponse> GetMallCardUpCondition(GetMallCardUpConditionRequest request)
        {
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new GradeMarginConditionModelRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (mallCardRes.Code != 1)
            {
                return new GetMallCardUpConditionResponse { Code = mallCardRes.Code, Message = mallCardRes.Message };
            }
            if (mallCardRes.Data.GradeConditionList != null)
            {
                if (mallCardRes.Data.GradeConditionList.Count > 0)
                {
                    var res = mallCardRes.Data.GradeConditionList[0];
                    var info = new GetMallCardUpConditionModel
                    {
                        MemberCardName = mallCardRes.Data.MemberCardName,
                        MemberCardID = mallCardRes.Data.MemberCardID,
                        CurrentMemberCardID = mallCardRes.Data.CurrentMemberCardID,
                        CurrentMemberCardName = mallCardRes.Data.CurrentMemberCardName,
                        ConditionSumValue = res.ConditionSumValue,
                        ConditionValue = res.ConditionValue,
                        CurrentConditionValue = res.CurrentConditionValue

                    };

                    return new GetMallCardUpConditionResponse
                    {
                        Code = 1,
                        Data = info
                    };
                }
            }

            return new GetMallCardUpConditionResponse { Code = 1, Data = new GetMallCardUpConditionModel { MemberCardName = mallCardRes.Data.MemberCardName }, Message = mallCardRes.Message };

        }

        public async Task<GetMallCardUpConditionResponse> GetMemberGradeConsumption(GetMallCardUpConditionRequest request)
        {

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new GetMallCardUpConditionResponse
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }

            string clientSystemTime = DateTime.Now.ToString("yyyy-MM-dd");// HH:mm:ss
            //cardRes.Data.RefID = "510100201707240183";
            //request.MallID = 10222;
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberGradeConsumption",
                Args = new List<string> { clientSystemTime, cardRes.Data.RefID }
            })).ConfigureAwait(false);

            if (member.Code != 1)
            {
                return new GetMallCardUpConditionResponse { Code = member.Code, Message = member.Message };
            }
            var memberResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<IFSMemberModel>(member.Data);

            if (memberResObj.data != null)
            {
                if (memberResObj.data.memberDetails != null && memberResObj.data.memberDetails.Length > 0)
                {
                    List<Memberdetail> mlist = memberResObj.data.memberDetails.OrderByDescending(item => item.cycle).ToList(); //对数组根据第一列数排序一下

                    var res = mlist[0];
                    var info = new GetMallCardUpConditionModel
                    {
                        MemberCardName = res.upDownGradeName,
                        //MemberCardID = cardRes.Data.MemberCardID,
                        //CurrentMemberCardID = mallCardRes.Data.CurrentMemberCardID,
                        CurrentMemberCardName = cardRes.Data.CardTitle,
                        ConditionSumValue = res.totalIntegral,
                        ConditionValue = res.totalIntegral,
                        CurrentConditionValue = res.salesSum,
                        Type = res.type,
                        Cycle = res.cycle,
                        TotalMoney = res.totalMoney,
                        Consumemoney = res.consumemoney

                    };

                    return new GetMallCardUpConditionResponse
                    {
                        Code = 1,
                        Data = info
                    };
                }
                else //最高等级
                {
                    var info = new GetMallCardUpConditionModel
                    {
                        MemberCardName = @"",
                        CurrentMemberCardName = cardRes.Data.CardTitle,
                        TotalMoney = memberResObj.data.totalSalesamount,

                    };

                    return new GetMallCardUpConditionResponse
                    {
                        Code = 1,
                        Data = info
                    };
                }
            }
            return new GetMallCardUpConditionResponse { Code = 0, Data = new GetMallCardUpConditionModel { MemberCardName = cardRes.Data.CardTitle }, Message = member.Message };

        }

        /// <summary>
        /// 9.修改会员资料
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UpdateMemberResponse> UpdateMember(UpdateMemberRequest request)
        {

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            });

            if (cardRes.Code != 1)
            {
                MallCardPostRequestV2 reqPMC = new MallCardPostRequestV2()
                {
                    UserInfo = $"{{\"UserName\":\"{request.userName}\",\"Gender\":\"{request.sex}\",\"Birthday\":\"{request.birthTime}\",\"Remark1\":\"{request.COMPANY_NAME}\",\"Remark2\":\"{request.BUILDING_NO}\",\"Remark3\":\"{request.BUSINESS_TYPE}\",\"Remark4\":\"{request.INTEREST}\",\"Remark10\":\"CL040\",\"UpdateTime\":\"{DateTime.Now}\"}}",
                    MallCardPostCModel = new MallCardPostCModel()
                    {
                        MallID = request.MallID,
                        Mobile = request.Mobile,
                        Pwd = request.Pwd,
                        OauthID = request.OauthID,
                        SNSType = request.SNSType,
                        DataSource = request.DataSource,
                        BusinessSourceID = 20000,
                        BusinessSourceData = "IFS定制注册"
                    }
                };

                var resUser = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);

                return new UpdateMemberResponse
                {
                    Code = resUser.Code,
                    Message = resUser.Message
                };

            }

            //if (!string.IsNullOrEmpty(request.OauthID))
            //{
            //    var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.MallID, UID = cardRes.Data.UID });
            //    if (userRes.Code == 1)
            //    {
            //        if (string.IsNullOrEmpty(userRes.Data.OpenID))
            //        {
            //            UserPostRequestV2 postuser = new UserPostRequestV2()
            //            {
            //                UserPostCModel = new UserPostCModel()
            //                {
            //                    MallID = request.MallID,
            //                    Mobile = request.Mobile,
            //                    OpenID = request.OauthID,
            //                    SNSType = request.SNSType,
            //                    DataSource = request.DataSource
            //                }
            //            };
            //            var postUserRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(postuser);
            //            if (postUserRes.Code != 1)
            //            {
            //                return new UpdateMemberResponse
            //                {
            //                    Code = postUserRes.Code,
            //                    Message = postUserRes.Message
            //                };
            //            }
            //        }
            //    }
            //}


            var vipcode = cardRes.Data.RefID;

            if (request.sex == "2")
            {//女
                request.sex = "0";
            }
            //vipcode = "510100201711280005";
            var param = new Dictionary<string, string>() {
                    {"vipCode",vipcode},
                    {"userName",request.userName},
                    {"sex",request.sex},
                    {"birthTime",request.birthTime},
                    {"COMPANYNAME",request.COMPANY_NAME},
                    {"BUILDINGNO",request.BUILDING_NO},
                    {"BUSINESSTYPE",request.BUSINESS_TYPE},
                    {"INTEREST",request.INTEREST},
                    {"ClubCode", "CL040"}
            };

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "UpdateUser",
                Args = new List<string> { JsonConvert.SerializeObject(param) }
            })).ConfigureAwait(false);

            if (member.Code != 1)
            {
                return new UpdateMemberResponse
                {
                    Code = member.Code,
                    Message = member.Message
                };
            }

            return new UpdateMemberResponse
            {
                Code = 1
            };
        }

        /// <summary>
        /// 获取会员信息【通过手机号，获取会员信息】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMemberResponse> GetMemberByVipCode(GetMallCardUpConditionRequest request)
        {

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberByMobileInner",
                Args = new List<string> { request.Mobile }
            })).ConfigureAwait(false);

            if (member.Code != 1)
            {
                return new GetMemberResponse { Code = member.Code, Message = member.Message };
            }
            var memberResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GetMemberByMobileInner>(member.Data);

            if (memberResObj.data != null)
            {
                var memberdata = memberResObj.data;

                var memberinfo = new GetMemberModel
                {
                    UserName = memberdata.userName,
                    Birthday = memberdata.birthTime,
                    Gender_New = memberdata.sex,
                    COMPANYNAME = memberdata.companyName,
                    BUILDINGNO = memberdata.buildingNo,
                    BUSINESSTYPE = memberdata.businessType,
                    INTEREST = memberdata.interest
                };


                return new GetMemberResponse
                {
                    Code = 1,
                    Data = memberinfo
                };
            }
            else
            {
                return new GetMemberResponse { Code = 0, Message = memberResObj.status.msg };

            }

        }


        /// <summary>
        /// 微信登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> wxLogin(GetMallCardUpConditionRequest request)
        {

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginWXAsync(new WXLoginRequest
            {
                MallID = request.MallID,
                OauthID = request.OpenID
            });

            return new ResponseModel
            {
                Code = cardRes.Code,
                Message = cardRes.Message
            };

        }


        #region 无牌车
        /// <summary>
        /// 无牌车进出场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> NoCarEnterOrExit(NoCarEnterOrExitRequest request)
        {
            // 时间戳校验
            var secretKey = "20210401";
            var timestamp = request.TimeStamp.DES64Decrypt(secretKey);
            if (string.IsNullOrEmpty(timestamp))
            {
                return new ResponseModel<string> { Code = 0, Message = "时间戳解密异常" };
            }
            long nowTimestamp = long.Parse(DateTime.Now.ToTimestampMs()); ;//本地时间 ,豪秒 级时间戳
            var timediff = nowTimestamp - long.Parse(timestamp);
            if (timediff > 120 * 1000) //超过30秒；
            {
                // 超时
                return new ResponseModel<string> { Code = -1 };
            }
            var method = request.Type == 1 ? "UnlicensedCarScanEnter" : "UnlicensedCarScanExit";
            var res = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = method,
                Args = new List<string> { request.ParkCode, request.OpenID, request.DeviceId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
            })).ConfigureAwait(false);
            var resObj = res.Data.ToObject<NoPlateResult>();
            if (resObj == null)
            {
                return new ResponseModel<string> { Code = 0, Message = "接口异常,请重试" };
            }
            if (resObj.resCode != 0)
            {
                if (request.Type == 2 && resObj.resCode == 3)
                    return new ResponseModel<string> { Code = 2, Data = resObj.virtualPlate };
                return new ResponseModel<string> { Code = 0, Message = resObj.resMsg };
            }
            return new ResponseModel<string> { Data = resObj.virtualPlate };
        }

        /// <summary>
        /// 无牌车场内码出场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> NoCarInnerExit(NoCarBaseRequest request)
        {
            var res = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "SearchVirtualPlateForCPS",
                Args = new List<string> { request.ParkCode, request.OpenID, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
            })).ConfigureAwait(false);
            var resObj = res.Data.ToObject<NoPlateResult>();
            if (resObj == null)
            {
                return new ResponseModel<string> { Code = 0, Message = "接口异常,请重试" };
            }
            if (resObj.resCode != 0)
            {
                if (resObj.resCode == 3)
                    return new ResponseModel<string> { Code = 2, Data = resObj.virtualPlate };
                return new ResponseModel<string> { Code = 0, Message = resObj.resMsg };
            }
            return new ResponseModel<string> { Data = resObj.virtualPlate };
        }
        #endregion
    }

    public class NoPlateResult
    {
        /// <summary>
        /// 响应代码 0：正常,1:错误  2：签名错误  3：直接出场，无需支付
        /// </summary>
        public int resCode { get; set; }
        /// <summary>
        /// 响应消息(错误消息)
        /// </summary>
        public string resMsg { get; set; }
        /// <summary>
        /// 虚拟车牌
        /// </summary>
        public string virtualPlate { get; set; }
    }

}
