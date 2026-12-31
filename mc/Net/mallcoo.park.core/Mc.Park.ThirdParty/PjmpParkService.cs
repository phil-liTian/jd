using Mc.Park.BaseRepository;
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
    /// 磐基 272
    /// </summary>
    public class PjmpParkService : BaseParkService
    {
        /// <summary>
        /// 序列号仓储
        /// </summary>
        private ParkFeeDaySeqRepo seqRepo = RepositoryContainer.Resolve<ParkFeeDaySeqRepo>();

        #region 构造函数
        public PjmpParkService(long mid, bool isProduct = false, long pid = 0)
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
                var seq = await seqRepo.GetSeq(DateTime.Now.Date, MallID);
                string seqno = EncryptHelper.GetSeqNo(seq.Days, seq.Inc);
                barcode = CommonHelper.SubinFormatTicket(barcode);
                string data = string.Format("Seq={0}&Request=TicketPrice&Ticket={1}", seqno, barcode);

                //发送请求
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   EncryptHelper.AESEncrypt(data),
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    //响应结果
                    byte[] resByteArr = CommonHelper.StringToHexByte(result.Data.Response);
                    var priceInfo = EncryptHelper.AESDecrypt(resByteArr).GetDictionary();

                    if (!priceInfo.Keys.Contains("Error"))
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            Barcode = barcode,
                            FeeId = seqno,//停车场交易序列号                          
                            EntryTime = DateTime.ParseExact(priceInfo["Entry"], "dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.CurrentCulture),//入场时间
                            ParkingMinutes = Int32.Parse(priceInfo["Time"]),    // 停车时长（分钟）
                            ParkingTotalFee = double.Parse(priceInfo["Price"]) * 100, // 单位(分)                          
                            ParkingFee = (double.Parse(priceInfo["Price"]) - double.Parse(priceInfo["Discount"])) * 100, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = double.Parse(priceInfo["Discount"]) * 100, // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = priceInfo["Error"];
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

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var seq = await seqRepo.GetSeq(DateTime.Now.Date, MallID);
                        string seqno = EncryptHelper.GetSeqNo(seq.Days, seq.Inc);
                        string data = string.Format("Seq={0}&Request=TicketPayment&Ticket={1}&Amount={2}&DiscountAmount={3}&DiscountType={4}&PointsAmount=0",
                             seqno,
                             order.Barcode,
                            (order.OrderPrice / 100.00).ToString("f2"),
                            (order.FreeAmount / 100.00).ToString("f2"),
                            0
                         );

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            EncryptHelper.AESEncrypt(data),
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "E72C67CC6AF2D922AE74E5DCB5FFD99E22E12D56FAA267B219CD0FD5DAA7CB61BED16BC37D0B5186EEC2BE2B0812B1A12CF4361C2153ACA929EF395F1BF0AB9E";    //Seq=1&PaymentNr=1&Introduction=猫酷处理0元逻辑
                    }

                    if (result.Code == 1)
                    {
                        //响应结果
                        byte[] resByteArr = CommonHelper.StringToHexByte(result.Data.Response);
                        var resInfo = EncryptHelper.AESDecrypt(resByteArr).GetDictionary();

                        if (!resInfo.Keys.Contains("Error"))
                            res.Data = Int32.Parse(resInfo["PaymentNr"]) > 0; // 大于0成功，否则失败
                        else
                        {
                            err = resInfo["Error"];
                        }
                        if (res.Data)
                        {
                            err = "";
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
