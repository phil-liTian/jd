package com.jd.mallcoo.sms.center.host.service;

import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import okhttp3.*;
import org.apache.commons.lang3.StringUtils;
import org.junit.Test;

import java.io.IOException;
import java.io.UnsupportedEncodingException;
import java.security.NoSuchAlgorithmException;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-02-04
 */
public class ClientTest {
    public String data ;
    public String userAgent ;
    public String contentType ;
    public List<String> headers ;

    public String encoding ;

    public String url;

    public List<String> parameter;

    public SMSInterfaceType smsInterfaceType;
    @Test
    public void PostTest() throws NoSuchAlgorithmException, UnsupportedEncodingException {
        OkHttpClient client = new OkHttpClient();

        Request.Builder builder = new Request.Builder();

        //region 处理请求头
        for (var header : this.headers) {
            if (!StringUtils.isEmpty(header)) {
                if (header.contains(":")) {
                    var hds = header.split(":");
                    builder.addHeader(hds[0], UrlHelper.urlDecode(hds[1]));
                } else {
                    throw new AllowException(0, "header错误");
                }
            }
        }
        MediaType mediaType =MediaType.get(contentType);
        // 设置请求头
        if (!StringUtils.isEmpty(contentType))
        {
            builder.addHeader("Content-Type", contentType);
        }
        //设置userAgent
        if(!StringUtils.isEmpty(userAgent))
        {
            builder.addHeader("User-Agent", userAgent);
        }
        //region 处理请求体
        if(!StringUtils.isEmpty(encoding)){
            builder.post(RequestBody.create(mediaType,this.data));
        }else{
            builder.post(RequestBody.create(mediaType,this.data.getBytes(encoding)));
        }
        //endregion
        //endregion
        // 设置请求头
        Request postRequest = builder.build();

        try {
            Response postResponse = client.newCall(postRequest).execute();
            System.out.println("POST Response: " + postResponse.body().string());
        } catch (IOException e) {
            e.printStackTrace();
        }
    }
}


