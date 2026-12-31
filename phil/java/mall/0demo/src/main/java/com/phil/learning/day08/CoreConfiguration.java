package com.phil.learning.day08;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Scope;
import java.util.UUID;

@Configuration
public class CoreConfiguration {
    @Bean public LifecycleBean lifecycleBean() { return new LifecycleBean(); }
    @Bean public ScopeSample singletonSample() { return new ScopeSample(); }
    @Bean @Scope("prototype") public ScopeSample prototypeSample() { return new ScopeSample(); }
    public record ScopeSample(String id) {
        public ScopeSample() { this(UUID.randomUUID().toString()); }
    }
}
