using Mc.Custom.ClientApp.Repository.TrdData;
using Mc.Custom.Code;
using Mc.Mall.Service.ContractModel;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.TrdData
{
    /// <summary>
    /// 数衍
    /// </summary>
    public class GooagooService
    {
        const string ExMallConfig_TrdDataSyncToBI = "Gooagoo_McOpen10App_ToBI";
        const string ExMallConfig_GooagooApp = "Gooagoo_App";
        /// <summary>
        /// 店铺销售数据查询
        /// </summary>
        const string TrdAnyMethod_ShopSaleDataQuery = "GooagooShopSaleDataQuery";
        /// <summary>
        /// 第三方店铺对应关系查询 - 未使用
        /// </summary>
        const string TrdAnyMethod_ShopEntityRelations = "GetShopEntityRelations";

        #region 数据仓储
        private GooagooShopSaleDataRepo gooagooShopSaleDataRepo => RepositoryContainer.Resolve<GooagooShopSaleDataRepo>();
        #endregion

        #region 公开接口
        public async Task<GooagooApp> GetGooagooApp(long mallId)
        {
            var res = await MallExtentionConfigService.GetMallExtentionConfigValue<GooagooApp>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExMallConfig_GooagooApp,
            });
            if (res.Item1)
            {
                return res.Item2;
            }
            #region 本地调试
#if DEBUG
            return new GooagooApp
            {
                AppId = "0a1106a395c34efda18abcfaf3be8c90",
                AppKey = "2c9084877acdc792017acdc7921a0000",
                AppSecret = "215FFBE5514DC71A0C596C1797C54453",
                Shop = "1E3RBD2446J0EE0AB2M10262SJ001BLR",
            };
#endif
            #endregion;
            return new GooagooApp();
        }

        /// <summary>
        /// 获取店铺销售数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="app"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="devId"></param>
        /// <returns></returns>
        public async Task<List<GooagooShopSaleDataQueryListItem>> ShopSaleDataQuery(long mallId, GooagooApp app, DateTime fromDate, DateTime toDate, long devId)
        {
            if (app == null)
            {
                app = await GetGooagooApp(mallId);
            }
            //获取ShopIds
            var request = new GooagooRequest(app)
            {
                lowerMethod = "com.gooagoo.open.shop.saledata.query",
            };
            request.DataDic.Add("shopIds", new[] { app.Shop });
            request.DataDic.Add("fromDate", fromDate.ToString("yyyyMMdd"));
            request.DataDic.Add("toDate", toDate.ToString("yyyyMMdd"));

            var shopListRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest()
            {
                MallID = mallId,
            });
            if (shopListRes.Code != 1 || shopListRes.Data == null || shopListRes.Data.Count == 0)
            {
                return new List<GooagooShopSaleDataQueryListItem>();
            }
            var shopDic = shopListRes.Data.Select(o => o.ShopID).ToDictionary(o => o, p => "");
            foreach (var item in shopDic.Keys.ToArray())
            {
                var trdShopInfos = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.GetThirdCodeByShopIDAsync(new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.GetThirdCodeByShopIDParm()
                {
                    MallID = mallId,
                    ThirdType = 1,
                    DevID = devId,
                    ShopID = item,
                });
                if (trdShopInfos.Code == 1 && trdShopInfos.Data != null && trdShopInfos.Data.Count > 0)
                {
                    shopDic[item] = trdShopInfos.Data.First().ShopCode;
                }
                else
                {
                    shopDic.Remove(item);
                }
            }
            //填充外部商户ID
            request.DataDic.Add("shopEntityIds", shopDic.Values.ToArray());

            Sign(request);

            var trdRes = await TrdAnyAsync<List<GooagooShopSaleDataQueryListItem>>(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_ShopSaleDataQuery,
                Args = new List<string> {
                        request.appId,
                        request.appKey,
                        request.method,
                        request.timestamp,
                        request.messageFormat,
                        request.v,
                        request.sign,
                        request.signMethod,
                        request.lowerMethod,
                        request.data,
                    }
            });
            if (trdRes.Item1)
            {
                return trdRes.Item2;
            }
            else
            {
                return new List<GooagooShopSaleDataQueryListItem>();
            }
        }

        /// <summary>
        /// 获取店铺销售数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="app"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="devId"></param>
        /// <param name="func">每个店铺数据的处理方法</param>
        /// <returns></returns>
        public async Task ShopSaleDataQuery(long mallId, GooagooApp app, DateTime fromDate, DateTime toDate, long devId, Func<GooagooShopSaleDataQueryListItem, long, string, Task<McOpenAPI.McOpenAPI10ContractModel.BIEventResponseData>> func)
        {
            if (app == null)
            {
                app = await GetGooagooApp(mallId);
            }
            //获取ShopIds
            var request = new GooagooRequest(app)
            {
                lowerMethod = "com.gooagoo.open.shop.saledata.query",
            };
            request.DataDic.Add("shopIds", new[] { app.Shop });
            request.DataDic.Add("fromDate", fromDate.ToString("yyyyMMdd"));
            request.DataDic.Add("toDate", toDate.ToString("yyyyMMdd"));
            var shopIds = new HashSet<long>();
            long totalCount = 0;
            long getCount = 0;
            int pageIndex = 1;
            do
            {
                var shopListRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListWithTotalAsync(new Mall.Service.ContractModel.GetShopListWithTotalRequest()
                {
                    MallID = mallId,
                    PageIndex = pageIndex,
                    PageSize = 100,
                });
                if (shopListRes.Code != 1 || shopListRes.Data == null || shopListRes.Data.Count == 0)
                {
                    return;
                }
                totalCount = shopListRes.Data.Count;
                getCount += shopListRes.Data.ShopList?.Count ?? 0;
                foreach (var item in shopListRes.Data.ShopList)
                {
                    shopIds.Add(item.ID);
                }
                pageIndex++;
            } while (getCount < totalCount);
            var shopDic = shopIds.ToDictionary(o => o, p => "");
            foreach (var item in shopDic.Keys.ToArray())
            {
                var trdShopInfos = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.GetThirdCodeByShopIDAsync(new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.GetThirdCodeByShopIDParm()
                {
                    MallID = mallId,
                    ThirdType = 1,
                    DevID = devId,
                    ShopID = item,
                });
                if (trdShopInfos.Code == 1 && trdShopInfos.Data != null && trdShopInfos.Data.Count > 0)
                {
                    shopDic[item] = trdShopInfos.Data.First().ShopCode;
                }
                else
                {
                    shopDic.Remove(item);
                    continue;
                }

                //填充外部商户ID
                request.DataDic["shopEntityIds"] = new[] { shopDic[item] };

                Sign(request);

                var trdRes = await TrdAnyAsync<List<GooagooShopSaleDataQueryListItem>>(new MVip.Contract.Param.AnyParam()
                {
                    MallID = mallId,
                    Method = TrdAnyMethod_ShopSaleDataQuery,
                    Args = new List<string> {
                        request.appId,
                        request.appKey,
                        request.method,
                        request.timestamp,
                        request.messageFormat,
                        request.v,
                        request.sign,
                        request.signMethod,
                        request.lowerMethod,
                        request.data,
                    }
                });
                if (trdRes.Item1)
                {
                    foreach (var shopSale in trdRes.Item2)
                    {
                        shopSale.ResponseData = trdRes.Item4.Data.Response;
                        await func(shopSale, item, shopDic[item]);
                        //if (shopSale.reviewStatus == 2)
                        //{
                        //}
                    }
                }
            }
        }

        /// <summary>
        /// 获取商户销售数据并推送到BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public async Task SendShopSaleDataToBI(long mallId, DateTime fromDate, DateTime toDate)
        {
            var app = await GetGooagooApp(mallId);
            var openAppConfigRes = await MallExtentionConfigService.GetMallExtentionConfigMcOpen10AppSetting(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExMallConfig_TrdDataSyncToBI,
            });
            #region 本地调试
#if DEBUG

            openAppConfigRes = new Tuple<bool, Entity.OpenPlatform.AppSetting>(true, new Entity.OpenPlatform.AppSetting()
            {
                AppId = "60e4276f1c415a14b01678a9",
                PublicKey = "UP6t66",
                PrivateKey = "4f34141b15a07b01",
                DevId = 1,
            });
#endif
            #endregion
            if (!openAppConfigRes.Item1)
            {
                return;
            }
            if (openAppConfigRes.Item2.DevId == 0)
            {
                //获取开放平台应用信息
                var openAppRes = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.GetAppByPubKeyAsyncV1(new OpenPlatform.Service.ContractModel.DTO.Service.V1.User.GetAppByPubKeyParam()
                {
                    PublicKey = openAppConfigRes.Item2.PublicKey,
                    ApiName = McOpenAPI.APIUrls.BIEventDataImport,
                });
                if (openAppRes.Code != 1 || openAppRes.Data == null)
                {
                    return;
                }
                openAppConfigRes.Item2.DevId = openAppRes.Data.DevID;
            }
            Func<GooagooShopSaleDataQueryListItem, long, string, Task<McOpenAPI.McOpenAPI10ContractModel.BIEventResponseData>> func = async (GooagooShopSaleDataQueryListItem shopSaleData, long shopId, string shopCode) =>
             {
                 //入库留存
                 var saveShopSaleData = new Entity.TrdData.GooagooShopSaleData
                 {
                     MallID = mallId,
                     ShopId = shopId,
                     claimBillTotal = shopSaleData.claimBillTotal,
                     claimMoneyTotal = shopSaleData.claimMoneyTotal,
                     confirmMoney = shopSaleData.confirmMoney,
                     reviewStatus = shopSaleData.reviewStatus,
                     saleTime = shopSaleData.saleTime,
                     shopEntityId = shopSaleData.shopEntityId,
                     shopEntityName = shopSaleData.shopEntityName,
                     ResponseData = shopSaleData.ResponseData,
                 };
                 await gooagooShopSaleDataRepo.InsertAsync(saveShopSaleData);

                 var res = await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(new McOpenAPI.McOpenAPI10ContractModel.BIEvent401002()
                 {
                     unique_id = $"{shopSaleData.shopEntityId}_{shopSaleData.saleTime}",
                     shop_id = shopId.ToString(),
                     shop_code = shopCode,
                     dev_shop_id = shopSaleData.shopEntityId,
                     shop_name = shopSaleData.shopEntityName,
                     time = shopSaleData.saleTime.StrToDateTime("yyyyMMdd"),
                     payment_amount = shopSaleData.confirmMoney,
                     //status = shopSaleData.reviewStatus.ToString(),
                     status = GetReviewStatus(shopSaleData.reviewStatus),
                     sales_number = shopSaleData.claimBillTotal,
                     payment_details = new List<McOpenAPI.McOpenAPI10ContractModel.PaymentDetail>()
                     {
                        new McOpenAPI.McOpenAPI10ContractModel.PaymentDetail{
                            pay_amount = shopSaleData.confirmMoney,
                            pay_method = "未知"
                        }
                     }
                 }, openAppConfigRes.Item2);
                 return res.Data;
             };
            await ShopSaleDataQuery(mallId, app, fromDate, toDate, openAppConfigRes.Item2.DevId, func);
        }

        /// <summary>
        /// 调用第三方接口
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="anyParam"></param>
        /// <returns></returns>
        public async Task<(bool, T, string, MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>)> TrdAnyAsync<T>(MVip.Contract.Param.AnyParam anyParam)
        {
            var anyRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(anyParam);
            if (anyRes.Code == 1)
            {
                if (anyRes.Data.IsSuccess)
                {
                    var gooagooRes = JsonConvert.DeserializeObject<GooagooBaseResponse<T>>(anyRes.Data.Response);
                    return (true, gooagooRes.data, "", anyRes);
                }
                return (false, default(T), anyRes.Data.ExceptionMessage, anyRes);
            }
            return (false, default(T), anyRes.Message, anyRes);
        }

        /// <summary>
        /// 生成签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public string Sign(GooagooRequest request)
        {
            if (string.IsNullOrEmpty(request.messageFormat))
            {
                request.messageFormat = "Json";
            }
            if (string.IsNullOrEmpty(request.v))
            {
                request.v = "1.0";
            }
            if (string.IsNullOrEmpty(request.signMethod))
            {
                request.signMethod = "MD5";
            }
            if (string.IsNullOrEmpty(request.method))
            {
                request.method = "gogo.open.auto.routing";
            }
            //生成data
            request.data = JsonConvert.SerializeObject(request.DataDic);
            //生成timestamp
            request.timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var elementDic = request.ToStringValueDictionary(ignoreAttributes: new List<Type>() { typeof(SignIgnoreAttribute), typeof(JsonIgnoreAttribute) });
            var elements = elementDic.GetListSortByASCII();
            var signParamString = elements.ToSignParamString((o) =>
            {
                return $"{o.Key}={o.Value}";
            }, "&");
            signParamString += "&key=" + request.appSecret;
            var sign = signParamString.MD5String(isLower: false);
            request.sign = sign;
            return sign;
        }
        #endregion

        #region 枚举及映射转换
        /// <summary>
        /// 上报状态
        /// 未上报=0；已上报=1；已审核=2；退回=3；审核中=4（其中，‘审核中’为多级审核流程中的状态）
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        string GetReviewStatus(int status)
        {
            switch (status)
            {
                case 0: return "未上报";
                case 1: return "已上报";
                case 2: return "已审核";
                case 3: return "退回";
                case 4: return "审核中";
                default: return "未知";
            }
        }
        #endregion

        #region 实体类
        /// <summary>
        /// 数衍开放平台应用账号
        /// </summary>
        public class GooagooApp
        {
            public string AppId { get; set; }
            public string AppKey { get; set; }
            public string AppSecret { get; set; }
            public string Shop { get; set; }
        }
        /// <summary>
        /// 数衍接口请求结构
        /// </summary>
        public class GooagooRequest
        {
            /// <summary>
            /// 数衍平台分发给开发者应用的ID，在开放平台创建应用时自动分配；	
            /// </summary>
            public string appId { get; set; }
            /// <summary>
            /// 数衍平台分发给开发者应用的appKey，在开放平台创建应用时自动分配；	
            /// </summary>
            public string appKey { get; set; }
            /// <summary>
            /// 数衍平台分发给开发者应用的appSecret，在开放平台创建应用时自动分配；	
            /// </summary>
            [JsonIgnore]
            [SignIgnore]
            public string appSecret { get; set; }
            /// <summary>
            /// 固定值，gogo.open.auto.routing	
            /// </summary>
            public string method { get; set; }
            /// <summary>
            /// 发送请求的时间，格式 “yyyyMMDDHHmmss”；	
            /// </summary>
            public string timestamp { get; set; }
            /// <summary>
            /// 接口报文格式，目前仅支持json格式；	
            /// </summary>
            public string messageFormat { get; set; }
            /// <summary>
            /// 接口版本，固定为：1.0；	
            /// </summary>
            public string v { get; set; }
            /// <summary>
            /// 签名值，详见签名算法；	
            /// </summary>
            [SignIgnore]
            public string sign { get; set; }
            /// <summary>
            /// 签名算法类型，目前仅支持MD5；	
            /// </summary>
            public string signMethod { get; set; }
            /// <summary>
            /// 业务接口名称；	
            /// </summary>
            public string lowerMethod { get; set; }
            /// <summary>
            /// 业务请求参数的集合，最大长度不限，除公共参数外所有请求参数都必须放在这个参数中传递；
            /// </summary>
            public string data { get; set; }

            /// <summary>
            /// 业务请求参数字典，用于生成data，不传输
            /// </summary>
            [JsonIgnore]
            [SignIgnore]
            public Dictionary<string, object> DataDic { get; private set; } = new Dictionary<string, object>();

            public GooagooRequest(GooagooApp gooagooApp)
            {
                appId = gooagooApp.AppId;
                appKey = gooagooApp.AppKey;
                appSecret = gooagooApp.AppSecret;
            }
        }

        /// <summary>
        /// 数衍接口公共响应
        /// </summary>
        public class GooagooBaseResponse<T>
        {
            /// <summary>
            /// 返回结果业务数据 Json数据.02
            /// </summary>
            public T data { get; set; }
            /// <summary>
            /// 成功或者失败
            /// </summary>
            public string rescode { get; set; }
            /// <summary>
            /// 错误信息
            /// </summary>
            public string resmsg { get; set; }
            /// <summary>
            /// 签名结果
            /// </summary>
            public string sign { get; set; }
        }

        /// <summary>
        /// 带接口返回原文
        /// </summary>
        public class GooagooBaseResponseDataItem
        {
            /// <summary>
            /// 返回原文
            /// </summary>
            public string ResponseData { get; set; }
        }

        /// <summary>
        /// 店铺销售数据查询
        /// </summary>
        public class GooagooShopSaleDataQueryListItem : GooagooBaseResponseDataItem
        {
            /// <summary>
            /// 货号信息
            /// </summary>
            public class GoodsNoListItem
            {
                /// <summary>
                /// 货号ID
                /// </summary>
                public string goodsNo { get; set; }
                /// <summary>
                /// 该货号上报的销售额
                /// </summary>
                public double money { get; set; }
                /// <summary>
                /// 货号名称
                /// </summary>
                public string goodsName { get; set; }
            }


            /// <summary>
            /// 货号信息
            /// </summary>
            public List<GoodsNoListItem> goodsNoList { get; set; }

            /// <summary>
            /// 上报次数
            /// </summary>
            public int claimNum { get; set; }
            /// <summary>
            /// 上报时间 yyyy-MM-dd 24hh:mm:ss
            /// </summary>
            public string claimTime { get; set; }
            /// <summary>
            /// 采集金额
            /// </summary>
            public double netSales { get; set; }
            /// <summary>
            /// 日结金额
            /// </summary>
            public double dailyBillAmount { get; set; }
            /// <summary>
            /// 审核时间yyyy-MM-dd 24hh:mm:ss
            /// </summary>
            public string reviewTime { get; set; }
            /// <summary>
            /// 推荐金额
            /// </summary>
            public double recommendAmount { get; set; }
            /// <summary>
            /// 数衍平台机构编号，平台内要求唯一性；
            /// </summary>
            public string shopId { get; set; }
            /// <summary>
            /// 数衍平台机构名称；
            /// </summary>
            public string shopName { get; set; }
            /// <summary>
            /// 数衍平台店铺编号，平台内要求唯一性；
            /// </summary>
            public string shopEntityId { get; set; }
            /// <summary>
            /// 数衍平台店铺名称；
            /// </summary>
            public string shopEntityName { get; set; }
            /// <summary>
            /// 店铺所在楼层
            /// </summary>
            public string floor { get; set; }
            /// <summary>
            /// 店铺所属业态
            /// </summary>
            public string shopType { get; set; }
            /// <summary>
            /// 合同编号
            /// </summary>
            public string contractNo { get; set; }
            /// <summary>
            /// 销售日期 yyyymmdd
            /// </summary>
            public string saleTime { get; set; }
            /// <summary>
            /// 上报状态：未上报=0；已上报=1；已审核=2；退回=3；审核中=4（其中，‘审核中’为多级审核流程中的状态）
            /// </summary>
            public int reviewStatus { get; set; }
            /// <summary>
            /// 上报金额
            /// </summary>
            public double claimMoneyTotal { get; set; }
            /// <summary>
            /// 上报单数
            /// </summary>
            public int claimBillTotal { get; set; }
            /// <summary>
            /// 审核金额（确认金额）；使用此字段，一定要结合上报状态进行取值。当状态为已审核时，该值才是真正经过商场确认的。
            /// </summary>
            public double confirmMoney { get; set; }
            /// <summary>
            /// 账单笔数
            /// </summary>
            public int billCount { get; set; }



            /// <summary>
            /// 
            /// </summary>
            public string saleAmount { get; set; }

        }
        /// <summary>
        /// 数衍 - 店铺对应关系对象
        /// </summary>
        public class GooagooShopEntityRelationListItem
        {
            /// <summary>
            /// 对应关系主键
            /// </summary>
            public string id { get; set; }
            /// <summary>
            /// 数衍科技机构ID
            /// </summary>
            public string shopId { get; set; }
            /// <summary>
            /// 数衍科技店铺ID
            /// </summary>
            public string shopEntityId { get; set; }
            /// <summary>
            /// 渠道类型
            /// </summary>
            public string channelCode { get; set; }
            /// <summary>
            /// 第三方店铺id
            /// </summary>
            public string merchantCode { get; set; }
            /// <summary>
            /// 第三方店铺名称
            /// </summary>
            public string merchantName { get; set; }
            /// <summary>
            /// 设备号
            /// </summary>
            public string deviceNo { get; set; }
            /// <summary>
            /// 合同号
            /// </summary>
            public string contractNo { get; set; }
            /// <summary>
            /// 备用字段，为json存储数据 	{"userid":"001"}
            /// </summary>
            public string note { get; set; }
            /// <summary>
            /// 本条对应关系创建时间 "Aug 9, 2016 4:17:30 PM"
            /// </summary>
            public string createTime { get; set; }
            /// <summary>
            /// 本条对应关系修改时间 "Aug 9, 2016 4:17:30 PM"
            /// </summary>
            public string cTimeStamp { get; set; }
        }
        #endregion
    }
}
