package com.phil.learning.day10;

import com.phil.learning.day10.greeting.GreetingService;
import org.springframework.beans.factory.ObjectProvider;
import org.springframework.core.env.Environment;
import org.springframework.web.bind.annotation.*;
import java.util.Map;

@RestController
@RequestMapping("/api/learning/config")
public class AutoConfigurationController {
    private final ObjectProvider<GreetingService> greetings;
    private final Environment environment;
    public AutoConfigurationController(ObjectProvider<GreetingService> greetings, Environment environment) {
        this.greetings = greetings;
        this.environment = environment;
    }
    @GetMapping
    public Map<String, Object> show(@RequestParam(defaultValue = "同学") String name) {
        GreetingService service = greetings.getIfAvailable();
        return Map.of("beanCreated", service != null,
                "message", service == null ? "starter 已关闭" : service.greet(name),
                "configuredPrefix", environment.getProperty("learning.greeting.prefix", "你好"));
    }
}
