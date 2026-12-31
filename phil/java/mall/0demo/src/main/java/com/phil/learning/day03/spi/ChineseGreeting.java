package com.phil.learning.day03.spi;

/** classpath SPI 提供者为 public，并具有 public 无参构造方法。 */
public class ChineseGreeting implements GreetingService {
    public ChineseGreeting() { }
    @Override
    public String greet(String name) { return "你好，" + name; }
}
