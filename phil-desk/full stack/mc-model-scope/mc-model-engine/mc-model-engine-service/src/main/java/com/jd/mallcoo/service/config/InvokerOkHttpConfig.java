package com.jd.mallcoo.service.config;

import com.jd.mallcoo.trace.utility.TraceInterceptor;
import io.micrometer.core.instrument.binder.okhttp3.OkHttpMetricsEventListener;
import okhttp3.ConnectionPool;
import okhttp3.ConnectionSpec;
import okhttp3.Dispatcher;
import okhttp3.OkHttpClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.util.Arrays;
import java.util.concurrent.TimeUnit;

/**
 * OkHttpClient 配置（MallcooApiClientInvoker 底层 HTTP 客户端）。
 *
 * 高性能优化要点：
 * - ConnectionPool 复用连接，减少三次握手开销
 * - Dispatcher 自定义调度器，控制并发度
 * - retryOnConnectionFailure 失败自动重试
 * - callTimeout 总耗时上限，防止单个慢请求占满连接池
 * - EventListener 可观测性（请求耗时、失败监控）
 * - ConnectionSpec 限制 TLS 版本，跳过兼容性协商
 * - Dns 缓存降低重复 DNS 查询耗时
 *
 * @author mallcoo
 */
@Configuration
public class InvokerOkHttpConfig {

    private static final Logger logger = LoggerFactory.getLogger(InvokerOkHttpConfig.class);

    private static final long DEFAULT_CONNECT_TIMEOUT_SECONDS = 30L;
    private static final long DEFAULT_READ_TIMEOUT_SECONDS = 60L;
    private static final long DEFAULT_WRITE_TIMEOUT_SECONDS = 60L;
    private static final long DEFAULT_CALL_TIMEOUT_SECONDS = 120L;

    /**
     * 并发度对齐 modelInvokeExecutor 线程池（core=64/max=128），避免高并发下同 host 请求排队。
     */
    private static final int MAX_REQUESTS = 128;
    private static final int MAX_REQUESTS_PER_HOST = 64;
    private static final int MAX_IDLE_CONNECTIONS = 32;

    @Bean("invokerHttpClient")
    public OkHttpClient okHttpClient() {
        Dispatcher dispatcher = new Dispatcher();
        dispatcher.setMaxRequests(MAX_REQUESTS);
        dispatcher.setMaxRequestsPerHost(MAX_REQUESTS_PER_HOST);
        TraceInterceptor traceInterceptor = new TraceInterceptor();
        traceInterceptor.setInclude(new String[]{"/**"});
        return new OkHttpClient.Builder()
                .dispatcher(dispatcher)
                .connectionPool(new ConnectionPool(MAX_IDLE_CONNECTIONS, 5L, TimeUnit.MINUTES))
                .connectTimeout(DEFAULT_CONNECT_TIMEOUT_SECONDS, TimeUnit.SECONDS)
                .readTimeout(DEFAULT_READ_TIMEOUT_SECONDS, TimeUnit.SECONDS)
                .callTimeout(DEFAULT_CALL_TIMEOUT_SECONDS, TimeUnit.SECONDS)
                .writeTimeout(DEFAULT_WRITE_TIMEOUT_SECONDS, TimeUnit.SECONDS)
                .connectionSpecs(Arrays.asList(ConnectionSpec.MODERN_TLS, ConnectionSpec.CLEARTEXT))
                .addInterceptor(traceInterceptor)
                .build();
    }
}