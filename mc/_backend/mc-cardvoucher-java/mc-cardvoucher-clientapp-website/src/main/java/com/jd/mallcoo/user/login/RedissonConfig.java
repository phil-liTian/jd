package com.jd.mallcoo.user.login;

import org.redisson.Redisson;
import org.redisson.api.RedissonClient;
import org.redisson.config.Config;
import org.redisson.config.MasterSlaveServersConfig;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class RedissonConfig {
    @Value("${user.redis.master.address}")
    private String masterAddress;
    @Value("${user.redis.password}")
    private String password;
    @Value("${user.redis.database:-1}")
    private int database;
    @Value("${user.redis.retry.attempts:3}")
    private int retryAttempts = 3;
    @Value("${user.redis.retry.interval:1500}")
    private int retryInterval = 1500;

    @Bean(destroyMethod = "shutdown")
    public RedissonClient redissonClient() {
        Config config = new Config();
        config.useSingleServer()
                .setAddress( masterAddress)
                .setPassword(password)
                .setDatabase(database)
                .setRetryAttempts(retryAttempts)
                .setRetryInterval(retryInterval)
                .setConnectTimeout(3000)
                .setTimeout(3000);
        return Redisson.create(config);
    }
}
