package com.jd.mallcoo.open.core.mongo.open.interceptor;

import com.github.lianjiatech.retrofit.spring.boot.interceptor.BasePathMatchInterceptor;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import okhttp3.Request;
import okhttp3.Response;
import org.springframework.util.StringUtils;

import java.io.IOException;

/**
 * UniqueId，将UniqueId传递给业务端
 *
 * @author zhangzhiheng19
 */
public class UniqueIdInterceptor extends BasePathMatchInterceptor {

    /**
     * uniqueId
     */
    private static final String UNIQUE_ID = "UniqueId";

    /**
     * AppId
     */
    private static final String APP_ID = "AppId";

    @Override
    protected Response doIntercept(Chain chain) throws IOException {

        // 从当前线程中获取唯一id
        var uniqueId = (String) MyThreadLocalHelper.get(UNIQUE_ID);
        var appId = (String) MyThreadLocalHelper.get(APP_ID);

        if (StringUtils.hasLength(uniqueId)) {
            Request request = chain.request();
            Request.Builder requestBuilder = request.newBuilder().addHeader(UNIQUE_ID, uniqueId).addHeader(APP_ID, appId);
            Request newRequest = requestBuilder.build();
            Response response = chain.proceed(newRequest);
            return response;
        }

        return chain.proceed(chain.request());
    }

}
