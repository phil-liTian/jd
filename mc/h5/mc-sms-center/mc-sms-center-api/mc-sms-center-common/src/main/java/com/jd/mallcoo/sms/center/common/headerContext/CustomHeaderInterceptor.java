package com.jd.mallcoo.sms.center.common.headerContext;

import com.github.lianjiatech.retrofit.spring.boot.interceptor.BasePathMatchInterceptor;
import okhttp3.Request;
import okhttp3.Response;
import org.springframework.stereotype.Component;

import java.io.IOException;

/**
 * @author liuxiaoqing45
 * @date 2025/10/17
 */
@Component
public class CustomHeaderInterceptor extends BasePathMatchInterceptor {

    @Override
    protected Response doIntercept(Chain chain) throws IOException {
        Request originalRequest = chain.request();

        Request newRequest = originalRequest.newBuilder()
                .header("Project-Type",HeaderContextUtil.getProjectType())
                .build();

        return chain.proceed(newRequest);
    }
}
