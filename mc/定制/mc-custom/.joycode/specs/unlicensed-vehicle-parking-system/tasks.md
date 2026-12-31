# 实现任务

## 任务概览
- 总任务数: 22
- 任务类别: 开发任务, 数据库任务, 前端任务, 测试任务, 部署任务

---

## 开发任务

### 后端开发

- [ ] 1. 创建项目基础结构和配置
  - 在mc-custom-core模块下创建无牌车功能包结构（controller、service、repository、model、config、exception、util）
  - 在mc-custom-common模块下创建枚举类（PlateStatus、ParkingStatus、PaymentStatus、SyncStatus）和常量类（UnlicensedConstants、LifangApiConstants）
  - 配置立方系统接口地址、重试策略、二维码有效期等参数
  - 创建全局异常处理器（GlobalExceptionHandler）和自定义异常类（UnlicensedException、LifangApiException）
  - _需求: 需求11 系统对接接口_

- [ ] 2. 实现数据模型和Repository层
  - 创建实体类：VirtualPlate、ParkingRecord、PaymentRecord、QRCode、OperationLog
  - 创建DTO类：EntryRequest、EntryResponse、VehicleDTO、FeeDetailDTO、PaymentRequest
  - 创建Repository接口：VirtualPlateRepository、ParkingRecordRepository、PaymentRecordRepository、QRCodeRepository、OperationLogRepository
  - 配置MongoDB索引（唯一索引、复合索引、TTL索引）
  - _需求: 需求10 数据安全与存储_

- [ ] 3. 实现虚拟车牌生成和管理服务
  - 实现VirtualPlateService，包括虚拟车牌生成逻辑（格式符合立方系统要求）
  - 确保虚拟车牌号唯一性校验
  - 实现虚拟车牌与用户账户的绑定逻辑
  - 实现虚拟车牌状态管理（active/expired）
  - _需求: 需求2 虚拟车牌生成_

- [ ] 4. 实现二维码生成和管理功能
  - 实现QRCodeService，包括入场二维码生成逻辑
  - 二维码包含停车场ID、时间戳、签名等信息
  - 实现二维码时效性校验（24小时有效期）
  - 实现二维码状态管理（active/expired）
  - _需求: 需求1 入场二维码生成_

- [ ] 5. 实现立方系统对接服务（LifangApiService）
  - 实现1.22接口调用：虚拟车牌通知接口，发送虚拟车牌号、停车场ID、入场时间
  - 实现1.4接口调用：虚拟车牌查费接口，传入虚拟车牌号，返回停车费用、停车时长
  - 实现缴费通知接口调用，发送虚拟车牌号、缴费金额、缴费时间
  - 配置RestTemplate/Feign客户端，设置超时时间（3秒）
  - 实现接口调用日志记录
  - _需求: 需求4 立方系统入场同步, 需求6 车辆列表与费用查询, 需求8 缴费结果通知与出场确认_

- [ ] 6. 实现重试机制服务
  - 创建RetryService，实现重试策略（最大重试3次，间隔1秒、3秒、5秒）
  - 使用RabbitMQ延迟队列实现异步重试
  - 定义重试类型：ENTRY_SYNC（入场同步）、PAYMENT_NOTIFY（缴费通知）、FEE_QUERY（费用查询）
  - 实现重试失败后的错误日志记录和告警
  - _需求: 需求9 错误处理与重试机制_

- [ ] 7. 实现入场服务（UnlicensedEntryService）
  - 实现扫码入场逻辑：验证二维码有效性、生成虚拟车牌、绑定用户账户
  - 调用LifangApiService同步立方系统（1.22接口）
  - 同步成功：保存停车记录，状态为parking，syncStatus为success
  - 同步失败：加入重试队列，返回处理中状态
  - 实现入场结果查询接口
  - 记录操作日志
  - _需求: 需求3 双入口扫码支持, 需求4 立方系统入场同步_

- [ ] 8. 实现缴费服务（UnlicensedPaymentService）
  - 实现无牌车车辆列表查询：调用1.4接口获取用户名下所有无牌车的停车费用
  - 实现费用明细查询：展示详细的停车费用信息
  - 确保费用查询返回立方系统最新数据，不使用缓存
  - 实现空状态处理：用户名下无无牌车时返回友好提示
  - _需求: 需求5 无牌车缴费入口, 需求6 车辆列表与费用查询_

- [ ] 9. 实现支付服务（PaymentGatewayService）
  - 集成微信支付接口，创建支付订单
  - 集成支付宝支付接口，创建支付订单
  - 实现支付回调处理，更新缴费记录状态
  - 支付成功后调用缴费通知接口通知立方系统
  - 实现支付凭证管理，保存支付流水
  - _需求: 需求7 在线缴费_

- [ ] 10. 实现缴费结果通知和出场确认
  - 缴费成功后实时调用立方系统缴费通知接口
  - 通知成功：更新停车记录状态为paid，通知状态为success
  - 通知失败：加入重试队列，提示"缴费成功，但出场可能受影响"
  - 实现出场超时检测（缴费后超过规定时间未出场）
  - _需求: 需求8 缴费结果通知与出场确认_

- [ ] 11. 实现入场相关Controller（UnlicensedEntryController）
  - POST /api/v1/unlicensed/qrcode/entry：生成入场二维码
  - POST /api/v1/unlicensed/entry/scan：扫码入场
  - GET /api/v1/unlicensed/entry/result/{entryId}：入场结果查询
  - 添加接口参数校验和异常处理
  - 返回统一的响应格式
  - _需求: 需求1 入场二维码生成, 需求2 虚拟车牌生成, 需求3 双入口扫码支持_

- [ ] 12. 实现缴费相关Controller（UnlicensedPaymentController）
  - GET /api/v1/unlicensed/vehicles：查询无牌车列表
  - GET /api/v1/unlicensed/fee/{plateNumber}：查询费用明细
  - POST /api/v1/unlicensed/payment/create：发起支付
  - POST /api/v1/unlicensed/payment/notify：缴费成功通知
  - 添加接口参数校验和异常处理
  - _需求: 需求5 无牌车缴费入口, 需求6 车辆列表与费用查询, 需求7 在线缴费_

- [ ] 13. 实现支付回调Controller（UnlicensedCallbackController）
  - POST /api/v1/unlicensed/payment/callback：支付回调接口
  - 验证支付回调签名
  - 更新缴费记录状态
  - 触发缴费通知流程
  - _需求: 需求7 在线缴费, 需求8 缴费结果通知与出场确认_

- [ ] 14. 实现安全服务（SecurityService）
  - 实现手机号加密和解密（AES算法）
  - 实现二维码签名生成和验证
  - 实现接口签名验证拦截器
  - 实现用户身份认证拦截器
  - _需求: 需求10 数据安全与存储_

---

### 前端开发

- [ ] 15. 创建前端页面基础结构
  - 在mc-custom-host-api/src/main/resources/static/unlicensed/目录下创建5个HTML页面
  - 引入必要的CSS和JS库
  - 创建公共组件（Header、Footer、Button、Modal、Toast）
  - 实现响应式布局基础样式
  - _需求: 需求1-12 所有需求_

- [ ] 16. 实现入场页面（entry.html）
  - 实现加载动画组件，显示"正在为您生成虚拟车牌..."
  - 实现虚拟车牌显示组件，大字体高亮显示
  - 实现入场成功提示页面，显示虚拟车牌号、入场时间、停车场名称
  - 实现错误处理组件，显示错误提示和重试按钮
  - 调用扫码入场接口，处理微信和定制页面两种扫码来源
  - _需求: 需求2 虚拟车牌生成, 需求3 双入口扫码支持, 需求4 立方系统入场同步_

- [ ] 17. 实现缴费列表页面（payment-list.html）
  - 实现车辆卡片组件，显示虚拟车牌号、停车场名称、入场时间、停车时长、停车费用
  - 实现车辆列表展示，卡片式布局
  - 实现加载状态和空状态展示
  - 实现刷新功能，点击刷新按钮重新查询费用
  - 实现点击车辆卡片跳转到缴费详情页
  - _需求: 需求5 无牌车缴费入口, 需求6 车辆列表与费用查询_

- [ ] 18. 实现缴费详情页面（payment-detail.html）
  - 实现费用明细展示：虚拟车牌号、停车场名称、入场时间、停车时长、计费规则、应付金额
  - 实现支付方式选择器（微信支付、支付宝）
  - 实现"立即缴费"按钮，固定在底部
  - 调用发起支付接口，跳转到支付页面
  - _需求: 需求7 在线缴费_

- [ ] 19. 实现缴费成功页面（payment-success.html）
  - 实现成功图标展示（绿色对勾）
  - 显示缴费金额、缴费时间、停车场名称、虚拟车牌号
  - 显示"请于X分钟内驾车离场"提示
  - 实现"查看订单详情"按钮
  - 可选：显示出场二维码区域
  - _需求: 需求7 在线缴费, 需求8 缴费结果通知与出场确认_

- [ ] 20. 实现错误页面（error.html）
  - 实现错误图标展示（红色感叹号）
  - 显示错误标题和错误详情
  - 实现"重试"按钮，重新执行失败的操作
  - 实现"联系客服"按钮，提供客服联系方式
  - 支持不同错误类型的展示（网络异常、入场失败、缴费失败等）
  - _需求: 需求9 错误处理与重试机制_

---

## 测试任务

- [ ] 21. 编写单元测试和集成测试
  - 编写VirtualPlateService单元测试，验证虚拟车牌生成和唯一性
  - 编写UnlicensedEntryService单元测试，验证入场流程和同步逻辑
  - 编写UnlicensedPaymentService单元测试，验证缴费流程
  - 编写LifangApiService单元测试，Mock立方系统接口
  - 编写Controller集成测试，使用MockMvc测试所有REST接口
  - 编写重试机制测试，验证重试逻辑和失败处理
  - 目标覆盖率：核心业务逻辑 >= 80%
  - _需求: 需求1-12 所有需求_

---

## 部署任务

- [ ] 22. 配置部署和监控
  - 配置MongoDB索引和TTL索引（操作日志保留6个月）
  - 配置RabbitMQ延迟队列和死信队列
  - 配置Redis缓存策略
  - 配置立方系统接口地址和超时参数
  - 配置微信支付和支付宝支付参数
  - 配置监控告警规则（入场成功率、缴费成功率、接口响应时间、接口调用失败率）
  - 配置日志收集和ELK分析
  - _需求: 需求10 数据安全与存储, 需求12 性能与并发要求_