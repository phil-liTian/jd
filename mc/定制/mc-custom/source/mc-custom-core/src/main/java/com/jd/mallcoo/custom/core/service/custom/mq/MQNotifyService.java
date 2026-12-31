package com.jd.mallcoo.custom.core.service.custom.mq;

import cn.hutool.core.date.DatePattern;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.RSAUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQMallCardLogOffRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.response.ApiResult;
import com.jd.mallcoo.custom.core.client.user.dto.UserCModel;
import com.jd.mallcoo.custom.core.client.user.dto.UserSNSInfoModel;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.security.PrivateKey;
import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;

/**
 * @Author penghaiqing3
 * @Date 2025/12/23 11:50
 * @Desc MQ订阅
 */

@Service
public class MQNotifyService extends ServiceBase {

    @Autowired
    private TrdHttpClient trdHttpClient;

    private static String RSAPrivateKey="MIICeAIBADANBgkqhkiG9w0BAQEFAASCAmIwggJeAgEAAoGBAJ5+RiCvTNY9/PSSk5ohT/6RpP7IGqm3ujjpShYfsCfl42HfA+MqqFYYh0TSRyjWTP635nl25TMZ7ahheX7lIaO8vhgYheZDCg6FQk9d+GjPHKtusaHPrysmBESdiLgY4QpDqUaxsdOkBXsi9s1wUxBdfklfMWQ8n2aSBvSKFYZ5AgMBAAECgYB2uHnJU+aHeOl5Pi6IPrnQI8LnAndOeAxrQvy288edK0uW7VnZGQP9ceQpfiXFhjkoeBKRG6l2DM8D2PgMQJBgClEdB9NfxwHGppbL+CJvEakB4T/+wTjug60gCHQCo1E7Yah3g0r3JY1vRAop6t1oaxAtliBiAY0JIKUGSoSTLQJBANsyFsmMYOFQQRMtKJ7vMabui/oJigpFR7eMG1VQTTG66hSqdB9oTX8aNI24qXu43/s50my5rHFebI0zbUECSLsCQQC5GvOYCDE9Jscw8TE+dn7wMZEpxc00GXjmesUqTts+Z1qkYacTdJc9qQcccdscFkzFUyQTu6k0CjZhw4TznERbAkEAyDR40cARINqfhXdiub/5luIdIdSiq3zZ41DqCkNdLoXtldCWXbVzyxrRU3yN+L5Eff8zLjFsyuOWvGVzbcQ7TwJBAI9eWJ3AeqKqjk1SApomnVrciVqZYb6gnAunu15xhU5oLsRy/j0LaLjRWjil1teCTiPnqWG/T+aGomhGT4t/1VECQQCryc5KBAlGDSTV3qHV5eeApmOJhYyko/ke7yDiwleWE990HusP2ntSXWCcXnP1OqgG3En93XsysEyY9Lsoh1h7";
    private static String RSAPublicKey="MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCefkYgr0zWPfz0kpOaIU/+kaT+yBqpt7o46UoWH7An5eNh3wPjKqhWGIdE0kco1kz+t+Z5duUzGe2oYXl+5SGjvL4YGIXmQwoOhUJPXfhozxyrbrGhz68rJgREnYi4GOEKQ6lGsbHTpAV7IvbNcFMQXX5JXzFkPJ9mkgb0ihWGeQIDAQAB";

    /**
     * 【13239】-东升-【对接会员开绑卡及注销事件接口】
     *
     * @param request
     * @return
     */
    public BizResult<String> DSOpenOrBindingCard(MQOpenOrBindingMallCardModel request) {
        if(request.getMallID() != 13239 && request.getMallID() != 10296)
            return BizResultUtil.fail("该商场不支持");
        // 查询用户信息
        UserCModel currUser = getCurrUser(new BaseUserIdRequest(request.getUID(),request.getMallID()), false);
        if(currUser == null)
            return BizResultUtil.fail("用户不存在");
        String timestamp = System.currentTimeMillis()+"";
        Map<String, String> params = new HashMap<>();
        params.put("userName",StringUtils.isEmpty(currUser.getUserName())?currUser.getNickName():currUser.getUserName());
        params.put("cardNo",request.getCardNo());
        params.put("phone",request.getMobile());
        params.put("gender",currUser.getGender_New()+"");
        params.put("openTime", LocalDateTimeUtil.formatNormal(request.getTime_CreateTime()));
        params.put("birthday",LocalDateTimeUtil.format(currUser.getBirthday(), DatePattern.NORM_DATE_PATTERN));
        // 查询用户信息
        UserSNSInfoModel userSNSInfo = getUserSNSInfo(new BaseUserIdRequest(request.getUID(),request.getMallID()),3,false);
        if(userSNSInfo != null) {
            params.put("openId",userSNSInfo.OpenID);
            params.put("miniOpenId",userSNSInfo.WxMiniOpenID);
        }

        // 清理 value 为 null 的键
        params.entrySet().removeIf(e -> e.getValue() == null);

        String params_json = JsonUtil.obj2String(params);
        Map<String,Object> preSignMap = new HashMap<>();
        preSignMap.put("phone",request.getMobile());
        preSignMap.put("timestamp",timestamp);
        preSignMap.put("data",params);
        String sortedPreSign = RSAUtil.buildSigningString(preSignMap);
        String sign = RSAUtil.generateSignature(sortedPreSign, RSAUtil.getPrivateKey(RSAPrivateKey));
        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("DSOpenOrBindingCard");
            setMallID(request.getMallID());
            setRequestObjs(Arrays.asList(request.getMobile(),timestamp,params_json,sign));
        }});
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        if (result.getCode() == 1 && mbRes!=null && mbRes.getSuccess() == true) {
            return BizResultUtil.success();
        } else {
            if (StringUtils.isEmpty(result.getMessage()) && mbRes != null) {
                result.setMessage(mbRes.getExceptionMessage());
            }
            return BizResultUtil.fail(result.getMessage());
        }
    }

    /**
     * 【13239】-东升-【对接会员开绑卡及注销事件接口】
     *
     * @param request
     * @return
     */
    public BizResult DSMallCardLogOff(MQMallCardLogOffRequest request) {
        if(request.getMallId() != 13239 && request.getMallId() != 10296)
            return BizResultUtil.fail("该商场不支持");
        String timestamp = System.currentTimeMillis()+"";
        Map<String,Object> preSignMap = new HashMap<>();
        preSignMap.put("phone",request.getMobile());
        preSignMap.put("timestamp",timestamp);
        String sortedPreSign = RSAUtil.buildSigningString(preSignMap);
        String sign = RSAUtil.generateSignature(sortedPreSign, RSAUtil.getPrivateKey(RSAPrivateKey));

        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("DSMallCardLogOff");
            setMallID(request.getMallId());
            setRequestObjs(Arrays.asList(request.getMobile(),timestamp, sign));
        }});
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        if (result.getCode() == 1 && mbRes!=null && mbRes.getSuccess() == true) {
            return BizResultUtil.success();
        } else {
            if (StringUtils.isEmpty(result.getMessage()) && mbRes != null) {
                result.setMessage(mbRes.getExceptionMessage());
            }
            return BizResultUtil.fail(result.getMessage());
        }
    }
}
