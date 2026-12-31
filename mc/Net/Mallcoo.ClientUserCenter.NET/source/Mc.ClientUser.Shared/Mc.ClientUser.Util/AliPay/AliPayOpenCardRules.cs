using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace Mc.ClientUser.Util.AliPay;

public enum AliPayFormGender
{
    Unknown = 0,
    Male = 1,
    Female = 2
}

public enum AliPayReplayFreeze
{
    None = 0,
    User = 1,
    MallCard = 2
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

    private static readonly Regex FakeCardNoPattern = new Regex("^ALI\\d{21,}$", RegexOptions.Compiled);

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
        JArray rows;
        try
        {
            rows = JToken.Parse(userInfo) as JArray;
        }
        catch (Newtonsoft.Json.JsonException)
        {
            return form;
        }
        if (rows == null)
        {
            return form;
        }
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

    public static AliPayReplayFreeze ClassifyReplayFreeze(bool userFrozen, bool cardFrozen)
    {
        if (userFrozen)
        {
            return AliPayReplayFreeze.User;
        }
        if (cardFrozen)
        {
            return AliPayReplayFreeze.MallCard;
        }
        return AliPayReplayFreeze.None;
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
            occur_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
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
