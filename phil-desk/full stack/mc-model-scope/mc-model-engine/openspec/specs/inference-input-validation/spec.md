# inference-input-validation Specification

## Purpose
提供识别请求的输入校验能力，对图片大小、payload 总大小、mallId、orderNo 格式做硬校验，超限直接拒绝返回 400，是识别网关的安全边界。
## Requirements
### Requirement: 图片大小硬限制
imageByteData/imageUrl 与 compareImageByteData/compareImageUrl 的大小 SHALL ≤ 10MB，超限返回 400。

#### Scenario: 主图超限
- **WHEN** imageByteData 解码后大小 > 10MB
- **THEN** 返回 400 {"code":400,"message":"图片大小超限，最大10MB"}

#### Scenario: 对比图超限
- **WHEN** compareImageByteData 大小 > 10MB
- **THEN** 返回 400

### Requirement: Payload 总大小限制
请求 payload 总大小（含 imageByteData + compareByteData）SHALL ≤ 20MB，超限返回 400。

#### Scenario: payload 超限
- **WHEN** 请求体总大小 > 20MB
- **THEN** 返回 400

### Requirement: mallId 格式校验
mallId SHALL 为 Long 正数，null 或非正数返回 400。

#### Scenario: mallId 为空
- **WHEN** 请求 mallId 为 null
- **THEN** 返回 400

#### Scenario: mallId 非正
- **WHEN** 请求 mallId ≤ 0
- **THEN** 返回 400

### Requirement: orderNo 格式校验
orderNo SHALL 为 String，长度 ≤ 64，超长返回 400。

#### Scenario: orderNo 超长
- **WHEN** orderNo 长度 > 64
- **THEN** 返回 400

### Requirement: 不修改原图
引擎 SHALL NOT 修改宿主传入的图片（不压缩/不缩放/不格式转换），超限直接拒绝。

#### Scenario: 超限不压缩
- **WHEN** 图片超 10MB
- **THEN** 直接返回 400，不尝试压缩后处理

