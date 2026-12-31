# Lesson 25: RoutePlan 路由规划实现解析

## 一、整体架构

本课实现了一个 **TaskPlanner + RoutePlan** 的入口路由机制。核心思想是：

> 用户的一句话进入系统后，先生成一个**可校验的结构化路由决策（RoutePlan）**，再根据这个决策分流到不同执行路径（RAG / Tool / Tool+RAG / 高风险 Workflow）。

```
用户消息 → TaskPlanner.plan() → RoutePlan → 分流执行
                                    ├── RAG 知识路径
                                    ├── Tool 工具路径
                                    ├── Tool + RAG 混合路径
                                    └── 高风险售后 Workflow 分流
```

## 二、RoutePlan 数据结构

`RoutePlan` 是一个 Pydantic 模型，包含以下关键字段：

| 字段 | 类型 | 作用 |
|------|------|------|
| `intent` | str | 主意图（如 `product_availability_and_promotion`） |
| `needs_rag` | bool | 是否需要知识检索 |
| `needs_business_tools` | bool | 是否需要业务工具 |
| `required_tools` | list[str] | 本轮允许使用的工具白名单 |
| `confidence` | float | 规划置信度（0~1） |
| `source` | str | 来源：`rules` / `classifier` / `rules_fallback` |
| `risk_level` | str | 风险等级：`low` / `medium` / `high` |
| `requires_workflow` | bool | 是否需要受控工作流（高风险信号） |
| `knowledge_domains` | list[str] | 需要的知识域 |
| `has_realtime_fact` | bool | 是否需要实时业务事实 |
| `fallback_policy` | str | 降级策略 |

## 三、TaskPlanner 核心流程

### 3.1 规则优先 + 模型补充

```python
async def plan(user_message, session_memory, runtime_context):
    # 1. 先用确定性规则生成 RoutePlan
    rule_plan = plan_by_rules(user_message, ...)
    
  # 2. 应用安全约束（高风险覆盖）
    rule_plan = _apply_safety_constraints(user_message, rule_plan)
    
    # 3. 获取工具候选
    candidates = tool_catalog.candidate_summaries(rule_plan)
    
    # 4. 高置信（>= 0.85）直接使用规则结果
    if rule_plan.confidence >= 0.85:
        return _constrain_required_tools(rule_plan, candidates)
    
    # 5. 低置信时才调用轻量分类模型
    model_decision = await _plan_task_with_candidates(user_message, candidates)
    if model_decision and model_decision.confidence >= 0.65:
        return _constrain_required_tools(model_plan, candidates)
    
    # 6. 模型也不行，走规则兜底
    return _constrain_required_tools(fallback_plan, candidates)
```

### 3.2 规则引擎 `plan_by_rules`

规则引擎通过关键词信号匹配，按优先级依次判断：

1. **高风险售后**：带订单号 + 退款/取消/补偿关键词 → `requires_workflow=True`，风险等级 `high`
2. **商品咨询**：商品关键词 + 库存/优惠 → `Tool + RAG` 路由
3. **多域复合**：多个域同时命中 → c，交给模型或澄清
4. **物流查询**：物流关键词 → 纯 Tool 路径
5. **售后政策**：无订单号的售后问题 → 纯 RAG 路径
6. **发票/优惠**：对应关键词 → RAG 或 Tool+RAG
7. **兜底**：无命中 → `confidence=0.45`，`rules_fallback`

信号提取使用 `_route_signals()` 方法，同时收集 product、promotion、realtime、after_sale、logistics、invoice 六个信号，避免第一个关键词命中就退出。

### 3.3 安全约束层 `_apply_safety_constraints`

无论规则还是模型产出的 RoutePlan，都要经过安全约束：

- 如果检测到**带订单号的售后关键词**，或 `risk_level=high`，或 `requires_workflow=True`
- 强制覆盖为高风险路径：`requires_workflow=True`，`required_tools=["after_sale_workflow"]`
- **模型不能把写动作降级成轻路径**

### 3.4 工具白名单收窄 `_constrain_required_tools`

RoutePlan 里的 `required_tools` 必须经过 `ToolCatalog` 白名单过滤：

```python
def _constrain_required_tools(route_plan, candidates):
    allowed = tool_catalog.allowed_required_tools(route_plan.required_tools, candidates)
    # 只保留候选里存在且允许的工具
```

## 四、ToolCatalog 工具目录

工具目录定义了 5 个工具，每个工具有明确的域和风险标记：

| 工具名 | 域 | 允许轻路径 | 风险 |
|--------|-------|------|------|
| `get_order_logistics` | order | ✅ | low |
| `search_products` | product | ✅ | low |
| `get_product_inventory` | product | ✅ | low |
| `get_current_user_coupons` | promotion | ✅ | medium |
| `after_sale_workflow` | after_sale | ❌ | high |

`candidate_summaries()` 根据 RoutePlan 的 intent 和域，只暴露相关的少量工具给模型或执行器。

## 五、低置信时的模型补充

当规则置信度 < 0.85 时，调用轻量分类模型（如 Qwen3-8B）：

1. 把候选工具摘要和用户问题组装成 prompt
2. 模型只输出 JSON 字段（intent、needs_rag、required_tools 等）
3. 模型结果仍要经过：
   - 允许的 intent 白名单过滤
   - 工具白名单收窄
   - 安全约束层覆盖
   - 置信度阈值（>= 0.65）

## 六、执行层路由

Agent 编排层根据 RoutePlan 决定执行路径：

```python
# 高风险 → 不执行，只返回路由信号
if route_plan.requires_workflow:
    return []

# 根据 required_tools 列表逐一执行
if "get_order_logistics" in required_tools: ...
if "search_products" in required_tools: ...
if "get_product_inventory" in required_tools: ...
if "get_current_user_coupons" in required_tools: ...
```

最终回答逻辑：
- 有澄清请求 → 返回澄清问题
- 高风险 → 返回"路由到受控售后路径"
- Tool+RAG → 综合工具事实和知识引用生成回答
- 纯 RAG → 引用知识片段回答
- 无命中 → 普通客服对话兜底

## 七、设计亮点总结

1. **规则优先，模型补充**：高置信场景不调模型，降低成本和漂移风险
2. **结构化可校验**：RoutePlan 是 Pydantic 模型，所有字段有类型和白名单约束
3. **工具面最小化**：每轮只暴露少量候选工具，模型不能开放未知工具
4. **安全约束不可绕过**：高风险动作必须走 workflow，模型无权降级
5. **可观测性**：`PlannerTrace` 记录规则置信度、候选工具、收窄结果和公开原因
6. **复合问题处理**：通过信号收集而非关键词短路，支持同时命中多个域