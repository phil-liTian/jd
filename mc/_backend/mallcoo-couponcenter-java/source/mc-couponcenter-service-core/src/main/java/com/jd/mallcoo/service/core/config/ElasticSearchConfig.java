package com.jd.mallcoo.service.core.config;

import org.apache.http.HttpHost;
import org.apache.http.auth.AuthScope;
import org.apache.http.auth.UsernamePasswordCredentials;
import org.apache.http.client.CredentialsProvider;
import org.apache.http.impl.client.BasicCredentialsProvider;
import org.apache.http.impl.nio.client.HttpAsyncClientBuilder;
import org.elasticsearch.client.RestClient;
import org.elasticsearch.client.RestClientBuilder;
import org.elasticsearch.client.RestHighLevelClient;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.autoconfigure.EnableAutoConfiguration;
import org.springframework.boot.autoconfigure.data.elasticsearch.ElasticsearchDataAutoConfiguration;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.io.IOException;


/**
 * @author wangchongfei
 * @date 2022/5/9 10:29
 */
@Configuration
@EnableAutoConfiguration(exclude = {ElasticsearchDataAutoConfiguration.class})
public class ElasticSearchConfig {
    @Value("${elasticsearch.url:www.test.com}")
    public String url;

    @Value("${elasticsearch.port:443}")
    public int pord;

    @Value("${elasticsearch.username:a}")
    public String userName;
    @Value("${elasticsearch.password:a}")
    public String password;

    public String getUrl() {
        return url;
    }

    @Bean
    public RestHighLevelClient restHighLevelClient() {
        try {
            // 构建HTTP主机配置
            HttpHost httpHost = new HttpHost(url, pord, "http");
            
            // 创建凭据提供者
            CredentialsProvider credentialsProvider = new BasicCredentialsProvider();
            credentialsProvider.setCredentials(
                AuthScope.ANY,
                new UsernamePasswordCredentials(userName, password)
            );
            
            // 构建REST客户端
            RestClientBuilder builder = RestClient.builder(httpHost)
                .setHttpClientConfigCallback(httpClientBuilder -> {
                    httpClientBuilder.setDefaultCredentialsProvider(credentialsProvider);
                    httpClientBuilder.setKeepAliveStrategy((response, context) -> 1000 * 60);
                    return httpClientBuilder;
                });
            
            return new RestHighLevelClient(builder);
        } catch (Exception e) {
            throw new RuntimeException("Failed to create Elasticsearch client", e);
        }
    }

}