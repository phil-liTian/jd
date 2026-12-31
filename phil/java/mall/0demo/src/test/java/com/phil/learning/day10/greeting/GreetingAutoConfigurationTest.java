package com.phil.learning.day10.greeting;

import org.junit.jupiter.api.Test;
import org.springframework.boot.autoconfigure.AutoConfigurations;
import org.springframework.boot.test.context.runner.ApplicationContextRunner;
import static org.assertj.core.api.Assertions.assertThat;

class GreetingAutoConfigurationTest {
    private final ApplicationContextRunner runner = new ApplicationContextRunner()
            .withConfiguration(AutoConfigurations.of(GreetingAutoConfiguration.class));
    @Test void defaultBeanIsCreated() {
        runner.run(context -> assertThat(context.getBean(GreetingService.class).greet("同学")).isEqualTo("你好，同学"));
    }
    @Test void propertyChangesPrefix() {
        runner.withPropertyValues("learning.greeting.prefix=Hello")
                .run(context -> assertThat(context.getBean(GreetingService.class).greet("Java")).isEqualTo("Hello，Java"));
    }
    @Test void disabledPropertyRemovesBean() {
        runner.withPropertyValues("learning.greeting.enabled=false")
                .run(context -> assertThat(context).doesNotHaveBean(GreetingService.class));
    }
    @Test void userBeanTakesPrecedence() {
        runner.withBean(GreetingService.class, () -> new GreetingService("自定义"))
                .run(context -> {
                    assertThat(context).hasSingleBean(GreetingService.class);
                    assertThat(context.getBean(GreetingService.class).greet("Java")).isEqualTo("自定义，Java");
                });
    }
}
