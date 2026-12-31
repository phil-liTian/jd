package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.ljsg.LJSGExpressCardConfigModel;
import com.jd.mallcoo.custom.contract.response.htkj.HTKJTokenRes;
import com.jd.mallcoo.custom.contract.response.ljsg.LJSGQueryMemberVerifyRes;
import com.jd.mallcoo.custom.contract.response.tgl.vic.VicTableListRes;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.response.ApiResult;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.UpdateMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.UserLoginCModel;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.apache.kafka.common.protocol.types.Field;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;
import java.util.concurrent.CompletableFuture;

@Service
public class HangTianKeJiService extends ServiceBase {

    private static final String TOKEN_CACHE_KEY_PREFIX = "HangTianKeJi_CheckPhone_";

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private TrdHttpClient trdHttpClient;
    @Autowired
    private RedisUtils redisUtils;

    /**
     * 获取Token（优先从Redis缓存获取，缓存不存在或过期则调用CheckToken接口获取）
     */
    private String getTokenWithCache(Long mallID) {
        String cacheKey = TOKEN_CACHE_KEY_PREFIX + mallID;
        
        // 先从Redis获取Token
        Object cachedToken = redisUtils.get(cacheKey);
        if (cachedToken != null && StringUtils.isNotBlank(cachedToken.toString())) {
            return cachedToken.toString();
        }
        
        // Redis获取失败，调用CheckToken接口获取Token
        return refreshToken(mallID, cacheKey);
    }

    /**
     * 调用CheckToken接口刷新Token并缓存到Redis
     */
    private String refreshToken(Long mallID, String cacheKey) {

        String appId = "8XDkkSI6MH";
        String secretId = "WZkfJvMA5joaFW1CoT5AqHAv9a9kGO16";
        var HangTianKeJi_CheckPhone_ = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest("HangTianKeJi_CheckPhone", mallID));
        if (HangTianKeJi_CheckPhone_.getCode() == 1 && StringUtils.isNotEmpty(HangTianKeJi_CheckPhone_.getData().getConfigValue())) {
            var checkConfig = HangTianKeJi_CheckPhone_.getData().getConfigValue().split("|");
            if(checkConfig.length == 2){
                appId = checkConfig[0];
                secretId = checkConfig[1];
            }
        }
        String finalAppId = appId;
        String finalSecretId = secretId;
        var tokenRes = trdHttpClient.Any(new AnyHttpRequest() {{
            setMallID(mallID);
            setMethod("CheckToken");
            setRequestObjs(Arrays.asList(finalAppId, finalSecretId));
        }});
        
        if (tokenRes.getCode() != 1 || tokenRes.getData() == null) {
            throw new BizException(0, tokenRes.getMessage());
        }
        
        AnyInvokeBaseModel tokenResModel = tokenRes.getFormatData(AnyInvokeBaseModel.class);
        if (!tokenResModel.getSuccess()) {
            throw new BizException(tokenResModel.getExceptionMessage());
        }
        
        HTKJTokenRes tokenResponse = JsonUtil.string2Obj(tokenResModel.getResponse(), HTKJTokenRes.class);
        if (tokenResponse == null || tokenResponse.getCode() != 0) {
            throw new BizException(tokenResponse != null && tokenResponse.getInfo() != null 
                ? tokenResponse.getInfo() : "获取Token失败");
        }
        
        if (tokenResponse.getData() == null) {
            throw new BizException("获取Token数据为空");
        }
        
        HTKJTokenRes.HTKJTokenResult tokenResult = tokenResponse.getData();
        String token = tokenResult.getToken();
        Integer expHours = tokenResult.getExpHours();
        
        if (StringUtils.isBlank(token)) {
            throw new BizException("Token为空");
        }
        
        // 缓存Token到Redis，有效期设置为expHours小时（转为秒）
        if (expHours != null && expHours > 0) {
            long expireSeconds = expHours * 3600L;
            redisUtils.set(cacheKey, token, expireSeconds);
        } else {
            // 默认缓存1小时
            redisUtils.set(cacheKey, token, 3600L);
        }
        
        return token;
    }

    /**
     * 验证手机号
     */
    public Boolean checkPhone(BaseUserIdRequest request) {
        // 查询业主会员信息
        request.setUserId(LoginUtil.getUserId());
        var userCard = getMallcard(request, true);
        
        // 获取Token（优先从Redis缓存获取）
        String token = getTokenWithCache(request.getMallID());
        
        // 调用CheckMobile接口验证手机号
        var checkMobileRes = trdHttpClient.Any(new AnyHttpRequest() {{
            setMallID(request.getMallID());
            setMethod("CheckMobile");
            setRequestObjs(Arrays.asList(token, userCard.getMobile()));
        }});
        
        if (checkMobileRes.getCode() != 1 || checkMobileRes.getData() == null) {
            throw new BizException(0, checkMobileRes.getMessage());
        }
        
        AnyInvokeBaseModel checkMobileModel = checkMobileRes.getFormatData(AnyInvokeBaseModel.class);
        if (!checkMobileModel.getSuccess()) {
            throw new BizException(checkMobileModel.getExceptionMessage());
        }
        
        // 解析CheckMobile响应
        Map<String, Object> mobileResult = JsonUtil.string2Obj(checkMobileModel.getResponse(), Map.class);
        if (mobileResult == null) {
            throw new BizException("手机号认证响应解析失败");
        }
        
        Integer code = mobileResult.get("code") != null ? ((Number) mobileResult.get("code")).intValue() : null;
        if (code == null || code != 0) {
            String info = mobileResult.get("info") != null ? mobileResult.get("info").toString() : "手机号认证失败";
            throw new BizException(info);
        }
        
        return true;
    }
}
