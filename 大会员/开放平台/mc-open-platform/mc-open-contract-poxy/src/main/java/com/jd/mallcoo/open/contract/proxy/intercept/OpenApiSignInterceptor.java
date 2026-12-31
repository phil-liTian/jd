package com.jd.mallcoo.open.contract.proxy.intercept;

import com.github.lianjiatech.retrofit.spring.boot.interceptor.BasePathMatchInterceptor;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import okhttp3.Request;
import okhttp3.Response;

import java.io.IOException;

/**
 * 拦截器，将签名等参数传入
 *
 * @author zhangzhiheng19
 */
public class OpenApiSignInterceptor extends BasePathMatchInterceptor {

    private static final String AppID = "AppID";
    private static final String TimeStamp = "TimeStamp";
    private static final String PublicKey = "PublicKey";
    private static final String Sign = "Sign";

    @Override
    protected Response doIntercept(Chain chain) throws IOException {

        Request request = chain.request();

        Request.Builder requestBuilder = request.newBuilder()
                .addHeader(AppID, (String) MyThreadLocalHelper.get(AppID))
                .addHeader(TimeStamp, (String) MyThreadLocalHelper.get(TimeStamp))
                .addHeader(PublicKey, (String) MyThreadLocalHelper.get(PublicKey))
                .addHeader(Sign, (String) MyThreadLocalHelper.get(Sign));

        Request newRequest = requestBuilder.build();
        Response response = chain.proceed(newRequest);
        return response;
    }

}
