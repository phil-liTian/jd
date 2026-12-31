package com.phil.learning;

import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;

/** Day8–Day14 的综合 Web 入口，IDEA 中直接 Debug 此 main。 */
// 只扫描 Spring 学习包，自动配置类由 imports 注册，循环依赖实验的内部类不参与扫描。
@SpringBootApplication(scanBasePackages = {
        "com.phil.learning.day08", "com.phil.learning.day09", "com.phil.learning.day10",
        "com.phil.learning.day11", "com.phil.learning.day12", "com.phil.learning.day13"
})
public class Week02Application {
    public static void main(String[] args) {
        SpringApplication.run(Week02Application.class, args);
    }
}
