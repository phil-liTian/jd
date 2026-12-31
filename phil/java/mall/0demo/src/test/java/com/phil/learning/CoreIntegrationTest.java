package com.phil.learning;

import com.phil.learning.day08.*;
import com.phil.learning.day09.*;
import com.phil.learning.day12.UserMapper;
import org.junit.jupiter.api.Test;
import org.springframework.aop.support.AopUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.context.ApplicationContext;
import org.springframework.context.annotation.AnnotationConfigApplicationContext;
import static org.assertj.core.api.Assertions.*;

@SpringBootTest
class CoreIntegrationTest {
    @Autowired ApplicationContext context;
    @Autowired TransferService transfers;
    @Autowired UserMapper users;
    @Test void scopesAndAopProxy() {
        assertThat(context.getBean("singletonSample")).isSameAs(context.getBean("singletonSample"));
        assertThat(context.getBean("prototypeSample")).isNotSameAs(context.getBean("prototypeSample"));
        assertThat(AopUtils.isAopProxy(transfers)).isTrue();
    }
    @Test void settersCanResolveCycleWhenExplicitlyEnabled() {
        try (var local = new AnnotationConfigApplicationContext()) {
            local.getDefaultListableBeanFactory().setAllowCircularReferences(true);
            local.register(CircularDependencyDemo.SetterConfiguration.class);
            local.refresh();
            var a = local.getBean(CircularDependencyDemo.SetterA.class);
            assertThat(a.getB().getA()).isSameAs(a);
        }
    }
    @Test void constructorsStillCannotResolveCycle() {
        try (var local = new AnnotationConfigApplicationContext()) {
            local.getDefaultListableBeanFactory().setAllowCircularReferences(true);
            local.register(CircularDependencyDemo.ConstructorConfiguration.class);
            assertThatThrownBy(local::refresh).isInstanceOf(org.springframework.beans.BeansException.class);
        }
    }
}
