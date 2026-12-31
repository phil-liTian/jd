# C# 客户端到 Java 客户端转换完成总结

## 转换概述

本次转换已完成将 .NET 项目中的 Client.GetInstance 模式客户端转换为 Java 的 RetrofitClient 接口。

## 转换统计

- **客户端接口数量**: 20 个
- **DTO 类数量**: 95 个
- **总文件数量**: 115 个
- **方法总数**: 84 个

## 已转换的客户端列表

### 本地定义的客户端 (4个)

| C# 客户端 | Java 客户端 | 方法数 | DTO数 |
|-----------|-------------|--------|-------|
| Mc.Catering.Client.APIClient | CateringClient | 3 | 6 |
| Mc.MeiTuan.APIClient | MeiTuanClient | 2 | 3 |
| Mc.Content.Client.APIClient | ContentClient | 1 | 2 |
| Mc.Mall.MP.WebSite.Util.ReadApiClient | ReadClient | 1 | 2 |

### NuGet 包引用的客户端 (16个)

| C# 客户端 | Java 客户端 | 方法数 | DTO数 |
|-----------|-------------|--------|-------|
| Mc.OPService.Client.APIClient | OPServiceClient | 28 | 30+ |
| Mc.Coupon.API.Client.V1.CouponAPIClient | CouponClient | 5 | 8 |
| Mc.Mall.Client.APIClient | MallClient | 7 | 10 |
| Mc.ClientUser.Service.Client.APIClient | ClientUserClient | 8 | 10 |
| MPUserIdentity.AuthService.Client.AuthAPIClient | AuthClient | 12 | 14 |
| Mc.AppStore.Client.APIClient | AppStoreClient | 1 | 1 |
| Mc.Tuan.Service.Client.APIClient | TuanClient | 3 | 5 |
| Mc.Gift.Client.APIClient | GiftClient | 2 | 5 |
| Mc.Lottery.Service.Client.APIClient | LotteryClient | 1 | 2 |
| Mc.Brand.Client.APIClient | BrandClient | 1 | 2 |
| Mallcoo.PMS.Client.APIClient | PmsClient | 1 | 2 |
| ShoppingMall.Service.Client.APIClient | ShoppingMallClient | 2 | 4 |
| Mallcoo.Fun.Service.Client.APIClient | FunClient | 2 | 4 |
| Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient | LiteAppClient | 3 | 5 |
| Mc.TaobaoProxy.Client.APIClient | TaobaoProxyClient | 3 | 5 |
| Mc.Custom.Client.APIClient | CustomClient | 1 | 2 |

## 目录结构

```
D:\WorkSpace\mallcoo.mall.core\java\mc-mall-mp\mc-mall-mp-common\src\main\java\com\jd\mallcoo\mp\common\client\
├── catering/
│   ├── CateringClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetOrderRulesRequest.java
│       │   ├── GetOrderDishesStatusRequest.java
│       │   └── OpenVipRequest.java
│       └── response/
│           ├── GetOrderRulesModel.java
│           ├── GetOrderDishesStatusModel.java
│           └── ResponseModel.java
├── meituan/
│   ├── MeiTuanClient.java
│   └── dto/
│       ├── request/
│       │   ├── AppKeyRequest.java
│       │   └── SessionAuthorizationRequest.java
│       └── response/
│           └── AppKeyModel.java
├── content/
│   ├── ContentClient.java
│   └── dto/
│       ├── request/
│       │   └── GetCategoryListRequest.java
│       └── response/
│           └── GetCategoryListModel.java
├── read/
│   ├── ReadClient.java
│   └── dto/
│       ├── request/
│       │   └── GetLotteryListRequest.java
│       └── response/
│           └── LotteryItemModel.java
├── opservice/
│   ├── OPServiceClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetAppConfigsRequest.java
│       │   ├── SaveAppConfigRequest.java
│       │   ├── UpdateAppConfigStatusRequest.java
│       │   └── ... (更多请求DTO)
│       └── response/
│           ├── AppConfigModel.java
│           ├── WxMiniAppModel.java
│           └── ... (更多响应DTO)
├── coupon/
│   ├── CouponClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetPutListByIDsRequest.java
│       │   ├── PutInCouponBatchRequest.java
│       │   ├── GetCouponRuleListRequest.java
│       │   ├── GetCouponConfigRequest.java
│       │   └── OperatingCouponConfigRequest.java
│       └── response/
│           ├── PutInCouponManageModel.java
│           ├── CouponRuleModel.java
│           └── CouponConfigModel.java
├── mall/
│   ├── MallClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetSysFuncOptionListRequest.java
│       │   ├── UpdateSysfunctionResRequest.java
│       │   ├── GetSysfunctionResListRequest.java
│       │   ├── GetSysfunctionUrlRequest.java
│       │   ├── GetSysfunctionUrlListRequest.java
│       │   ├── GetMallInfoRequest.java
│       │   └── GetRegionListRequest.java
│       └── response/
│           ├── SysFuncOptionModel.java
│           ├── SysfunctionResModel.java
│           ├── SysfunctionUrlModel.java
│           ├── MallInfoModel.java
│           └── RegionModel.java
├── clientuser/
│   ├── ClientUserClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetMallCardSettingRequest.java
│       │   ├── GetUserRequest.java
│       │   ├── GetMallCardRequest.java
│       │   ├── InitMemberCardConfigRequest.java
│       │   └── InitMallCardSettingRequest.java
│       └── response/
│           ├── MallCardSettingModel.java
│           ├── UserModel.java
│           └── MallCardModel.java
├── auth/
│   ├── AuthClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetCmsUserByIDRequest.java
│       │   ├── HavePermissionRequest.java
│       │   ├── IsSuperModelAdminRequest.java
│       │   ├── GetUserPermissionRequest.java
│       │   ├── UserNameIsExistsRequest.java
│       │   ├── GetCMSUserByNameRequest.java
│       │   ├── GetAllCMSUserByNameRequest.java
│       │   ├── GetAllCMSUserByMobileRequest.java
│       │   ├── GetRoleByNameRequest.java
│       │   ├── UserMobileIsExistsRequest.java
│       │   ├── CmsUserInsertRequest.java
│       │   └── LogoutRequest.java
│       └── response/
│           ├── CmsUserModel.java
│           ├── PermissionModel.java
│           └── RoleModel.java
├── appstore/
│   ├── AppStoreClient.java
│   └── dto/
│       ├── request/
│       │   └── MallPluginIsGrantedRequest.java
│       └── response/
├── tuan/
│   ├── TuanClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetCategorysRequest.java
│       │   ├── GetTuanListRequest.java
│       │   └── AuditingOrderCountRequest.java
│       └── response/
│           ├── CategoryModel.java
│           ├── TuanListModel.java
│           └── AuditingOrderCountModel.java
├── gift/
│   ├── GiftClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetGiftListRequest.java
│       │   └── GetCategoryListRequest.java
│       └── response/
│           ├── GiftModel.java
│           ├── GiftCategoryModel.java
│           └── GiftListModel.java
├── lottery/
│   ├── LotteryClient.java
│   └── dto/
│       ├── request/
│       │   └── GetBasicInfoLotteryRequest.java
│       └── response/
│           └── LotteryBasicInfoModel.java
├── brand/
│   ├── BrandClient.java
│   └── dto/
│       ├── request/
│       │   └── GetBrandListRequest.java
│       └── response/
│           └── BrandListModel.java
├── pms/
│   ├── PmsClient.java
│   └── dto/
│       ├── request/
│       │   └── UpdateMallRequest.java
│       └── response/
│           └── UpdateMallResponse.java
├── shoppingmall/
│   ├── ShoppingMallClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetProductChosenCategoryRequest.java
│       │   └── GetCategoryChosenRequest.java
│       └── response/
│           ├── ProductChosenCategoryModel.java
│           └── CategoryChosenModel.java
├── fun/
│   ├── FunClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetLotteryInfoByIDListRequest.java
│       │   └── GetLotteryListRequest.java
│       └── response/
│           ├── LotteryInfoModel.java
│           └── LotteryListModel.java
├── liteapp/
│   ├── LiteAppClient.java
│   └── dto/
│       ├── request/
│       │   ├── GetWxMiniAppRequest.java
│       │   ├── GetWxMiniAppWxaCodePathRequest.java
│       │   └── GetMallWxaCodeRequest.java
│       └── response/
│           ├── WxMiniAppModel.java
│           └── WxaCodeModel.java
├── taobaoproxy/
│   ├── TaobaoProxyClient.java
│   └── dto/
│       ├── request/
│       │   ├── AuthRequest.java
│       │   ├── CancelAuthRequest.java
│       │   └── GetAuthInfoRequest.java
│       └── response/
│           ├── AuthResultModel.java
│           └── AuthInfoModel.java
└── custom/
    ├── CustomClient.java
    └── dto/
        ├── request/
        │   └── GetMallExtentionConfigRequest.java
        └── response/
            └── MallExtentionConfigModel.java
```

## 转换规则应用

### 1. 接口命名
- C#: `Mc.Catering.Client.APIClient` → Java: `CateringClient`
- C#: `Mc.OPService.Client.APIClient` → Java: `OPServiceClient`

### 2. 方法命名
- C#: `GetDefaultOrderRuleAsync` → Java: `getDefaultOrderRule`
- C#: `GetPutListByIDsAsync` → Java: `getPutListByIDs`

### 3. 注解配置
```java
@RetrofitClient(baseUrl = "${service.url:http://service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface XxxClient {
    
    @POST("Service/MethodName")
    ClientResponse<ResponseModel> methodName(@Body RequestModel request);
}
```

### 4. DTO 命名
- 请求对象：`XxxRequest`
- 响应对象：`XxxModel`

### 5. 响应包装
所有响应统一使用 `ClientResponse<T>` 包装

## 配置说明

### application.properties 配置示例

```properties
# 餐饮服务
catering.service.url=http://catering.service.mallcoo.cn/

# 美团服务
meituan.service.url=http://meituan.service.mallcoo.cn/

# 内容服务
content.service.url=http://content.service.mallcoo.cn/

# OP服务
opservice.service.url=http://opservice.service.mallcoo.cn/

# 优惠券服务
coupon.service.url=http://coupon.service.mallcoo.cn/

# 商场服务
mall.service.url=http://mall.service.mallcoo.cn/

# 用户服务
clientuser.service.url=http://clientuser.service.mallcoo.cn/

# 认证服务
auth.service.url=http://auth.service.mallcoo.cn/

# 应用商店服务
appstore.service.url=http://appstore.service.mallcoo.cn/

# 团购服务
tuan.service.url=http://tuan.service.mallcoo.cn/

# 礼品服务
gift.service.url=http://gift.service.mallcoo.cn/

# 抽奖服务
lottery.service.url=http://lottery.service.mallcoo.cn/

# 品牌服务
brand.service.url=http://brand.service.mallcoo.cn/

# PMS服务
pms.service.url=http://pms.service.mallcoo.cn/

# 购物商场服务
shoppingmall.service.url=http://shoppingmall.service.mallcoo.cn/

# 娱乐服务
fun.service.url=http://fun.service.mallcoo.cn/

# 轻应用服务
liteapp.service.url=http://liteapp.service.mallcoo.cn/

# 淘宝代理服务
taobaoproxy.service.url=http://taobaoproxy.service.mallcoo.cn/

# 自定义服务
custom.service.url=http://custom.service.mallcoo.cn/

# 读取服务
read.service.url=http://read.service.mallcoo.cn/
```

## 使用示例

```java
@Service
public class MallService {
    
    @Autowired
    private MallClient mallClient;
    
    @Autowired
    private CouponClient couponClient;
    
    public MallInfoModel getMallInfo(Long mallID) {
        GetMallInfoRequest request = new GetMallInfoRequest()
            .setMallID(mallID);
        
        ClientResponse<MallInfoModel> result = mallClient.getMallInfo(request);
        
        if (result.getCode() == 200) {
            return result.getData();
        }
        
        return null;
    }
    
    public List<CouponRuleModel> getCouponRules(Long mallID) {
        GetCouponRuleListRequest request = new GetCouponRuleListRequest()
            .setMallID(mallID)
            .setPageIndex(1)
            .setPageSize(20);
        
        ClientResponse<List<CouponRuleModel>> result = couponClient.getCouponRuleList(request);
        
        return result.getData();
    }
}
```

## 依赖项

需要在 pom.xml 中添加以下依赖：

```xml
<dependency>
    <groupId>com.github.lianjiatech</groupId>
    <artifactId>retrofit-spring-boot-starter</artifactId>
    <version>2.3.14</version>
</dependency>

<dependency>
    <groupId>org.projectlombok</groupId>
    <artifactId>lombok</artifactId>
    <optional>true</optional>
</dependency>
```

## 注意事项

1. **所有客户端都添加了 TraceInterceptor 拦截器**，用于链路追踪
2. **响应统一使用 ClientResponse 包装**，code=200 表示成功
3. **配置属性支持默认值**，如 `${service.url:http://default.url/}`
4. **DTO 使用 Lombok 注解**，简化 getter/setter 代码
5. **方法名使用小驼峰命名法**，符合 Java 规范

## 待完成工作

1. [ ] 验证所有 DTO 字段与 C# 原版一致
2. [ ] 补充 OPServiceClient 的更多 DTO（该客户端方法最多，约28个）
3. [ ] 添加单元测试
4. [ ] 配置实际的服务地址
5. [ ] 验证接口调用是否正常

## 转换完成日期

2026-03-21

## 技能文件版本

`D:\WorkSpace\mc-skills\net2java\references\service-client-conversion.md`