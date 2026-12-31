using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    ///  智慧停车开放平台
    ///  文档：http://doc.szymzh.com/MerDoc/Index
    /// </summary>
    public class SzymzhParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public SzymzhParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string Init(SortedDictionary<string, string> dataDict)
        {
            var random = new Random();
            dataDict.Add("version", "v1.0");
            dataDict.Add("appid", MerchantId);
            dataDict.Add("rand", random.NextDouble().ToString("0.000000000"));
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                if (!string.IsNullOrEmpty(dataDict[key]))
                {
                    builder.AppendFormat("{0}={1}&", key, dataDict[key]);
                }
            }
            builder.Append(ParkFeeEncryptKey);
            var sign = EncryptHelper.StrToMd5All(builder.ToString()).ToLower();
            dataDict.Add("sign", sign.ToUpper());
            var json = JsonConvert.SerializeObject(dataDict);
            return json;
        }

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
                var dataDict = new SortedDictionary<string, string>
                {
                    {"parkKey", parkId},
                    {"carNo", plateNo}
                };
                var jsonPost = Init(dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo",
                    new List<string> { jsonPost }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 1)
                    {
                        var dataJO = contentJO["data"];
                        var parkingFeeInfo = new ParkingFeeInfo
                        {
                            FeeId = (string)dataJO["orderNo"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJO["enterTime"]),
                            ParkingMinutes = (int)(DateTime.Now - DateTime.Parse((string)dataJO["enterTime"])).TotalMinutes,
                            ParkingTotalFee = ((double)dataJO["totalAmount"]) * 100.0, // 单位(分)    因为total返回0                      
                            ParkingFee = (double)dataJO["totalAmount"] * 100.0, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0
                        };
                        res.Data = parkingFeeInfo;
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = $"接口异常：{ex.Message}";
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
            /*
             */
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
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                var dataDict = new SortedDictionary<string, string>
                {
                    {"parkKey", order.ThirdParkCode},
                    {"orderNo", order.FeeID},
                    {"orderAmount", (order.OrderPrice / 100.0).ToString("0.00")}
                };
                var jsonPost = Init(dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            jsonPost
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
                        if ((int)contentJO["code"] == 1)
                        {
                            var payOrderNo = contentJO["data"]["payOrderNo"].ToString();
                            //创建临时订单后再支付通知
                            await PayNotify(order.ThirdParkCode, payOrderNo, order.PaymentPlatformTradeNo, (order.OrderPrice / 100.0).ToString("0.00"), (order.TotalDiscount / 100.0).ToString("0.00"));
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["msg"];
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
                err = $"接口异常:{ex.Message}";
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }


        private async Task PayNotify(string parkKey, string payOrderNo, string payedSN, string payedMoney, string freeMoney)
        {

            string err = string.Empty;
            ResponseModel<bool> res = new ResponseModel<bool>();
            var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
            int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
            int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
            for (int i = -1; (i < retryCount) && !res.Data; i++)
            {
                if (string.IsNullOrEmpty(payedSN))
                {
                    payedSN = Guid.NewGuid().ToString().Replace("-", "");
                }
                var dataDict = new SortedDictionary<string, string>
                {
                    {"parkKey", parkKey},
                    {"payOrderNo", payOrderNo},
                    {"payedSN", payedSN},
                    {"payedMoney",payedMoney},
                    {"remark",freeMoney}
                };
                var jsonPost = Init(dataDict);
                var result = await HttpRequestUtil.SendRequest(MallID, "PayNotify", new List<string> { jsonPost }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 1)
                    {
                        res.Data = true;
                        err = "";
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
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
            if (!string.IsNullOrEmpty(err))
                throw new Exception(err);
        }

        #endregion 

        #region 空余车位数
        /// <summary>
        /// 空余车位数查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="floorId"></param>
        /// <param name="areaId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                var dataDict = new SortedDictionary<string, string>
                {
                    {"parkKey", parkId}
                };
                var jsonPost = Init(dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { jsonPost }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 1)
                    {
                        res.Data = new List<FreeSpaceNumInfo>();

                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = parkId,
                            ParkName = "",
                            FreeSpaceNum = (int)contentJO["data"]["remaiSpaces"]//剩余车位数
                        });
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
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


