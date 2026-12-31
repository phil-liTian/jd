package com.jd.mallcoo.sms.center.service.core.Utils;

import okhttp3.ConnectionPool;
import okhttp3.Dispatcher;
import okhttp3.OkHttpClient;

import java.util.concurrent.TimeUnit;

/**
 * @author liuxiaoqing45
 * @date 2024-12-19
 */
public class OkHttpClientSingleton {
    private static volatile OkHttpClient instance;
    private static int CONNECT_TIMEOUT = 3;

    private static int WRITE_TIMEOUT = 3;

    private static int READ_TIMEOUT = 3;

    private OkHttpClientSingleton() {

    }

    //region 初始化traceInterceptor
    public static CustomTraceInterceptor getTraceInterceptor(){
        CustomTraceInterceptor traceInterceptor=new CustomTraceInterceptor();
        String[] include=new String[1];
        include[0]="/**";
        traceInterceptor.setInclude(include);
        return traceInterceptor;
    }
    //endregion
    public static OkHttpClient getInstance() {
        if (instance == null) {
            synchronized (OkHttpClientSingleton.class) {
                if (instance == null) {
                    var dispatcher = new Dispatcher();
                    dispatcher.setMaxRequests(1000);
                    dispatcher.setMaxRequestsPerHost(200);
                    instance = new OkHttpClient.Builder().addInterceptor(getTraceInterceptor()) // 添加TraceInterceptor拦截器
                            .connectTimeout(CONNECT_TIMEOUT, TimeUnit.SECONDS)
                            .dispatcher(dispatcher)
                            .connectionPool(new ConnectionPool(10, 5, TimeUnit.MINUTES))
                            .writeTimeout(WRITE_TIMEOUT, TimeUnit.SECONDS)
                            .readTimeout(READ_TIMEOUT, TimeUnit.SECONDS).build();
                }
            }
        }
        return instance;
    }
}
