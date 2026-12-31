package com.example.demo.service;

import com.example.demo.entity.TransferRecord;
import com.example.demo.entity.User;

import java.math.BigDecimal;

public interface LockDemoService {
    User createWithSynchronized(String username);
    User createWithReentrantLock(String username);

    /**
     * 多表悲观锁（正确）：始终按 id 升序加锁，避免死锁。
     * 流程：FOR UPDATE 锁 account(小id) → FOR UPDATE 锁 account(大id) → INSERT transfer_record
     */
    TransferRecord transferSafe(Long fromId, Long toId, BigDecimal amount);

    /**
     * 多表悲观锁（错误）：按传入顺序加锁，两个方向并发时形成循环等待 → 死锁。
     * MySQL 检测到死锁后会回滚其中一个事务并抛出异常。
     */
    TransferRecord transferDeadlock(Long fromId, Long toId, BigDecimal amount);
}
