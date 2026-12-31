using System.Text.Json;
using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayTemplateBizContentBuilderTests
{
    [Fact]
    public void Build_create_leaves_request_id_to_op_and_omits_template_id()
    {
        var json = AliPayTemplateBizContentBuilder.Build(Sample(true));
        json.ShouldContain("\"spi_app_id\"");
        json.ShouldContain("\"brand_name\"");
        json.ShouldNotContain("\"request_id\"");
        json.ShouldContain("\"card_level_conf\"");
        json.ShouldContain("\"background_id\"");
        json.ShouldContain("\"logo_id\"");
        json.ShouldContain("\"bg_color\"");
        json.ShouldNotContain("\"color\"");
        json.ShouldNotContain("\"template_id\"");
        json.ShouldContain("\"card_type\"");
    }

    [Fact]
    public void Build_modify_leaves_request_id_to_op_and_contains_template_id_without_card_type()
    {
        var json = AliPayTemplateBizContentBuilder.Build(Sample(false));
        json.ShouldContain("\"template_id\":\"T1\"");
        json.ShouldNotContain("\"card_type\"");
        using var doc = JsonDocument.Parse(json);
        doc.RootElement.TryGetProperty("request_id", out _).ShouldBeFalse();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Extended_template_create_and_modify_include_required_balance_field_rule(bool isCreate)
    {
        using var doc = JsonDocument.Parse(AliPayTemplateBizContentBuilder.Build(Sample(isCreate)));
        var rules = doc.RootElement.GetProperty("field_rule_list");
        rules.GetArrayLength().ShouldBe(1);
        rules[0].GetProperty("field_name").GetString().ShouldBe("Balance");
        rules[0].GetProperty("rule_name").GetString().ShouldBe("ASSIGN_FROM_REQUEST");
        rules[0].GetProperty("rule_value").GetString().ShouldBe("Balance");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Template_create_and_modify_omit_open_card_configuration(bool isCreate)
    {
        using var doc = JsonDocument.Parse(AliPayTemplateBizContentBuilder.Build(Sample(isCreate)));
        var root = doc.RootElement;
        root.GetProperty("spi_app_id").GetString().ShouldBe("app");
        root.TryGetProperty("open_card_conf", out _).ShouldBeFalse();
        root.TryGetProperty("shop_ids", out _).ShouldBeFalse();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Template_serialization_preserves_literal_chinese_like_legacy(bool isCreate)
    {
        var input = Sample(isCreate);
        input.BrandName = "哈尔滨王府井购物中心";
        input.CardShowName = "王府井会员卡";
        input.Levels[0].LevelDesc = "会员\"权益\"\\说明\n详情";

        var json = AliPayTemplateBizContentBuilder.Build(input);

        json.ShouldContain(input.BrandName);
        json.ShouldContain(input.CardShowName);
        json.ShouldContain(input.Levels[0].Level);
        using var doc = JsonDocument.Parse(json);
        doc.RootElement.GetProperty("card_level_conf")[0].GetProperty("level_desc").GetString()
            .ShouldBe(input.Levels[0].LevelDesc);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Template_serialization_preserves_literal_url_like_legacy(bool isCreate)
    {
        const string url = "alipays://platformapi/startApp?appId=2021002120625430&query=mallId%3d10000845";
        var input = Sample(isCreate);
        input.ColumnInfoList = new List<object>
        {
            new { code = "补录积分", title = "补录积分", operate_type = "openWeb", more_info = new { title = "补录积分", url } }
        };

        var json = AliPayTemplateBizContentBuilder.Build(input);

        json.ShouldContain(url);
        using var doc = JsonDocument.Parse(json);
        var column = doc.RootElement.GetProperty("column_info_list")[0];
        column.GetProperty("title").GetString().ShouldBe("补录积分");
        column.GetProperty("more_info").GetProperty("url").GetString().ShouldBe(url);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Op_forwarded_template_has_one_request_id(bool isCreate)
    {
        var json = AliPayTemplateBizContentBuilder.Build(Sample(isCreate));
        const string opRequestId = "10,276_10,000,033";
        var forwarded = "{\"request_id\":\"" + opRequestId + "\"," + json.Substring(1);

        using var request = JsonDocument.Parse(forwarded);
        request.RootElement.EnumerateObject().Count(t => t.Name == "request_id").ShouldBe(1);
        var requestId = request.RootElement.GetProperty("request_id").GetString();
        requestId.ShouldBe(opRequestId);
        requestId.Length.ShouldBeLessThanOrEqualTo(32);
        request.RootElement.GetProperty("card_level_conf")[0].GetProperty("level_icon").GetString().ShouldBe("icon");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Brand_name_is_part_of_template_style(bool isCreate)
    {
        var input = Sample(isCreate);
        input.BrandName = "哈尔滨王府井购物中心";
        input.CardShowName = "王府井会员卡";

        using var doc = JsonDocument.Parse(AliPayTemplateBizContentBuilder.Build(input));
        doc.RootElement.TryGetProperty("brand_name", out _).ShouldBeFalse();
        var style = doc.RootElement.GetProperty("template_style_info");
        style.GetProperty("brand_name").GetString().ShouldBe(input.BrandName);
        style.GetProperty("card_show_name").GetString().ShouldBe(input.CardShowName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Levels_without_icons_reuse_uploaded_logo(bool isCreate)
    {
        var input = Sample(isCreate);
        input.Levels = new List<AliPayTemplateLevelInput>
        {
            new() { Level = "金卡", LevelShowName = "金卡", LevelDesc = "金卡" },
            new() { Level = "银卡", LevelShowName = "银卡", LevelDesc = "银卡", LevelIcon = " " }
        };

        using var doc = JsonDocument.Parse(AliPayTemplateBizContentBuilder.Build(input));
        var levels = doc.RootElement.GetProperty("card_level_conf");
        levels.GetArrayLength().ShouldBe(2);
        levels[0].GetProperty("level").GetString().ShouldBe("金卡");
        levels[1].GetProperty("level").GetString().ShouldBe("银卡");
        foreach (var level in levels.EnumerateArray())
            level.GetProperty("level_icon").GetString().ShouldBe(input.LogoId);
        doc.RootElement.GetProperty("template_style_info").GetProperty("background_id").GetString().ShouldBe(input.BackgroundId);
    }

    [Fact]
    public void Build_rejects_long_card_show_name()
    {
        var input = Sample(true);
        input.CardShowName = "一二三四五六七八九十甲";
        Should.Throw<ArgumentException>(() => AliPayTemplateBizContentBuilder.Build(input));
    }

    [Fact]
    public void Build_rejects_empty_levels()
    {
        var input = Sample(true);
        input.Levels = new List<AliPayTemplateLevelInput>();
        Should.Throw<ArgumentException>(() => AliPayTemplateBizContentBuilder.Build(input));
    }

    private static AliPayTemplateBuildInput Sample(bool isCreate)
    {
        return new AliPayTemplateBuildInput
        {
            IsCreate = isCreate,
            TemplateId = "T1",
            SpiAppId = "app",
            BrandName = "商场",
            CardShowName = "商场",
            BackgroundId = "bg",
            LogoId = "logo",
            WriteOffType = "qrcode",
            Levels = new List<AliPayTemplateLevelInput>
            {
                new AliPayTemplateLevelInput
                {
                    Level = "金卡",
                    LevelShowName = "金卡",
                    LevelIcon = "icon",
                    LevelDesc = "金卡"
                }
            }
        };
    }
}
