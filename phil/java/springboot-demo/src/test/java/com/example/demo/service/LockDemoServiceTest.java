package com.example.demo.service;

import com.example.demo.entity.User;
import com.example.demo.mapper.UserMapper;
import com.example.demo.service.impl.LockDemoServiceImpl;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.Optional;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicReference;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.doAnswer;

@ExtendWith(MockitoExtension.class)
class LockDemoServiceTest {

    @Mock
    private UserMapper userMapper;

    @InjectMocks
    private LockDemoServiceImpl lockDemoService;

    @Test
    void createWithSynchronized_concurrentCalls_onlyOneSucceeds() throws InterruptedException {
        AtomicReference<User> stored = new AtomicReference<>(null);

        doAnswer(inv -> Optional.ofNullable(stored.get()))
            .when(userMapper).findByUsername("alice");

        doAnswer(inv -> {
            User u = inv.getArgument(0);
            u.setId(1L);
            stored.set(u);
            return 1;
        }).when(userMapper).insert(any(User.class));

        int threadCount = 10;
        ExecutorService executor = Executors.newFixedThreadPool(threadCount);
        CountDownLatch startGate = new CountDownLatch(1);
        CountDownLatch doneLatch = new CountDownLatch(threadCount);
        AtomicInteger successCount = new AtomicInteger(0);

        for (int i = 0; i < threadCount; i++) {
            executor.submit(() -> {
                try {
                    startGate.await();
                    lockDemoService.createWithSynchronized("alice");
                    successCount.incrementAndGet();
                } catch (RuntimeException e) {
                    // 预期：重复创建被拒
                } catch (InterruptedException e) {
                    Thread.currentThread().interrupt();
                } finally {
                    doneLatch.countDown();
                }
            });
        }

        startGate.countDown();
        doneLatch.await(5, TimeUnit.SECONDS);
        executor.shutdown();

        assertEquals(1, successCount.get());
    }

    @Test
    void createWithReentrantLock_concurrentCalls_onlyOneSucceeds() throws InterruptedException {
        AtomicReference<User> stored = new AtomicReference<>(null);

        doAnswer(inv -> Optional.ofNullable(stored.get()))
            .when(userMapper).findByUsername("bob");

        doAnswer(inv -> {
            User u = inv.getArgument(0);
            u.setId(2L);
            stored.set(u);
            return 1;
        }).when(userMapper).insert(any(User.class));

        int threadCount = 10;
        ExecutorService executor = Executors.newFixedThreadPool(threadCount);
        CountDownLatch startGate = new CountDownLatch(1);
        CountDownLatch doneLatch = new CountDownLatch(threadCount);
        AtomicInteger successCount = new AtomicInteger(0);

        for (int i = 0; i < threadCount; i++) {
            executor.submit(() -> {
                try {
                    startGate.await();
                    lockDemoService.createWithReentrantLock("bob");
                    successCount.incrementAndGet();
                } catch (RuntimeException e) {
                    // 预期：重复创建被拒
                } catch (InterruptedException e) {
                    Thread.currentThread().interrupt();
                } finally {
                    doneLatch.countDown();
                }
            });
        }

        startGate.countDown();
        doneLatch.await(5, TimeUnit.SECONDS);
        executor.shutdown();

        assertEquals(1, successCount.get());
    }
}
