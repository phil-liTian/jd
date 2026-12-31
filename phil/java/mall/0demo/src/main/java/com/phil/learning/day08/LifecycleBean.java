package com.phil.learning.day08;

import jakarta.annotation.PostConstruct;
import jakarta.annotation.PreDestroy;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

public class LifecycleBean {
    private static final Logger log = LoggerFactory.getLogger(LifecycleBean.class);
    public LifecycleBean() { log.info("生命周期：构造方法"); }
    @PostConstruct
    public void init() { log.info("生命周期：依赖注入完成，PostConstruct 初始化"); }
    @Log("生命周期 Bean 调用")
    public String touch() { return "经过注解切面的真实业务方法"; }
    @PreDestroy
    public void destroy() { log.info("生命周期：PreDestroy 销毁"); }
}
