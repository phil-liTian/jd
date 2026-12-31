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
    /// 兴业太古汇 11132 11131
    /// </summary>
    public class TghParkServiceV2 : BaseParkService
    {
        /// <summary>
        /// 序列号仓储
        /// </summary>
        private ParkFeeDaySeqRepo seqRepo = RepositoryContainer.Resolve<ParkFeeDaySeqRepo>();

        #region 构造函数
        public TghParkServiceV2(long mid, bool isProduct = false, long pid = 0)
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
                        //原Ticket参数只能传小票号，现该参数接受传小票号或车牌号
                        string ticket = order.Barcode;
                        if (string.IsNullOrEmpty(ticket))
                        {
                            ticket = order.PlateNo;
                        }
                        else
                        {
                            ticket = CommonHelper.SubinFormatTicket(ticket);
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
                        string data = string.Format("Seq={0}&Request=TicketPayment&Ticket={1}&Amount={2}&Source={4}&Discount={3}",
                             seqno,
                             ticket,
                            (order.OrderPrice / 100.00).ToString("f2"),
                            (order.FreeAmount / 100.00).ToString("f2"),
                            "maoku"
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
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            List<string> entryParms = new List<string>();
            entryParms.Add(ParkEncryptKey.Split(';')[0]);//车场编号
            entryParms.Add(plateNo);
            entryParms.Add(DateTime.Now.ToString("yyyyMMdd"));
            entryParms.Add(ParkEncryptKey.Split(';')[2]);//秘钥

            StringBuilder sb = new StringBuilder();
            foreach (var item in entryParms)
            {
                sb.Append(item);
            }
            var key = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(sb.ToString());

            try
            {
                //pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    ParkEncryptKey.Split(';')[1],//appId
                    key,
                    ParkEncryptKey.Split(';')[0],
                    plateNo
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if (contentJO["resCode"] != null && (byte)contentJO["resCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                string floorName = (string)pls["floorName"];
                                string spaceNo = (string)pls["spaceNo"];
                                try
                                {
                                    spaceNo = (floorName == "LG1" || floorName == "LG2") ? ((string)pls["spaceNo"]).Insert(2, "-") : ((string)pls["spaceNo"]).Insert(1, "-"); //停车位编号
                                }
                                catch(Exception ex) { }
                                res.Data.Add(new CarLocInfo()
                                {
                                    ParkID = (int)pls["parkId"],
                                    ParkName = (string)pls["parkName"],
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    AreaName = (string)pls["area"],//区域
                                    SpaceNo = spaceNo,
                                    PlateNo = plateNo,//车牌号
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
                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument();
                    docRoot.XmlResolver = null;
                    docRoot.LoadXml(result.Data.Response);
                    JObject contentJO = JObject.Parse(docRoot.InnerText);
                    if (contentJO["resCode"] != null && (byte)contentJO["resCode"] == 0)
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
    }
}
