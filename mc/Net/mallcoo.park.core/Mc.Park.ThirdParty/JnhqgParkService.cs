using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 10059-江南环球港
    /// 车场供应商-车安
    /// </summary>
    public class JnhqgParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mid"></param>
        public JnhqgParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {
        }
        #endregion

        #region 停车费查询
        /// <summary>
        /// 停车费查询接口
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="cardID"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="couponId"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var paramObj = new
                {
                    from = MerchantId,
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    nonce = new Random().Next(99).ToString(),
                    data = new
                    {
                        credentialtype = "1",
                        credential = plateNo,
                        calcendtime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        wsNo = "mallcoo",
                        payType = "10",
                        freeMinutes = freeMinutes.ToString(),
                        freeAmount = (freeAmount / 100.0).ToString("f2")
                    }
                };

                string dataStr = Newtonsoft.Json.JsonConvert.SerializeObject(paramObj.data);
                var signObj = new List<string>() { paramObj.from, paramObj.nonce, paramObj.timestamp };
                signObj.Sort();

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   paramObj.from,
                   paramObj.timestamp,
                   paramObj.nonce,
                   dataStr,
                   EncryptHelper.HmacSha1Sign(ParkFeeEncryptKey, string.Concat(string.Join("", signObj), dataStr)),
                   parkId
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["status"])
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["data"]["orderNo"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["data"]["entertime"]),
                            ParkingMinutes = (int)contentJO["data"]["parktime"],    // 停车时长（分钟）
                            ParkingTotalFee = Math.Round((double)contentJO["data"]["parkcost"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)                          
                            ParkingFee = Math.Round((double)contentJO["data"]["parkcost"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)
                            FreeAmount = Math.Round((double)contentJO["data"]["discount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 优惠总金额
                            //PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
                        };
                        err = "";
                    }
                    else
                    {
                        err = (string)contentJO["message"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 支付停车费
        /// <summary>
        /// 停车费支付接口
        /// </summary>
        /// <param name="order">车费订单</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                JObject getParkFeeReturn = JObject.Parse(order.Extensions);
                var paramObj = new
                {
                    from = MerchantId,
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    nonce = new Random().Next(99).ToString(),
                    data = new
                    {
                        credentialtype = "1",
                        credential = order.PlateNo,
                        calcendtime = (string)getParkFeeReturn["data"]["calcendtime"],
                        numno = (string)getParkFeeReturn["data"]["numno"],
                        carno = (string)getParkFeeReturn["data"]["carno"],
                        entertime = order.EntryTime,
                        parkcost = (Math.Round(order.ParkingFee / (double)100.0, 2, MidpointRounding.AwayFromZero)).ToString(),
                        discount = (Math.Round(order.FreeAmount / (double)100.0, 2, MidpointRounding.AwayFromZero)).ToString(),
                        amount = (Math.Round(order.OrderPrice / (double)100.0, 2, MidpointRounding.AwayFromZero)).ToString(),
                        payType = "10",
                        orderNo = order.FeeID,
                        thirdPayId = order.OrderTradeNo,
                        thirdPayTime = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    }
                };

                string dataStr = Newtonsoft.Json.JsonConvert.SerializeObject(paramObj.data);
                var signObj = new List<string>() { paramObj.from, paramObj.nonce, paramObj.timestamp };
                signObj.Sort();

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           paramObj.from,
                           paramObj.timestamp,
                           paramObj.nonce,
                           dataStr,
                           EncryptHelper.HmacSha1Sign(ParkFeeEncryptKey, string.Concat(string.Join("", signObj), dataStr)),
                           order.ThirdParkCode
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((bool)contentJO["status"])
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["message"];
                        }
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                    }

                    //只有获取数据出错时延迟
                    if (!res.Data)
                    {
                        await Task.Delay(retryInterval * 1000);
                    }
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 找车
        /// <summary>
        /// 找车
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            //int totalCount = 0;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                var paramObj = new
                {
                    from = MerchantId,
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    nonce = new Random().Next(99).ToString(),
                    data = new
                    {
                        licensePlate = plateNo
                    },
                };

                string dataStr = Newtonsoft.Json.JsonConvert.SerializeObject(paramObj.data);
                var signObj = new List<string>() { paramObj.from, paramObj.nonce, paramObj.timestamp };
                signObj.Sort();

                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    paramObj.from,
                    paramObj.timestamp,
                    paramObj.nonce,
                    dataStr,
                    EncryptHelper.HmacSha1Sign(ParkEncryptKey, string.Concat(string.Join("", signObj), dataStr)),
                    parkId
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["status"])
                    {
                        if (contentJO["data"] != null)
                        {
                            res.Data = new List<CarLocInfo>() {new CarLocInfo()
                            {
                                FloorName = (string)contentJO["data"]["FloorName"],//楼层名称
                                SpaceNo = (string)contentJO["data"]["ParkLotName"],//停车位编号
                                PlateNo = (string)contentJO["data"]["LicensePlate"],//车牌号
                                CarImage = (string)contentJO["data"]["ImgUrl"],//图片
                            } };    
                        }
                        else
                        {
                            err = "未找到车";
                        }
                    }
                    else
                    {
                        err = (string)contentJO["message"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }
        #endregion

        #region 获取空余车位数
        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <param name="floorId">楼层ID ( >0: 查询指定楼层的空余车位数0：查询所有楼层的空余车位数(分组)-1：不使用楼层作为条件来分组显示；)</param>
        /// <param name="areaId">分区ID ( >0：查询指定区域的空余车位数0：查询所有区域的空余车位数(分组)-1：不使用区域作为条件来分组显示；)</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty; ;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                var paramObj = new
                {
                    from = MerchantId,
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    nonce = new Random().Next(99).ToString()
                };

                string dataStr = "";
                var signObj = new List<string>() { paramObj.from, paramObj.nonce, paramObj.timestamp };
                signObj.Sort();

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string>
                {
                    paramObj.from,
                    paramObj.timestamp,
                    paramObj.nonce,
                    dataStr,
                    EncryptHelper.HmacSha1Sign(ParkEncryptKey, string.Concat(string.Join("", signObj), dataStr)),
                    parkId
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["status"])
                    {
                        var data = contentJO["data"];
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = parkId,
                            FreeSpaceNum = (int)data["remain"]//剩余车位数
                        });
                    }
                    else
                    {
                        err = (string)contentJO["message"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }
        #endregion
    }
}
