package com.jd.mallcoo.custom.mpcore.repository.redis;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.redis.connection.RedisConnectionFactory;
import org.springframework.data.redis.connection.RedisStandaloneConfiguration;
import org.springframework.data.redis.connection.jedis.JedisConnectionFactory;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.data.redis.serializer.RedisSerializer;

/**
 * 编写配置类，构造RedisTemplate
 * 这个springboot已经帮我们配了，
 * 但是默认object，我想改成string
 */
@Configuration
public class RedisConfig {


    @Value("${spring.redis.host}")
    private String host;
    @Value("${spring.redis.port}")
    private int port;
    @Value("${spring.redis.database}")
    private int database;
    @Value("${spring.redis.password}")
    private String password;


    @Bean
    public  RedisConnectionFactory createRedisfactory(RedisStandaloneConfiguration config){
        config.setDatabase(database);
        config.setPort(port);
        config.setHostName(host);
        config.setPassword(password);
        JedisConnectionFactory connectionFactory=new JedisConnectionFactory(config);
        return connectionFactory;
    }

    @Bean
    public RedisStandaloneConfiguration standaloneConfig(){
        return new RedisStandaloneConfiguration();
    }

    @Bean
    public RedisTemplate<String, Object> redisTemplate(RedisConnectionFactory factory) {

        RedisTemplate<String, Object> template = new RedisTemplate<>();
        template.setConnectionFactory(factory);
        // 设置key的序列化方式
        template.setKeySerializer(RedisSerializer.string());
        // 设置value的序列化方式
        template.setValueSerializer(RedisSerializer.json());
        // 设置hash的key的序列化方式
        template.setHashKeySerializer(RedisSerializer.string());
        // 设置hash的value的序列化方式
        template.setHashValueSerializer(RedisSerializer.json());
        template.afterPropertiesSet();
        return template;
    }

}