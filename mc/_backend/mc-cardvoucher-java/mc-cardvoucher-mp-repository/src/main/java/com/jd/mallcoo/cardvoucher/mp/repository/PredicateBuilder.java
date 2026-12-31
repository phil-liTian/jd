package com.jd.mallcoo.cardvoucher.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;

import java.util.List;

/**
 * PredicateBuilder - 条件构建器工具类
 * 对应 C#: PredicateBuilder (Mc.CardVoucher.MP.Repository)
 *
 * 用于构建动态查询条件
 */
public class PredicateBuilder {

    /**
     * 返回总是为真的条件
     *
     * @param <T> 实体类型
     * @return 总是为真的QueryWrapper
     */
    public static <T> QueryWrapper<T> True() {
        return new QueryWrapper<>();
    }

    /**
     * 返回总是为假的条件
     *
     * @param <T> 实体类型
     * @return 总是为假的QueryWrapper
     */
    public static <T> QueryWrapper<T> False() {
        return new QueryWrapper<T>().eq("_id", null);
    }

    /**
     * 使用OR连接两个条件
     *
     * @param <T> 实体类型
     * @param wrapper1 条件1
     * @param wrapper2 条件2
     * @return 组合后的条件
     */
    public static <T> QueryWrapper<T> Or(QueryWrapper<T> wrapper1, QueryWrapper<T> wrapper2) {
        // TODO(mongo-to-mysql): MyBatis-Plus 不支持直接合并两个 QueryWrapper 的 OR 条件，需在调用处用 lambda 嵌套 wrapper 实现
        QueryWrapper<T> result = new QueryWrapper<>();
        return result;
    }

    /**
     * 使用AND连接两个条件
     *
     * @param <T> 实体类型
     * @param wrapper1 条件1
     * @param wrapper2 条件2
     * @return 组合后的条件
     */
    public static <T> QueryWrapper<T> And(QueryWrapper<T> wrapper1, QueryWrapper<T> wrapper2) {
        // TODO(mongo-to-mysql): MyBatis-Plus 不支持直接合并两个 QueryWrapper 的 AND 条件，需在调用处用 lambda 嵌套 wrapper 实现
        QueryWrapper<T> result = new QueryWrapper<>();
        return result;
    }

    /**
     * 构建条件
     *
     * @param <T> 实体类型
     * @param field 字段名
     * @param value 值
     * @return QueryWrapper
     */
    public static <T> QueryWrapper<T> Eq(String field, Object value) {
        return new QueryWrapper<T>().eq(field, value);
    }

    /**
     * 构建不等于条件
     *
     * @param <T> 实体类型
     * @param field 字段名
     * @param value 值
     * @return QueryWrapper
     */
    public static <T> QueryWrapper<T> Ne(String field, Object value) {
        return new QueryWrapper<T>().ne(field, value);
    }

    /**
     * 构建大于条件
     *
     * @param <T> 实体类型
     * @param field 字段名
     * @param value 值
     * @return QueryWrapper
     */
    public static <T> QueryWrapper<T> Gt(String field, Object value) {
        return new QueryWrapper<T>().gt(field, value);
    }

    /**
     * 构建大于等于条件
     *
     * @param <T> 实体类型
     * @param field 字段名
     * @param value 值
     * @return QueryWrapper
     */
    public static <T> QueryWrapper<T> Gte(String field, Object value) {
        return new QueryWrapper<T>().ge(field, value);
    }

    /**
     * 构建小于条件
     *
     * @param <T> 实体类型
     * @param field 字段名
     * @param value 值
     * @return QueryWrapper
     */
    public static <T> QueryWrapper<T> Lt(String field, Object value) {
        return new QueryWrapper<T>().lt(field, value);
    }

    /**
     * 构建小于等于条件
     *
     * @param <T> 实体类型
     * @param field 字段名
     * @param value 值
     * @return QueryWrapper
     */
    public static <T> QueryWrapper<T> Lte(String field, Object value) {
        return new QueryWrapper<T>().le(field, value);
    }

    /**
     * 构建In条件
     *
     * @param <T> 实体类型
     * @param field 字段名
     * @param values 值集合
     * @return QueryWrapper
     */
    public static <T> QueryWrapper<T> In(String field, List<?> values) {
        return new QueryWrapper<T>().in(field, values);
    }

    /**
     * 构建Like条件
     *
     * @param <T> 实体类型
     * @param field 字段名
     * @param value 值
     * @return QueryWrapper
     */
    public static <T> QueryWrapper<T> Like(String field, String value) {
        return new QueryWrapper<T>().like(field, value);
    }
}
