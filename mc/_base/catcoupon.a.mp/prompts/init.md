请检查 cshtml 文件中以下几类需要清理的代码：
1. **变量写死后覆盖动态值**
   - 模式：`var x = GetDynamicValue(); x = true/false;`
   - 清理为：`var x = true/false;`（删除无意义的动态调用）

2. **ViewBag/ViewData 被写死覆盖**
   - 模式：`bool x = ViewBag.X; x = true/false;`
   - 清理为：`bool x = true/false;`（删除无意义的 ViewBag 读取）

3. **条件永远为 true/false 的 if 块**
   - 模式：`if (condition && false)` 或 `if (condition || true)`
   - 清理：删除整个 if 块或保留有效分支

4. **死代码块**
   - 模式：`@if (false) { ... }` 或 `@if (true && false) { ... }`
   - 清理：直接删除整个块

5. **变量已写死，相关的条件判断无意义**
   - 模式：`var isSuperAdmin = true;` 后使用 `@if (isSuperAdmin) { ... }`
   - 清理：删除 `@if` 条件，保留内容

6. **无用的变量声明**
   - 模式：变量声明后未在任何地方使用
   - 清理：删除整个变量声明行

请先列出所有发现的问题，确认后再执行清理。

##### 删除的语法（直接移除，不留痕迹）
| 原语法 | 操作 |
|--------|------|
| `@* 注释 *@` | 删除注释内容 |
| `@{} 代码块中的 // 注释` | 删除注释内容（保留同行其他代码） |


## 验证
校对清理是否彻底，准确