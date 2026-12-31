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
    public class CdJoycityParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数  10026   测试10071
        /// </summary>
        /// <param name="mid"></param>
        public CdJoycityParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 查询停车费
        /// <summary>
        /// 查询停车费
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="cardID"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var headjson = setHead("200106");
                var body = new
                {
                    wechatcode = "mallcooopenid",
                    vehicleno = plateNo,
                    cardno = "",
                    couponnum = ""
                };
                string bodyjson = Newtonsoft.Json.JsonConvert.SerializeObject(body);
                bodyjson = "[" + bodyjson + "]";

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    headjson,
                    bodyjson
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    JArray headreturn = (JArray)contentJO["head"];
                    if (headreturn != null && headreturn.Count > 0)
                    {
                        if ((string)headreturn[0]["rcode"] == "0000")
                        {
                            JArray bodyreturn = (JArray)contentJO["body"];
                            if (bodyreturn.Count > 0)
                            {
                                string date = (string)bodyreturn[0]["indate"];
                                string time = (string)bodyreturn[0]["intime"];
                                string datetime = date + time;
                                res.Data = new ParkingFeeInfo()
                                {
                                    //FeeId = (string)bodyreturn[0][""],//停车场交易号(暂无)                        
                                    EntryTime = DateTime.ParseExact(datetime, "yyyyMMddHHmmss", null),//入场时间
                                    ParkingMinutes = (int)bodyreturn[0]["times"],    // 停车时长（分钟）
                                    ParkingTotalFee = (double)bodyreturn[0]["totalfee"] * 100.0, // 单位(分)                          
                                    ParkingFee = (double)bodyreturn[0]["lastfee"] * 100.0, // 单位(分)
                                    FreeAmount = freeAmount, // 优惠总金额
                                    PaidAmount = (double)bodyreturn[0]["historyfee"] * 100.0, // 已经支付过的金额
                                };
                            }
                        }
                        else
                        {
                            err = (string)headreturn[0]["desc"];
                        }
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
        /// 支付停车费
        /// </summary>
        /// <param name="order">订单</param>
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
                var headjson = setHead("200107");
                var body = new
                {
                    wechatcode = "mallcooopenid",
                    vehicleno = order.PlateNo,
                    cardno = "",
                    couponnum = "",
                    payfee = order.ParkingFee / 100.0,
                    paymode = Dict.Get_PayTypeDict_Cdjoycity(order.PayType)
                };
                string bodyjson = Newtonsoft.Json.JsonConvert.SerializeObject(body);
                bodyjson = "[" + bodyjson + "]";

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>
                        {
                            headjson,
                            bodyjson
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
                        JArray headreturn = (JArray)contentJO["head"];

                        if (headreturn != null && headreturn.Count > 0)
                        {
                            if ((string)headreturn[0]["rcode"] == "0000")
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)headreturn[0]["desc"];
                            }
                        }
                        else
                        {
                            err = "返回数据异常";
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
                err = string.Format("接口异常：{0}", ex.Message);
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
                var headjson = setHead("200101");

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string>
                {
                    headjson
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    JArray headreturn = (JArray)contentJO["head"];

                    if (headreturn != null && headreturn.Count > 0)
                    {
                        if ((string)headreturn[0]["rcode"] == "0000")
                        {
                            JArray bodyreturn = (JArray)contentJO["body"];
                            if (bodyreturn.Count > 0)
                            {
                                res.Data = new List<FreeSpaceNumInfo>();
                                res.Data.Add(new FreeSpaceNumInfo()
                                {
                                    //ParkID = 1,
                                    ParkCode = parkId,
                                    ParkName = "成都大悦城车场",
                                    FreeSpaceNum = (int)bodyreturn[0]["totalleftnum"]//剩余车位数
                                });
                            }
                        }
                        else
                        {
                            err = (string)headreturn[0]["desc"];
                        }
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
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                var headjson = setHead("200122");
                var body = new
                {
                    data = plateNo
                };
                string bodyjson = Newtonsoft.Json.JsonConvert.SerializeObject(body);
                bodyjson = "[" + bodyjson + "]";

                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                   headjson,
                   bodyjson
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    JArray headreturn = (JArray)contentJO["head"];
                    if (headreturn != null && headreturn.Count > 0)
                    {
                        if ((string)headreturn[0]["rcode"] == "0000")
                        {
                            JArray bodyreturn = (JArray)contentJO["body"];
                            if (bodyreturn.Count > 0)
                            {
                                res.Data = new List<CarLocInfo>();
                                foreach (var item in bodyreturn)
                                {
                                    //楼层名转换
                                    string flooname = item["pointname"].ToString().Substring(0, 1).ToUpper();
                                    if (flooname == "M" || flooname == "L" || flooname == "K")
                                    {
                                        flooname = "负三";
                                    }
                                    else if (flooname == "E" || flooname == "H" || flooname == "F" || flooname == "G")
                                    {
                                        flooname = "负二";
                                    }
                                    else
                                    {
                                        flooname = "负二";
                                    }

                                    res.Data.Add(new CarLocInfo()
                                    {
                                        ParkID = 1,
                                        PlateNo = (string)item["vehicleno"],
                                        SpaceNo = (string)item["pointname"],//停车位编号
                                        FloorName = flooname,//楼层名称
                                    });
                                }
                            }
                        }
                        else
                        {
                            err = (string)headreturn[0]["desc"];
                        }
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

        public string setHead(string mcode)
        {
            var dt = DateTime.Now;
            var mid = CommonHelper.GuidTo16String().ToUpper();
            var date = dt.ToString("yyyyMMdd");
            var t = dt.ToString("HHmmss");

            string mac = "mcode=" + mcode + "&mid=" + mid + "&date=" + date + "&time=" + t + "&ver=0001" + "&msgatr=10" + "&safeflg=11" + "&key=" + ParkFeeEncryptKey;
            var head = new
            {
                ver = "0001",
                mid = mid,
                mac = EncryptHelper.StrToMd5All(mac),
                mcode = mcode,
                msgatr = "10",
                safeflg = "11",
                time = t,
                date = date
            };

            string headjson = Newtonsoft.Json.JsonConvert.SerializeObject(head);
            headjson = "[" + headjson + "]";
            return headjson;
        }
    }
}
