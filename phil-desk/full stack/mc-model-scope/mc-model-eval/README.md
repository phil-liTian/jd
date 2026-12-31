# mc-model-eval 业务流程与架构

`mc-model-eval` 是内部模型评测系统。系统以评测集为输入，在候选模型推理时同步完成模型差异计算，在人工标注回流时同步完成标注差异计算，最后生成唯一报告。

一期只支持识别（`EXTRACTION`）。单个评测集最多允许 20 万条样本；候选模型推理由 Hangfire 同步调度独立 `task` 应用逐条执行，候选结果与模型差异在同一次样本更新中原子落库。队列初始化、报告、导入和迭代等大数据阶段通过 `AsyncUtil` 在 `mp` 执行。

## 1. 不可改变的业务规则

1. 评测集通过一次导入创建。导入成功后，业务元数据、图片地址、样本和基线永久不可修改、删除或追加；需要调整时必须重新导入新的评测集。`oss_url`、`source_file_status` 和 `source_file_error` 是由不可变快照生成的衍生文件运行态，不属于业务快照。
2. 基线、正常候选结果和人工真值统一保存为 `[{code, value}]`。正常空结果是 `[]`；只有连续三次推理失败的候选结果允许为 `null`。
3. 评估任务必须严格按状态推进：每条推理终结时必须同时持有模型差异，全部样本完成后才能创建标注任务或生成无标注报告。
4. 每个评估任务最多创建一个标注任务。标注范围通过任务样本的 `annotation_status` 冻结，不在任务文档保存样本 ID 数组；创建中断后只能复用同一范围和固定请求 ID 恢复。
5. 人工真值只允许首次写入。样本进入 `VALID` 后，重复回调只返回已有结果，不能覆盖真值。
6. 已创建标注任务的评估任务不能生成 `MODEL_ONLY` 报告；必须等待全部真值与标注差异一并回流后生成 `WITH_GROUND_TRUTH` 报告。
7. 每个评估任务最多生成一份报告。报告一旦写入永久冻结，不覆盖、不重新生成、不创建版本数组。
8. 已生成报告的任务可以迭代新评测集，但迭代只新增不可变数据，绝不修改来源评测集或任务结果。
9. 评估类型只能通过 `EvaluationStrategyRegistry` 分派。配置校验、推理请求、输出标准化、真值校验、Diff 和指标均由对应策略实现。

## 2. 简化后的模块和运行架构

项目保留两个职责明确的可启动应用：

| 模块 | 职责 |
| --- | --- |
| `mc-model-eval-common` | 公共枚举、错误码、分页和 `AsyncUtil` |
| `mc-model-eval-pojo` | MongoDB 文档和值对象 |
| `mc-model-eval-mp` | 管理端启动类、Controller、Contract、Service、Repository、评测策略、客户端和配置 |
| `mc-model-eval-task` | Hangfire 接口、推理 Worker、Repository、评测策略、模型网关和配置 |

`mp` 与 `task` 是两个独立运行边界，只共同依赖 `common` 和 `pojo`，禁止互相添加 Maven 依赖或 Java import。评测策略分别位于 `com.jd.mallcoo.mp.evaluation` 和 `com.jd.mallcoo.task.evaluation`；两边保留同构实现，修改策略时必须同步修改并分别运行测试。

不再存在 `mc-model-eval-service`。`task` 只承担大批量候选推理，由外部 Hangfire 定时触发，不在应用内启动定时器，也不使用分布式锁、租约、fencing token、任务分片或卡死恢复；阶段执行不维护复杂的 `jobs[]`、attempt/retry 历史。

Hangfire 调用 task 的 `/task/inference` 接口；task 通过环境配置的 `model.engine.service.url` 调用模型服务。mp 不直接调用 task。

```mermaid
flowchart LR
    UI["内部管理端"] --> MP["mc-model-eval-mp"]
    LABEL["mc-model-label"] --> MP
    MP --> MPSTRATEGY["mp.evaluation"]
    MP --> DB[("MongoDB")]
    HANGFIRE["Hangfire"] --> TASK["mc-model-eval-task"]
    TASK --> TASKSTRATEGY["task.evaluation"]
    TASK --> ENGINE["模型网关"]
    MP --> LABEL
    MP --> ASYNC["AsyncUtil"]
    ASYNC --> DB
    TASK --> DB
```

异步只用于 mp 侧大数据阶段；候选推理在 Hangfire 请求内同步完成。系统按内部工具的实际可靠性要求设计：不增加推理超时回收器；普通模型调用异常最多重试三次，第三次失败以空候选结果降级。进程在样本处于 `PROCESSING` 时突然退出仍需人工处理。标注创建则允许用户对 `CREATING/FAILED` 状态重复发起，以同一批样本和固定请求 ID 恢复。

## 3. 数据模型

所有集合以 `model_eval_` 开头，所有主键和关联 ID 使用 BSON `Long`。

| Collection | 职责 |
| --- | --- |
| `model_eval_set` | 评测集元数据、导入状态和迭代来源 |
| `model_eval_set_item` | 不可变图片地址和唯一基线 |
| `model_eval_task` | 冻结任务配置、业务状态、推理汇总、唯一标注元数据和唯一报告 |
| `model_eval_task_sample` | 每任务每样本唯一运行态文档：候选结果、真值和 Diff |

`model_eval_task_sample` 只复制模型调用所需的 `image_url`，不复制基线。模型差异和标注差异只保存统计与变化字段 code，不重复保存字段 value。任务文档不保存 `sample_set_item_ids`；恢复标注创建时直接查询 `annotation_status = DISPATCHED` 的任务样本。

回流过程不再使用 `model_eval_annotation_callback_job` 和 `model_eval_annotation_callback_item` 中间集合。新版本发布并确认没有旧回流在途后，可由运维一次性删除这两个历史集合；应用启动和业务请求不会自动删库。

### 3.1 字段值语义

```json
[
  { "code": 1, "value": "示例商场" },
  { "code": 2, "value": "示例商户" }
]
```

- 同一数组内 code 唯一，value 不能为 `null`。
- `value = ""` 表示明确的空字符串；缺少某个 code 表示未产出。
- `baseline_values` 和已回流的 `ground_truth_values` 必须是数组。
- 正常候选结果必须是数组，包含正常空结果 `[]`。
- `candidate_values = null` 只表示连续三次推理失败后的降级终结。

## 4. 评测集流程

### 4.1 Excel 导入

创建接口接收 `multipart/form-data` 的 `request` 和 `file`。文件必须是 `.xls` 或 `.xlsx`，第一行使用中文表头，必须包含 `图片地址` 和至少一个 `FieldTypeEnum.extractionFields()` 中字段的 `fieldDesc`；空文件、未知或重复表头、空图片地址、重复 code 和超过 200,000 行都会被拒绝。

处理顺序：

1. 请求线程将上传文件保存到临时目录，只校验 Excel 表头，避免阻塞请求解析整份文件。
2. 创建 `import_status = IMPORTING` 的评测集元数据并立即返回 `setId`。
3. `AsyncUtil` 使用 EasyExcel 流式解析，按 1,000 条一批完成校验、实体转换和顺序写入；内存中最多保留一个批次。
4. 任意批次失败时按 `setId` 清理已写入样本，并将评测集改为 `FAILED`。
5. 全部样本写入并上传源文件后，使用条件更新写入真实 `sample_count` 并改为 `READY`。
6. 只有 `READY` 评测集才能创建评估任务。

### 4.2 评测集源文件

线上模型识别、线上人工识别和评测集迭代完成后，可以按需异步生成与离线导入兼容的 `.xlsx` 源文件。生成过程只读取已经固化的评测集快照，不回查模型记录表或 Doris；首列固定为 `图片地址`，其余列按字段 code 升序使用中文字段名，样本按 `_id` 升序写入。

列表仅根据 `oss_url` 展示“生成源文件”或“下载”，不轮询也不展示生成状态。后台使用 `source_file_status` 防止并发重复生成，失败原因静默写入 `source_file_error` 供人工排查；源文件生成失败不改变评测集的 `READY` 状态，也不影响评估任务。

### 4.3 迭代评测集

只有已经生成报告的任务才能迭代评测集。接口先校验来源任务、样本数量和候选结果可用性，再创建 `IMPORTING` 元数据；`AsyncUtil` 按 `_id` 每批 500 条读取任务样本并生成新样本，完成后改为 `READY`。

支持三种冻结方式：

- `ORIGINAL_WITH_GROUND_TRUTH`：旧基线，已标注样本由整条真值覆盖。
- `CANDIDATE_WITH_GROUND_TRUTH`：候选结果，已标注样本由整条真值覆盖。
- `CANDIDATE_ONLY`：全部使用候选结果。

## 5. 评估任务状态机

```mermaid
stateDiagram-v2
    [*] --> DRAFT
    DRAFT --> INFERENCING: 开始推理
    INFERENCING --> DIFF_CALCULATED: 全部推理及模型差异完成
    DIFF_CALCULATED --> LABELING: 创建唯一标注任务
    LABELING --> LABEL_FINISHED: 全部真值及标注差异回流
    DIFF_CALCULATED --> REPORT_GENERATED: 生成无标注报告
    LABEL_FINISHED --> REPORT_GENERATED: 生成含真值报告
```

### 5.1 候选推理

`startInference` 在 mp 内原子占用一次队列初始化并立即返回；后台核对队列数量、统一激活样本后，使用任务状态条件更新进入 `INFERENCING`，不直接发起推理。Hangfire 定时同步调用 task 的 `/task/inference` 接口：

1. mp 通过 `AsyncUtil` 按评测集样本 `_id` 每批 500 条幂等初始化任务样本；完整队列形成前样本保持 `INITIALIZING`，不会被 task 领取。
2. task 每次 Hangfire 调用通过 `dequeue(3)` 原子取出一条 `PENDING` 样本并改为 `PROCESSING`；若所属任务尚未进入 `INFERENCING`，立即释放样本且不消耗重试次数。
3. 单次调用模型网关，并读取不可变评测集基线计算模型差异；候选结果、推理状态和 `model_diff` 在同一次单文档更新中落库。
4. 失败时样本重新入队，最多三次；第三次仍失败则写入 `candidate_values = null`、不可比较的 `model_diff`，并终结为 `SUCCEEDED`。
5. 推理过程中不逐条写任务级计数；用户在工作台点击“更新推理进度”时，mp 扫描任务样本并刷新 `inference_summary`。
6. 当前任务全部样本进入 `SUCCEEDED` 且没有缺失的 `model_diff` 后，task 自动更新最终推理汇总并进入 `DIFF_CALCULATED`。

task 只有一个无参数的同步 Hangfire 接口，没有 mp 派发接口、租约或超时恢复扫描。推理以样本队列为边界，使用 `PENDING -> PROCESSING` 条件更新保证同一条样本只被一个执行者取出；队列初始化按已存在的 `setItemId` 跳过。

### 5.2 Diff 落库和报告

模型 Diff 和标注 Diff 不再是独立任务阶段，也不提供工作台手动触发入口：

- task 在每条推理成功或降级终结时，将候选结果和模型 Diff 原子写入同一任务样本文档。
- mp 在每批人工真值回流时批量读取上下文、计算有效样本的标注 Diff，并通过一次 unordered bulk write 直接冻结正式任务样本。
- 报告生成使用 `report_generating` 防止重复启动，以 `report == null` 为首次写入条件，并在报告落库的同一次更新中进入 `REPORT_GENERATED`。
- 普通执行异常只清除当前简单占位或退回可重新发起状态，不保存复杂重试记录。

### 5.3 标注创建和真值回流

创建标注前必须已经完成模型 Diff、未生成报告且未启动报告生成。标注样本最多 10,000 条，流程如下：

1. 首次请求从模型不一致样本中随机抽样，并先将任务样本的 `annotation_status` 改为 `DISPATCHED`。任务文档只保存样本数，不保存上千个样本 ID。
2. 调用标注系统时固定使用 `requestId = model-eval:{taskId}`。标注系统按该请求 ID 返回原数据集并补齐可能缺失的明细，不创建 attempt 工单，也不 deactivate 旧工单。
3. 如果评估服务在创建过程中退出，用户可以对 `CREATING` 状态重复调用；服务通过 `DISPATCHED` 样本恢复已冻结范围。若只冻结了部分样本，则补齐到首次请求的数量。`FAILED` 状态同样复用该范围和固定请求 ID。
4. 外部创建确认后进入 `DISPATCHED`。创建参数中的样本数在恢复时不可修改，已经冻结的标注范围不可替换。

真值回调位于同一个 `mp` 应用，采用简单的 `begin -> append -> complete` 三段式协议：

1. `begin` 校验回流总数并冻结 `callback_request_id`，任务进入 `CALLBACK_RECEIVING`；相同请求可重复调用。
2. 标注系统按明细 `_id` 游标每批最多 500 条调用 `append`。评估系统同步校验该批样本和字段值、计算有效样本的 `label_diff`，随后直接批量冻结正式任务样本：普通标注变为 `VALID`，标签排除样本变为 `INVALID`。
3. 已经冻结的相同批次重复到达直接成功；同一样本重复提交不同结果会被拒绝。系统不保存 callback job/item 中间文档。
4. `complete` 同步统计任务样本的 `VALID + INVALID` 数量；只有数量与派发数完全一致时，才原子将任务推进到 `LABEL_FINISHED`。响应成功即表示最终状态已经确认，不存在后台回调作业。
5. `INVALID` 样本的 `ground_truth_values = null`，并且不参与人工真值报告和后续评测集迭代。

## 6. 报告前置规则

| 场景 | 允许生成的报告 | 必要条件 |
| --- | --- | --- |
| 未创建标注任务 | `MODEL_ONLY` | 任务为 `DIFF_CALCULATED` |
| 已创建标注任务 | `WITH_GROUND_TRUTH` | 任务为 `LABEL_FINISHED`；该状态已保证标注 Diff 完成 |

报告写入采用 `report == null && report_generating == true` 和来源状态条件更新。报告与 `REPORT_GENERATED` 终态在同一次更新中写入；报告存在后，任何生成请求直接返回现有报告 ID。

## 7. 简单幂等原则

- 创建任务：使用 `request_id` 查询已有任务；数据库唯一索引负责并发兜底。
- 启动阶段：使用任务当前状态的 `findAndModify`，只有一次请求能改变状态。
- 单样本推理：使用 `PENDING -> PROCESSING` 条件更新。
- 标注创建：首次使用任务状态条件更新；恢复时查询 `DISPATCHED` 样本，并始终调用固定的 `model-eval:{taskId}` 请求 ID。
- 标注回流：任务级固定 `callback_request_id`；每批直接以 `DISPATCHED -> VALID/INVALID` 条件更新，相同结果可重放，不同结果不可覆盖。
- 回流完成：同步确认 `VALID + INVALID = annotation.sample_count` 后才进入 `LABEL_FINISHED`。
- 报告冻结：使用 `report = null`、`report_generating = true` 和合法来源状态条件更新，成功后进入 `REPORT_GENERATED`。

不维护请求 payload hash、租约、fencing token、自动恢复器或多层幂等记录。

## 8. 验收要点

1. Maven 聚合工程按 `common/pojo/mp/task` 分层；只部署 `mc-model-eval-mp` 与 `mc-model-eval-task`，两者互不依赖。
2. 评测集导入成功后不可修改；只有 `READY` 评测集可创建任务。
3. 5 万～10 万数据的导入落库、报告和迭代使用 `AsyncUtil + 游标/批次顺序处理`；推理由 Hangfire 同步触发，候选结果与模型 Diff 逐样本原子落库。
4. 推理连续三次失败以 `candidate_values = null` 降级，不阻塞后续流程。
5. `DIFF_CALCULATED` 保证所有推理样本已经持有模型差异；`LABEL_FINISHED` 保证所有有效真值已经持有标注差异。
6. 每个任务最多一个标注任务和一份冻结报告；标注创建可从样本状态恢复，回流按最多 500 条分批且可以重放，标签排除样本不进入报告或迭代评测集。
7. 标注回流直接冻结任务样本，`complete` 同步确认最终状态；代码和数据模型不再依赖 callback job/item。
8. 代码中不存在 service 应用、领取租约、定时恢复、阶段作业重试模型或并行大数据处理；task 仅保留推理执行职责。
9. `mp.evaluation` 与 `task.evaluation` 的策略实现保持同构，任何策略变更都必须同步修改并通过两边测试。
