package com.jd.mallcoo.custom.core.service;

import com.jd.mallcoo.custom.core.client.wechar.WeCharClient;
import com.jd.mallcoo.custom.core.client.wechar.dto.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

@Service
public class WeCharService extends ServiceBase {

    @Autowired
    private RedisUtils redisTemplate;

    @Autowired
    private WeCharClient weCharClient;


    public WecharCodeJsResponse getWeCharCode(wecharCodeJs request) {
        return weCharClient.wecharCodeJs(request.getAppid(),request.getSecret(),request.getJs_code(),request.getGrant_type());
    }

    public PhoneResponse getuserphonenumber(String appid, String secret, PhoneRequest request) {
        var token=getToken(new GetTokenRequest(appid, secret));

        return weCharClient.getuserphonenumber(token,request);
    }

    public String getToken(GetTokenRequest request) {
        var key=String.format("wechar:access_token:%s",request.getAppid()) ;
        if(redisTemplate.exists(key)){
            return redisTemplate.get(key).toString();
        }else {
            var token = weCharClient.getToken(request.getGrant_type(),request.getAppid(),request.getSecret());
            redisTemplate.set(key, token.getAccess_token(), token.getExpires_in());
            return token.getAccess_token();
        }

    }

}
