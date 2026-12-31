package com.phil.learning.labs;

import com.phil.learning.day20.CacheAsideDemo;
import com.phil.learning.day23.SnowflakeId;
import com.phil.learning.support.DemoSupport;
import org.junit.jupiter.api.Test;
import java.util.*;
import java.util.concurrent.*;
import java.util.concurrent.atomic.AtomicLong;
import static org.junit.jupiter.api.Assertions.*;

class RemainingMechanismsTest {
    @Test void outboxFailureRollsBackOrder() throws Exception {
        String url=SqlLab.url(false);OrderStore store=new OrderStore(url);
        try(var c=SqlLab.connect(url)){SqlLab.execute(c,"DROP TABLE mini_outbox");}
        assertThrows(java.sql.SQLException.class,()->store.create("request",1,100));
        assertEquals(0,store.orders());assertNull(store.find("request"));
    }
    @Test void concurrentRetriesCreateOneOrderAndOneEvent() throws Exception {
        OrderStore store=new OrderStore(SqlLab.url(false));Set<String> ids=ConcurrentHashMap.newKeySet();
        DemoSupport.runWorkers(8,index->ids.add(store.create("same",1,100).id()));
        assertEquals(1,ids.size());assertEquals(1,store.orders());assertEquals(1,store.pending().size());
        assertThrows(IllegalArgumentException.class,()->store.create("same",2,100));
    }
    @Test void duplicateEventsHaveOneTransactionalEffect() throws Exception {
        OrderStore store=new OrderStore(SqlLab.url(false));store.create("request",1,100);
        var event=store.pending().get(0);
        DemoSupport.runWorkers(8,index->store.consume(event));
        assertEquals(1,store.notices());
    }
    @Test void cacheRefreshesExpiredMissingValuesAndUpdatedProducts() throws Exception {
        AtomicLong now=new AtomicLong(1000);CacheAsideDemo cache=new CacheAsideDemo(now::get);
        DemoSupport.runWorkers(8,index->assertTrue(cache.get(1).isPresent()));
        assertEquals(1,cache.loads());
        assertTrue(cache.get(99).isEmpty());assertTrue(cache.get(99).isEmpty());assertEquals(2,cache.loads());
        now.addAndGet(101);cache.get(99);assertEquals(3,cache.loads());
        cache.update(new CacheAsideDemo.Product(99,"新商品"));assertEquals("新商品",cache.get(99).orElseThrow().name());
        cache.update(new CacheAsideDemo.Product(1,"新版"));assertEquals("新版",cache.get(1).orElseThrow().name());
    }
    @Test void snowflakeRefusesOverflowAndRollbackAndRecoversNextMillisecond() {
        AtomicLong now=new AtomicLong(SnowflakeId.EPOCH+1000);SnowflakeId ids=new SnowflakeId(7,now::get);
        Set<Long> generated=new HashSet<>();for(int i=0;i<4096;i++)assertTrue(generated.add(ids.next()));
        assertThrows(IllegalStateException.class,ids::next);
        now.incrementAndGet();long next=ids.next();assertTrue(generated.add(next));assertEquals(7,(next>>>12)&1023);
        now.addAndGet(-2);assertThrows(IllegalStateException.class,ids::next);
    }
}
