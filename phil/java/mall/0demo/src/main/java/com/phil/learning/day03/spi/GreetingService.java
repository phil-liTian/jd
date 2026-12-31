package com.phil.learning.day03.spi;

/** SPI 服务契约：调用者依赖接口，由服务配置发现具体实现。 */
public interface GreetingService {
    String greet(String name);
}
