package com.phil.learning.labs;

import org.apache.kafka.clients.admin.*;
import org.apache.kafka.clients.consumer.*;
import org.apache.kafka.clients.producer.*;
import org.apache.kafka.common.errors.TopicExistsException;
import org.apache.kafka.common.serialization.*;
import java.util.*;
import java.time.Duration;
import java.util.concurrent.*;

/** 单线程调用的教学发布/消费器；确认后标记outbox，数据库提交后提交位点。 */
public final class KafkaOutbox implements AutoCloseable {
    private final KafkaProducer<String,String> producer;
    private final KafkaConsumer<String,String> consumer;
    private final String topic;
    public KafkaOutbox() throws Exception {
        topic=LabSupport.env("KAFKA_TOPIC","learning-mini-orders");
        Properties base=new Properties();base.put("bootstrap.servers",LabSupport.env("KAFKA_BOOTSTRAP","127.0.0.1:19092"));
        base.put("request.timeout.ms","5000");base.put("default.api.timeout.ms","10000");
        try(var admin=AdminClient.create(base)) {
            try{admin.createTopics(List.of(new NewTopic(topic,1,(short)1))).all().get(10,TimeUnit.SECONDS);}
            catch(ExecutionException e){if(!(e.getCause() instanceof TopicExistsException))throw e;}
        }
        Properties p=new Properties();p.putAll(base);p.put("key.serializer",StringSerializer.class.getName());p.put("value.serializer",StringSerializer.class.getName());
        p.put("acks","all");p.put("enable.idempotence","true");p.put("max.block.ms","5000");p.put("delivery.timeout.ms","10000");
        producer=new KafkaProducer<>(p);
        Properties c=new Properties();c.putAll(base);c.put("key.deserializer",StringDeserializer.class.getName());c.put("value.deserializer",StringDeserializer.class.getName());
        c.put("group.id","learning-mini-notice");c.put("enable.auto.commit","false");c.put("auto.offset.reset","earliest");
        consumer=new KafkaConsumer<>(c);consumer.subscribe(List.of(topic));
    }
    public void dispatch(OrderStore store) throws Exception {
        var pending=store.pending();
        Set<String> expected=new HashSet<>();
        for(var e:pending){producer.send(new ProducerRecord<>(topic,e.id(),e.orderId())).get(10,TimeUnit.SECONDS);store.markSent(e.id());expected.add(e.id());}
        long deadline=System.nanoTime()+TimeUnit.SECONDS.toNanos(15);
        do {
            var records=consumer.poll(Duration.ofMillis(500));
            for(var r:records){store.consume(new OrderStore.Event(r.key(),r.value()));expected.remove(r.key());}
            if(!records.isEmpty())consumer.commitSync();
        }while(!expected.isEmpty()&&System.nanoTime()<deadline);
        LabSupport.check(expected.isEmpty(),"消费超时；事件仍在Kafka中，可恢复消费");
    }
    @Override public void close(){consumer.close(Duration.ofSeconds(3));producer.close(Duration.ofSeconds(3));}
}
