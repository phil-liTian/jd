package com.jd.mallcoo.mp.user.common.client.proxy;

import com.alibaba.fastjson.JSON;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;

@Component
public class OpenPlatFormApi {

    @Autowired
    private OpenPlatFormProxy openPlatFormProxy;

    @Value("${openApiUrl}")
    private String API_URL ;

    private final String APP_ID = "58b8d43b697ef687e041fa6e";

    private final String PUBLIC_KEY = "57e9be62110cae88";

    private final String PRIVATE_KEY = "bcb5c09c22633688";

    private final String SMS_ROUTE = "/SMS/v1/Send/Msg";


    private static final Logger logger = LoggerFactory.getLogger(OpenPlatFormApi.class);

    public OpenSmsResponse sendSms(OpenSmsRequest openSmsRequest,String appId,String publicKey,String privateKey) {
        try {
            String requestJson = JSON.toJSONString(openSmsRequest);
            String responseJson = post(SMS_ROUTE, requestJson, appId, publicKey, privateKey);
            OpenSmsResponse response = JSON.parseObject(responseJson, OpenSmsResponse.class);
            return response;
        } catch (Exception ex) {
            logger.error(ex.toString());
            return null;
        }
    }

    private String post(String route, String requestJson,String appId,String publicKey,String privateKey) {
        return openPlatFormProxy.post(API_URL + route, requestJson, appId, publicKey, privateKey);
    }
}
