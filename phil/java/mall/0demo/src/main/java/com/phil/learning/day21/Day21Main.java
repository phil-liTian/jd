package com.phil.learning.day21;

import com.phil.learning.labs.*;
import org.redisson.api.*;
import java.util.*;
import java.util.concurrent.TimeUnit;

/** 锁的 token 边界，以及真实 Redisson 看门狗锁。 */
public class Day21Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(21,"分布式锁与防重复下单");
        if (!LabSupport.live(args)) {
            // 确定性时间线：A 的租约过期，B 取得锁，A 此时不能删除 B 的锁。
            Map<String,String> lock=new HashMap<>(); lock.put("order:1","token-A");
            lock.remove("order:1"); lock.put("order:1","token-B");
            boolean removed=lock.remove("order:1","token-A");
            LabSupport.check(!removed,"过期持有者不得删除新锁");
            System.out.println("A超时后B持锁；A使用自己的token释放失败，B的锁保留。");
            System.out.println("这只是租约模型；Redis必须用Lua原子比较token并删除，见 day21.md。");
            System.out.println("day21 live 使用 Redisson；锁只能控制并发，还需数据库唯一键实现重复请求幂等。");
            return;
        }
        RedissonClient client=RedisLab.connect(); String prefix="learning:day21:"+UUID.randomUUID();
        RLock lock=client.getLock(prefix+":lock"); RMap<String,String> orders=client.getMap(prefix+":orders");
        try {
            for(int i=0;i<2;i++) {
                boolean acquired=lock.tryLock(2,TimeUnit.SECONDS); // 不指定 leaseTime，启用看门狗续期。
                if(!acquired) throw new IllegalStateException("获取锁超时");
                try {
                    // 相同业务请求键重复调用，锁释放后仍然返回已保存的结果。
                    String previous=orders.putIfAbsent("user1:request001","订单001");
                    System.out.println(previous==null?"首次创建订单001":"重复请求返回："+previous);
                    LabSupport.check(lock.remainTimeToLive()>0,"应有正的租约TTL");
                } finally { if(lock.isHeldByCurrentThread()) lock.unlock(); }
            }
            LabSupport.equal(1,orders.size());
        } finally { client.getKeys().deleteByPattern(prefix+"*");client.shutdown(); }
    }
}
