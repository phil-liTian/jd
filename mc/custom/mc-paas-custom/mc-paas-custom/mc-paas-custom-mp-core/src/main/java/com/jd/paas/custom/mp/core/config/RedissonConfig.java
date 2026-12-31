package com.jd.paas.custom.mp.core.config;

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
    @Value("${spring.redis.host}")
    private String masterAddress;

    @Value("${spring.redis.port}")
    private String masterPort;

    @Value("${spring.redis.password}")
    private String password;

    @Value("${spring.redis.database:-1}")
    private int database;
    @Bean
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
