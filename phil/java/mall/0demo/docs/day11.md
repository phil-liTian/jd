# Day11：Web 开发与规范

对应第 11 天，建议 5 小时。运行 `bash run.sh day11`，用 requests.http 或 Swagger 调用用户接口，断点从 UserController 跟到 UserService。

## 用户接口

| 方法 | 路径 | 功能 |
| --- | --- | --- |
| GET | /api/users?keyword=&page=1&size=10 | 条件分页 |
| GET | /api/users/{id} | 查询用户 |
| POST | /api/users | 创建用户，成功 201 |
| PUT | /api/users/{id} | 更新用户名和邮箱 |
| DELETE | /api/users/{id} | 逻辑删除 |
| GET | /api/users/{id}/detail | 关联角色 |

POST/PUT 的 JSON 形如 `{"username":"同学","email":"student@example.com"}`。邮箱有唯一约束，重复创建返回 409。不存在的用户返回 404；参数非法返回 400；缺少 token 返回 401。

## 校验与统一返回

UserRequest 用 @NotBlank/@Size/@Email 声明字段约束，Controller 的 @Valid 触发请求体校验。Controller 的 @Validated 配合 @Min/@Max/@Positive 校验方法参数。分页大小限制在 1–100，防止一次返回过多记录。

ApiResponse 包含 code、message、data、traceId。GlobalExceptionHandler 使用 @RestControllerAdvice 统一处理校验、业务、唯一约束与未知异常。日志保留诊断信息，但 HTTP 响应不直接暴露堆栈和 SQL。

区分 HTTP 状态与业务 code：响应体是统一结构，不代表所有请求都返回 200。用户列表成功是 200，创建成功是 201，失败使用相应的 4xx/5xx。

## Filter 与 Interceptor

请求进入后，TraceIdFilter 先建立 MDC 和响应头，然后 DispatcherServlet 定位处理器，LoginInterceptor.preHandle 检查 token，之后才执行 Controller。Filter 是 Servlet 层机制，能覆盖更广的请求；Interceptor 是 Spring MVC 的处理器拦截机制，可以看到 handler。

拦截器直接拒绝请求时不会进入 ControllerAdvice，因此 LoginInterceptor 自己输出 ApiResponse 错误结构。关闭请求时 Filter 用 finally 清理 MDC，线程复用也不会串 traceId。

本例学习 token 固定为 learning-token。完整认证系统应有密码校验、token 过期和权限管理，此处重点是理解拦截发生的位置。

## 接口文档与调试

访问 `http://127.0.0.1:8081/swagger-ui/index.html`，Authorize 填 learning-token。springdoc 根据 Controller、参数与 @Operation/@Schema 生成文档。JSON 文档在 /v3/api-docs。requests.http 提供可以顺序执行的 curl 等价用例。

断点建议：TraceIdFilter.doFilterInternal → LoginInterceptor.preHandle → UserController.create → UserService.create → TimingAspect.measure。校验失败时观察 Controller 方法为什么没有执行。

## 练习与验收

构造空用户名、非法邮箱、page=0、不存在 ID 和重复邮箱，核对状态码、响应结构和 traceId。新增查询条件并补文档。解释 Filter/Interceptor 区别，DTO/实体区别，以及为什么校验不能只依赖前端。
