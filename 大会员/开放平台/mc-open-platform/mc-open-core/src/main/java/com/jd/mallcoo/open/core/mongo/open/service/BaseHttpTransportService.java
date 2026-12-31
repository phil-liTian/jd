package com.jd.mallcoo.open.core.mongo.open.service;

import com.alibaba.csp.sentinel.Entry;
import com.alibaba.csp.sentinel.SphU;
import com.alibaba.csp.sentinel.Tracer;
import com.alibaba.csp.sentinel.slots.block.BlockException;
import com.alibaba.csp.sentinel.slots.block.RuleConstant;
import com.alibaba.csp.sentinel.slots.block.degrade.DegradeRule;
import com.alibaba.csp.sentinel.slots.block.degrade.DegradeRuleManager;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.contract.openapi.res.entity.HttpResponse;
import com.jd.mallcoo.open.contract.utils.HttpResponseBuilder;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

public abstract class BaseHttpTransportService {

    private static final Logger logger = LoggerFactory.getLogger(BaseHttpTransportService.class);

    // 熔断开关，默认关闭
    @Value("${sentinel.degrade.enabled:false}")
    private boolean degradeEnabled;

    /**
     * 调用后台接口
     * 引入熔断逻辑
     */
    public HttpResponse submit(String url, Map dataMap) {

        HttpResponse httpResponse = null;
        Entry entry = null;
        initRules(url);

        try {
            entry = SphU.entry(url);
            httpResponse = postJson(url, dataMap);
        } catch (BlockException e) {
            // 流控逻辑处理
            httpResponse = HttpResponseBuilder.fail(BizCodeEnum.DEGRADE_RULE_PROTECT);
        } catch (BizException e) {
            // 当使用异常数 /比例来衡量资源是否处于稳定状态时, 需要显示的调用 Tracer.trace(e);
            Tracer.trace(e);
            logger.error("BizException ", e);
            httpResponse = HttpResponseBuilder.fail(e.getCode(),e.getMessage());
        } catch (Exception e) {
            Tracer.trace(e);
            logger.error("Exception ", e);
            httpResponse = HttpResponseBuilder.fail(BizCodeEnum.ERROR);
        } finally {
            if (entry != null) {
                entry.exit();
            }
        }

        return httpResponse;
    }

    protected abstract HttpResponse postJson(String url, Map dataMap);

    /**
     * 初始化流控规则
     */
    private void initRules(String url) {

        if(degradeEnabled){
            // 熔断规则
            List<DegradeRule> degradeRules = new ArrayList<>();
            DegradeRule degradeRule = new DegradeRule();
            // resource 资源名，即规则的作用对象
            degradeRule.setResource(url);
            // grade 熔断策略，支持慢调用比例/异常比例/异常数策略
            degradeRule.setGrade(RuleConstant.DEGRADE_GRADE_EXCEPTION_COUNT);
            // count 慢调用比例模式下为慢调用临界 RT（超出该值计为慢调用）；异常比例/异常数模式下为对应的阈值
            degradeRule.setCount(20);
            // timeWindow 熔断时长，单位为 s
            degradeRule.setTimeWindow(10);
            // statIntervalMs 统计时长（单位为 ms）
            degradeRule.setStatIntervalMs(5000);
            // minRequestAmount 熔断触发的最小请求数，请求数小于该值时即使异常比率超出阈值也不会熔断
            degradeRule.setMinRequestAmount(5);
            degradeRules.add(degradeRule);
            DegradeRuleManager.loadRules(degradeRules);
        }
    }
}
