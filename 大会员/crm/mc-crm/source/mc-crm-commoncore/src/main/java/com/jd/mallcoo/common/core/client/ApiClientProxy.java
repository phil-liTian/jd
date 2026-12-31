package com.jd.mallcoo.common.core.client;

import com.jd.mallcoo.crm.common.utils.EncryptUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpEntity;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestTemplate;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

@Component
public class ApiClientProxy {

    @Autowired
    private RestTemplate restTemplate;

    private DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyyMMddHHmmss");

    public String post(String url, String requestJson, String appId, String publicKey, String privateKey) {
        String timeStamp = LocalDateTime.now().format(formatter);
        String signStr = "{publicKey:" + publicKey + ",timeStamp:" + timeStamp + ",data:" + requestJson + ",privateKey:" + privateKey + "}";
        signStr = EncryptUtil.md5EncryptTo16(signStr);
        HttpHeaders headers = new HttpHeaders();
        MediaType type = MediaType.parseMediaType("application/json; charset=UTF-8");
        headers.setContentType(type);
        headers.add("AppID", appId);
        headers.add("TimeStamp", timeStamp);
        headers.add("PublicKey", publicKey);
        headers.add("Sign", signStr.toUpperCase());
        HttpEntity<String> entity = new HttpEntity<>(requestJson, headers);
        return restTemplate.postForObject(url, entity, String.class);
    }

    public String post(String url, String requestJson) {
        HttpHeaders headers = new HttpHeaders();
        MediaType type = MediaType.parseMediaType("application/json; charset=UTF-8");
        headers.setContentType(type);
        HttpEntity<String> entity = new HttpEntity<>(requestJson, headers);
        return restTemplate.postForObject(url, entity, String.class);
    }
}
