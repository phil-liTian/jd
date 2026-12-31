package com.jd.mallcoo.custom.core.config;

import org.redisson.Redisson;
import org.redisson.api.RedissonClient;
import org.redisson.config.Config;
import org.redisson.config.MasterSlaveServersConfig;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * @author : penghaiqing3
 * @date : 2024/6/11 17:08
 * @desc : 文件描述
 */
@Configuration("CustomRedissonConfig")
public class RedissonConfig {
    @Value("${spring.redis.host}")
    private String masterAddress;

    @Value("${spring.redis.port}")
    private String masterPort;

    @Value("${spring.redis.password}")
    private String password;

    @Value("${spring.redis.database:-1}")
    private int database;
    @Bean("CustomRedissonClient")
    public RedissonClient redissonClient() {
        Config config = new Config();
        MasterSlaveServersConfig masterSlaveServersConfig = config.useMasterSlaveServers()
                .setMasterAddress("redis://"+masterAddress+":"+masterPort)
                .setPassword(password)
                .setConnectTimeout(5000)
                .setMasterConnectionMinimumIdleSize(10)
                .setMasterConnectionPoolSize(20);
        if (database > -1) {
            masterSlaveServersConfig.setDatabase(database);
        }
        return Redisson.create(config);
    }
}
