package com.phil.learning.day08;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.config.BeanPostProcessor;
import org.springframework.stereotype.Component;

/** 只观察学习 Bean；后处理器也可以返回代理，本例保持原对象。 */
@Component
public class LifecycleObserver implements BeanPostProcessor {
    private static final Logger log = LoggerFactory.getLogger(LifecycleObserver.class);
    @Override public Object postProcessBeforeInitialization(Object bean, String beanName) {
        if (bean instanceof LifecycleBean) log.info("BeanPostProcessor 初始化前 bean={}", beanName);
        return bean;
    }
    @Override public Object postProcessAfterInitialization(Object bean, String beanName) {
        if (bean instanceof LifecycleBean) log.info("BeanPostProcessor 初始化后 bean={}", beanName);
        return bean;
    }
}
