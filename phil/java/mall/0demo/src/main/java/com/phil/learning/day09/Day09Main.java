package com.phil.learning.day09;

import com.phil.learning.Week02Application;
import org.springframework.boot.WebApplicationType;
import org.springframework.boot.builder.SpringApplicationBuilder;

/** 不启动 Web，顺序运行九种事务情景。 */
public class Day09Main {
    public static void main(String[] args) throws java.io.IOException {
        try (var context = new SpringApplicationBuilder(Week02Application.class)
                .web(WebApplicationType.NONE).run(args)) {
            TransactionLab lab = context.getBean(TransactionLab.class);
            for (String scenario : new String[]{"success", "rollback", "self-call", "fixed", "checked-default",
                    "checked-rollback", "caught", "required", "requires-new"}) {
                lab.reset();
                System.out.println(lab.run(scenario));
            }
        }
    }
}
