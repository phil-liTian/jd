using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.BI;
using Mc.Custom.ClientApp.Repository.Taikoo;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.TaikooLi;
using Mc.Custom.ClientApp.Service.ContractModel.XTD;
using Mc.Custom.Entity.TaikooLi;
using Mc.Custom.Entity.TGL.SportData;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MongoDB.Bson.Serialization.Serializers.SerializerHelper;

namespace Mc.Custom.ClientApp.Service.TaikooLi
{
    /// <summary>
    /// 
    /// </summary>
    public class TaikooLiService : BaseBusiness
    {
        private TaikooLiAirQualityIndexRepostory AirQualityIndexRepostory => RepositoryContainer.Resolve<TaikooLiAirQualityIndexRepostory>();

        private BIRequestConfigRepo BIConfigRepostory => RepositoryContainer.Resolve<BIRequestConfigRepo>();

        /// <summary>
        /// 运动数据更新
        /// </summary>
        private MString_CustomRepostory<TGLSportsRecordData> sportDataRepostory => RepositoryContainer.Resolve<MString_CustomRepostory<TGLSportsRecordData>>();




        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task TaikooLiAirQualityIndex()
        {
            await doService(task: Task.Run(async () =>
             {
                 try
                 {
                     var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                     {
                         MallID = 10000,
                         ConfigKey = "ALiQualityIndex_ConfigKey"
                     });
                     if (mallExtention.Code == 1)
                     {

                         var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                         {
                             MallID = mallExtention.Data.ConfigValue.ToLong(),
                             Method = "GetAliAirQualityIndex",
                             Args = new List<string>() { "" }
                         });
                         if (result.Code == 1)
                         {
                             await AirQualityIndexRepostory.DeleteAirQuality(mallExtention.Data.ConfigValue.ToLong());
                             var airQuality = result.Data.ToJsonObject<AirQualityIndexModel>();
                             if (airQuality != null)
                             {
                                 await AirQualityIndexRepostory.InsertAirQuality(new Entity.TaikooLi.TaikooLiAirQualityIndex()
                                 {
                                     MallID = mallExtention.Data.ConfigValue.ToLong(),
                                     Aqi = airQuality.aqi,
                                     AqiInfo = new Entity.TaikooLi.Aqiinfo()
                                     {
                                         Affect = airQuality.aqiinfo?.affect,
                                         Color = airQuality.aqiinfo?.color,
                                         Level = airQuality.aqiinfo?.level,
                                         Measure = airQuality.aqiinfo.measure
                                     },
                                     City = airQuality.city,
                                     CityId = airQuality.cityid,
                                     Co = airQuality.co,
                                     Co_24 = airQuality.co24,
                                     ICo = airQuality.ico,
                                     INo2 = airQuality.ino2,
                                     IO3 = airQuality.io3,
                                     IO3_8 = airQuality.io38,
                                     IPm10 = airQuality.ipm10,
                                     IPm25 = airQuality.ipm2_5,
                                     ISo2 = airQuality.iso2,
                                     No2 = airQuality.no2,
                                     No2_24 = airQuality.no224,
                                     O3 = airQuality.o3,
                                     O3_24 = airQuality.o324,
                                     O3_8 = airQuality.o38,
                                     Pm10 = airQuality.pm10,
                                     Pm10_24 = airQuality.pm1024,
                                     Pm25 = airQuality.pm2_5,
                                     Pm25_24 = airQuality.pm2_524,
                                     PrimaryPollutant = airQuality.primarypollutant,
                                     Quality = airQuality.quality,
                                     So2 = airQuality.so2,
                                     So2_24 = airQuality.so224,
                                     TimePoint = airQuality.timepoint.StrToDateTime("yyyy-MM-dd HH:mm:ss")
                                 });
                             }
                         }
                     }

                 }
                 catch (Exception ex)
                 {

                 }
             }));

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<TaikooLiAQIResponse> GetTaikooLiAQIHour(TaikooLiAQIRequest request)
        {
            try
            {
                TaikooLiAQIResponse response = new TaikooLiAQIResponse();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "GetTaikooLiAQIHour",
                    Args = new List<string>() { "" }
                });
                if (result.Code == 1)
                {
                    var iaqModels = result.Data.ToJsonObject<List<TaikooLiAQIModel>>();
                    response.Data = iaqModels;
                }
                return response;
            }
            catch (Exception ex)
            {
                return new TaikooLiAQIResponse();
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<TaikooLiAQIGroupResponse> GetTaikooLiAQIHourGroup(TaikooLiAQIRequest request)
        {
            try
            {
                TaikooLiAQIGroupResponse response = new TaikooLiAQIGroupResponse();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "GetTaikooLiAQIHourGroup",
                    Args = new List<string>() { request.GroupID }
                });
                if (result.Code == 1)
                {
                    string pm25 = "";
                    JArray jArray = JArray.Parse(result.Data);
                    if (jArray.Any())
                    {
                        for (int i = 0; i < jArray.Count; i++)
                        {
                            JObject _row = JObject.Parse(jArray[i].ToString());
                            pm25 = _row["hour_pm2.5"].ToString();
                            if (!string.IsNullOrEmpty(pm25))
                            {
                                break;
                            }
                        }
                    }
                    var iaqModels = result.Data.ToJsonObject<List<TaikooLiAQIGroupModel>>();
                    iaqModels.FirstOrDefault().hour_pm25 = pm25;
                    response.Data = iaqModels;
                }
                return response;
            }
            catch (Exception ex)
            {
                return new TaikooLiAQIGroupResponse();
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TaikooLiAirQualityIndexResponse> GetTaikooLiAirQualityIndex(TaikooLiAQIRequest request)
        {
            var taikooLiAirs = await AirQualityIndexRepostory.GetAirQuality(request.MallID);
            if (taikooLiAirs != null && taikooLiAirs.Any())
            {
                var air = taikooLiAirs.FirstOrDefault();
                return new TaikooLiAirQualityIndexResponse
                {
                    Data = new TaikooLiAirQualityIndexModel()
                    {
                        Aqi = air.Aqi,
                        AqiInfo = new ContractModel.TaikooLi.Aqiinfo()
                        {
                            Affect = air.AqiInfo.Affect,
                            Color = air.AqiInfo.Color,
                            Level = air.AqiInfo.Level,
                            Measure = air.AqiInfo.Measure,
                        },
                        City = air.City,
                        CityId = air.CityId,
                        Co = air.Co,
                        Co_24 = air.Co_24,
                        ICo = air.ICo,
                        INo2 = air.INo2,
                        IO3 = air.IO3,
                        IO3_8 = air.IO3_8,
                        IPm10 = air.IPm10,
                        IPm25 = air.IPm25,
                        ISo2 = air.ISo2,
                        No2 = air.No2,
                        No2_24 = air.No2_24,
                        O3 = air.O3,
                        O3_24 = air.O3_24,
                        O3_8 = air.O3_8,
                        Pm10 = air.Pm10,
                        Pm10_24 = air.Pm10_24,
                        Pm25 = air.Pm25,
                        Pm25_24 = air.Pm25_24,
                        PrimaryPollutant = air.PrimaryPollutant,
                        Quality = air.Quality,
                        So2 = air.So2,
                        So2_24 = air.So2_24,
                        TimePoint = air.TimePoint.ToString("yyyy-MM-dd HH:mm:ss"),
                        CreateTime = air.TimePoint.ToString("yyyy-MM-dd HH:mm:ss")
                    },
                    Code = 1
                };
            }
            return new TaikooLiAirQualityIndexResponse
            {
                Code = 1,
                Data = null,
                Message = "未查询到数据"
            };
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<ResponseModel<MoJiWeatherAQIModel>> GetTaikooLiAirQualityIndex(BaseMallIdRequest request)
        //{
        //    ResponseModel<MoJiWeatherAQIModel> resp = new ResponseModel<MoJiWeatherAQIModel>()
        //    {
        //        Code = 1
        //    };
        //    var taikooLiAirs = await AirQualityIndexRepostory.GetAirQuality(request.Mallid);
        //    if (taikooLiAirs != null && taikooLiAirs.Any())
        //    {
        //        var air = taikooLiAirs.FirstOrDefault();
        //        resp.Data = new MoJiWeatherAQIModel()
        //        {
        //             aqi=new AqiModel()
        //             {
        //                 cityName = air.City,
        //                 co = air.Co,
        //                 no2 = air.No2,
        //                 o3 = air.O3,
        //                 pm10 = air.Pm10,
        //                 pm25 = air.Pm25,
        //                 so2 = air.So2,
        //                 pubtime = air.TimePoint.ToString("yyyy-MM-dd HH:mm:ss"),                          
        //             },
        //             city=new CityModel()
        //             {
        //                 name = air.City,
        //                 counname = "中国",
        //                 pname = air.City,
        //                 secondaryname = air.City,
        //             }
        //        };
        //            new TaikooLiAirQualityIndexResponse
        //        {
        //            Data = new TaikooLiAirQualityIndexModel()
        //            {
        //                Aqi = air.Aqi,
        //                AqiInfo = new ContractModel.TaikooLi.Aqiinfo()
        //                {
        //                    Affect = air.AqiInfo.Affect,
        //                    Color = air.AqiInfo.Color,
        //                    Level = air.AqiInfo.Level,
        //                    Measure = air.AqiInfo.Measure,
        //                },
        //                City = air.City,
        //                CityId = air.CityId,
        //                Co = air.Co,
        //                Co_24 = air.Co_24,
        //                ICo = air.ICo,
        //                INo2 = air.INo2,
        //                IO3 = air.IO3,
        //                IO3_8 = air.IO3_8,
        //                IPm10 = air.IPm10,
        //                IPm25 = air.IPm25,
        //                ISo2 = air.ISo2,
        //                No2 = air.No2,
        //                No2_24 = air.No2_24,
        //                O3 = air.O3,
        //                O3_24 = air.O3_24,
        //                O3_8 = air.O3_8,
        //                Pm10 = air.Pm10,
        //                Pm10_24 = air.Pm10_24,
        //                Pm25 = air.Pm25,
        //                Pm25_24 = air.Pm25_24,
        //                PrimaryPollutant = air.PrimaryPollutant,
        //                Quality = air.Quality,
        //                So2 = air.So2,
        //                So2_24 = air.So2_24,
        //                TimePoint = air.TimePoint.ToString("yyyy-MM-dd HH:mm:ss"),
        //                CreateTime = air.TimePoint.ToString("yyyy-MM-dd HH:mm:ss")
        //            },
        //            Code = 1
        //        };
        //    }
        //    else
        //    {
        //        resp = new ResponseModel<MoJiWeatherAQIModel>
        //        {
        //            Code = 1,
        //            Data = null,
        //            Message = "未查询到数据"
        //        };
        //    }
        //    return resp;
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> TaikooLiPosPoint(XTDQRCodePointRequest request)
        {
            ResponseModel response = new ResponseModel();
            try
            {
                //验证会员信息
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.MallID, UserID = request.UID });

                if (mallCardRes.Code != 1)
                {
                    response.Code = mallCardRes.Code;
                    response.Message = mallCardRes.Message;
                    return response;
                }
                string privateKey = string.Empty;
                string publicKey = string.Empty;
                string sign16, shopID64, posID, money, useTime64, useTime, seralNum, shopCode, remark = string.Empty, devShopID = string.Empty, payTypeString = string.Empty, param;
                long shopID = 0;
                //新版解析
                string[] datas = request.z.Split('|');
                if (datas.Length < 10)
                {
                    response.Code = 0;
                    response.Message = "参数数量不正确";
                    return response;
                }
                sign16 = datas[0];
                publicKey = datas[1];
                shopID64 = datas[2];
                posID = datas[3];
                money = datas[4];
                useTime64 = datas[5];
                seralNum = datas[6];
                shopCode = datas[7];
                remark = datas[8];
                devShopID = datas[9];
                //shopID=0时排除
                if (shopID64 == "0")
                {
                    shopID = 0;
                }
                else
                {
                    shopID = DesUtil.Str64ToLong10(shopID64);
                }
                useTime = DesUtil.Str64ToLong10(useTime64).ToString();
                //支付方式可选
                switch (datas.Length)
                {
                    case 10:
                        param = string.Format("?z={0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}", publicKey, shopID, posID, money, useTime, seralNum, shopCode, remark, devShopID);
                        break;
                    case 11:
                        payTypeString = datas[10];
                        param = string.Format("?z={0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}", publicKey, shopID, posID, money, useTime, seralNum, shopCode, remark, devShopID, payTypeString);
                        break;
                    default:
                        response.Code = 0;
                        response.Message = "参数数量不正确";
                        return response;
                }
                //获取商场扩展配置-开放平台密钥
                var configResult = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "XTD_QRCode_Key"
                });
                if (configResult.Code == 1)
                {
                    var configValue = configResult.Data.ConfigValue;
                    try
                    {
                        var keys = JsonConvert.DeserializeObject<Dictionary<string, string>>(configValue);

                        if (keys.ContainsKey(publicKey))
                        {
                            privateKey = keys[publicKey];
                        }
                        else
                        {
                            response.Code = 0;
                            response.Message = "未配置对应的开放平台应用";
                            return response;
                        }
                    }
                    catch (Exception)
                    {
                        response.Code = 0;
                        response.Message = "扫码积分配置错误";
                        return response;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = " 未配置扫码积分";
                    return response;
                }
                //验证签名
                //加密Key
                string key = string.Empty;
                //判断POSID是否为空，并生成加密后的Key
                if (string.IsNullOrWhiteSpace(posID))
                {
                    //POSID为空，对私钥进行32位大写的MD5加密
                    key = DesUtil.MD5EncryptTo32(privateKey);
                }
                else
                {
                    //POSID不为空，对私钥进行16位大写的MD5加密，对POSID进行16位大写的MD5加密
                    key = DesUtil.MD5EncryptTo16(privateKey) + DesUtil.MD5EncryptTo16(posID);
                }

                string sign = DesUtil.Des64Encrypt(param, key.Substring(0, 8));
                string _sign16 = DesUtil.MD5EncryptTo16(sign);
                if (sign16 != _sign16)
                {
                    //签名验证失败 
                    response.Code = 0;
                    response.Message = "签名验证失败";

                    //如果流水号存在空格，则更新错误信息
                    if (seralNum.Contains("+") || seralNum.Contains(" "))
                    {
                        response.Message = "签名验证失败，流水号存在空格或“+”";
                    }
                    return response;
                }

                if (shopID <= 0 && string.IsNullOrEmpty(shopCode) && string.IsNullOrEmpty(devShopID))
                {
                    response.Code = 0;
                    response.Message = "参数不正确,无商户信息,确认参数是否配置正确";
                    return response;
                }
                string shop = shopCode;
                if (string.IsNullOrEmpty(shop))
                {
                    if (shopID == 0)
                    {
                        shop = devShopID;
                    }
                    else
                    {
                        shop = shopID.ToString();
                    }
                }
                else
                {
                    shop = shopCode;
                }
                var time = useTime.StrToDateTime("yyyyMMddHHmmss");
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "CheckConsumeRefund",
                    Args = new List<string> { seralNum, shop, posID, time.ToString("yyyy-MM-dd") }
                });
                if (response.Code == 1)
                {
                    response.Code = result.Data == "0" ? 1 : 0;
                    response.Message = "该订单已退货";
                    return response;
                }
                response.Code = response.Code;
                response.Message = response.Message;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }


        #region 智能跑道
        /// <summary>
        /// 更新跑步运动数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> UpdateTaikooLiSportData(TaikooLiUpdateSportDataRequest request)
        {
            var response = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel();
            var sDate = request.SportsDate.StrToDateTime("yyyy-MM-dd HH:mm:ss");
            var weekOfYear = ExtensionMethod.GetFullWeekOfYear(sDate);//第一周从所指定周首日的第一个匹配项开始
            var weekDay = (int)sDate.DayOfWeek;
            var startTime = sDate.Date;
            var endTime = startTime.AddDays(1).AddSeconds(-1);
            if (!string.IsNullOrWhiteSpace(request.MotionLabel))
            {
                request.MotionLabel = System.Web.HttpUtility.UrlDecode(request.MotionLabel);
            }
            var recordFilter = MString_CustomRepostory<TGLSportsRecordData>.Filter.Where(o => o.MallID == request.MallID && o.Mobile == request.Mobile && o.SportsDate >= startTime && o.SportsDate <= endTime);
            var recordUpdate = Builders<TGLSportsRecordData>.Update.Set(e => e.MallID, request.MallID).Set(e => e.Mobile, request.Mobile).Set(e => e.Distance, request.Distance)
                                                               .Set(e => e.TotalDistance, request.TotalDistance).Set(e => e.Energy, request.Energy).Set(e => e.TotalEnergy, request.TotalEnergy)
                                                               .Set(e => e.SportTime, request.SportTime).Set(e => e.AveragePace, request.AveragePace).Set(e => e.SportsDate, sDate)
                                                               .Set(e => e.MotionLabel, request.MotionLabel).Set(e => e.WeekDay, weekDay).Set(e => e.WeekOfYear, weekOfYear).Set(e => e.UpdateTime, DateTime.Now);

            // 查询当天是否有数据 没有数据新增一条
            var rewardLog = await sportDataRepostory.FindOneAndUpdateAsync(recordFilter, recordUpdate, true);
            return response;
        }
        #endregion 智能跑道

        #region forme保利游戏
        /// <summary>
        /// 获取保利游戏链接
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<string>> GetPolyLink(PolyLinkRequest request, long UID)
        {
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Mallid,
                UID = UID
            });
            if (userRes.Code != 1)
            {
                return new ResponseModel<string>()
                {
                    Code = userRes.Code,
                    Message = userRes.Message
                };
            }
            var anyMallCardRes = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                Method = "Taikoo_Poly_Link_ByMobile",
                MallID = request.Mallid == 10232 ? 11452 : request.Mallid,
                Args=new List<string>() { userRes.Data.Mobile,request.FromLink,request.Id}
            });
            if (anyMallCardRes.Code != 1)
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = anyMallCardRes.Message
                };
            }
            var result = anyMallCardRes.Data.GetJsonString("data");
            return new ResponseModel<string>()
            {
                Data = result
            };

        }
        /// <summary>
        /// 获取虚拟形象
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> GetPolyImageURL(BaseMallIdRequest request, long UID)
        {
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Mallid,
                UID = UID
            });
            if (userRes.Code != 1)
            {
                return new ResponseModel<string>()
                {
                    Code = userRes.Code,
                    Message = userRes.Message
                };
            }
            var anyMallCardRes = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                Method = "Taikoo_Poly_ImageURL_ByMobile",
                MallID = request.Mallid == 10232 ? 11452 : request.Mallid,
                Args = new List<string>() { userRes.Data.Mobile}
            });
            if (anyMallCardRes.Code != 1)
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = anyMallCardRes.Message
                };
            }
            var result = anyMallCardRes.Data.GetJsonString("data");
            return new ResponseModel<string>()
            {
                Data = result
            };

        }
        #endregion

        #region 打标签
        /// <summary>
        /// 打标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> AddMemberTag(TaikooLiAddMemberTagRequest request)
        {
            var biConfig = await BIConfigRepostory.GetConfigByAPIKey(request.Mallid, "TGL_AddMemberEliteTagV2");
            if (biConfig == null)
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = "当前商场未配置相关参数"
                };
            }

            var addTagRes = await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIProjectAddMemberTagsByMemberIDV2(new BIAPIClient.ContractModel.SPLBIProjectAddMemberTagsByMemberIDRequestV2()
            {
                Url = biConfig.APIUrl,
                projectId = biConfig.ProjectId,
                OtherData = biConfig.OtherData,
                tagName = request.TagName,
                memberId = request.CardNo,
                biAction = biConfig.Action
            });
            if (addTagRes.code == 1)
            {
                return new ResponseModel<string>()
                {
                    Code = 1,
                    Message = "打标签成功"
                };
            }
            return new ResponseModel<string>()
            {
                Code = 0,
                Message = "打标签失败"
            };

        }
        #endregion
    }
}
