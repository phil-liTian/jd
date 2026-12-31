package com.jd.mallcoo.crm.mp.test;

import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.common.sequence.IdTypeEnum;
import com.jd.mallcoo.crm.mp.service.MemberService;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import java.util.concurrent.ArrayBlockingQueue;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;

import static org.junit.Assert.assertTrue;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class RunableATest implements Runnable {



    @Autowired
    private MemberService memberService;

    private Long memberPoolId;

    @Override
    public void run()
    {
        try {
            //等待5s，让所有的线程初始化完成
            Thread.sleep(5000);
            memberService.getCardNo(12,memberPoolId);
        }
        catch (Exception exception)
        {
            String tt="";
        }

    }

    /**
     * 高并发 金额增加-扣减测试
     * @throws Exception
     */
    @Test
    public void concurrencyTest()  throws Exception
    {
        for (Long i=734L;i<=834L;i++) {
            this.memberPoolId=i;
            concurrent(300);
        }
    }

    private void concurrent(int threadNum) throws Exception{
        CountDownLatch gate= new CountDownLatch(1);
        CountDownLatch end= new CountDownLatch(threadNum);
        for (int i = 0; i <threadNum ; i++) {
            new Thread(()->{
                try {//所有的线程会卡到这里
                    gate.await();
                    run();
                } catch (InterruptedException e) {
                    e.printStackTrace();
                } finally {
                    end.countDown();
                }
            }).start();
        }
        long beginTime = System.currentTimeMillis();
        //等待15s，让所有的线程初始化完成
        Thread.sleep(15000);
        //所有的线程同时争夺资源
        gate.countDown();
        try {
            end.await();
        } catch (InterruptedException e) {
            e.printStackTrace();
        }finally {
            long endTime = System.currentTimeMillis();
            System.out.println("所有线程执行结束时间："+(endTime-beginTime));
        }
    }

}
