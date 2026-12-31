package com.phil.learning.day30;

import com.phil.learning.labs.*;
import java.util.UUID;

public class Day30Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(30,"迷你微服务综合链路");
        boolean live=LabSupport.live(args);
        try(var project=new MiniProject(live)) {
            String url=project.url()+"/api/orders",trace="trace-"+UUID.randomUUID(),key="request-"+UUID.randomUUID();
            long before=project.orders().store().orders(),notices=project.orders().store().notices();
            LabSupport.equal(401,HttpLab.request(url,"POST",key+",1,1000",trace,"invalid").statusCode());
            LabSupport.equal(400,HttpLab.request(url,"POST","invalid",trace,"Bearer learning-token").statusCode());
            var first=HttpLab.request(url,"POST",key+",1,1000",trace,"Bearer learning-token");
            var again=HttpLab.request(url,"POST",key+",1,1000",trace,"Bearer learning-token");
            LabSupport.equal(200,first.statusCode());LabSupport.equal(first.body(),again.body());
            LabSupport.equal(trace,first.headers().firstValue("X-Trace-Id").orElseThrow());
            LabSupport.equal(409,HttpLab.request(url,"POST",key+",1,2000",trace,"Bearer learning-token").statusCode());
            project.orders().awaitNotifications();
            LabSupport.equal(before+1,project.orders().store().orders());LabSupport.equal(notices+1,project.orders().store().notices());
            System.out.println("验证通过：401/400/200/409、重复下单只存1条、异步通知1条、跨服务traceId。");
            System.out.println(live?"实际使用Nacos、Feign、MySQL、Redis、Kafka与Gateway。":"本地使用真实HTTP/Feign/Gateway与H2事务；消息投递为本地执行器，缓存/中间件实验见live模式。");
        }
    }
}
