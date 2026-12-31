package com.jd.mallcoo.sms.center.service.core.Utils;

import okhttp3.ConnectionPool;
import okhttp3.ConnectionSpec;
import okhttp3.Dispatcher;
import okhttp3.OkHttpClient;
import okhttp3.TlsVersion;
import okhttp3.CipherSuite;

import java.util.Collections;
import java.util.concurrent.TimeUnit;

/**
 * @author liuxiaoqing45
 * @date 2024-12-19
 */
public class OkHttpClientSingleton {
    private static volatile OkHttpClient instance;
    private static volatile OkHttpClient customCipherInstance;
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

    /**
     * 获取支持自定义密码套件的OkHttpClient实例（单例模式）
     * @return 配置了自定义密码套件的OkHttpClient实例
     */
    public static OkHttpClient getInstanceWithCustomCipherSuites() {
        if (customCipherInstance == null) {
            synchronized (OkHttpClientSingleton.class) {
                if (customCipherInstance == null) {
                    ConnectionSpec spec = new ConnectionSpec.Builder(ConnectionSpec.MODERN_TLS)
                            .tlsVersions(TlsVersion.TLS_1_2)
                            .cipherSuites(
                                    CipherSuite.TLS_ECDHE_RSA_WITH_AES_128_GCM_SHA256,
                                    CipherSuite.TLS_ECDHE_RSA_WITH_AES_128_CBC_SHA256
                            )
                            .build();
                    
                    var dispatcher = new Dispatcher();
                    dispatcher.setMaxRequests(1000);
                    dispatcher.setMaxRequestsPerHost(200);
                    
                    customCipherInstance = new OkHttpClient.Builder()
                            .addInterceptor(getTraceInterceptor()) // 添加TraceInterceptor拦截器
                            .connectTimeout(CONNECT_TIMEOUT, TimeUnit.SECONDS)
                            .dispatcher(dispatcher)
                            .connectionPool(new ConnectionPool(10, 5, TimeUnit.MINUTES))
                            .writeTimeout(WRITE_TIMEOUT, TimeUnit.SECONDS)
                            .readTimeout(READ_TIMEOUT, TimeUnit.SECONDS)
                            .connectionSpecs(Collections.singletonList(spec))
                            .build();
                }
            }
        }
        return customCipherInstance;
    }
}
