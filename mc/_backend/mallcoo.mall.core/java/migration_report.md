# C# 到 Java 文件迁移对比报告

## 排除范围
- **Client/** 目录下的文件已排除（包含Catering和MeiTuan模块）
- **obj/** 编译输出目录已排除
- **ViewModel/** 和 **VModel/** 属于PageBuild的内部模型，本次主要对比Business层

## 统计摘要

| 类别 | 数量 | 说明 |
|------|------|------|
| C#源文件总数 | 45个 | 排除Client和obj目录后 |
| Java目标文件 | 40个 | 当前已迁移 |
| 完全匹配 | 17个 | 文件名直接对应 |
| 命名不一致 | 11个 | Business↔Service等命名差异 |
| 缺失文件 | 17个 | 源目录有但目标目录无 |
| Java特有 | 12个 | 目标目录有但源目录无 |

## 目录结构映射

| C#目录 | Java目录 | 状态 |
|--------|----------|------|
| ActivityCycle/ | activity/ | 已迁移 |
| Coupon/ | coupon/ | 部分迁移 |
| Core/ | mq/ | 已迁移 |
| DataDict/ | - | 缺失 |
| Export/ | export/ | 已迁移 |
| Ics/ | ics/ | 已迁移 |
| Maintenance/ | maintenance/ | 已迁移 |
| Mall/ | mall/ | 已迁移 |
| Operation/ | - | 缺失 |
| PageBuild/ | - | 缺失 |
| PageBuildV2/ | - | 缺失 |
| PQR/ | pqr/ | 已迁移 |
| QT_Customized/ | qt/ | 已迁移 |
| Shop/ | shop/ | 已迁移 |
| Utils/ | - | 缺失 |

## 详细文件对比

### 一、完全匹配的文件（17个）

| C#源文件 | Java目标文件 | 目录 |
|----------|--------------|------|
| ActivityCycleBusiness.cs | ActivityCycleBusiness.java | activity/ |
| CouponActivityService.cs | CouponActivityService.java | coupon/ |
| CouponBusiness.cs | CouponBusiness.java | coupon/ |
| ExportBusiness.cs | ExportBusiness.java | export/ |
| IcsAccountBusiness.cs | IcsAccountBusiness.java | ics/ |
| MaintenanceBusiness.cs | MaintenanceBusiness.java | maintenance/ |
| MallBusiness.cs | MallBusiness.java | mall/ |
| MallCategoryBusiness.cs | MallCategoryBusiness.java | mall/ |
| MallConfigBusiness.cs | MallConfigBusiness.java | mall/ |
| MemberCardConfigBusiness.cs | MemberCardConfigBusiness.java | mall/ |
| PQRCommonService.cs | PqrCommonService.java | pqr/ |
| QTCustomizedService.cs | QtCustomizedService.java | qt/ |
| ShopBusiness.cs | ShopBusiness.java | shop/ |
| ShopConfigBusiness.cs | ShopConfigBusiness.java | shop/ |
| SysfuncBusiness.cs | SysfuncBusiness.java | / |
| TodoViewBusiness.cs | TodoViewBusiness.java | / |
| WeixinShareAppBusiness.cs | WeixinShareAppBusiness.java | / |

### 二、命名不一致的文件（11个）

| C#源文件 | Java目标文件 | 说明 |
|----------|--------------|------|
| PQRBusiness.cs | pqr/PqrBusiness.java | 目录位置不同，大小写转换 |
| PQRMQClient.cs | mq/PqrMqClient.java | Core/→mq/目录，命名规范化 |
| MallRegApplyBusiness.cs | mall/MallRegApplyService.java | Business→Service |
| ProjectConfigBusiness.cs | mall/ProjectConfigBusiness.java | 移到mall/目录 |
| RegionBusiness.cs | mall/RegionBusiness.java | 移到mall/目录 |
| AutoIncrementedBusiness.cs | AutoIncrementedService.java | Business→Service |
| BasicDataDict.cs | BasicDataService.java | Dict→Service |
| MPDiscountInfoBusiness.cs | MPDiscountInfoBusiness.java | （Java多了一个Business后缀版本） |
| MallRegApplyBusiness.cs | MallRegApplyBusiness.java | 根目录也有同名文件 |
| MallCategoryService.cs | MallCategoryService.java | 但C#版本是MallCategoryBusiness.cs |
| IndexSummaryService.cs | IndexSummaryService.java | 新增 |

### 三、C#有但Java缺失的文件（17个）

#### 1. DataDict模块（2个）
- DataDict/DataDict.cs
- Basic/BasicDataDict.cs（与BasicDataDict.cs重复？）
- PageBuild/DataDict.cs

#### 2. Coupon模块（3个）
- Coupon/CouponMsgRes.cs
- Coupon/ICouponService.cs
- Coupon/MallcooCouponService.cs

#### 3. Operation模块（1个）
- Operation/OperationBusiness.cs

#### 4. Mall模块（2个）
- Mall/MallConfigBusiness.cs（但Java有MallConfigService.java）
- Mall/MallRegApplyBusiness.cs（Java是Service版本）

#### 5. 根目录文件（9个）
- AutoIncrementedBusiness.cs（Java是Service版本）
- BusWebConfig.cs
- DataDict/DataDict.cs
- MallBusiness.cs（Java已迁移到mall/目录）
- MallCategoryBusiness.cs（Java已迁移到mall/目录）
- MemberCardConfigBusiness.cs（Java已迁移到mall/目录）
- MPDiscountInfoBusiness.cs
- PageBuildBusiness.cs
- ProjectConfigBusiness.cs（Java已迁移到mall/目录）
- RegionBusiness.cs（Java已迁移到mall/目录）
- SysfuncBusiness.cs（Java已迁移到根目录）
- WeixinShareAppBusiness.cs（Java已迁移到根目录）

#### 6. Shop模块
- Shop/ShopConfigBusiness.cs（Java已迁移到shop/目录）

#### 7. Utils模块
- Utils/WebConfig.cs

### 四、Java特有但C#没有的文件（12个）

这些可能是Java端额外创建的Service接口和实现：

1. coupon/CouponService.java - Service接口
2. coupon/CouponServiceImpl.java - Service实现
3. coupon/UserCModel.java - 模型类
4. mall/MallCategoryService.java - Service接口
5. mall/MallConfigService.java - Service接口
6. mall/MallRegApplyService.java - Service接口（但有Business版本）
7. mall/MallService.java - Service接口
8. mall/MemberCardConfigService.java - Service接口
9. mall/RegionService.java - Service（C#有RegionBusiness）
10. shop/ShopConfigService.java - Service接口
11. shop/ShopService.java - Service接口
12. MainTenanceService.java - Service（注意大小写）
13. RegionService.java - Service（根目录）
14. WaitTodoCountService.java - 新增服务
15. UserMongoService.java - 新增服务
16. IndexSummaryService.java - 新增服务

### 五、PageBuild模块详细（完全缺失）

C# PageBuild和PageBuildV2目录下包含大量文件，Java端完全没有：

**PageBuild/ 目录（22个文件）：**
- DataDict.cs
- ImgUrlHelper.cs
- PageBuilder.cs
- PageCDataHelper.cs
- PageDemo.cs
- PageTemplateDataHelper.cs
- PageTemplateDataHelperExt.cs
- PageViewHelper.cs
- PublishBuilder.cs
- ViewModel/ 下的12个ViewModel文件
- VModel/ 下的15个VModel文件

**PageBuildV2/ 目录（30+个文件）：**
- 与PageBuild类似结构的文件
- 更多的ViewModel和VModel

## 迁移建议

### 高优先级（缺失的关键Business类）
1. **OperationBusiness.cs** → 需要创建 operation/OperationBusiness.java
2. **BusWebConfig.cs** → 需要迁移到根目录或config目录
3. **DataDict/DataDict.cs** → 需要创建 dataDict/DataDict.java
4. **PageBuildBusiness.cs** → 需要创建 pageBuild/PageBuildBusiness.java

### 命名规范化建议
1. Business后缀统一改为Service（Java惯例）
2. 目录名使用小写（已完成）
3. C#根目录文件应分散到对应模块目录

### 文件位置调整
- C#根目录的 *Business.cs 应该对应Java的根目录或相应模块目录
- Mall模块文件统一放在 mall/ 目录（已完成）
- Shop模块文件统一放在 shop/ 目录（已完成）

## 总结

迁移完成度：**约62%**（28/45核心文件）

- **已完成**：基础Business层（ActivityCycle、Coupon、Export、Ics、Maintenance、Mall、PQR、Shop）
- **待完成**：DataDict、Operation、PageBuild、PageBuildV2、Utils等模块
- **建议**：PageBuild相关文件数量较多，建议单独规划和迁移
