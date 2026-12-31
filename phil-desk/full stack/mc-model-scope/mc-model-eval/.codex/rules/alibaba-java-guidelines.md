# 阿里巴巴 Java 开发手册（泰山版）强制规约

## 命名

- 禁止以 `_` 或 `$` 开头/结尾
- 禁止拼音与英文混合（`getGuiZeList` ❌）
- 禁止不规范缩写（`condi` ❌）
- 抽象类 `Abstract/Base` 开头，异常类 `Exception` 结尾
- 常量全大写下划线分隔：`EXECUTE_COUNT_MAX`
- **POJO 布尔字段禁加 `is` 前缀**（序列化框架解析出错）：`enabled` ✅ `isEnabled` ❌
  > 项目已有历史字段 `isSubmit`，新增不得重蹈

## 常量与魔法值

禁止魔法值直接出现，必须提取为枚举或常量：
```java
// ❌ if (code == 11)  if (status == 1)  update.set("biz_status", 1)
// ✅ if (RISK_CODE.equals(code))  BizStatusEnum.NORMAL.getCode()
```
long/Long 字面量用大写 `L`：`10000L` ✅ `10000l` ❌

## 集合

- foreach 循环禁止 remove/add → 用 `Iterator` 或 `list.removeIf()`
- `Arrays.asList()` 返回列表不可修改 → 需修改时 `new ArrayList<>(Arrays.asList(...))`
- `subList` 不可强转 `ArrayList` → 保持 `List` 类型

## 并发

- 禁止 `new Thread()` / `Executors.newXxx()` → 用 `AsyncUtil`（见 quality-guidelines.md）
- 禁止 `static SimpleDateFormat` → 用 `DateTimeFormatter`（线程安全）或 `DateCumUtils`

## 控制语句

- `switch` 每个 `case` 必须有 `break/return`，必须有 `default`
- `if/else/for/while` 必须使用大括号（即使单行）
- if-else 嵌套 ≤ 3 层，超出用 early return

## 异常

- 可预检查的异常（NPE 等）用判断而非 catch → 用 `Opt` 链式处理
- 禁止用异常做流程控制（禁止 `try { parseInt } catch (NFE) { return false }`）
- `finally` 禁止 `return`（会吞掉异常）
- catch 后必须处理，不能静默丢弃 → 用 `TryUtil.runQuietly`
