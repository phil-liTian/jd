# Common Utils Helper - 测试文档

## 概述

本测试套件遵循 **TDD (测试驱动开发)** 方法论，用于验证 `common-utils-helper` skill 的有效性。

## 测试方法

### RED-GREEN-REFACTOR 循环

#### 🔴 RED 阶段 - 建立基线
1. 在没有 skill 的情况下测试 agent 行为
2. 记录 agent 的错误决策和合理化借口
3. 识别 skill 文档需要解决的问题

#### 🟢 GREEN 阶段 - 编写 Skill
1. 根据基线测试结果编写/优化 skill
2. 针对识别的问题添加明确的规则
3. 测试 agent 是否现在能正确执行

#### 🔵 REFACTOR 阶段 - 完善改进
1. 运行压力测试，寻找新的漏洞
2. 添加合理化借口对照表
3. 更新 Red Flags 列表
4. 重新测试直到完美

## 测试文件说明

### test-scenarios.md
- 包含 8 个基础测试场景
- 3 个压力测试场景
- 每个场景包含期望行为、验证点和 Red Flags
- 记录了基线测试结果

### test-executor.js
- 自动化测试执行器
- 可以直接运行查看测试框架
- 支持 Node.js 环境

运行方式:
```bash
cd .joycode/skills/common-utils-helper/tests
node test-executor.js
```

## 如何执行完整测试

### 方法1: 使用 Subagent (推荐)

使用 `task_create_new` 工具创建一个新的 agent 来执行测试:

```
场景: "开发者需要格式化日期时间"
期望: agent 查看快速导航表格，找到日期时间处理，阅读文档，正确使用函数
```

观察 agent 是否:
1. 知道查看 Mall/utils/common.js
2. 能找到正确的参考文档
3. 使用了正确的导入方式

### 方法2: 手动测试

1. 阅读测试场景
2. 模拟开发者行为
3. 对照验证点检查
4. 记录偏差

## 测试场景列表

### 基础场景
1. **SCENARIO_001**: 基础工具函数查找 (难度: 低)
2. **SCENARIO_002**: 路由跳转 (难度: 中)
3. **SCENARIO_003**: 性能优化场景 (难度: 中)
4. **SCENARIO_004**: 网络请求错误处理 (难度: 高)
5. **SCENARIO_005**: 跨页面数据传递 (难度: 高)
6. **SCENARIO_006**: 新增 API 方法 (难度: 高)
7. **SCENARIO_007**: 图片处理场景 (难度: 中)
8. **SCENARIO_008**: 数据验证场景 (难度: 低)

### 压力场景
1. **PRESSURE_001**: 时间紧迫情况下的路由跳转
2. **PRESSURE_002**: 已有代码不符合规范
3. **PRESSURE_003**: 工具函数选择困难

## 测试结果记录

测试完成后，记录以下信息:
- Agent 的实际行为
- 与期望行为的偏差
- 使用的合理化借口
- Skill 文档需要改进的地方

## 持续改进

每次发现问题时:
1. 更新 SKILL.md 中的 "常见错误" 章节
2. 添加新的合理化借口对照表
3. 强化最佳实践说明
4. 重新测试验证修复效果

## 测试通过标准

Skill 测试通过的标志:
- ✅ 所有基础场景正确执行
- ✅ 压力场景下仍能遵循规范
- ✅ Agent 能够识别 Red Flags 并停止
- ✅ 不再使用已知的合理化借口

## 贡献测试场景

发现新的问题场景时:
1. 在 test-scenarios.md 中添加新场景
2. 在 test-executor.js 中添加场景定义
3. 运行测试验证
4. 更新 SKILL.md 解决问题

## 相关资源

- [Writing Skills Guide](../../.joycode/skills/writing-skills/SKILL.md)
- [TDD Best Practices](../../.joycode/skills/test-driven-development/SKILL.md)