package com.phil.learning.day10.greeting;

import org.springframework.boot.context.properties.ConfigurationProperties;

@ConfigurationProperties("learning.greeting")
public class GreetingProperties {
    private String prefix = "你好";
    public String getPrefix() { return prefix; }
    public void setPrefix(String prefix) { this.prefix = prefix; }
}
