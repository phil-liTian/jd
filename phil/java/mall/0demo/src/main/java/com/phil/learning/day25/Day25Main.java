package com.phil.learning.day25;

import com.phil.learning.labs.*;
import feign.*;
import org.springframework.cloud.client.DefaultServiceInstance;
import org.springframework.cloud.client.ServiceInstance;
import org.springframework.cloud.loadbalancer.core.*;
import reactor.core.publisher.Flux;
import java.util.*;
import java.time.Duration;

/** 真正的 OpenFeign HTTP 调用与 Spring Cloud RoundRobinLoadBalancer。 */
public class Day25Main {
    public interface UserClient {
        @RequestLine("GET /users/{id}") @Headers("X-Trace-Id: {trace}")
        String get(@Param("id") long id,@Param("trace") String trace);
    }
    public static UserClient client(List<String> urls) {
        List<ServiceInstance> instances=new ArrayList<>();
        for(int i=0;i<urls.size();i++) {
            var uri=java.net.URI.create(urls.get(i));
            instances.add(new DefaultServiceInstance("user"+i,"user",uri.getHost(),uri.getPort(),false));
        }
        ServiceInstanceListSupplier supplier=new ServiceInstanceListSupplier(){
            public String getServiceId(){return "user";}
            public Flux<List<ServiceInstance>> get(){return Flux.just(instances);}
        };
        var provider=new org.springframework.beans.factory.ObjectProvider<ServiceInstanceListSupplier>() {
            @Override public ServiceInstanceListSupplier getObject(){return supplier;}
            @Override public ServiceInstanceListSupplier getIfAvailable(){return supplier;}
        };
        var balancer=new RoundRobinLoadBalancer(provider,"user");
        Client delegate=new Client.Default(null,null);
        Client balanced=(request,options)->{
            var response=balancer.choose().block(Duration.ofSeconds(2));
            if(response==null||!response.hasServer())throw new java.io.IOException("没有可用用户实例");
            String suffix=request.url().substring("http://user".length());
            Request actual=Request.create(request.httpMethod(),response.getServer().getUri()+suffix,
                    request.headers(),request.body(),request.charset(),request.requestTemplate());
            return delegate.execute(actual,options);
        };
        return Feign.builder().client(balanced).options(new Request.Options(1000,java.util.concurrent.TimeUnit.MILLISECONDS,1000,java.util.concurrent.TimeUnit.MILLISECONDS,true))
                .retryer(Retryer.NEVER_RETRY).target(UserClient.class,"http://user");
    }
    public static void main(String[] args) throws Exception {
        LabSupport.title(25,"OpenFeign HTTP 与客户端负载均衡");
        try(var first=new HttpLab(0,e->HttpLab.reply(e,200,"用户"+e.getRequestURI().getPath()+"@实例A"));
            var second=new HttpLab(0,e->HttpLab.reply(e,200,"用户"+e.getRequestURI().getPath()+"@实例B"))) {
            UserClient user=client(List.of(first.url(),second.url()));
            Set<String> responses=new HashSet<>();
            for(int i=0;i<4;i++){String result=user.get(1,"trace-feign");responses.add(result);System.out.println(result);}
            LabSupport.equal(2,responses.size());
            try(var broken=new HttpLab(0,e->HttpLab.reply(e,503,"暂时不可用"))) {
                try{client(List.of(broken.url())).get(1,"trace-error");throw new AssertionError("应收到503");}
                catch(FeignException expected){LabSupport.equal(503,expected.status());System.out.println("调用失败503，可在业务边界返回降级数据；默认不自动重试下单。");}
            }
        }
    }
}
