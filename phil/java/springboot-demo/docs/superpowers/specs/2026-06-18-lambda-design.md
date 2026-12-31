# Lambda & 函数式接口示例 设计文档

**日期**：2026-06-18  
**状态**：待实现

## 目标

在现有 Spring Boot demo 项目中新增一个独立模块，演示 Java Lambda 表达式和函数式接口的用法。分为两个维度：
1. 纯基础语法演示（`java.util.function` 包中的核心接口）
2. 结合 Employee 业务数据，用 Stream API 做实际聚合操作

## 文件结构

新增以下文件，不修改任何现有文件：

```
src/main/java/com/example/demo/
  controller/
    LambdaBasicController.java
    LambdaStreamController.java
  service/
    LambdaDemoService.java
  service/impl/
    LambdaDemoServiceImpl.java
```

## 路由设计

- 基础演示：`/api/lambda/basic/*`
- Stream 业务演示：`/api/lambda/stream/*`

## 基础接口（LambdaBasicController）

| 接口 | 函数式接口 | 演示内容 |
|------|-----------|---------|
| `GET /api/lambda/basic/function` | `Function<T,R>` | 字符串转大写、链式 `andThen` |
| `GET /api/lambda/basic/predicate` | `Predicate<T>` | 判断、`and` / `or` / `negate` 组合 |
| `GET /api/lambda/basic/consumer` | `Consumer<T>` | 遍历打印、`andThen` 链式消费 |
| `GET /api/lambda/basic/supplier` | `Supplier<T>` | 懒加载生成默认值 |
| `GET /api/lambda/basic/bifunction` | `BiFunction<T,U,R>` | 两个参数合并计算 |
| `GET /api/lambda/basic/comparator` | `Comparator<T>` | 多字段排序、`thenComparing` |

每个接口返回 `Result<Map<String, Object>>`，key 为场景名，value 为结果。

## Stream 业务接口（LambdaStreamController）

测试数据：硬编码于 `LambdaDemoServiceImpl`，覆盖工程、产品、运营三个部门，员工有不同薪资、年龄、技能标签。

| 接口 | Stream 操作 | 演示内容 |
|------|------------|---------|
| `GET /api/lambda/stream/filter` | `filter` + `collect` | 过滤在职员工（status=1）、薪资高于阈值 |
| `GET /api/lambda/stream/map` | `map` + `collect` | 提取员工姓名列表；薪资乘以系数 |
| `GET /api/lambda/stream/group` | `groupingBy` | 按部门分组，返回 `Map<部门, 员工列表>` |
| `GET /api/lambda/stream/stats` | `summarizingDouble` | 各部门平均/最高/最低薪资 |
| `GET /api/lambda/stream/sort` | `sorted` + `Comparator` | 按薪资降序、按部门+薪资多字段排序 |
| `GET /api/lambda/stream/flatmap` | `flatMap` | 将员工技能标签展开去重 |
| `GET /api/lambda/stream/reduce` | `reduce` | 薪资总和、薪资最高员工 |

## 数据模型补充

`LambdaDemoServiceImpl` 内部使用扩展的 Employee 数据（在现有字段基础上增加 `List<String> skills`，仅用于 flatMap 演示，不入库）。

## 依赖与约束

- 零数据库依赖，所有数据硬编码在 ServiceImpl 中
- 不修改任何现有文件
- 统一使用项目现有的 `Result<T>` 响应包装
- 不引入新的第三方依赖
