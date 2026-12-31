package com.jd.mallcoo.tuan.service.core.config;

import org.redisson.Redisson;
import org.redisson.api.RedissonClient;
import org.redisson.config.Config;
import org.redisson.config.MasterSlaveServersConfig;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class RedissonConfig {
    @Value("${redis.master.address}")
    private String masterAddress;

    @Value("${redis.password}")
    private String password;

    @Value("${redis.database:-1}")
    private int database;

    @Bean
    public RedissonClient redissonClient() {
        Config config = new Config();
        MasterSlaveServersConfig masterSlaveServersConfig = config.useMasterSlaveServers()
                .setMasterAddress(masterAddress)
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
