# MPPutInCoupon V2 Controller 逻辑下沉设计

## 目标

将 `MPPutInCouponV2Controller` 全部接口的业务协调逻辑迁移至
`MPPutInCouponV2Service`，使 Controller 仅保留 HTTP 路由、权限、Swagger
描述、请求参数接收和 Service 调用。

## 范围

- Controller 的全部接口统一委托给 `MPPutInCouponV2Service`。
- 用户上下文统一在 Service 中通过 `AuthContextUtil.getCurrentUser()` 获取。
- 参数默认值、DTO/实体组装、导出防重、结果转换和配置校验迁移至 Service。
- 删除 Controller 内已迁移完成的大段注释旧实现。
- V2 Service 继续复用现有 `MPPutInCouponService`、`UserExportTaskService`、
  `CardVoucherRuleService` 等能力，不下沉或复制 Repository 逻辑。

## 不变项

- 接口路径、HTTP 方法、权限注解和 Swagger 描述不变。
- 请求与响应类型、默认分页参数、错误码、提示文案和业务行为不变。
- 不增加新的抽象层、依赖或数据访问实现。

## 数据流

请求进入 Controller 后，Controller 将完整参数对象传给 V2 Service。V2
Service 获取当前用户和配置，完成参数转换及业务协调，再返回原有
`BizResult`。Controller 直接返回该结果。

## 异常与验证

保持现有空用户、配置错误及底层服务异常的处理语义。完成后编译
`mc-cardvoucher-mp-service` 与 `mc-cardvoucher-mp-website` 及其依赖，确认
跨模块依赖、方法签名和导入均正确。
