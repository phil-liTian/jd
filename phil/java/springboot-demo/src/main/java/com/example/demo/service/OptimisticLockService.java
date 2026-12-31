package com.example.demo.service;

public interface OptimisticLockService {
    /**
     * 乐观锁扣库存。version 不匹配则抛异常，不重试。
     */
    void deductStock(Long productId);
}
