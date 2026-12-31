package com.jd.mallcoo.common.utils;

import org.apache.commons.lang3.tuple.Pair;
import org.apache.commons.lang3.tuple.Triple;
import org.springframework.util.Assert;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.util.*;
import java.util.concurrent.CopyOnWriteArrayList;
import java.util.function.Consumer;
import java.util.function.Function;
import java.util.function.Predicate;
import java.util.stream.Collectors;

/**
 * 实体工具类。
 *
 * @author zhangzhiyang
 * @date 2025/03/28
 */
public abstract class BaseEntityUtil {

    private BaseEntityUtil() {
    }

    /**
     * 取得对象去重集合。
     *
     * @param col         包含数据对象的集合。传入null等价于传入空集合。将自动忽略所有null元素。
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <V>         值类型。
     * @return 返回{@code Set}集合，其中value由{@code valueMapper}产生。正常情况下不会返回null。
     */
    public static <T, V> Set<V> toSet(Collection<T> col, Function<T, V> valueMapper) {
        Assert.notNull(valueMapper, "valueMapper");

        Set<V> values = new HashSet<>();
        if (col == null || col.isEmpty()) {
            return values;
        }
        for (T item : col) {
            V value = valueMapper.apply(item);
            if (value != null) {
                values.add(value);
            }
        }
        return values;
    }

    /**
     * 取得对象集合。
     *
     * @param col         包含数据对象的集合。传入null等价于传入空集合。将自动忽略所有null元素。
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <V>         值类型。
     * @return 返回{@code List}集合，其中value由{@code valueMapper}产生。正常情况下不会返回null。
     */
    public static <T, V> List<V> toList(Collection<T> col, Function<T, V> valueMapper) {
        return toList(col, valueMapper, true);
    }

    /**
     * 取得对象集合。
     *
     * @param col         包含数据对象的集合。传入null等价于传入空集合。将自动忽略所有null元素。
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <V>         值类型。
     * @param allowRepeat 是否允许重复。默认true
     * @return 返回{@code List}集合，其中value由{@code valueMapper}产生。正常情况下不会返回null。
     */
    public static <T, V> List<V> toList(Collection<T> col, Function<T, V> valueMapper, boolean allowRepeat) {
        Assert.notNull(valueMapper, "valueMapper");

        List<V> values = new ArrayList<>();
        if (CollectionUtils.isEmpty(col)) {
            return values;
        }

        for (T item : col) {
            V value = valueMapper.apply(item);
            if (value != null) {
                if (!allowRepeat && !values.contains(value)) {
                    values.add(value);
                } else if (allowRepeat) {
                    values.add(value);
                }
            }
        }
        return values;
    }

    /**
     * 对象集合根据字段去重。
     *
     * @param col         包含数据对象的集合。传入null等价于传入空集合。将自动忽略所有null元素。
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <V>         值类型。
     * @return 返回{@code List}集合，其中value由{@code valueMapper}产生。正常情况下不会返回null。
     */
    public static <T, V> List<T> distinctList(Collection<T> col, Function<T, V> valueMapper) {
        return distinctList(col, valueMapper, false);
    }

    /**
     * 对象集合根据字段去重。
     *
     * @param col         包含数据对象的集合。传入null等价于传入空集合。将自动忽略所有null元素。
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <V>         值类型。
     * @param threadSafe  线程安全
     * @return 返回{@code List}集合，其中value由{@code valueMapper}产生。正常情况下不会返回null。
     */
    public static <T, V> List<T> distinctList(Collection<T> col, Function<T, V> valueMapper, boolean threadSafe) {
        Assert.notNull(valueMapper, "valueMapper");

        List<T> distinctList = threadSafe ? new CopyOnWriteArrayList<>() : new ArrayList<>();
        if (CollectionUtils.isEmpty(col)) {
            return distinctList;
        }

        List<V> values = threadSafe ? new CopyOnWriteArrayList<>() : new ArrayList<>();
        for (T item : col) {
            V value = valueMapper.apply(item);
            if (value != null) {
                if (!values.contains(value)) {
                    values.add(value);
                    distinctList.add(item);
                }
            }
        }
        return distinctList;
    }

    /**
     * 取得对象映射表。
     *
     * @param col       数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param keyMapper 映射表键Mapper。禁止传入null。
     * @param <T>       对象类型。
     * @param <K>       映射表键类型。
     * @return 返回映射表，其中key由{@code keyMapper}产生，value为对应的对象，不包含未找到的数据。正常情况下不会返回null。
     * @throws IllegalArgumentException 当参数keyMapper为null时抛出。<br>
     */
    public static <T, K> Map<K, T> toMap(Collection<T> col, Function<T, K> keyMapper) {
        return toMap(col, keyMapper, item -> item);
    }

    /**
     * 取得对象映射表。
     *
     * @param col         数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param keyMapper   映射表键Mapper。禁止传入null。
     * @param valueMapper 映射表值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <K>         映射表键类型。
     * @param <V>         映射表值类型。
     * @return 返回映射表，其中key由{@code keyMapper}产生，value由{@code valueMapper}产生，不包含未找到的数据。正常情况下不会返回null。
     * @throws IllegalArgumentException 当参数keyMapper为null时抛出。<br>
     *                                  当参数valueMapper为null时抛出。<br>
     */
    public static <T, K, V> Map<K, V> toMap(Collection<T> col, Function<T, K> keyMapper,
                                            Function<T, V> valueMapper) {
        Assert.notNull(keyMapper, "keyMapper");
        Assert.notNull(valueMapper, "valueMapper");

        if (col == null || col.isEmpty()) {
            return new HashMap<>(16);
        }

        return col.stream().filter(Objects::nonNull)
                .collect(Collectors.toMap(keyMapper, valueMapper, (t, u) -> u));
    }

    /**
     * 按key分组取第一条。
     *
     * @param col       数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param keyMapper 映射表键Mapper。禁止传入null。
     * @param <T>       对象类型。
     * @param <K>       映射表键类型。
     * @return 返回映射表，key重复时取第一条。正常情况下不会返回null。
     */
    public static <T, K> Map<K, T> toMapFirst(Collection<T> col, Function<T, K> keyMapper) {
        Assert.notNull(keyMapper, "keyMapper");

        if (col == null || col.isEmpty()) {
            return new HashMap<>(16);
        }

        Map<K, T> map = new HashMap<>(col.size() * 2);
        for (T item : col) {
            if (item == null) {
                continue;
            }
            K key = keyMapper.apply(item);
            if (key != null && !map.containsKey(key)) {
                map.put(key, item);
            }
        }
        return map;
    }

    /**
     * 过滤对象并取得对象集合。
     *
     * @param col       包含数据对象的集合。传入null等价于传入空集合。将自动忽略所有null元素。
     * @param predicate 过滤条件
     * @param <V>       对象类型。
     * @return 返回{@code List}集合，其中value由{@code valueMapper}产生。正常情况下不会返回null。
     */
    public static <V> List<V> toFilterList(Collection<V> col, Predicate<? super V> predicate) {
        return toFilterList(col, predicate, item -> item);
    }

    /**
     * 过滤对象并取得对象集合。
     *
     * @param col         包含数据对象的集合。传入null等价于传入空集合。将自动忽略所有null元素。
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <V>         值类型。
     * @return 返回{@code List}集合，其中value由{@code valueMapper}产生。正常情况下不会返回null。
     */
    public static <T, V> List<V> toFilterList(Collection<T> col, Predicate<? super T> predicate,
                                              Function<T, V> valueMapper) {
        Assert.notNull(predicate, "predicate");
        Assert.notNull(valueMapper, "valueMapper");

        List<V> values = new ArrayList<>();
        if (CollectionUtils.isEmpty(col)) {
            return values;
        }

        return col.stream().filter(predicate).map(valueMapper).collect(Collectors.toList());
    }

    /**
     * 数据对象集合中收集两个值list
     *
     * @param col          数据对象集合。传入null等价于传入空集合。
     * @param valueMapper1 值Mapper1。禁止传入null。
     * @param valueMapper2 值Mapper2。禁止传入null。
     * @param <T>          对象类型。
     * @param <V>          值Mapper1类型。
     * @param <S>          值Mapper2类型。
     * @return 返回两个值list
     */
    public static <T, V, S> Pair<List<V>, List<S>> toPairList(Collection<T> col, Function<T, V> valueMapper1, Function<T, S> valueMapper2) {
        Assert.notNull(valueMapper1, "valueMapper1");
        Assert.notNull(valueMapper2, "valueMapper2");
        List<V> values1 = new ArrayList<>();
        List<S> values2 = new ArrayList<>();
        if (CollectionUtils.isEmpty(col)) {
            return Pair.of(values1, values2);
        }
        for (T item : col) {
            V value1 = valueMapper1.apply(item);
            S value2 = valueMapper2.apply(item);
            if (value1 != null) {
                values1.add(value1);
            }
            if (value2 != null) {
                values2.add(value2);
            }
        }
        return Pair.of(values1, values2);
    }

    /**
     * 数据对象集合中收集三个值list
     *
     * @param col          数据对象集合。传入null等价于传入空集合。
     * @param valueMapper1 值Mapper1。禁止传入null。
     * @param valueMapper2 值Mapper2。禁止传入null。
     * @param valueMapper3 值Mapper3。禁止传入null。
     * @param <T>          对象类型。
     * @param <V>          值Mapper1类型。
     * @param <S>          值Mapper2类型。
     * @param <R>          值Mapper3类型。
     * @return 返回三个值list
     */
    public static <T, V, S, R> Triple<List<V>, List<S>, List<R>> toTripleList(Collection<T> col,
                                                                              Function<T, V> valueMapper1,
                                                                              Function<T, S> valueMapper2,
                                                                              Function<T, R> valueMapper3) {
        Assert.notNull(valueMapper1, "valueMapper1");
        Assert.notNull(valueMapper2, "valueMapper2");
        Assert.notNull(valueMapper3, "valueMapper3");
        List<V> values1 = new ArrayList<>();
        List<S> values2 = new ArrayList<>();
        List<R> values3 = new ArrayList<>();
        if (CollectionUtils.isEmpty(col)) {
            return Triple.of(values1, values2, values3);
        }
        for (T item : col) {
            V value1 = valueMapper1.apply(item);
            S value2 = valueMapper2.apply(item);
            R value3 = valueMapper3.apply(item);
            if (value1 != null) {
                values1.add(value1);
            }
            if (value2 != null) {
                values2.add(value2);
            }
            if (value3 != null) {
                values3.add(value3);
            }
        }
        return Triple.of(values1, values2, values3);
    }

    /**
     * 过滤对象取得对象去重集合。
     *
     * @param col         包含数据对象的集合。传入null等价于传入空集合。将自动忽略所有null元素。
     * @param predicate   过滤条件
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <V>         值类型。
     * @return 返回{@code Set}集合，其中value由{@code valueMapper}产生。正常情况下不会返回null。
     */
    public static <T, V> Set<V> toFilterSet(Collection<T> col, Predicate<? super T> predicate,
                                            Function<T, V> valueMapper) {
        Assert.notNull(predicate, "predicate");
        Assert.notNull(valueMapper, "valueMapper");

        Set<V> values = new HashSet<>();
        if (col == null || col.isEmpty()) {
            return values;
        }
        for (T item : col) {
            if (predicate.test(item)) {
                V value = valueMapper.apply(item);
                if (value != null) {
                    values.add(value);
                }
            }
        }
        return values;
    }

    /**
     * 过滤对象并取得对象映射表。
     *
     * @param col       数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param predicate 过滤条件predicate。禁止传入null。
     * @param keyMapper 映射表键Mapper。禁止传入null。
     * @param <T>       对象类型。
     * @param <K>       映射表键类型。
     * @return 返回映射表，其中key由{@code keyMapper}产生，value由{@code valueMapper}产生，不包含未找到的数据。正常情况下不会返回null。
     * @throws IllegalArgumentException 当参数keyMapper为null时抛出。<br>
     *                                  当参数valueMapper为null时抛出。<br>
     */
    public static <K, T> Map<K, T> toFilterMap(Collection<T> col, Predicate<? super T> predicate,
                                               Function<T, K> keyMapper) {
        Assert.notNull(keyMapper, "keyMapper");
        Assert.notNull(predicate, "predicate");
        return toFilterMap(col, predicate, keyMapper, false);
    }

    /**
     * 过滤对象并取得对象映射表。
     *
     * @param col            数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param predicate      过滤条件predicate。禁止传入null。
     * @param keyMapper      映射表键Mapper。禁止传入null。
     * @param allowRepeatKey 是否允许key重复
     * @param <T>            对象类型。
     * @param <K>            映射表键类型。
     * @return 返回映射表，其中key由{@code keyMapper}产生，value由{@code valueMapper}产生，不包含未找到的数据。正常情况下不会返回null。
     * @throws IllegalArgumentException 当参数keyMapper为null时抛出。<br>
     *                                  当参数valueMapper为null时抛出。<br>
     */
    public static <K, T> Map<K, T> toFilterMap(Collection<T> col, Predicate<? super T> predicate,
                                               Function<T, K> keyMapper, boolean allowRepeatKey) {
        Assert.notNull(keyMapper, "keyMapper");
        Assert.notNull(predicate, "predicate");
        if (col == null || col.isEmpty()) {
            return new HashMap<>(16);
        }
        if (!allowRepeatKey) {
            return col.stream().filter(predicate)
                    .collect(Collectors.toMap(keyMapper, Function.identity()));
        }
        Map<K, T> map = new HashMap<>(10);
        col = toFilterList(col, predicate);
        for (T value : col) {
            map.put(keyMapper.apply(value), value);
        }
        return map;
    }

    /**
     * 过滤对象并取得对象映射表。
     *
     * @param col         数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param predicate   过滤条件predicate。禁止传入null。
     * @param keyMapper   映射表键Mapper。禁止传入null。
     * @param valueMapper 映射表值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <K>         映射表键类型。
     * @param <V>         映射表值类型。
     * @return 返回映射表，其中key由{@code keyMapper}产生，value由{@code valueMapper}产生，不包含未找到的数据。正常情况下不会返回null。
     * @throws IllegalArgumentException 当参数keyMapper为null时抛出。<br>
     *                                  当参数valueMapper为null时抛出。<br>
     */
    public static <T, K, V> Map<K, V> toFilterMap(Collection<T> col, Predicate<? super T> predicate,
                                                  Function<T, K> keyMapper, Function<T, V> valueMapper) {
        Assert.notNull(keyMapper, "keyMapper");
        Assert.notNull(valueMapper, "valueMapper");
        Assert.notNull(predicate, "predicate");

        if (col == null || col.isEmpty()) {
            return new HashMap<>(16);
        }

        return col.stream().filter(predicate)
                .collect(Collectors.toMap(keyMapper, valueMapper, (t, u) -> u));
    }

    /**
     * 根据集合key分组。
     *
     * @param col       数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param keyMapper 分组条件。禁止传入null。
     * @param <T>       对象类型。
     * @param <K>       映射表键类型。
     * @return 返回映射表，其中key由{@code keyMapper}产生，value由{@code valueMapper}产生，不包含未找到的数据。正常情况下不会返回null。
     * @throws IllegalArgumentException 当参数keyMapper为null时抛出。<br>
     *                                  当参数valueMapper为null时抛出。<br>
     */
    public static <T, K> Map<K, List<T>> groupingBy(Collection<T> col, Function<? super T, K> keyMapper) {
        Assert.notNull(keyMapper, "keyMapper");
        return col.stream().collect(Collectors.groupingBy(keyMapper));
    }

    /**
     * 根据集合key分组。
     *
     * @param col         数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param keyMapper   分组条件。禁止传入null。
     * @param valueMapper 映射表值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <K>         映射表键类型。
     * @param <V>         映射表值类型。
     * @return 返回映射表，其中key由{@code keyMapper}产生，value由{@code valueMapper}产生，不包含未找到的数据。正常情况下不会返回null。
     * @throws IllegalArgumentException 当参数keyMapper为null时抛出。<br>
     *                                  当参数valueMapper为null时抛出。<br>
     */
    public static <T, K, V> Map<K, List<V>> groupingBy(Collection<T> col, Function<? super T, K> keyMapper, Function<T, V> valueMapper) {
        Assert.notNull(keyMapper, "keyMapper");
        Map<K, List<T>> collect = col.stream().collect(Collectors.groupingBy(keyMapper));
        Map<K, List<V>> map = new HashMap<>(16);
        collect.forEach((k, v) -> {
            List<V> vList = new ArrayList<>();
            v.forEach(item -> {
                V value = valueMapper.apply(item);
                vList.add(value);
            });
            map.put(k, vList);
        });
        return map;
    }


    /**
     * 根据集合key分组。
     *
     * @param col       数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param predicate 过滤条件predicate。禁止传入null。
     * @param keyMapper 分组条件。禁止传入null。
     * @param <T>       对象类型。
     * @param <K>       映射表键类型。
     * @return 返回映射表，其中key由{@code keyMapper}产生，value由{@code valueMapper}产生，不包含未找到的数据。正常情况下不会返回null。
     * @throws IllegalArgumentException 当参数keyMapper为null时抛出。<br>
     *                                  当参数valueMapper为null时抛出。<br>
     */
    public static <T, K> Map<K, List<T>> groupingByFilter(Collection<T> col, Predicate<? super T> predicate, Function<? super T, K> keyMapper) {
        Assert.notNull(keyMapper, "keyMapper");
        return col.stream().filter(predicate).collect(Collectors.groupingBy(keyMapper));
    }

    /**
     * 根据集合key分组。
     *
     * @param col         数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param predicate   过滤条件predicate。禁止传入null。
     * @param keyMapper   分组条件。禁止传入null。
     * @param valueMapper 映射表值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @param <K>         映射表键类型。
     * @param <V>         映射表值类型。
     * @return 返回映射表，其中key由{@code keyMapper}产生，value由{@code valueMapper}产生，不包含未找到的数据。正常情况下不会返回null。
     * @throws IllegalArgumentException 当参数keyMapper为null时抛出。<br>
     *                                  当参数valueMapper为null时抛出。<br>
     */
    public static <T, K, V> Map<K, List<V>> groupingByFilter(Collection<T> col, Predicate<? super T> predicate, Function<? super T, K> keyMapper, Function<T, V> valueMapper) {
        Assert.notNull(keyMapper, "keyMapper");
        Map<K, List<T>> collect = col.stream().filter(predicate).collect(Collectors.groupingBy(keyMapper));
        Map<K, List<V>> map = new HashMap<>(16);
        collect.forEach((k, v) -> {
            List<V> vList = new ArrayList<>();
            v.forEach(item -> {
                V value = valueMapper.apply(item);
                vList.add(value);
            });
            map.put(k, vList);
        });
        return map;
    }

    /**
     * 集合计算BigDecimal数值总和
     *
     * @param col         数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @return BigDecimal数值总和
     */
    public static <T> BigDecimal rollUpBigDecimal(Collection<T> col, Function<T, BigDecimal> valueMapper) {
        Assert.notNull(valueMapper, "valueMapper");
        BigDecimal total = BigDecimal.ZERO;
        if (CollectionUtils.isEmpty(col)) {
            return total;
        }
        col.removeIf(Objects::isNull);
        for (T item : col) {
            BigDecimal value = valueMapper.apply(item);
            total = total.add(Optional.ofNullable(value).orElse(BigDecimal.ZERO));
        }
        return total;
    }

    /**
     * 集合计算BigDecimal数值总和
     *
     * @param col          数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param valueMapper  值Mapper。禁止传入null。
     * @param valueMapper2 值Mapper2。禁止传入null。
     * @param <T>          对象类型。
     * @return BigDecimal数值总和
     */
    public static <T> BigDecimal rollUpBigDecimal(Collection<T> col, Function<T, BigDecimal> valueMapper, Function<T, Integer> valueMapper2) {
        Assert.notNull(valueMapper, "valueMapper");
        Assert.notNull(valueMapper2, "valueMapper2");
        BigDecimal total = BigDecimal.ZERO;
        if (CollectionUtils.isEmpty(col)) {
            return total;
        }
        col.removeIf(Objects::isNull);
        for (T item : col) {
            BigDecimal value = valueMapper.apply(item);
            Integer count = valueMapper2.apply(item);
            total = total.add(Optional.ofNullable(value).orElse(BigDecimal.ZERO).multiply(BigDecimal.valueOf(count)));
        }
        return total;
    }

    /**
     * 集合计算BigDecimal数值总和
     *
     * @param col         数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param predicate   过滤条件predicate。禁止传入null。
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @return BigDecimal数值总和
     */
    public static <T> BigDecimal rollUpFilterBigDecimal(Collection<T> col, Predicate<? super T> predicate, Function<T, BigDecimal> valueMapper) {
        Assert.notNull(valueMapper, "valueMapper");
        BigDecimal total = BigDecimal.ZERO;
        if (CollectionUtils.isEmpty(col)) {
            return total;
        }
        col.removeIf(Objects::isNull);

        for (T item : col) {
            if (predicate.test(item)) {
                BigDecimal value = valueMapper.apply(item);
                total = total.add(Optional.ofNullable(value).orElse(BigDecimal.ZERO));
            }
        }
        return total;
    }

    /**
     * 集合计算BigDecimal数值总和
     *
     * @param col          数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param valueMapper1 值Mapper。禁止传入null。
     * @param valueMapper2 值Mapper。禁止传入null。
     * @param <T>          对象类型。
     * @return BigDecimal数值总和
     */
    public static <T> BigDecimal rollUpPairBigDecimal(Collection<T> col, Function<T, BigDecimal> valueMapper1, Function<T, BigDecimal> valueMapper2) {
        Assert.notNull(valueMapper1, "valueMapper1");
        Assert.notNull(valueMapper2, "valueMapper2");
        BigDecimal total = BigDecimal.ZERO;
        if (CollectionUtils.isEmpty(col)) {
            return total;
        }
        col.removeIf(Objects::isNull);
        for (T item : col) {
            BigDecimal value1 = valueMapper1.apply(item);
            BigDecimal value2 = valueMapper2.apply(item);
            total = total.add(Optional.ofNullable(value1).orElse(BigDecimal.ZERO).add(Optional.ofNullable(value2).orElse(BigDecimal.ZERO)));
        }
        return total;
    }


    /**
     * 集合计算Integer数值总和
     *
     * @param col         数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @return Integer数值总和
     */
    public static <T> Integer rollUpInteger(Collection<T> col, Function<T, Integer> valueMapper) {
        Assert.notNull(valueMapper, "valueMapper");
        int total = 0;
        if (CollectionUtils.isEmpty(col)) {
            return total;
        }
        col.removeIf(Objects::isNull);
        for (T item : col) {
            Integer value = valueMapper.apply(item);
            total += Optional.ofNullable(value).orElse(0);
        }
        return total;
    }


    /**
     * 集合计算Integer数值总和
     *
     * @param col         数据对象集合。传入null等价于传入空集合。忽略所有null元素。
     * @param predicate   过滤条件predicate。禁止传入null。
     * @param valueMapper 值Mapper。禁止传入null。
     * @param <T>         对象类型。
     * @return Integer数值总和
     */
    public static <T> Integer rollUpFilterInteger(Collection<T> col, Predicate<? super T> predicate, Function<T, Integer> valueMapper) {
        Assert.notNull(valueMapper, "valueMapper");
        int total = 0;
        if (CollectionUtils.isEmpty(col)) {
            return total;
        }
        col.removeIf(Objects::isNull);
        for (T item : col) {
            if (predicate.test(item)) {
                Integer value = valueMapper.apply(item);
                total += Optional.ofNullable(value).orElse(0);
            }
        }
        return total;
    }

    /**
     * 集合中任一元素满足某条件
     *
     * @param col       数据对象集合。传入null等价于传入空集合。
     * @param predicate 过滤条件predicate。禁止传入null。
     * @param <V>       对象类型。
     * @return 是否
     */
    public static <V> boolean anyMatch(Collection<V> col, Predicate<? super V> predicate) {
        Assert.notNull(predicate, "predicate");
        if (CollectionUtils.isEmpty(col)) {
            return false;
        }
        return col.stream().anyMatch(predicate);
    }

    /**
     * 集合中没有元素满足某条件
     *
     * @param col       数据对象集合。传入null等价于传入空集合。
     * @param predicate 过滤条件predicate。禁止传入null。
     * @param <V>       对象类型。
     * @return 是否
     */
    public static <V> boolean noneMatch(Collection<V> col, Predicate<? super V> predicate) {
        Assert.notNull(predicate, "predicate");
        if (CollectionUtils.isEmpty(col)) {
            return false;
        }
        return col.stream().noneMatch(predicate);
    }

    /**
     * 集合中全部元素满足某条件
     *
     * @param col       数据对象集合。传入null等价于传入空集合。
     * @param predicate 过滤条件predicate。禁止传入null。
     * @param <V>       对象类型。
     * @return 是否
     */
    public static <V> boolean allMatch(Collection<V> col, Predicate<? super V> predicate) {
        Assert.notNull(predicate, "predicate");
        if (CollectionUtils.isEmpty(col)) {
            return false;
        }
        return col.stream().allMatch(predicate);
    }

    /**
     * 集合中查找第一个符合条件的元素
     *
     * @param col       数据对象集合。传入null等价于传入空集合。
     * @param predicate 过滤条件predicate。禁止传入null。
     * @param <T>       对象类型。
     * @return 是否
     */
    public static <T> T findFirst(Collection<T> col, Predicate<? super T> predicate) {
        Assert.notNull(predicate, "predicate");
        if (CollectionUtils.isEmpty(col)) {
            return null;
        }
        Optional<T> optional = col.stream().filter(predicate).findFirst();
        return optional.orElse(null);
    }

    /**
     * 集合中查找任意一个符合条件的元素
     *
     * @param col       数据对象集合。传入null等价于传入空集合。
     * @param predicate 过滤条件predicate。禁止传入null。
     * @param <T>       对象类型。
     * @return 是否
     */
    public static <T> T findAny(Collection<T> col, Predicate<? super T> predicate) {
        Assert.notNull(predicate, "predicate");
        if (CollectionUtils.isEmpty(col)) {
            return null;
        }
        Optional<T> optional = col.stream().filter(predicate).findAny();
        return optional.orElse(null);
    }

    /**
     * 对集合进行操作
     *
     * @param col      数据对象集合。传入null等价于传入空集合。
     * @param consumer 消费者
     * @return {@link List}<{@link T}>
     */
    public static <T> List<T> peek(Collection<T> col, Consumer<? super T> consumer) {
        Assert.notNull(consumer, "consumer");
        if (CollectionUtils.isEmpty(col)) {
            return List.of();
        }
        return col.stream().peek(consumer).collect(Collectors.toList());
    }


}
