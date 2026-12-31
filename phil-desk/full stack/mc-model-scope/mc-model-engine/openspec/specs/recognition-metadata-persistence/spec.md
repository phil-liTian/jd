# recognition-metadata-persistence Specification

## Purpose
提供两层识别元数据追加写入能力——主表（订单级，含能力域快照）+ 字段表（字段级版本落点），支持评估任务按 model_version_id 回溯线上结果分组比对。
## Requirements
### Requirement: 主表追加写入
识别完成后 SHALL 向 m_recognition_metadata 追加写入 1 条主表记录（super.insert），含 order_no/mall_id/image_url/plan_id/plan_version/capability_snapshots（JSON 数组：[{capability_id, route_id, route_version}]）/create_time。

#### Scenario: 写入主表
- **WHEN** 识别完成
- **THEN** insert 1 条 m_recognition_metadata，capability_snapshots 记录本次涉及的所有能力域快照（capability_id/route_id/route_version）

### Requirement: 字段表批量写入
识别完成后 SHALL 向 m_recognition_metadata_field 批量写入 N 条字段记录（super.insertBatch），每条含 metadata_id/order_no（冗余）/plan_id/route_id/model_version_id/field_code/value/create_time。

#### Scenario: 批量写入字段表
- **WHEN** 识别完成，3 个字段（101→1001、103→1003、401→1005）
- **THEN** insertBatch 3 条 m_recognition_metadata_field，均关联主表 metadata_id，携带各自的 route_id/model_version_id/field_code/value

#### Scenario: 同路由不同版本字段
- **WHEN** 同一 route_id 下 101 走 1001、103 走 1003
- **THEN** 两条字段记录 route_id 相同，model_version_id 不同（字段级版本落点）

### Requirement: 追加写入语义
识别元数据 SHALL 以追加方式写入（订单可重复识别，每次追加新记录），不覆盖历史记录，便于评估任务回溯。

#### Scenario: 同订单多次识别追加
- **WHEN** 同一 orderNo 多次识别（如幂等未命中或重试）
- **THEN** 每次识别追加新主表+字段表记录，历史记录保留

### Requirement: 核查字段存原始分数
核查子字段（401-406、601）的 value SHALL 存模型返回的原始分数，不做 strict/loose 阈值判定。

#### Scenario: 核查字段落原始分
- **WHEN** 核查识别返回 tamperTp=0.12
- **THEN** 字段表 value="0.12"，不附加 threshold_strict/threshold_loose，不判定真伪

