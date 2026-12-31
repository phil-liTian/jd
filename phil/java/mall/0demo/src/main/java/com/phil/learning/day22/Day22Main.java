package com.phil.learning.day22;

import com.phil.learning.labs.*;
import org.apache.kafka.clients.admin.*;
import org.apache.kafka.clients.producer.*;
import org.apache.kafka.clients.consumer.*;
import org.apache.kafka.common.serialization.*;
import java.time.Duration;
import java.util.*;
import java.util.concurrent.TimeUnit;

/** 本地持久 outbox/幂等实验；live 用真实 Kafka 发送确认和提交消费位点。 */
public class Day22Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(22,"可靠消息、幂等消费与死信");
        OrderStore store=new OrderStore(SqlLab.url(false));
        store.create("request001",1,1000);
        if(LabSupport.live(args)) { kafka(store); return; }
        OrderStore.Event event=store.pending().get(0);
        // 模拟发布成功后进程在 markSent 前崩溃：重启发布器会再次投递。
        LabSupport.check(store.consume(event),"首次事件应处理");
        LabSupport.check(!store.consume(event),"重复事件应被唯一键拦截");
        store.markSent(event.id());
        LabSupport.equal(1L,store.notices());LabSupport.equal(0,store.pending().size());
        List<String> deadLetters=new ArrayList<>();
        for(int attempt=1;attempt<=3;attempt++) {
            System.out.println("模拟毒消息失败，尝试="+attempt);
            if(attempt==3)deadLetters.add("poison:event001");
        }
        LabSupport.equal(1,deadLetters.size());
        System.out.println("订单与outbox同事务；重复投递只产生1条通知；模拟重试3次后进入死信列表。");
        System.out.println("本地没有Broker；day22 live 使用Kafka，死信生产方案见文档。");
    }
    private static void kafka(OrderStore store) throws Exception {
        String broker=LabSupport.env("KAFKA_BOOTSTRAP","127.0.0.1:19092");
        String topic="learning-orders-"+UUID.randomUUID();
        Properties common=new Properties();common.put("bootstrap.servers",broker);
        common.put("request.timeout.ms","5000");common.put("default.api.timeout.ms","10000");
        try(AdminClient admin=AdminClient.create(common)) {
            admin.createTopics(List.of(new NewTopic(topic,1,(short)1))).all().get(10,TimeUnit.SECONDS);
            try {
                Properties producerProps=new Properties();producerProps.putAll(common);
                producerProps.put("key.serializer",StringSerializer.class.getName());producerProps.put("value.serializer",StringSerializer.class.getName());
                producerProps.put("acks","all");producerProps.put("enable.idempotence","true");producerProps.put("max.block.ms","5000");
                producerProps.put("delivery.timeout.ms","10000");
                OrderStore.Event event=store.pending().get(0);
                try(var producer=new KafkaProducer<String,String>(producerProps)) {
                    for(int i=0;i<2;i++)producer.send(new ProducerRecord<>(topic,event.id(),event.orderId())).get(10,TimeUnit.SECONDS);
                    store.markSent(event.id()); // 必须在Broker确认后标记。
                }
                Properties consumerProps=new Properties();consumerProps.putAll(common);
                consumerProps.put("key.deserializer",StringDeserializer.class.getName());consumerProps.put("value.deserializer",StringDeserializer.class.getName());
                consumerProps.put("group.id","learning-"+UUID.randomUUID());consumerProps.put("auto.offset.reset","earliest");consumerProps.put("enable.auto.commit","false");
                int count=0;long deadline=System.nanoTime()+TimeUnit.SECONDS.toNanos(15);
                try(var consumer=new KafkaConsumer<String,String>(consumerProps)) {
                    consumer.subscribe(List.of(topic));
                    while(count<2&&System.nanoTime()<deadline) {
                        var records=consumer.poll(Duration.ofMillis(500));
                        for(var record:records) {store.consume(new OrderStore.Event(record.key(),record.value()));count++;}
                        if(!records.isEmpty())consumer.commitSync(); // 数据库事务成功后才提交位点。
                    }
                }
                LabSupport.equal(2,count);LabSupport.equal(1L,store.notices());
                System.out.println("Kafka真实收到2条消息；业务唯一事件ID去重后仅1条通知。");
            } finally {admin.deleteTopics(List.of(topic)).all().get(10,TimeUnit.SECONDS);}
        }
    }
}
