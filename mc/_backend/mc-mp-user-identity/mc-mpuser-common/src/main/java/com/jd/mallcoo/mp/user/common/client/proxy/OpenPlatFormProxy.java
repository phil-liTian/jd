package com.jd.mallcoo.mp.user.common.client.proxy;

import com.jd.mallcoo.mp.user.common.utils.Md5Util;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpEntity;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestTemplate;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

@Component
public class OpenPlatFormProxy {
    @Autowired
    private RestTemplate restTemplate;

    private final String APP_ID = "AppID";

    private final String TIMESTAMP = "TimeStamp";

    private final String PUBLIC_KEY = "PublicKey";

    private final String SIGN = "Sign";

    private DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyyMMddHHMMss");

    public String post(String url, String requestJson, String appId, String publicKey, String privateKey) {
        String timeStamp = LocalDateTime.now().format(formatter);
        String signStr = "{publicKey:" + publicKey + ",timeStamp:" + timeStamp + ",data:" + requestJson + ",privateKey:" + privateKey + "}";
        signStr = Md5Util.md5EncryptTo16(signStr);
        HttpHeaders headers = new HttpHeaders();
        MediaType type = MediaType.parseMediaType("application/json; charset=UTF-8");
        headers.setContentType(type);
        headers.add(APP_ID, appId);
        headers.add(TIMESTAMP, timeStamp);
        headers.add(PUBLIC_KEY, publicKey);
        headers.add(SIGN, signStr);
        HttpEntity<String> entity = new HttpEntity<>(requestJson, headers);
        String responseJson = restTemplate.postForObject(url, entity, String.class);
        return responseJson;
    }
}
