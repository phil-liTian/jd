using Mc.ClientUser.API.Business.Model.SlideCaptcha;
using Mc.ClientUser.API.Business.Proxy;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Cache;
using Mc.Common.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;
using APIModel = Mc.ClientUser.API.ContractModel;
using MallServiceModel = Mc.Mall.Service.ContractModel;

namespace Mc.ClientUser.API.Business
{
    /// <summary>
    /// 图形验证码
    /// </summary>
    public class GraphicVcodeBusiness
    {
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        // 静态缓存实例（线程安全）
        private static readonly MemoryCache _cacheOfIsRegVerifiCodePlat = new MemoryCache(new MemoryCacheOptions()
        {
            SizeLimit = 1000, // 最大缓存项数1000
            ExpirationScanFrequency = TimeSpan.FromMinutes(1) // 清理频率
        });

        /// <summary>
        /// 内部接口 Client端 验证图形验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIModel.ResponseModel> CheckClient(long mallID, string keyword, MobileType scene, string vcode, int type)
        {
            APIModel.ResponseModel result = new APIModel.ResponseModel();

            //是否需要图形验证码
            MallServiceModel.GetMallConfigRequest reqMallConfig = new MallServiceModel.GetMallConfigRequest()
            {
                MallID = mallID
            };

            var isRegVerifiCode = false;
            //读取cache
            var cache = await Mc.Common.Cache.CommonCache.Instance.GetAsync(mallID, Common.Cache.CommonCache.CommonCacheEnum.IsRegVerifiCode);
            if (cache != null)
            {
                isRegVerifiCode = bool.Parse(cache);
            }
            else
            {
                var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
                if (resMallConfig.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resMallConfig.Code;
                    result.Message = resMallConfig.Message;
                    return result;
                }
                isRegVerifiCode = resMallConfig.Data.IsRegVerifiCode;
                //存入cache
                await Mc.Common.Cache.CommonCache.Instance.SetAsync(mallID, Common.Cache.CommonCache.CommonCacheEnum.IsRegVerifiCode, isRegVerifiCode.ToString());
            }

            if (isRegVerifiCode)
            {
                //判断 参数是否有值
                if (mallID <= 0 || string.IsNullOrWhiteSpace(keyword) || string.IsNullOrWhiteSpace(vcode))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }

                //验证图形验证码
                CheckVCodeRequest reqCVCode = new CheckVCodeRequest()
                {
                    MallID = mallID,
                    Keyword = keyword,
                    Scene = scene,
                    Type = type,
                    VCode = vcode
                };
                ResponseModel resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(reqCVCode);
                if (resVC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resVC.Code; //CodeEnum.GraphicVcodeIsError.GetValue();
                    result.Message = resVC.Message; //CodeEnum.GraphicVcodeIsError.GetDesc();
                    return result;
                }
            }
            return result;
        }
        /// <summary>
        /// 内部接口 Client端 验证图形验证码（支持滑块验证） -- 用于获取短信验证等常规业务场景
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIModel.ResponseModel> CheckClient_Slide(long mallID, string keyword, MobileType scene, string vcode, int type
            ,APIModel.VerifySlideTokenCRequest verifySlideTokenCRequest = null)
        {
            APIModel.ResponseModel result = new APIModel.ResponseModel();
            
            #region 获取【图形验证码】开关配置

            var isRegVerifiCode = false;

            //读取cache
            var cache = await Mc.Common.Cache.CommonCache.Instance.GetAsync(mallID, Common.Cache.CommonCache.CommonCacheEnum.IsRegVerifiCode);
            if (cache != null)
            {
                isRegVerifiCode = bool.Parse(cache);
            }
            else
            {
                //是否需要图形验证码
                MallServiceModel.GetMallConfigRequest reqMallConfig = new MallServiceModel.GetMallConfigRequest()
                {
                    MallID = mallID
                };
                var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
                if(resMallConfig.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resMallConfig.Code;
                    result.Message = resMallConfig.Message;
                    return result;
                }
                isRegVerifiCode = resMallConfig.Data.IsRegVerifiCode;
                //存入cache
                await Mc.Common.Cache.CommonCache.Instance.SetAsync(mallID, Common.Cache.CommonCache.CommonCacheEnum.IsRegVerifiCode,isRegVerifiCode.ToString());
            }

            #endregion

            if (isRegVerifiCode)
            {
                int vcodeType = 1;
                try
                {
                    var slideRequest = new GetCaptchaVersionRequest
                    {
                        Scene = "check"
                    };
                    GetCaptchaVersionResponse versionRes = await SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(slideRequest);
                    //如果slidecaptcha.service异常，则直接放行
                    if (versionRes.Code != 1)
                    {
                        return result;
                    }
                    vcodeType = versionRes.Data;
                }
                catch (Exception ex) { 
                    System.Console.WriteLine(ex.ToString());
                    return result;
                }

                if (vcodeType == 1)
                {
                    //判断 参数是否有值
                    if (mallID <= 0 || string.IsNullOrWhiteSpace(keyword) || string.IsNullOrWhiteSpace(vcode))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = "验证码参数异常";
                        return result;
                    }

                    //验证图形验证码
                    CheckVCodeRequest reqCVCode = new CheckVCodeRequest()
                    {
                        MallID = mallID,
                        Keyword = keyword,
                        Scene = scene,
                        Type = type,
                        VCode = vcode
                    };
                    ResponseModel resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(reqCVCode);
                    if (resVC.Code != CodeEnum.Success.GetValue())
                    {
                        result.Code = resVC.Code; //CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = resVC.Message; //CodeEnum.GraphicVcodeIsError.GetDesc();
                        return result;
                    }
                }
                else if (vcodeType == 2)
                {
                    //判断 参数是否有值
                    if (verifySlideTokenCRequest==null)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = "验证码参数异常";
                        return result;
                    }

                    // 此处调用京东滑块验证码的验证逻辑
                    var slideRequest = new VerifySlideTokenRequest
                    {
                        VerifyToken = verifySlideTokenCRequest.VerifyToken,
                        SessionId = verifySlideTokenCRequest.SessionId,
                        AppId = verifySlideTokenCRequest.AppId,
                        SceneId = verifySlideTokenCRequest.SceneId,
                        Ip = verifySlideTokenCRequest.IP,
                        UserAgent = verifySlideTokenCRequest.UserAgent,
                        ClientType = verifySlideTokenCRequest.ClientType,
                        ClientVersion = verifySlideTokenCRequest.ClientVersion
                    };

                    VerifySlideTokenResponse res = await SlideCaptchaClient.GetInstance.VerifySlideTokenAsync(slideRequest);
                    if (res.Code != 1 || res.Data==null || res.Data.Code!="0000")
                    {
                        result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();
                        return result;
                    }
                }
                else
                {
                   //不识别的code，直接放行
                    return result;
                }
            }

            return result;
        }

        /// <summary>
        /// 内部接口 Client端 验证图形验证码（支持滑块验证）  -- 用于微信会员卡场景
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIModel.ResponseModel> CheckClientPlat(long mallID, string keyword, MobileType scene, string vcode, int type
            , APIModel.VerifySlideTokenCRequest verifySlideTokenCRequest = null)
        {
            APIModel.ResponseModel result = new APIModel.ResponseModel();

            #region 获取【平台授权图形验证码】开关配置
            //是否需要平台授权图形验证码
            var cacheKey = $"IsRegVerifiCodePlat_{mallID}";
            var isRegVerifiCodePlat = false;

            // 尝试获取缓存
            if (_cacheOfIsRegVerifiCodePlat.TryGetValue(cacheKey, out bool cachedValue))
            {
                isRegVerifiCodePlat = cachedValue;
            }
            else
            {
                var resMallConfig = await mallConfigRepo.GetAsync(x => x.MallID == mallID);
                isRegVerifiCodePlat = resMallConfig == null ? false : resMallConfig.IsRegVerifiCodePlat;
                
                // 创建缓存项（设置5分钟过期）
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                    .SetPriority(CacheItemPriority.Normal)
                    .SetSize(1) // 设置缓存项大小为1
                    .RegisterPostEvictionCallback((key, value, reason, state) =>
                    {
                        // 缓存移除时的回调（可选）
                        Console.WriteLine($"缓存已移除: {key}, 原因: {reason}");
                    });

                _cacheOfIsRegVerifiCodePlat.Set(cacheKey, isRegVerifiCodePlat, cacheEntryOptions);
            }

            #endregion

            try
            {
                int vcodeType = 1;

                if (isRegVerifiCodePlat)
                {
                    try
                    {
                        var slideRequest = new GetCaptchaVersionRequest
                        {
                            Scene = "check"
                        };
                        GetCaptchaVersionResponse versionRes = await SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(slideRequest);
                        //如果slidecaptcha.service异常，则直接放行
                        if (versionRes.Code != 1)
                        {
                            return result;
                        }
                        vcodeType = versionRes.Data;
                    }
                    catch (Exception ex)
                    {
                        System.Console.WriteLine(ex.ToString());
                        return result;
                    }

                    if (vcodeType == 1)
                    {
                        //判断 参数是否有值
                        if (mallID <= 0 || string.IsNullOrWhiteSpace(keyword) || string.IsNullOrWhiteSpace(vcode))
                        {
                            result.Code = CodeEnum.ParamsError.GetValue();
                            result.Message = "验证码参数异常";
                            return result;
                        }

                        //验证图形验证码
                        CheckVCodeRequest reqCVCode = new CheckVCodeRequest()
                        {
                            MallID = mallID,
                            Keyword = keyword,
                            Scene = scene,
                            Type = type,
                            VCode = vcode
                        };
                        ResponseModel resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(reqCVCode);
                        if (resVC.Code != CodeEnum.Success.GetValue())
                        {
                            result.Code = resVC.Code; //CodeEnum.GraphicVcodeIsError.GetValue();
                            result.Message = resVC.Message; //CodeEnum.GraphicVcodeIsError.GetDesc();
                            return result;
                        }
                    }
                    else if (vcodeType == 2)
                    {
                        //判断 参数是否有值
                        if (verifySlideTokenCRequest == null)
                        {
                            result.Code = CodeEnum.ParamsError.GetValue();
                            result.Message ="验证码参数异常";
                            return result;
                        }

                        // 此处调用京东滑块验证码的验证逻辑
                        var slideRequest = new VerifySlideTokenRequest
                        {
                            VerifyToken = verifySlideTokenCRequest.VerifyToken,
                            SessionId = verifySlideTokenCRequest.SessionId,
                            AppId = verifySlideTokenCRequest.AppId,
                            SceneId = verifySlideTokenCRequest.SceneId,
                            Ip = verifySlideTokenCRequest.IP,
                            UserAgent = verifySlideTokenCRequest.UserAgent,
                            ClientType = verifySlideTokenCRequest.ClientType,
                            ClientVersion = verifySlideTokenCRequest.ClientVersion
                        };

                        VerifySlideTokenResponse res = await SlideCaptchaClient.GetInstance.VerifySlideTokenAsync(slideRequest);
                        if (res.Code != 1 || res.Data == null || res.Data.Code != "0000")
                        {
                            result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                            result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();
                            return result;
                        }
                    }
                    else
                    {
                        //不识别的code，直接放行
                        return result;
                    }
                }
            }
            catch(Exception ex)
            {
                System.Console.WriteLine(ex.Message);
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            return result;
        }

        /// <summary>
        /// 内部接口 Client端 验证图形验证码（支持滑块验证）  -- 用于风控中心复核场景
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIModel.ResponseModel> CheckClientRiskCenter(long mallID, string keyword, MobileType scene, string vcode, int type
            , APIModel.VerifySlideTokenCRequest verifySlideTokenCRequest = null,int vcodeType=0)
        {
            APIModel.ResponseModel result = new APIModel.ResponseModel();

           
            try
            {
                //验证码类型 1|旧版图形验证码 2|京东滑块验证码, 0 表示标准模式，需要获取当前验证码版本
                if (vcodeType == 0)
                {
                    try
                    {
                        var slideRequest = new GetCaptchaVersionRequest
                        {
                            Scene = "check"
                        };
                        GetCaptchaVersionResponse versionRes = await SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(slideRequest);
                        //如果slidecaptcha.service异常，则直接放行
                        if (versionRes.Code != 1)
                        {
                            return result;
                        }
                        vcodeType = versionRes.Data;
                    }
                    catch (Exception ex)
                    {
                        System.Console.WriteLine(ex.ToString());
                        return result;
                    }
                }

                if (vcodeType == 1)
                {
                    //判断 参数是否有值
                    if (mallID <= 0 || string.IsNullOrWhiteSpace(keyword) || string.IsNullOrWhiteSpace(vcode))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = "验证码参数异常";
                        return result;
                    }

                    //验证图形验证码
                    CheckVCodeRequest reqCVCode = new CheckVCodeRequest()
                    {
                        MallID = mallID,
                        Keyword = keyword,
                        Scene = scene,
                        Type = type,
                        VCode = vcode
                    };
                    ResponseModel resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(reqCVCode);
                    if (resVC.Code != CodeEnum.Success.GetValue())
                    {
                        result.Code = resVC.Code; //CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = resVC.Message; //CodeEnum.GraphicVcodeIsError.GetDesc();
                        return result;
                    }
                }
                else if (vcodeType == 2)
                {
                    //判断 参数是否有值
                    if (verifySlideTokenCRequest == null)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = "验证码参数异常";
                        return result;
                    }

                    // 此处调用京东滑块验证码的验证逻辑
                    var slideRequest = new VerifySlideTokenRequest
                    {
                        VerifyToken = verifySlideTokenCRequest.VerifyToken,
                        SessionId = verifySlideTokenCRequest.SessionId,
                        AppId = verifySlideTokenCRequest.AppId,
                        SceneId = verifySlideTokenCRequest.SceneId,
                        Ip = verifySlideTokenCRequest.IP,
                        UserAgent = verifySlideTokenCRequest.UserAgent,
                        ClientType = verifySlideTokenCRequest.ClientType,
                        ClientVersion = verifySlideTokenCRequest.ClientVersion
                    };

                    VerifySlideTokenResponse res = await SlideCaptchaClient.GetInstance.VerifySlideTokenAsync(slideRequest);
                    if (res.Code != 1 || res.Data == null || res.Data.Code != "0000")
                    {
                        result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();
                        return result;
                    }
                }
                else
                {
                    //不识别的code，直接放行
                    return result;
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.Message);
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            return result;
        }

        /// <summary>
        /// 内部接口 Service端 验证图形验证码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="scene"></param>
        /// <param name="type"></param>
        /// <param name="vcode"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CheckService(long mallID, string keyword, MobileType scene, int type, string vcode)
        {
            ResponseModel result = new ResponseModel();
            //是否需要图形验证码
            MallServiceModel.GetMallConfigRequest reqMallConfig = new MallServiceModel.GetMallConfigRequest()
            {
                MallID = mallID
            };
            var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
            if (resMallConfig.Code == CodeEnum.Success.GetValue())
            {
                if (resMallConfig.Data.IsRegVerifiCode)
                {
                    //验证图形验证码
                    Common.Service.ContractModel.CheckVCodeRequest reqSVCode = new Common.Service.ContractModel.CheckVCodeRequest()
                    {
                        MallID = mallID,
                        Keyword = keyword,
                        Scene = scene,
                        Type = type,
                        VCode = vcode
                    };
                    var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeSSAsync(reqSVCode);
                    if (resVC.Code != CodeEnum.Success.GetValue())
                    {
                        result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();
                        return result;
                    }
                }
            }
            return result;
        }
    }
}
