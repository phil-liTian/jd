package com.jd.mallcoo.open.contract.proxy.intercept;

import com.github.lianjiatech.retrofit.spring.boot.interceptor.BasePathMatchInterceptor;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import okhttp3.Request;
import okhttp3.Response;
import org.springframework.util.StringUtils;

import java.io.IOException;

/**
 * 拦截器，将签名等参数传入
 */
public class OpenApiInterceptor extends BasePathMatchInterceptor {

    private static final String AppID = "AppID";
    private static final String TimeStamp = "TimeStamp";
    private static final String PublicKey = "PublicKey";
    private static final String Sign = "Sign";

    @Override
    protected Response doIntercept(Chain chain) throws IOException {

        Request request = chain.request();
        var appId=(String) MyThreadLocalHelper.get(AppID);
        var timestamp=(String) MyThreadLocalHelper.get(TimeStamp);
        var publicKey=(String) MyThreadLocalHelper.get(PublicKey);
        var sign=(String) MyThreadLocalHelper.get(Sign);

        Request.Builder requestBuilder = request.newBuilder();
        if (StringUtils.hasText(appId)){
            requestBuilder.addHeader(AppID,appId);
        }
        if (StringUtils.hasText(timestamp)){
            requestBuilder.addHeader(TimeStamp,timestamp);
        }
        if (StringUtils.hasText(publicKey)){
            requestBuilder.addHeader(PublicKey,publicKey);
        }
        if (StringUtils.hasText(sign)){
            requestBuilder.addHeader(Sign,sign);
        }
        Request newRequest = requestBuilder.build();
        Response response = chain.proceed(newRequest);
        return response;
    }

}
