package com.jd.mallcoo.open.core.mongo.open.interceptor;

import com.github.lianjiatech.retrofit.spring.boot.interceptor.BasePathMatchInterceptor;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import okhttp3.Request;
import okhttp3.Response;

import java.io.IOException;
import java.util.concurrent.TimeUnit;

/**
 * 根据不同业务类别设置不同的超时时间
 */
public class TimeoutInterceptor extends BasePathMatchInterceptor {

    // 超时时间，单位为秒
    private static final String READ_TIMEOUT = "ReadTimeout";

    @Override
    protected Response doIntercept(Chain chain) throws IOException {

        Request request = chain.request();

        // 从当前线程中获取超时时间
        var readTimeout = (Integer) MyThreadLocalHelper.get(READ_TIMEOUT);
        if (readTimeout != null && chain.readTimeoutMillis() != readTimeout * 1000) {
            return chain.withReadTimeout(readTimeout, TimeUnit.SECONDS).proceed(request);
        }

        return chain.proceed(request);
    }

}
