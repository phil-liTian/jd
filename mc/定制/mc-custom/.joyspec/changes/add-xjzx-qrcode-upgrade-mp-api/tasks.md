# 任务列表 - 新嘉中心(XJZX)扫码升级会员等级 MP接口

## 一、mc-custom-pojo 实体层

- [x] 1.1 创建 XJZXQRUpgradeConfig.java 活动配置实体
  - 路径: `mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xjzx/XJZXQRUpgradeConfig.java`
  - 继承 BaseMallIdEntity，包含 Name/StartTime/EndTime/TargetCardTypeId/TargetCardTypeName/ExportedNum/Status 字段

- [x] 1.2 创建 XJZXQRUpgradeRecord.java 二维码记录实体
  - 路径: `mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xjzx/XJZXQRUpgradeRecord.java`
  - 继承 BaseMallIdEntity，包含 ConfigID/VCode/Salt1/IsUse/UserId/Mobile/CardNo/RewardTime/CardType前后等级/IsNewCard 字段

## 二、mc-custom-mpcontract 契约层

- [x] 2.1 创建 XJZXQRUpgradeConfigDto.java 活动配置DTO
  - 路径: `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/dto/xjzx/XJZXQRUpgradeConfigDto.java`

- [x] 2.2 创建 XJZXQRUpgradeRecordDto.java 参与记录DTO
  - 路径: `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/dto/xjzx/XJZXQRUpgradeRecordDto.java`

- [x] 2.3 创建 XJZXQRUpgradeConfigListRequest.java 活动列表查询请求
  - 路径: `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xjzx/XJZXQRUpgradeConfigListRequest.java`

- [x] 2.4 创建 XJZXSaveQRUpgradeConfigRequest.java 保存活动配置请求
  - 路径: `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xjzx/XJZXSaveQRUpgradeConfigRequest.java`

- [x] 2.5 创建 XJZXExportQRCodesRequest.java 导出二维码请求
  - 路径: `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xjzx/XJZXExportQRCodesRequest.java`

- [x] 2.6 创建 XJZXQRUpgradeRecordListRequest.java 参与记录列表查询请求
  - 路径: `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xjzx/XJZXQRUpgradeRecordListRequest.java`

## 三、mc-custom-mpcore 服务层

- [x] 3.1 创建 XJZXQRUpgradeConfigRepository.java
  - 路径: `mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/repository/mongo/xjzx/XJZXQRUpgradeConfigRepository.java`
  - 继承 BaseRepository，包含 updateStatus/updateExportedNum/getConfig 方法

- [x] 3.2 创建 XJZXQRUpgradeRecordRepository.java
  - 路径: `mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/repository/mongo/xjzx/XJZXQRUpgradeRecordRepository.java`
  - 继承 BaseRepository，包含批量插入、按VCode查询等方法

- [x] 3.3 创建 XJZXService.java 业务服务类
  - 路径: `mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/XJZXService.java`
  - 继承 ServiceBase
  - 实现全部7个业务方法
  - 包含VCode生成逻辑(SecureRandom, 8位字母数字)

## 四、mc-custom-host-mp 控制器层

- [x] 4.1 创建 XJZXMpController.java
  - 路径: `mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/XJZXMpController.java`
  - 继承 BaseController，@RequestMapping("/XJZX")
  - 包含全部7个接口方法

- [x] 4.2 在 PermissionList.java 中添加 XJZX 权限常量
  - XJZX_QRUpgradeConfig / XJZX_QRUpgradeConfig_Edit / XJZX_QRUpgradeRecord / XJZX_QRUpgradeRecord_Export