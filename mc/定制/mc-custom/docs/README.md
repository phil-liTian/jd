# mc-custom 文档目录

## 目录结构

| 目录 | 说明 |
|------|------|
| [db/](./db) | MongoDB 读写偏好规范 |
| [db/schema/](./db/schema) | MongoDB 集合设计（字段说明 + 索引设计，按项目分子目录） |
| [msg-center/](./msg-center) | 消息中心事件配置、消息发送、会员标签对接 |
| [xtd3/](./xtd3) | 新天地V3 业务接口文档、设计方案 |
| [superpowers/](./superpowers) | superpowers 技能框架的规划与设计文档 |
| [permission.md](./permission.md) | mp 后台权限配置说明 |

## 按主题索引

### MongoDB

- [MongoDB 主从延迟与 ReadPreference 使用规范](./db/mongodb-read-preference-guide.md) — 写后读必须走主节点

#### 数据模型 & 索引（按项目分类）

- **新天地V3 (xtd3)**
  - [XTDServiceConfig](./db/schema/xtd3/XTDServiceConfig.md) — 服务分类 & 服务项（复用旧表，Level 区分）
  - [Xtd3WhiteCollarAuth](./db/schema/xtd3/Xtd3WhiteCollarAuth.md) — 社区身份认证主表
  - [Xtd3CommunityConfig](./db/schema/xtd3/Xtd3CommunityConfig.md) — 认证页配置卡片
  - [Xtd3CommunityBuilding](./db/schema/xtd3/Xtd3CommunityBuilding.md) — 周边办公楼宇
  - [Xtd3Rights](./db/schema/xtd3/Xtd3Rights.md) — 权益主表
  - [Xtd3CardLevelBg](./db/schema/xtd3/Xtd3CardLevelBg.md) — 卡级背景图
  - [Xtd3RightsCardLevel](./db/schema/xtd3/Xtd3RightsCardLevel.md) — 权益-卡级关联
  - [Xtd3RightsCategory](./db/schema/xtd3/Xtd3RightsCategory.md) — 权益分类
- **光环集团宠物 (gh-pet)**
  - [GHPetInfo](./db/schema/gh-pet/GHPetInfo.md) — 宠物认证主表
  - [GHPetBreed](./db/schema/gh-pet/GHPetBreed.md) — 品种字典
  - [GHPetTag](./db/schema/gh-pet/GHPetTag.md) — 标签预设
  - [GHPetTagConfig](./db/schema/gh-pet/GHPetTagConfig.md) — 标签配置
  - [GHPetAgreement](./db/schema/gh-pet/GHPetAgreement.md) — 服务协议
- **航天科技认证 (htk)**
  - [HangtiankejHotelCertification](./db/schema/htk/HangtiankejHotelCertification.md) — 酒店认证
  - [HangtiankejOfficeCertification](./db/schema/htk/HangtiankejOfficeCertification.md) — 办公认证

### 消息中心
- [消息中心 & 会员标签对接指南](./msg-center/message-center-and-tag-guide.md) — Client 调用模板、参数说明
- [消息中心事件配置指南](./msg-center/message-center-event-guide.md) — 如何创建事件、参数类型、API 调用

### 新天地V3

#### 接口文档 (api)
- [全量接口文档](./xtd3/api/全量接口文档.md)
- [C端接口明细](./xtd3/api/C端接口明细.md)

#### 需求设计 (design)
- [社区身份认证需求与设计](./xtd3/design/identity-auth-design.md)
- [服务管理需求与设计](./xtd3/design/service-management-design.md)
- [社区认证页配置方案](./xtd3/design/community-config-plan.md)
- [权益服务与积分兑换设计](./xtd3/design/xtd3-service-and-points-exchange-design.md)

#### 其他
- [权益类型说明](./xtd3/权益类型说明.md)
- [交付清单](./xtd3/delivery.md)
- [改动记录](./xtd3/CHANGELOG-xtd3-auth.md)

### 权限
- [mp 后台权限配置](./permission.md)
