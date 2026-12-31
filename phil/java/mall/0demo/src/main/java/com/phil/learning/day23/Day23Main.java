package com.phil.learning.day23;

import com.phil.learning.labs.*;
import com.phil.learning.support.DemoSupport;
import java.util.*;
import java.util.concurrent.*;
import java.util.concurrent.atomic.*;

public class Day23Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(23,"分布式ID与数据库幂等");
        AtomicLong clock=new AtomicLong(SnowflakeId.EPOCH+1000);
        SnowflakeId ids=new SnowflakeId(1,clock::get);
        Set<Long> values=ConcurrentHashMap.newKeySet();
        DemoSupport.runWorkers(4,index->{for(int i=0;i<500;i++)LabSupport.check(values.add(ids.next()),"ID重复");});
        LabSupport.equal(2000,values.size());
        clock.decrementAndGet();
        try {ids.next();throw new AssertionError("应拒绝时钟回拨");}catch(IllegalStateException expected){System.out.println(expected.getMessage());}
        OrderStore store=new OrderStore(SqlLab.url(false));Set<String> orders=ConcurrentHashMap.newKeySet();
        DemoSupport.runWorkers(4,index->orders.add(store.create("same-key",1,100).id()));
        LabSupport.equal(1,orders.size());LabSupport.equal(1L,store.orders());LabSupport.equal(1,store.pending().size());
        try{store.create("same-key",1,200);throw new AssertionError("应拒绝不同请求参数");}
        catch(IllegalArgumentException expected){System.out.println(expected.getMessage());}
        System.out.println("并发生成2000个唯一ID；4次重复下单只保存1个订单与1个outbox事件。");
    }
}
