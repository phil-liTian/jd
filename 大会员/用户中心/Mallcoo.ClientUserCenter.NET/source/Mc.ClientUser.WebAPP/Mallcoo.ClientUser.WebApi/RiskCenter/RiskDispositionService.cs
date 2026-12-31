using Mallcoo.ClientUser.WebApi.TDIdentify;
using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.ClientUser.API.HostCore;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Filters;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using System.Threading.Tasks;
using RiskResponseModel = Mc.ClientUser.API.ContractModel.ResponseModel<Mc.ClientUser.API.ContractModel.RiskCenter.Model.RiskCheckDto>;

namespace Mallcoo.ClientUser.WebApi.RiskCenter;

public class RiskDispositionService
{
    public const int CODE_VERIFY_SIMPLE = 353;
    public const int CODE_VERIFY_COMPLEX = 354;
    public const int CODE_NO_AUTO_LOGIN = 355;
    public const int CODE_BLOCK = -1;

    private const int ACTION_PASS = 1;
    private const int ACTION_VERIFY_SIMPLE = 2;
    private const int ACTION_VERIFY_COMPLEX = 3;
    private const int ACTION_BLOCK = 4;
    private const int ACTION_NO_AUTO_LOGIN = 5;

    private static readonly string DATE_FMT = "yyyy-MM-dd HH:mm:ss";

    private static GraphicVcodeBusiness gvBusiness;

    private static IHttpContextAccessor _httpContextAccessor;

    public static void AddHttpContextAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
        gvBusiness = new GraphicVcodeBusiness();
    }


    public string GenerateBusinessId()
        => "IDENTITY_" + Guid.NewGuid().ToString("N");

    public async Task<RiskResponseModel> CheckRiskV2(RiskCheckParam param, RiskVerifyDto riskVerifyDto, int verifyType,string openId="", int vcodeType = 0, bool fouceVerifyAsPass = false,string blackBox="", SNSType sNSType = SNSType.WeiXin)
    {
        var result = new RiskResponseModel { Code = 1 };
        var riskCheckDto = new RiskCheckDto();
        var context =await GetRiskContext(param.MallId, param.Phone);
        if (context != null)
        {
            var verifyMode = context.GetVerifyMode(param.BusinessScene);
            if (verifyMode != null && verifyMode > 0)
            {
                if (riskVerifyDto == null)
                {
                    throw new RiskCenterException(verifyMode.Value, "核验复核参数异常", openId);
                }

                if (verifyType == 2)
                    return result;

                bool verifyPassed = false;
                try
                {
                    if (verifyMode == CODE_VERIFY_SIMPLE || verifyMode == CODE_VERIFY_COMPLEX)
                    {
                        verifyPassed = await CheckSlideCode(param.MallId, riskVerifyDto, vcodeType);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("验证码核验异常. mobile=" + param.Phone + "," + ex.Message);
                    verifyPassed = false;
                }

                //核验失败，返回报错
                if (!verifyPassed)
                {
                    int scene = MapBusinessEventToScene(param.BusinessScene);
                    var configDto =await GetDisposeConfig(param.MallId, scene);
                    decimal? lossAmount = configDto?.LossAmount ?? 0m;
                    // 核验失败：通知风控中心的核验结果为未通过
                    SendDisposition(context.businessId, param.Phone, param.BusinessScene, "VERIFY", verifyMode == CODE_VERIFY_SIMPLE ? "行为验证（简单图形）" : "行为验证（复杂图形）", lossAmount, "FAIL");
                    throw new RiskCenterException(verifyMode.Value, "核验验证失败，请重试", openId);
                }
                // 核验通过：通知风控中心的核验结果为通过
                riskCheckDto.VerifyType = 2;
                SendDisposition(context.businessId, param.Phone, param.BusinessScene, "VERIFY", verifyMode == CODE_VERIFY_SIMPLE ? "行为验证（简单图形）" : "行为验证（复杂图形）", 0m, "PASS");

                // 核验通过，标记redis中为通过，needVerify为无需核验
                await SaveContext(param.MallId, context.businessId, param.Phone, true, false, param.BusinessScene, 0, context.riskLevel);
            }
            else
            {
                var riskParam = new RiskCheckParam
                {
                    MallId = param.MallId,
                    UserId = param.UserId,
                    Phone = param.Phone,
                    BusinessScene = param.BusinessScene
                };
                var checkRiskBaseRes= await CheckRiskBase(riskParam, context.businessId, context.riskLevel, fouceVerifyAsPass, blackBox, sNSType);
                if(checkRiskBaseRes==null || checkRiskBaseRes.Code != CodeEnum.Success.GetValue())
                {
                    throw new RiskCenterException(checkRiskBaseRes.Code, checkRiskBaseRes.Message, checkRiskBaseRes.Data, openId);
                }
                return checkRiskBaseRes;
            }

            result.Data = riskCheckDto;
            return result;
        }
        else
        {
            var riskParam = new RiskCheckParam
            {
                MallId = param.MallId,
                UserId = param.UserId,
                Phone = param.Phone,
                BusinessScene = param.BusinessScene
            };
            var checkRiskBaseRes = await CheckRiskBase(riskParam, string.Empty, 0, fouceVerifyAsPass, blackBox, sNSType);
            if (checkRiskBaseRes == null || checkRiskBaseRes.Code != CodeEnum.Success.GetValue())
            {
                throw new RiskCenterException(checkRiskBaseRes.Code, checkRiskBaseRes.Message, checkRiskBaseRes.Data, openId);
            }
            return checkRiskBaseRes;
        }
    }

    /// <summary>
    /// 执行风控检查(基础检查)
    /// </summary>
    /// <param name="param"></param>
    /// <param name="businessId"></param>
    /// <param name="riskLevel"></param>
    /// <returns></returns>
    private async Task<RiskResponseModel> CheckRiskBase(RiskCheckParam param, string businessId, int riskLevel,bool fouceVerifyAsPass=false, string blackBox = "", SNSType sNSType= SNSType.WeiXin)
    {
        var resultVO = new RiskResponseModel { Code = 1, Data = new RiskCheckDto() };

        if (string.IsNullOrEmpty(businessId))
            businessId = GenerateBusinessId();

        try
        {
            // 1. 查询处置配置
            int scene = MapBusinessEventToScene(param.BusinessScene);
            var configDto =await GetDisposeConfig(param.MallId, scene);
            if (configDto == null || !configDto.IsEnable)
            {
                // 配置未启用，降级放行
                return resultVO;
            }

            // 检查启用时间范围
            if (!IsInTimeRange(configDto.EnableStartTime, configDto.EnableEndTime))
                return resultVO;

            if (riskLevel <= 0)
            {
                //同盾必填参数
                blackBox =string.IsNullOrEmpty(blackBox)?GetHeader("TD-Requested-BlackBox"): blackBox;
                if (string.IsNullOrWhiteSpace(blackBox))
                    //如果没有同盾参数，不允许放行
                    return new RiskResponseModel { Code = -1, Message = "行为异常，请刷新后重试" };

                // 2. 调用风控中心
                var riskRequest = BuildRiskQueryRequest(param, businessId, blackBox);
                RiskQueryResponse riskResponse;
                try
                {
                    riskResponse =await RiskCenterClient.GetInstance.QueryAsync(riskRequest);
                }
                catch(Exception ex)
                {
                    Console.WriteLine("调用风控中心异常，降级放行. mobile="+param.Phone+","+ex.Message);
                    return resultVO;
                }

                if (riskResponse == null || riskResponse.Data==null || riskResponse.BizCode!=1)
                    return resultVO;

                riskLevel = riskResponse.Data.riskLevel.HasValue ? riskResponse.Data.riskLevel.Value : 1;
            }

            // 3. 匹配处置策略
            int action = MatchAction(configDto, riskLevel);
            decimal? lossAmount = configDto.LossAmount;

            //4. 特殊处理：行为验证强制指向通过(支付宝Login_Risk当快捷登录和静默登录时)
            if (fouceVerifyAsPass && (action== ACTION_VERIFY_SIMPLE || action == ACTION_VERIFY_COMPLEX))
            {
                action = ACTION_PASS;
            }

            switch (action)
            {
                case ACTION_PASS:
                    await SaveContext(param.MallId, businessId, param.Phone, true, false, param.BusinessScene, 0, riskLevel);
                    SendDisposition(businessId, param.Phone, param.BusinessScene, "ALLOWED", scene == 3 ? "允许注册" : "允许登录", null, null);
                    return resultVO;

                case ACTION_VERIFY_SIMPLE:
                    await SaveContext(param.MallId, businessId, param.Phone, false, true, param.BusinessScene, CODE_VERIFY_SIMPLE, riskLevel);
                    SendDisposition(businessId, param.Phone, param.BusinessScene, "VERIFY", "行为验证（简单图形）", null, null);
                    return BuildVerifyResult(CODE_VERIFY_SIMPLE, "需要进行安全验证");

                case ACTION_VERIFY_COMPLEX:
                    await SaveContext(param.MallId, businessId, param.Phone, false, true, param.BusinessScene, CODE_VERIFY_COMPLEX, riskLevel);
                    SendDisposition(businessId, param.Phone, param.BusinessScene, "VERIFY", "行为验证（复杂图形）", null, null);
                    return BuildVerifyResult(CODE_VERIFY_COMPLEX, "需要进行安全验证");

                case ACTION_BLOCK:
                    await SaveContext(param.MallId, businessId, param.Phone, false, false, param.BusinessScene, 0, riskLevel);
                    SendDisposition(businessId, param.Phone, param.BusinessScene, "BLOCKED", scene == 3 ? "拦截注册" : "拦截登录", lossAmount, null);
                    if (!string.IsNullOrEmpty(param.UserId) && long.TryParse(param.UserId, out var puserId) && sNSType==SNSType.AliPay)
                    {
                        try
                        {
                            //如果支付宝开卡场景下，处置方式是拦截，需要同步删除支付宝会员卡，否则会导致支付宝的其它方式也无法开卡
                            await Mc.ClientUser.Service.Client.APIClient.GetInstance.UnBindUserSNSInfoAsync(new UnBindUserSNSInfoRequest
                            {
                                MallID = param.MallId,
                                UserID = puserId,
                                SNSType = sNSType
                            });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }
                    }
                    return BuildBlockResult(CODE_BLOCK, "检测到您当前的环境不安全，暂时无法登录");

                case ACTION_NO_AUTO_LOGIN:
                    await SaveContext(param.MallId, businessId, param.Phone, false, false, param.BusinessScene, 0, riskLevel);
                    SendDisposition(businessId, param.Phone, param.BusinessScene, "BLOCKED", "不允许自动登录，跳转登录页", lossAmount, null);
                    if (!string.IsNullOrEmpty(param.UserId) && long.TryParse(param.UserId, out var userId))
                    {
                        try
                        {
                            //如果处置方式是跳转登录页，需要先解除用户openid绑定关系
                            await Mc.ClientUser.Service.Client.APIClient.GetInstance.UnBindUserSNSInfoAsync(new UnBindUserSNSInfoRequest
                            {
                                MallID = param.MallId,
                                UserID = userId,
                                SNSType = sNSType
                            });
                        }
                        catch(Exception ex) {
                            Console.WriteLine(ex.ToString());
                        }
                    }
                    return BuildBlockResult(CODE_NO_AUTO_LOGIN, "不允许自动登录，跳转登录页");

                default:
                    return resultVO;
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine("风控检查异常，降级放行. mobile="+param.Phone+","+ex.Message);
            await SaveContext(param.MallId, businessId, param.Phone, true, false, param.BusinessScene, 0, riskLevel);
            return resultVO;
        }
    }


    /// <summary>
    /// 校验特殊场景openid的拦截情况 - 仅支持支付宝会员卡场景
    /// </summary>
    /// <param name="mallId"></param>
    /// <param name="openId"></param>
    /// <returns></returns>
    public static async Task CheckByOpenId(long mallId, string openId)
    {
        var blackUserRes = await RiskCenterCache.Instance.GetByOpenIDAsync(mallId, openId);
        if (!string.IsNullOrWhiteSpace(blackUserRes))
        {
            try
            {
                throw JsonConvert.DeserializeObject<RiskCenterException>(blackUserRes);
            }
            catch (Exception ex)
            {
                if (ex is RiskCenterException)
                {
                    throw;
                }
                Loger.GetInstance.LogInfo("黑名单拦截失败(-1)：" + ex);
                //未知的异常，不能影响到用户中心的注册登录功能，所以需要放开
            }
        }
    }

    /// <summary>
    /// 通知风控中心处置结果（通过场景，在最终登录/注册成功后调用）
    /// </summary>
    /// <param name="mallId"></param>
    /// <param name="mobile"></param>
    /// <returns></returns>
    public async Task NotifyAllowed(long mallId, string mobile)
    {
        if (string.IsNullOrWhiteSpace(mobile))
            return;
        try
        {
            var context =await GetRiskContext(mallId, mobile);
            if (context != null)
            {
                //这里不重复通知
                //SendDisposition(context.businessId, "ALLOWED", "正常放行", 0m, null);

                //主动释放redis
                await RemoveContext(mallId, mobile);
            }
        }
        catch (Exception ex){
            Console.WriteLine(ex.ToString());
        }
    }

    public async Task<RiskContext> GetRiskContext(long mallId, string mobile)
    {
        try
        {
            return await RiskCenterCache.Instance.GetAsync(mallId, mobile);
        }
        catch
        {
            return null;
        }
    }

    private async Task SaveContextObj(RiskContext context)
    {
        try
        {
            await RiskCenterCache.Instance.SetAsync(context.mallId, context.mobile, context);
        }
        catch(Exception ex) {
            Console.WriteLine("Redis保存RiskContext异常. mobile="+ context.mobile +","+ ex);
        }
    }

    private async Task RemoveContext(long mallId, string mobile)
    {
        if (string.IsNullOrWhiteSpace(mobile))
            return;
        try
        {
           await RiskCenterCache.Instance.RemoveAsync(mallId, mobile);
        }
        catch { }
    }

    private async Task SaveContext(long mallId, string businessId, string mobile,
        bool riskPassed, bool needVerify, string businessScene, int verifyMode, int riskLevel)
    {
        var context = new RiskContext
        {
            mallId = mallId,
            businessId = businessId,
            mobile = mobile,
            riskPassed = riskPassed,
            needVerify = needVerify,
            riskLevel = riskLevel
        };
        context.PutVerifyMode(businessScene, verifyMode);
        await SaveContextObj(context);
    }

    private RiskQueryRequest BuildRiskQueryRequest(RiskCheckParam param, string businessId, string blackBox)
    {
        return new RiskQueryRequest
        {
            projectId = param.MallId,
            userId = param.UserId ?? string.Empty,
            phone = param.Phone,
            businessId = businessId,
            businessType = "MEMBER",
            businessScene = param.BusinessScene,
            securityLevel = "LOW",
            blackBox = blackBox,
            eventTime = DateTime.Now.ToString(DATE_FMT)
        };
    }

    private async Task<DisposeConfigItem> GetDisposeConfig(long mallId, int scene)
    {
        try
        {
            var resp =await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserRiskCenterDisposeConfigAsync(new GetUserRiskCenterDisposeConfigRequest
                {
                    MallID = mallId,
                    Scene = scene
                });

            if (resp != null && resp.Code == 1 && resp.Data != null)
            {
                return resp.Data;
            }
        }
        catch(Exception ex){
            Console.WriteLine(ex.ToString());
        }
        return null;
    }

    /// <summary>
    /// 图形验证码校验
    /// </summary>
    /// <param name="mallId"></param>
    /// <param name="riskVerifyDto"></param>
    /// <returns></returns>
    private async Task<bool> CheckSlideCode(long mallId, RiskVerifyDto riskVerifyDto, int vcodeType = 0)
    {
        if (riskVerifyDto.VerifySlideTokenCRequest != null)
        {
            //尝试获取IP
            riskVerifyDto.VerifySlideTokenCRequest.IP = GetIPUtil.GetUserIPByDefault(riskVerifyDto.VerifySlideTokenCRequest.IP);
        }
        MobileType scene = MobileType.Register;
        if (riskVerifyDto.Scene != null)
        {
            scene = (MobileType)riskVerifyDto.Scene;
        }

        var resVC = await gvBusiness.CheckClientRiskCenter(
            mallId,
            riskVerifyDto.Keyword,
            scene,
            riskVerifyDto.GraphicVCode,
            riskVerifyDto.GraphicType,
            riskVerifyDto.VerifySlideTokenCRequest,
            vcodeType
        );

        if (resVC.Code != CodeEnum.Success.GetValue())
        {
            return false;
        }

        return true;
    }

    private int MatchAction(DisposeConfigItem config, int riskLevel)
    {
        if (config.DispositionRules == null || config.DispositionRules.Count == 0)
            return ACTION_PASS;
        var rule = config.DispositionRules.FirstOrDefault(r => r.RiskLevel == riskLevel);
        return rule != null ? rule.Action : ACTION_PASS;
    }

    private int MapBusinessEventToScene(string businessEvent)
    {
        return businessEvent switch
        {
            "LOGIN_SMS_CODE" => 1,
            "LOGIN_ONE_CLICK" => 2,
            "REGISTER" => 3,
            "LOGIN_SILENT" => 4,
            _ => 0
        };
    }

    private bool IsInTimeRange(DateTime? startTime, DateTime? endTime)
    {
        try
        {
            var now = DateTime.Now;
            if (startTime.HasValue && now < startTime.Value)
                return false;
            if (endTime.HasValue && now > endTime.Value)
                return false;
            return true;
        }
        catch
        {
            return true;
        }
    }

    private RiskResponseModel BuildVerifyResult(int code, string msg)
    {
        return new RiskResponseModel
        {
            Code = code,
            Message = msg,
            Data = new RiskCheckDto { RiskVerifyMode = code }
        };
    }

    private RiskResponseModel BuildBlockResult(int code, string msg)
    {
        return new RiskResponseModel
        {
            Code = code,
            Message = msg,
            Data = new RiskCheckDto()
        };
    }

    public void SendDisposition(string businessId,string phone, string businessEvent, string category, string method,
        decimal? lossAmount, string verificationResult)
    {
        try
        {
            var riskDispositionMQPayload = new RiskDispositionMQPayload
            {
                businessId = businessId,
                dispositionCategory = category,
                dispositionMethod = method,
                dispositionTime = DateTime.Now.ToString(DATE_FMT),
                phone=phone,
                businessScene = businessEvent
            };

            //如果触发核验，则事件发生时间不支持变更，以第一次请求为准
            if (string.IsNullOrEmpty(verificationResult))
            {
                riskDispositionMQPayload.event_time = DateTime.Now.ToString(DATE_FMT);
            }

            if (lossAmount != null)
            {
                riskDispositionMQPayload.lossAmount = lossAmount;
            }

            if (!string.IsNullOrEmpty(verificationResult))
            {
                riskDispositionMQPayload.verificationResult = verificationResult;
            }

            RiskCenterMQPublisher.Publish(riskDispositionMQPayload);
        }
        catch { }
    }

    private string GetHeader(string headerName)
    {
        return _httpContextAccessor?.HttpContext?.Request?.Headers[headerName];
    }
}
