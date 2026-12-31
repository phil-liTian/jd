package com.phil.learning.day26;

import com.phil.learning.labs.*;
import com.alibaba.csp.sentinel.SphU;
import com.alibaba.csp.sentinel.slots.block.BlockException;
import org.springframework.boot.autoconfigure.EnableAutoConfiguration;
import org.springframework.boot.builder.SpringApplicationBuilder;
import org.springframework.context.annotation.*;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.servlet.function.*;
import org.springframework.cloud.gateway.server.mvc.handler.*;
import static org.springframework.cloud.gateway.server.mvc.filter.BeforeFilterFunctions.uri;

/** 独立的 Spring Cloud Gateway Server MVC，鉴权+Sentinel+路由转发。 */
public class GatewayDemo {
    @Configuration
    @EnableAutoConfiguration(excludeName={"org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration","org.mybatis.spring.boot.autoconfigure.MybatisAutoConfiguration"})
    public static class GatewayConfiguration {
        @Bean public org.springframework.web.filter.CorsFilter learningCorsFilter() {
            var cors=new org.springframework.web.cors.CorsConfiguration();
            cors.setAllowedOrigins(java.util.List.of("http://localhost:3000"));
            cors.setAllowedMethods(java.util.List.of("GET","POST","OPTIONS"));
            cors.setAllowedHeaders(java.util.List.of("Authorization","Content-Type","X-Trace-Id"));
            var source=new org.springframework.web.cors.UrlBasedCorsConfigurationSource();
            source.registerCorsConfiguration("/api/**",cors);
            return new org.springframework.web.filter.CorsFilter(source);
        }
        @Bean public RouterFunction<ServerResponse> gatewayRoutes(@Value("${lab.backend}") String backend) {
            var rules=new java.util.ArrayList<>(com.alibaba.csp.sentinel.slots.block.flow.FlowRuleManager.getRules());
            if(rules.stream().noneMatch(r->"learning-gateway".equals(r.getResource()))) {
                var qps=new com.alibaba.csp.sentinel.slots.block.flow.FlowRule("learning-gateway");
                qps.setGrade(com.alibaba.csp.sentinel.slots.block.RuleConstant.FLOW_GRADE_QPS);qps.setCount(20);
                rules.add(qps);com.alibaba.csp.sentinel.slots.block.flow.FlowRuleManager.loadRules(rules);
            }
            return GatewayRouterFunctions.route("learning-orders")
                .route(RequestPredicates.path("/api/**"),HandlerFunctions.http())
                .before(uri(backend))
                .filter((request,next)->{
                    if(!"Bearer learning-token".equals(request.headers().firstHeader("Authorization")))
                        return ServerResponse.status(401).body("未登录");
                    try(var entry=SphU.entry("learning-gateway")) {return next.handle(request);}
                    catch(BlockException e) {return ServerResponse.status(429).body("请求过多");}
                }).build();
        }
    }
    public static org.springframework.context.ConfigurableApplicationContext start(String backend,int port) {
        LabSupport.configureLogs();
        return new SpringApplicationBuilder(GatewayConfiguration.class).run("--server.address="+LabSupport.env("BIND_ADDRESS","127.0.0.1"),"--server.port="+port,
                "--lab.backend="+backend,"--spring.main.banner-mode=off","--spring.cloud.compatibility-verifier.enabled=false");
    }
    public static void main(String[] args) throws Exception {
        try(var backend=new HttpLab(0,e->HttpLab.reply(e,200,"网关已转发："+e.getRequestURI()));var gateway=start(backend.url(),0)) {
            String url="http://127.0.0.1:"+gateway.getEnvironment().getProperty("local.server.port")+"/api/orders";
            LabSupport.equal(401,HttpLab.request(url,"GET",null,"trace-gateway","invalid").statusCode());
            var response=HttpLab.request(url,"GET",null,"trace-gateway","Bearer learning-token");
            LabSupport.equal(200,response.statusCode());System.out.println(response.body());
            var preflight=java.net.http.HttpRequest.newBuilder(java.net.URI.create(url)).timeout(java.time.Duration.ofSeconds(3))
                .header("Origin","http://localhost:3000").header("Access-Control-Request-Method","POST")
                .method("OPTIONS",java.net.http.HttpRequest.BodyPublishers.noBody()).build();
            var cors=java.net.http.HttpClient.newHttpClient().send(preflight,java.net.http.HttpResponse.BodyHandlers.ofString());
            LabSupport.equal(200,cors.statusCode());LabSupport.equal("http://localhost:3000",cors.headers().firstValue("Access-Control-Allow-Origin").orElseThrow());
        }
    }
}
