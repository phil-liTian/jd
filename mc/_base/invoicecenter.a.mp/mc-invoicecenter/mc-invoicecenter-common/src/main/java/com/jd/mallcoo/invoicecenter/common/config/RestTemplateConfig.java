package com.jd.mallcoo.invoicecenter.common.config;

import org.apache.http.client.HttpClient;
import org.apache.http.conn.ssl.SSLConnectionSocketFactory;
import org.apache.http.impl.client.CloseableHttpClient;
import org.apache.http.impl.client.HttpClientBuilder;
import org.apache.http.impl.conn.PoolingHttpClientConnectionManager;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.http.client.HttpComponentsClientHttpRequestFactory;
import org.springframework.web.client.RestTemplate;

import javax.net.ssl.SSLContext;
import javax.net.ssl.TrustManager;
import javax.net.ssl.X509TrustManager;
import java.security.KeyManagementException;
import java.security.NoSuchAlgorithmException;
import java.security.SecureRandom;
import java.security.cert.X509Certificate;

/**
 * @author : penghaiqing3
 * @date : 2024/8/5 18:28
 * @desc : 文件描述
 */
@Configuration
public class RestTemplateConfig {
    @Bean(name = "SSLRestTemplate")
    public RestTemplate restTemplate()  {
        HttpComponentsClientHttpRequestFactory factory = new HttpComponentsClientHttpRequestFactory();

        try {
            // 创建信任所有证书的TrustManager
            TrustManager[] trustAllCerts = new TrustManager[]{
                    new X509TrustManager() {
                        public X509Certificate[] getAcceptedIssuers() {
                            return null; // 不需要任何特定的证书
                        }
                        public void checkClientTrusted(X509Certificate[] certs, String authType) {
                            // 信任所有客户端证书
                        }
                        public void checkServerTrusted(X509Certificate[] certs, String authType) {
                            // 信任所有服务器证书
                        }
                    }
            };

            // 安装信任所有证书的信任管理器
            SSLContext sslContext = SSLContext.getInstance("SSL");
            sslContext.init(null, trustAllCerts, new SecureRandom());

            // 创建自定义的请求工厂
            factory.setHttpClient(HttpClientBuilder.create()
                    .setSSLSocketFactory(new SSLConnectionSocketFactory(sslContext))
                    .setSSLContext(sslContext)
                    .build());
        } catch (Exception e) {
            // 创建HttpClient连接管理器
            PoolingHttpClientConnectionManager connectionManager = new PoolingHttpClientConnectionManager();
            // 创建HttpClient
            CloseableHttpClient httpClient = HttpClientBuilder.create()
                    .setConnectionManager(connectionManager)
                    .build();
            factory.setHttpClient(httpClient);
        }

        return new RestTemplate(factory);
    }
}
