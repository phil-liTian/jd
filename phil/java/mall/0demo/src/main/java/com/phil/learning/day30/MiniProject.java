package com.phil.learning.day30;

import com.phil.learning.labs.*;
import com.phil.learning.day25.Day25Main;
import com.phil.learning.day26.GatewayDemo;
import com.sun.net.httpserver.HttpExchange;
import org.redisson.api.*;
import com.alibaba.nacos.api.NacosFactory;
import java.util.*;
import java.util.concurrent.*;
import java.util.concurrent.atomic.AtomicInteger;

/** 网关→订单HTTP服务→Feign用户HTTP服务→事务/outbox→异步通知。 */
public final class MiniProject implements AutoCloseable {
    private final List<AutoCloseable> resources=new ArrayList<>();
    private final String gatewayUrl;
    private final OrderEndpoint orders;
    public MiniProject(boolean live) throws Exception {
        try {
            // 独立HTTP端口，默认同JVM便于断点调试；MiniServiceMain 可拆成独立进程。
            var first=new HttpLab(0,e->user(e,"实例A"));resources.add(first);
            var second=new HttpLab(0,e->user(e,"实例B"));resources.add(second);
            List<String> userUrls=List.of(first.url(),second.url());
            com.alibaba.nacos.api.naming.NamingService naming=null;
            String service="learning-mini-user";
            if(live) {
                Properties p=new Properties();p.put("serverAddr",LabSupport.env("NACOS_ADDR","127.0.0.1:18848"));
                p.put("username",LabSupport.env("NACOS_USERNAME","nacos"));p.put("password",LabSupport.env("NACOS_PASSWORD","nacos"));
                naming=NacosFactory.createNamingService(p);
                var registry=naming;
                resources.add(()->{registry.deregisterInstance(service,"127.0.0.1",java.net.URI.create(first.url()).getPort());registry.deregisterInstance(service,"127.0.0.1",java.net.URI.create(second.url()).getPort());registry.shutDown();});
                for(String url:userUrls)naming.registerInstance(service,"127.0.0.1",java.net.URI.create(url).getPort());
                var found=naming.getAllInstances(service,false);
                userUrls=found.stream().map(i->"http://"+i.getIp()+":"+i.getPort()).toList();
                LabSupport.check(!userUrls.isEmpty(),"Nacos未发现用户实例");
            }
            orders=new OrderEndpoint(live,userUrls);resources.add(orders);
            var orderServer=new HttpLab(0,orders::handle);resources.add(orderServer);
            var gateway=GatewayDemo.start(orderServer.url(),0);resources.add(gateway);
            gatewayUrl="http://127.0.0.1:"+gateway.getEnvironment().getProperty("local.server.port");
        }catch(Exception e){close();throw e;}
    }
    public static void user(HttpExchange e,String instance) throws Exception {
        String trace=e.getRequestHeaders().getFirst("X-Trace-Id");
        System.out.println("用户服务 traceId="+trace+" "+instance);
        if(!e.getRequestURI().getPath().equals("/users/1")){HttpLab.reply(e,404,"用户不存在");return;}
        HttpLab.reply(e,200,"张三@"+instance);
    }
    public String url(){return gatewayUrl;}
    public OrderEndpoint orders(){return orders;}
    @Override public void close() {
        RuntimeException failure=null;
        for(int i=resources.size()-1;i>=0;i--)try{resources.get(i).close();}catch(Exception e){if(failure==null)failure=new IllegalStateException(e);else failure.addSuppressed(e);}
        resources.clear();if(failure!=null)throw failure;
    }
    public static final class OrderEndpoint implements AutoCloseable {
        private final OrderStore store;
        private final Day25Main.UserClient users;
        private final ExecutorService dispatcher=Executors.newSingleThreadExecutor();
        private final RedissonClient redis;
        private KafkaOutbox kafka;
        private final AtomicInteger remoteReads=new AtomicInteger();
        public OrderEndpoint(boolean live,List<String> urls) throws Exception {
            store=new OrderStore(SqlLab.url(live));users=Day25Main.client(urls);redis=live?RedisLab.connect():null;
        }
        public OrderStore store(){return store;}
        public void handle(HttpExchange e) throws Exception {
            String trace=e.getRequestHeaders().getFirst("X-Trace-Id");
            if(trace==null||trace.isBlank())trace=UUID.randomUUID().toString();
            e.getResponseHeaders().set("X-Trace-Id",trace);
            if(!e.getRequestURI().getPath().equals("/api/orders")){HttpLab.reply(e,404,"路径不存在");return;}
            if(!e.getRequestMethod().equals("POST")){HttpLab.reply(e,405,"请使用POST");return;}
            // 学习接口采用 key,userId,amount 三个字段，减少JSON框架干扰。
            String[] fields=new String(e.getRequestBody().readNBytes(1024),java.nio.charset.StandardCharsets.UTF_8).split(",",-1);
            if(fields.length!=3){HttpLab.reply(e,400,"格式：requestKey,userId,amountCents");return;}
            try {
                long userId=Long.parseLong(fields[1]),amount=Long.parseLong(fields[2]);
                if(userId<=0||amount<=0||fields[0].isBlank()){HttpLab.reply(e,400,"参数非法");return;}
                String user;
                if(redis!=null) {
                    RBucket<String> cache=redis.getBucket("learning:mini:user:"+userId);user=cache.get();
                    if(user==null){user=users.get(userId,trace);cache.set(user,java.time.Duration.ofSeconds(30));remoteReads.incrementAndGet();}
                }else{user=users.get(userId,trace);remoteReads.incrementAndGet();}
                var order=store.create(fields[0],userId,amount);
                System.out.println("订单服务 traceId="+trace+" orderId="+order.id()+" user="+user);
                dispatcher.submit(()->{try{dispatch();}catch(Exception error){System.err.println("outbox待重试："+error);}});
                HttpLab.reply(e,200,order.id());
            }catch(NumberFormatException bad){HttpLab.reply(e,400,"数字格式错误");}
            catch(IllegalArgumentException conflict){HttpLab.reply(e,409,conflict.getMessage());}
            catch(feign.FeignException unavailable){HttpLab.reply(e,503,"用户服务不可用");}
        }
        private void dispatch() throws Exception {
            if(redis!=null){if(kafka==null)kafka=new KafkaOutbox();kafka.dispatch(store);}
            else for(var event:store.pending()){store.consume(event);store.markSent(event.id());}
        }
        public void awaitNotifications() throws Exception {
            // 同一单线程队列中的后续任务作为屏障，确保此前发布任务已结束。
            dispatcher.submit(()->{dispatch();return null;}).get(30,TimeUnit.SECONDS);
        }
        @Override public void close() throws Exception {
            dispatcher.shutdown();
            if(!dispatcher.awaitTermination(35,TimeUnit.SECONDS)){dispatcher.shutdownNow();throw new IllegalStateException("通知线程未退出");}
            if(kafka!=null)kafka.close();if(redis!=null)redis.shutdown();
        }
    }
}
