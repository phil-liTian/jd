# 设计文档

## 1. 技术架构

### 1.1 技术选型

本项目基于现有mc-custom项目架构，采用成熟的技术栈：

**后端技术栈：**
- 框架：Spring Boot 2.x
- 数据库：MongoDB（主数据存储）+ MySQL（辅助存储）
- 缓存：Redis（会话管理、缓存）
- 消息队列：RabbitMQ（异步通知）
- HTTP客户端：RestTemplate / Feign（立方系统对接）
- 日志：SLF4J + Logback

**前端技术栈：**
- 移动端Web：响应式H5页面
- 微信集成：微信JS-SDK
- 支付：微信支付、支付宝支付

**部署环境：**
- 应用服务器：内部服务器集群
- 数据库：MongoDB副本集 + MySQL主从
- 缓存：Redis集群

### 1.2 系统架构

```mermaid
graph TB
    subgraph 用户层
        A1[微信扫一扫]
        A2[定制页面扫码]
    end
    
    subgraph 前端层
        B1[入场页面]
        B2[缴费列表页]
        B3[缴费详情页]
        B4[缴费成功页]
        B5[错误页面]
    end
    
    subgraph 网关层
        C1[API网关]
    end
    
    subgraph 应用层
        D1[入场服务]
        D2[缴费服务]
        D3[支付服务]
        D4[同步服务]
    end
    
    subgraph 数据层
        E1[MongoDB]
        E2[Redis]
        E3[MySQL]
    end
    
    subgraph 外部系统
        F1[立方停车系统]
        F2[微信支付]
        F3[支付宝支付]
    end
    
    A1 --> B1
    A2 --> B1
    B1 --> C1
    B2 --> C1
    B3 --> C1
    B4 --> C1
    B5 --> C1
    
    C1 --> D1
    C1 --> D2
    C1 --> D3
    
    D1 --> E1
    D1 --> E2
    D1 --> F1
    
    D2 --> E1
    D2 --> F1
    
    D3 --> E1
    D3 --> F2
    D3 --> F3
    
    D4 --> E1
    D4 --> F1
    
    D1 --> D4
    D3 --> D4
```

### 1.3 核心模块描述

**入场服务模块（Entry Service）：**
- 负责入场二维码生成与管理
- 虚拟车牌生成与绑定
- 立方系统入场同步（1.22接口）

**缴费服务模块（Payment Service）：**
- 无牌车费用查询（1.4接口）
- 车辆列表展示
- 缴费流程管理

**支付服务模块（Payment Gateway）：**
- 多支付方式集成（微信、支付宝）
- 支付状态回调处理
- 支付凭证管理

**同步服务模块（Sync Service）：**
- 立方系统数据同步
- 缴费结果通知
- 重试机制管理

### 1.4 技术依赖关系

```mermaid
graph LR
    A[用户扫码] --> B[入场服务]
    B --> C[虚拟车牌生成]
    C --> D[MongoDB存储]
    C --> E[Redis缓存]
    B --> F[立方系统同步]
    F --> G[重试队列]
    
    H[用户缴费] --> I[缴费服务]
    I --> J[费用查询]
    J --> K[立方系统]
    I --> L[支付服务]
    L --> M[微信/支付宝]
    L --> N[同步服务]
    N --> K
```

---

## 2. 详细设计

### 2.1 前端设计

#### 2.1.1 UI设计规范

**设计原则：**
- 简洁直观：减少用户操作步骤，核心信息突出显示
- 响应式布局：适配各种移动设备屏幕
- 即时反馈：所有操作都有明确的加载和结果反馈
- 错误友好：清晰的错误提示和重试机制

**色彩方案：**
- 主色调：品牌蓝色 #1890FF
- 成功色：绿色 #52C41A
- 警告色：橙色 #FAAD14
- 错误色：红色 #F5222D
- 文字色：深灰 #333333
- 辅助色：浅灰 #999999

**字体规范：**
- 标题：18-24px 加粗
- 正文：14-16px 常规
- 辅助文字：12px 浅色

#### 2.1.2 组件设计

**入场页面组件：**
```
EntryPage/
├── LoadingAnimation      # 加载动画组件
├── VirtualPlateDisplay   # 虚拟车牌显示组件
├── SuccessMessage        # 成功提示组件
└── ErrorHandling         # 错误处理组件
```

**缴费页面组件：**
```
PaymentPage/
├── VehicleCard           # 车辆卡片组件
├── FeeDetail             # 费用明细组件
├── PaymentButton         # 缴费按钮组件
├── PaymentMethodSelector # 支付方式选择器
└── EmptyState            # 空状态组件
```

**公共组件：**
```
Common/
├── Header                # 页面头部
├── Footer                # 页面底部
├── Button                # 通用按钮
├── Modal                 # 弹窗组件
├── Toast                 # 提示组件
└── QRCodeScanner         # 扫码组件
```

#### 2.1.3 状态管理

**入场流程状态：**
```javascript
{
  entryState: {
    loading: false,           // 是否加载中
    qrCodeValid: true,        // 二维码是否有效
    virtualPlate: null,       // 虚拟车牌号
    entryTime: null,          // 入场时间
    syncStatus: 'pending',    // 同步状态
    error: null               // 错误信息
  }
}
```

**缴费流程状态：**
```javascript
{
  paymentState: {
    vehicles: [],             // 车辆列表
    selectedVehicle: null,    // 选中的车辆
    feeDetail: null,          // 费用明细
    paymentMethod: 'wechat',  // 支付方式
    paymentStatus: 'idle',    // 支付状态
    error: null               // 错误信息
  }
}
```

#### 2.1.4 路由设计

```
/unlicensed-entry          # 入场页面
/unlicensed-payment        # 缴费列表页
/unlicensed-payment/:id    # 缴费详情页
/unlicensed-success        # 缴费成功页
/unlicensed-error          # 错误页面
```

### 2.2 后端设计

#### 2.2.1 API接口设计

**入场相关接口：**

```yaml
# 生成入场二维码
POST /api/v1/unlicensed/qrcode/entry
Request:
  parkingLotId: string      # 停车场ID
  operatorId: string        # 操作员ID
Response:
  qrCodeId: string          # 二维码ID
  qrCodeUrl: string         # 二维码链接
  expireTime: datetime      # 过期时间

# 扫码入场
POST /api/v1/unlicensed/entry/scan
Request:
  qrCodeId: string          # 二维码ID
  scanSource: string        # 扫码来源（wechat/custom）
  userId: string            # 用户ID
Response:
  virtualPlate: string      # 虚拟车牌号
  entryTime: datetime       # 入场时间
  parkingLotName: string    # 停车场名称
  syncStatus: string        # 同步状态

# 入场结果查询
GET /api/v1/unlicensed/entry/result/{entryId}
Response:
  entryId: string
  virtualPlate: string
  entryTime: datetime
  syncStatus: string
  parkingLotName: string
```

**缴费相关接口：**

```yaml
# 查询无牌车列表
GET /api/v1/unlicensed/vehicles
Request:
  userId: string            # 用户ID
Response:
  vehicles: [
    {
      plateNumber: string   # 虚拟车牌号
      parkingLotId: string
      parkingLotName: string
      entryTime: datetime
      duration: integer     # 停车时长（分钟）
      fee: decimal          # 停车费用
      status: string        # 状态
    }
  ]

# 查询费用明细
GET /api/v1/unlicensed/fee/{plateNumber}
Response:
  plateNumber: string
  parkingLotName: string
  entryTime: datetime
  exitTime: datetime        # 预计出场时间
  duration: integer
  fee: decimal
  feeRules: string          # 计费规则说明

# 发起支付
POST /api/v1/unlicensed/payment/create
Request:
  plateNumber: string
  userId: string
  paymentMethod: string     # wechat/alipay
Response:
  paymentId: string
  paymentUrl: string        # 支付链接
  amount: decimal

# 支付回调
POST /api/v1/unlicensed/payment/callback
Request:
  paymentId: string
  status: string
  transactionId: string
Response:
  success: boolean

# 缴费成功通知
POST /api/v1/unlicensed/payment/notify
Request:
  plateNumber: string
  paymentId: string
  amount: decimal
  paymentTime: datetime
Response:
  success: boolean
```

**立方系统对接接口：**

```yaml
# 1.22 虚拟车牌通知接口（调用立方系统）
POST /api/lifang/v1.22/vehicle/notify
Request:
  virtualPlate: string      # 虚拟车牌号
  parkingLotId: string      # 停车场ID
  entryTime: datetime       # 入场时间
  userId: string            # 用户ID
Response:
  success: boolean
  message: string

# 1.4 虚拟车牌查费接口（调用立方系统）
GET /api/lifang/v1.4/vehicle/fee
Request:
  virtualPlate: string      # 虚拟车牌号
Response:
  plateNumber: string
  parkingLotName: string
  entryTime: datetime
  duration: integer
  fee: decimal

# 缴费通知接口（调用立方系统）
POST /api/lifang/payment/notify
Request:
  virtualPlate: string
  paymentId: string
  amount: decimal
  paymentTime: datetime
Response:
  success: boolean
```

#### 2.2.2 数据模型设计

**用户表（User）：**
```javascript
{
  _id: ObjectId,                    // 用户ID
  phone: String,                    // 手机号（加密）
  nickname: String,                 // 昵称
  openid: String,                   // 微信openid
  createTime: Date,                 // 创建时间
  updateTime: Date                  // 更新时间
}
```

**虚拟车牌表（VirtualPlate）：**
```javascript
{
  _id: ObjectId,                    // 车牌ID
  plateNumber: String,              // 虚拟车牌号（唯一索引）
  userId: String,                   // 关联用户ID
  parkingLotId: String,             // 停车场ID
  status: String,                   // 状态：active/expired
  createTime: Date,                 // 创建时间
  bindTime: Date,                   // 绑定时间
  expireTime: Date                  // 过期时间
}

// 索引
{ plateNumber: 1 }                  // 唯一索引
{ userId: 1, status: 1 }            // 复合索引
{ createTime: -1 }                  // 时间索引
```

**停车记录表（ParkingRecord）：**
```javascript
{
  _id: ObjectId,                    // 记录ID
  plateNumber: String,              // 虚拟车牌号
  parkingLotId: String,             // 停车场ID
  parkingLotName: String,           // 停车场名称
  userId: String,                   // 用户ID
  entryTime: Date,                  // 入场时间
  exitTime: Date,                   // 出场时间
  duration: Number,                 // 停车时长（分钟）
  fee: Decimal128,                  // 停车费用
  status: String,                   // 状态：parking/paid/exited
  qrCodeId: String,                 // 入场二维码ID
  syncStatus: String,               // 同步状态：pending/success/failed
  syncRetryCount: Number,           // 同步重试次数
  createTime: Date,                 // 创建时间
  updateTime: Date                  // 更新时间
}

// 索引
{ plateNumber: 1, status: 1 }       // 复合索引
{ userId: 1, createTime: -1 }       // 用户查询索引
{ status: 1, createTime: -1 }       // 状态查询索引
```

**缴费记录表（PaymentRecord）：**
```javascript
{
  _id: ObjectId,                    // 缴费ID
  recordId: String,                 // 停车记录ID
  plateNumber: String,              // 车牌号
  userId: String,                   // 用户ID
  amount: Decimal128,               // 缴费金额
  paymentMethod: String,            // 支付方式：wechat/alipay
  transactionId: String,            // 第三方交易号
  paymentTime: Date,                // 缴费时间
  status: String,                   // 状态：success/failed
  notifyStatus: String,             // 通知状态：pending/success/failed
  notifyRetryCount: Number,         // 通知重试次数
  createTime: Date,                 // 创建时间
  updateTime: Date                  // 更新时间
}

// 索引
{ recordId: 1 }                     // 记录索引
{ userId: 1, paymentTime: -1 }      // 用户查询索引
{ status: 1 }                       // 状态索引
```

**二维码表（QRCode）：**
```javascript
{
  _id: ObjectId,                    // 二维码ID
  qrCodeUrl: String,                // 二维码链接
  type: String,                     // 类型：entry/exit
  parkingLotId: String,             // 停车场ID
  status: String,                   // 状态：active/expired
  expireTime: Date,                 // 过期时间
  createTime: Date,                 // 创建时间
  updateTime: Date                  // 更新时间
}

// 索引
{ qrCodeUrl: 1 }                    // 唯一索引
{ parkingLotId: 1, status: 1 }      // 停车场索引
```

**操作日志表（OperationLog）：**
```javascript
{
  _id: ObjectId,
  operationType: String,            // 操作类型
  userId: String,                   // 用户ID
  plateNumber: String,              // 车牌号
  operationTime: Date,              // 操作时间
  operationResult: String,          // 操作结果
  errorMessage: String,             // 错误信息
  requestParams: Object,            // 请求参数
  responseResult: Object,           // 响应结果
  createTime: Date                  // 创建时间
}

// 索引
{ userId: 1, operationTime: -1 }    // 用户查询索引
{ operationType: 1, operationTime: -1 } // 类型查询索引
{ createTime: -1 }                  // 时间索引（TTL索引，6个月）
}

// TTL索引
{ createTime: 1 }                   // 设置expireAfterSeconds: 15552000 (180天)
```

#### 2.2.3 业务逻辑设计

**入场流程：**

```mermaid
sequenceDiagram
    participant User as 用户
    participant Frontend as 前端
    participant Backend as 后端
    participant MongoDB as 数据库
    participant Redis as 缓存
    participant Lifang as 立方系统
    
    User->>Frontend: 扫描入场二维码
    Frontend->>Backend: POST /entry/scan
    Backend->>MongoDB: 验证二维码有效性
    MongoDB-->>Backend: 二维码信息
    Backend->>Backend: 生成虚拟车牌
    Backend->>MongoDB: 保存虚拟车牌
    Backend->>MongoDB: 保存停车记录(status=parking)
    Backend->>Lifang: 调用1.22接口通知
    alt 同步成功
        Lifang-->>Backend: success=true
        Backend->>MongoDB: 更新syncStatus=success
        Backend-->>Frontend: 返回入场成功
        Frontend-->>User: 显示入场成功页面
    else 同步失败
        Lifang-->>Backend: success=false
        Backend->>Redis: 加入重试队列
        Backend-->>Frontend: 返回处理中
        Frontend-->>User: 显示入场处理中
    end
```

**缴费流程：**

```mermaid
sequenceDiagram
    participant User as 用户
    participant Frontend as 前端
    participant Backend as 后端
    participant Lifang as 立方系统
    participant Payment as 支付系统
    
    User->>Frontend: 点击无牌车缴费
    Frontend->>Backend: GET /vehicles
    Backend->>Lifang: 调用1.4接口查费
    Lifang-->>Backend: 返回费用信息
    Backend-->>Frontend: 返回车辆列表
    Frontend-->>User: 显示车辆列表
    
    User->>Frontend: 选择车辆并缴费
    Frontend->>Backend: POST /payment/create
    Backend->>Payment: 创建支付订单
    Payment-->>Backend: 返回支付链接
    Backend-->>Frontend: 返回支付信息
    Frontend-->>User: 跳转支付页面
    
    User->>Payment: 完成支付
    Payment->>Backend: 支付回调通知
    Backend->>MongoDB: 更新缴费记录
    Backend->>Lifang: 缴费成功通知
    Lifang-->>Backend: 确认通知
    Backend-->>Frontend: 返回缴费成功
    Frontend-->>User: 显示缴费成功页面
```

#### 2.2.4 重试机制设计

**重试策略：**
```java
public class RetryPolicy {
    // 最大重试次数
    private static final int MAX_RETRY_COUNT = 3;
    
    // 重试间隔（毫秒）
    private static final long[] RETRY_INTERVALS = {1000, 3000, 5000};
    
    // 需要重试的操作类型
    public enum RetryType {
        ENTRY_SYNC,          // 入场同步
        PAYMENT_NOTIFY,      // 缴费通知
        FEE_QUERY            // 费用查询
    }
    
    // 重试逻辑
    public void retry(RetryType type, String operationId) {
        // 使用RabbitMQ延迟队列实现重试
        // 失败后加入延迟队列，到时间后重新执行
        // 超过最大重试次数后标记为失败
    }
}
```

**重试队列配置：**
```yaml
rabbitmq:
  queues:
    - name: retry.queue
      ttl: 60000              # 消息过期时间60秒
      dead-letter-exchange: retry.dlx
    - name: retry.dlx.queue
      # 死信队列，超过重试次数的消息
```

#### 2.2.5 安全解决方案设计

**数据加密：**
```java
// 敏感信息加密
public class SecurityService {
    
    // 手机号加密存储
    public String encryptPhone(String phone) {
        return AESUtil.encrypt(phone, secretKey);
    }
    
    // 手机号解密展示
    public String decryptPhone(String encryptedPhone) {
        return AESUtil.decrypt(encryptedPhone, secretKey);
    }
    
    // 二维码签名验证
    public boolean verifyQRCode(String qrCodeId, String signature) {
        // 验证二维码签名，防止伪造
        String expectedSignature = generateSignature(qrCodeId, secretKey);
        return expectedSignature.equals(signature);
    }
}
```

**接口安全：**
```java
// 接口签名验证
@Aspect
public class ApiSecurityAspect {
    
    @Before("execution(* com.jd.mallcoo.custom.controller.*.*(..))")
    public void verifySignature(JoinPoint joinPoint) {
        // 验证时间戳（防重放攻击）
        // 验证签名（防篡改）
        // 验证用户token
    }
}
```

**二维码时效性：**
```java
public class QRCodeService {
    
    // 二维码有效期：24小时
    private static final long QRCODE_EXPIRE_TIME = 24 * 60 * 60 * 1000;
    
    public QRCode generateQRCode(String parkingLotId) {
        QRCode qrCode = new QRCode();
        qrCode.setParkingLotId(parkingLotId);
        qrCode.setCreateTime(new Date());
        qrCode.setExpireTime(new Date(System.currentTimeMillis() + QRCODE_EXPIRE_TIME));
        qrCode.setStatus("active");
        
        // 生成签名，防止篡改
        String signature = generateSignature(qrCode);
        qrCode.setSignature(signature);
        
        return qrCodeRepository.save(qrCode);
    }
}
```

### 2.3 目录结构设计

```
mc-custom-core/
├── src/main/java/com/jd/mallcoo/custom/
│   ├── controller/                      # 控制器层
│   │   ├── UnlicensedEntryController.java
│   │   ├── UnlicensedPaymentController.java
│   │   └── UnlicensedCallbackController.java
│   ├── service/                         # 服务层
│   │   ├── UnlicensedEntryService.java
│   │   ├── UnlicensedPaymentService.java
│   │   ├── VirtualPlateService.java
│   │   ├── LifangApiService.java
│   │   ├── PaymentGatewayService.java
│   │   └── RetryService.java
│   ├── repository/                      # 数据访问层
│   │   ├── VirtualPlateRepository.java
│   │   ├── ParkingRecordRepository.java
│   │   ├── PaymentRecordRepository.java
│   │   ├── QRCodeRepository.java
│   │   └── OperationLogRepository.java
│   ├── model/                           # 数据模型
│   │   ├── entity/
│   │   │   ├── VirtualPlate.java
│   │   │   ├── ParkingRecord.java
│   │   │   ├── PaymentRecord.java
│   │   │   ├── QRCode.java
│   │   │   └── OperationLog.java
│   │   └── dto/
│   │       ├── EntryRequest.java
│   │       ├── EntryResponse.java
│   │       ├── VehicleDTO.java
│   │       ├── FeeDetailDTO.java
│   │       └── PaymentRequest.java
│   ├── config/                          # 配置类
│   │   ├── RetryConfig.java
│   │   ├── SecurityConfig.java
│   │   └── LifangApiConfig.java
│   ├── exception/                       # 异常处理
│   │   ├── UnlicensedException.java
│   │   ├── LifangApiException.java
│   │   └── GlobalExceptionHandler.java
│   └── util/                            # 工具类
│       ├── VirtualPlateGenerator.java
│       ├── QRCodeUtil.java
│       └── SecurityUtil.java

mc-custom-host-api/
├── src/main/resources/
│   └── static/
│       └── unlicensed/                  # 前端页面
│           ├── entry.html               # 入场页面
│           ├── payment-list.html        # 缴费列表页
│           ├── payment-detail.html      # 缴费详情页
│           ├── payment-success.html     # 缴费成功页
│           └── error.html               # 错误页面

mc-custom-common/
├── src/main/java/com/jd/mallcoo/custom/common/
│   ├── enums/                           # 枚举类
│   │   ├── PlateStatus.java
│   │   ├── ParkingStatus.java
│   │   ├── PaymentStatus.java
│   │   └── SyncStatus.java
│   └── constants/                       # 常量类
│       ├── UnlicensedConstants.java
│       └── LifangApiConstants.java
```

---

## 3. 质量保证

### 3.1 测试策略

**单元测试：**
- 覆盖率要求：核心业务逻辑 >= 80%
- 重点测试：虚拟车牌生成、重试机制、费用计算、安全加密

**集成测试：**
- API接口测试：使用MockMvc测试所有REST接口
- 立方系统对接测试：Mock立方系统接口进行测试
- 数据库操作测试：使用内嵌MongoDB进行测试

**性能测试：**
- 并发测试：模拟1000并发用户
- 响应时间测试：入场流程 < 5秒，缴费流程 < 30秒
- 压力测试：持续高并发场景下的系统稳定性

**安全测试：**
- 接口签名验证测试
- 二维码时效性测试
- 敏感数据加密测试
- SQL注入、XSS攻击防护测试

### 3.2 性能优化计划

**数据库优化：**
- 合理设计索引，确保查询性能
- 使用MongoDB副本集，读写分离
- 热点数据使用Redis缓存

**接口优化：**
- 立方系统接口调用使用连接池
- 异步处理非关键路径操作
- 批量查询减少接口调用次数

**前端优化：**
- 页面静态资源CDN加速
- 图片懒加载
- 关键路径预加载

### 3.3 安全保护措施

**数据安全：**
- 敏感信息（手机号、支付信息）加密存储
- 数据库访问权限控制
- 定期数据备份

**接口安全：**
- HTTPS加密传输
- 接口签名验证
- 请求频率限制
- 用户身份认证

**业务安全：**
- 二维码时效性验证
- 虚拟车牌唯一性校验
- 支付金额二次验证
- 异常操作监控告警

### 3.4 监控和告警计划

**监控指标：**
- 系统指标：CPU、内存、磁盘使用率
- 业务指标：入场成功率、缴费成功率、接口响应时间
- 接口指标：立方系统接口调用成功率、支付接口成功率

**告警规则：**
- 入场成功率 < 95%，发送告警
- 接口响应时间 > 5秒，发送告警
- 立方系统接口调用失败率 > 5%，发送告警
- 支付失败率 > 3%，发送告警

**日志管理：**
- 所有操作记录详细日志
- 错误日志单独收集
- 日志保留6个月
- 使用ELK进行日志分析