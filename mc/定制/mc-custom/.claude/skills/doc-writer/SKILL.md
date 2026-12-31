# 技术文档编写

## 触发条件

当需要为代码添加或更新文档时使用：
- 为类、方法添加 JavaDoc 注释
- 创建或更新 README.md
- 编写 API 接口文档
- 编写模块说明文档

## 编写规范

### JavaDoc 注释

```java
/**
 * 光环集团宠物管理C端服务
 * 提供宠物CRUD、品种查询、协议查询等功能
 */
@Service
public class GHService extends ServiceBase {

    /**
     * 获取当前会员宠物列表
     * @param request 请求参数，包含用户ID和商场ID
     * @return 宠物列表响应
     */
    public GHPetListResponse getPetList(BaseUserIdRequest request) {
        // ...
    }
}
```

### Controller 注解文档

```java
@Api(tags = "光环集团宠物管理接口")
@ApiOperation("获取品种列表")
```

### README 结构

```markdown
# 模块名称

## 概述
简要说明模块功能

## 接口列表
| 路径 | 方法 | 说明 |
|------|------|------|

## 依赖
- 依赖的服务/模块

## 配置
需要的配置项说明
```

## 风格要求

- 清晰、简洁、专业
- 使用 Markdown 格式
- 注释使用中文
- 示例代码必须可运行
- 关注"为什么"而不仅是"做什么"
