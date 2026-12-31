# 车场配置就绪包（方案 A）

由三份源文档压缩生成，可直接用于 ConfigView + Dify。

| 文件 | 贴到哪里 |
|---|---|
| `systemPromptSuffix.md` | 业务配置 park → 提示词 → **系统提示词后缀** |
| `businessRulesMd.md` | 业务配置 park → 基本信息 → **业务规则文档** |
| `dify-chunk-plan.md` | 按清单切段上传 park 专用 Dify，再填 **知识库ID** |

源文档：

- `D:\work\mallcoo.park.core\DOCS\车场主要业务流程.md`
- `D:\work\mallcoo.park.core\DOCS\车场经验事例排查过程.md`
- `D:\work\mallcoo.park.core\DOCS\车场FAQ与设计如此.md`

源文档后续修改后：重新压缩本目录两份短文，并增量更新 Dify 对应切段。
