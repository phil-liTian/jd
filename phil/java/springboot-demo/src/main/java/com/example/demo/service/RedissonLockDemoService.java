package com.example.demo.service;

public interface RedissonLockDemoService {
    int deductNoLock(Long id, int qty);
    int deductJvmLock(Long id, int qty);
    int deductRedissonLock(Long id, int qty);
}
