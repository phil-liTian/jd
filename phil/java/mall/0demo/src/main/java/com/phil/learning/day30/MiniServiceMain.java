package com.phil.learning.day30;

import com.phil.learning.labs.*;
import com.phil.learning.day26.GatewayDemo;
import java.util.*;
import java.util.concurrent.*;

/** 分进程/容器入口：user、order、gateway；依赖地址由环境变量指定。 */
public class MiniServiceMain {
    public static void main(String[] args) throws Exception {
        String role=args.length==0?"user":args[0];int port=Integer.parseInt(LabSupport.env("PORT","8080"));
        AutoCloseable resource;
        switch(role) {
            case "user" -> resource=new HttpLab(port,e->MiniProject.user(e,"独立用户服务"));
            case "order" -> {
                var endpoint=new MiniProject.OrderEndpoint("live".equals(LabSupport.env("LAB_MODE","local")),List.of(LabSupport.env("USER_URL","http://127.0.0.1:18082")));
                var server=new HttpLab(port,endpoint::handle);
                resource=()->{server.close();endpoint.close();};
            }
            case "gateway" -> resource=GatewayDemo.start(LabSupport.env("ORDER_URL","http://127.0.0.1:18083"),port);
            default -> throw new IllegalArgumentException("角色：user / order / gateway");
        }
        Runtime.getRuntime().addShutdownHook(new Thread(()->{try{resource.close();}catch(Exception e){System.err.println(e);}},"mini-shutdown"));
        System.out.println("角色="+role+"，端口="+port);new CountDownLatch(1).await();
    }
}
