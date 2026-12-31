package com.phil.learning.day06;

import com.phil.learning.support.DemoSupport;
import java.util.concurrent.Callable;
import java.util.concurrent.FutureTask;
import java.util.concurrent.TimeUnit;

/** Thread 是执行载体；Runnable/Callable 描述任务，Callable 可以返回值和抛异常。 */
public class ThreadBasicsDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day6 创建线程 ===");
        Thread subclass = new GreetingThread();
        Thread runnable = new Thread(() -> System.out.println("Runnable：" + Thread.currentThread().getName()), "runnable-worker");
        // start 创建并启动新线程；直接调用 run 只是当前线程的普通方法调用。
        subclass.start();
        runnable.start();
        DemoSupport.join(subclass);
        DemoSupport.join(runnable);
        Callable<Integer> task = () -> 40 + 2;
        FutureTask<Integer> result = new FutureTask<>(task);
        Thread callableWorker = new Thread(result, "callable-worker");
        callableWorker.start();
        try {
            System.out.println("Callable 结果：" + result.get(5, TimeUnit.SECONDS));
        } finally {
            callableWorker.interrupt();
            DemoSupport.join(callableWorker);
        }
        try {
            subclass.start(); // 同一个 Thread 对象不能启动两次。
        } catch (IllegalThreadStateException expected) {
            System.out.println("再次 start：" + expected.getClass().getSimpleName());
        }
    }

    private static class GreetingThread extends Thread {
        private GreetingThread() { super("thread-subclass"); }
        @Override
        public void run() { System.out.println("Thread 子类：" + getName()); }
    }
}
