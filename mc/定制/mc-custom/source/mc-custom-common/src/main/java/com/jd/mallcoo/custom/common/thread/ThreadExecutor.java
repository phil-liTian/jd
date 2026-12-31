//package com.jd.mallcoo.custom.common.thread;
//
//import org.springframework.stereotype.Component;
//
//import javax.annotation.PreDestroy;
//import java.util.concurrent.ArrayBlockingQueue;
//import java.util.concurrent.ThreadPoolExecutor;
//import java.util.concurrent.TimeUnit;
//
///**
// * @Autor： ygm
// * @date： 2021/12/30
// * @description：线程池定义
// */
//@Component
//public class ThreadExecutor {
//
//    private final static int CORE_POOL_SIZE = 1;
//
//    private final static int MAX_POOL_SIZE = 2;
//
//    private final static int KEEP_ALIVE_TIME = 2;
//
//    private final ThreadPoolExecutor threadPool;
//
//    public ThreadExecutor() {
//        this.threadPool = new ThreadPoolExecutor(CORE_POOL_SIZE, MAX_POOL_SIZE, KEEP_ALIVE_TIME, TimeUnit.SECONDS,
//                new ArrayBlockingQueue<Runnable>(MAX_POOL_SIZE), new ThreadPoolExecutor.DiscardOldestPolicy());;
//    }
//
//    public void submit(Runnable r) {
//        this.threadPool.submit(r);
//    }
//
//    @PreDestroy
//    public void shutdown() {
//        this.threadPool.shutdown();
//    }
//
//}
