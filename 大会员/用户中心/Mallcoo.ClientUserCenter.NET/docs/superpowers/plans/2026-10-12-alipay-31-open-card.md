# 支付宝会员卡 3.1 开卡接口 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** OP 通过 `POST /AlipayNotify/OpenCard` 为 3.1 商场开猫酷会员，小程序通过 `Alipay/GetOpenCardParams` 拿到开卡组件参数，开卡成功通知写入 `MallCardSNS`，假卡号在真实卡号和 SNS 都齐之后回写成真实卡号。

**Architecture:** 假卡号、表单解析、参数码和回写门槛是纯函数，先用 xUnit 锁住。开卡主流程在 `Mc.ClientUser.Service`，因为它要调用 `PostMallCard`。开卡成功写 SNS 和假卡号回写放在 `Mc.ClientUser.ThirdPartAgentOnline`，供 `AlipayObserver.MallCardUpdate` 直接调用。用户 API 不引用 ThirdPartAgentOnline，自己按同样规则取 `AuthAppId`。

**Tech Stack:** .NET 6、MongoDB、xUnit、Shouldly、现有 `PostMallCard`、`MallCardSNSTask`、OP `CardUpdate` / `GetAppAuthListAsync`。

## Global Constraints

- 只处理 `CardVersion == 31`。缺字段视为 30。不看 `UpgradeStatus`
- 不改 3.0 的 `OpenCardFromAli`、`GetCardActivateUrl`、`GetConfig`、`CardOpen`
- 不新增 Service Client SDK。Action 名不以 `Async` 结尾。HostWeb URL 不带 Area 前缀
- 开卡接口不写 `MallCardSNS`，不回调支付宝
- 幂等键是 `MallID + SNSType.AliPay + biz_card_no`（存在 `MsgID`）。`RefID` 写入后不改。唯一索引不包含 `RefID`，部分过滤只覆盖支付宝，应用启动不建索引
- 假卡号 24 位：`ALI` + `yyyyMMddHH` + 自增 ID 左补零到 11 位。只写入 `MallCardDistributeRecord.RefID`
- `is_new_member` 存在 `IsNewMember`，重试只读该值
- 等级传 `CardTitle`。`point` 是十进制字符串。`valid_date` 固定 `2120-01-01 23:59:59`
- 换号报文不包含 `changed_point` 和 `trade_no`。成功后 `ExternalCardRewritten = true`，`RefID` 仍是假卡号
- 3.1 且该用户没有正常支付宝 `MallCardSNS` 时，`MallCardUpdate` 返回成功，不调用 `CardOpen`
- 黑名单走 `/user/intercept`，失败码返回 OP，不写 Redis。网关异常降级放行
- 风控中心 `CheckRiskV2` 只存在于 user.api，且依赖 HttpContext、Redis 验证码会话和 `TDBlackBox`。SPI 请求没有这些字段，`out_string` 只记日志。本期 `OpenCard` 不调用 `CheckRiskV2`，也不写 `RiskCenterCache`
- `OutString` 与 `GetAlipayCardActivateUrl` 相同，`BusinessSourceData` 里的 `$` 换成 `_`
- `PageType` 固定 `half`

---

## 文件结构

新建：

- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayOpenCardRules.cs`：假卡号、表单、参数码、回写门槛、换号 JSON
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayOpenCardRulesTests.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Service.ContractModel/AliPayOpenCardCModel.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/AliPayOpenCardService.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/AliPayOpenCardBlacklist.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AliPayOpenCardNotify.cs`
- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Models/Alipay/AlipayOpenCardParamsData.cs`
- `docs/alipay/3.1/mallcarddistributerecord-indexes.md`

修改：

- `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/MallCard/MallCardDistributeRecord.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/MallCardDistributeRecordRepo.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Areas/Alipay/Controllers/AlipayNotifyController.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Config/ServiceConfig.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayObserver.cs`
- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Controllers/AlipayController.cs`
- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Service/IAlipayService.cs`
- `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Service/AlipayService.cs`

不修改：`OpenCardFromAli`、`GetCardActivateUrl`、`AlipayHelper.MallCardDTO`、美团开卡。

---

### Task 1: 开卡纯规则

**Files:**

- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayOpenCardRules.cs`
- Test: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayOpenCardRulesTests.cs`

**Interfaces:**

- Consumes: 无
- Produces:
  - `AliPayOpenCardRules.BuildFakeCardNo(long id, DateTime time) -> string`
  - `AliPayOpenCardRules.IsFakeCardNo(string value) -> bool`
  - `AliPayOpenCardRules.ParseForm(string userInfo) -> AliPayOpenCardForm`
  - `AliPayOpenCardRules.MissingRequired(AliPayOpenCardForm form, IEnumerable<string> requiredKeys) -> IReadOnlyList<string>`
  - `AliPayOpenCardRules.BuildOutString(long mallId, int businessSourceId, string businessSourceData, int dataSource, int loginType, int useRiskControl, string tdBlackBox) -> string`
  - `AliPayOpenCardRules.DecideOpenCardParamsCode(bool hasMallId, int cardVersion, bool hasTemplate, bool hasAppId, bool queryFailed) -> int`
  - `AliPayOpenCardRules.CanRewriteExternalCard(int cardVersion, string distributedRefId, string mallCardNo, bool hasBizCardSns, bool alreadyRewritten) -> bool`
  - `AliPayOpenCardRules.BuildRewriteBizContent(string bizCardNo, string externalCardNo, string templateId, string point, string level) -> string`
  - `AliPayOpenCardForm` 属性：`Mobile`、`Name`、`Birthday`、`IdCard`、`CertType`、`Email`、`Address`、`Gender`（`Unknown` / `Male` / `Female`）
  - 必填键常量：`MobileKey`、`GenderKey`、`NameKey`、`BirthdayKey`、`IdCardKey`、`EmailKey`、`AddressKey`，值分别是 `OPEN_FORM_FIELD_MOBILE`、`OPEN_FORM_FIELD_GENDER`、`OPEN_FORM_FIELD_NAME`、`OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR`、`OPEN_FORM_FIELD_IDCARD`、`OPEN_FORM_FIELD_EMAIL`、`OPEN_FORM_FIELD_ADDRESS`

- [ ] **Step 1: 写失败测试**

```csharp
using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayOpenCardRulesTests
{
    [Fact]
    public void BuildFakeCardNo_is_24_chars_with_hour()
    {
        var no = AliPayOpenCardRules.BuildFakeCardNo(42, new DateTime(2026, 10, 12, 13, 5, 0));
        no.ShouldBe("ALI202610121300000000042");
        no.Length.ShouldBe(24);
        AliPayOpenCardRules.IsFakeCardNo(no).ShouldBeTrue();
    }

    [Fact]
    public void IsFakeCardNo_rejects_real_card_and_old_20_char_form()
    {
        AliPayOpenCardRules.IsFakeCardNo("MC10001").ShouldBeFalse();
        AliPayOpenCardRules.IsFakeCardNo("ALI20261000000000042").ShouldBeFalse();
    }

    [Fact]
    public void ParseForm_reads_alipay_keys_and_gender()
    {
        var json = "[{\"OPEN_FORM_FIELD_GENDER\":\"男\"},{\"OPEN_FORM_FIELD_MOBILE\":\"13888888888\"},{\"OPEN_FORM_FIELD_NAME\":\"李四\"}]";
        var form = AliPayOpenCardRules.ParseForm(json);
        form.Mobile.ShouldBe("13888888888");
        form.Name.ShouldBe("李四");
        form.Gender.ShouldBe(AliPayFormGender.Male);
        AliPayOpenCardRules.ParseForm("[{\"OPEN_FORM_FIELD_GENDER\":\"女\"}]").Gender.ShouldBe(AliPayFormGender.Female);
        AliPayOpenCardRules.ParseForm("[{\"OPEN_FORM_FIELD_GENDER\":\"未知\"}]").Gender.ShouldBe(AliPayFormGender.Unknown);
    }

    [Fact]
    public void MissingRequired_lists_empty_must_fields()
    {
        var form = AliPayOpenCardRules.ParseForm("[{\"OPEN_FORM_FIELD_MOBILE\":\"13888888888\"}]");
        var missing = AliPayOpenCardRules.MissingRequired(form, new[] { AliPayOpenCardRules.MobileKey, AliPayOpenCardRules.NameKey });
        missing.ShouldBe(new[] { AliPayOpenCardRules.NameKey });
    }

    [Fact]
    public void BuildOutString_replaces_dollar_inside_business_data()
    {
        var value = AliPayOpenCardRules.BuildOutString(1, 2, "a$b", 3, 2, 0, "box");
        value.ShouldBe("1$2$a_b$3$2$0$box");
    }

    [Theory]
    [InlineData(true, 31, true, true, false, 1)]
    [InlineData(true, 31, true, true, true, -1)]
    [InlineData(false, 31, true, true, false, 2)]
    [InlineData(true, 30, true, true, false, 2)]
    [InlineData(true, 31, false, true, false, 2)]
    [InlineData(true, 31, true, false, false, 2)]
    public void DecideOpenCardParamsCode_ignores_upgrade_status(bool hasMall, int version, bool template, bool appId, bool failed, int expected)
    {
        AliPayOpenCardRules.DecideOpenCardParamsCode(hasMall, version, template, appId, failed).ShouldBe(expected);
    }

    [Fact]
    public void CanRewriteExternalCard_requires_all_gates()
    {
        var fake = "ALI202610121300000000042";
        AliPayOpenCardRules.CanRewriteExternalCard(31, fake, "MC1", true, false).ShouldBeTrue();
        AliPayOpenCardRules.CanRewriteExternalCard(30, fake, "MC1", true, false).ShouldBeFalse();
        AliPayOpenCardRules.CanRewriteExternalCard(31, fake, "", true, false).ShouldBeFalse();
        AliPayOpenCardRules.CanRewriteExternalCard(31, fake, "MC1", false, false).ShouldBeFalse();
        AliPayOpenCardRules.CanRewriteExternalCard(31, "MC1", "MC1", true, false).ShouldBeFalse();
        AliPayOpenCardRules.CanRewriteExternalCard(31, fake, "MC1", true, true).ShouldBeFalse();
    }

    [Fact]
    public void BuildRewriteBizContent_omits_point_change_and_trade_no()
    {
        var json = AliPayOpenCardRules.BuildRewriteBizContent("BIZ1", "MC1", "TPL1", "12", "金卡");
        json.ShouldContain("\"target_card_no\":\"BIZ1\"");
        json.ShouldContain("\"target_card_no_type\":\"BIZ_CARD\"");
        json.ShouldContain("\"external_card_no\":\"MC1\"");
        json.ShouldContain("\"template_id\":\"TPL1\"");
        json.ShouldContain("\"point\":\"12\"");
        json.ShouldContain("\"level\":\"金卡\"");
        json.ShouldNotContain("changed_point");
        json.ShouldNotContain("trade_no");
    }
}
```

- [ ] **Step 2: 运行测试，确认失败**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter FullyQualifiedName~AliPayOpenCardRulesTests`

Expected: FAIL，找不到 `AliPayOpenCardRules`

- [ ] **Step 3: 实现纯函数**

```csharp
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace Mc.ClientUser.Util.AliPay;

public enum AliPayFormGender
{
    Unknown = 0,
    Male = 1,
    Female = 2
}

public sealed class AliPayOpenCardForm
{
    public string Mobile { get; set; }
    public string Name { get; set; }
    public string Birthday { get; set; }
    public string IdCard { get; set; }
    public string CertType { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }
    public AliPayFormGender Gender { get; set; }
}

public static class AliPayOpenCardRules
{
    public const string MobileKey = "OPEN_FORM_FIELD_MOBILE";
    public const string GenderKey = "OPEN_FORM_FIELD_GENDER";
    public const string NameKey = "OPEN_FORM_FIELD_NAME";
    public const string BirthdayKey = "OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR";
    public const string IdCardKey = "OPEN_FORM_FIELD_IDCARD";
    public const string EmailKey = "OPEN_FORM_FIELD_EMAIL";
    public const string AddressKey = "OPEN_FORM_FIELD_ADDRESS";
    public const string CertTypeKey = "OPEN_FORM_FIELD_CERT_TYPE";

    private static readonly Regex FakeCardNoPattern = new Regex("^ALI\\d{21}$", RegexOptions.Compiled);

    public static string BuildFakeCardNo(long id, DateTime time)
    {
        return "ALI" + time.ToString("yyyyMMddHH") + id.ToString().PadLeft(11, '0');
    }

    public static bool IsFakeCardNo(string value)
    {
        return !string.IsNullOrEmpty(value) && FakeCardNoPattern.IsMatch(value);
    }

    public static AliPayOpenCardForm ParseForm(string userInfo)
    {
        var form = new AliPayOpenCardForm();
        if (string.IsNullOrWhiteSpace(userInfo))
        {
            return form;
        }
        var rows = JArray.Parse(userInfo);
        foreach (var row in rows.OfType<JObject>())
        {
            foreach (var prop in row.Properties())
            {
                var text = prop.Value?.ToString();
                switch (prop.Name)
                {
                    case MobileKey: form.Mobile = text; break;
                    case NameKey: form.Name = text; break;
                    case BirthdayKey: form.Birthday = text; break;
                    case IdCardKey: form.IdCard = text; break;
                    case CertTypeKey: form.CertType = text; break;
                    case EmailKey: form.Email = text; break;
                    case AddressKey: form.Address = text; break;
                    case GenderKey:
                        form.Gender = text == "男" ? AliPayFormGender.Male : text == "女" ? AliPayFormGender.Female : AliPayFormGender.Unknown;
                        break;
                }
            }
        }
        return form;
    }

    public static IReadOnlyList<string> MissingRequired(AliPayOpenCardForm form, IEnumerable<string> requiredKeys)
    {
        var missing = new List<string>();
        foreach (var key in requiredKeys ?? Array.Empty<string>())
        {
            var present = key switch
            {
                MobileKey => !string.IsNullOrWhiteSpace(form?.Mobile),
                NameKey => !string.IsNullOrWhiteSpace(form?.Name),
                BirthdayKey => !string.IsNullOrWhiteSpace(form?.Birthday),
                IdCardKey => !string.IsNullOrWhiteSpace(form?.IdCard),
                EmailKey => !string.IsNullOrWhiteSpace(form?.Email),
                AddressKey => !string.IsNullOrWhiteSpace(form?.Address),
                GenderKey => form != null && form.Gender != AliPayFormGender.Unknown,
                _ => true
            };
            if (!present)
            {
                missing.Add(key);
            }
        }
        return missing;
    }

    public static string BuildOutString(long mallId, int businessSourceId, string businessSourceData, int dataSource, int loginType, int useRiskControl, string tdBlackBox)
    {
        var data = (businessSourceData ?? string.Empty).Replace('$', '_');
        return $"{mallId}${businessSourceId}${data}${dataSource}${loginType}${useRiskControl}${tdBlackBox}";
    }

    public static int DecideOpenCardParamsCode(bool hasMallId, int cardVersion, bool hasTemplate, bool hasAppId, bool queryFailed)
    {
        if (queryFailed)
        {
            return -1;
        }
        if (!hasMallId || cardVersion != 31 || !hasTemplate || !hasAppId)
        {
            return 2;
        }
        return 1;
    }

    public static bool CanRewriteExternalCard(int cardVersion, string distributedRefId, string mallCardNo, bool hasBizCardSns, bool alreadyRewritten)
    {
        return !alreadyRewritten
            && cardVersion == 31
            && hasBizCardSns
            && !string.IsNullOrWhiteSpace(mallCardNo)
            && IsFakeCardNo(distributedRefId);
    }

    public static string BuildRewriteBizContent(string bizCardNo, string externalCardNo, string templateId, string point, string level)
    {
        var body = new
        {
            target_card_no = bizCardNo,
            target_card_no_type = "BIZ_CARD",
            card_info = new
            {
                external_card_no = externalCardNo,
                template_id = templateId,
                point,
                level
            }
        };
        return Newtonsoft.Json.JsonConvert.SerializeObject(body);
    }
}
```

`Mc.ClientUser.Util` 已在 `Loger.cs` 使用 `Newtonsoft.Json`，本文件直接引用，不新增包。

- [ ] **Step 4: 测试通过**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter FullyQualifiedName~AliPayOpenCardRulesTests`

Expected: PASS

- [ ] **Step 5: 提交**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayOpenCardRules.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayOpenCardRulesTests.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Util/Mc.ClientUser.Util.csproj
git commit -m "$(cat <<'EOF'
feat(支付宝3.1): 锁住开卡假卡号、表单和回写规则

EOF
)"
```

---

### Task 2: 幂等记录字段与查询

**Files:**

- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/MallCard/MallCardDistributeRecord.cs`
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/MallCardDistributeRecordRepo.cs`
- Create: `docs/alipay/3.1/mallcarddistributerecord-indexes.md`

**Interfaces:**

- Consumes: 无
- Produces:
  - `MallCardDistributeRecord.IsNewMember`：`bool`，默认 false
  - `MallCardDistributeRecord.ExternalCardRewritten`：`bool`，默认 false
  - `MallCardDistributeRecordRepo.GetByMsgAsync(long mallId, SNSType snsType, string msgId)`

- [ ] **Step 1: 给实体加字段**

在 `MallCardDistributeRecord` 的 `Status` 属性前增加：

```csharp
public bool IsNewMember { get; set; }

public bool ExternalCardRewritten { get; set; }
```

构造函数里保持默认 false，不要在构造函数里改已有字段。

- [ ] **Step 2: 增加按幂等键查询**

在 `MallCardDistributeRecordRepo` 保留现有 `GetAsync(long userId, long mallId, SNSType snsType)`。新增：

```csharp
public async Task<MallCardDistributeRecord> GetByMsgAsync(long mallId, SNSType snsType, string msgId)
{
    return await base.GetAsync(x => x.MallID == mallId && x.SNSType == snsType && x.MsgID == msgId);
}
```

- [ ] **Step 3: 写索引说明**

`docs/alipay/3.1/mallcarddistributerecord-indexes.md`：

```markdown
# MallCardDistributeRecord 索引（上线脚本，应用启动不建）

唯一索引，部分过滤只包含支付宝，避免约束已有美团记录。

- unique `{ MallID: 1, SNSType: 1, MsgID: 1 }`
- partialFilterExpression: `{ SNSType: <Mc.Mall.Enum.SNSType.AliPay 的整数值> }`

不把 `RefID` 放进索引。实现本文件时用一小段代码打印 `(int)SNSType.AliPay`，把该数字写入上面的过滤表达式，不手猜枚举值。
```

把打印出的数字替换进文档后再提交，文档里不留尖括号占位。

- [ ] **Step 4: 提交**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/MallCard/MallCardDistributeRecord.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/MallCardDistributeRecordRepo.cs docs/alipay/3.1/mallcarddistributerecord-indexes.md
git commit -m "$(cat <<'EOF'
feat(支付宝3.1): 为开卡幂等记录补新会员标记和查询

EOF
)"
```

---

### Task 3: 开卡契约

**Files:**

- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Service.ContractModel/AliPayOpenCardCModel.cs`

**Interfaces:**

- Consumes: 无
- Produces: `AliPayOpenCardRequest`、`AliPayOpenCardResponse`、`AliPayOpenCardInfo`、`AliPayOpenCardExtInfo`

- [ ] **Step 1: 写请求和响应**

```csharp
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.Service.ContractModel;

public class AliPayOpenCardRequest : RequestModel
{
    public long MallID { get; set; }

    [JsonProperty("template_id")]
    public string TemplateId { get; set; }

    [JsonProperty("out_serial_no")]
    public string OutSerialNo { get; set; }

    [JsonProperty("biz_card_no")]
    public string BizCardNo { get; set; }

    [JsonProperty("user_id")]
    public string UserId { get; set; }

    [JsonProperty("open_id")]
    public string OpenId { get; set; }

    [JsonProperty("union_id")]
    public string UnionId { get; set; }

    [JsonProperty("user_info")]
    public string UserInfo { get; set; }

    [JsonProperty("scene_code")]
    public string SceneCode { get; set; }

    [JsonProperty("out_string")]
    public string OutString { get; set; }

    [JsonProperty("ext_info")]
    public object ExtInfo { get; set; }
}

public class AliPayOpenCardResponse
{
    [JsonProperty("card_info")]
    public AliPayOpenCardInfo CardInfo { get; set; }

    [JsonProperty("open_card_ext_info")]
    public AliPayOpenCardExtInfo OpenCardExtInfo { get; set; }
}

public class AliPayOpenCardInfo
{
    [JsonProperty("biz_card_no")]
    public string BizCardNo { get; set; }

    [JsonProperty("external_card_no")]
    public string ExternalCardNo { get; set; }

    [JsonProperty("open_date")]
    public string OpenDate { get; set; }

    [JsonProperty("valid_date")]
    public string ValidDate { get; set; }

    [JsonProperty("level")]
    public string Level { get; set; }

    [JsonProperty("point")]
    public string Point { get; set; }

    [JsonProperty("template_id")]
    public string TemplateId { get; set; }
}

public class AliPayOpenCardExtInfo
{
    [JsonProperty("is_new_member")]
    public bool IsNewMember { get; set; }
}
```

- [ ] **Step 2: 编译契约项目**

Run: `dotnet build source/Mc.ClientUser.Shared/Mc.ClientUser.Service.ContractModel/Mc.ClientUser.Service.ContractModel.csproj --no-restore`

若缺少 Newtonsoft 引用，补上与同项目其他文件一致的包后再编译。

Expected: 编译成功

- [ ] **Step 3: 提交**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Service.ContractModel/AliPayOpenCardCModel.cs
git commit -m "$(cat <<'EOF'
feat(支付宝3.1): 增加 3.1 开卡请求和响应契约

EOF
)"
```

---

### Task 4: 开卡服务与 HostWeb 入口

**Files:**

- Create: `source/Mc.ClientUser.Service/Mc.ClientUser.Service/AliPayOpenCardBlacklist.cs`
- Create: `source/Mc.ClientUser.Service/Mc.ClientUser.Service/AliPayOpenCardService.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Areas/Alipay/Controllers/AlipayNotifyController.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Config/ServiceConfig.cs`

**Interfaces:**

- Consumes: Task 1 的规则、Task 2 的 `GetByMsgAsync` 与两个布尔字段、Task 3 的契约、`MallCardService.PostMallCard`、`UserBusniess.AddUser`、`CodeEnum.ParamsError`、`CodeEnum.Fail`、`CodeEnum.MallNotExistOrNormal`、`CodeEnum.UserIsFreezeForLogin`、`CodeEnum.MallCardIsFreezed`、`CodeEnum.UserIsMember`、`CodeEnum.MallCardOpenProcessing`
- Produces: `AliPayOpenCardService.OpenCard(AliPayOpenCardRequest request)` 返回 `Task<ResponseModel<AliPayOpenCardResponse>>`；`AliPayOpenCardBlacklist.Init(RpcHttpClient client)`；`AliPayOpenCardBlacklist.InterceptRegister(long mallId, string mobile)`

- [ ] **Step 1: 黑名单客户端**

`AliPayOpenCardBlacklist` 复制 user.api 的请求字段，不引用 WebApi 工程。`Init` 未调用或调用抛错时记日志并放行。拦截码 20、30、31 返回失败，`Message` 用网关文案；没有文案时用 `黑名单拦截`。不写 Redis。

```csharp
public static void InterceptRegister(long mallId, string mobile)
{
    if (_client == null || string.IsNullOrWhiteSpace(mobile))
    {
        return;
    }
    try
    {
        var res = _client.Post<AliPayOpenCardInterceptRequest, AliPayOpenCardInterceptResponse>("/user/intercept", new AliPayOpenCardInterceptRequest
        {
            MallID = mallId,
            Mobile = mobile,
            SNSType = (int)SNSType.AliPay,
            UseComponent = false,
            InterceptPoint = 1
        });
        if (res == null || res.Code != 1 || res.Data == null || res.Data.BizCode != 1 || res.Data.Data == null)
        {
            return;
        }
        var code = res.Data.Data.InterceptCode;
        if (code == 20 || code == 30 || code == 31)
        {
            var message = string.IsNullOrWhiteSpace(res.Data.Message) ? "黑名单拦截" : res.Data.Message;
            throw new AliPayOpenCardBlacklistException(code, message);
        }
    }
    catch (AliPayOpenCardBlacklistException)
    {
        throw;
    }
    catch (Exception ex)
    {
        Loger.GetInstance.LogInfo("支付宝3.1开卡黑名单降级放行：" + ex.Message);
    }
}
```

响应层级与 user.api 的 `UserInterceptResponse` 相同：网关 `Code != 1`、`Data.BizCode != 1` 或 `Data.Data` 为空时放行。拦截码读取 `Data.Data.InterceptCode`。

在 `ServiceConfig` 里，紧挨其他 `RpcHttpClient` 初始化，增加：

```csharp
var userRiskControlUrl = ConfigurationManager.AppSettings["UserRiskControlService"];
if (!string.IsNullOrWhiteSpace(userRiskControlUrl))
{
    var rpcClientUserRiskControl = new RpcHttpClient(userRiskControlUrl, timeout: 1000);
    rpcClientUserRiskControl.RegistTracing(TraceExtensionAct: TraceExtensionAct);
    AliPayOpenCardBlacklist.Init(rpcClientUserRiskControl);
}
```

HostWeb 配置沿用 user.api 已有的 `UserRiskControlService` 键。键不存在时不初始化，开卡按降级放行。

- [ ] **Step 2: 实现 OpenCard**

`AliPayOpenCardService` 为静态类，仓储通过 `RepositoryContainer.Resolve` 获取，与 `MeiTuanMemberCardService` 相同。方法按下面的顺序写，失败都让 `Data` 保持 null：

1. `MallID <= 0`、`template_id`、`biz_card_no`、`user_info` 为空，或 `user_id` 与 `open_id` 都为空：`CodeEnum.ParamsError`。
2. 支付宝用户标识 `platformUserId = user_id`，空则用 `open_id`。
3. 用 `TracingHelper.AddTraceLogsExtensions` 记下 `MallID`、`biz_card_no`、`platformUserId`、`out_serial_no`、`union_id`、`scene_code`、`out_string`。
4. 读 `AliPayCRMConfig`。`CardVersion != 31`：`CodeEnum.Fail`，文案 `会员卡版本不支持`。
5. 读 `MallConfig`。`CRMSNSTypeList` 不含 `SNSType.AliPay`：`CodeEnum.Fail`，文案 `商场支付宝会员卡配置未完成`。
6. 读未删除的项目级模板：`MallID`、`SNSType.AliPay`、`CardVersion == 31`、`MemberCardConfigID == 0`、`IsDeleted == false`。没有，或 `RefID != template_id`：模板不存在用文案 `商场支付宝会员卡配置未完成`，不一致用 `CodeEnum.ParamsError`。
7. 商场 `Status != Normal`：`CodeEnum.MallNotExistOrNormal`。集团 `ProjectConfig` 不存在：`CodeEnum.Fail`，文案 `商场基础配置未完成（商场配置）`。
8. `GetByMsgAsync(mallId, SNSType.AliPay, biz_card_no)` 命中：不注册、不调用 `PostMallCard`、不改 `RefID` 和 `IsNewMember`。再读该用户的正常猫酷卡。有 `CardNo` 则 `external_card_no` 用 `CardNo`，积分和等级取该卡；没有则 `external_card_no` 用记录上的 `RefID`，`point = "0"`，等级用默认卡样名称。`is_new_member` 用记录上的 `IsNewMember`。返回成功。
9. `AliPayOpenCardRules.ParseForm`。手机号为空：`CodeEnum.ParamsError`。
10. 调用 `AliPayOpenCardBlacklist.InterceptRegister`。捕获 `AliPayOpenCardBlacklistException` 后返回 `CodeEnum.Fail` 和异常文案。
11. 按手机号和 `ProjectType` 查未删除用户。没有则 `UserBusniess.AddUser`，`DataSource = DataSource.MiniAliPay`，`MallID`、`Mobile`、`ProjectType` 填本次值。注册失败原样返回。
12. 用户 `Status == Freezed`：`CodeEnum.UserIsFreezeForLogin`。
13. 正常猫酷卡冻结：`CodeEnum.MallCardIsFreezed`。
14. 按 `MallID + UserID + SNSType.AliPay + Status.Normal` 查 `UserSNSInfo`。没有则插入，`OauthID = platformUserId`。已有则不插入、不改 `OauthID`。
15. 已有正常且 `IsBindUser` 的猫酷卡：不调用 `PostMallCard`。`IsNewMember = false`。`external_card_no`、积分、等级、`open_date` 取该卡。
16. 没有猫酷卡：把 `AliPayOpenCardFieldList` 里 `IsOpenCard && IsMust` 的字段映射到 Task 1 的键（`Mobile`、`Gender`、`UserName`、`Birthday`、`IDNum`、`Email`、`Address`）。`MissingRequired` 非空则 `CodeEnum.Fail`，文案 `开卡必填字段不满足`，不调用 `PostMallCard`。
17. 调用 `PostMallCard`。`SNSType = AliPay`，`OauthID = platformUserId`，`DataSource = MiniAliPay`，手机号和表单里的空缺资料放进现有 `UserInfo` JSON。返回码是成功、`UserIsMember` 或 `MallCardOpenProcessing` 时继续。其他码原样返回，不写幂等记录。
18. 再读一次猫酷卡。有 `CardNo`：`external_card_no` 为该卡号，积分和等级取该卡，`IsNewMember = true`，`open_date` 取 `CreateTime`。没有：`CreateIncIDAsync` 后 `BuildFakeCardNo(id, DateTime.Now)`，`point = "0"`，等级为 `MemberCardConfig` 里 `IsDefault && Status.Normal` 的 `Title`，`open_date` 为本次请求时间，`IsNewMember = true`。
19. 插入 `MallCardDistributeRecord`：`MsgID = biz_card_no`，`RefID` 为这次实际准备返回的 `external_card_no`，`OpenID = platformUserId`，`UserID`，`SNSType = AliPay`，`IsNewMember` 为本次结论。`WriteConcern.Acknowledged`。捕获重复键后 `GetByMsgAsync`，按第 8 步返回。
20. 成功响应回显 `biz_card_no`、`template_id`。`valid_date = "2120-01-01 23:59:59"`。`point` 用 `Bonus` 的十进制字符串，没有卡时为 `"0"`。日期格式 `yyyy-MM-dd HH:mm:ss`。
21. 日志再补：是否命中幂等、`IsNewMember`、返回的是真实卡号还是假卡号、`PostMallCard` 的码。

性别写入 `PostMallCard` 的用户资料时：`AliPayFormGender.Male` 写 `GenderType.Male`，`Female` 写 `GenderType.Female`，`Unknown` 不写。

- [ ] **Step 3: 暴露 Action**

在 `AlipayNotifyController` 增加：

```csharp
[HttpPost]
public async Task<ResponseModel<AliPayOpenCardResponse>> OpenCard(AliPayOpenCardRequest request)
{
    return await AliPayOpenCardService.OpenCard(request);
}
```

不要把 `UserCardNotify` 放进这个方法。

- [ ] **Step 4: 编译 HostWeb**

Run: `dotnet build source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Mc.ClientUser.Service.HostWeb.csproj --no-restore`

Expected: 编译成功。`OpenCardFromAli` 的 diff 为空。

- [ ] **Step 5: 提交**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.Service/AliPayOpenCardBlacklist.cs source/Mc.ClientUser.Service/Mc.ClientUser.Service/AliPayOpenCardService.cs source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Areas/Alipay/Controllers/AlipayNotifyController.cs source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Config/ServiceConfig.cs
git commit -m "$(cat <<'EOF'
feat(支付宝3.1): 提供 OP 调用的 3.1 开卡接口

EOF
)"
```

---

### Task 5: 开卡成功通知、挡住 CardOpen、假卡号回写

**Files:**

- Create: `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AliPayOpenCardNotify.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Areas/Alipay/Controllers/AlipayNotifyController.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayObserver.cs` 的 `MallCardUpdate`，约 78–92 行和 213–223 行

**Interfaces:**

- Consumes: `AliPayOpenCardRules.CanRewriteExternalCard`、`BuildRewriteBizContent`、`IsFakeCardNo`、`MallCardDistributeRecordRepo.GetByMsgAsync`、`MallCardSNSTaskBusiness.AddTask`、`APIClient.GetInstance.CardUpdate`
- Produces:
  - `AliPayOpenCardNotify.OnCardOpened(ApliUserCardNotifyRequest request)` 返回 `Task`
  - `AliPayOpenCardNotify.TryRewriteExternalCardNo(long mallId, long userId)` 返回 `Task<AliPayRewriteResult>`。`Attempted` 表示至少有一条记录通过了 `CanRewriteExternalCard`。`Succeeded` 表示这些记录的 OP 调用全部成功。条件不齐时 `Attempted = false`

- [ ] **Step 1: 写通知与回写**

`AliPayRewriteResult` 只有两个布尔字段：`Attempted`、`Succeeded`。

`OnCardOpened`：

- `Event_Code != CARD_STATUS_CHANGE` 或 `Card_Status` 不是 `NORMAL`：直接返回。
- 读 `AliPayCRMConfig`。`CardVersion != 31`：记 `Card_Status` 后返回，不读不写 `MallCardSNS`。
- `GetByMsgAsync(request.MallID, SNSType.AliPay, request.Biz_Card_No)` 为空：记日志后返回。
- 没有 `RefID == Biz_Card_No` 且 `Status.Normal` 且 `SNSType.AliPay` 的 `MallCardSNS` 时插入：`RefID = Biz_Card_No`，`OpenID = AlipyUID`，`UserID` 取幂等记录，`MallID = request.MallID`。
- 然后调用 `TryRewriteExternalCardNo(request.MallID, record.UserID)`。`Attempted && !Succeeded` 时补投 `MallCardSNSTask`：`Act = 2`，`UserID`、`MallID` 用幂等记录。`Attempted == false` 时不补投。

`TryRewriteExternalCardNo`：

- 读配置、该用户正常猫酷卡、`RefID` 等于某条幂等记录且 `IsFakeCardNo` 的记录、以及 `RefID == 该记录.MsgID` 的正常 `MallCardSNS`。一个用户可能有多条假卡号记录时，逐条判断 `CanRewriteExternalCard`。
- 为 true 时用项目级模板 `RefID`、当前 `Bonus` 字符串、当前 `CardTitle` 组 JSON，调用 `CardUpdate(new AliRequest { BizContent = json, MallID = mallId })`。
- OP 成功：`Update.Set(t => t.ExternalCardRewritten, true).Set(t => t.UpdateTime, DateTime.Now)`，不改 `RefID`。记真实卡号和结果。
- 有一条 OP 失败：`Succeeded = false`。已经成功的记录保持 `ExternalCardRewritten = true`。
- 该方法不调用 `AlipayHelper.MallCardDTO`。按该用户全部 `SNSType.AliPay` 且 `ExternalCardRewritten == false` 的幂等记录逐条判断，不用只返回一条的查询决定失败。

- [ ] **Step 2: 接到 UserCardNotify**

`UNBUND` 分支保持现在的 `DeleteUserCard`。在它后面、`return res` 前面：

```csharp
if (request.Event_Code == "CARD_STATUS_CHANGE" && request.Card_Status == "NORMAL")
{
    await AliPayOpenCardNotify.OnCardOpened(request);
}
```

- [ ] **Step 3: 改 MallCardUpdate**

在读到 `mallconfig` 且确认包含支付宝之后、`if (mallcardsns == null) request.Act = 1` 之前：

```csharp
var aliPayConfig = await aliPayCRMConfigRepo.GetAsync(t => t.MallID == request.MallID);
var cardVersion = aliPayConfig == null ? 30 : aliPayConfig.CardVersion;
if (cardVersion == 31 && mallcardsns == null)
{
    await AliPayOpenCardNotify.TryRewriteExternalCardNo(request.MallID, request.UserID);
    return res;
}
```

`AlipayObserver` 若还没有 `AliPayCRMConfigRepo` 字段，按本类其他仓储一样用 `RepositoryContainer.Resolve<AliPayCRMConfigRepo>()` 增加一个。

在现有 `request.Act == 2` 分支调用 `MallCardDTO` 之前：

```csharp
if (cardVersion == 31)
{
    var rewrite = await AliPayOpenCardNotify.TryRewriteExternalCardNo(request.MallID, request.UserID);
    if (rewrite.Attempted && rewrite.Succeeded)
    {
        return res;
    }
    if (rewrite.Attempted && !rewrite.Succeeded)
    {
        res.Code = CodeEnum.Fail.GetValue();
        res.Message = "支付宝会员卡号回写失败";
        return res;
    }
}
```

这样：换号已经成功则不再发 `state = 2` 组包；换号条件成立但 OP 失败则让 SNS 任务按失败重试；没有需要换号的记录时，继续走原来的 `Act == 2`。

`cardVersion` 提到方法前部，两个分支共用。早期返回使用的 `res` 保持 `ResponseModel` 默认成功码，SNS 任务会被删掉，不会反复 `CardOpen`。

- [ ] **Step 4: 编译观察者所在工程**

Run: `dotnet build source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/Mc.ClientUser.ThirdPartAgentOnline.csproj --no-restore`

Expected: 编译成功。`MallCardDTO` 的 `changed_point` 代码没有被修改。

- [ ] **Step 5: 提交**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AliPayOpenCardNotify.cs source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayObserver.cs source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Areas/Alipay/Controllers/AlipayNotifyController.cs
git commit -m "$(cat <<'EOF'
feat(支付宝3.1): 开卡成功写卡关系并回写假卡号

EOF
)"
```

---

### Task 6: 小程序开卡参数

**Files:**

- Create: `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Models/Alipay/AlipayOpenCardParamsData.cs`
- Modify: `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Service/IAlipayService.cs`
- Modify: `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Service/AlipayService.cs`
- Modify: `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Controllers/AlipayController.cs`

**Interfaces:**

- Consumes: `AliPayOpenCardRules.DecideOpenCardParamsCode`、`BuildOutString`、`AlipayActivateUrlApplyRequest`、`GetAppAuthListAsync`、`EnvelopeResult<T>`
- Produces: `IAlipayService.GetOpenCardParams(AlipayActivateUrlApplyRequest request)` 返回 `Task<EnvelopeResult<AlipayOpenCardParamsData>>`

- [ ] **Step 1: 响应模型**

```csharp
namespace Mc.ClientUser.API.HostCore.Models.Alipay;

public class AlipayOpenCardParamsData
{
    public string TemplateId { get; set; }
    public string TemplateAppId { get; set; }
    public string OutString { get; set; }
    public string PageType { get; set; }
}
```

- [ ] **Step 2: 实现 GetOpenCardParams**

在 `AlipayService` 增加方法。`BusinessSourceID <= 0` 时赋 `AlipayBusinessSourceID`。`DataSource == 0` 时赋 `DataSource.MiniAliPay`。这两处与 `GetCardActivateUrl` / `GetAlipayCardActivateUrl` 相同。

查询放在 try 里。异常时 `Code = -1`，`Data = null`，`Message` 记异常信息。

正常路径：

- `MallID` 为空视为没有商场。
- 读 `AliPayCRMConfig.CardVersion`，没有配置视为 30。
- 读项目级模板 `RefID`。条件与开卡服务相同。
- `TemplateAppId`：调用 `GetAppAuthListAsync`，`AppTypes` 为 `MemberCard` 和 `MallGroupMemberCard`。先取 `Status.Normal && Actived && AppType == MemberCard` 的 `AuthAppId`，否则取 `MallGroupMemberCard`。这与 `AliPayProjectTemplateSaver.ResolveSpiAppIdAsync` 的优先级相同。调用失败或返回空不是异常，`hasAppId = false`。
- `pageType = "half"`。
- `code = DecideOpenCardParamsCode(...)`。
- `code == 1` 时 `Data` 填四个字段，`WithOK()`。
- `code != 1` 时 `Data = null`，`Code = code`。

`GetCardActivateUrl` 的方法体不要改。

- [ ] **Step 3: 挂到控制器**

```csharp
[HttpPost]
public Task<EnvelopeResult<AlipayOpenCardParamsData>> GetOpenCardParams(AlipayActivateUrlApplyRequest request)
    => _alipayService.GetOpenCardParams(request);
```

接口 `IAlipayService` 增加同签名方法。

- [ ] **Step 4: 编译用户 API 并重跑规则测试**

Run: `dotnet build source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Mallcoo.ClientUser.WebApi.csproj --no-restore`

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter FullyQualifiedName~AliPayOpenCardRulesTests`

Expected: 编译成功，测试 PASS。

- [ ] **Step 5: 提交**

```bash
git add source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Models/Alipay/AlipayOpenCardParamsData.cs source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Service/IAlipayService.cs source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Service/AlipayService.cs source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/Controllers/AlipayController.cs
git commit -m "$(cat <<'EOF'
feat(支付宝3.1): 返回小程序开卡组件参数

EOF
)"
```

---

## 验收对照

实现完成后按需求 §6 核对。第 4 条假卡号长度按设计改为 24。黑名单以 `/user/intercept` 的失败返回为准。风控中心按本文 Global Constraints：不调用 `CheckRiskV2`，不写 Redis。

手动核对这些调用链，因为它们依赖 Mongo 和 OP，没有自动化测试：

1. `CardVersion != 31` 的 `OpenCard` 在注册用户之前返回。
2. 新用户首次请求会注册并调用 `PostMallCard`，此时没有 `MallCardSNS`。
3. 已有正常会员不调用 `PostMallCard`，仍插入一条 `RefID` 为真实卡号的幂等记录。
4. 同一 `biz_card_no` 第二次不增加用户、任务和幂等记录。
5. `MallCardUpdate` 在 3.1 且没有 SNS 时看不到 `CardOpen`。
6. `NORMAL` 插入的 `MallCardSNS.RefID` 是 `biz_card_no`。非 31 的 `NORMAL` 不写。`UNBUND` 仍只删卡。
7. 假卡号记录在真实 `CardNo` 与 SNS 都存在时只成功 `CardUpdate` 一次，报文没有 `changed_point` 和 `trade_no`。
8. `GetOpenCardParams` 在版本 31 且模板、AppId 都有时 `m = 1`。升级状态 20、21、22 不改变这个结果。缺条件时 `m = 2` 且 `d` 为 null。
