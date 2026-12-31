package com.phil.learning.day29;

import com.phil.learning.labs.*;
import java.lang.management.*;
import java.util.concurrent.*;

/** 有限时长的CPU/监视器阻塞实验，不制造失控进程。 */
public class Day29Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(29,"CPU热点与锁阻塞排查");
        long duration=args.length>0&&args[0].equals("observe")?20_000:200;
        System.out.println("PID="+ProcessHandle.current().pid()+"；observe模式维持20秒，可运行jstack。");
        var bean=ManagementFactory.getThreadMXBean();
        if(bean.isThreadCpuTimeSupported()&&!bean.isThreadCpuTimeEnabled())bean.setThreadCpuTimeEnabled(true);
        CountDownLatch started=new CountDownLatch(1);long[] cpu={-1};
        Thread hot=new Thread(()->{
            long stop=System.nanoTime()+TimeUnit.MILLISECONDS.toNanos(duration),value=1;
            started.countDown();while(System.nanoTime()<stop)value=value*1664525+1013904223;
            cpu[0]=bean.isThreadCpuTimeSupported()?bean.getCurrentThreadCpuTime():-1;
            System.out.println("CPU热点结果="+value);
        },"lab-cpu-hot");
        hot.start();started.await(5,TimeUnit.SECONDS);hot.join(duration+1000);
        LabSupport.check(!hot.isAlive(),"CPU线程必须退出");System.out.println("热点线程CPU时间(ns)="+cpu[0]);
        Object lock=new Object();CountDownLatch waiting=new CountDownLatch(1);
        Thread blocked=new Thread(()->{waiting.countDown();synchronized(lock){System.out.println("释放锁后工作线程继续。");}},"lab-lock-waiter");
        synchronized(lock) {
            blocked.start();waiting.await(5,TimeUnit.SECONDS);
            long deadline=System.nanoTime()+TimeUnit.SECONDS.toNanos(2);
            while(blocked.getState()!=Thread.State.BLOCKED&&System.nanoTime()<deadline)Thread.onSpinWait();
            var info=bean.getThreadInfo(blocked.getId());
            LabSupport.equal(Thread.State.BLOCKED,blocked.getState());System.out.println("阻塞线程="+info.getThreadName()+"，持锁者="+info.getLockOwnerName());
        }
        blocked.join(5000);LabSupport.check(!blocked.isAlive(),"阻塞线程必须退出");
        System.out.println("Linux top -H的线程TID转十六进制后匹配jstack nid；Thread.getId()不是操作系统TID。");
    }
}
