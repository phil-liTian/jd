package com.phil.learning.day03;

import com.phil.learning.day03.spi.GreetingService;
import com.phil.learning.support.DemoSupport;
import java.sql.Driver;
import java.sql.DriverManager;
import java.util.ServiceLoader;

/** ServiceLoader 按服务配置发现实现；迭代时才按需加载和创建提供者。 */
public class SpiDemo {
    public static void main(String[] args) {
        System.out.println("\n=== Day3 SPI 与 JDBC 驱动发现 ===");
        ServiceLoader<GreetingService> services = ServiceLoader.load(GreetingService.class);
        int count = 0;
        for (GreetingService service : services) { // 断点：进入 ServiceLoader 的迭代器。
            System.out.println(service.getClass().getSimpleName() + "：" + service.greet("张三"));
            count++;
        }
        DemoSupport.check(count == 2, "应发现两个提供者；检查 META-INF/services 资源是否复制到 classpath");
        int drivers = 0;
        for (Driver driver : ServiceLoader.load(Driver.class)) {
            System.out.println("JDBC SPI 提供者：" + driver.getClass().getName());
            drivers++;
        }
        System.out.println("JDBC SPI 提供者数：" + drivers + "，已注册驱动数：" + DriverManager.drivers().count());
        System.out.println("驱动数量取决于运行时类路径：仅用 JDK 运行时为 0，Maven/IDEA 加载项目依赖后可发现 H2；本示例未连接数据库。");
    }
}
