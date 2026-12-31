package com.phil.learning.day19;

import com.phil.learning.labs.*;
import org.redisson.api.*;
import java.time.Duration;
import java.util.*;

/** 本地集合用于理解用途；live 才会访问真实 Redis 的五种结构。 */
public class Day19Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(19, "Redis 五种结构与 TTL");
        if (!LabSupport.live(args)) {
            System.out.println("本地用途对照：String→验证码，Hash→用户字段，List→列表，Set→去重，ZSet→排行榜。");
            Map<String,Integer> scores=Map.of("张三",90,"李四",100,"王五",80);
            scores.entrySet().stream().sorted(Map.Entry.<String,Integer>comparingByValue().reversed()).forEach(System.out::println);
            System.out.println("这段是 Java 集合演示；运行 day19 live 访问 Redis，观察 TTL 与真实数据结构。");
            return;
        }
        RedissonClient client=RedisLab.connect(); String prefix="learning:day19:"+UUID.randomUUID()+":";
        try {
            RBucket<String> code=client.getBucket(prefix+"code"); code.set("123456", Duration.ofSeconds(30));
            RMap<String,String> user=client.getMap(prefix+"user"); user.putAll(Map.of("name","张三","city","北京"));
            RList<String> queue=client.getList(prefix+"queue"); queue.addAll(List.of("订单001","订单002"));
            RSet<String> tags=client.getSet(prefix+"tags"); tags.add("Java"); tags.add("Java");
            RScoredSortedSet<String> rank=client.getScoredSortedSet(prefix+"rank"); rank.add(90,"张三"); rank.add(100,"李四");
            System.out.println("String="+code.get()+"，剩余TTL="+code.remainTimeToLive()+"ms");
            System.out.println("Hash="+user.readAllMap()+"，List="+queue.readAll()+"，Set="+tags.readAll());
            System.out.println("ZSet倒序="+rank.valueRangeReversed(0,9));
            LabSupport.equal(1,tags.size()); LabSupport.equal("李四",rank.last());
            // 设置淘汰/持久化策略见 compose 的 Redis 启动参数；本例不修改服务器全局配置。
        } finally { client.getKeys().deleteByPattern(prefix+"*"); client.shutdown(); }
    }
}
