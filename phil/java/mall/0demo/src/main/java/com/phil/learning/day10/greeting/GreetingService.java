package com.phil.learning.day10.greeting;

/** starter 提供的业务能力，调用方只需要注入，不需要自己 new。 */
public class GreetingService {
    private final String prefix;
    public GreetingService(String prefix) { this.prefix = prefix; }
    public String greet(String name) { return prefix + "，" + name; }
}
