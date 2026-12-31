package com.jd.paas.custom.api.core.config;

import org.redisson.Redisson;
import org.redisson.api.RedissonClient;
import org.redisson.config.Config;
import org.redisson.config.MasterSlaveServersConfig;
import org.springframework.beans.factory.annotation.Configurable;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 16:26
 * @Desc Redisson客户端
 */
@Configurable
public class RedissonConfig {
    @Value("${user.redis.master.address}")
    private String masterAddress;

    @Value("${user.redis.password}")
    private String password;

    @Value("${user.redis.database:0}")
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
