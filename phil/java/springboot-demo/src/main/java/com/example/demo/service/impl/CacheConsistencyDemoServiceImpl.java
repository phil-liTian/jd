package com.example.demo.service.impl;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.CacheConsistencyDemoService;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;

@Service
public class CacheConsistencyDemoServiceImpl implements CacheConsistencyDemoService {

    @Autowired
    private StringRedisTemplate redis;

    @Autowired
    private ProductMapper productMapper;

    @Autowired
    public ObjectMapper objectMapper;

    private static final String KEY_PREFIX = "demo:cs:";

    private String toJson(Object obj) {
        try {
            return objectMapper.writeValueAsString(obj);
        } catch (Exception e) {
            throw new RuntimeException("JSON 序列化失败", e);
        }
    }

    private Product parseProduct(String json) {
        try {
            return objectMapper.readValue(json, Product.class);
        } catch (Exception e) {
            throw new RuntimeException("JSON 反序列化失败", e);
        }
    }

    /**
     * Cache-Aside 读操作：先查缓存，miss 则查 DB 并回填缓存。
     */
    @Override
    public Product getProduct(Long id) {
        String key = KEY_PREFIX + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            redis.opsForValue().set(key, toJson(product), 60, TimeUnit.SECONDS);
        }
        return product;
    }

    /**
     * 【Bad】先更新缓存，再写 DB。
     * failDb=true 时 DB 写入失败，但缓存已被污染（脏数据）。
     */
    @Override
    public Product updateBad(Long id, Integer stock, boolean failDb) {
        Product product = productMapper.findById(id)
                .orElseThrow(() -> new RuntimeException("商品不存在: " + id));
        product.setStock(stock);
        // 先写缓存（错误做法）
        redis.opsForValue().set(KEY_PREFIX + id, toJson(product), 60, TimeUnit.SECONDS);
        // 模拟 DB 失败
        if (failDb) {
            throw new RuntimeException("模拟 DB 写入失败");
        }
        productMapper.updateStock(id, stock);
        return product;
    }

    /**
     * 【Good】先写 DB，成功后再删缓存。
     * failDb=true 时 DB 写入失败，缓存未被触碰，读取仍返回真实值。
     */
    @Override
    public Product updateGood(Long id, Integer stock, boolean failDb) {
        // 模拟 DB 失败（缓存未动）
        if (failDb) {
            throw new RuntimeException("模拟 DB 写入失败");
        }
        productMapper.updateStock(id, stock);
        redis.delete(KEY_PREFIX + id);
        return productMapper.findById(id).orElse(null);
    }

    /**
     * 手动清除缓存，用于重置演示状态。
     */
    @Override
    public void evict(Long id) {
        redis.delete(KEY_PREFIX + id);
    }
}
