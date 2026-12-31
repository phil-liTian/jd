using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.Mall;
using Mc.Custom.ClientApp.Repository.OpenPlatform_Ext;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.MallCardHelper;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class PointController : BaseApiController
    {
        private ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();
        static PointService service => new PointService();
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
                    return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 0, Message = "会员卡号为空" };
            }
            else if (mallCardRes.Code == 403)
            {
                return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 403, Message = "您未开通会员卡" };
            }

            // 购阿购定制
            if (request.CustomType == "goago")
            {
                // 查询消费信息
                return await service.GAGPosBonus(request, mallCardRes.Data);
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
            var ret0 = await Task.Factory.StartNew(() => MallCardOutSideHelper.QRCodeBonus(new MVip.Contract.Param.QrCodeBonusParam
            {
                MallID = request.MallID,
                TranslateTime = DateTime.Now,
                QueryType = MVip.Code.Enum.QueryType.CardNo,
                SerialNo = request.FN,
                Type = MVip.Code.Enum.QrBonusType.Scan,
                Query = mallCardRes.Data.RefID,
            })).ConfigureAwait(false);

            if (ret0.Code == 1)
                return new Service.ContractModel.ResponseModel<PointResponseModel> { Data = new PointResponseModel { Bonus = ret0.Data.Bonus, CurrentBonus = ret0.Data.CurrentBonus } };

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
            var customQrCode = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { ConfigKey = "CUSTOM_QRCODE", MallID = request.MallID });
            if (customQrCode.Code == 1 && customQrCode.Data.ConfigValue.Trim() == "1")
            {
                var custom_domain = "https://m{0}.mallcoo.cn/a/custom/" + request.MallID + "/point/index?FN=" + request.FN;
                switch (Util.Config.EnvironmentType)
                {
                    case "0": custom_domain = string.Format(custom_domain, "-t"); break;
                    case "1": custom_domain = string.Format(custom_domain, "-p"); break;
                    case "2": custom_domain = string.Format(custom_domain, string.Empty); break;
                }
                //生成URL
                return new Service.ContractModel.ResponseModel<string> { Data = custom_domain };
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
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest {
                MallID = request.MallID
            });
            if (mallRes.Code != 1|| mallRes.Data==null)
            {
                return new Service.ContractModel.ResponseModel<string> { Code = 0, Message = "商场不存在或已冻结" };
            }
            if(request.CustomType!= "goago")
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
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.XTD.XTDQRCodePointResponse> XTDQRCode(Service.ContractModel.XTD.XTDQRCodePointRequest request)
        {
            request.UID = UID;
            var result = new Service.ContractModel.XTD.XTDQRCodePointResponse();

            string privateKey = string.Empty;
            string publicKey = string.Empty;
            string sign16, shopID64, posID, money, useTime64, useTime, seralNum, shopCode, remark = string.Empty, devShopID = string.Empty, payTypeString = string.Empty, param;
            long shopID = 0;
            if (string.IsNullOrEmpty(request.z))
            {
                //旧版解析
                sign16 = request.s;
                shopID = Convert.ToInt64(request.b);
                posID = request.c;
                money = request.d;
                useTime = request.e;
                seralNum = request.f;
                shopCode = request.g;
                publicKey = request.h;
                param = string.Format("?a={0}&b={1}&c={2}&d={3}&e={4}&f={5}&g={6}&h={7}", request.MallID.ToString(), request.b, request.c, request.d, request.e, request.f, request.g, request.h);
                if (string.IsNullOrEmpty(request.a) || string.IsNullOrEmpty(request.d) || string.IsNullOrEmpty(request.e) || string.IsNullOrEmpty(request.f) || string.IsNullOrEmpty(request.h))
                {
                    result.Code = (int)Mc.Mall.Code.CodeEnum.ParamsError;
                    result.Message = "参数不正确";
                    return result;
                }
            }
            else
            {
                //新版解析
                string[] datas = request.z.Split('|');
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
                }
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
                        result.Code = (int)Mc.Mall.Code.CodeEnum.ParamsError;
                        result.Message = "参数不正确";
                        return result;
                }


            }
            if (shopID <= 0 && string.IsNullOrEmpty(shopCode) && string.IsNullOrEmpty(devShopID))
            {
                result.Code = (int)Mc.Mall.Code.CodeEnum.ParamsError;
                result.Message = "参数不正确";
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
                        result.Code = -1;
                        result.Message = "商场未配置此项扫码积分";
                        return result;
                    }
                }
                catch (Exception)
                {
                    result.Code = -1;
                    result.Message = "商场扫码积分配置错误";
                    return result;
                }
            }
            else
            {
                result.Code = -1;
                result.Message = "商场未配置扫码积分";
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
                return result;
            }

            //转换参数
            double amount = Convert.ToDouble(money);
            DateTime tradeTime = DateTime.ParseExact(useTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);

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
                    result.Code = -2;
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
                shopID = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, shopCode);
                if (shopID == 0)
                {
                    result.Code = 4;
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

            result.Data = new Service.ContractModel.XTD.XTDQRCodePointModel();

            var shopResult = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
            {
                MallID = request.MallID,
                ShopID = shopID,
                ShopCode = shopCode
            });
            if (shopResult.Code != 1)
            {
                result.Code = 0;
                result.Message = shopResult.Message;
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

            var consumeResult = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(consumeRequest);
            if (consumeResult.Code == 1)
            {
                if (consumeResult.Data != null)
                {
                    result.Data.Point = consumeResult.Data.Bonus.ToString("F0");
                }
                else
                {
                    result.Code = 2;
                    result.Extension = consumeResult.Extension;
                    result.Message = consumeResult.Message;
                }
            }
            else
            {
                //参数异常
                switch (result.Code)
                {
                    case 2:
                        if (consumeRequest.Amount <= 0)
                        {
                            result.Message = "金额须大于0";
                        }
                        break;
                }
                result.Extension = consumeResult.Extension;
                result.Code = consumeResult.Code;
            }
            result.Message = consumeResult.Message;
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
    }
}
