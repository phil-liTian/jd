package com.jd.mallcoo.crm.web;

import com.jd.mallcoo.crm.business.BonusBiz;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import java.math.BigDecimal;
import java.util.concurrent.CountDownLatch;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class BonusLtZeroTest implements Runnable {
    @Autowired
    private BonusBiz bonusBiz;


    @Override
    public void run()
    {
        try {
            //等待5s，让所有的线程初始化完成
            //Thread.sleep(5000);

            bonusBiz.updateBonusEntity(92,new BigDecimal(-2),false,1);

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
        bonusBiz.updateBonusEntity(92,new BigDecimal(-2),false,1);

        for (int i=1;i<=2;i++) {
            concurrent(50);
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
