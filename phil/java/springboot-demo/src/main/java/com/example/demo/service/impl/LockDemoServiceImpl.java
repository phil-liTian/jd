package com.example.demo.service.impl;

import com.example.demo.entity.Account;
import com.example.demo.entity.TransferRecord;
import com.example.demo.entity.User;
import com.example.demo.mapper.AccountMapper;
import com.example.demo.mapper.TransferRecordMapper;
import com.example.demo.mapper.UserMapper;
import com.example.demo.service.LockDemoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.math.BigDecimal;
import java.util.concurrent.locks.ReentrantLock;

@Service
public class LockDemoServiceImpl implements LockDemoService {

    @Autowired
    private UserMapper userMapper;

    @Autowired
    private AccountMapper accountMapper;

    @Autowired
    private TransferRecordMapper transferRecordMapper;

    private final ReentrantLock lock = new ReentrantLock();

    @Override
    public synchronized User createWithSynchronized(String username) {
        if (userMapper.findByUsername(username).isPresent()) {
            throw new RuntimeException("用户名已存在: " + username);
        }
        User user = new User();
        user.setUsername(username);
        userMapper.insert(user);
        System.out.println("test");
        return user;
    }

    @Override
    public User createWithReentrantLock(String username) {
        lock.lock();
        try {
            if (userMapper.findByUsername(username).isPresent()) {
                throw new RuntimeException("用户名已存在: " + username);
            }
            User user = new User();
            user.setUsername(username);
            userMapper.insert(user);
            return user;
        } finally {
            lock.unlock();
        }
    }

    /**
     * 正确做法：无论调用方传入的 fromId/toId 顺序如何，
     * 始终先锁 id 较小的账户，再锁 id 较大的账户。
     *
     * 原理：所有并发事务都以相同顺序获取锁，
     * 不存在 T1 持有 A 等 B、T2 持有 B 等 A 的循环依赖，因此不会死锁。
     */
    @Override
    @Transactional
    public TransferRecord transferSafe(Long fromId, Long toId, BigDecimal amount) {
        // 统一加锁顺序：小 id 先加锁
        long firstId  = Math.min(fromId, toId);
        long secondId = Math.max(fromId, toId);

        Account first  = accountMapper.findByIdForUpdate(firstId)
                .orElseThrow(() -> new RuntimeException("账户不存在: " + firstId));
        Account second = accountMapper.findByIdForUpdate(secondId)
                .orElseThrow(() -> new RuntimeException("账户不存在: " + secondId));

        Account from = (fromId.equals(first.getId())) ? first : second;
        Account to   = (toId.equals(first.getId()))   ? first : second;

        if (from.getBalance().compareTo(amount) < 0) {
            throw new RuntimeException("余额不足: " + from.getName());
        }

        accountMapper.updateBalance(from.getId(), from.getBalance().subtract(amount));
        accountMapper.updateBalance(to.getId(),   to.getBalance().add(amount));

        TransferRecord record = new TransferRecord();
        record.setFromId(fromId);
        record.setToId(toId);
        record.setAmount(amount);
        transferRecordMapper.insert(record);
        return record;
    }

    /**
     * 错误做法：直接按传入顺序加锁。
     *
     * 场景：T1 调用 transferDeadlock(1, 2, 100)，T2 调用 transferDeadlock(2, 1, 100)
     *   T1: 锁 account(1) → 等待锁 account(2)
     *   T2: 锁 account(2) → 等待锁 account(1)
     * → 形成循环等待，MySQL 死锁检测会回滚其中一个事务并抛出：
     *   com.mysql.cj.jdbc.exceptions.MySQLTransactionRollbackException: Deadlock found
     */
    @Override
    @Transactional
    public TransferRecord transferDeadlock(Long fromId, Long toId, BigDecimal amount) {
        // 危险：直接按传入顺序加锁，并发反向转账时必然死锁
        Account from = accountMapper.findByIdForUpdate(fromId)
                .orElseThrow(() -> new RuntimeException("账户不存在: " + fromId));
        Account to   = accountMapper.findByIdForUpdate(toId)
                .orElseThrow(() -> new RuntimeException("账户不存在: " + toId));

        if (from.getBalance().compareTo(amount) < 0) {
            throw new RuntimeException("余额不足: " + from.getName());
        }

        accountMapper.updateBalance(from.getId(), from.getBalance().subtract(amount));
        accountMapper.updateBalance(to.getId(),   to.getBalance().add(amount));

        TransferRecord record = new TransferRecord();
        record.setFromId(fromId);
        record.setToId(toId);
        record.setAmount(amount);
        transferRecordMapper.insert(record);
        return record;
    }
}
