package com.phil.learning.day26;

import com.phil.learning.labs.*;
import com.alibaba.csp.sentinel.*;
import com.alibaba.csp.sentinel.slots.block.*;
import com.alibaba.csp.sentinel.slots.block.flow.*;
import com.alibaba.csp.sentinel.slots.block.degrade.*;
import java.util.*;

public class Day26Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(26,"Sentinel 限流、熔断与 Gateway");
        FlowRule concurrent=new FlowRule("learning-concurrent");concurrent.setGrade(RuleConstant.FLOW_GRADE_THREAD);concurrent.setCount(1);
        FlowRule qps=new FlowRule("learning-gateway");qps.setGrade(RuleConstant.FLOW_GRADE_QPS);qps.setCount(20);
        FlowRuleManager.loadRules(List.of(concurrent,qps));
        try {
            try(var held=SphU.entry("learning-concurrent")) {
                try(var second=SphU.entry("learning-concurrent")){throw new AssertionError("应触发并发限流");}
                catch(BlockException expected){System.out.println("并发阈值1：第二次进入被限流，可返回降级提示。");}
            }
            DegradeRule breaker=new DegradeRule("learning-error");breaker.setGrade(RuleConstant.DEGRADE_GRADE_EXCEPTION_COUNT);
            breaker.setCount(1);breaker.setMinRequestAmount(1);breaker.setTimeWindow(5);breaker.setStatIntervalMs(1000);
            DegradeRuleManager.loadRules(List.of(breaker));
            // Sentinel 1.8.8 的异常数条件是“超过阈值”，阈值1需要两次异常。
            for(int i=0;i<2;i++)try(var entry=SphU.entry("learning-error")){Tracer.traceEntry(new IllegalStateException("模拟下游失败"),entry);}
            try(var entry=SphU.entry("learning-error")){throw new AssertionError("应触发熔断");}
            catch(BlockException expected){System.out.println("异常达到阈值：熔断器打开，后续请求直接降级。");}
            GatewayDemo.main(args);
        } finally {FlowRuleManager.loadRules(List.of());DegradeRuleManager.loadRules(List.of());}
    }
}
