package com.jd.mallcoo.tuan.api.core.service;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.TypeReference;
import com.jd.mallcoo.tuan.common.cache.RedisService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;
import java.util.function.Supplier;

@Service
public class TradeCache {

    @Autowired
    private RedisService redisService;

    /**
     * 缓存数据
     *
     * @param key      缓存键
     * @param func     获取数据的函数
     * @param seconds  缓存时间（秒）
     * @param useCache 是否使用缓存
     * @return 缓存数据
     */
    public <T> T getCache(String key, Supplier<T> func, long seconds, boolean useCache) {
        return getCache(key, func, null, seconds, useCache);
    }

    /**
     * 缓存数据（带类型参数）
     *
     * @param key      缓存键
     * @param func     获取数据的函数
     * @param clazz    返回类型（用于反序列化）
     * @param seconds  缓存时间（秒）
     * @param useCache 是否使用缓存
     * @return 缓存数据
     */
    @SuppressWarnings("unchecked")
    public <T> T getCache(String key, Supplier<T> func, Class<T> clazz, long seconds, boolean useCache) {
        return getCache(key, func, clazz, null, seconds, useCache);
    }

    /**
     * 缓存数据（带泛型类型参数，支持集合类型）
     *
     * @param key            缓存键
     * @param func           获取数据的函数
     * @param clazz          返回类型（用于反序列化）
     * @param typeReference  泛型类型引用（用于反序列化集合等复杂类型）
     * @param seconds        缓存时间（秒）
     * @param useCache       是否使用缓存
     * @return 缓存数据
     */
    @SuppressWarnings("unchecked")
    public <T> T getCache(String key, Supplier<T> func, Class<T> clazz, TypeReference<T> typeReference, long seconds, boolean useCache) {
        if (!useCache) {
            return func.get();
        }

        // 获取缓存数据
        String jsonString = redisService.getCacheObject(key, String.class);
        if (jsonString != null) {
            if (typeReference != null) {
                return JSON.parseObject(jsonString, typeReference);
            } else if (clazz != null) {
                return JSON.parseObject(jsonString, clazz);
            }
            // 兼容旧代码，尝试直接转换
            Object obj = JSON.parse(jsonString);
            return (T) obj;
        }

        // 进行取数据操作
        T resultFromReal = func.get();
        redisService.setCacheObject(key, resultFromReal, seconds, TimeUnit.SECONDS);
        return resultFromReal;
    }
}
