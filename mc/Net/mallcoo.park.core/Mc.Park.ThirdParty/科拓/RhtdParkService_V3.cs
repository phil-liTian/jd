using Mc.Park.BaseRepository;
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
    /// 【10775】【瑞虹天地】  第三版
    /// 接的科拓的接口
    /// </summary>
    public class RhtdParkService_V3 : BaseParkService
    {
        #region 构造函数  
        /// <summary>
        /// 构造函数   【10775】【瑞虹天地】  第三版
        /// </summary>
        /// <param name="mid"></param>
        public RhtdParkService_V3(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();

        public MethodConfig MethodConfig { get; private set; }

        #region Header中添加验证信息
        private async Task<string> Init(string method, int index/*, out string key*/)
        {
            int parkCount = 4;

            //Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            BaseConfig baseConfig = null;
            if (IsProduct)
            {
                baseConfig = Config.ProConfig;
            }
            else
            {
                baseConfig = Config.PreConfig;
            }
            string token = "";
            string[] tokenlist = baseConfig.Token.Split(';');
            if (tokenlist.Length == parkCount)
            {
                token = tokenlist[index];
            }

            string headsTemp = MethodConfig.Headers.Replace("{a}", token);
            MethodConfig.Headers = headsTemp;

            //去掉其他两个停车场的配置
            string temp = "";
            if (IsProduct)
            {
                //付费基地址
                temp = Config.ProConfig.ParkFeeUrl;
                if (temp.Split(';').Length == parkCount)
                {
                    Config.ProConfig.ParkFeeUrl = temp.Split(';')[index];
                }
                //付费密钥
                temp = Config.ProConfig.ParkFeeEncryptKey;
                if (temp.Split(';').Length == parkCount)
                {
                    Config.ProConfig.ParkFeeEncryptKey = temp.Split(';')[index];
                }
                //Token
                temp = Config.ProConfig.Token;
                if (temp.Split(';').Length == parkCount)
                {
                    Config.ProConfig.Token = temp.Split(';')[index];
                }

                //停车基地址
                temp = Config.ProConfig.ParkUrl;
                if (temp.Split(';').Length == parkCount)
                {
                    Config.ProConfig.ParkUrl = temp.Split(';')[index];
                }
            }
            else
            {
                //停车基地址
                temp = Config.PreConfig.ParkFeeUrl;
                if (temp.Split(';').Length == parkCount)
                {
                    Config.PreConfig.ParkFeeUrl = temp.Split(';')[index];
                }
                //付费密钥
                temp = Config.PreConfig.ParkFeeEncryptKey;
                if (temp.Split(';').Length == parkCount)
                {
                    Config.PreConfig.ParkFeeEncryptKey = temp.Split(';')[index];
                }
                //Token
                temp = Config.PreConfig.Token;
                if (temp.Split(';').Length == parkCount)
                {
                    Config.PreConfig.Token = temp.Split(';')[index];
                }

                //停车基地址
                temp = Config.PreConfig.ParkUrl;
                if (temp.Split(';').Length == parkCount)
                {
                    Config.PreConfig.ParkUrl = temp.Split(';')[index];
                }
            }

            string key = string.Empty;
            if (IsProduct)
            {
                key = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                key = Config.PreConfig.ParkFeeEncryptKey;
            }
            return key;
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
                //根据ParkID来区分账号和密码
                //所以一定不能修改当前ParkID
                string key = "";
                int index = 0;
                switch (parkId)
                {
                    case "10":
                        index = 0;
                        break;
                    case "20":
                        index = 1;
                        break;
                    case "30":
                        index = 2;
                        break;
                    case "40":
                        index = 3;
                        break;
                }

                key = await Init("GetParkingPaymentInfo", index/*, out key*/);
                //发送请求
                result = await HttpRequestUtil.SendRequest(MallID, key, "yyyyMMdd", "GetParkingPaymentInfo", new
                {
                    parkId = parkId,
                    plateNo = plateNo,
                    freeMinutes = freeMinutes,
                    freeAmount = freeAmount,
                    barcode = barcode
                }, 1, IsProduct, Config, MethodConfig, pid: PID, encryptEncodeStr: "GBK");

                if (result.Code == 1)
                {
                    //响应结果
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.ParseExact((string)contentJO["entryTime"], "yyyy-MM-dd HH:mm:ss", null),//入场时间
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                string payType = "0";//2--微信，1-----支付宝
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "2";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                //根据ParkID来区分账号和密码
                //所以一定不能修改当前ParkID
                string key = "";
                int index = 0;
                var park = await parkRepo.GetAsync(x => x.ID == order.ParkID);
                string parkcode = park != null ? park.ParkCode : "";
                switch (parkcode)
                {
                    case "10":
                        index = 0;
                        break;
                    case "20":
                        index = 1;
                        break;
                    case "30":
                        index = 2;
                        break;
                    case "40":
                        index = 3;
                        break;
                }

                key = await Init("PayParkingFee", index/*, out key*/);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, key, "yyyyMMdd", "PayParkingFee", new
                        {
                            parkId = order.ThirdParkCode,
                            feeId = order.FeeID,
                            plateNo = order.PlateNo,
                            payTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            unPayAmount = order.ParkingFee,//本次结算金额
                            amount = order.OrderPrice,//支付金额
                            deductionAmount = order.FreeAmount,//优惠总金额
                            payType = payType
                        }, 1, IsProduct, Config, MethodConfig, pid: PID, encryptEncodeStr: "GBK");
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
                //根据ParkID来区分账号和密码
                //所以一定不能修改当前ParkID
                string key = "";
                int index = 0;
                switch (parkId)
                {
                    case "10":
                        index = 0;
                        break;
                    case "20":
                        index = 1;
                        break;
                    case "30":
                        index = 2;
                        break;
                    case "40":
                        index = 3;
                        break;
                }

                key = await Init("GetFreeSpaceNum", index/*, out key*/);

                var para = new
                {
                    parkid = parkId
                };

                result = await HttpRequestUtil.SendRequest(MallID, key, "yyyyMMdd", "GetFreeSpaceNum", para, 0, IsProduct, Config, MethodConfig, pid: PID, encryptEncodeStr: "GBK");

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
                                    ParkCode = parkId.ToString(),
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
