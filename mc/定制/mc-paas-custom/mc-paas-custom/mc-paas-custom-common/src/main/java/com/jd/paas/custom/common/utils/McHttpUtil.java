package com.jd.paas.custom.common.utils;

import com.alibaba.fastjson.JSONObject;
import com.jd.paas.custom.common.exception.BizException;
import lombok.extern.slf4j.Slf4j;
import okhttp3.*;

import java.util.Map;

/**
 * @Author penghaiqing3
 * @Date 2025/3/5 18:32
 * @Desc TODO
 */
@Slf4j
public class McHttpUtil<T> {
    public String post(String requestUrl, String request) {
        try {
            OkHttpClient okHttpClient = OkHttpClientSingleton.getInstance();

            okhttp3.RequestBody requestBody = RequestBody.create(MediaType.parse("application/json;charset=utf-8"), request);
            Request requestOkHttp = new Request.Builder()
                    .addHeader("content-type", "application/json")
                    .url(requestUrl)
                    .post(requestBody).build();
            Response execute = okHttpClient.newCall(requestOkHttp).execute();
            return execute.body().string();
        } catch (Exception ex) {
            log.error("接口调用异常", ex);
        }
        return "";
    }


    public T post(String requestUrl, String request,Class clazz) {
        try {
            OkHttpClient okHttpClient = OkHttpClientSingleton.getInstance();

            okhttp3.RequestBody requestBody = RequestBody.create(MediaType.parse("application/json;charset=utf-8"), request);
            Request requestOkHttp = new Request.Builder()
                    .addHeader("content-type", "application/json")
                    .url(requestUrl)
                    .post(requestBody).build();
            Response execute = okHttpClient.newCall(requestOkHttp).execute();
            return (T)JSONObject.parseObject(execute.body().string(),clazz);
        } catch (Exception ex) {
            log.error("接口调用异常", ex);
        }
        throw new BizException("调用接口异常");
    }

    public T post(String requestUrl, String request, Map<String, String> headers,Class clazz) {
        try {
            OkHttpClient okHttpClient = OkHttpClientSingleton.getInstance();

            okhttp3.RequestBody requestBody = RequestBody.create(MediaType.parse("application/json;charset=utf-8"), request);
            Request.Builder builder = new Request.Builder()
                    .addHeader("content-type", "application/json;charset=utf-8")
                    .url(requestUrl)
                    .post(requestBody);
            if(headers!=null)
            {
                headers.forEach((k,v)->{
                    builder.addHeader(k,v);
                });
            }
            Request requestOkHttp = builder.build();
            Response execute = okHttpClient.newCall(requestOkHttp).execute();
            return (T)JSONObject.parseObject(execute.body().string(),clazz);
        } catch (Exception ex) {
            log.error("接口调用异常", ex);
        }
        throw new BizException("调用接口异常");
    }
}
