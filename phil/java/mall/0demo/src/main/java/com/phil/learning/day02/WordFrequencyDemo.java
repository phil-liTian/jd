package com.phil.learning.day02;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Objects;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/** 用 HashMap 统计英文词频：统一大小写，按字母序列分词，输出按次数降序排序。 */
public class WordFrequencyDemo {
    private static final Pattern WORD = Pattern.compile("[a-z]+");

    public static Map<String, Integer> countWords(String text) {
        Objects.requireNonNull(text, "text 不能为 null");
        Map<String, Integer> counts = new HashMap<>();
        Matcher matcher = WORD.matcher(text.toLowerCase(Locale.ROOT));
        while (matcher.find()) {
            String word = matcher.group();
            counts.merge(word, 1, Integer::sum); // 断点：不存在时放入 1，存在时累加
            // 同等的单线程写法：counts.put(word, counts.getOrDefault(word, 0) + 1);
        }
        return counts;
    }

    public static void main(String[] args) {
        System.out.println("\n=== 02 HashMap 文本词频统计 ===");
        String text = args.length == 0
                ? "Java, java! Redis and MySQL. Java and redis."
                : String.join(" ", args);
        Map<String, Integer> counts = countWords(text);
        System.out.println("原文：" + text);
        List<Map.Entry<String, Integer>> sorted = new ArrayList<>(counts.entrySet());
        sorted.sort(Map.Entry.<String, Integer>comparingByValue().reversed()
                .thenComparing(Map.Entry.comparingByKey()));
        for (Map.Entry<String, Integer> entry : sorted) {
            System.out.println(entry.getKey() + " -> " + entry.getValue());
        }
        if (args.length == 0 && !counts.equals(Map.of("java", 3, "redis", 2, "and", 2, "mysql", 1))) {
            throw new IllegalStateException("词频统计不正确：" + counts);
        }
        if (!countWords(" 123 !!! ").isEmpty()) {
            throw new IllegalStateException("没有英文单词时应返回空 Map");
        }
        System.out.println("仅按英文单词统计；中文分词需要另行定义规则。");
    }

}
