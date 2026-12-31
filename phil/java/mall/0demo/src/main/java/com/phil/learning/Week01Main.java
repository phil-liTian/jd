package com.phil.learning;

import com.phil.learning.day01.Day01Main;
import com.phil.learning.day02.Day02Main;
import com.phil.learning.day03.Day03Main;
import com.phil.learning.day04.Day04Main;
import com.phil.learning.day05.Day05Main;
import com.phil.learning.day06.Day06Main;
import com.phil.learning.day07.Day07Main;

/** 第一周全部常规示例；长时间观察和故障实验使用各天的单独入口。 */
public class Week01Main {
    public static void main(String[] args) throws Exception {
        if (args.length != 0) throw new IllegalArgumentException("week1 无主题参数；单独主题请使用 dayN topic");
        String[] all = new String[0];
        Day01Main.main(all);
        Day02Main.main(all);
        Day03Main.main(all);
        Day04Main.main(all);
        Day05Main.main(all);
        Day06Main.main(all);
        Day07Main.main(all);
        System.out.println("\n第一周全部常规示例已完成。");
    }
}
