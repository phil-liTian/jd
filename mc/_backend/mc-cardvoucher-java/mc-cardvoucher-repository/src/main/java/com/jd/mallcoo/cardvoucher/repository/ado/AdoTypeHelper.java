package com.jd.mallcoo.cardvoucher.repository.ado;

import com.baomidou.mybatisplus.annotation.TableName;
import org.apache.ibatis.annotations.*;
import org.springframework.stereotype.Component;

import java.lang.reflect.Field;
import java.util.Arrays;
import java.util.concurrent.ConcurrentHashMap;

/**
 * ADO 类型帮助类
 */
@Component
public class AdoTypeHelper {

    public static final String EQUAL_COMPARE = "=";
    public static final String LESS_THAN_COMPARE = "<";
    public static final String IN_COMPARE = "in";

    private static final ConcurrentHashMap<Class<?>, String> INSERT_SQL_CACHE = new ConcurrentHashMap<>();
    private static final ConcurrentHashMap<Class<?>, String> UPDATE_SQL_CACHE = new ConcurrentHashMap<>();

    static {
        // 初始化 MyBatis 表名映射器
        // 注意：在 Spring Boot + MyBatis 环境中，通常通过配置文件或注解处理
    }

    /**
     * 获取 MySQL 列名列表
     *
     * @param clazz 实体类
     * @return 列名列表字符串
     */
    public static String getMySqlColumns(Class<?> clazz) {
        return String.join(",", 
                Arrays.stream(getDataProperties(clazz))
                        .map(field -> getMySqlColumnName(field.getName()))
                        .toArray(String[]::new));
    }

    /**
     * 获取 MySQL 列名（带反引号）
     *
     * @param name 字段名
     * @return 带反引号的列名
     */
    public static String getMySqlColumnName(String name) {
        return "`" + name + "`";
    }

    /**
     * 获取 MySQL 参数名（带 @ 符号）
     *
     * @param name 字段名
     * @return 带 @ 符号的参数名
     */
    public static String getMySqlParameterName(String name) {
        return "@" + name;
    }

    /**
     * 获取 MySQL 列名等于值的表达式
     *
     * @param name 字段名
     * @return 列名=值 表达式
     */
    public static String getMySqlColumnNameEqualValue(String name) {
        return getMySqlCondition(name, EQUAL_COMPARE);
    }

    /**
     * 获取 MySQL 条件表达式
     *
     * @param name     字段名
     * @param compare  比较操作符
     * @return 条件表达式
     */
    public static String getMySqlCondition(String name, String compare) {
        return getMySqlColumnName(name) + compare + getMySqlParameterName(name);
    }

    /**
     * 获取根据列名查询的 SQL
     *
     * @param type       实体类型
     * @param byColName  查询列名
     * @param columns    查询列列表
     * @return SQL 语句
     */
    public static String getBySql(Class<?> type, String byColName, String columns) {
        return String.format("select %s from %s where %s", 
                columns, getTableName(type), getMySqlColumnNameEqualValue(byColName));
    }

    /**
     * 获取 IN 查询的 SQL
     *
     * @param type       实体类型
     * @param inColName  IN 列名
     * @param columns    查询列列表
     * @return SQL 语句
     */
    public static String getInSql(Class<?> type, String inColName, String columns) {
        return String.format("select %s from %s where %s", 
                columns, getTableName(type), getMySqlCondition(inColName, IN_COMPARE));
    }

    /**
     * 获取插入 SQL（带缓存）
     *
     * @param type 实体类型
     * @return 插入 SQL 语句
     */
    public static String insertSql(Class<?> type) {
        return INSERT_SQL_CACHE.computeIfAbsent(type, AdoTypeHelper::generateInsertSql);
    }

    /**
     * 获取更新 SQL（带缓存）
     *
     * @param type 实体类型
     * @return 更新 SQL 语句
     */
    public static String updateSql(Class<?> type) {
        return UPDATE_SQL_CACHE.computeIfAbsent(type, AdoTypeHelper::generateUpdateSql);
    }

    /**
     * 生成插入 SQL
     *
     * @param type 实体类型
     * @return 插入 SQL 语句
     */
    private static String generateInsertSql(Class<?> type) {
        Field[] ps = getDataProperties(type);
        String columns = String.join(",", 
                Arrays.stream(ps)
                        .map(field -> getMySqlColumnName(field.getName()))
                        .toArray(String[]::new));
        String values = String.join(",", 
                Arrays.stream(ps)
                        .map(field -> getMySqlParameterName(field.getName()))
                        .toArray(String[]::new));
        return String.format("insert into %s (%s) values (%s);", getTableName(type), columns, values);
    }

    /**
     * 生成更新 SQL
     *
     * @param type 实体类型
     * @return 更新 SQL 语句
     */
    private static String generateUpdateSql(Class<?> type) {
        Field[] ps = getDataProperties(type);
        Field idField = Arrays.stream(ps)
                .filter(field -> field.getName().equalsIgnoreCase("id"))
                .findFirst()
                .orElseThrow(() -> new RuntimeException("No id field found in " + type.getName()));
        Field[] psExcludeId = Arrays.stream(ps)
                .filter(field -> !field.equals(idField))
                .toArray(Field[]::new);
        
        String setClause = String.join(",", 
                Arrays.stream(psExcludeId)
                        .map(field -> getMySqlColumnNameEqualValue(field.getName()))
                        .toArray(String[]::new));
        
        return String.format("update %s set %s where %s", 
                getTableName(type), setClause, getMySqlColumnNameEqualValue(idField.getName()));
    }

    /**
     * 获取表名
     *
     * @param type 实体类型
     * @return 表名（小写）
     */
    public static String getTableName(Class<?> type) {
        // 检查是否有 @TableName 注解
        TableName tableAnnotation = type.getAnnotation(TableName.class);
        if (tableAnnotation != null && !tableAnnotation.value().isEmpty()) {
            return "`" + tableAnnotation.value() + "`";
        }
        return "`" + type.getSimpleName().toLowerCase() + "`";
    }

    /**
     * 获取数据属性（字段）
     *
     * @param type 实体类型
     * @return 字段数组
     */
    private static Field[] getDataProperties(Class<?> type) {
        return Arrays.stream(type.getDeclaredFields())
                .filter(field -> !field.isSynthetic())
                .filter(field -> !java.lang.reflect.Modifier.isStatic(field.getModifiers()))
                .toArray(Field[]::new);
    }
}
