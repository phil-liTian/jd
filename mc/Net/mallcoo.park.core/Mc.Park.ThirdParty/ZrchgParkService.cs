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
    /// 东鱼坊历史文化街区 测试|10483  正式|10482
    /// </summary>
    public class ZrchgParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 东鱼坊历史文化街区
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ZrchgParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        /// <summary>
        /// 时间戳转日期
        /// </summary>
        /// <param name="timestamp"></param>
        /// <param name="format">seconds|秒，</param>
        /// <returns></returns>
        public DateTime TimestampToDateTime(string timestamp, string format = "seconds")
        {
            long unixTimeStamp;
            long.TryParse(timestamp, out unixTimeStamp);
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
            if (format.Equals("seconds"))
            {
                return startTime.AddSeconds(unixTimeStamp);
            }
            return startTime.AddMilliseconds(unixTimeStamp);
        }
        
        async Task<string> GetToken()
        {
            string token = string.Empty;
            try
            {
                var result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>(), 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["success"])
                    {
                        token = (string)contentJO["data"]["accessToken"];
                    }
                }
                return token;
            }
            catch (Exception)
            {
                throw new Exception("获取token失败");
            }
        }

        #region 停车费查询
        /// <summary>
        /// 停车费查询接口 http://111.20.200.226:82/ipms/integration/kingdo/payment/info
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
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { plateNo }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    var dataJO = contentJO["data"];
                    if ((bool)contentJO["success"] && dataJO != null)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            //FeeId = (string)contentJO[""],//停车场交易号      
                            EntryTime = TimestampToDateTime((string)dataJO["inParkTime"], "ms"),
                            ParkingMinutes = ((int)dataJO["parkTime"]).ConvertUnit('/'),    // 停车时长（分钟）
                            //ParkingTotalFee = ((double)dataJO["receivableMoney"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)dataJO["receivableMoney"]).ConvertUnit(), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = dataJO["payedMoney"] != null ? ((double)dataJO["payedMoney"]).ConvertUnit() : 0, // 已经支付过的金额
                        };
                        res.Data.ParkingTotalFee = ((double)dataJO["receivableMoney"]).ConvertUnit() + res.Data.PaidAmount;
                    }
                    else
                    {
                        err = "查询停车费失败";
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
        /// 停车费支付接口 http://111.20.200.226:82/ipms//integration/kingdo/payment/success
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

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            order.PlateNo,
                            order.ParkingFee.ConvertUnit('/').ToString("f2"),
                            order.OrderPrice.ConvertUnit('/').ToString("f2"),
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
                        if ((bool)contentJO["success"] && (bool)contentJO["data"])
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = "支付停车费失败";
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

        #region 车辆停放位置
        ///// <summary>
        ///// 车辆停放位置查询接口
        ///// </summary>
        ///// <param name="parkId"></param>
        ///// <param name="plateNo"></param>
        ///// <param name="pageIndex"></param>
        ///// <param name="pageSize"></param>
        ///// <returns></returns>
        //public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        //{
        //    string err = string.Empty;
        //    ResponseModel<ParkExternCall> result = null;
        //    ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

        //    try
        //    {
        //        result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string> {
        //           plateNo.Substring(0,1),plateNo.Substring(1)
        //        }, 0, IsProduct, pid: PID);

        //        if (result.Code == 1)
        //        {
        //            JObject contentJO = JObject.Parse(result.Data.Response);
        //            if ((int)contentJO["code"] == 1)
        //            {
        //                var dataJO = contentJO["data"];
        //                JArray array = (JArray)dataJO["pageData"];
        //                if (array == null || array.Count == 0)
        //                    err = "无相关记录";
        //                else
        //                {
        //                    res.Data = new List<CarLocInfo>();
        //                    foreach (var pls in array)
        //                    {
        //                        res.Data.Add(new CarLocInfo()
        //                        {
        //                            //ParkID = int.Parse(parkId),
        //                            //ParkName = (string)pls["parkName"],
        //                            //AreaName = (string)pls["area"],//区域
        //                            SpaceNo = (string)pls["carportCode"],//停车位编号
        //                            PlateNo = string.IsNullOrWhiteSpace((string)pls["carNum"]) ? "" : (string)pls["carNum"],
        //                            //FloorName = (string)pls["floorName"],//楼层名称
        //                            CarImage = ((string)pls["carImgUrl"]).Replace("192.168.10.241:8082", "112.11.245.200:8001"),//车辆图片
        //                            //EntryTime = (string)pls["entryTime"],//进场时间
        //                            //ParkingMinutes = (string)pls["parkMinutes"],//已停放时长
        //                        });
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                err = (string)contentJO["RspMsg"];
        //            }
        //        }
        //        else
        //        {
        //            err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        err = string.Format("接口异常：{0}", ex.Message);
        //    }
        //    finally
        //    {
        //        HandleRes(err, res, result);
        //    }

        //    return res;
        //}
        #endregion
    }
}
/*
 {"data":{"carInNumPicUrl":"/ipms/imageConvert/originalImage?fileUrl=http%3A%2F%2F10.0.10.12%3A8082%2Fd%2F1000081%241%240%240%2F20180518%2F11%2F1824-2133222-0.jpg%3Fleft%3D1235%26top%3D612%26right%3D1348%26bottom%3D646","carInPicUrl":"/ipms/imageConvert/originalImage?fileUrl=http%3A%2F%2F10.0.10.12%3A8082%2Fd%2F1000081%241%240%240%2F20180518%2F11%2F1824-2133222-0.jpg","carNum":"陕AR95X3","carType":2,"inParkTime":1526613504000,"ownerType":5,"parkCode":"null_001","parkName":"景恒广场地下停车场","parkTime":9202,"queryType":1,"receivableMoney":"6"},"errMsg":"success","success":true}
     */
