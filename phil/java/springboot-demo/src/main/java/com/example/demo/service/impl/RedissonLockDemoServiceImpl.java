package com.example.demo.service.impl;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.RedissonLockDemoService;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.locks.ReentrantLock;

@Service
public class RedissonLockDemoServiceImpl implements RedissonLockDemoService {

    @Autowired
    private ProductMapper productMapper;

    @Autowired
    private RedissonClient redissonClient;

    private final ReentrantLock jvmLock = new ReentrantLock();

    @Override
    public int deductNoLock(Long id, int qty) {
        Product p = productMapper.findById(id)
                .orElseThrow(() -> new RuntimeException("商品不存在: " + id));
        System.out.printf("[NoLock][%s] 扣减前 stock=%d%n",
                Thread.currentThread().getName(), p.getStock());
        if (p.getStock() < qty) {
            throw new RuntimeException("库存不足");
        }
        int newStock = p.getStock() - qty;
        productMapper.updateStock(id, newStock);
        System.out.printf("[NoLock][%s] 扣减后 stock=%d%n",
                Thread.currentThread().getName(), newStock);
        return newStock;
    }

    @Override
    public int deductJvmLock(Long id, int qty) {
        jvmLock.lock();
        try {
            Product p = productMapper.findById(id)
                    .orElseThrow(() -> new RuntimeException("商品不存在: " + id));
            System.out.printf("[JvmLock][%s] 扣减前 stock=%d%n",
                    Thread.currentThread().getName(), p.getStock());
            if (p.getStock() < qty) {
                throw new RuntimeException("库存不足");
            }
            int newStock = p.getStock() - qty;
            productMapper.updateStock(id, newStock);
            System.out.printf("[JvmLock][%s] 扣减后 stock=%d%n",
                    Thread.currentThread().getName(), newStock);
            return newStock;
        } finally {
            jvmLock.unlock();
        }
    }

    @Override
    public int deductRedissonLock(Long id, int qty) {
        RLock lock = redissonClient.getLock("redisson_stock_lock:" + id);
        lock.lock();
        try {
            Product p = productMapper.findById(id)
                    .orElseThrow(() -> new RuntimeException("商品不存在: " + id));
            System.out.printf("[RedissonLock][%s] 扣减前 stock=%d, lockTtl=%dms%n",
                    Thread.currentThread().getName(), p.getStock(),
                    lock.remainTimeToLive());
            if (p.getStock() < qty) {
                throw new RuntimeException("库存不足");
            }
            // 模拟耗时业务，看门狗在后台自动续期 TTL
            try { Thread.sleep(2000); } catch (InterruptedException e) { Thread.currentThread().interrupt(); }
            // 持锁期间无其他线程可修改库存，直接使用 p 计算
            int newStock = p.getStock() - qty;
            productMapper.updateStock(id, newStock);
            System.out.printf("[RedissonLock][%s] 扣减后 stock=%d, lockTtl=%dms%n",
                    Thread.currentThread().getName(), newStock,
                    lock.remainTimeToLive());
            return newStock;
        } finally {
            lock.unlock();
        }
    }
}
