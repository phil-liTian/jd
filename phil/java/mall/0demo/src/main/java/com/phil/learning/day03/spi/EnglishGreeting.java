package com.phil.learning.day03.spi;

public class EnglishGreeting implements GreetingService {
    public EnglishGreeting() { }
    @Override
    public String greet(String name) { return "Hello, " + name; }
}
