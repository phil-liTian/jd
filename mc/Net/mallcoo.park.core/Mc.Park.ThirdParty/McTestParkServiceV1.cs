using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class McTestParkServiceV1 : BaseParkService
    {
        #region 构造函数  10169 10055 10060 10061
        /// <summary>
        /// 猫酷测试商场ID 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public McTestParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion


        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public static ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<ParkExternCallRepo>();

        private async Task<ParkDemoInfo> GetParkDemoInfo()
        {
            ParkDemoInfoRepo parkDemoInfoRepo = RepositoryContainer.Resolve<ParkDemoInfoRepo>();
            return await parkDemoInfoRepo.GetAsync(x => x.MallID == MallID);
        }

        private async Task<InterfaceConfig> Init(string method, string json)
        {
            InterfaceConfig interfaceConfig = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            MethodConfig MethodConfig = interfaceConfig.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            #region 获取配置字段 appid => MerchantId(商户编号)   key => ParkEncryptKey(停车密钥) secret => ParkFeeEncryptKey(付费密钥)
            BaseConfig baseConfig = null;
            if (IsProduct)
            {
                baseConfig = Config.ProConfig;
            }
            else
            {
                baseConfig = Config.PreConfig;
            }

            #endregion

            string headsTemp = MethodConfig.Headers.Replace("{a}", json);
            MethodConfig.Headers = headsTemp;
            interfaceConfig.MallName = json;
            Config.MallName = json;
            return interfaceConfig;
        }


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
            ResponseModel<ParkExternCall> result = new ResponseModel<ParkExternCall>() { Data = new ParkExternCall() };
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            //var config = await Init("GetParkingPaymentInfo", plateNo);

            try
            {

                var parkDemoInfo = await GetParkDemoInfo();
                if (parkId == "100111252")
                {
                    res.Code = Code.CodeEnum.ParkError.GetValue();
                    err = "test 100111252";
                }
                else
                {
                    //if (freeAmount < 600 && freeMinutes < 16)
                    //{
                    if (parkDemoInfo != null)
                    {
                        if (parkDemoInfo.ParkingTotalFee < 0)
                        {
                            res.Code = -1;
                            res.Data = null;
                            res.Message = $"接口异常：停车费设置有误";
                            err = "接口异常：停车费设置有误";
                        }
                        else
                        {
                            string FeeAttachIDStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                            {
                                ParkArea = "北区",
                                ParkStartDateTime = DateTime.Now.AddMinutes(-parkDemoInfo.ParkingMinutes).ToString("yyyyMMddhhmmss"),
                                TotalTime = parkDemoInfo.ParkingMinutes,
                                TotalAmount = parkDemoInfo.ParkingTotalFee.ConvertUnit('/'),
                                EntryTime = DateTime.Now.AddMinutes(-parkDemoInfo.ParkingMinutes).ToString("yyyy-MM-dd HH:mm:ss")
                            });
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = Guid.NewGuid().ToString() + "$" + "-2",//停车场交易号                          
                                EntryTime = DateTime.Now.AddMinutes(-parkDemoInfo.ParkingMinutes),//入场时间
                                ParkingMinutes = parkDemoInfo.ParkingMinutes,    // 停车时长（分钟）
                                ParkingTotalFee = parkDemoInfo.ParkingTotalFee, // 单位(分)                          
                                ParkingFee = parkDemoInfo.ParkingTotalFee, // 单位(分)
                                FreeAmount = (freeMinutes * parkDemoInfo.TimeConvertMoney) + freeAmount, // 优惠总金额
                                PaidAmount = 0, // 已经支付过的金额
                                                //OfflineDeduction = "优惠金额描述",
                                FeeAttachID = FeeAttachIDStr,
                            };
                        }
                    }
                    else
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = Guid.NewGuid().ToString(),//停车场交易号                          
                            EntryTime = DateTime.Now.AddHours(-2),//入场时间
                            ParkingMinutes = 120,    // 停车时长（分钟）
                            ParkingTotalFee = 1600, // 单位(分)                          
                            ParkingFee = 1600, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                        };
                        //}
                        //else
                        //{
                        //    res.Code = Code.CodeEnum.ParkError.GetValue();
                        //    err = "优惠金额不能大于等于6元，优惠时长不能大于等于16分钟";
                        //}
                    }
                    //if (plateNo =="鄂A00001")//测试代码
                    //{
                    //    string key = MallID + "_A00001";
                    //    var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(key);
                    //    if (cacheObj == null)
                    //    {
                    //        cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, key, "test redis");
                    //        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(2));
                    //        res.Data.ParkingMinutes = 200;
                    //    }
                    //    else
                    //    {
                    //        res.Data.ParkingMinutes = 15;
                    //    }
                    //}
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}|{1}", ex.Message, ex.StackTrace);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            //await new ParkExternCallRepo().InsertAsync(new ParkExternCall { MallID = MallID, Method = "GetParkingPaymentInfo",Keyword=plateNo, Request = config.MallName, Response = Config.MallName, CreateTime = DateTime.Now });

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
            ResponseModel<ParkExternCall> result = new ResponseModel<ParkExternCall>() { Data = new ParkExternCall() };
            ResponseModel<bool> res = new ResponseModel<bool>();

            var test = Dict.Get_PayTypeDict_Cdjoycity(order.PayType);

            try
            {
                //测试代码
                //if(order.PlateNo =="鄂F00001")
                //{
                //    await Task.Delay(15000);
                //}
                #region 根据order的OrderTradeNo进行通知处理，首次进入进行记录，同OrderTradeNo支付

                string cacheKey = $"McTest_{order.OrderTradeNo}";
                var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                if (cacheObj != null)
                {
                    //返回车场通知失败
                    err = $"通知车场失败，失败原因：{order.OrderTradeNo}重复通知";
                    return res;
                }

                #endregion

                var orderId = order.FeeID.Split('$')[0];
                var parkDemoInfo = await GetParkDemoInfo();
                for (int i = -1; (i < 2) && !res.Data; i++)
                {
                    if (i == -1)
                    {
                        parkDemoInfo = null;
   
                        result.Data.MallID = order.MallID;
                        result.Data.CreateTime = DateTime.Now;
                        result.Data.Url = "www.mallcoo.cn";
                        result.Data.Method = "PayParkingFee";
                        result.Data.RequestObjs = new List<string>() { "aa" };
                        result.Data.Keyword = "aa";
                        result.Data.RequestType = "POST";
                        result.Data.InterfaceType = "车场";
                        result.Data.Header = "sss";
                        result.Data.Request = "orderId="+orderId;
                        result.Data.Response = "访问超时";
                        result.Data.ResContentType = "2121";
                        result.Data.Exceptions = "";
                        result.Data.ExCode = 0;
                        result.Data.ExMessage = "访问超时";
                        result.Data.IsSuccess = false;
                        result.Data.Memo = "lgfn";
                        result.Data.StartTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                        result.Data.EndTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                        result.Data.Mills = 2;
                        await parkExternCallRepo.InsertAsync(result.Data);
                    }
                    else
                    {
                        parkDemoInfo = await GetParkDemoInfo();
                        result.Data = new ParkExternCall();
                        result.Data.MallID = order.MallID;
                        result.Data.CreateTime = DateTime.Now;
                        result.Data.Url = "www.mallcoo.cn";
                        result.Data.Method = "PayParkingFee";
                        result.Data.RequestObjs = new List<string>() { "aa" };
                        result.Data.Keyword = "aa";
                        result.Data.RequestType = "POST";
                        result.Data.InterfaceType = "车场";
                        result.Data.Header = "sss";
                        result.Data.Request = "2222";
                        result.Data.Response = "返回数据成功";
                        result.Data.ResContentType = "2121";
                        result.Data.Exceptions = "";
                        result.Data.ExCode = 0;
                        result.Data.ExMessage = "返回数据成功";
                        result.Data.IsSuccess = true;
                        result.Data.Memo = "lgfn";
                        result.Data.StartTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                        result.Data.EndTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                        result.Data.Mills = 2;
                        await parkExternCallRepo.InsertAsync(result.Data);
                    }

                    if (parkDemoInfo != null)
                    {
                        if (parkDemoInfo.IsSuccess)
                        {
                            err = "";
                            res.Data = true;

                            cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, order.OrderTradeNo);
                            await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(30));
                        }
                        else
                        {
                            err = "通知车场失败";
                        }
                    }
                    else
                    {
                        err = "操作超时";
                    }
                    //只有获取数据出错时延迟
                    if (!res.Data)
                    {
                        await Task.Delay(1000);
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
            ResponseModel<ParkExternCall> result = new ResponseModel<ParkExternCall>() { Data = new ParkExternCall() };
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                #region demo
                List<CarLocInfo> Demo = new List<CarLocInfo>();
                Demo.Add(new CarLocInfo()
                {
                    PlateNo = "沪LG1566",
                    ParkID = 1,
                    ParkName = "猫酷测试车场",
                    SpaceNo = "3005",//停车位编号
                    FloorName = "B2",//楼层名称
                    CarImage = "http://i1.mallcoo.cn//mc/f9052048-95f2-4c6f-a6ff-efbd6d23cd1a_500x1_3_0_0.jpg",//车辆图片
                    EntryTime = DateTime.Now.AddHours(-2).ToString("yyyy-MM-dd HH:mm:ss"),//进场时间
                    ParkingMinutes = "02:00:00",//已停放时长
                });
                Demo.Add(new CarLocInfo()
                {
                    PlateNo = "沪LG1567",
                    ParkID = 1,
                    ParkName = "猫酷测试车场",
                    SpaceNo = "3004",//停车位编号
                    FloorName = "B2",//楼层名称
                    CarImage = "http://i1.mallcoo.cn//mc/e7e4ca60-2ef6-406b-845e-8facba0a5a77_500x1_3_0_0.jpg",//车辆图片
                    EntryTime = DateTime.Now.AddHours(-2).ToString("yyyy-MM-dd HH:mm:ss"),//进场时间
                    ParkingMinutes = "02:00:00",//已停放时长
                });
                Demo.Add(new CarLocInfo()
                {
                    PlateNo = "鲁LWU237",
                    ParkID = 1,
                    ParkName = "猫酷测试车场",
                    SpaceNo = "3003",//停车位编号
                    FloorName = "B2",//楼层名称
                    CarImage = "http://i1.mallcoo.cn//mc/b649a5fe-ac05-43e9-ae1e-1e53c69387a7_500x1_3_0_0.jpg",//车辆图片
                    EntryTime = DateTime.Now.AddHours(-2).ToString("yyyy-MM-dd HH:mm:ss"),//进场时间
                    ParkingMinutes = "02:00:00",//已停放时长
                });
                Demo.Add(new CarLocInfo()
                {
                    PlateNo = "鲁LST232",
                    ParkID = 1,
                    ParkName = "猫酷测试车场",
                    SpaceNo = "3002",//停车位编号
                    FloorName = "B1",//楼层名称
                    CarImage = "http://i1.mallcoo.cn//mc/549f005c-3440-4fd4-a852-7f39759da3ef_500x1_3_0_0.jpg",//车辆图片
                    EntryTime = DateTime.Now.AddHours(-2).ToString("yyyy-MM-dd HH:mm:ss"),//进场时间
                    ParkingMinutes = "02:00:00",//已停放时长
                });
                Demo.Add(new CarLocInfo()
                {
                    PlateNo = "鲁LST232",
                    ParkID = 1,
                    ParkName = "猫酷测试车场",
                    SpaceNo = "3001",//停车位编号
                    FloorName = "B2",//楼层名称
                    CarImage = "http://i1.mallcoo.cn//mc/549f005c-3440-4fd4-a852-7f39759da3ef_500x1_3_0_0.jpg",//车辆图片
                    EntryTime = DateTime.Now.AddHours(-2).ToString("yyyy-MM-dd HH:mm:ss"),//进场时间
                    ParkingMinutes = "02:00:00",//已停放时长
                });
                #endregion

                res.Data = new List<CarLocInfo>();
                if (plateNo.Length >= 7)
                {
                    res.Data.Add(new CarLocInfo()
                    {
                        PlateNo = plateNo,
                        ParkID = 1,
                        ParkName = "猫酷测试车场",
                        SpaceNo = "3001",//停车位编号
                        FloorName = "B2",//楼层名称
                        CarImage = "http://i1.mallcoo.cn//mc/549f005c-3440-4fd4-a852-7f39759da3ef_500x1_3_0_0.jpg",//车辆图片
                        EntryTime = DateTime.Now.AddHours(-2).ToString("yyyy-MM-dd HH:mm:ss"),//进场时间
                        ParkingMinutes = "02:00:00",//已停放时长
                    });
                }
                var temp = Demo.Where(x => x.PlateNo.Contains(plateNo)).ToList();
                res.Data.AddRange(temp);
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
