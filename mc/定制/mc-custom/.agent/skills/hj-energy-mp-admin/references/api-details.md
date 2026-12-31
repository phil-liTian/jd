# 荟聚绿能 MP后台接口详细说明

## 1. 分类相关接口

### 1.1 查询任务分类

- **接口**: `POST /HJEnergy/GetTaskClassification`
- **权限**: 无需权限
- **Request**:
```java
class BaseMallIDRequest {
    private Long mallID;  // 商场ID
}
```
- **Response**:
```java
class BizResult<Map<Integer, String>> {
    // Map: 分类ID -> 分类名称
}
```

### 1.2 查询任务形式

- **接口**: `POST /HJEnergy/GetTaskType`
- **权限**: 无需权限
- **Request**:
```java
class GetTaskTypeRequest {
    private Long mallID;  // 商场ID
}
```
- **Response**:
```java
class BizResult<Map<Integer, String>> {
    // Map: 任务形式ID -> 任务形式名称
}
```

## 2. 基础配置接口

### 2.1 查询基础配置

- **接口**: `POST /HJEnergy/GetGreenEnergyConfig`
- **权限**: HJ_ENERGY_BASE_CONFIG
- **Request**:
```java
class BaseMallIDRequest {
    private Long mallID;  // 商场ID
}
```
- **Response**:
```java
class GetGreenEnergyConfigResponse {
    private ExtendConfig extendConfig;     // 推广配置
    private SkinConfig skinConfig;         // 皮肤配置
    private ShareConfig shareConfig;       // 分享配置
    private String activityGuide;          // 活动攻略
    private BaseConfig baseConfig;         // 基础规则
    private List<EnergyShop> energyShops;  // 联盟商户
    private GPSConfig gpsConfig;           // GPS配置
    private SaplingConfig saplingConfig;   // 树苗配置
}
```

### 2.2 更新推广配置

- **接口**: `POST /HJEnergy/UpdateExtendConfig`
- **权限**: HJ_ENERGY_BASE_CONFIG_EDIT
- **Request**:
```java
class UpdateExtendConfigRequest {
    private Long mallID;           // 商场ID
    private String extendTitle;    // 推广标题
    private String extendDesc;     // 推广描述
    private String extendUrl;      // 推广链接
    private Integer showType;      // 展示类型
}
```

### 2.3 更新皮肤配置

- **接口**: `POST /HJEnergy/UpdateSkinConfig`
- **权限**: HJ_ENERGY_BASE_CONFIG_EDIT
- **Request**:
```java
class UpdateSkinTypeRequest {
    private Long mallID;      // 商场ID
    private Integer skinType; // 皮肤类型
}
```

### 2.4 更新分享配置

- **接口**: `POST /HJEnergy/UpdateShareConfig`
- **权限**: HJ_ENERGY_BASE_CONFIG_EDIT
- **Request**:
```java
class UpdateShareConfigRequest {
    private Long mallID;        // 商场ID
    private String shareTitle;  // 分享标题
    private String shareDesc;   // 分享描述
    private String shareUrl;    // 分享链接
    private String shareIcon;   // 分享图标
}
```

### 2.5 更新活动攻略

- **接口**: `POST /HJEnergy/UpdateActivityGuide`
- **权限**: HJ_ENERGY_BASE_CONFIG_EDIT
- **Request**:
```java
class UpdateActivityGuideRequest {
    private Long mallID;         // 商场ID
    private String activityGuide; // 活动攻略内容
}
```

### 2.6 更新基础规则

- **接口**: `POST /HJEnergy/UpdateBaseConfig`
- **权限**: HJ_ENERGY_BASE_CONFIG_EDIT
- **Request**:
```java
class UpdateBaseConfigRequest {
    private Long mallID;              // 商场ID
    private Integer energyPerCarbon;  // 能量/碳排放转换比例
    private Integer maxDailyEnergy;   // 每日最大能量获取
    private Integer taskShowType;     // 任务展示类型
}
```

### 2.7 更新联盟商户

- **接口**: `POST /HJEnergy/UpdateEnergyShop`
- **权限**: HJ_ENERGY_BASE_CONFIG_EDIT
- **Request**:
```java
class UpdateEnergyShopRequest {
    private Long mallID;           // 商场ID
    private List<EnergyShop> shops; // 联盟商户列表
}

class EnergyShop {
    private Long id;
    private String shopName;       // 商户名称
    private String shopLogo;       // 商户Logo
    private Integer energyAmount;  // 能量值
    private Integer status;        // 状态
}
```

### 2.8 更新GPS半径配置

- **接口**: `POST /HJEnergy/UpdateGPSConfig`
- **权限**: HJ_ENERGY_BASE_CONFIG_EDIT
- **Request**:
```java
class UpdateGPSConfigRequest {
    private Long mallID;        // 商场ID
    private Integer gpsRadius;  // GPS半径(米)
}
```

### 2.9 更新树苗配置

- **接口**: `POST /HJEnergy/UpdateSaplingConfig`
- **权限**: HJ_ENERGY_BASE_CONFIG_EDIT
- **Request**:
```java
class UpdateSaplingRequest {
    private Long mallID;           // 商场ID
    private String saplingName;    // 树苗名称
    private String saplingImage;   // 树苗图片
    private Integer growEnergy;    // 成长所需能量
}
```

## 3. 任务配置接口

### 3.1 查询绿能任务列表

- **接口**: `POST /HJEnergy/GetTaskList`
- **权限**: HJ_ENERGY_TASK_CONFIG_LIST
- **Request**:
```java
class GetTaskListRequest extends BasePageRequest {
    private Long mallID;        // 商场ID
    private Integer taskType;   // 任务类型
    private Integer status;     // 状态
    private String keyword;     // 关键词搜索
}
```
- **Response**:
```java
class BizResult<Pager<TaskConfigResponse>> {
    List<TaskConfigResponse> {
        private Long id;
        private String taskName;      // 任务名称
        private Integer taskType;     // 任务类型
        private Integer energyAmount; // 能量值
        private Integer status;       // 状态: 1-启用, 2-禁用
        private Integer taskRank;     // 权重
        private LocalDateTime createTime;
        private LocalDateTime updateTime;
    }
}
```

### 3.2 查询绿能任务详情

- **接口**: `POST /HJEnergy/GetTaskDetail`
- **权限**: HJ_ENERGY_TASK_CONFIG_DETAIL
- **Request**:
```java
class IdRequest {
    private Long id;      // 任务ID
    private Long mallID;  // 商场ID
}
```
- **Response**: TaskConfigResponse (包含完整任务信息)

### 3.3 保存/更新任务详情

- **接口**: `POST /HJEnergy/UpdateTaskDetail`
- **权限**: HJ_ENERGY_TASK_CONFIG_EDIT
- **Request**:
```java
class UpdateTaskDetailRequest {
    private Long id;             // 任务ID (新增为0)
    private Long mallID;         // 商场ID
    private String taskName;     // 任务名称
    private Integer taskType;    // 任务类型
    private Integer energyAmount;// 能量值
    private Integer status;      // 状态
    private String taskRule;     // 任务规则
    private String taskDesc;     // 任务描述
    private String imageUrl;     // 图片URL
    private Integer needCheckIn; // 是否需要打卡
    private String checkInPoints;// 打卡点(JSON数组)
}
```

### 3.4 修改任务状态

- **接口**: `POST /HJEnergy/ChangeTaskStatus`
- **权限**: HJ_ENERGY_TASK_CONFIG_CHANGE_STATUS
- **Request**:
```java
class ChangeTaskStatusRequest {
    private Long id;      // 任务ID
    private Integer status; // 目标状态
}
```

### 3.5 修改任务权重

- **接口**: `POST /HJEnergy/ChangeTaskRank`
- **权限**: HJ_ENERGY_TASK_CONFIG_EDIT
- **Request**:
```java
class ChangeTaskRankRequest {
    private Long id;         // 任务ID
    private Integer taskRank; // 权重值
}
```

### 3.6 更新扫码任务打卡点时间戳

- **接口**: `POST /HJEnergy/UpdateTaskCheckInPoint`
- **权限**: HJ_ENERGY_TASK_CONFIG_EDIT
- **Request**:
```java
class IdRequest {
    private Long id;      // 任务ID
    private Long mallID;  // 商场ID
}
```

## 4. 任务进度接口

### 4.1 查询任务进度列表

- **接口**: `POST /HJEnergy/GetTaskProgressList`
- **权限**: HJ_ENERGY_TASK_PROGRESS_LIST
- **Request**:
```java
class GetTaskProgressListRequest extends BasePageRequest {
    private Long mallID;       // 商场ID
    private Long userID;       // 用户ID
    private Integer taskType;  // 任务类型
    private Integer status;    // 进度状态
    private String userName;   // 用户名称
    private String mobile;     // 手机号
    private String timeStart;  // 开始时间
    private String timeEnd;    // 结束时间
}
```

### 4.2 查询审核任务列表

- **接口**: `POST /HJEnergy/GetTaskAuditList`
- **权限**: HJ_ENERGY_TASK_PROGRESS_LIST
- **Request**:
```java
class GetTaskAuditListRequest extends BasePageRequest {
    private Long mallID;      // 商场ID
    private Integer auditStatus; // 审核状态: 0-待审核, 1-已通过, 2-已拒绝
    private String userName;  // 用户名称
    private String mobile;    // 手机号
    private String timeStart; // 开始时间
    private String timeEnd;   // 结束时间
}
```

### 4.3 查询任务进度明细

- **接口**: `POST /HJEnergy/GetTaskProgressDetail`
- **权限**: HJ_ENERGY_TASK_PROGRESS_LIST
- **Request**:
```java
class IdRequest {
    private Long id;      // 进度ID
    private Long mallID;  // 商场ID
}
```

### 4.4 审核任务

- **接口**: `POST /HJEnergy/AuditTaskProgress`
- **权限**: HJ_ENERGY_TASK_AUDIT_STATUS
- **Request**:
```java
class AuditTaskProgressRequest {
    private Long id;            // 进度ID
    private Long mallID;        // 商场ID
    private Integer auditStatus; // 审核状态: 1-通过, 2-拒绝
    private String rejectReason; // 拒绝原因
}
```

## 5. 兑换订单接口

### 5.1 兑换订单列表

- **接口**: `POST /HJEnergy/GetExchangeOrderList`
- **权限**: HJ_ENERGY_TASK_EXCHANGE_LIST
- **Request**:
```java
class GetExchangeOrderListRequest extends BasePageRequest {
    private Long mallID;       // 商场ID
    private String orderNo;    // 订单号
    private Integer status;    // 订单状态
    private String userName;   // 用户名称
    private String mobile;     // 手机号
    private String timeStart;  // 开始时间
    private String timeEnd;    // 结束时间
}
```
- **Response**:
```java
class ExchangeOrderResponse {
    private Long id;
    private String orderNo;       // 订单号
    private Long userID;          // 用户ID
    private String userName;      // 用户名称
    private String mobile;        // 手机号
    private String goodsName;     // 商品名称
    private Integer energyAmount; // 消耗能量
    private Integer status;       // 状态
    private LocalDateTime createTime;
}
```

## 6. 绿能明细接口

### 6.1 绿能明细列表

- **接口**: `POST /HJEnergy/GetEnergyList`
- **权限**: HJ_ENERGY_TASK_ENERGY_DETAIL_LIST
- **Request**:
```java
class GetEnergyDetailListRequest extends BasePageRequest {
    private Long mallID;       // 商场ID
    private Long userID;       // 用户ID
    private Integer energyType; // 能量类型: 1-获取, 2-消耗
    private String userName;   // 用户名称
    private String mobile;     // 手机号
    private String timeStart;  // 开始时间
    private String timeEnd;    // 结束时间
}
```
- **Response**:
```java
class EnergyDetailResponse {
    private Long id;
    private Long userID;          // 用户ID
    private String userName;      // 用户名称
    private String mobile;        // 手机号
    private Integer energyType;   // 能量类型
    private Integer energyAmount; // 能量值
    private String source;        // 来源/用途
    private LocalDateTime createTime;
}
```

## 7. 碳明细接口

### 7.1 碳明细列表

- **接口**: `POST /HJEnergy/GetCarbonList`
- **权限**: HJ_ENERGY_TASK_CARBON_LIST
- **Request**:
```java
class GetCarbonListRequest extends BasePageRequest {
    private Long mallID;       // 商场ID
    private Long userID;       // 用户ID
    private Integer status;    // 状态: 0-待发放, 1-已发放, 2-发放失败
    private String userName;   // 用户名称
    private String mobile;     // 手机号
    private String timeStart;  // 开始时间
    private String timeEnd;    // 结束时间
}
```
- **Response**:
```java
class CarbonDetailResponse {
    private Long id;
    private Long userID;          // 用户ID
    private String userName;      // 用户名称
    private String mobile;        // 手机号
    private Integer carbonAmount; // 碳值
    private Integer status;       // 状态
    private LocalDateTime createTime;
    private LocalDateTime sendTime;
}
```

### 7.2 发碳重试

- **接口**: `POST /HJEnergy/CarbonRetry`
- **权限**: HJ_ENERGY_TASK_CARBON_RETRY
- **Request**:
```java
class IdRequest {
    private Long id;      // 碳明细ID
    private Long mallID;  // 商场ID
}
```

## 8. 绿能账户接口

### 8.1 绿能账户列表

- **接口**: `POST /HJEnergy/GetUserEnergyList`
- **权限**: HJ_ENERGY_TASK_USER_ENERGY
- **Request**:
```java
class GetUserEnergyListRequest extends BasePageRequest {
    private Long mallID;     // 商场ID
    private String userName; // 用户名称
    private String mobile;   // 手机号
}
```
- **Response**:
```java
class UserEnergyResponse {
    private Long id;
    private Long userID;          // 用户ID
    private String userName;      // 用户名称
    private String mobile;        // 手机号
    private Integer energyBalance; // 能量余额
    private Integer carbonBalance; // 碳值余额
    private LocalDateTime createTime;
    private LocalDateTime updateTime;
}
```

### 8.2 管理员手动调整绿能

- **接口**: `POST /HJEnergy/ModifyEnergyByID`
- **权限**: HJ_ENERGY_TASK_USER_ENERGY_MODIFY
- **Request**:
```java
class ModifyEnergyByIDRequest {
    private Long id;             // 账户ID
    private Long mallID;         // 商场ID
    private Integer energyAmount; // 调整能量值 (正数增加, 负数减少)
    private String reason;        // 调整原因
}