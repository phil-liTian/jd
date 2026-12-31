//package com.jd.mallcoo.util;
//
//import org.slf4j.Logger;
//import org.slf4j.LoggerFactory;
//import org.springframework.beans.BeanUtils;
//
//import java.util.ArrayList;
//import java.util.List;
//import java.util.function.Supplier;
//
///**
// * 模型转换器
// * 提供对象属性复制和转换功能
// */
//public class ModelConverter {
//
//    private static final Logger logger = LoggerFactory.getLogger(ModelConverter.class);
//
//    /**
//     * 私有构造函数，防止实例化
//     */
//    private ModelConverter() {
//        throw new UnsupportedOperationException("Utility class should not be instantiated");
//    }
//
//    /**
//     * 对象转换（使用Spring的BeanUtils）
//     *
//     * @param source      源对象
//     * @param targetClass 目标类
//     * @param <S>         源类型
//     * @param <T>         目标类型
//     * @return 转换后的目标对象
//     */
//    public static <S, T> T convertObject(S source, Class<T> targetClass) {
//        if (source == null) {
//            return null;
//        }
//        try {
//            T target = targetClass.getDeclaredConstructor().newInstance();
//            BeanUtils.copyProperties(source, target);
//            return target;
//        } catch (Exception e) {
//            logger.error("对象转换失败：" + e.getMessage(), e);
//            throw new RuntimeException("对象转换失败", e);
//        }
//    }
//
//    /**
//     * 对象转换（使用自定义转换器）
//     *
//     * @param source      源对象
//     * @param targetClass 目标类
//     * @param converter   自定义转换逻辑
//     * @param <S>         源类型
//     * @param <T>         目标类型
//     * @return 转换后的目标对象
//     */
//    public static <S, T> T convertObject(S source, Class<T> targetClass, Converter<S, T> converter) {
//        if (source == null) {
//            return null;
//        }
//        try {
//            T target = targetClass.getDeclaredConstructor().newInstance();
//            converter.convert(source, target);
//            return target;
//        } catch (Exception e) {
//            logger.error("对象转换失败：" + e.getMessage(), e);
//            throw new RuntimeException("对象转换失败", e);
//        }
//    }
//
//    /**
//     * 列表转换
//     *
//     * @param sourceList  源列表
//     * @param targetClass 目标类
//     * @param <S>         源类型
//     * @param <T>         目标类型
//     * @return 转换后的目标列表
//     */
//    public static <S, T> List<T> convertList(List<S> sourceList, Class<T> targetClass) {
//        if (sourceList == null || sourceList.isEmpty()) {
//            return new ArrayList<>();
//        }
//        List<T> targetList = new ArrayList<>(sourceList.size());
//        for (S source : sourceList) {
//            T target = convertObject(source, targetClass);
//            if (target != null) {
//                targetList.add(target);
//            }
//        }
//        return targetList;
//    }
//
//    /**
//     * 列表转换（使用自定义转换器）
//     *
//     * @param sourceList 源列表
//     * @param converter  自定义转换逻辑
//     * @param <S>        源类型
//     * @param <T>        目标类型
//     * @return 转换后的目标列表
//     */
//    public static <S, T> List<T> convertList(List<S> sourceList, Converter<S, T> converter) {
//        if (sourceList == null || sourceList.isEmpty()) {
//            return new ArrayList<>();
//        }
//        List<T> targetList = new ArrayList<>(sourceList.size());
//        for (S source : sourceList) {
//            if (source == null) {
//                continue;
//            }
//            try {
//                T target = converter.convert(source);
//                if (target != null) {
//                    targetList.add(target);
//                }
//            } catch (Exception e) {
//                logger.error("列表元素转换失败：" + e.getMessage(), e);
//            }
//        }
//        return targetList;
//    }
//
//    /**
//     * 复制对象属性
//     *
//     * @param source 源对象
//     * @param target 目标对象
//     * @param <S>    源类型
//     * @param <T>    目标类型
//     */
//    public static <S, T> void copyProperties(S source, T target) {
//        if (source == null || target == null) {
//            return;
//        }
//        BeanUtils.copyProperties(source, target);
//    }
//
//    /**
//     * 复制对象属性（忽略指定属性）
//     *
//     * @param source           源对象
//     * @param target           目标对象
//     * @param ignoreProperties 要忽略的属性名
//     * @param <S>              源类型
//     * @param <T>              目标类型
//     */
//    public static <S, T> void copyProperties(S source, T target, String... ignoreProperties) {
//        if (source == null || target == null) {
//            return;
//        }
//        BeanUtils.copyProperties(source, target, ignoreProperties);
//    }
//
//    /**
//     * 创建并填充目标对象
//     *
//     * @param targetSupplier 目标对象提供器
//     * @param source         源对象
//     * @param <T>            目标类型
//     * @return 填充后的目标对象
//     */
//    public static <T> T map(Supplier<T> targetSupplier, Object source) {
//        if (source == null) {
//            return null;
//        }
//        T target = targetSupplier.get();
//        copyProperties(source, target);
//        return target;
//    }
//
//    /**
//     * 转换器接口
//     *
//     * @param <S> 源类型
//     * @param <T> 目标类型
//     */
//    @FunctionalInterface
//    public interface Converter<S, T> {
//        /**
//         * 执行转换
//         *
//         * @param source 源对象
//         * @return 目标对象
//         */
//        T convert(S source);
//
//        /**
//         * 执行转换（带目标对象）
//         *
//         * @param source 源对象
//         * @param target 目标对象
//         */
//        default void convert(S source, T target) {
//            T result = convert(source);
//            if (result != null && target != null) {
//                BeanUtils.copyProperties(result, target);
//            }
//        }
//    }
//}
