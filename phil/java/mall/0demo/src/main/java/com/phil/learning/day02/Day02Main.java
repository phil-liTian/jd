package com.phil.learning.day02;

/** 第二天总入口：集合框架。每个 Demo 也可以独立运行和调试。 */
public class Day02Main {
    public static void main(String[] args) throws Exception {
        String topic = args.length == 0 ? "all" : args[0];
        switch (topic) {
            case "lists" -> ListComparisonDemo.main(new String[0]);
            case "words" -> WordFrequencyDemo.main(new String[0]);
            case "hashmap" -> HashMapStructureDemo.main(new String[0]);
            case "sets" -> SetAndTreeMapDemo.main(new String[0]);
            case "concurrent" -> ConcurrentCountingDemo.main(new String[0]);
            case "all" -> {
                ListComparisonDemo.main(new String[0]);
                WordFrequencyDemo.main(new String[0]);
                HashMapStructureDemo.main(new String[0]);
                SetAndTreeMapDemo.main(new String[0]);
                ConcurrentCountingDemo.main(new String[0]);
            }
            default -> throw new IllegalArgumentException(
                    "未知主题：" + topic + "，可选 all / lists / words / hashmap / sets / concurrent");
        }
    }
}
