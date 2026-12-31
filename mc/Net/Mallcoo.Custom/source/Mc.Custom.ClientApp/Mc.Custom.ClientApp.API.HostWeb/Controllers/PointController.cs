using Mc.ClientUser.Service.ContractModel;
using Mc.Consume.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.OpenPlatform_Ext;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CYDYC;
using Mc.Custom.ClientApp.Service.ContractModel.Point;
using Mc.Custom.ClientApp.Service.ContractModel.XC;
using Mc.Custom.ClientApp.Service.PointServiceimplement;
using Mc.Custom.ClientApp.Service.TaikooLi;
using Mc.Custom.Code;
using Mc.MallCardHelper;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class PointController : BaseApiController
    {
        private ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();
        static PointService service => new PointService();
        private static ConcurrentDictionary<string, ABSPointService> MallPointService = new ConcurrentDictionary<string, ABSPointService>();
        /// <summary>
        /// 扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>> GetBonus(PointRequest request)
        {
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = UID, ISRealBonus = true };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code == 1)
            {
                if (string.IsNullOrWhiteSpace(mallCardRes.Data.CardNo))
                {
                    return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 0, Message = "会员卡号为空" };
                }
            }
            else if (mallCardRes.Code == 403)
            {
                return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 403, Message = "您未开通会员卡" };
            }
            if (request.CustomType == "share")
            {
                return await service.ShareConsumeBonus(request, mallCardRes.Data);
            }
            // 购阿购定制
            if (request.CustomType == "goago")
            {
                // 查询消费信息
                return await service.GAGPosBonus(request, mallCardRes.Data);
            }
            if (request.CustomType == "goagonew")
            {
                return await service.GAGScanCodePosBonus(request, mallCardRes.Data);
            }
            if (request.CustomType == "gag")
            {
                return await service.goagoConsumeBonus(request, mallCardRes.Data);
            }
            if (request.CustomType == "goago_th")
            {
                return await service.GAGPosBonusVersionThird(request, mallCardRes.Data);
            }
            if (request.CustomType == "goago_us")
            {
                return await service.GAGPosBonusVersionUS(request, mallCardRes.Data);
            }
            if (request.CustomType == "cloudbox")
            {
                //天汇广场igc
                return await service.CloudboxPosBonus(request, mallCardRes.Data);
            }
            if (request.CustomType == "kkm_posbonus")
            {
                //厦门SM商业城 扫码积分定制
                return await service.XiaMenSm_PosBonus(request, mallCardRes.Data);
            }
            if (request.CustomType.Equals("hbbonus"))
            {
                return await service.huBangConsumeBonus(request, mallCardRes.Data);
            }
            if (request.CustomType.Equals("hd_trade"))
            {
                return await service.HDTradeConsumeBonus(request, mallCardRes.Data);
            }
            // 购阿购定制
            else if (request.CustomType == "goago_ld")
            {
                // 查询消费信息
                return await service.GAGPosBonus_LD(request, mallCardRes.Data);
            }
            else if (request.CustomType == "wxc")
            {
                // 查询消费信息
                return await service.SzWxcPosBonus(request, mallCardRes.Data);
            }
            else if (request.CustomType == "angjie")
            {
                // 昂捷 pos
                return await service.AngJiePosBonus(request, mallCardRes.Data);
            }
            else if (request.CustomType == "cdy")
            {
                // 成都大悦城
                return await service.CdDycPosBonus(request, mallCardRes.Data);

            }
            else if (request.CustomType == "hd")
            {
                //海鼎定制
                return await service.HdPosBonus(request, mallCardRes.Data);
            }
            else if (request.CustomType == "yy")
            {
                // 悦云定制[10911]
                return await service.YYPosBonus(request, mallCardRes.Data);
            }
            else if (request.CustomType == "ys")
            {
                // 悦商定制
                return await service.YSPosBonus(request, mallCardRes.Data);
            }
            else if (request.CustomType == "sd")
            {
                return await service.NumberUpConsumeBonus(request, mallCardRes.Data);
            }
            else if (request.CustomType == "hj")
            {
                // 荟聚定制
                return await service.YJHJPosBonus(request, mallCardRes.Data);
            }
            else if (request.CustomType == "syty")
            {
                // 荟聚定制
                return await service.PreCheckPosBonus(request, mallCardRes.Data);
            }

            ABSPointService pointService = MallPointService.GetOrAdd(request.CustomType, (x) =>
            {
                switch (request.CustomType)
                {
                    case "kcdal":
                        return new KCPointService();
                    case "ysm":
                        return new YSMPointService();
                    case "hy"://慧银
                        return new HYPointService();
                    case "dyc"://大悦城，使用猫酷crm，定制渠道
                        return new DYCPointService();
                    case "hdhf":// 海鼎华发
                        return new HDHFPointService();
                    case "hdn":// 海鼎新版本
                        return new HDNewPointService();
                    case "gh":// 科传新版本
                        return new KCPointNewService();
                    case "kkm":// 酷酷猫版本
                        return new KKMPointService();
                    case "kcp":// 科传非加密版
                        return new KCPlainPointService();
                    case "kc2":// 科传POS小票(竖线分隔+MD5签名)
                        return new KC2PointService();
                    default:
                        return null;
                }
            });
            if (pointService != null)
            {
                return await pointService.PosBonus(request, mallCardRes.Data);
            }
            //else if (request.CustomType == "hdqt")
            //{
            //    //前滩定制
            //    return await service.HdQTPosBonus(request, mallCardRes.Data);
            //    ////前滩定制
            //    //return await service.QueryTrade(new QueryTradeRequest()
            //    //{
            //    //    MallID = request.MallID,
            //    //    TradeNo = request.FN,
            //    //    BillType = "HD",
            //    //}, request.UID);
            //}
            string fn = request.FN;
            var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "Dyc_ConsumeBonusExtention"
            });
            if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
            {
                var extention = mallExtentionConfig.Data.ConfigValue.ToJsonObject<DycConsumeBonusExtention>();
                if (extention.IsEncrypt)
                {
                    fn = System.Web.HttpUtility.UrlDecode(request.FN).Replace("%", "");
                    fn = fn.DES64Decrypt(extention.EncryptSecret, PaddingMode.PKCS7);
                    if (fn.IsNullOrWhiteSpace())
                    {
                        return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 0, Message = "解密失败" };
                    }
                    if (fn.Contains("|") || fn.Split('|').Length > 2)
                    {
                        fn = fn.Split('|')[1];
                    }
                }
            }
            var ret0 = await Task.Factory.StartNew(() => MallCardOutSideHelper.QRCodeBonus(new MVip.Contract.Param.QrCodeBonusParam
            {
                MallID = request.MallID,
                TranslateTime = DateTime.Now,
                QueryType = MVip.Code.Enum.QueryType.CardNo,
                SerialNo = fn,
                Type = MVip.Code.Enum.QrBonusType.Scan,
                Query = mallCardRes.Data.RefID,
                QueryMode = new MVip.Contract.Param.QueryMode()
                {
                    Mobile = mallCardRes.Data.Mobile,
                    CardNo = mallCardRes.Data.RefID
                }
            })).ConfigureAwait(false);

            if (ret0.Code == 1)
            {
                return new Service.ContractModel.ResponseModel<PointResponseModel> { Data = new PointResponseModel { Bonus = ret0.Data.Bonus, CurrentBonus = ret0.Data.CurrentBonus } };
            }

            return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 0, Message = ret0.Message };
        }

        /// <summary>
        /// 大悦城扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QRCode(PointRequest request)
        {
            //检查商场
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = request.MallID
            });
            if (mallRes.Code != 1 && mallRes.Data != null)
            {
                return new Service.ContractModel.ResponseModel<string> { Code = 0, Message = "商场不存在或已冻结" };
            }

            // 直接跳转至定制积分页面
            var customQrCodes = await MallExtentionConfigService.GetMallExtentionConfigList(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = request.MallID });
            if (customQrCodes.Code == 1)
            {
                var customQrCode = customQrCodes.Data.FirstOrDefault(x => x.ConfigKey == "CUSTOM_QRCODE");
                if (customQrCode != null && customQrCode.ConfigValue.Trim() == "1")
                {
                    var custom_domain = "https://m{0}.mallcoo.cn/a/custom/" + request.MallID + "/point/index?FN=" + request.FN;
                    var customQrCodeCt = customQrCodes.Data.FirstOrDefault(x => x.ConfigKey == "CUSTOM_QRCODE_CT");
                    if (customQrCodeCt != null)
                    {
                        custom_domain += "&ct=" + customQrCodeCt.ConfigValue.Trim();
                    }
                    switch (Util.Config.EnvironmentType)
                    {
                        case "0": custom_domain = string.Format(custom_domain, "-t"); break;
                        case "1": custom_domain = string.Format(custom_domain, "-p"); break;
                        case "2": custom_domain = string.Format(custom_domain, string.Empty); break;
                    }

                    //生成URL
                    return new Service.ContractModel.ResponseModel<string> { Data = custom_domain };
                }
            }


            #region 解密数据
            var key = string.Empty;
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { ConfigKey = "QRCODE_KEY", MallID = request.MallID });
            if (config.Code == 1)
            {
                key = config.Data.ConfigValue;
            }
            else
            {
                return new Service.ContractModel.ResponseModel<string> { Code = 0, Message = config.Message };
            }

            var decData = QrEncrypt.Des64Decrypt(request.FN, key);
            var kcdecryptedStrArray = decData.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            //店铺编号
            var kcStoreCode = kcdecryptedStrArray[0];
            //金额
            var amount = double.Parse(kcdecryptedStrArray[3].Trim(new char[] { '\0' }));
            //消费日期
            var txDate = kcdecryptedStrArray[1];
            //票据流水号
            var serialNo = kcdecryptedStrArray[2];
            #endregion


            #region 生成猫酷格式二维码链接
            //获取公钥配置
            var publicKeyConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { ConfigKey = "PosPublicKey", MallID = request.MallID });
            //获取私钥配置
            var privateKeyConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { ConfigKey = "PosPrivateKey", MallID = request.MallID });
            if (publicKeyConfig.Code != 1 || privateKeyConfig.Code != 1)
            {
                return new Service.ContractModel.ResponseModel<string> { Code = 0, Message = "Pos公钥或私钥未配置" };
            }

            //公钥(由猫酷分配)
            string publicKey = publicKeyConfig.Data.ConfigValue;
            //私钥(由猫酷分配)
            string privateKey = privateKeyConfig.Data.ConfigValue;
            //商场ID
            long a = request.MallID;
            //商户ID
            long b = 0;
            //POSID(Pos盒子唯一ID)
            string c = string.Empty;
            //消费金额
            decimal d = (decimal)amount;
            //消费时间 exg:2017-06-02 13:54:10
            string e = new DateTime(int.Parse(txDate.Substring(0, 4)), int.Parse(txDate.Substring(4, 2)), int.Parse(txDate.Substring(6, 2))).ToString("yyyyMMddHHmmss");
            //流水号
            string f = serialNo;
            //商户编号
            string g = kcStoreCode;
            //参数
            string param = string.Format("?a={0}&b={1}&c={2}&d={3}&e={4}&f={5}&g={6}&h={7}", a, b, c, d, e, f, g, publicKey);
            //加密Key
            string key1 = string.Empty;
            //判断POSID是否为空，并生成加密后的Key
            if (string.IsNullOrWhiteSpace(c))
            {
                //POSID为空，对私钥进行32位大写的MD5加密
                key1 = Mc.Web.Util.EncryptHelper.MD5EncryptTo32(privateKey);
            }
            else
            {
                //POSID不为空，对私钥进行16位大写的MD5加密，对POSID进行16位大写的MD5加密
                key1 = Mc.Web.Util.EncryptHelper.MD5EncryptTo16(privateKey) + Mc.Web.Util.EncryptHelper.MD5EncryptTo16(c);
            }
            //对数据进行加密
            string sign = Mc.Web.Util.EncryptHelper.DesEncrypt(param, key1);
            //生成签名
            sign = Mc.Web.Util.EncryptHelper.MD5EncryptTo16(sign);

            var domain = "http://p.m{0}.mallcoo.cn/";
            switch (Util.Config.EnvironmentType)
            {
                case "0": domain = string.Format(domain, "-t"); break;
                case "1": domain = string.Format(domain, "-p"); break;
                case "2": domain = string.Format(domain, string.Empty); break;
            }
            //生成URL
            string url = string.Format(domain + "?a={0}&b={1}&c={2}&d={3}&e={4}&f={5}&g={6}&h={7}&s={8}", a, b, c, d, e, f, g, publicKey, sign);
            #endregion

            return new Service.ContractModel.ResponseModel<string> { Data = url };
        }

        /// <summary>
        /// 跳转标准版扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> StandardTrade(PointRequest request)
        {
            //检查商场
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = request.MallID
            });
            if (mallRes.Code != 1 || mallRes.Data == null)
            {
                return new Service.ContractModel.ResponseModel<string> { Code = 0, Message = "商场不存在或已冻结" };
            }
            if (request.CustomType != "goago")
            {
                return new Service.ContractModel.ResponseModel<string> { Code = 0, Message = "暂不支持" };
            }
            var domain = "//m{0}.mallcoo.cn/a/p";
            switch (Util.Config.EnvironmentType)
            {
                case "0": domain = string.Format(domain, "-t"); break;
                case "1": domain = string.Format(domain, "-p"); break;
                case "2": domain = string.Format(domain, string.Empty); break;
            }
            request.UID = UID;
            return await service.GAGPosTrade_Url(domain, request);
        }


        /// <summary>
        /// 积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.MVip.Contract.Model.GetBonusListModel>> GetBonusList(GetBonusListRequest request)
        {
            var result = await service.GetList(request, 1);
            return result;
        }

        /// <summary>
        /// 查询总积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>> QueryBonus(QueryTotalBonusRequest request)
        {
            request.UID = UID;
            return await service.QueryBonus(request);
        }

        /// <summary>
        /// 查询今日积分
        /// </summary>
        /// <param name="request">type:0 - 积分；1 - 停车积分</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QueryTodayBonus(CommonRequest request)
        {
            request.UID = UID;
            return await service.QueryTodayBonus(request);
        }

        /// <summary>
        /// 清零积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<MVip.Contract.Model.QueryCleanupBonusModel>> QueryCleanupBonus(CommonRequest request)
        {
            request.UID = UID;
            return await service.QueryCleanupBonus(request);
        }


        #region 新城扫码积分
        /// <summary>
        /// 新城扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<QueryTradeResponse> QueryTrade(QueryTradeRequest request)
        {
            return await service.QueryTrade(request, UID);
        }


        /// <summary>
        /// 扫码记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<TradeBonusListResponse> QueryTradeBonusList(TradeBonusListRequest request)
        {
            return await service.QueryTradeBonusList(request, UID);
        }

        /// <summary>
        /// 消费记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetConsumeListResponse> QueryConsumeList(GetConsumeListRequest request)
        {
            request.UserID = UID;
            return await service.QueryConsumeList(request);
        }
        /// <summary>
        /// 消费详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ConsumeDetailsModel> QueryConsumeDetails(ConsumeDetailsRequest request)
        {
            request.UID = UID;
            return await service.QueryConsumeDetails(request);
        }

        /// <summary>
        /// 扫码详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<TradeBonusResponse> QueryTradeBonus(TradeBonusRequest request)
        {
            return await service.QueryTradeBonus(request, UID);
        }
        #endregion

        #region 新天地扫码积分
        /// <summary>
        /// 新天地扫码积分接口
        /// 返回Code  1为成功，否则为失败；小于0显示拍照积分入口，大于1不显示，0为异常，不展示小票信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [HostWeb.Filter.QRBonusErrorLog]
        public async Task<Service.ContractModel.XTD.XTDQRCodePointResponse> XTDQRCode(Service.ContractModel.XTD.XTDQRCodePointRequest request)
        {
            request.UID = UID;
            var result = new Service.ContractModel.XTD.XTDQRCodePointResponse()
            {
                MallID = request.MallID,
                UID = UID,
                Data = new Service.ContractModel.XTD.XTDQRCodePointModel()
            };

            //验证会员信息
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID });

            if (mallCardRes.Code != (int)Mall.Code.CodeEnum.Success)
            {
                result.Code = -1;
                result.Message = mallCardRes.Message;
                return result;
            }

            string privateKey = string.Empty;
            string publicKey = string.Empty;
            string sign16, shopID64, posID, money, useTime64, useTime, seralNum, shopCode, remark = string.Empty, devShopID = string.Empty, payTypeString = string.Empty, param;
            long shopID = 0;
            if (string.IsNullOrEmpty(request.z))
            {
                //旧版解析
                sign16 = request.s;
                long.TryParse(request.b, out shopID);
                posID = request.c;
                money = request.d;
                useTime = request.e;
                seralNum = request.f;
                shopCode = request.g;
                publicKey = request.h;
                param = string.Format("?a={0}&b={1}&c={2}&d={3}&e={4}&f={5}&g={6}&h={7}", request.MallID.ToString(), request.b, request.c, request.d, request.e, request.f, request.g, request.h);

                result.QRContent = $"{param}&s={request.s}";
                result.ShopCode = shopID == 0 ? request.g : request.b;
                result.Data.Money = money;

                if (string.IsNullOrEmpty(request.a) || string.IsNullOrEmpty(request.d) || string.IsNullOrEmpty(request.e) || string.IsNullOrEmpty(request.f) || string.IsNullOrEmpty(request.h))
                {
                    result.Code = 0;
                    result.Message = "参数不正确";
                    return result;
                }
            }
            else
            {
                result.QRContent = request.z;
                //新版解析
                string[] datas = request.z.Split('|');
                if (datas.Length < 10)
                {
                    result.Code = 0;
                    result.Message = "参数数量不正确";
                    return result;
                }
                sign16 = datas[0];
                publicKey = datas[1];
                shopID64 = datas[2];
                posID = datas[3];
                money = datas[4];
                useTime64 = datas[5];
                seralNum = datas[6];
                shopCode = datas[7];
                remark = datas[8];
                devShopID = datas[9];
                //shopID=0时排除
                if (shopID64 == "0")
                {
                    shopID = 0;
                }
                else
                {
                    shopID = DesUtil.Str64ToLong10(shopID64);
                    result.ShopCode = shopID.ToString();
                }
                if (shopID == 0)
                {
                    result.ShopCode = string.IsNullOrEmpty(shopCode) ? devShopID : shopCode;
                }
                result.Data.Money = money;

                useTime = DesUtil.Str64ToLong10(useTime64).ToString();

                //支付方式可选
                switch (datas.Length)
                {
                    case 10:
                        param = string.Format("?z={0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}", publicKey, shopID, posID, money, useTime, seralNum, shopCode, remark, devShopID);
                        break;
                    case 11:
                        payTypeString = datas[10];
                        param = string.Format("?z={0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}", publicKey, shopID, posID, money, useTime, seralNum, shopCode, remark, devShopID, payTypeString);
                        break;
                    default:
                        result.Code = 0;
                        result.Message = "参数数量不正确";
                        return result;
                }


            }

            //转换参数
            double amount = Convert.ToDouble(money);
            DateTime tradeTime = DateTime.ParseExact(useTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);

            result.ConsumeTime = tradeTime;

            if (shopID <= 0 && string.IsNullOrEmpty(shopCode) && string.IsNullOrEmpty(devShopID))
            {
                result.Code = 0;
                if (string.IsNullOrEmpty(request.z))
                {
                    result.Message = "参数不正确,无商户信息,确认参数是否配置正确。b为猫酷商户ID，g为商户外部ID";
                }
                result.Message = "参数不正确,无商户信息,确认参数是否配置正确";
                return result;
            }
            //获取商场扩展配置-开放平台密钥
            var configResult = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "XTD_QRCode_Key"
            });
            if (configResult.Code == 1)
            {
                var configValue = configResult.Data.ConfigValue;
                try
                {
                    var keys = JsonConvert.DeserializeObject<Dictionary<string, string>>(configValue);

                    if (keys.ContainsKey(publicKey))
                    {
                        privateKey = keys[publicKey];
                    }
                    else
                    {
                        result.Code = 0;
                        result.Message = "未配置对应的开放平台应用";
                        return result;
                    }
                }
                catch (Exception)
                {
                    result.Code = 0;
                    result.Message = "扫码积分配置错误";
                    return result;
                }
            }
            else
            {
                result.Code = 0;
                result.Message = " 未配置扫码积分";
                return result;
            }
            //验证签名
            //加密Key
            string key = string.Empty;
            //判断POSID是否为空，并生成加密后的Key
            if (string.IsNullOrWhiteSpace(posID))
            {
                //POSID为空，对私钥进行32位大写的MD5加密
                key = DesUtil.MD5EncryptTo32(privateKey);
            }
            else
            {
                //POSID不为空，对私钥进行16位大写的MD5加密，对POSID进行16位大写的MD5加密
                key = DesUtil.MD5EncryptTo16(privateKey) + DesUtil.MD5EncryptTo16(posID);
            }

            string sign = DesUtil.Des64Encrypt(param, key.Substring(0, 8));
            string _sign16 = DesUtil.MD5EncryptTo16(sign);
            if (sign16 != _sign16)
            {
                //签名验证失败 
                result.Code = 0;
                result.Message = "签名验证失败";

                //如果流水号存在空格，则更新错误信息
                if (seralNum.Contains("+") || seralNum.Contains(" "))
                {
                    result.Message = "签名验证失败，流水号存在空格或“+”";
                }
                return result;
            }

            //判断有效期
            var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
            {
                MallID = request.MallID
            });
            if (consumeConfig.Code == 1)
            {
                //判断是否在有效期内
                var day = consumeConfig.Data.ConsumeDay;
                if (tradeTime.AddDays(day) < DateTime.Now)
                {
                    result.Code = 0;
                    result.Message = "已过期";
                    return result;
                }
            }

            //调用用户中心扫码积分
            var consumeRequest = new Consume.Service.ContractModel.ConsumeRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                Amount = amount,
                Desc = remark,
                TradeSerialNo = seralNum,
                TradeTime = tradeTime,


                //扫码积分固定值
                BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                Channel = 4,
                IsComplate = true,
            };

            if (shopID == 0 && !string.IsNullOrEmpty(shopCode))
            {
                shopID = await ShopService.GetShopID(request.MallID, 0, null, shopCode, publicKey);
                if (shopID == 0)
                {
                    result.Code = 0;
                    result.Message = "找不到商户外部ID配置";
                    return result;
                }
            }
            else
            {
                consumeRequest.ShopCode = shopCode;
            }

            if (!string.IsNullOrEmpty(posID))
            {
                consumeRequest.DeviceID = posID;
            }
            Mc.ClientUser.Enum.PayType payType;
            if (!System.Enum.TryParse(payTypeString, out payType))
            {
                payType = ClientUser.Enum.PayType.Other;
                consumeRequest.PayType = payType;
            }

            var shopResult = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
            {
                MallID = request.MallID,
                ShopID = shopID,
                ShopCode = shopCode
            });
            if (shopResult.Code != 1)
            {
                result.Code = 0;
                result.Message = $"{shopResult.Message},ShopID:{shopID},ShopCode:{shopCode}";
                return result;
            }

            if (shopID > 0)
            {
                //转换线下Crm的ShopCode
                consumeRequest.ShopID = shopID;
            }

            result.Data.ShopName = shopResult.Data.ShopName;
            result.Data.Money = money;
            result.Data.Time = tradeTime.ToString("yyyy-MM-dd HH:mm:ss");

            //消费金额为0时，不调用消费积分接口，消费积分接口对于0金额会返回参数错误
            if (consumeRequest.Amount <= 0)
            {
                //金额为0
                result.Code = 1;
                result.Message = "消费金额为0";
                result.Data.Point = "0";
                return result;
            }


            var consumeResult = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(consumeRequest);
            if (consumeResult.Code == 1)
            {
                if (consumeResult.Data != null)
                {
                    result.Data.Point = consumeResult.Data.Bonus.ToString("F0");
                }
                else
                {
                    //未知错误
                    result.Code = -1;
                    result.Extension = consumeResult.Extension;
                    result.Message = consumeResult.Message;
                }
            }
            else
            {
                //参数异常
                switch (consumeResult.Code)
                {
                    case 3:
                        result.Code = consumeResult.Code;
                        break;
                    case 8:
                        result.Code = consumeResult.Code;
                        break;
                    case 2003:
                        //积分超过上限
                        result.Code = 2003;
                        result.Message = "今日自助积分已达上限可凭个人真实消费小票及支付凭证前往客服台检验和积分";
                        break;
                    default:
                        //积分失败
                        result.Code = -1;
                        break;
                }


                result.Extension = consumeResult.Extension;
            }
            result.Message = consumeResult.Message;
            //对于重复提交数据的额外处理
            if ((!string.IsNullOrEmpty(result.Message)))
            {
                switch (result.Message)
                {
                    case "重复提交数据":
                        result.Code = 3;
                        break;
                    case "订单已经被其他用户使用":
                        result.Code = 8;
                        break;
                }
            }
            return result;
        }
        #endregion

        #region 印力扫码积分
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> YLQRPointRequest(Mc.Custom.ClientApp.Service.ContractModel.YL.YLQRPointRequest request)
        {
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (user.Code == 1)
            {
                var req = new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "ScanPoint",
                    Args = new List<string>()
                    {
                        request.Token,
                        user.Data.RefID,
                        request.From
                    }
                };
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(req)).ConfigureAwait(false);
                if (result.Code == 1)
                {
                    return new Service.ContractModel.ResponseModel<string>()
                    {
                        Data = result.Data
                    };
                }
                else
                {
                    return new Service.ContractModel.ResponseModel<string>()
                    {
                        Code = result.Code,
                        Message = result.Message
                    };
                }
            }
            else
            {
                return new Service.ContractModel.ResponseModel<string>()
                {
                    Code = 0,
                    Message = user.Message
                };
            }
        }
        #endregion
        [HttpPost]
        [CheckUserToken]
        public async Task<TradeRecordResponse> TradeRecord(QueryTradeRequest request)
        {
            return await service.TradeRecord(request, UID);
        }

        #region 定制积分--接口查询走用户中心
        /// <summary>
        /// 积分列表
        /// </summary>
        /// <param name=""></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<BonusHistoryCModel>>> queryBonusHistory(QueryBonusHistoryRequest request)
        {
            request.UserID = UID;
            var result = await service.queryBonusHistory(request);
            return result;
        }

        /// <summary>
        /// 清零积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<CusQueryCleanupBonusModel>> queryCleanupBonusNew(CommonRequest request)
        {
            request.UID = UID;
            return await service.queryCleanupBonusNew(request);
        }
        /// <summary>
        /// 查询总积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>> queryBonusNew(CommonRequest request)
        {
            request.UID = UID;
            return await service.queryBonusNew(request);
        }
        #endregion

        #region 定制扫码积分 - 特征码版 - 查询小票信息

        /// <summary>
        /// 查询小票信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<QueryTradeResponse> GetTradeInfo(QueryTradeRequest request)
        {
            return await service.GetTradeInfo(request, UID);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<object> QTGetPosTradeInfo(QueryTradeRequest request)
        {
            QTTaikooliService taikooliService = new QTTaikooliService();
            return await taikooliService.GetPosTradeInfo(request, UID);
        }
        #endregion
    }
}
