package com.jd.mallcoo.cardvoucher.clientapp.website.config;

import com.github.benmanes.caffeine.cache.Caffeine;
import com.jd.mallcoo.cardvoucher.clientapp.website.cache.ExpirableCaffeineCacheManager;
import org.springframework.cache.CacheManager;
import org.springframework.cache.annotation.EnableCaching;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.util.concurrent.TimeUnit;

/**
 * Caffeine缓存配置（支持动态过期时间）
 *
 * @author mallcoo
 */
@Configuration
@EnableCaching
public class CacheConfig {

    /**
     * 券规则缓存名称
     */
    public static final String COUPON_RULE_CACHE = "couponRuleCache";

    /**
     * 配置支持动态过期时间的Caffeine缓存管理器
     */
    @Bean
    public CacheManager cacheManager() {
        Caffeine<Object, Object> caffeine = Caffeine.newBuilder()
                // 初始容量
                .initialCapacity(100)
                // 最大缓存数量
                .maximumSize(1000)
                // 默认写入后过期时间（5秒），实际使用时可通过ExpirableCaffeineCache动态设置
                .expireAfterWrite(5, TimeUnit.SECONDS)
                // 统计缓存命中率
                .recordStats();
        
        return new ExpirableCaffeineCacheManager(caffeine);
    }
}