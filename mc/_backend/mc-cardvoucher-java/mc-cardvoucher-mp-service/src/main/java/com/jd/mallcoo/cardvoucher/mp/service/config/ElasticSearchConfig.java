package com.jd.mallcoo.cardvoucher.mp.service.config;

import org.elasticsearch.client.RestHighLevelClient;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.autoconfigure.EnableAutoConfiguration;
import org.springframework.boot.autoconfigure.data.elasticsearch.ElasticsearchDataAutoConfiguration;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.elasticsearch.client.ClientConfiguration;
import org.springframework.data.elasticsearch.client.RestClients;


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
    public int port;

    @Value("${elasticsearch.username:a}")
    public String userName;
    @Value("${elasticsearch.password:a}")
    public String password;

    public String getUrl() {
        return url;
    }

    @Bean
    public RestHighLevelClient restHighLevelClient() {

        ClientConfiguration configuration = ClientConfiguration.builder()
                .connectedTo(url + ":" + port).withBasicAuth(userName, password)
                .withHttpClientConfigurer(callback -> {
                    callback.setKeepAliveStrategy((response, context) -> 1000 * 60);
                    return callback;
                })
                .build();

        return RestClients.create(configuration).rest();

    }

}