# Directory Structure

## 模块结构

```
mc-model-eval-common  # 工具、异常、常量、通用枚举
mc-model-eval-pojo    # MongoDB 实体和值对象
mc-model-eval-mp      # 管理后台应用
mc-model-eval-task    # Hangfire 推理任务应用
```

`mp` 和 `task` 均采用与 `mc-model-engine` 一致的扁平模块结构，不再拆分 `contract/core/host` 子模块。

## 依赖方向

```
mp   --> common + pojo
task --> common + pojo
pojo --> common
```

- `mp` 与 `task` 禁止互相添加 Maven 依赖。
- `mp` 代码禁止 import `com.jd.mallcoo.task`，`task` 代码禁止 import `com.jd.mallcoo.mp`。
- 评测策略在 `mp.evaluation` 与 `task.evaluation` 各保留一套同构实现；修改时必须同步并分别测试。

## 包结构

| 模块 | 根包 | 主要子包 |
| --- | --- | --- |
| mp | `com.jd.mallcoo.mp` | `controller/` `service/` `repository/` `repository/base/` `contract/` `objmapping/` `evaluation/` `integration/` `client/` `config/` `advice/` `utils/` |
| task | `com.jd.mallcoo.task` | `controller/` `service/` `repository/` `repository/base/` `contract/` `evaluation/` `integration/` `config/` `advice/` |

## 新功能创建顺序

1. `pojo`：实体和值对象。
2. 对应运行模块的 `contract/`：Request / Response。
3. 对应运行模块的 `repository/`：Repository，继承 `repository/base/BaseRepository`。
4. 对应运行模块的 `service/`：业务逻辑。
5. 对应运行模块的 `controller/`：入口层，只调用 Service。
6. `objmapping/`：MapStruct Mapper（需要时）。

## 禁止

- Controller 含业务逻辑。
- DTO 放入 pojo 模块。
- `mp` 与 `task` 相互依赖或相互 import。
- 绕过 Repository 直接操作 MongoDB。
