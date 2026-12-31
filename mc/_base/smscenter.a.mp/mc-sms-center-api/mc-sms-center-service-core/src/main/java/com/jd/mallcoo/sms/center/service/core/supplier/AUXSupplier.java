package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.GuidUtil;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import com.jd.mallcoo.sms.center.service.core.client.redis.RedisClient;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;

/**
 * @author liuxiaoqing45
 * @date 2023-11-16
 */
@Component("auxSupplier")
public class AUXSupplier extends DefaultSupplier {

    @Autowired
    private RedisClient redisClient;

    private final String AUS_SMS_TOKEN="AUS_SMSSED_Token:";
    /**
     * 初始化参数
     */
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        try {
            http.setParameter(getSendRequestParameter(smsSetting,mobile,content));
        }catch (Exception ex){
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }

    /**
     * 获取入参
     * @return
     */
    private List<String> getSendRequestParameter(SmsSetting smsSetting, String mobile, String content) throws Exception {
        var uuid = GuidUtil.NewGuid();

        var token = getAusSendToken(smsSetting);
        return new ArrayList<>(Arrays.asList( smsSetting.getUserId(),
                uuid,
                uuid,
                token,
                UrlHelper.urlEncode(content),
                UrlHelper.urlEncode(DateTimeUtil.format(LocalDateTime.now(),"yyyy-MM-dd HH:mm:ss")),
                mobile,
                UrlHelper.urlEncode(smsSetting.getSign())));

    }

    private String getAusSendToken(SmsSetting smsSetting) throws Exception {
        //String token =  redisClient.get(AUS_SMS_TOKEN + smsSetting.getMallId()).toString();
        String token ="";
        if (token != null && !token.isEmpty()) {
            return token;
        }
        HttpHelper tokenHttp = new HttpHelper();
        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentType())) {
            tokenHttp.contentType=smsSetting.getSmsNonstandard().getContentType();
        }
        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHttpEncoding())) {
            tokenHttp.encoding=smsSetting.getSmsNonstandard().getHttpEncoding();
        }
        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getUserAgent())) {
            if (smsSetting.getSmsNonstandard().getUserAgent().equals("空")) {
                tokenHttp.userAgent=null;
            } else {
                tokenHttp.userAgent=smsSetting.getSmsNonstandard().getUserAgent();
            }
        }
        Map<String, String> paramData = new HashMap<>();
        paramData.put("sysCode", smsSetting.getUserId());
        paramData.put("sysSecret", smsSetting.getPassword());
        paramData.put("tId", UUID.randomUUID().toString().replaceAll("-", ""));
        paramData.put("stime", LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        String paramJson = JsonUtil.obj2String(paramData);
        tokenHttp.data=paramJson;
        String url = smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream()
                .filter(s -> s.getName().equals("AUX_TokenUrl"))
                .findFirst()
                .orElse(new SmsNonstandardArg())
                .getValue();
        String result = tokenHttp.postRequest(url);
        if (!JsonUtil.getJsonNodeToString(result, "suc").toLowerCase().equals("true")) {
            throw new Exception(JsonUtil.getJsonNodeToString(result, "msg"));
        }
        token = JsonUtil.getJsonNodeToString(result, "data.token");
        //long exp = (long) (timeStampToDateTimeS(JsonUtil.getJsonNodeToString(result, "data.exp")).minusMinutes(10).minusSeconds(LocalDateTime.now().getSecond()).minusNanos(LocalDateTime.now().getNano()).until(LocalDateTime.now(), ChronoUnit.MINUTES));
        //redisClient.set(AUS_SMS_TOKEN + smsSetting.getMallId(), token, exp, TimeUnit.MINUTES);
        return token;
    }
    public LocalDateTime timeStampToDateTimeS(String time) {
        if (time == null || time.trim().isEmpty()) {
            return LocalDateTime.MIN;
        }
        LocalDateTime dtStart = LocalDateTime.of(1970, 1, 1, 0, 0, 0);
        long lTime = Long.parseLong(time + "000");
        LocalDateTime dtResult = dtStart.plusSeconds(lTime);
        return dtResult;
    }

}
