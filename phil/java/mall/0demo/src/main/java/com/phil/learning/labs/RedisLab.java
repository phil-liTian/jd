package com.phil.learning.labs;

import org.redisson.Redisson;
import org.redisson.api.RedissonClient;
import org.redisson.config.Config;

/** 独立客户端，无 Spring 自动配置；实验 key 都使用随机前缀。 */
public final class RedisLab {
    private RedisLab() { }
    public static RedissonClient connect() {
        Config config = new Config();
        config.setLockWatchdogTimeout(10_000);
        config.useSingleServer().setAddress(LabSupport.env("REDIS_URL", "redis://127.0.0.1:16379"))
                .setConnectionMinimumIdleSize(1).setConnectionPoolSize(4)
                .setConnectTimeout(2000).setTimeout(2000).setRetryAttempts(0);
        return Redisson.create(config);
    }
}
