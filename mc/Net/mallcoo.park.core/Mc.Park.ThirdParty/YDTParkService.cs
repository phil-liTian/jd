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
    /// 厂商：一点停   
    /// 温州华润万象城（198）
    /// </summary>
    public class YDTParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mid"></param>
        public YDTParkService(long mid, bool isProduct = false, long pid = 0)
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
                    key = MerchantId,
                    ts = DateTime.Now.ToString("yyyyMMddHHmmss"),
                    ve = "v1.0.0",
                    data = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        cmd = "getParkFee",
                        parkCode = parkId,
                        carCode = CommonHelper.UrlEncode(plateNo, Encoding.UTF8, true),
                        cardCode = string.IsNullOrWhiteSpace(barcode) ? "" : barcode
                    })
                };

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    paramObj.key,
                    paramObj.ts,
                    paramObj.ve,
                    EncryptHelper.GetSignByMD5(string.Concat("&secret=",ParkFeeEncryptKey), paramObj, false, true, "=", "&").ToLower(),
                    CommonHelper.UrlEncode(paramObj.data, Encoding.UTF8, true)
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    result.Data.Response = System.Web.HttpUtility.UrlDecode(result.Data.Response);
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["status"] == 1 && ((int)contentJO["resultCode"] == 0))
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["data"]["parkingCode"],//停车场交易号                          
                            EntryTime = DateTime.ParseExact((string)contentJO["data"]["enterDate"], "yyyyMMddHHmmss", null),
                            ParkingMinutes = (int)contentJO["data"]["parkingTime"],    // 停车时长（分钟）
                            ParkingTotalFee = Math.Round((double)contentJO["data"]["shouldPayValue"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)                          
                            ParkingFee = Math.Round((double)contentJO["data"]["shouldPayValue"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                        };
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
                    key = MerchantId,
                    ts = DateTime.Now.ToString("yyyyMMddHHmmss"),
                    ve = "v1.0.0",
                    data = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        cmd = "payParkFee",
                        parkCode = order.ThirdParkCode,
                        parkingCode = order.FeeID,
                        chargeDate = (string)getParkFeeReturn["data"]["chargeDate"],
                        payDate = DateTime.Now.ToString("yyyyMMddHHmmss"),
                        actPayCharge = (double)getParkFeeReturn["data"]["shouldPayValue"],
                        reliefCharge = 0,
                        payOrigin = 7,
                        payOriginRemark = "",
                        paymentMode = 4,
                        paymentModeRemark = "",
                        billCode = order.OrderNo
                    })
                };

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            paramObj.key,
                            paramObj.ts,
                            paramObj.ve,
                            EncryptHelper.GetSignByMD5(string.Concat("&secret=",ParkFeeEncryptKey), paramObj, false, true, "=", "&").ToLower(),
                            CommonHelper.UrlEncode(paramObj.data, Encoding.UTF8, true)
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
                        result.Data.Response = System.Web.HttpUtility.UrlDecode(result.Data.Response);
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["status"] == 1 && ((int)contentJO["resultCode"] == 0))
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
                    key = MerchantId,
                    ts = DateTime.Now.ToString("yyyyMMddHHmmss"),
                    ve = "v1.0.0",
                    data = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        cmd = "getEpt",
                        parkCode = parkId,
                    })
                };

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string>
                {
                    paramObj.key,
                    paramObj.ts,
                    paramObj.ve,
                    EncryptHelper.GetSignByMD5(string.Concat("&secret=",ParkEncryptKey), paramObj, false, true, "=", "&").ToLower(),
                    CommonHelper.UrlEncode(paramObj.data, Encoding.UTF8, true)
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    result.Data.Response = System.Web.HttpUtility.UrlDecode(result.Data.Response);
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["status"] == 1 && ((int)contentJO["resultCode"] == 0))
                    {
                        var data = contentJO["data"];
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = parkId,
                            FreeSpaceNum = (int)data["eptCarports"]//剩余车位数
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
