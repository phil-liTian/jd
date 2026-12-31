# 技术设计 - 新嘉中心(XJZX)扫码升级会员等级 MP接口

## 架构概览

```
┌─────────────────────────────────────────────────────────────┐
│                    mc-custom-host-mp                         │
│  XJZXMpController (REST API Layer)                          │
├─────────────────────────────────────────────────────────────┤
│                    mc-custom-mpcore                          │
│  XJZXService (Business Logic)                               │
│  XJZXQRUpgradeConfigRepository (Data Access)                │
│  XJZXQRUpgradeRecordRepository (Data Access)                │
├─────────────────────────────────────────────────────────────┤
│                    mc-custom-mpcontract                      │
│  Request/Dto/Response (Contract Models)                     │
├─────────────────────────────────────────────────────────────┤
│                    mc-custom-pojo                            │
│  XJZXQRUpgradeConfig (Entity)                               │
│  XJZXQRUpgradeRecord (Entity)                               │
└─────────────────────────────────────────────────────────────┘
```

## 数据模型设计

### 1. XJZXQRUpgradeConfig（活动配置）

MongoDB Collection: `XJZXQRUpgradeConfig`

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | long | 自增ID |
| MallID | long | 商场ID (13295) |
| Name | String | 活动名称 |
| StartTime | LocalDateTime | 活动开始时间 |
| EndTime | LocalDateTime | 活动结束时间 |
| TargetCardTypeId | long | 目标卡等级ID |
| TargetCardTypeName | String | 目标卡等级名称 |
| ExportedNum | int | 已导出二维码总数 |
| Status | int | 状态: 1=启用, 0=禁用 |
| CreateTime | LocalDateTime | 创建时间 |
| Creator | String | 创建人 |
| CreatorId | long | 创建人ID |
| UpdateTime | LocalDateTime | 更新时间 |
| Updator | String | 更新人 |
| UpdatorId | long | 更新人ID |
| IsDel | boolean | 是否删除 |

### 2. XJZXQRUpgradeRecord（二维码/参与记录）

MongoDB Collection: `XJZXQRUpgradeRecord`

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | long | 自增ID |
| MallID | long | 商场ID |
| ConfigID | long | 关联的活动配置ID |
| VCode | String | 唯一验证码(8位随机字符) |
| Salt1 | String | 盐值(安全冗余) |
| IsUse | boolean | 是否已使用 |
| UserId | long | 使用者用户ID |
| Mobile | String | 使用者手机号 |
| CardNo | String | 使用者会员卡号 |
| RewardTime | LocalDateTime | 使用/领取时间 |
| CardTypeNameBefore | String | 升级前卡等级名称 |
| CardTypeIdBefore | Integer | 升级前卡等级ID |
| CardTypeNameAfter | String | 升级后卡等级名称 |
| CardTypeIdAfter | Long | 升级后卡等级ID |
| IsNewCard | boolean | 是否新开卡用户 |
| CreateTime | LocalDateTime | 创建时间 |
| Creator | String | 创建人 |
| CreatorId | long | 创建人ID |
| IsDel | boolean | 是否删除 |

## 接口详细设计

### 1. GetQRUpgradeConfigList - 分页查询活动配置列表

- **入参**: XJZXQRUpgradeConfigListRequest (extends BasePageRequest)
  - MallID, Name(可选), Status(可选), StartTime(可选), EndTime(可选)
- **出参**: BizResult<Pager<XJZXQRUpgradeConfigDto>>
- **逻辑**: 按MallID + 条件筛选 + 分页

### 2. GetQRUpgradeConfig - 获取单个活动配置

- **入参**: IdRequest (Id, MallID)
- **出参**: BizResult<XJZXQRUpgradeConfigDto>

### 3. SaveQRUpgradeConfig - 新增/编辑活动配置

- **入参**: XJZXSaveQRUpgradeConfigRequest
  - Id(0=新增), MallID, Name, StartTime, EndTime, TargetCardTypeId, TargetCardTypeName
- **出参**: BizResult
- **逻辑**: Id=0时新增; Id>0时更新(保留Status和ExportedNum)

### 4. UpdateQRUpgradeConfigStatus - 更新活动状态

- **入参**: UpdateStatusRequest (Id, MallID, Status)
- **出参**: BizResult

### 5. ExportQRCodes - 批量生成并导出二维码

- **入参**: XJZXExportQRCodesRequest
  - MallID, ConfigID, ExportNum(本次导出数量)
- **出参**: ResponseEntity<byte[]> (ZIP文件流)
- **逻辑**:
  1. 生成 ExportNum 条 XJZXQRUpgradeRecord 记录(空记录,未使用)
  2. 每条记录生成唯一 VCode(8位随机字母数字)
  3. 将 VCode 拼接成二维码URL
  4. 打包成ZIP返回
  5. 更新 Config 的 ExportedNum

### 6. GetQRUpgradeRecordList - 分页查询参与记录

- **入参**: XJZXQRUpgradeRecordListRequest (extends BasePageRequest)
  - MallID, ConfigID(可选), IsUse(可选), Mobile(可选), StartTime(可选), EndTime(可选)
- **出参**: BizResult<Pager<XJZXQRUpgradeRecordDto>>

### 7. ExportQRUpgradeRecordExcel - 导出参与记录

- **入参**: 同 GetQRUpgradeRecordList 的入参
- **出参**: ResponseEntity<byte[]> (Excel文件流)

## 二维码链接格式

```
{域名}/{MallID}/XJZX/QRActivity?QRData={VCode}
```

## 关键业务逻辑（C端扫码，预留接口说明）

C端扫码处理逻辑（本次仅实现MP后台管理接口，C端接口预留）：
1. 根据 VCode 查询 Record
2. 校验：Record存在 && !IsUse && Config.Status==1 && 在活动时间内
3. 获取扫码用户信息：
   - 已开卡：获取当前卡等级，若低于目标等级则升级
   - 未开卡：触发开卡流程后升级
4. 更新 Record：标记已使用、记录用户信息、升级前后卡等级

## 依赖组件

- ClientUser：获取会员卡信息、更新卡等级
- CustomExtConfigClient：获取扩展配置
- MongoTemplate：数据持久化
- ExcelUtil/ZIPQRCreate：导出功能（参考现有实现模式）

## 参考实现

- .Net 版本: YXCController.cs 中的 BlackCard 相关方法
- Java 版本: XingheService 中的黑卡升级逻辑