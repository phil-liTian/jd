package com.jd.mallcoo.datarepair;

import com.jd.mallcoo.datarepair.service.FuncContext;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.Banner;
import org.springframework.boot.CommandLineRunner;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.autoconfigure.data.mongo.MongoDataAutoConfiguration;
import org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;

import java.util.Scanner;

/**
 * CRM数据修复程序
 */
@EnableAspectJAutoProxy(proxyTargetClass = true, exposeProxy = true)
@ComponentScan(basePackages = {"com.jd.mallcoo.*"})
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class})
@ServletComponentScan
public class ServiceInitializer implements CommandLineRunner {
    @Autowired
    private FuncContext funcContext;

    public static void main(String[] args) {
        SpringApplication app = new SpringApplication(ServiceInitializer.class);
        app.setBannerMode(Banner.Mode.OFF);
        app.run(args).close();
    }

    @Override
    public void run(String... arg0) throws Exception {
        System.out.println("程序实际上的入口在这里。");

        dataRepairCore();
    }

    private void dataRepairCore() {
        System.out.println();
        System.out.println("------------------------------");
        System.out.println("0：退出");
        System.out.println("1：修订user历史的logic_id");
        System.out.println("2：修订user_info历史的logic_id");
        System.out.println("3：修订member历史的logic_id");
        System.out.println("10：修订bonus重复数据");
        System.out.println("11：修订user_active重复数据");
        System.out.println();
        System.out.println("请输入数字选择功能，输入完成后回车");
        System.out.println("------------------------------");
        System.out.println();

        Scanner scanner = new Scanner(System.in);
        String inputStr = scanner.next();

        try {
            int type = Integer.parseInt(inputStr);
            funcContext.execute(type);

            if (type != 0) {
                dataRepairCore();
            }
        } catch (NumberFormatException e) {
            System.out.println("输入格式不正确，请输入数字");
            System.out.println("\r\n");
            dataRepairCore();
        }
    }
}
