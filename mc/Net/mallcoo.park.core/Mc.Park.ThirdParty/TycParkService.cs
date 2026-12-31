using MallCoo.Framework.MongoDB;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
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
    /// 南京太阳城 测试|10528，正式|10529
    /// </summary>
    public class TycParkService : BaseParkService
    {
        static EnterInfoRepo enterInfoRepo = RepositoryContainer.Resolve<EnterInfoRepo>();

        #region 构造函数
        /// <summary>
        /// 南京太阳城
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public TycParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string GetSign(string parkCode, string timestamp)
        {
            string str = $"{ parkCode}BCSOFTWARE{timestamp}";
            return EncryptHelper.StrToMd5All(str).ToLower();
        }

        private async Task<string> GetTradeID(string parkCode, string plateNo)
        {
            var enterInfo = await enterInfoRepo.GetAsync(x => x.MallID == MallID && x.ParkCode == parkCode && x.PlateNo == plateNo && x.CarStatus == 1, null,
                x => x.CreateTime,SortType.Descending);

            //if (enterInfo == null)
            //    enterInfo = new EnterInfo { TradeID = "5" };

            return enterInfo?.TradeID ?? "";
        }

        #region 停车费查询
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                var sign = GetSign(parkId, timestamp);
                var recordId = await GetTradeID(parkId, plateNo);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { timestamp, sign, parkId, plateNo, recordId }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["status"] == "success")
                    {
                        var dataJO = contentJO["datas"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["order_id"],//停车场交易号      
                            EntryTime = DateTime.ParseExact((string)dataJO["in_time"], "yyyyMMddHHmmss", null),
                            ParkingMinutes = ((int)dataJO["stop_time_total"])/* - ((int)dataJO["profit_time_total"])*/,    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["charge"]), // 单位(分)                          
                            ParkingFee = ((double)dataJO["pay_charge"]), // 单位(分)
                            FreeAmount = ((double)dataJO["profit_charge_total"]) + freeAmount, // 优惠总金额
                            PaidAmount = ((double)dataJO["paid_total"]), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["memo"];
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
                var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                var sign = GetSign(order.ThirdParkCode, timestamp);
                var recordId = await GetTradeID(order.ThirdParkCode, order.PlateNo);

                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var pt = Dict.Get_PayTypeDict_Tyc(order.PayType);
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee",
                            new List<string>()
                            {
                                timestamp,
                                sign,
                                order.ThirdParkCode,
                                order.PlateNo,
                                recordId,
                                order.FeeID,
                                order.ParkingFee.ToString(),
                                //order.OrderPrice.ToString(),
                                DateTime.Now.ToString("yyyyMMddHHmmss"),
                                pt,
                                order.OrderNo,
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
                        if ((string)contentJO["status"] == "success")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["memo"];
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
    }

    /// <summary>
    /// 卓越大融城 测试|10322，正式|10323
    /// </summary>
    public class ZydrcParkService : TycParkService
    {
        /// <summary>
        /// 卓越大融城
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ZydrcParkService(long mid, bool isProduct = false, long pid = 0) : base(mid, isProduct, pid)
        {
        }
    }
}
