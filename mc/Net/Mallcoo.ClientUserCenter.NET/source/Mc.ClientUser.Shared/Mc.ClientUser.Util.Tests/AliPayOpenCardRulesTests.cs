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
        var longer = AliPayOpenCardRules.BuildFakeCardNo(100000000000, new DateTime(2026, 10, 12, 13, 5, 0));
        longer.ShouldBe("ALI2026101213100000000000");
        AliPayOpenCardRules.IsFakeCardNo(longer).ShouldBeTrue();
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

    [Theory]
    [InlineData("{\"OPEN_FORM_FIELD_MOBILE\":\"13888888888\"}")]
    [InlineData("not-json")]
    [InlineData("\"13888888888\"")]
    public void ParseForm_returns_empty_form_when_user_info_is_not_an_array(string userInfo)
    {
        var form = AliPayOpenCardRules.ParseForm(userInfo);
        form.Mobile.ShouldBeNull();
        form.Name.ShouldBeNull();
    }

    [Fact]
    public void ParseForm_reads_birthday_with_year_like_v30()
    {
        var form = AliPayOpenCardRules.ParseForm("[{\"OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR\":\"1988-01-01\"}]");
        form.Birthday.ShouldBe("1988-01-01");
        AliPayOpenCardRules.BirthdayKey.ShouldBe("OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR");
        AliPayOpenCardRules.ParseForm("[{\"OPEN_FORM_FIELD_BIRTHDAY\":\"01-01\"}]").Birthday.ShouldBeNull();
        var missing = AliPayOpenCardRules.MissingRequired(form, new[] { AliPayOpenCardRules.BirthdayKey });
        missing.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(false, false, AliPayReplayFreeze.None)]
    [InlineData(true, false, AliPayReplayFreeze.User)]
    [InlineData(true, true, AliPayReplayFreeze.User)]
    [InlineData(false, true, AliPayReplayFreeze.MallCard)]
    public void ClassifyReplayFreeze_prefers_user_over_card(bool userFrozen, bool cardFrozen, AliPayReplayFreeze expected)
    {
        AliPayOpenCardRules.ClassifyReplayFreeze(userFrozen, cardFrozen).ShouldBe(expected);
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
    public void BuildRewriteBizContent_includes_current_occur_time_at_top_level()
    {
        var earliest = DateTime.Now.AddMinutes(-1);
        var json = AliPayOpenCardRules.BuildRewriteBizContent("BIZ1", "MC1", "TPL1", "12", "金卡");
        var body = Newtonsoft.Json.Linq.JObject.Parse(json);
        var occurTime = (string)body["occur_time"];

        occurTime.ShouldNotBeNullOrWhiteSpace();
        DateTime.TryParseExact(occurTime, "yyyy-MM-dd HH:mm:ss",
            System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None,
            out var time).ShouldBeTrue();
        (time >= earliest && time <= DateTime.Now).ShouldBeTrue();
        body["card_info"]["occur_time"].ShouldBeNull();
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
