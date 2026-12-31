package com.jd.paas.custom.common.utils;

import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.common.annotation.CustomTraceInterceptor;
import okhttp3.ConnectionPool;
import okhttp3.Dispatcher;
import okhttp3.OkHttpClient;

import java.util.concurrent.TimeUnit;

/**
 * @Author penghaiqing3
 * @Date 2025/2/13 20:13
 * @Desc TODO
 */
public class OkHttpClientSingleton {

    private static volatile OkHttpClient instance;

    private OkHttpClientSingleton() {}

    public static OkHttpClient getInstance() {
        if (instance == null) {
            synchronized (OkHttpClientSingleton.class) {
                if (instance == null) {
                    CustomTraceInterceptor traceInterceptor = new CustomTraceInterceptor();
                    traceInterceptor.setInclude(new String[]{"/**"});
                    var dispatcher = new Dispatcher();
                    dispatcher.setMaxRequests(1000);
                    dispatcher.setMaxRequestsPerHost(200);

                    // Initialize the OkHttpClient with custom configurations if needed
                    instance = new OkHttpClient.Builder()
                            .addInterceptor(traceInterceptor)
                            .dispatcher(dispatcher)
                            .connectionPool(new ConnectionPool(10,5, TimeUnit.MINUTES))
                            .connectTimeout(3, TimeUnit.SECONDS)
                            .readTimeout(3, TimeUnit.SECONDS)
                            .writeTimeout(3, TimeUnit.SECONDS)
                            .build();
                }
            }
        }
        return instance;
    }
}