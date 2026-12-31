# 支付宝会员卡 3.1 后台配置与下游读取 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 项目层支付宝会员卡配置支持 3.1 合并模板的保存、组包和回填，下游支付宝模板读取走统一方法，3.0 商场的原查询接口签名和旧版页面保持不变。

**Architecture:** 版本判断、配置检查、字段 diff、图片头校验、扩展版 BizContent 组包都做成不访问数据库的纯函数，先用 xUnit 锁住行为。`MemberCardConfigSNSRepo` 新增读取方法，内部按纯函数决定查项目级记录还是回落。3.0 的 `AlipayHelper.MemberCardConfigDto` 不改。`YunShanFuHelper` 不改。运营层【B】不建。

**Tech Stack:** .NET 6、MongoDB、xUnit、现有 `OPService.ImageUpload` / `CardTemplateCreate` / `CardTemplateModify`、MP 后台 jQuery。

## Global Constraints

- 新版形态：`CardVersion == 31 || (UpgradeStatus >= 11 && UpgradeStatus <= 22)`
- 禁止保存：`UpgradeStatus >= 20 && UpgradeStatus < 30`
- 自动回检只在状态 11 或 12 时把状态改为 12 或 11
- 取消状态是 90，不使用 1 或 3
- 高级配置只在新版形态展示，旧版调用保存接口必须拒绝
- 统一读取入参只有 `mallID`、`memberCardConfigID`、`snsType`
- `MemberCardConfigSNSRepo.GetList` 的签名和过滤不改
- `GetMemberCardConfigSNS` 的请求和响应类型不改
- `YunShanFuHelper` 两处查询不改
- 3.0 的 `MemberCardConfigDto` 不改
- 新建配置显式写 `CardVersion = 31`、`UpgradeStatus = 0`；存量缺字段默认 `CardVersion = 30`、`UpgradeStatus = 0`
- 三次保存只更新本页字段
- 模板调用失败不写 `MemberCardConfigSNS`
- 创建项目级记录后不软删、不改写旧卡样记录。新旧模板只靠 `CardVersion` 区分
- C-4、C-5 只统计 `CardVersion = 31`、`MemberCardConfigID = 0`、`IsDeleted = false` 的支付宝记录
- 部分唯一索引由上线脚本创建，应用启动不建索引
- 不建升级任务表、升级日志表和运营层页面

---

## 文件结构

新建：

- `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardVersion.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardUpgradeStatus.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardRules.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayImageChecker.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayConfigDiff.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayCardConfigChecker.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayTemplateBizContentBuilder.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardConfigChangeLog.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPayCardConfigChangeLogRepo.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardRulesTests.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayImageCheckerTests.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayConfigDiffTests.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardConfigCheckerTests.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayTemplateBizContentBuilderTests.cs`
- `docs/alipay/3.1/membercardconfigsns-indexes.md`

修改：

- `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj` 增加对 `Mc.ClientUser.Enum` 的 ProjectReference
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/MallCard/MemberCardConfigSNS.cs`
- `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/MemberCardConfigSNSRepo.cs`
- `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayHelper.cs` 只替换读取点，不改 `MemberCardConfigDto`
- `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayObserver.cs` 读取点，以及 3.1 保存时的创建/修改分支
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/AliPayController.cs`
- `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MemberController.cs` 约 3410 行的支付宝查询
- `source/Mc.ClientUser.Service/Mc.ClientUser.Service/MemberCardConfigSerivce.cs` 的 `GetMemberCardConfigSNS`
- 开卡页、卡详情页的 cshtml 与 `wwwroot/assets/scripts/alipay/` 下对应脚本

不修改：`YunShanFuHelper.cs`、`MemberCardConfigSNSRepo.GetList`。

---

### Task 1: 版本规则

**Files:**

- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardVersion.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardUpgradeStatus.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardRules.cs`
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj`
- Test: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardRulesTests.cs`

**Interfaces:**

- Produces: `AliPayCardVersion`、`AliPayCardUpgradeStatus`、`AliPayCardRules.IsNewUi`、`IsSaveBlocked`、`CanAutoRecheck`、`ShowsUpgradeBanner`

- [ ] **Step 1: 写失败测试**

在测试 csproj 的 `ItemGroup` 里追加：

```xml
<ProjectReference Include="..\Mc.ClientUser.Enum\Mc.ClientUser.Enum.csproj" />
```

`AliPayCardRulesTests.cs`：

```csharp
using Mc.ClientUser.Enum;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayCardRulesTests
{
    [Theory]
    [InlineData(31, 0, true)]
    [InlineData(30, 11, true)]
    [InlineData(30, 22, true)]
    [InlineData(30, 0, false)]
    [InlineData(30, 10, false)]
    [InlineData(30, 90, false)]
    public void IsNewUi_uses_version_or_status_band(int version, int status, bool expected)
    {
        AliPayCardRules.IsNewUi(version, status).ShouldBe(expected);
    }

    [Theory]
    [InlineData(20, true)]
    [InlineData(21, true)]
    [InlineData(22, true)]
    [InlineData(11, false)]
    [InlineData(12, false)]
    [InlineData(30, false)]
    [InlineData(90, false)]
    public void IsSaveBlocked_only_during_execution(int status, bool expected)
    {
        AliPayCardRules.IsSaveBlocked(status).ShouldBe(expected);
    }

    [Theory]
    [InlineData(11, true)]
    [InlineData(12, true)]
    [InlineData(10, false)]
    [InlineData(20, false)]
    public void CanAutoRecheck_only_for_11_and_12(int status, bool expected)
    {
        AliPayCardRules.CanAutoRecheck(status).ShouldBe(expected);
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(22, true)]
    [InlineData(0, false)]
    [InlineData(30, false)]
    [InlineData(90, false)]
    public void ShowsUpgradeBanner_for_10_through_22(int status, bool expected)
    {
        AliPayCardRules.ShowsUpgradeBanner(status).ShouldBe(expected);
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter AliPayCardRulesTests`

Expected: FAIL，找不到 `AliPayCardRules`

- [ ] **Step 3: 写枚举和规则**

`AliPayCardVersion.cs`：

```csharp
namespace Mc.ClientUser.Enum
{
    public enum AliPayCardVersion
    {
        V3_0 = 30,
        V3_1 = 31
    }
}
```

`AliPayCardUpgradeStatus.cs`：

```csharp
namespace Mc.ClientUser.Enum
{
    public enum AliPayCardUpgradeStatus
    {
        None = 0,
        PendingCheck = 10,
        WaitingConfig = 11,
        Configured = 12,
        Upgrading = 20,
        Paused = 21,
        Failed = 22,
        Completed = 30,
        Canceled = 90
    }
}
```

`AliPayCardRules.cs`：

```csharp
namespace Mc.ClientUser.Enum
{
    public static class AliPayCardRules
    {
        public static bool IsNewUi(int cardVersion, int upgradeStatus)
        {
            return cardVersion == (int)AliPayCardVersion.V3_1
                || (upgradeStatus >= (int)AliPayCardUpgradeStatus.WaitingConfig
                    && upgradeStatus <= (int)AliPayCardUpgradeStatus.Failed);
        }

        public static bool IsSaveBlocked(int upgradeStatus)
        {
            return upgradeStatus >= (int)AliPayCardUpgradeStatus.Upgrading
                && upgradeStatus < (int)AliPayCardUpgradeStatus.Completed;
        }

        public static bool CanAutoRecheck(int upgradeStatus)
        {
            return upgradeStatus == (int)AliPayCardUpgradeStatus.WaitingConfig
                || upgradeStatus == (int)AliPayCardUpgradeStatus.Configured;
        }

        public static bool ShowsUpgradeBanner(int upgradeStatus)
        {
            return upgradeStatus >= (int)AliPayCardUpgradeStatus.PendingCheck
                && upgradeStatus <= (int)AliPayCardUpgradeStatus.Failed;
        }
    }
}
```

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter AliPayCardRulesTests`

Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardVersion.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardUpgradeStatus.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayCardRules.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardRulesTests.cs
git commit -m "feat(支付宝3.1): 增加卡版本与升级状态判断"
```

---

### Task 2: 配置与模板实体字段

**Files:**

- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs`
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/MallCard/MemberCardConfigSNS.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardConfigChangeLog.cs`

**Interfaces:**

- Consumes: `AliPayCardVersion`、`AliPayCardUpgradeStatus`
- Produces: `AliPayCRMConfig.UnifiedBackgroundImage`、`EnableAliPayPointMultiple`、`EnableAliPayPointExpireNotify`、`UpgradeStatus`、`CardVersion`；`MemberCardConfigSNS.IsDeleted`、`CardVersion`；`AliPayCardConfigChangeLog`

- [ ] **Step 1: 给 AliPayCRMConfig 增加字段**

在 `AliPayOpenCardFieldList` 之后增加：

```csharp
public string UnifiedBackgroundImage { get; set; }

public bool EnableAliPayPointMultiple { get; set; }

public bool EnableAliPayPointExpireNotify { get; set; }

public int UpgradeStatus { get; set; }

public int CardVersion { get; set; }
```

构造函数在现有赋值后增加 `CardVersion = (int)Enum.AliPayCardVersion.V3_0;` 与 `UpgradeStatus = (int)Enum.AliPayCardUpgradeStatus.None;`。不要删除 `IsDefaultRedirect = true` 和 `IsCloudMallDefaultRedirect = true`。

- [ ] **Step 2: 给 MemberCardConfigSNS 增加字段**

```csharp
public bool IsDeleted { get; set; }

public int CardVersion { get; set; }
```

构造函数增加 `IsDeleted = false;` 与 `CardVersion = 30;`。

- [ ] **Step 3: 新增变更日志实体**

```csharp
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Entity.AliPay
{
    [BsonIgnoreExtraElements]
    public class AliPayCardConfigChangeLog : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public int ConfigType { get; set; }
        public long OperatorID { get; set; }
        public string Operator { get; set; }
        public List<AliPayConfigFieldChange> Changes { get; set; }
        public int Result { get; set; }
        public string FailReason { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }

    public class AliPayConfigFieldChange
    {
        public string Field { get; set; }
        public string FieldLabel { get; set; }
        public string Before { get; set; }
        public string After { get; set; }
    }
}
```

`ConfigType`：1 开卡，2 卡详情，3 高级配置。`Result`：1 成功，2 失败。

- [ ] **Step 4: 编译实体项目**

Run: `dotnet build source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/Mc.ClientUser.Entity.csproj -f netstandard2.1`

Expected: 成功

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/MallCard/MemberCardConfigSNS.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCardConfigChangeLog.cs
git commit -m "feat(支付宝3.1): 为配置和模板关系增加版本字段"
```

---

### Task 3: 图片头校验

**Files:**

- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayImageChecker.cs`
- Test: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayImageCheckerTests.cs`

**Interfaces:**

- Produces: `AliPayImageChecker.Validate(byte[] content, int maxBytes = 2 * 1024 * 1024)` 返回 `null` 表示通过，否则返回中文错误

- [ ] **Step 1: 写失败测试**

```csharp
using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayImageCheckerTests
{
    [Fact]
    public void Validate_accepts_png_with_enough_pixels()
    {
        AliPayImageChecker.Validate(Png(1020, 643)).ShouldBeNull();
    }

    [Fact]
    public void Validate_rejects_small_png()
    {
        AliPayImageChecker.Validate(Png(100, 100)).ShouldNotBeNull();
    }

    [Fact]
    public void Validate_rejects_gif_header()
    {
        var gif = new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 };
        AliPayImageChecker.Validate(gif).ShouldNotBeNull();
    }

    private static byte[] Png(int width, int height)
    {
        var bytes = new byte[24];
        bytes[0] = 0x89; bytes[1] = 0x50; bytes[2] = 0x4E; bytes[3] = 0x47;
        bytes[16] = (byte)(width >> 24);
        bytes[17] = (byte)(width >> 16);
        bytes[18] = (byte)(width >> 8);
        bytes[19] = (byte)width;
        bytes[20] = (byte)(height >> 24);
        bytes[21] = (byte)(height >> 16);
        bytes[22] = (byte)(height >> 8);
        bytes[23] = (byte)height;
        return bytes;
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter AliPayImageCheckerTests`

Expected: FAIL

- [ ] **Step 3: 实现校验**

```csharp
namespace Mc.ClientUser.Util.AliPay
{
    public static class AliPayImageChecker
    {
        public static string Validate(byte[] content, int maxBytes = 2 * 1024 * 1024)
        {
            if (content == null || content.Length == 0)
            {
                return "请上传统一背景图";
            }
            if (content.Length > maxBytes)
            {
                return "图片不能超过 2MB";
            }
            int width;
            int height;
            if (IsPng(content))
            {
                width = ReadInt32BigEndian(content, 16);
                height = ReadInt32BigEndian(content, 20);
            }
            else if (IsJpeg(content) && TryReadJpegSize(content, out width, out height))
            {
            }
            else
            {
                return "仅支持 PNG 或 JPG";
            }
            if (width < 1020 || height < 643)
            {
                return "图片尺寸不能小于 1020×643";
            }
            return null;
        }

        private static bool IsPng(byte[] content)
        {
            return content.Length >= 24
                && content[0] == 0x89 && content[1] == 0x50 && content[2] == 0x4E && content[3] == 0x47;
        }

        private static bool IsJpeg(byte[] content)
        {
            return content.Length >= 4 && content[0] == 0xFF && content[1] == 0xD8;
        }

        private static int ReadInt32BigEndian(byte[] content, int offset)
        {
            return (content[offset] << 24) | (content[offset + 1] << 16) | (content[offset + 2] << 8) | content[offset + 3];
        }

        private static bool TryReadJpegSize(byte[] content, out int width, out int height)
        {
            width = 0;
            height = 0;
            var index = 2;
            while (index + 8 < content.Length)
            {
                if (content[index] != 0xFF)
                {
                    return false;
                }
                var marker = content[index + 1];
                if (marker == 0xC0 || marker == 0xC2)
                {
                    height = (content[index + 5] << 8) | content[index + 6];
                    width = (content[index + 7] << 8) | content[index + 8];
                    return true;
                }
                var length = (content[index + 2] << 8) | content[index + 3];
                if (length < 2)
                {
                    return false;
                }
                index += 2 + length;
            }
            return false;
        }
    }
}
```

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter AliPayImageCheckerTests`

Expected: PASS。若手写 PNG 头不足以让实现读到宽高，把测试图片改成最小合法 PNG/JPEG 字节，断言文案保持上面三条。

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayImageChecker.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayImageCheckerTests.cs
git commit -m "feat(支付宝3.1): 校验统一背景图的真实格式和尺寸"
```

---

### Task 4: 字段 diff 与配置检查

**Files:**

- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayConfigDiff.cs`
- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayCardConfigChecker.cs`
- Test: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayConfigDiffTests.cs`
- Test: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardConfigCheckerTests.cs`

**Interfaces:**

- Produces: `AliPayConfigDiff.Collect(IReadOnlyList<(string Field, string Label, string Before, string After)> pairs)`
- Produces: `AliPayCardConfigChecker.Check(AliPayCardCheckInput input)` 返回未通过项列表。项含 `Code`、`Name`、`Reason`

检查输入只含已取好的值：`UnifiedBackgroundImage`、`BackgroundReachable`、`IsDiyCardTitle`、`DiyCardTitle`、`MallName`、`CardNoShowWays`、`ProjectTemplateCount`、`ProjectTemplateRefId`。C-1 的 HTTP 访问由调用方完成，纯函数只看 `BackgroundReachable`。

- [ ] **Step 1: 写 diff 测试**

```csharp
using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayConfigDiffTests
{
    [Fact]
    public void Collect_skips_unchanged_fields()
    {
        var changes = AliPayConfigDiff.Collect(new[]
        {
            ("RedirectUrl", "跳转地址", "https://a", "https://a"),
            ("DiyCardTitle", "卡标题", "旧", "新")
        });
        changes.Count.ShouldBe(1);
        changes[0].Field.ShouldBe("DiyCardTitle");
        changes[0].FieldLabel.ShouldBe("卡标题");
        changes[0].Before.ShouldBe("旧");
        changes[0].After.ShouldBe("新");
    }
}
```

- [ ] **Step 2: 写检查测试**

```csharp
using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayCardConfigCheckerTests
{
    [Fact]
    public void Check_returns_empty_when_all_items_pass()
    {
        AliPayCardConfigChecker.Check(Valid()).ShouldBeEmpty();
    }

    [Fact]
    public void Check_reports_each_failed_item()
    {
        var input = Valid();
        input.UnifiedBackgroundImage = "";
        input.BackgroundReachable = false;
        input.IsDiyCardTitle = true;
        input.DiyCardTitle = "";
        input.CardNoShowWays = 0;
        input.ProjectTemplateCount = 2;
        var codes = AliPayCardConfigChecker.Check(input).Select(t => t.Code).ToArray();
        codes.ShouldBe(new[] { "C-1", "C-2", "C-3", "C-5" });
    }

    [Fact]
    public void Check_reports_missing_template()
    {
        var input = Valid();
        input.ProjectTemplateCount = 0;
        AliPayCardConfigChecker.Check(input).Single().Code.ShouldBe("C-4");
    }

    private static AliPayCardCheckInput Valid()
    {
        return new AliPayCardCheckInput
        {
            UnifiedBackgroundImage = "https://img/a.png",
            BackgroundReachable = true,
            IsDiyCardTitle = false,
            MallName = "商场",
            CardNoShowWays = 1,
            ProjectTemplateCount = 1,
            ProjectTemplateRefId = "T1"
        };
    }
}
```

- [ ] **Step 3: 运行测试确认失败**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter "AliPayConfigDiffTests|AliPayCardConfigCheckerTests"`

Expected: FAIL

- [ ] **Step 4: 实现两个纯函数并确认测试通过**

`AliPayConfigDiff.Collect` 跳过 `Before == After` 的项，返回 `List<AliPayFieldChange>`。`AliPayCardConfigChecker.Check` 按顺序追加未通过项：背景图为空时原因是「请上传统一背景图」，非空但 `BackgroundReachable == false` 时原因是「统一背景图无法访问」；自定义标题为空，或非自定义且商场名为空时原因是「请设置卡 title 名称」；`CardNoShowWays` 不是 1 或 2 时原因是「请选择卡号展示方式」；`ProjectTemplateCount == 0` 或 `RefId` 为空时原因是「请先保存卡详情配置以生成模板」；`ProjectTemplateCount > 1` 时原因是「检测到多条模板记录，请联系研发处理」。同一项只追加一次。

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter "AliPayConfigDiffTests|AliPayCardConfigCheckerTests"`

Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayConfigDiff.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayCardConfigChecker.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayConfigDiffTests.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayCardConfigCheckerTests.cs
git commit -m "feat(支付宝3.1): 增加配置字段对比和检查规则"
```

---

### Task 5: 扩展版 BizContent 组包

**Files:**

- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayTemplateBizContentBuilder.cs`
- Test: `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayTemplateBizContentBuilderTests.cs`

**Interfaces:**

- Produces: `AliPayTemplateBizContentBuilder.Build(AliPayTemplateBuildInput input)` 返回 JSON 字符串

`AliPayTemplateBuildInput` 包含：`IsCreate`、`TemplateId`、`SpiAppId`、`BrandName`、`CardShowName`、`BackgroundId`、`LogoId`、`WriteOffType`、`Levels`（`Level`、`LevelShowName`、`LevelIcon`、`LevelDesc`）、`ColumnInfoList`、`CardActionList`、`OpenCardUrl`、`ShopIds`。图片上传不在这个类里，入参已经是支付宝图片 ID。

- [ ] **Step 1: 写失败测试**

断言创建 JSON 含 `spi_app_id`、`brand_name`、`request_id`、`card_level_conf`、`background_id`、`logo_id`、`bg_color`，且不含 `color`、不含 `template_id`。`request_id` 长度不超过 32。修改 JSON 含 `template_id`，不含 `card_type`。`card_show_name` 超过 10 个字符时抛 `ArgumentException`。`Levels` 为空时抛 `ArgumentException`。

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter AliPayTemplateBizContentBuilderTests`

Expected: FAIL

- [ ] **Step 3: 实现组包**

`request_id` 用 `Guid.NewGuid().ToString("N")`。`card_type` 仅创建时写 `OUT_MEMBER_CARD`。`biz_no_suffix_len` 为 `"30"`。`bg_color` 为 `rgb(55,112,179)`。`field_rule_list` 固定 `Balance` / `ASSIGN_FROM_REQUEST` / `Balance`。`column_info_list`、`card_action_list`、`shop_ids` 沿用调用方传入的 3.0 结构；空列表不输出 `column_info_list`。`open_card_conf.open_card_source_type` 为 `ISV`。

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter AliPayTemplateBizContentBuilderTests`

Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Util/AliPay/AliPayTemplateBizContentBuilder.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/AliPayTemplateBizContentBuilderTests.cs
git commit -m "feat(支付宝3.1): 组装合并模板扩展版 BizContent"
```

---

### Task 6: 统一读取

**Files:**

- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/MemberCardConfigSNSRepo.cs`

**Interfaces:**

- Consumes: `SNSType`
- Produces: `GetAliPayTemplate(long mallID, long? memberCardConfigID, SNSType snsType)`、`GetAliPayTemplateList(long mallID, long? memberCardConfigID, SNSType snsType)`

- [ ] **Step 1: 在 Repo 增加两个方法，不改 GetList**

`snsType != SNSType.AliPay` 时，`GetAliPayTemplateList` 调用现有 `GetList(mallID, memberCardConfigID, snsType)`。`GetAliPayTemplate` 取该列表的第一条，没有则返回 null。

`snsType == SNSType.AliPay` 时：

```csharp
var project = await GetAsync(t => t.MallID == mallID
    && t.SNSType == SNSType.AliPay
    && t.CardVersion == 31
    && t.MemberCardConfigID == 0
    && t.IsDeleted == false);
```

列表方法在 `project != null` 时返回只含这一条的列表。单条方法在 `project != null` 时直接返回 `project`，忽略入参卡样 ID。

`project == null` 时回落：

```csharp
Filter.Eq(t => t.MallID, mallID)
Filter.Eq(t => t.SNSType, SNSType.AliPay)
Filter.In(t => t.CardVersion, new int?[] { 30, null })
Filter.In(t => t.IsDeleted, new bool?[] { false, null })
```

入参 `memberCardConfigID` 有值时再 `Filter.Eq(t => t.MemberCardConfigID, memberCardConfigID.Value)`。单条方法返回第一条，列表方法返回全部。

- [ ] **Step 2: 编译 Repository 项目**

Run: `dotnet build source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/Mc.ClientUser.Repository.csproj -f netstandard2.1`

Expected: 成功。若 `Filter.In` 不能直接匹配缺字段，改用 `Filter.Or(Filter.Eq(30), Filter.Eq(null), Filter.Exists(false))` 中与 Mongo 驱动版本匹配、且能命中缺字段的写法，并在方法注释写明缺字段与 null 等价。禁止用单独的 `$exists: false` 作为唯一条件。

- [ ] **Step 3: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/MemberCardConfigSNSRepo.cs
git commit -m "feat(支付宝3.1): 增加支付宝模板统一读取"
```

---

### Task 7: 替换支付宝读取点

**Files:**

- Modify: `AlipayHelper.cs` 中 233、313、424、468、529 行附近的 `GetAsync`
- Modify: `AlipayObserver.cs` 中 249、453 行附近的 `GetAsync`
- Modify: `AliPayController.cs` 中 484、556 行附近的 `GetListAsync`
- Modify: `MemberController.cs` 中 3410 行附近的 `GetAsync`
- Modify: `MemberCardConfigSerivce.cs` 的 `GetMemberCardConfigSNS`

不修改 `YunShanFuHelper.cs`。不修改 `GetList`。

- [ ] **Step 1: 单条查询改为统一方法**

每一处原来按 `MallID + MemberCardConfigID + SNSType.AliPay` 的 `GetAsync`，改成：

```csharp
await memberCardConfigSNSRepo.GetAliPayTemplate(mallID, memberCardConfigID, SNSType.AliPay);
```

变量名保持原调用处的商场 ID 和卡样 ID。`AlipayHelper.MemberCardConfigDto` 内部给 3.0 组包用的查询也改成这个方法，这样 3.1 项目级记录存在时，旧组包方法返回项目级记录，不再返回仍保留的 3.0 卡样记录。不改该方法的 BizContent 字段。旧卡样记录不软删。

- [ ] **Step 2: 开卡页列表查询**

`AliPayController.AliPayOpenCardConfig` 里按卡样 ID 列表查支付宝记录的 `GetListAsync`，改为对每个卡样 ID 调用 `GetAliPayTemplate`。新版商场每个卡样都会得到同一条项目级记录，页面层用 `AliPayCardRules.IsNewUi` 决定只显示一个只读 ID，不在这里去重以外的地方改过滤。

- [ ] **Step 3: 修复 D-4**

`AliPayOpenCardConfigDoEdit` 里这行：

```csharp
var mccsnsList = await memberCardConfigSNSRepo.GetListAsync(t => mcIDList.Contains(t.MemberCardConfigID) && t.MallID == model.MallID);
```

改为按每个卡样 ID 调用 `GetAliPayTemplate(model.MallID, cardId, SNSType.AliPay)`，只保留非 null。这里因此带上 `SNSType.AliPay`。

- [ ] **Step 4: 对外接口**

`GetMemberCardConfigSNS` 在 `request.SNSType == SNSType.AliPay` 时改为 `GetAliPayTemplateList(request.MallID, request.MemberCardConfigID, request.SNSType)`。其他 `SNSType` 仍调用 `GetList`。响应字段赋值保持现有代码。支付宝且存在项目级记录时，`MemberCardConfigID` 为 0，`IsDefault` 按现有 `mcc.ID == t.MemberCardConfigID` 计算，结果为 false。

- [ ] **Step 5: 搜索确认云闪付未被改到**

Run: `rg -n "GetAliPayTemplate" source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/YunShanFuHelper.cs`

Expected: 无匹配

- [ ] **Step 6: Commit**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayHelper.cs source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayObserver.cs source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/AliPayController.cs source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MemberController.cs source/Mc.ClientUser.Service/Mc.ClientUser.Service/MemberCardConfigSerivce.cs
git commit -m "feat(支付宝3.1): 支付宝模板读取改为统一方法"
```

---

### Task 8: 新版卡详情保存与模板调用

**Files:**

- Create: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPayCardConfigChangeLogRepo.cs`
- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayObserver.cs`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/AliPayController.cs`

**Interfaces:**

- Consumes: Task 1～6 的规则、校验、检查、组包、统一读取

- [ ] **Step 1: 变更日志仓储**

`AliPayCardConfigChangeLogRepo` 继承现有 Mongo 仓储基类，只提供 `InsertAsync`。写日志放在 try/catch 中，失败调用现有日志工具，不向外抛。

- [ ] **Step 2: 保存前拦截**

`AliPayCRMConfigDoEdit`、`AliPayOpenCardConfigDoEdit` 在改字段之前读取数据库中的 `UpgradeStatus`。`AliPayCardRules.IsSaveBlocked` 为 true 时返回 `{ success = false, err = "升级处理中，暂不能保存" }`。

新插入 `AliPayCRMConfig` 时，在现有赋值之后写 `CardVersion = 31`、`UpgradeStatus = 0`。更新时不要从请求体覆盖 `CardVersion` 和 `UpgradeStatus`。

- [ ] **Step 3: 卡详情只在新版形态调用 3.1 模板**

`AliPayCardRules.IsNewUi` 为 false 时，保持现在的保存和 `MemberCardConfigNotify` 推送。为 true 时：

1. 下载 `UnifiedBackgroundImage` 字节，调用 `AliPayImageChecker.Validate`。失败则返回错误，不更新配置。
2. 使用 `ConcurrentDictionary<long, SemaphoreSlim>` 按 `MallID` 等待，同一进程内串行。
3. `GetAliPayTemplate(mallID, 0, SNSType.AliPay)` 判断项目级记录是否已存在。
4. 商场 Logo、统一背景图、每个有效等级的 `Photo` 分别调用现有 `ImageUpload`。任一失败则返回该错误，不写模板关系。
5. `spi_app_id` 从 `GetAppAuthListAsync` 的结果取：优先 `AppType == MemberCard`，其次 `MallGroupMemberCard`，且 `Status == Normal`、`Actived == true`。商家 AppId 使用该授权模型上的应用 ID 字符串属性；现有代码已经读取同类型的 `AliMallID`。取不到 AppId 时返回「未找到支付宝会员卡应用」，不调用创建。
6. `brand_name` 与非自定义 `card_show_name` 用商场名称。自定义标题用 `DiyCardTitle`。等级四项用卡样 `Title` 和该等级上传后的图片 ID。
7. 调用 `AliPayTemplateBizContentBuilder.Build`，再调用现有 `CardTemplateCreate` 或 `CardTemplateModify`。
8. 支付宝失败：返回支付宝错误，不插入、不更新 `MemberCardConfigSNS`，也不改旧卡样记录。
9. 创建成功：插入 `MemberCardConfigID = 0`、`CardVersion = 31`、`IsDeleted = false`、`SNSType = AliPay`、`RefID = 返回的 template_id`。插入若因唯一键失败，再读项目级记录并改走修改。不软删该商场 `CardVersion` 为 30 或缺失的记录。
10. 修改成功：不改 `RefID`，不新增记录。
11. 保存成功且 `CanAutoRecheck` 时跑 `AliPayCardConfigChecker`。背景图可访问性用 3 秒超时的 HTTP GET，非 200 视为不可访问。通过则 `UpgradeStatus = 12`，否则 `= 11`。检查异常不改变已保存配置和本次成功结果。

进程内锁挡不住多实例并发，跨进程以部分唯一索引为准。

- [ ] **Step 4: 高级配置独立保存**

新增 `AliPayAdvancedConfigDoEdit`。旧版形态返回「高级配置仅适用于 3.1」。新版只更新两个开关。字段无变化不写日志。有变化则 `ConfigType = 3`。

- [ ] **Step 5: 开卡与卡详情写 diff 日志**

开卡成功或失败写 `ConfigType = 1`，卡详情写 `ConfigType = 2`。比较的字段只包含该页允许更新的字段。失败日志的 `Result = 2`，`FailReason` 用返回给页面的错误。

- [ ] **Step 6: 编译 MP 与 ThirdPartAgentOnline**

Run: `dotnet build source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Mc.ClientUser.MP.WebSite.csproj`

Expected: 成功

- [ ] **Step 7: Commit**

```bash
git add source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/AliPayCardConfigChangeLogRepo.cs source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayObserver.cs source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/AliPayController.cs
git commit -m "feat(支付宝3.1): 卡详情保存时创建或修改合并模板"
```

---

### Task 9: 项目层页面

**Files:**

- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/AliPay/AliPayOpenCardConfig.cshtml`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/AliPay/AliPayMemberCardConfig.cshtml`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/alipay/alipayopencardconfig.js`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/alipay/alipaymembercardconfig.js`

- [ ] **Step 1: 服务端把 IsNewUi、IsSaveBlocked、提示文案放进 ViewBag**

提示文案：

- 10：`已加入升级名单，点击【检查配置】开始`
- 11：`配置未完成，请按提示补齐后检查`
- 12：`配置已就绪，可开始升级`
- 20：`升级处理中`
- 21：`升级已暂停`
- 22：`升级失败，请联系研发处理`

- [ ] **Step 2: 开卡页按形态分支**

`IsNewUi == false` 时保留现有按等级模板 ID 编辑区。为 true 时该区只渲染一个 `readonly` 输入框，值为项目级 `RefID`；为空时显示「尚未创建，请前往卡详情配置页保存以创建模板」。提示「本页仅展示模板 ID，不维护卡模板详情。首次保存卡详情配置创建支付宝模板后自动回填。」保存成功提示改为「本页仅维护开卡参数并展示模板 ID，不创建或修改支付宝卡模板。」`IsSaveBlocked` 时保存按钮禁用。

状态 11 时在页面顶部列出 `AliPayCardConfigChecker` 的未通过项，每项链到卡详情页对应字段锚点。

- [ ] **Step 3: 卡详情页**

新版形态增加统一背景图：`accept="image/png,image/jpeg"`，选择后走现有 MP 图片上传，得到 URL 写入隐藏字段 `UnifiedBackgroundImage`。移除按钮清空该字段。卡 title 改为二选一：商场名称只读，自定义时 `DiyCardTitle` 必填且最长 10。左侧预览用当前标题、卡号展示方式和背景图 URL 更新，不额外请求保存。

旧版形态不渲染统一背景图和高级配置按钮。两个页面在新版形态都放「高级配置」按钮，弹框只提交两个开关到 `AliPayAdvancedConfigDoEdit`。

- [ ] **Step 4: Commit**

```bash
git add source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/AliPay/AliPayOpenCardConfig.cshtml source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/AliPay/AliPayMemberCardConfig.cshtml source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/alipay/alipayopencardconfig.js source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/alipay/alipaymembercardconfig.js
git commit -m "feat(支付宝3.1): 按版本切换开卡和卡详情配置页"
```

---

### Task 10: 上线索引脚本

**Files:**

- Create: `docs/alipay/3.1/membercardconfigsns-indexes.md`

- [ ] **Step 1: 写脚本说明**

记录两条命令。`SNSType` 使用 `Mall.Enum.SNSType.AliPay` 在 Mongo 中的实际存储值，实施时先对集合做一次只读采样确认，再写入 `partialFilterExpression`。

部分唯一索引：

```javascript
db.MemberCardConfigSNS.createIndex(
  { MallID: 1, SNSType: 1, CardVersion: 1, MemberCardConfigID: 1 },
  {
    unique: true,
    partialFilterExpression: {
      SNSType: "<AliPay 实际存储值>",
      CardVersion: 31,
      MemberCardConfigID: 0,
      IsDeleted: false
    }
  }
)
```

查询索引：

```javascript
db.MemberCardConfigSNS.createIndex(
  { MallID: 1, SNSType: 1, CardVersion: 1, MemberCardConfigID: 1, IsDeleted: 1 }
)
```

脚本同时写明上线前只读检查：存量 `SNSType = AliPay` 的记录不得已有 `CardVersion = 31` 或 `IsDeleted = true`。应用代码不执行这两条命令。

- [ ] **Step 2: Commit**

```bash
git add docs/alipay/3.1/membercardconfigsns-indexes.md
git commit -m "docs(支付宝3.1): 补充模板关系索引上线脚本"
```

---

### Task 11: 修正——保留旧模板，检查只认 3.1

**Files:**

- Modify: `source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AliPayProjectTemplateSaver.cs`
- Modify: `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/MemberCardConfigSNSRepo.cs`
- Modify: `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/AliPayController.cs`
- Modify: `docs/superpowers/specs/2026-10-09-alipay-card-31-config-design.md`

- [x] **Step 1: 去掉旧卡样软删**

`AliPayProjectTemplateSaver` 创建项目级记录成功后，不再调用把 `CardVersion != 31` 的记录更新为 `IsDeleted = true` 的逻辑。旧记录保持原样。

- [x] **Step 2: 唯一模板计数限定卡版本**

新增 `CountAliPayProjectTemplates(mallID)`，条件为 `MallID`、`SNSType = AliPay`、`CardVersion = 31`、`MemberCardConfigID = 0`、`IsDeleted = false`。自动回检的 C-4 / C-5 使用这个计数。`CardVersion` 为 30 或字段缺失的卡样记录不计入。计数为 1 时再取该条的 `RefID`；大于 1 时走 C-5。

- [x] **Step 3: Commit**

```bash
git add source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AliPayProjectTemplateSaver.cs source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/MemberCardConfigSNSRepo.cs source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/AliPayController.cs docs/superpowers/specs/2026-10-09-alipay-card-31-config-design.md docs/superpowers/plans/2026-10-09-alipay-card-31-config.md
git commit -m "fix(支付宝3.1): 保留旧模板并按卡版本检查唯一记录"
```

---

## 计划自检

- 规格中的【B】运营层、任务表、升级日志表没有任务。
- `YunShanFuHelper` 与 `GetList` 被写进不修改清单。
- 高级配置只在新版形态出现，与规格一致。
- 统一读取入参是商场 ID、卡样 ID、平台类型，与规格一致。
- 取消状态保持 90。
- Task 11 覆盖 Task 8 里「创建后软删旧卡样记录」的步骤。旧记录保留，C-4 / C-5 只数 `CardVersion = 31` 的项目级记录。
- 纯函数任务都有测试和预期命令。Task 8 的支付宝调用依赖 OPService，不能在单元测试里真实创建模板，失败分支由保存顺序和唯一键补偿覆盖。
