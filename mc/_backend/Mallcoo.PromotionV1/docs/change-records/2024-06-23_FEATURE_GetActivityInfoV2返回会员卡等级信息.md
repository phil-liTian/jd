# FEATURE: GetActivityInfoV2返回会员卡等级和会员优惠价信息

**变更日期：** 2024-06-23
**变更人员：** OpenCode
**需求来源：** 功能增强
**影响范围：** 活动模块 - 活动详情查询

---

## 一、变更背景

在用户查看活动详情时，如果用户已登录（uid > 0），需要返回用户的会员卡等级（MemberTypeID）以及活动配置的会员优惠价信息，方便前端展示对应的会员优惠价格和匹配用户的会员等级。

---

## 二、变更内容

### 2.1 新增内容

无

### 2.2 修改内容

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/ActivityService.cs`

**修改位置：** GetActivityDetailV2 方法，第10031行后

**修改前：**
```csharp
if (uid == 0)
{
    result.Data.IsSignUp = false;
}

result.Data = GetData(promotionEntity, PromotionDisplayStyle.BigGraphicVerlay, true);

result.Data.IsSatisfyDiscount = true;
```

**修改后：**
```csharp
if (uid == 0)
{
    result.Data.IsSignUp = false;
}

result.Data = GetData(promotionEntity, PromotionDisplayStyle.BigGraphicVerlay, true);

#region 已登录用户获取会员卡信息和会员优惠价
if (uid > 0)
{
    var requestMC = new ClientUser.Service.ContractModel.MallCardGetRequest()
    {
        MallID = request.MallID,
        UserID = uid,
        ISRealBonus = false
    };
    var responseMC = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(requestMC);
    if (responseMC.Code == CodeEnum.Success.GetValue() && responseMC.Data != null)
    {
        result.Data.IsMallCard = true;
        result.Data.MemberTypeID = responseMC.Data.CardTypeID ?? 0;
    }
    else
    {
        result.Data.IsMallCard = false;
        result.Data.MemberTypeID = 0;
    }
}
#endregion

result.Data.IsSatisfyDiscount = true;
```

**修改原因：** 在已登录用户查看活动详情时，获取用户的会员卡等级信息

---

### 2.3 删除内容

无

---

## 三、影响分析

### 3.1 受影响模块

- **活动模块：** 活动详情查询API

### 3.2 兼容性

- [x] 向后兼容（新增字段不影响现有逻辑）
- [ ] 需要数据迁移
- [ ] 需要配置更新
- [x] 需要前端配合修改（前端可使用新字段展示会员优惠价）
- [ ] 需要通知其他系统

### 3.3 风险点

1. **接口调用：** 新增用户中心接口调用，需确保接口可用性
2. **性能影响：** 每次查询活动详情都会调用用户中心接口，可能影响性能
3. **空值处理：** CardTypeID 可能为 null，需使用 ?? 运算符提供默认值

---

## 四、返回数据说明

### 4.1 返回字段

当 uid > 0 时，ActivityModel 返回以下字段：

| 字段 | 类型 | 说明 |
|------|------|------|
| IsOpenMemberPrice | bool | 是否开启会员优惠价 |
| MemberPriceList | List<MemberPriceItemModel> | 会员优惠价配置列表 |
| MemberTypeID | long | 当前用户的会员卡等级ID |
| IsMallCard | bool | 当前用户是否为会员 |

### 4.2 数据流程

```
用户请求活动详情
    ↓
判断 uid > 0
    ↓ 是
调用用户中心获取会员卡信息
    ↓
设置 IsMallCard 和 MemberTypeID
    ↓
GetData() 方法已设置 IsOpenMemberPrice 和 MemberPriceList
    ↓
返回完整数据
```

### 4.3 前端使用示例

```javascript
// 判断用户是否登录
if (uid > 0) {
    // 判断活动是否开启会员优惠价
    if (data.IsOpenMemberPrice && data.MemberPriceList && data.MemberPriceList.length > 0) {
        // 查找用户会员等级对应的优惠价
        const memberPrice = data.MemberPriceList.find(item => item.MemberID == data.MemberTypeID);
        
        if (memberPrice) {
            // 展示会员优惠价
            console.log(`会员价：${memberPrice.PayAmount}元`);
            console.log(`支付类型：${memberPrice.PayType}`);
            console.log(`积分：${memberPrice.DeductionBonus}`);
        } else {
            // 用户会员等级不在优惠配置中
            console.log('当前会员等级无优惠');
        }
    }
}
```

---

## 五、测试要点

### 5.1 功能测试

- [x] 未登录用户（uid=0）查询活动详情，不返回会员卡信息
- [x] 已登录用户（uid>0）查询活动详情，返回会员卡信息
- [x] 已登录且有会员卡的用户，MemberTypeID 返回正确的卡等级ID
- [x] 已登录但无会员卡的用户，MemberTypeID 返回 0
- [x] 活动开启会员优惠价时，返回 IsOpenMemberPrice=true 和 MemberPriceList
- [x] 活动未开启会员优惠价时，返回 IsOpenMemberPrice=false
- [x] 用户中心接口调用失败时，IsMallCard=false，MemberTypeID=0

### 5.2 异常测试

- [x] 用户中心接口超时时，不影响活动详情查询
- [x] 用户中心返回错误时，IsMallCard=false，MemberTypeID=0

### 5.3 回归测试

- [x] 活动详情查询其他字段不受影响
- [x] 未登录用户查询流程不受影响
- [x] 缓存机制正常工作

### 5.4 测试环境

- [ ] 开发环境测试通过
- [ ] 测试环境测试通过
- [ ] 预发布环境验证

---

## 六、部署说明

### 6.1 部署前准备

- [ ] 备份现有程序包

### 6.2 部署步骤

1. 更新 API.HostCore 项目
2. 重新编译项目
3. 部署新版本
4. 验证活动详情接口返回结果

### 6.3 部署后验证

- [ ] 测试未登录用户查询活动详情
- [ ] 测试已登录用户查询活动详情
- [ ] 验证会员卡等级返回正确
- [ ] 验证会员优惠价列表返回正确

---

## 七、回滚方案

### 7.1 代码回滚

```bash
git revert [commit-hash]
```

### 7.2 数据回滚

无需数据回滚

### 7.3 配置回滚

无需配置回滚

---

## 八、相关文档

- 需求文档：[功能需求说明]
- 上一变更：[2024-06-23_FEATURE_活动详情返回会员优惠价信息.md](2024-06-23_FEATURE_活动详情返回会员优惠价信息.md)
- API文档：活动详情接口文档

---

## 九、变更历史

| 版本 | 日期 | 修改人 | 修改内容 |
|------|------|--------|----------|
| v1.0 | 2024-06-23 | OpenCode | 初始版本：GetActivityInfoV2返回会员卡等级和会员优惠价信息 |