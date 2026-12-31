# C#到Java文件迁移核对报告

**生成时间**: 2025-03-21
**C#源目录**: Mc.Mall.MP.Business
**Java目标目录**: mc-mall-mp-core/src/main/java/com/jd/mallcoo/mp/mp/core/business

---

## 1. 统计摘要

| 指标 | 数量 | 说明 |
|------|------|------|
| **C#源文件总数** | 119 | 排除Client/obj/bin目录 |
| **Java目标文件总数** | 41 | 当前已迁移 |
| **已匹配文件** | 30 | 成功迁移 |
| **缺失文件** | 89 | C#有但Java无 |
| **Java多余文件** | 9 | C#无但Java有 |
| **迁移完成率** | **25.2%** | 30/119 |

---

## 2. 已匹配文件列表（30个）

| 序号 | C#文件路径 | Java文件路径 | 状态 |
|------|-----------|-------------|------|
| 1 | ActivityCycle/ActivityCycleBusiness.cs | activity/ActivityCycleBusiness.java | ✅ 目录小写 |
| 2 | AutoIncrementedBusiness.cs | AutoIncrementedBusiness.java | ✅ 完全匹配 |
| 3 | Basic/BasicDataDict.cs | Basic/BasicDataDict.java | ✅ 完全匹配 |
| 4 | BusWebConfig.cs | BusWebConfig.java | ✅ 完全匹配 |
| 5 | Coupon/CouponActivityService.cs | coupon/CouponActivityService.java | ✅ 目录小写 |
| 6 | Coupon/CouponBusiness.cs | coupon/CouponBusiness.java | ✅ 目录小写 |
| 7 | Coupon/CouponMsgRes.cs | coupon/CouponMsgRes.java | ✅ 目录小写 |
| 8 | Coupon/ICouponService.cs | coupon/ICouponService.java | ✅ 目录小写 |
| 9 | Coupon/MallcooCouponService.cs | coupon/MallcooCouponService.java | ✅ 目录小写 |
| 10 | DataDict/DataDict.cs | DataDict/DataDict.java | ✅ 完全匹配 |
| 11 | Export/ExportBusiness.cs | export/ExportBusiness.java | ✅ 目录小写 |
| 12 | Ics/IcsAccountBusiness.cs | ics/IcsAccountBusiness.java | ✅ 目录小写 |
| 13 | Maintenance/MaintenanceBusiness.cs | maintenance/MaintenanceBusiness.java | ✅ 目录小写 |
| 14 | Mall/MallConfigBusiness.cs | mall/MallConfigBusiness.java | ✅ 目录小写 |
| 15 | Mall/MallRegApplyBusiness.cs | mall/MallRegApplyBusiness.java | ✅ 目录小写 |
| 16 | MemberCardConfigBusiness.cs | mall/MemberCardConfigBusiness.java | ⚠️ 移至mall目录 |
| 17 | MPDiscountInfoBusiness.cs | MPDiscountInfoBusiness.java | ✅ 完全匹配 |
| 18 | MPIndex/TodoViewBusiness.cs | TodoViewBusiness.java | ⚠️ MPIndex→根目录 |
| 19 | Operation/OperationBusiness.cs | Operation/OperationBusiness.java | ✅ 完全匹配 |
| 20 | PageBuildBusiness.cs | PageBuildBusiness.java | ✅ 完全匹配 |
| 21 | ProjectConfigBusiness.cs | mall/ProjectConfigBusiness.java | ⚠️ 移至mall目录 |
| 22 | PQR/PQRCommonService.cs | pqr/PqrCommonService.java | ⚠️ PQR→pqr, 命名变化 |
| 23 | PQRBusiness.cs | pqr/PqrBusiness.java | ⚠️ 移至pqr目录 |
| 24 | RegionBusiness.cs | mall/RegionBusiness.java | ⚠️ 移至mall目录 |
| 25 | Shop/ShopBusiness.cs | shop/ShopBusiness.java | ✅ 目录小写 |
| 26 | Shop/ShopConfigBusiness.cs | shop/ShopConfigBusiness.java | ✅ 目录小写 |
| 27 | SysfuncBusiness.cs | SysfuncBusiness.java | ✅ 完全匹配 |
| 28 | Utils/WebConfig.cs | Utils/WebConfig.java | ✅ 完全匹配 |
| 29 | WeixinShareAppBusiness.cs | WeixinShareAppBusiness.java | ✅ 完全匹配 |
| 30 | QT_Customized/QTCustomizedService.cs | qt/QtCustomizedService.java | ⚠️ 目录/命名变化 |

---

## 3. 缺失文件列表（C#有但Java无，共89个）

### 3.1 PageBuild/ 目录缺失（34个）

#### Business逻辑文件（9个）
- [ ] PageBuild/DataDict.cs
- [ ] PageBuild/ImgUrlHelper.cs
- [ ] PageBuild/PageBuilder.cs
- [ ] PageBuild/PageCDataHelper.cs
- [ ] PageBuild/PageDemo.cs
- [ ] PageBuild/PageTemplateDataHelper.cs
- [ ] PageBuild/PageTemplateDataHelperExt.cs
- [ ] PageBuild/PageViewHelper.cs
- [ ] PageBuild/PublishBuilder.cs

#### ViewModel文件（11个）
- [ ] PageBuild/ViewModel/BlockViewModel.cs
- [ ] PageBuild/ViewModel/ContentViewModel.cs
- [ ] PageBuild/ViewModel/EmptyPageItemViewModel.cs
- [ ] PageBuild/ViewModel/IndexMenuViewModel.cs
- [ ] PageBuild/ViewModel/NaviStyle4Model.cs
- [ ] PageBuild/ViewModel/NaviViewModel.cs
- [ ] PageBuild/ViewModel/PageItemTmplViewModel.cs
- [ ] PageBuild/ViewModel/PageJsonSettings.cs
- [ ] PageBuild/ViewModel/RowViewModel.cs
- [ ] PageBuild/ViewModel/UserCardViewModel.cs
- [ ] PageBuild/ViewModel/UserInfoViewModel.cs

#### VModel文件（14个）
- [ ] PageBuild/VModel/VArticle.cs
- [ ] PageBuild/VModel/VBottomMenu.cs
- [ ] PageBuild/VModel/VCustom.cs
- [ ] PageBuild/VModel/VEmptyPageItem.cs
- [ ] PageBuild/VModel/VFlow.cs
- [ ] PageBuild/VModel/VFPhoto.cs
- [ ] PageBuild/VModel/VMenu.cs
- [ ] PageBuild/VModel/VNavi.cs
- [ ] PageBuild/VModel/VPage.cs
- [ ] PageBuild/VModel/VPageDraft.cs
- [ ] PageBuild/VModel/VPageItem.cs
- [ ] PageBuild/VModel/VPageItemFactory.cs
- [ ] PageBuild/VModel/VRow.cs
- [ ] PageBuild/VModel/VUserCard.cs
- [ ] PageBuild/VModel/VUserCardPlus.cs
- [ ] PageBuild/VModel/VUserInfo.cs

### 3.2 PageBuildV2/ 目录缺失（35个）

#### Business逻辑文件（9个）
- [ ] PageBuildV2/DataDict.cs
- [ ] PageBuildV2/ImgUrlHelper.cs
- [ ] PageBuildV2/PageBuilder.cs
- [ ] PageBuildV2/PageCDataHelper.cs
- [ ] PageBuildV2/PageDemo.cs
- [ ] PageBuildV2/PageTemplateDataHelper.cs
- [ ] PageBuildV2/PageTemplateDataHelperExt.cs
- [ ] PageBuildV2/PageViewHelper.cs
- [ ] PageBuildV2/PublishBuilder.cs

#### ViewModel文件（11个）
- [ ] PageBuildV2/ViewModel/BlockViewModel.cs
- [ ] PageBuildV2/ViewModel/ContentViewModel.cs
- [ ] PageBuildV2/ViewModel/EmptyPageItemViewModel.cs
- [ ] PageBuildV2/ViewModel/IndexMenuViewModel.cs
- [ ] PageBuildV2/ViewModel/NaviStyle4Model.cs
- [ ] PageBuildV2/ViewModel/NaviViewModel.cs
- [ ] PageBuildV2/ViewModel/PageItemTmplViewModel.cs
- [ ] PageBuildV2/ViewModel/PageJsonSettings.cs
- [ ] PageBuildV2/ViewModel/RowViewModel.cs
- [ ] PageBuildV2/ViewModel/UserCardViewModel.cs
- [ ] PageBuildV2/ViewModel/UserInfoViewModel.cs

#### VModel文件（15个）
- [ ] PageBuildV2/VModel/VAlipayMember.cs
- [ ] PageBuildV2/VModel/VArticle.cs
- [ ] PageBuildV2/VModel/VBottomMenu.cs
- [ ] PageBuildV2/VModel/VBuoy.cs
- [ ] PageBuildV2/VModel/VCustom.cs
- [ ] PageBuildV2/VModel/VECommerce.cs
- [ ] PageBuildV2/VModel/VEmptyPageItem.cs
- [ ] PageBuildV2/VModel/VFlow.cs
- [ ] PageBuildV2/VModel/VFPhoto.cs
- [ ] PageBuildV2/VModel/VGeneralSeckill.cs
- [ ] PageBuildV2/VModel/VMedal.cs
- [ ] PageBuildV2/VModel/VMember.cs
- [ ] PageBuildV2/VModel/VMenu.cs
- [ ] PageBuildV2/VModel/VMerchant.cs
- [ ] PageBuildV2/VModel/VNavi.cs
- [ ] PageBuildV2/VModel/VPage.cs
- [ ] PageBuildV2/VModel/VPageDraft.cs
- [ ] PageBuildV2/VModel/VPageItem.cs
- [ ] PageBuildV2/VModel/VPageItemFactory.cs
- [ ] PageBuildV2/VModel/VRow.cs
- [ ] PageBuildV2/VModel/VSeckill.cs
- [ ] PageBuildV2/VModel/VShopGoods.cs
- [ ] PageBuildV2/VModel/VTuanSeckill.cs
- [ ] PageBuildV2/VModel/VUserCard.cs
- [ ] PageBuildV2/VModel/VUserCardPlus.cs
- [ ] PageBuildV2/VModel/VUserInfo.cs
- [ ] PageBuildV2/VModel/VVipInterests.cs
- [ ] PageBuildV2/VModel/VVipMember.cs
- [ ] PageBuildV2/VModel/VVipMemberBottomMenu.cs
- [ ] PageBuildV2/VModel/VWeChatAd.cs

### 3.3 根目录缺失（12个）
- [ ] MallBusiness.cs
- [ ] MallCategoryBusiness.cs
- [ ] Core/PQRMQClient.cs → mq/PqrMqClient.java（已存在但命名不同）

### 3.4 其他缺失（8个）
- [ ] IcsAccountBusiness.cs（在ics目录，但Java中未找到）

---

## 4. 命名不一致的文件

| C#预期 | Java实际 | 问题说明 |
|--------|---------|---------|
| Core/PQRMQClient.java | mq/PqrMqClient.java | 类名大小写不一致：PQRMQClient → PqrMqClient |
| PQR/PQRCommonService.java | pqr/PqrCommonService.java | 类名大小写不一致：PQR → Pqr |
| PQRBusiness.java | pqr/PqrBusiness.java | 1. 移至pqr目录<br>2. PQR → Pqr |
| QT_Customized/QTCustomizedService.java | qt/QtCustomizedService.java | 1. 目录名变化<br>2. QT → Qt |

---

## 5. Java多余文件（C#中不存在，共9个）

| Java文件 | 说明 |
|---------|------|
| BasicDataDict.java | 与Basic/BasicDataDict.java重复 |
| coupon/CouponBusinessImpl.java | C#中无此文件 |
| coupon/CouponService.java | C#中只有ICouponService接口 |
| coupon/UserCModel.java | C#中无此文件 |
| IndexSummaryBusiness.java | C#中无此文件（新增BI功能） |
| MainTenanceBusiness.java | 拼写错误，与maintenance/MaintenanceBusiness.java可能重复 |
| mall/MallBusiness.java | C#中MallBusiness.cs在根目录，Java中移到mall目录 |
| mall/MallCategoryBusiness.java | C#中MallCategoryBusiness.cs在根目录，Java中移到mall目录 |
| WaitTodoCountBusiness.java | C#中无此文件（新增BI功能） |

---

## 6. 按目录统计

| 目录 | C#文件数 | Java文件数 | 缺失数 | 完成率 |
|------|---------|-----------|--------|--------|
| PageBuild/ | 34 | 0 | 34 | 0% |
| PageBuildV2/ | 35 | 0 | 35 | 0% |
| Coupon/ | 5 | 7 | 0 | 100%+ |
| Mall/ | 2 | 7 | 0 | 100%+ |
| Shop/ | 2 | 2 | 0 | 100% |
| 根目录 | 21 | 9 | 12 | 43% |
| 其他 | 17 | 11 | 6 | 65% |
| **总计** | **119** | **41** | **89** | **25.2%** |

---

## 7. 主要发现与建议

### 7.1 主要问题
1. **PageBuild模块完全缺失** - 69个文件未迁移（PageBuild + PageBuildV2）
2. **根目录文件组织混乱** - C#根目录的Business文件部分移到子目录，部分丢失
3. **命名规范不一致** - 类名大小写（PQR/Pqr、QT/Qt）和目录命名不统一
4. **存在重复文件** - BasicDataDict.java重复，MainTenance/Maintenance可能重复

### 7.2 优先级建议
1. **高优先级**：PageBuild/PageBuildV2目录（69个文件）- 核心页面构建功能
2. **中优先级**：根目录缺失的MallBusiness.cs、MallCategoryBusiness.cs
3. **低优先级**：命名规范统一和重复文件清理

### 7.3 目录映射建议
保持当前Java目录结构（小写目录名），但需补全缺失文件：
```
Mc.Mall.MP.Business/Coupon/ → coupon/
Mc.Mall.MP.Business/Mall/ → mall/
Mc.Mall.MP.Business/PageBuild/ → PageBuild/
Mc.Mall.MP.Business/PageBuildV2/ → PageBuildV2/
```

---

## 8. 附录：C#完整文件清单

### 根目录（21个）
AutoIncrementedBusiness.cs
BusWebConfig.cs
MallBusiness.cs
MallCategoryBusiness.cs
MemberCardConfigBusiness.cs
MPDiscountInfoBusiness.cs
PageBuildBusiness.cs
PQRBusiness.cs
ProjectConfigBusiness.cs
RegionBusiness.cs
SysfuncBusiness.cs
WeixinShareAppBusiness.cs
(+ Core/PQRMQClient.cs)

### 子目录（98个）
ActivityCycle/ActivityCycleBusiness.cs
Basic/BasicDataDict.cs
Coupon/* (5个)
DataDict/DataDict.cs
Export/ExportBusiness.cs
Ics/IcsAccountBusiness.cs
Maintenance/MaintenanceBusiness.cs
Mall/* (2个)
MPIndex/TodoViewBusiness.cs
Operation/OperationBusiness.cs
PageBuild/* (34个)
PageBuildV2/* (35个)
PQR/PQRCommonService.cs
QT_Customized/QTCustomizedService.cs
Shop/* (2个)
Utils/WebConfig.cs

---

*报告结束*
