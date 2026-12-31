using Mc.Custom.ClientApp.Service.ContractModel.YJHJ;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.MallCardHelper;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel;
using System.Linq;
using Mc.Custom.Entity.YJHJ;
using Mc.Custom.BaseRepository.Mongo;
using MongoDB.Repository;
using Mc.Custom.Enum.XYTGH;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using Mc.Mall.Code;
using System.Dynamic;
using Mc.Custom.Util;
using Mc.Custom.ClientApp.Service.MQ;
using Mc.Custom.Entity.HJ;
using System.Threading;
using Mc.Custom.Entity.WHHJ;
using Newtonsoft.Json;
using System.Web;
using DnsClient;
using Mc.Custom.ClientApp.Service.ContractModel.IFS;
using Mc.MVip.Contract.Model.Comm;
using NPOI.SS.Formula.Functions;
using Mc.Custom.Client;
using Mc.Custom.ClientApp.Service.ContractModel.XH;
using Mc.Custom.Entity.Upgrade;
using Senparc.NeuChar.NeuralSystems;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 宜家荟聚 
    /// </summary>
    public class YJHJService:BaseBusiness
    {
        /// <summary>
        /// 车辆使用权益记录表
        /// </summary>
        private static MLong_CustomRepostory<YJHJPlateRightsRecord> plateRightRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<YJHJPlateRightsRecord>>();
        private static MLong_CustomRepostory<ChangeDoubleCardLog> ChangeDoubleCardLogResp => RepositoryContainer.Resolve<MLong_CustomRepostory<ChangeDoubleCardLog>>();
        private static MLong_CustomRepostory<ChangeDoubleCardLogV2> ChangeDoubleCardLogV2Resp => RepositoryContainer.Resolve<MLong_CustomRepostory<ChangeDoubleCardLogV2>>();

        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();

        private static MLong_CustomRepostory<WHHJShop> hjShopRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<WHHJShop>>();



        /// <summary>
        /// 获取开票
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<InvoiceSearchResponse> GetInvoiceList(InvoiceSearchRequest request)
        {
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,//10229
                Method = "QueryPaymentBill",
                Args = new List<string> { request.PlateNo, request.StartTime.ToString("yyyy-MM-dd HH:mm:ss"), request.EndTime.ToString("yyyy-MM-dd HH:mm:ss"), request.PageIndex.ToString(), request.PageSize.ToString() }
            })).ConfigureAwait(false);
            var billList = result.Data.ToObject<List<YJHJInvoiceModel>>();
            if (result.Code != 1)
            {
                return new InvoiceSearchResponse
                {
                    Code = 0,
                    Message = result.Message
                };
            }
            billList = billList.OrderByDescending(e => e.enter_time).ToList();
            string parkname = "";
            var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "HJ_ParkName"
            });
            if (mallExtention.Code == 1)
            {
                parkname = mallExtention.Data.ConfigValue;
            }
            billList.ForEach(s => s.park_name = parkname);
            return new InvoiceSearchResponse
            {
                Code = 1,
                Data = billList
            };
        }



        #region 荟聚 北京荟聚-停车场权益使用限制定制开发

        /// <summary>
        /// 查询 车辆可享受会员权益优惠(开发平台接口使用)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PlatePromotionResponse> GetPromotionByPlateNoForOpen(PlatePromotionRequest request)
        {
            var res = new PlatePromotionResponse();
            res.Data = null;
            #region 验证UID 验证车牌号
            if (string.IsNullOrEmpty(request.PlateNo))
            {
                res.Code = 0;
                res.Message = "车牌号不能为空";
                return res;
            }
            #endregion

            #region 判断是否 已使用 权益
            var checkResult = await CheckUseRightCount(request.PlateNo, request.MallID, null);
            if (checkResult.Item1)
            {//当天已使用优惠权益
                res.Code = 0;
                res.Message = checkResult.Item2;
                return res;
            }
            #endregion
            res.Code = 1;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<BindMallCardResponse>> BindMallCard(BindMallCardRequest request)
        {
            var response = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<BindMallCardResponse>();

            var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.Mallid,
                ConfigKey = "YJHJDoubleCard"
            });
            if (mallExtention.Code != 1)
            {
                response.Code = 0;
                response.Message = "未找到配置";
                return response;
                //throw new Exception("未找到配置");
            }
            YJHJConfig yJHJConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<YJHJConfig>(mallExtention.Data.ConfigValue);
            var userrequest = new MallCardGetRequest()
            {
                Mobile = request.mobile,
                MallID = request.Mallid
            };
            var mallCarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(userrequest);

            dynamic userinfo = new ExpandoObject();
            ((IDictionary<string, object>)userinfo).Add("Remark20", request.cardNo);
            ((IDictionary<string, object>)userinfo).Add("Remark12", request.AppID);
            if (mallCarddata.Code == 1)
            {
                var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Mallid,
                    Mobile = request.mobile
                });
                bool isnew;
                if (!string.IsNullOrEmpty(userdata.Data.Remark20))
                {
                    if (userdata.Data.Remark20 != request.cardNo)
                    {
                        response.Code = 0;
                        response.Message = "当前手机号已绑定荟聚会员";
                        return response;

                        //throw new Exception("当前手机号已绑定荟聚会员");
                    }

                    response.Code = 1;
                    response.Data = new BindMallCardResponse()
                    {
                        mallcooCardNo = mallCarddata.Data.CardNo,
                        newMember = false
                    };
                    return response;

                    //return new BindMallCardResponse()
                    //{
                    //    mallcooCardNo = mallCarddata.Data.CardNo,
                    //    newMember = false
                    //};
                }
                else
                {
                    isnew = true;
                }

                var htydatta = GetTVforObj<string, UserCModel>(userdata.Data, yJHJConfig.HTY);
                if (string.IsNullOrEmpty(htydatta))
                {
                    ((IDictionary<string, object>)userinfo).Add(yJHJConfig.HTY, request.remark18);
                }
                var ythdatta = GetTVforObj<string, UserCModel>(userdata.Data, yJHJConfig.YTH);
                if (string.IsNullOrEmpty(ythdatta))
                {
                    ((IDictionary<string, object>)userinfo).Add(yJHJConfig.YTH, "否");
                }

                var resultdata= await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(new MallCardPostRequestV2()
                {
                     MallCardPostCModel=new MallCardPostCModel()
                     {
                          ID=mallCarddata.Data.ID,
                         MallID =request.Mallid,
                          UID=userdata.Data.ID
                     },
                    UserInfo = Newtonsoft.Json.JsonConvert.SerializeObject(userinfo)
                });
                var changeCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new UpdateMallCardRequest()
                {
                    MallID = request.Mallid,
                    CardNO_get = mallCarddata.Data.CardNo,
                    UpdateDic = new Dictionary<string, string>()
                          {
                              { "MemberCardConfigID",""+yJHJConfig.bind}
                          }
                });
                if (resultdata.Code == 1&& changeCardResult.Code==1)
                {
                    if (isnew)
                    {
                        ChangeDoubleCardLog notify = new ChangeDoubleCardLog()
                        {
                            CardNo = mallCarddata.Data.CardNo,
                            OperateTime = DateTime.Now,
                            MallID = request.Mallid,
                            Type = 1,
                            YJToHJ = "否",
                            HJToYJ = request.remark18,
                            OpenCardTime = mallCarddata.Data.ApplyTime,
                            IsNew = mallCarddata.Data.ApplyTime.Date == DateTime.Now.Date ? "是" : "否",
                            CardId = mallCarddata.Data.ID,
                            CardName = mallCarddata.Data.CardTitle,
                            Mobile = mallCarddata.Data.Mobile,
                            UserId = userdata.Data.ID,
                            UserName = userdata.Data.UserName,
                            AppID = request.AppID,
                            AppName = request.AppName
                        };
                        await ChangeDoubleCardLogResp.InsertAsync(notify);
                    }
                    response.Code = 1;
                    response.Data = new BindMallCardResponse()
                    {
                        mallcooCardNo = mallCarddata.Data.CardNo,
                        newMember = false
                    };
                    return response;

                    //return new BindMallCardResponse()
                    //{
                    //    mallcooCardNo = mallCarddata.Data.CardNo,
                    //    newMember = false
                    //};
                }
                else
                {
                    response.Code = 0;
                    response.Message = resultdata.Message;
                    return response;
                    //throw new Exception(resultdata.Message);
                }
            }
            else
            {
                //宜家带给荟聚的新会员
                ((IDictionary<string, object>)userinfo).Add(yJHJConfig.YTH, "是");
                ((IDictionary<string, object>)userinfo).Add(yJHJConfig.HTY, request.remark18);
                await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(new MallCardPostRequestV2()
                {
                    MallCardPostCModel = new MallCardPostCModel()
                    {
                        Mobile = request.mobile,
                        CardTypeID = yJHJConfig.bind,
                        BusinessSourceID = 20000,
                        DataSource = Mall.Enum.DataSource.ShopDevice,
                        BusinessSourceData = "宜家荟聚双会员创建",
                        MallID = request.Mallid,
                        IsChangeCard = true
                    },
                    UserInfo = Newtonsoft.Json.JsonConvert.SerializeObject(userinfo)
                });
                _ = Task.Run(async () =>
                  {
                      ChangeDoubleCardLog notify = new ChangeDoubleCardLog()
                      {
                          OperateTime = DateTime.Now,
                          MallID = request.Mallid,
                          Type = 1,
                          YJToHJ="是",
                          HJToYJ=request.remark18,
                          AppID = request.AppID,
                          AppName = request.AppName
                      };
                      do
                      {
                          Thread.Sleep(1000);
                          var mallCarddata1 = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                          {
                              Mobile = request.mobile,
                              MallID = request.Mallid
                          });
                          if (mallCarddata1.Code == 1)
                          {
                              var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                              {
                                  MallID = request.Mallid,
                                  Mobile = request.mobile
                              });
                              notify.CardNo = mallCarddata1.Data.CardNo;
                              notify.OpenCardTime = DateTime.Now;
                              notify.IsNew = "是";
                              notify.CardId = mallCarddata1.Data.ID;
                              notify.CardName = mallCarddata1.Data.CardTitle;
                              notify.UserId = userdata.Data.ID;
                              notify.UserName = userdata.Data.UserName;
                              notify.Mobile = userdata.Data.Mobile;
                          }
                      } while (string.IsNullOrEmpty(notify.CardNo));
                      var count = await ChangeDoubleCardLogResp.CountAsync(x => x.MallID == request.Mallid && x.CardNo == notify.CardNo);
                      if (count == 0)
                      {
                          await ChangeDoubleCardLogResp.InsertAsync(notify);
                      }
                  });

                mallCarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    Mobile = request.mobile,
                    MallID = request.Mallid
                });
                if (mallCarddata.Code == 1)
                {
                    response.Code = 1;
                    response.Data = new BindMallCardResponse()
                    {
                        mallcooCardNo = mallCarddata.Data.CardNo,
                        newMember = true
                    };
                    return response;

                    //return new BindMallCardResponse()
                    //{
                    //    mallcooCardNo = mallCarddata.Data.CardNo,
                    //    newMember = true
                    //};
                }
                else
                {
                    response.Code = 0;
                    response.Message = "云CRM异步开卡中";
                    return response;
                    //throw new Exception("云CRM异步开卡中");
                }
            }
        }

        public async Task<bool> RefreshChangeDoubleCardLogAppInfo(BindUnBindYJMemberCardRequest request)
        {
            if (DateTime.Now >= new DateTime(2024, 7, 9))
            {
                return false;
            }
            //var log = await ChangeDoubleCardLogResp.GetAsync(e => e.MallID == request.Mallid && e.Mobile == request.CardNo);
            //if (log == null)
            //    return false;
            //log.AppID = request.AppID;
            //log.AppName = request.AppName;
            //await ChangeDoubleCardLogResp.UpdateOneAsync(e => e.ID == log.ID, log);
            //_ = Task.Run(async () =>
            // {
            List<ChangeDoubleCardLog> list = new List<ChangeDoubleCardLog>();

            list = await ChangeDoubleCardLogResp.GetListAsync(x => !string.IsNullOrEmpty(x.AppID), null, x => x.OperateTime, SortType.Descending, request.PageSize, request.PageIndex * request.PageSize);
            foreach (var x in list)
            {
                var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = x.MallID,
                    UID = x.UserId
                });
                if (userdata.Code == 1 && string.IsNullOrEmpty(userdata.Data.Remark12))
                {
                    var mallcardrequest = new MallCardGetRequest()
                    {
                        CardNO = x.CardNo,
                        MallID = x.MallID
                    };
                    var mallCarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallcardrequest);
                    if (mallCarddata.Code == 1)
                    {
                        dynamic userinfo = new
                        {
                            Remark12 = x.AppID
                        };
                        var resultdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(new MallCardPostRequestV2()
                        {
                            MallCardPostCModel = new MallCardPostCModel()
                            {
                                MallID = x.MallID,
                                UID = x.UserId,
                                ID = mallCarddata.Data.ID
                            },
                            UserInfo = Newtonsoft.Json.JsonConvert.SerializeObject(userinfo)
                        });
                    }
                }
            }
            //});
            return true;
        }

        public async Task<bool> UnBindMallCard(ContractModel.YJHJ.UnBindMallCardRequest request)
        {
            var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.Mallid,
                ConfigKey = "YJHJDoubleCard"
            });
            if (mallExtention.Code != 1)
            {
                throw new Exception("未找到配置");
            }
            YJHJConfig yJHJConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<YJHJConfig>(mallExtention.Data.ConfigValue);
            var mallcardrequest = new MallCardGetRequest()
            {
                CardNO = request.cardNo,
                MallID = request.Mallid
            };
            var mallCarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallcardrequest);
            if (mallCarddata.Code == 1)
            {

                var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Mallid,
                     UID = mallCarddata.Data.UID
                });
                if (userdata.Code==1)
                {
                    if (string.IsNullOrEmpty(userdata.Data.Remark20))
                    {
                        throw new Exception("当前会员未绑定宜家会员");
                    }
                    dynamic userinfo = new
                    {
                        Remark20 = "",
                        Remark12=request.AppID
                    };
                    var resultdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(new MallCardPostRequestV2()
                    {
                        MallCardPostCModel = new MallCardPostCModel()
                        {
                            ID = mallCarddata.Data.ID,
                            MallID = request.Mallid,
                            UID = userdata.Data.ID
                        },
                        UserInfo = Newtonsoft.Json.JsonConvert.SerializeObject(userinfo)
                    });
                    if (resultdata.Code != 1)
                    {
                        throw new Exception(resultdata.Message);
                    }
                    var changeCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new UpdateMallCardRequest()
                    {
                        MallID = request.Mallid,
                        CardNO_get = request.cardNo,
                        UpdateDic = new Dictionary<string, string>()
                          {
                              { "MemberCardConfigID",""+yJHJConfig.Unbind}
                          }
                    });
                    if (changeCardResult.Code != 1)
                    {
                        throw new Exception(changeCardResult.Message);
                    }
                    Entity.HJ.ChangeDoubleCardLog notify = new Entity.HJ.ChangeDoubleCardLog()
                    {
                        CardNo = mallCarddata.Data.CardNo,
                        OperateTime = DateTime.Now,
                        MallID = request.Mallid,
                        Type = 0,
                        CardId = mallCarddata.Data.ID,
                        CardName = mallCarddata.Data.CardTitle,
                        Mobile = mallCarddata.Data.Mobile,
                        OpenCardTime = mallCarddata.Data.ApplyTime,
                        UserId = userdata.Data.ID,
                        UserName = userdata.Data.UserName,
                        AppID = request.AppID,
                        AppName = request.AppName
                    };
                  await  ChangeDoubleCardLogResp.InsertAsync(notify);

                    //var flag = CustomRabbitClient.MQClient.Publish(Newtonsoft.Json.JsonConvert.SerializeObject(notify), CustomRabbitClient.YJHJDoubleMember, CustomRabbitClient.EXCHANGE);
                }
                else
                {
                    throw new Exception(userdata.Message);
                }
                return true;
            }
            else
            {
                throw new Exception(mallCarddata.Message);
            }
        }

        public async Task<bool> BingYJMemberCard(BindUnBindYJMemberCardRequest request)
        {
            var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.Mallid,
                ConfigKey = "YJHJStoreCode"
            });
            if (mallExtention.Code != 1)
            {
                throw new BaseCustomException(mallExtention.Message, 0);
            }

            var userrequest = new MallCardGetRequest()
            {
                MallID = request.Mallid
            };
            bool haswhere = false;
            if (!string.IsNullOrEmpty(request.CardNo))
            {
                userrequest.CardNO = request.CardNo;
                haswhere = true;
            }
            else if(request.UID>0)
            {
                userrequest.UserID = request.UID;
                haswhere = true;
            }
            if (!haswhere)
            {
                throw new Exception("必须传入用户信息");
            }

            var mallCarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(userrequest);
            if (mallCarddata.Code == 1)
            {
                var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Mallid,
                    UID = mallCarddata.Data.UID
                });
                var ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]+"";
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    Method = "IKEADualMember",
                    Args = new List<string>()
                    {
                        userdata.Data.Mobile,
                        mallCarddata.Data.CardNo,
                        mallExtention.Data.ConfigValue,
                        ip
                    },
                    MallID = request.Mallid
                });

                if (result.Code == 1)
                {
                    BingYJMemberCardResponse data= Newtonsoft.Json.JsonConvert.DeserializeObject<BingYJMemberCardResponse>(result.Data);
                    if (data.code =="0")
                    {
                        await BindMallCard(new BindMallCardRequest()
                        {
                            cardNo = data.data.familyId,
                            Mallid = request.Mallid,
                            mobile = userdata.Data.Mobile,
                            remark18 = data.data.newIkeaFamilyMember?"是":"否",
                            AppID = request.AppID,
                            AppName = request.AppName
                        });
                        return true;
                    }
                    else
                    {
                        if (data.code == "2006")
                        {
                            var hjBlacklistTag = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                            {
                                MallID = request.Mallid,
                                ConfigKey = "hjBlacklistTag"
                            });
                            if (hjBlacklistTag.Code == 1)
                            {
                                await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new AddMemberTagRequest()
                                {
                                    MallID = request.Mallid,
                                    Mobile = userdata.Data.Mobile,
                                    MemberTagIDList = new List<long> { Convert.ToInt32(hjBlacklistTag.Data.ConfigValue) },
                                    Remark = "宜家荟聚阿里云封控拦截用户"
                                });
                            }
                        }
                        throw new BaseCustomException(data.message,Convert.ToInt32(data.code));
                    }
                }
                throw new Exception(result.Message);
            }
            throw new Exception(mallCarddata.Message);
        }
        public async Task<bool> UnBingYJMemberCard(BindUnBindYJMemberCardRequest request)
        {
            var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.Mallid,
                ConfigKey = "YJHJStoreCode"
            });
            if (mallExtention.Code != 1)
            {
                throw new BaseCustomException(mallExtention.Message, 0);
            }
            var userrequest = new MallCardGetRequest()
            {
                MallID = request.Mallid
            };
            bool haswhere = false;
            if (!string.IsNullOrEmpty(request.CardNo))
            {
                userrequest.CardNO = request.CardNo;
                haswhere = true;
            }
            else if (request.UID > 0)
            {
                userrequest.UserID = request.UID;
                haswhere = true;
            }
            if (!haswhere)
            {
                throw new Exception("必须传入用户信息");
            }

            var mallCarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(userrequest);
            if (mallCarddata.Code == 1)
            {
                var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Mallid,
                    UID = mallCarddata.Data.UID
                });
                if (string.IsNullOrEmpty(userdata.Data.Remark20))
                {
                    throw new Exception("当前用户不是双会员");
                }

                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    Method = "UnboundIKEADualMember",
                    Args = new List<string>()
                    {
                        mallExtention.Data.ConfigValue,
                        mallCarddata.Data.CardNo
                    },
                    MallID = request.Mallid
                });

                if (result.Code == 1)
                {
                    UnBingYJMemberCardResponse data = Newtonsoft.Json.JsonConvert.DeserializeObject<UnBingYJMemberCardResponse>(result.Data);
                    if (data.code == "0")
                    {
                        await UnBindMallCard(new ContractModel.YJHJ.UnBindMallCardRequest()
                        {
                            cardNo = mallCarddata.Data.CardNo,
                            Mallid = request.Mallid,
                            AppID = request.AppID,
                            AppName = request.AppName
                        });
                        return true;
                    }
                    else
                    {
                        throw new BaseCustomException(data.message,Convert.ToInt32(data.code));
                    }
                }

                throw new Exception(result.Message);
            }
            throw new Exception("未知异常");
        }
        public async Task<bool> RefreshChangeDoubleCardLog(RefreshChangeDoubleCardLogRequest request)
        {
            //var list = await ChangeDoubleCardLogResp.GetListAsync(x => x.OperateTime >= new DateTime(2022, 1, 5, 0, 0, 0) && x.Type == 1);
            //foreach(var notify in list)
            //{
            //    var mallCarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            //    {
            //        CardNO = notify.CardNo,
            //        MallID = notify.MallID
            //    });
            //    if (mallCarddata.Code == 1)
            //    {
            //        var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            //        {
            //            MallID = notify.MallID,
            //            UID = mallCarddata.Data.UID
            //        });
            //        if (userdata.Code ==1)
            //        {
            //            bool updata = false;
            //            if (notify.HJToYJ != userdata.Data.Remark18)
            //            {
            //                updata = true;
            //                notify.HJToYJ = userdata.Data.Remark18;
            //            }
            //            if (notify.YJToHJ != userdata.Data.Remark19)
            //            {
            //                updata = true;
            //                notify.YJToHJ = userdata.Data.Remark19;
            //            }
            //            if (updata)
            //            {
            //                await ChangeDoubleCardLogResp.FindOneAndUpdateAsync(x => x.ID == notify.ID, notify);
            //            }
            //        }
            //    }
            //}
            //return true;
            //var mallCarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            //{
            //    CardNO = request.CardNo,
            //    MallID = request.Mallid
            //});
            //if (mallCarddata.Code == 1)
            //{
            //    var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            //    {
            //        MallID = request.Mallid,
            //        UID = mallCarddata.Data.UID
            //    });
            //    if (userdata.Code == 1)
            //    {
            //        Entity.HJ.ChangeDoubleCardLog notify = new Entity.HJ.ChangeDoubleCardLog()
            //        {
            //            CardNo = mallCarddata.Data.CardNo,
            //            OperateTime = request.OperateTime,
            //            MallID = request.Mallid,
            //            Type = request.Type,
            //            CardId = mallCarddata.Data.ID,
            //            CardName = mallCarddata.Data.CardTitle,
            //            Mobile = mallCarddata.Data.Mobile,
            //            OpenCardTime = mallCarddata.Data.ApplyTime,
            //            UserId = userdata.Data.ID,
            //            UserName = userdata.Data.UserName,
            //            HJToYJ = userdata.Data.Remark18,
            //            YJToHJ = userdata.Data.Remark19,
            //            IsNew = request.OperateTime.Date == request.OpenCardTime.Date ? "是" : "否",
            //        };
            //        await ChangeDoubleCardLogResp.InsertAsync(notify);
            //    }
            //}

            int pageIndex = 1, pageSize = 1000;
            List<ChangeDoubleCardLog> changeDoubleCardLogList = new List<ChangeDoubleCardLog>();
            while (true)
            {
                var list = await ChangeDoubleCardLogResp.TupleList(null, null, null, SortType.Ascending, null, null, pageIndex, pageSize);
                if (list != null && list.Item1.Count > 0)
                {
                    changeDoubleCardLogList.AddRange(list.Item1);
                    pageIndex += 1;
                }
                else
                {
                    break;
                }
            }
            if (request.Type == 0)
            {
                await ChangeDoubleCardLogV2Resp.InsertBatchAsync(changeDoubleCardLogList.Select(x => new ChangeDoubleCardLogV2()
                {
                    AppID = x.AppID,
                    AppName = x.AppName,
                    CardId = x.CardId,
                    CardName = x.CardName,
                    CardNo = x.CardNo,
                    CreateTime = x.CreateTime,
                    Creator = x.Creator,
                    CreatorID = x.CreatorID,
                    HJToYJ = x.HJToYJ,
                    IsDel = x.IsDel,
                    IsNew = x.IsNew,
                    MallID = x.MallID,
                    MallName = x.MallName,
                    Mobile = x.Mobile,
                    OpenCardTime = x.OpenCardTime,
                    OperateTime = x.OperateTime,
                    Type = x.Type,
                    UpdateTime = x.UpdateTime,
                    Updator = x.Updator,
                    UpdatorID = x.UpdatorID,
                    UserId = x.UserId,
                    UserName = x.UserName,
                    YJToHJ = x.YJToHJ
                }).ToList());
            }
            else if (request.Type == 1)
            {
                var updateYJTHJ = changeDoubleCardLogList.Where(x => x.Type == 1 && x.CardName == "联名会员" && x.YJToHJ == "否").ToList();
                foreach (var item in updateYJTHJ)
                {
                    item.YJToHJ = "是";
                    await ChangeDoubleCardLogResp.UpdateOneAsync(x => x.ID == item.ID, item);
                }
                var group = changeDoubleCardLogList.GroupBy(x => x.Type + x.CardNo).ToList();
                foreach (IGrouping<string, ChangeDoubleCardLog> item in group)
                {
                    var listdel = GetPairsWithDifference(item.ToList(), 1500);
                    foreach (var delItem in listdel)
                    {
                        await ChangeDoubleCardLogResp.FindOneAndUpdateAsync(x => x.ID == delItem.ID, Builders<ChangeDoubleCardLog>.Update.Set(k => k.IsDel, true));
                    }
                }
            }
            return true;
        }
        List<ChangeDoubleCardLog> GetPairsWithDifference(List<ChangeDoubleCardLog> numbers, int maxDifference)
        {
            List<ChangeDoubleCardLog> pairs = new List<ChangeDoubleCardLog>();
            for (int i = 0; i < numbers.Count; i++)
            {
                for (int j = i + 1; j < numbers.Count; j++)
                {
                    int difference = Math.Abs((numbers[i].OperateTime - numbers[j].OperateTime).Milliseconds);
                    if (difference <= maxDifference)
                    {
                        if (numbers[i].OperateTime < numbers[j].OperateTime)
                        {
                            pairs.Add(numbers[j]);
                        }
                        else
                        {
                            pairs.Add(numbers[i]);
                        }
                    }
                }
            }
            return pairs;
        }
        public async Task<string> IsDoubleMember(BaseMallIdUIDRequest request)
        {
            var userrequest = new MallCardGetRequest()
            {
                UserID = request.UID,
                MallID = request.Mallid
            };
            var mallCarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(userrequest);
            if (mallCarddata.Code == 1)
            {
                var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Mallid,
                    UID = request.UID
                });
                if (userdata.Code != 1)
                {
                    throw new UserAuthException_Ext(userdata.Code, userdata.Message);
                }
                return userdata.Data.Remark20;
            }
            else
            {
                throw new MenberAuthException_Ext(mallCarddata.Code,mallCarddata.Message);
            }
        }

        /// <summary>
        /// 查询 车辆可享受会员权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Park.DiscountService.ContractModel.GetStandardRightsResponse> GetPromotionByPlateNo(Park.DiscountService.ContractModel.GetStandardRightsRequest request, bool isHoliday = false)
        {
            var res = new Park.DiscountService.ContractModel.GetStandardRightsResponse();
            #region 验证UID 验证车牌号
            if (request.UID == 0)
            {
                res.Code = 320;
                res.Message = "用户身份不能为空";
                return res;
            }
            var carNo = GetCarNo(request.ExtendFields);//车牌号
            if (string.IsNullOrEmpty(carNo))
            {
                res.Code = 0;
                res.Message = "车牌号不能为空";
                return res;
            }

            #endregion

            #region 验证是否节假日
            if (isHoliday)
            {
                DateTime dateTime = DateTime.Now;
                var dayString = dateTime.ToString("yyyyMMdd");
                //通过redis限定查询频率
                string redisKey = $"YJHJ_GetPromotionByPlateNo_{request.MallID}_{dayString}";
                if (!await RedisServiceClient.CacheInstance.ExistsAsync(redisKey))
                {
                    //不存在 查询是否节假日
                    var weekdayInfo = await APICommonClient.GetInstance(HttpClientServiceName.Common_Service).DoPost<GetHolidayRequest, CommonBaseResponse<GetHolidayResponse>>("Holiday/GetHoliday", new GetHolidayRequest()
                    {
                        dateTime = dateTime
                    });

                    if (weekdayInfo.Code == 1 && weekdayInfo.Data != null)
                    {
                        if (weekdayInfo.Data.IsWeekday)
                        {
                            //24小时 非节假日
                            await RedisServiceClient.CacheInstance.SetAsync(redisKey, "0", new TimeSpan(24, 0, 0));
                        }
                        else
                        {
                            //24小时 节假日
                            await RedisServiceClient.CacheInstance.SetAsync(redisKey, "1", new TimeSpan(24, 0, 0));
                        }

                    }
                    else
                    {
                        res.Code = 0;
                        res.Message = "节假日查询异常";
                        return res;
                    }
                }

                //查询 redis 是否 节假日 
                var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);

                if (redisModel.Equals("0"))
                {
                    res.Code = 0;
                    res.Message = "非节假日无优惠";
                    return res;
                }
            }
            #endregion

            #region 验证会员信息
            //获取线上会员卡相关信息
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }
            #endregion

            #region 判断是否 已使用 权益
            var checkResult = await CheckUseRightCount(carNo, request.MallID, request.UID);
            if (checkResult.Item1)
            {
                res.Code = 0;
                res.Message = checkResult.Item2;
                return res;
            }
            #endregion

            #region 查询第三方是否有可用权益
            var thirdResponse = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "ParkIsDiscount",
                Args = new List<string> { carNo }
            })).ConfigureAwait(false);

            if (thirdResponse.Code != (int)CodeEnum.Success)
            {
                res.Code = 0;
                res.Message = thirdResponse.Message;
                return res;
            }
            if (thirdResponse.Data.Equals("1"))
            {
                res.Code = 0;
                res.Message = "今天权益已被使用";
                return res;
            }

            #endregion

            #region 获取权益金额
            //获取权益配置
            var amountConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { ConfigKey = "YJHJ_Plate_Promotion_Rights", MallID = request.MallID });
            if (amountConfig.Code != 1 || amountConfig.Code != 1)
            {
                res.Code = 0;
                res.Message = "会员权益未配置";
                return res;
            }
            string amountValue = amountConfig.Data.ConfigValue;
            #endregion

            //权益Code 权益ID 权益记录编号 // 核销，撤销时用
            var recordNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("YJHJPlateRightsRecord", "RecordNo", request.MallID);

            #region 记录表插入数据
            var receive = new YJHJPlateRightsRecord()
            {
                RecordNo = recordNo,
                MallID = request.MallID,
                UID = request.UID,
                PlateNo = carNo,
                UseStatus = UseStatus.WaitUse,
                Amount = double.Parse(amountValue),
                CreateTime = DateTime.Now
            };
            //记录表
            await plateRightRepository.InsertAsync(receive);

            #endregion


            var rightsModel = new Park.DiscountService.ContractModel.RightsModel()
            {
                OrderRecord = request.OrderRecord,
                RightsID = recordNo,//必填 优惠id，核销需要使用（唯一）
                RightsType = 0,//必填 优惠类型 0|金额
                RightsName = $"商场会员享受停车优惠{amountValue}元",// $"停车场会员权益享受{amountValue}元优惠",//必填 优惠项名称 例：5元代金券
                Amount = (int)Math.Round(double.Parse(amountValue) * 100),//必填 优惠金额（分）
            };
            if (request.MallID == 10435 || request.MallID == 10008)
            {
                //北京荟聚
                rightsModel.RightsName = "商场会员享2小时停车优惠12元";
            }

            var rightsList = new List<Park.DiscountService.ContractModel.RightsModel>();
            rightsList.Add(rightsModel);

            var rightsRuleModel = new Mc.Park.DiscountService.ContractModel.RightsRuleModel()
            {
                RuleName = "会员权益",// "荟聚-停车场会员权益使用",//必填 优惠规则名称 直接取discountName
                ShowType = 0,//必填 优惠展示类型 0=勾选，1=列表单选，2=列表多选
                Status = true,
                IsShow = true,
                IsIntellegent = true,// 支持0元限制:IsZeroLimit 支持智选:IsIntellegent; 
                IntellegentType = 1,//IntellegentType(智选规则一般取值，单选传2，多选3，勾选1)
                RightsList = rightsList
            };

            res.Data = rightsRuleModel;
            res.Code = 1;
            return res;
        }


        /// <summary>
        /// 核销 会员权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Park.DiscountService.ContractModel.DeductStandardRightsResponse> UsePromotionByPlateNo(Park.DiscountService.ContractModel.DeductStandardRightsRequest request, bool isHoliday = false)
        {
            var res = new Park.DiscountService.ContractModel.DeductStandardRightsResponse();

            if (string.IsNullOrEmpty(request.RightID))//优惠id
            {
                res.Code = 0;
                res.Message = "权益ID不能为空";
                return res;
            }

            #region 验证是否节假日
            if (isHoliday)
            {
                DateTime dateTime = DateTime.Now;
                var dayString = dateTime.ToString("yyyyMMdd");
                //通过redis限定查询频率
                string redisKey = $"YJHJ_GetPromotionByPlateNo_{request.MallID}_{dayString}";
                if (!await RedisServiceClient.CacheInstance.ExistsAsync(redisKey))
                {
                    //不存在 查询是否节假日
                    var weekdayInfo = await APICommonClient.GetInstance(HttpClientServiceName.Common_Service).DoPost<GetHolidayRequest, CommonBaseResponse<GetHolidayResponse>>("Holiday/GetHoliday", new GetHolidayRequest()
                    {
                        dateTime = dateTime
                    });

                    if (weekdayInfo.Code == 1 && weekdayInfo.Data != null)
                    {
                        if (weekdayInfo.Data.IsWeekday)
                        {
                            //24小时 非节假日
                            await RedisServiceClient.CacheInstance.SetAsync(redisKey, "0", new TimeSpan(24, 0, 0));
                        }
                        else
                        {
                            //24小时 节假日
                            await RedisServiceClient.CacheInstance.SetAsync(redisKey, "1", new TimeSpan(24, 0, 0));
                        }

                    }
                    else
                    {
                        res.Code = 0;
                        res.Message = "节假日查询异常";
                        return res;
                    }
                }

                //查询 redis 是否 节假日 
                var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);

                if (redisModel.Equals("0"))
                {
                    res.Code = 0;
                    res.Message = "非节假日无可用优惠";
                    return res;
                }
            }
            #endregion

            DateTime beginTime = DateTime.Parse(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"));
            DateTime endTime = DateTime.Parse(DateTime.Now.AddDays(1).ToString("yyyy-MM-dd"));

            var right = await plateRightRepository.GetAsync(x => x.RecordNo == request.RightID && x.UseStatus == UseStatus.WaitUse && x.MallID == request.MallID && x.CreateTime >= beginTime && x.CreateTime < endTime, readPreference: ReadPreference.Primary);
            if (right == null)
            {
                res.Code = 0;
                res.Message = "没有可用的权益";//待使用权益，且必须是今天
                return res;
            }
            //发起核销，再次验证第三方是否已使用权益
            #region 查询第三方是否有可用权益
            var thirdResponse = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "ParkIsDiscount",
                Args = new List<string> { right.PlateNo }
            })).ConfigureAwait(false);

            if (thirdResponse.Code != (int)CodeEnum.Success)
            {
                res.Code = 0;
                res.Message = thirdResponse.Message;
                return res;
            }
            if (thirdResponse.Data.Equals("1"))
            {
                res.Code = 0;
                res.Message = "今天权益已被使用";
                return res;
            }

            #endregion
            //.....
            await plateRightRepository.FindOneAndUpdateAsync(Builders<YJHJPlateRightsRecord>.Filter.Where(x => x.RecordNo == request.RightID), Builders<YJHJPlateRightsRecord>.Update.Set(x => x.UseStatus, UseStatus.Used).Set(x => x.UseTime, DateTime.Now));
            return new Park.DiscountService.ContractModel.DeductStandardRightsResponse()
            {
                Code = 1,
                Data = new Park.DiscountService.ContractModel.DeductRightsModel()
                {
                    IsSuc = true,
                    RightsID = request.RightID,
                }
            };
        }

        /// <summary>
        /// 回滚 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Park.DiscountService.ContractModel.RollbackStandardRightsResponse> CancelUsePromotionByPlateNo(Park.DiscountService.ContractModel.RollbackStandardRightsRequest request)
        {
            var res = new Park.DiscountService.ContractModel.RollbackStandardRightsResponse();

            if (string.IsNullOrEmpty(request.RightsID))
            {
                res.Code = 0;
                res.Message = "权益ID不能为空";
                return res;
            }
            var right = await plateRightRepository.GetAsync(x => x.RecordNo == request.RightsID);
            if (right == null)
            {
                res.Code = 0;
                res.Message = "权益不存在";
                return res;
            }
            var nowTime = DateTime.Now;

            DateTime beginTime = DateTime.Parse(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"));
            DateTime endTime = DateTime.Parse(DateTime.Now.AddDays(1).ToString("yyyy-MM-dd"));

            await plateRightRepository.FindOneAndUpdateAsync(Builders<YJHJPlateRightsRecord>.Filter.Where(x => x.RecordNo == request.RightsID), Builders<YJHJPlateRightsRecord>.Update.Set(x => x.UseStatus, UseStatus.WaitUse).Set(x => x.ReturnTime, nowTime).Set(x => x.UseTime, null));

            return new Park.DiscountService.ContractModel.RollbackStandardRightsResponse
            {
                Code = 1,
                Data = new Park.DiscountService.ContractModel.RollbackRightsModel()
                {
                    IsSuc = true,
                    RightsID = request.RightsID,
                }
            };

        }


        #region 权益 方法

        /// <summary>
        /// 判断当天Mallcoo是否已使用权益
        /// </summary>
        /// <param name="CarNo"></param>
        /// <param name="mallid"></param>
        /// <param name="NowTime"></param>
        /// <returns>true表示已达上线</returns>
        private static async Task<Tuple<bool, string>> CheckUseRightCount(string PlateNo, long mallid, long? userID)
        {
            DateTime beginTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
            DateTime endTime = DateTime.Parse(DateTime.Now.AddDays(1).ToString("yyyy-MM-dd"));

            PlateNo = System.Web.HttpUtility.UrlDecode(PlateNo);
            var count = await plateRightRepository.CountAsync(x => x.MallID == mallid && x.UseStatus == UseStatus.Used && x.UseTime >= beginTime && x.UseTime < endTime && x.PlateNo == PlateNo);
            if (count > 0)
            {
                return new Tuple<bool, string>(true, "今天权益已使用");
            }
            if (userID.HasValue && userID.Value > 0)
            {
                var countUser = await plateRightRepository.CountAsync(x => x.MallID == mallid && x.UseStatus == UseStatus.Used && x.UseTime >= beginTime && x.UseTime < endTime && x.UID == userID.Value);
                if (countUser > 0)
                {
                    return new Tuple<bool, string>(true, "今天权益已使用");
                }
            }
            return new Tuple<bool, string>(false, "");
        }

        /// <summary>
        /// 获取车牌号
        /// </summary>
        /// <returns></returns>
        private static string GetCarNo(string ExtendFields)
        {
            try
            {
                if (string.IsNullOrEmpty(ExtendFields))
                {
                    return "";
                }
                JObject obj = Newtonsoft.Json.Linq.JObject.Parse(ExtendFields);
                return obj["PlateNo"].ToString();
            }
            catch (Exception)
            {

                return "";

            }

        }

        #endregion


        #region 荟聚 北京荟聚-停车场权益使用限制定制开发 V2 【定制后台版本】
        /// <summary>
        /// 查询 车辆可享受会员权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Park.DiscountService.ContractModel.GetStandardRightsResponse> GetPromotionByPlateNoV2(Park.DiscountService.ContractModel.GetStandardRightsRequest request)
        {
            var res = new Park.DiscountService.ContractModel.GetStandardRightsResponse();
            #region 验证UID 验证车牌号
            if (request.UID == 0)
            {
                res.Code = 320;
                res.Message = "用户身份不能为空";
                return res;
            }
            var carNo = GetCarNo(request.ExtendFields);//车牌号
            if (string.IsNullOrEmpty(carNo))
            {
                res.Code = 0;
                res.Message = "车牌号不能为空";
                return res;
            }

            #endregion

            #region 验证是否节假日
            var checkRes = await CheckHolidayPromotion(request.MallID);
            if (checkRes != null && checkRes.Code != 1)
            {
                res.Code = checkRes.Code;
                res.Message = checkRes.Message;
                return res;
            }
            #endregion



            #region 验证会员信息
            //获取线上会员卡相关信息
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }
            #endregion

            #region 判断是否 已使用 权益
            var checkResult = await CheckUseRightCount(carNo, request.MallID, request.UID);
            if (checkResult.Item1)
            {
                res.Code = 0;
                res.Message = checkResult.Item2;
                return res;
            }
            #endregion

            #region 查询第三方是否有可用权益
            var thirdResponse = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "ParkIsDiscount",
                Args = new List<string> { carNo }
            })).ConfigureAwait(false);

            if (thirdResponse.Code != (int)CodeEnum.Success)
            {
                res.Code = 0;
                res.Message = thirdResponse.Message;
                return res;
            }
            if (thirdResponse.Data.Equals("1"))
            {
                res.Code = 0;
                res.Message = "今天权益已被使用";
                return res;
            }

            #endregion

            #region 获取权益金额
            //获取权益配置
            var amountConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { ConfigKey = "YJHJ_Plate_Promotion_Rights", MallID = request.MallID });
            if (amountConfig.Code != 1 || amountConfig.Code != 1)
            {
                res.Code = 0;
                res.Message = "会员权益未配置";
                return res;
            }
            string amountValue = amountConfig.Data.ConfigValue;
            #endregion

            //权益Code 权益ID 权益记录编号 // 核销，撤销时用
            var recordNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("YJHJPlateRightsRecord", "RecordNo", request.MallID);

            #region 记录表插入数据
            var receive = new YJHJPlateRightsRecord()
            {
                RecordNo = recordNo,
                MallID = request.MallID,
                UID = request.UID,
                PlateNo = carNo,
                UseStatus = UseStatus.WaitUse,
                Amount = double.Parse(amountValue),
                CreateTime = DateTime.Now
            };
            //记录表
            await plateRightRepository.InsertAsync(receive);

            #endregion


            var rightsModel = new Park.DiscountService.ContractModel.RightsModel()
            {
                OrderRecord = request.OrderRecord,
                RightsID = recordNo,//必填 优惠id，核销需要使用（唯一）
                RightsType = 0,//必填 优惠类型 0|金额
                RightsName = $"商场会员享受停车优惠{amountValue}元",// $"停车场会员权益享受{amountValue}元优惠",//必填 优惠项名称 例：5元代金券
                Amount = (int)Math.Round(double.Parse(amountValue) * 100),//必填 优惠金额（分）
            };
            if (request.MallID == 10435 || request.MallID == 10008)
            {
                //北京荟聚
                rightsModel.RightsName = "商场会员享2小时停车优惠12元";
            }
            var rightsList = new List<Park.DiscountService.ContractModel.RightsModel>();
            rightsList.Add(rightsModel);

            var rightsRuleModel = new Mc.Park.DiscountService.ContractModel.RightsRuleModel()
            {
                RuleName = "会员权益",// "荟聚-停车场会员权益使用",//必填 优惠规则名称 直接取discountName
                ShowType = 0,//必填 优惠展示类型 0=勾选，1=列表单选，2=列表多选
                Status = true,
                IsShow = true,
                IsIntellegent = true,// 支持0元限制:IsZeroLimit 支持智选:IsIntellegent; 
                IntellegentType = 1,//IntellegentType(智选规则一般取值，单选传2，多选3，勾选1)
                RightsList = rightsList
            };

            res.Data = rightsRuleModel;
            res.Code = 1;
            return res;
        }


        /// <summary>
        /// 核销 会员权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Park.DiscountService.ContractModel.DeductStandardRightsResponse> UsePromotionByPlateNoV2(Park.DiscountService.ContractModel.DeductStandardRightsRequest request, bool isHoliday = false)
        {
            var res = new Park.DiscountService.ContractModel.DeductStandardRightsResponse();

            if (string.IsNullOrEmpty(request.RightID))//优惠id
            {
                res.Code = 0;
                res.Message = "权益ID不能为空";
                return res;
            }

            #region 验证是否节假日
            var checkRes = await CheckHolidayPromotion(request.MallID);
            if (checkRes != null && checkRes.Code != 1) {
                res.Code = checkRes.Code;
                res.Message = checkRes.Message;
                return res;
            }
            #endregion

            DateTime beginTime = DateTime.Parse(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"));
            DateTime endTime = DateTime.Parse(DateTime.Now.AddDays(1).ToString("yyyy-MM-dd"));

            var right = await plateRightRepository.GetAsync(x => x.RecordNo == request.RightID && x.UseStatus == UseStatus.WaitUse && x.MallID == request.MallID && x.CreateTime >= beginTime && x.CreateTime < endTime, readPreference: ReadPreference.Primary);
            if (right == null)
            {
                res.Code = 0;
                res.Message = "没有可用的权益";//待使用权益，且必须是今天
                return res;
            }
            //发起核销，再次验证第三方是否已使用权益
            #region 查询第三方是否有可用权益
            var thirdResponse = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "ParkIsDiscount",
                Args = new List<string> { right.PlateNo }
            })).ConfigureAwait(false);

            if (thirdResponse.Code != (int)CodeEnum.Success)
            {
                res.Code = 0;
                res.Message = thirdResponse.Message;
                return res;
            }
            if (thirdResponse.Data.Equals("1"))
            {
                res.Code = 0;
                res.Message = "今天权益已被使用";
                return res;
            }

            #endregion
            //.....
            await plateRightRepository.FindOneAndUpdateAsync(Builders<YJHJPlateRightsRecord>.Filter.Where(x => x.RecordNo == request.RightID), Builders<YJHJPlateRightsRecord>.Update.Set(x => x.UseStatus, UseStatus.Used).Set(x => x.UseTime, DateTime.Now));
            return new Park.DiscountService.ContractModel.DeductStandardRightsResponse()
            {
                Code = 1,
                Data = new Park.DiscountService.ContractModel.DeductRightsModel()
                {
                    IsSuc = true,
                    RightsID = request.RightID,
                }
            };
        }

        /// <summary>
        /// 校验 优惠配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Mc.Park.DiscountService.ContractModel.ResponseModel<int>> CheckHolidayPromotion(long mallID)
        {
            var res = new Mc.Park.DiscountService.ContractModel.ResponseModel<int>();

            DateTime dateTime = DateTime.Now;

            //查询宜家荟聚优惠配置
            var result = await APIClientV3.GetInstance(HttpClientServiceName.Customv3_Service).DoPost<GetPromotionConfigRequest, ContractModel.ResponseModel<GetPromotionConfigModelResponse>>("HuiJu/GetPromotionConfig", new GetPromotionConfigRequest()
            {
                MallID = mallID
            });
            if (result.Code != 1 || result.Data == null)
            {
                res.Code = 0;
                res.Message = "查询优惠配置失败";
                return res;
            }

            if (result.Data.bizCode != 1 || result.Data.data == null)
            {
                res.Code = 0;
                res.Message = "查询优惠配置失败";
                return res;
            }

            var configData = result.Data.data;
            if (configData.validityType.HasValue && configData.validityType.Value == 2)
            {
                //定期有效
                if (configData.startDate.HasValue && configData.endDate.HasValue)
                {
                    if (dateTime < configData.startDate.Value || dateTime > configData.endDate.Value)
                    {
                        res.Code = 0;
                        res.Message = "当前日期无优惠";
                        return res;
                    }
                }

            }
            else if (configData.validityType.HasValue && configData.validityType.Value == 3)
            {
                //周期有效
                if (configData.periodicRule.HasValue)
                {
                    if (configData.periodicRule.Value == 1 || configData.periodicRule.Value == 2)
                    {
                        //工作日， 节假日
                        var dayString = dateTime.ToString("yyyyMMdd");
                        //通过redis限定查询频率
                        string redisKey = $"YJHJ_GetPromotionByPlateNo_{mallID}_{dayString}";
                        if (!await RedisServiceClient.CacheInstance.ExistsAsync(redisKey))
                        {
                            //不存在 查询是否节假日
                            var weekdayInfo = await APICommonClient.GetInstance(HttpClientServiceName.Common_Service).DoPost<GetHolidayRequest, CommonBaseResponse<GetHolidayResponse>>("Holiday/GetHoliday", new GetHolidayRequest()
                            {
                                dateTime = dateTime
                            });

                            if (weekdayInfo.Code == 1 && weekdayInfo.Data != null)
                            {
                                if (weekdayInfo.Data.IsWeekday)
                                {
                                    //24小时 非节假日
                                    await RedisServiceClient.CacheInstance.SetAsync(redisKey, "0", new TimeSpan(24, 0, 0));
                                }
                                else
                                {
                                    //24小时 节假日
                                    await RedisServiceClient.CacheInstance.SetAsync(redisKey, "1", new TimeSpan(24, 0, 0));
                                }

                            }
                            else
                            {
                                res.Code = 0;
                                res.Message = "节假日查询异常";
                                return res;
                            }
                        }

                        //查询 redis 是否 节假日 
                        var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);

                        if (configData.periodicRule.Value == 1 && redisModel.Equals("1"))
                        {
                            //配置工作日，当前节假日
                            res.Code = 0;
                            res.Message = "非工作日无优惠";
                            return res;

                        }
                        else if (configData.periodicRule.Value == 2 && redisModel.Equals("0"))
                        {
                            //配置节假日，当前非节假日
                            res.Code = 0;
                            res.Message = "非节假日无优惠";
                            return res;

                        }
                    }
                    else if (configData.periodicRule.Value == 3)
                    {
                        if (configData.weekDays == null || !configData.weekDays.Any())
                        {
                            res.Code = 0;
                            res.Message = "当前时间无优惠";
                            return res;
                        }
                        //指定星期
                        int adjustedDayNumber = (int)dateTime.DayOfWeek == 0 ? 7 : (int)dateTime.DayOfWeek;
                        if (!configData.weekDays.Contains(adjustedDayNumber))
                        {
                            res.Code = 0;
                            res.Message = "当前时间无优惠";
                            return res;
                        }
                    }
                }

            }

            //if (result.Code == 1 && result.Data != null)
            //{
            //    if (result.Data.bizCode == 1 && result.Data.data != null)
            //    {

            //    }
            //}

            res.Code = 1;
            return res;
        }

        #endregion



        #endregion



        #region 搜商户 搜商品
        /// <summary>
        /// 查询商场商户
        /// </summary>
        /// <returns></returns>
        public async Task<GetShopListResponse> GetShopList(GetShopListRequest request)
        {
            var result = new GetShopListResponse();
            if (request.mallId <= 0)
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }
            var listData = new List<ShopInfoModel>();

            var shopListRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam() { 
                MallID = 1, 
                Method = "GetShopPageList", 
                Args = new List<string> {
                    JsonConvert.SerializeObject(request)
                } 
            })).ConfigureAwait(false);
            if (shopListRes.Code == 1 && shopListRes.Data.IsSuccess)
            {
                var shopListResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<ShopListResponse>(shopListRes.Data.Response);

                if (shopListResObj.Code == 1 && shopListResObj.Data != null && shopListResObj.Data.bizCode == 1 && shopListResObj.Data.data.data != null && shopListResObj.Data.data.data.Count > 0)
                {
                    listData.AddRange(shopListResObj.Data.data.data.Select(item => new ShopInfoModel()
                    {
                        ShopID = item.id.HasValue?item.id.Value:0,
                        ShopName = item.name,
                        Logo = item.logo,
                        Photo = item.photo,
                        CommercialTypeID = item.commercialTypeId.HasValue ? item.commercialTypeId.Value : 0,
                        CommercialTypeName = item.commercialTypeName,
                        SubCommercialTypeID = item.subCommercialTypeId.HasValue ? item.subCommercialTypeId.Value : 0,
                        SubCommercialTypeName = item.subCommercialTypeName,
                        FloorID = item.floorId.HasValue?item.floorId.Value:0,
                        Rank = item.rank.HasValue?item.rank.Value:0,
                        Address = item.address,
                        Desc = item.desc,
                        DoorNo = item.doorNo,
                    }).ToList());

                }
            }

            //查询 商户 商品
            var filter = MLong_CustomRepostory<WHHJShop>.Filter.Where(e => e.MallID == request.mallId && e.Goods != null && e.Goods.Count > 0);
            if (!string.IsNullOrEmpty(request.keywords))
            {
                filter = MLong_CustomRepostory<WHHJShop>.Filter.And(filter, MLong_CustomRepostory<WHHJShop>.Filter.Where(o => o.Goods.Any(x => x.Title.Contains(request.keywords))));
            }
            var shopPhotoListRes = await hjShopRepository.GetListAsync(filter, sort: Builders<WHHJShop>.Sort.Descending(e => e.Rank),
                    limit: request.pageSize, skip: (request.pageIndex - 1) * request.pageSize);
            if (shopPhotoListRes.Count > 0)
            {
                var shopIDs = shopPhotoListRes.Select(x => x.ShopID).ToList();
                //Dictionary<string, object> req = new Dictionary<string, object>
                //{
                //    { "mallId", request.mallId.ToString() },
                //    { "statusList", request.mallId.ToString() },
                //    { "shopModeList", request.mallId.ToString() },
                //    { "shopTypeList", request.mallId.ToString() },
                //    { "shopIdList", shopIDs }
                //};

                GetShopListRequest req = new GetShopListRequest();
                req.mallId = request.mallId;
                req.pageIndex = 1;
                req.pageSize = 50;
                req.statusList = request.statusList;
                req.shopTypeList = request.shopTypeList;
                req.shopModeList = request.shopModeList;
                req.shopIdList = shopIDs;

                //查询指定 商户
                var shopsRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam()
                {
                    MallID = 1,
                    Method = "GetShopPageList",
                    Args = new List<string> {
                       JsonConvert.SerializeObject(req)
                    }
                })).ConfigureAwait(false);
                if (shopsRes.Code == 1 && shopsRes.Data.IsSuccess)
                {
                    var shopsResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<ShopListResponse>(shopsRes.Data.Response);

                    if (shopsResObj.Code == 1 && shopsResObj.Data.bizCode == 1 && shopsResObj.Data.data != null && shopsResObj.Data.data.data != null && shopsResObj.Data.data.data.Count > 0)
                    {
                        listData.AddRange(shopsResObj.Data.data.data.Select(item => new ShopInfoModel()
                        {
                            ShopID = item.id.HasValue ? item.id.Value : 0,
                            ShopName = item.name,
                            Logo = item.logo,
                            Photo = item.photo,
                            CommercialTypeID = item.commercialTypeId.HasValue ? item.commercialTypeId.Value : 0,
                            CommercialTypeName = item.commercialTypeName,
                            SubCommercialTypeID = item.subCommercialTypeId.HasValue ? item.subCommercialTypeId.Value : 0,
                            SubCommercialTypeName = item.subCommercialTypeName,
                            FloorID = item.floorId.HasValue ? item.floorId.Value : 0,
                            Rank = item.rank.HasValue ? item.rank.Value : 0,
                            Address = item.address,
                            Desc = item.desc,
                            DoorNo = item.doorNo,
                        }).ToList());

                    }
                }

            }

            if (listData.Count <= 0)
            {
                result.Code = 0;
                result.Message = shopListRes.Message;
                return result;
            }

            var shopids = listData.Select(o => o.ShopID).ToList();
            shopids = shopids.Distinct().ToList();//List<int> 去重

            var data = new List<ShopInfoModel>();
            foreach (var shopid in shopids)
            {
                var shopModel = listData.Where(x => x.ShopID == shopid).FirstOrDefault();
                if (shopModel != null)
                {
                    data.Add(shopModel);
                }
            }
            if (data.Count > 0) //排序，暂时没有权重值
            {
                data = data.OrderByDescending(x => x.Rank).ToList();
                if (request.pageSize > 0)
                {
                    if (data.Count > request.pageSize)
                    {
                        //取 ? 条
                        data = data.Take(request.pageSize).ToList();
                    }
                }
                else
                {
                    if (data.Count > 50)
                    {
                        //取50条
                        data = data.Take(50).ToList();
                    }
                }

            }

            result.Code = 1;
            result.Data = data;
            return result;

        }




        #endregion

        private static readonly string Redis_Code_Prex = "YYHJSSO:Code_";

        /// <summary>
        /// code校验生成token
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> GetTokenByCode(string code)
        {
            var accountId = await RedisServiceClient.CacheInstance.GetAsync<string>(Redis_Code_Prex + code);
            if (!string.IsNullOrEmpty(accountId))
                return new ContractModel.ResponseModel<string> { Data = accountId };
            // 获取 token
            var token_res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetYJHJUserTokenByCode",
                Args = new List<string> { code }
            });
            if (token_res.Code != 1 || !token_res.Data.IsSuccess)
            {
                return new ContractModel.ResponseModel<string> { Code = 0, Message = token_res.Message };
            }
            var token = token_res.Data.Response.GetJsonString("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                // token换用户
                var user_res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = 777,
                    Method = "GetYJHJUserByToken",
                    Args = new List<string> { "Bearer " + token }
                });
                if (user_res.Code != 1 || !user_res.Data.IsSuccess)
                {
                    return new ContractModel.ResponseModel<string> { Code = 0, Message = user_res.Message };
                }
                accountId = user_res.Data.Response.GetJsonString("email");
                if (string.IsNullOrEmpty(accountId))
                {
                    return new ContractModel.ResponseModel<string> { Code = 0, Message = "用户邮箱未设置" };
                }
                accountId = accountId.Split('@')[0];
                await RedisServiceClient.CacheInstance.SetAsync(Redis_Code_Prex + code, accountId, TimeSpan.FromMinutes(100));
                return new ContractModel.ResponseModel<string> { Data = accountId };
            }

            return new ContractModel.ResponseModel<string> { Code = 0, Message = "token已失效" };
        }
    }
}
