package com.phil.learning.day20;

import com.phil.learning.labs.*;
import com.phil.learning.support.DemoSupport;
import java.util.*;
import java.util.concurrent.*;
import java.util.concurrent.atomic.*;
import java.util.function.LongSupplier;

/** 本地 Cache-Aside 机制实验：短期空值、同 key 互斥回源、随机 TTL、写后失效。 */
public class CacheAsideDemo {
    public record Product(long id, String name) { }
    private record Entry(Optional<Product> value, long expiresAt) { }
    private final Map<Long,Product> database=new ConcurrentHashMap<>();
    private final Map<Long,Entry> cache=new ConcurrentHashMap<>();
    private final Object[] locks=new Object[32]; // 固定分段，避免移除锁时出现同 key 两把锁。
    private final AtomicInteger loads=new AtomicInteger();
    private final LongSupplier clock;
    public CacheAsideDemo(LongSupplier clock) {
        this.clock=clock; Arrays.setAll(locks, i->new Object());
        database.put(1L,new Product(1,"Java书"));
    }
    public Optional<Product> get(long id) {
        Entry hit=cache.get(id);
        if (hit!=null && hit.expiresAt()>clock.getAsLong()) return hit.value();
        synchronized (locks[Math.floorMod(Long.hashCode(id),locks.length)]) {
            // 等待锁期间可能已有其他线程回源，必须再次检查。
            hit=cache.get(id);
            if (hit!=null && hit.expiresAt()>clock.getAsLong()) return hit.value();
            loads.incrementAndGet();
            Optional<Product> value=Optional.ofNullable(database.get(id));
            long ttl=value.isEmpty()?100:1000+ThreadLocalRandom.current().nextLong(200);
            cache.put(id,new Entry(value,clock.getAsLong()+ttl));
            return value;
        }
    }
    public void update(Product product) {
        synchronized (locks[Math.floorMod(Long.hashCode(product.id()),locks.length)]) {
            database.put(product.id(),product); // 对应实际数据库事务提交成功。
            cache.remove(product.id()); // 再删除缓存；生产环境需处理删除失败与跨进程竞态。
        }
    }
    public int loads() { return loads.get(); }
    public static void main(String[] args) throws Exception {
        LabSupport.title(20,"缓存穿透、击穿、雪崩与 Cache-Aside");
        AtomicLong clock=new AtomicLong(1000);
        CacheAsideDemo demo=new CacheAsideDemo(clock::get);
        DemoSupport.runWorkers(8,index->LabSupport.check(demo.get(1).isPresent(),"商品应存在"));
        LabSupport.equal(1,demo.loads()); System.out.println("8线程访问同一热点：数据库只加载1次。");
        demo.get(99);demo.get(99);LabSupport.equal(2,demo.loads());
        System.out.println("不存在商品：短期缓存空值，重复访问不回源。");
        clock.addAndGet(101);demo.get(99);LabSupport.equal(3,demo.loads());
        demo.update(new Product(1,"新版Java书"));
        LabSupport.equal("新版Java书",demo.get(1).orElseThrow().name());
        System.out.println("写数据库后删除缓存，再读得到新版；正常商品 TTL 加随机值分散过期。");
        System.out.println("本地 Map 和单 JVM 锁演示流程；多实例需 Redis/分布式协调，缓存不是强一致数据库。");
    }
}
