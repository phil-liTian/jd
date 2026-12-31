package com.jd.mallcoo;

import cn.hutool.core.date.StopWatch;
import org.junit.Test;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.*;

/**
 * @author yuanchengman
 * @date 2022-12-13
 */
public class SimpleTest {
    @Test
    public void test1() {
        StopWatch sw = new StopWatch();
        sw.start();
        for (int i = 0; i < 100; i++) {
            console1(String.valueOf(i));
        }
        sw.stop();

        System.out.println("方法耗时：" + sw.getTotalTimeMillis());
    }

    @Test
    public void test2() {
        StopWatch sw = new StopWatch();
        sw.start();

        ExecutorService executor = new ThreadPoolExecutor(10,
                10, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<Runnable>(1000));

        List<Callable<Object>> callables = new ArrayList<>();
        for (int i = 0; i < 10; i++) {
            Callable<Object> callable = () -> {
                for (int j = 0; j < 10; j++) {
                    console1(String.valueOf(j));
                }
                return true;
            };
            callables.add(callable);
        }

        try {
            executor.invokeAll(callables);
        } catch (InterruptedException e) {
            System.out.println(e);
        }

        sw.stop();

        System.out.println("方法耗时：" + sw.getTotalTimeMillis());
    }

    private void console1(String s) {
        try {
            System.out.println(s);
            Thread.sleep(1000);
        } catch (InterruptedException e) {

        }
    }
}
