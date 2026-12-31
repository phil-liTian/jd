<!--
 * @Author: phil
 * @Date: 2026-03-24 16:46:25
-->
# 待转换页面清单

## 高优先级 - 核心会员Plus模块
- [ ] MemberPlus/EnableList.njk (原EnableListView.cshtml)
- ✅ MemberPlus/Info.njk (原Info.cshtml) 杜佳威  完成
- ✅ MemberPlus/List.njk (原List.cshtml) 
- ❌ MemberPlus/RefundList.njk (原RefundListView.cshtml)

## 中优先级 - 会员订单管理模块
- ✅ MemberPlusOrder/List.njk (原List.cshtml) 杜佳威 接口完成
- ✅ MemberPlusOrder/Log.njk (原LogView.cshtml)杜佳威 接口完成
- ✅ MemberPlusOrder/RefundTemp.njk (原RefundViewTemp.cshtml)杜佳威  接口暂时没有
- ✅ MemberPlusOrder/SomeOneList.njk (原SomeOneListView.cshtml)杜佳威

## 中优先级 - 会员特权管理模块
- ✅ MemberPlusPrivilege/Edit.njk (原Edit.cshtml) 杜佳威 4完成
- ✅ MemberPlusPrivilege/GrantRecordList.njk (原GrantRecordList.cshtml)杜佳威 完成
- ✅ MemberPlusPrivilege/List.njk (原List.cshtml)杜佳威 接口完成 

## 低优先级 - 其他会员相关模块
- ✅ MemberPlusCardLevel/List.njk (原List.cshtml) 【接口报错】
- ✅ MemberPlusConfig/Edit.njk (原Edit.cshtml)杜佳威 接口完成
- ✅ MemberPlusConfig/EditEx.njk (原EditEx.cshtml)杜佳威 接口完成
- ✅ MemberPlusConfig/EditPage.njk (原EditPage.cshtml)杜佳威
- [ ] MemberPlusConfig/EditArea/HomePageSlideshow.njk (原HomePageSlideshow.cshtml) 没找到
- ✅ MemberPlusPriceSpec/List.njk (原List.cshtml) 【字段对不上，出入较大】
- ✅ MemberPlusRedeemCode/Edit.njk (原Edit.cshtml)
- ✅ MemberPlusRedeemCode/Info.njk (原Info.cshtml)
- ✅ MemberPlusRedeemCode/List.njk (原List.cshtml) 【接口报错】
- ✅ MemberPlusRedeemCodeDetail/List.njk (原List.cshtml) 【接口报错】
- ✅ PpreferentialConfig/CouponDeduction.njk (原CouponDeduction.cshtml) 【完成】
- ✅ PpreferentialConfig/Index.njk (原Index.cshtml) 【完成】

## 共享布局文件
- ✅ layout.njk (原_Shared/_Layout.cshtml) 【不需要联调】
- ✅ StatusConfirm.njk (原Shared/StatusConfirm.cshtml) 【不需要联调】

## 首页
- ✅ Home/AppStoreIntroduce.njk (原AppStoreIntroduce.cshtml)
- ❌ Home/Index.njk (原Index.cshtml)

## 说明
- xxxView.cshtml 文件为Ajax加载的数据视图，不需要转换为独立页面
- 转换时保持原有逻辑不变，仅做语法转换
- 使用Nunjucks模板语法替换Razor语法
- 静态资源引用路径需要更新为vite环境变量格式





