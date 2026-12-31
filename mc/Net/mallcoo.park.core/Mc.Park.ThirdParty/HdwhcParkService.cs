using MallCoo.Framework.MongoDB;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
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
    /// 红豆万华城 10888 10887
    /// </summary>
    public class HdwhcParkService : BaseParkService
    {
        static EnterInfoRepo enterInfoRepo = RepositoryContainer.Resolve<EnterInfoRepo>();

        #region 构造函数
        /// <summary>
        /// 南京太阳城
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HdwhcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private async Task<string> GetTradeID(string parkCode, string plateNo)
        {
            var enterInfo = await enterInfoRepo.GetAsync(x => x.MallID == MallID && x.ParkCode == parkCode && x.PlateNo == plateNo && x.CarStatus == 1, null,
                x => x.CreateTime, SortType.Descending);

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
                var recordId = await GetTradeID(parkId, plateNo);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    parkId,
                    plateNo,
                    freeAmount.ToString(),
                    recordId
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeld"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = ((int)contentJO["parkingMinutes"])/* - ((int)dataJO["profit_time_total"])*/,    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentJO["totalAmount"]), // 单位(分)                          
                            ParkingFee = ((double)contentJO["unPayAmount"]), // 单位(分)
                            FreeAmount = ((double)contentJO["deductionAmount"]), // 优惠总金额
                            PaidAmount = ((double)contentJO["paidAmount"]), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["resMsg"];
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
                var recordId = await GetTradeID(order.ThirdParkCode, order.PlateNo);

                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;

                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var pt = Dict.Get_PayTypeDict_Rhtd(order.PayType);
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee",
                            new List<string>()
                            {
                                order.ThirdParkCode,
                                recordId,
                                order.FeeID,
                                order.OrderTradeNo,
                                order.PlateNo,
                                DateTime.Now.ToString("yyyyMMddHHmmss"),
                                order.ParkingFee.ToString(),
                                order.OrderPrice.ToString(),
                                order.FreeAmount.ToString(),
                                order.PayChannel.ToString(),
                                pt,
                                order.MemberInfo!=null?JsonConvert.SerializeObject(order.MemberInfo):"[]"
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
                        if ((int)contentJO["resCode"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["resMsg"];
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
}
