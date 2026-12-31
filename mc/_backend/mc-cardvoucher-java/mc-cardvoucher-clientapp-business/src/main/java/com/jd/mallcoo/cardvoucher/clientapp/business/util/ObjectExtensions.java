package com.jd.mallcoo.cardvoucher.clientapp.business.util;

import java.util.*;
import java.util.function.Function;

/**
 * 对象扩展工具类
 * 
 * @author System
 * @since 1.0.0
 */
public class ObjectExtensions {

    /**
     * 根据指定键选择器对集合进行去重
     * 
     * <p>类似于 C# 的 LINQ DistinctBy 方法，根据指定的键选择器对集合中的元素进行去重，
     * 保留每个唯一键的第一个元素。</p>
     * 
     * <p><b>示例用法：</b></p>
     * <pre>
     * List&lt;User&gt; users = Arrays.asList(
     *     new User("1", "张三"),
     *     new User("2", "李四"),
     *     new User("1", "张三2")  // 重复 ID
     * );
     * 
     * List&lt;User&gt; distinctUsers = ObjectExtensions.toDistinctBy(
     *     users, 
     *     User::getId
     * );
     * // 结果：只保留前两个 User（ID "1" 和 "2"）
     * </pre>
     *
     * @param source      源集合，不允许为 null
     * @param keySelector 键选择器函数，用于提取比较键
     * @param <TSource>   集合元素类型
     * @param <TKey>      键类型
     * @return 去重后的列表
     * @throws NullPointerException 如果 source 或 keySelector 为 null
     */
    public static <TSource, TKey> List<TSource> toDistinctBy(
            List<TSource> source,
            Function<TSource, TKey> keySelector) {
        Objects.requireNonNull(source, "Source collection cannot be null");
        Objects.requireNonNull(keySelector, "Key selector cannot be null");

        Set<TKey> seenKeys = new HashSet<>();
        List<TSource> result = new ArrayList<>();

        for (TSource element : source) {
            TKey key = keySelector.apply(element);
            if (seenKeys.add(key)) {
                result.add(element);
            }
        }

        return result;
    }

    /**
     * 根据指定键选择器对集合进行去重（Stream 风格）
     * 
     * <p>提供 Stream API 风格的接口，方便链式调用。</p>
     *
     * @param source      源集合，不允许为 null
     * @param keySelector 键选择器函数，用于提取比较键
     * @param <TSource>   集合元素类型
     * @param <TKey>      键类型
     * @return 去重后的 Stream
     * @throws NullPointerException 如果 source 或 keySelector 为 null
     */
//    public static <TSource, TKey> List<TSource> distinctBy(
//            Collection<TSource> source,
//            Function<TSource, TKey> keySelector) {
//        return toDistinctBy(source, keySelector);
//    }
}
