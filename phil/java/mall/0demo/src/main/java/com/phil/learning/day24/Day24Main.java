package com.phil.learning.day24;

import com.phil.learning.labs.*;
import com.alibaba.nacos.api.NacosFactory;
import com.alibaba.nacos.api.config.listener.Listener;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.cloud.context.config.annotation.RefreshScope;
import org.springframework.context.annotation.*;
import org.springframework.core.env.MapPropertySource;
import java.util.*;
import java.util.concurrent.*;

/** 本地验证 @RefreshScope；live 由 Nacos 配置监听触发刷新并注册两个服务。 */
public class Day24Main {
    public static class Greeting {
        private final String prefix;
        public Greeting(String prefix){this.prefix=prefix;}
        public String value(){return prefix;}
    }
    @Configuration
    public static class ConfigurationDemo {
        @Bean public static org.springframework.cloud.context.scope.refresh.RefreshScope refreshScope(){return new org.springframework.cloud.context.scope.refresh.RefreshScope();}
        @Bean @RefreshScope public Greeting greeting(@Value("${learning.prefix:初始配置}") String prefix){return new Greeting(prefix);}
    }
    public static void main(String[] args) throws Exception {
        LabSupport.title(24,"Nacos 注册发现与配置刷新");
        try(var context=new AnnotationConfigApplicationContext()) {
            Map<String,Object> properties=new ConcurrentHashMap<>(); properties.put("learning.prefix","版本A");
            context.getEnvironment().getPropertySources().addFirst(new MapPropertySource("lab-config",properties));
            context.register(ConfigurationDemo.class);context.refresh();
            Greeting greeting=context.getBean(Greeting.class);
            LabSupport.equal("版本A",greeting.value());
            if(!LabSupport.live(args)) {
                properties.put("learning.prefix","版本B");
                context.getBean(org.springframework.cloud.context.scope.refresh.RefreshScope.class).refreshAll();
                LabSupport.equal("版本B",greeting.value());
                System.out.println("同一个Spring代理刷新后从版本A变为版本B；本次没有连接Nacos。");
            } else live(context,properties,greeting);
        }
    }
    private static void live(AnnotationConfigApplicationContext context,Map<String,Object> values,Greeting greeting) throws Exception {
        Properties p=new Properties();p.put("serverAddr",LabSupport.env("NACOS_ADDR","127.0.0.1:18848"));
        p.put("namespace",LabSupport.env("NACOS_NAMESPACE",""));
        p.put("username",LabSupport.env("NACOS_USERNAME","nacos"));p.put("password",LabSupport.env("NACOS_PASSWORD","nacos"));
        var config=NacosFactory.createConfigService(p);var naming=NacosFactory.createNamingService(p);
        String id="learning-"+UUID.randomUUID()+".properties", group="JAVA_LAB";
        String userService="learning-user-"+UUID.randomUUID(),orderService="learning-order-"+UUID.randomUUID();
        CountDownLatch changed=new CountDownLatch(1);
        Listener listener=new Listener(){
            public Executor getExecutor(){return null;}
            public void receiveConfigInfo(String content){
                try {
                    Properties parsed=new Properties();parsed.load(new java.io.StringReader(content));
                    values.put("learning.prefix",parsed.getProperty("learning.prefix"));
                    context.getBean(org.springframework.cloud.context.scope.refresh.RefreshScope.class).refreshAll();
                    if("版本B".equals(greeting.value()))changed.countDown();
                }catch(Exception e){throw new IllegalStateException(e);}
            }
        };
        try {
            LabSupport.check(config.publishConfig(id,group,"learning.prefix=版本A"),"发布初始配置失败");
            config.addListener(id,group,listener);
            naming.registerInstance(userService,group,"127.0.0.1",18082);
            naming.registerInstance(orderService,group,"127.0.0.1",18083);
            var instances=naming.getAllInstances(userService,group,false);
            LabSupport.check(!instances.isEmpty(),"未发现用户实例");
            LabSupport.check(config.publishConfig(id,group,"learning.prefix=版本B"),"更新配置失败");
            LabSupport.check(changed.await(20,TimeUnit.SECONDS),"配置刷新超时");
            System.out.println("Nacos发现用户与订单服务；配置监听触发RefreshScope，值="+greeting.value());
        } finally {
            config.removeListener(id,group,listener);config.removeConfig(id,group);
            naming.deregisterInstance(userService,group,"127.0.0.1",18082);
            naming.deregisterInstance(orderService,group,"127.0.0.1",18083);
            config.shutDown();naming.shutDown();
        }
    }
}
