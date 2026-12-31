using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 深圳华润万象会 速宾Subin
    /// </summary>
    public class SzHrwxhParkService : BaseParkService
    {
        /// <summary>
        /// 序列号仓储
        /// </summary>
        private ParkFeeDaySeqRepo seqRepo = RepositoryContainer.Resolve<ParkFeeDaySeqRepo>();

        #region 构造函数
        public SzHrwxhParkService(long mid, bool isProduct = false, long pid = 0)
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
                //原Ticket参数只能传小票号，现该参数接受传小票号或车牌号
                string ticket = barcode;
                if (string.IsNullOrEmpty(ticket))
                {
                    ticket = plateNo;
                }
                string data = string.Format("Seq={0}&Request=TicketPrice&Ticket={1}", seqno, ticket);

                //发送请求
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   EncryptHelper.AESEncrypt(data),
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        //响应结果
                        byte[] resByteArr = CommonHelper.StringToHexByte((string)contentJO["data"]);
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

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        //原Ticket参数只能传小票号，现该参数接受传小票号或车牌号
                        string ticket = order.Barcode;
                        if (string.IsNullOrEmpty(ticket))
                        {
                            ticket = order.PlateNo;
                        }
                        var seq = await seqRepo.GetSeq(DateTime.Now.Date, MallID);
                        string seqno = EncryptHelper.GetSeqNo(seq.Days, seq.Inc);
                        //string data = string.Format("Seq={0}&Request=TicketPayment&Ticket={1}&Amount={2}&DiscountAmount={3}&DiscountType={4}&PointsAmount=0",
                        //     seqno,
                        //     ticket,
                        //    (order.OrderPrice / 100.00).ToString("f2"),
                        //    (order.FreeAmount / 100.00).ToString("f2"),
                        //    0
                        // );
                        var bonusDedu = string.IsNullOrEmpty(order.StandardFeeAmountOffest4) ? 0 : double.Parse(order.StandardFeeAmountOffest4)/100.0;
                        string data = string.Format("Seq={0}&Request=TicketPayment&Ticket={1}&Amount={2}&Source={4}&DiscountAmount={3}&DiscountType=1&PointsAmount={5}",
                             seqno,
                             ticket,
                            (order.OrderPrice / 100.00).ToString("f2"),
                            //(order.FreeAmount / 100.00).ToString("f2"),
                            ((order.FreeAmount / 100.00)- bonusDedu).ToString("f2"),//只传积分抵扣的
                            "maoku",
                            bonusDedu.ToString("f2")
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
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["code"] == 0)
                        {
                            //响应结果
                            byte[] resByteArr = CommonHelper.StringToHexByte((string)contentJO["data"]);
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
                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { parkId.ToString() }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<FreeSpaceNumInfo>();
                            for (int i = 0; i < array.Count; i++)
                            {
                                res.Data.Add(new FreeSpaceNumInfo()
                                {
                                    ParkID = (int)array[i]["parkId"],
                                    ParkCode = (string)array[i]["parkId"],
                                    ParkName = (string)array[i]["parkName"],
                                    FreeSpaceNum = (int)array[i]["freeSpaceNum"]//剩余车位数
                                });
                            }
                        }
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

        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            int totalCount = 0;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    //parkId.ToString(),
                    plateNo,
                    pageIndex.ToString(),
                    pageSize.ToString()
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            totalCount = (int)contentJO["totalNum"];
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    ParkID = (int)pls["parkId"],
                                    ParkName = (string)pls["parkName"],
                                    PlateNo = (string)pls["plateNo"],//车牌号
                                    AreaName = (string)pls["area"],//区域
                                    SpaceNo = (string)pls["spaceNo"],//停车位编号
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["carImage"],//车辆图片
                                    EntryTime = (string)pls["inTime"],//进场时间
                                    ParkingMinutes = (string)pls["parkTime"],//已停放时长
                                });
                            }
                        }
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
    }
}
