package com.phil.learning.day27;

import com.phil.learning.labs.*;
import com.phil.learning.day25.Day25Main;
import java.util.*;

/** 跨HTTP服务传递traceId；live 使用 Elasticsearch mapping 与 DSL。 */
public class Day27Main {
    public static final String MAPPING="""
        {"mappings":{"properties":{"orderId":{"type":"keyword"},"status":{"type":"keyword"},"title":{"type":"text"},"amount":{"type":"long"}}}}
        """;
    public static final String QUERY="""
        {"query":{"bool":{"filter":[{"term":{"status":"PAID"}},{"range":{"amount":{"gte":1000}}}],"must":[{"match":{"title":"Java"}}]}}}
        """;
    public static void main(String[] args) throws Exception {
        LabSupport.title(27,"跨服务traceId与Elasticsearch");
        String trace=UUID.randomUUID().toString();
        try(var users=new HttpLab(0,e->{
            String actual=e.getRequestHeaders().getFirst("X-Trace-Id");
            LabSupport.equal(trace,actual);System.out.println("用户服务 traceId="+actual);HttpLab.reply(e,200,"张三");
        })) {
            System.out.println("订单服务 traceId="+trace);
            LabSupport.equal("张三",Day25Main.client(List.of(users.url())).get(1,trace));
        }
        if(!LabSupport.live(args)){System.out.println("Mapping="+MAPPING+"\nDSL="+QUERY);System.out.println("运行 live 创建独立ES索引并查询；HTTP成功不代表分布式追踪采样系统已经配置。");return;}
        String base=LabSupport.env("ES_URL","http://127.0.0.1:19200"),index="learning-orders-"+UUID.randomUUID();
        try {
            request(base+"/"+index,"PUT",MAPPING);
            request(base+"/"+index+"/_doc/1?refresh=true","PUT","{\"orderId\":\"1\",\"status\":\"PAID\",\"title\":\"Java book\",\"amount\":2000}");
            String result=request(base+"/"+index+"/_search","POST",QUERY);
            LabSupport.check(result.contains("Java book"),"应命中订单文档");System.out.println(result);
        } finally {request(base+"/"+index,"DELETE",null);}
    }
    private static String request(String url,String method,String json) throws Exception {
        var b=java.net.http.HttpRequest.newBuilder(java.net.URI.create(url)).timeout(java.time.Duration.ofSeconds(5)).header("Content-Type","application/json");
        b.method(method,json==null?java.net.http.HttpRequest.BodyPublishers.noBody():java.net.http.HttpRequest.BodyPublishers.ofString(json));
        var r=java.net.http.HttpClient.newHttpClient().send(b.build(),java.net.http.HttpResponse.BodyHandlers.ofString());
        LabSupport.check(r.statusCode()<300,"ES请求失败："+r.statusCode()+" "+r.body());return r.body();
    }
}
