using Mallcoo.ClientUser.WebApi.Models.EnterpriseWX;
using Mallcoo.ClientUser.WebApi.TDIdentify.Model;
using Mallcoo.ClientUser.WebApi.UserRiskControl.Model;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.Util;
using PhoneNumbers;
using Raven.Rpc.HttpProtocol;

namespace Mallcoo.ClientUser.WebApi.TDIdentify;

/// <summary>
/// 用户中心黑名单接口
/// </summary>
public class TDIdentifyClient
{
    #region init

    /// <summary>
    /// 拦截接口
    /// </summary>
    private static readonly string identityUrl = "/fraud/identity/v3";

    private static string partner_code = System.Configuration.ConfigurationManager.AppSettings["TDAPI_PartnerCode"];

    private static string partner_key = System.Configuration.ConfigurationManager.AppSettings["TDAPI_PartnerKey"];

    private static TDIdentifyClient _instance = null;
    private RpcHttpClient _client;

    /// <summary>
    /// 获取实例
    /// </summary>
    public static TDIdentifyClient GetInstance
    {
        get
        {
            if (_instance == null)
            {
                throw new Exception("请先执行TDIdentifyClient.Init初始化方法");
            }
            return _instance;
        }
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="client"></param>
    private TDIdentifyClient(RpcHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="client"></param>
    public static void Init(RpcHttpClient client)
    {
        _instance = new TDIdentifyClient(client);
    }


    #endregion

    #region {  }

    /// <summary>
    /// 铜盾校验
    /// </summary>
    /// <param name="ip"></param>
    /// <param name="blackBox"></param>
    /// <param name="mobile"></param>
    /// <param name="registerTime"></param>
    /// <param name="loginTime"></param>
    /// <param name="decisionEvent"></param>
    /// <returns></returns>
    public FraudIdentityResponse TDIdentify(string ip,string blackBox,string accountId, DateTime? registerTime,string decisionEvent,string nickName,DateTime? birthDay)
    {
        var urlPath = identityUrl + "?partner_code=" + partner_code + "&partner_key=" + partner_key;

        Terminal terminal = new Terminal()
        {
            ip = ip,
            black_box = blackBox
        };

        EventDetail event_detail = new EventDetail()
        {
            account = new Account()
            {
                account_id= accountId,
                register_time= getTimeISO8601(registerTime),
                login_time= getTimeISO8601(DateTime.Now)
            }
        };

        var phone = GetPhone(accountId);
        if (phone != null)
        {
            event_detail.account.phone = phone;
        }

        Ext ext = new Ext()
        {
            ext_account_nickname = nickName,
            ext_account_birthday = birthDay.HasValue ? birthDay.Value.ToLocalTime().ToString("yyyy-MM-dd") : ""
        };

        return  _client.Post<FraudIdentityRequest, FraudIdentityResponse>(urlPath, new FraudIdentityRequest()
        {
            channel = "maoku_applet",
            session_id = accountId,
            decision_event = decisionEvent,
            event_time = getTimeISO8601(DateTime.Now),
            account_id = accountId,
            terminal = terminal,
            event_detail= event_detail,
            ext= ext
        }); ;
    }

    private Phone GetPhone(string mobile)
    {
        try
        {
            MobileDetailModel phoneNumber = MobileUtility.GetMobileDetail(mobile);
            if (phoneNumber == null) return null;

            Phone phone = new Phone();
            int country_code = 86;
            int.TryParse(phoneNumber.Prefix, out country_code);
            phone.country_code = country_code;
            phone.phone_number = phoneNumber.Mobile;

            return phone;
        }
        catch (Exception ex)
        {

            return null;
        }
       
    }

    private string getTimeISO8601(DateTime? dateTime)
    {
        if (dateTime == null)
        {
            dateTime = DateTime.Now;
        }

        DateTimeOffset dateTimeOffset = new DateTimeOffset(dateTime.Value, TimeZoneInfo.Local.GetUtcOffset(dateTime.Value));
        string iso8601String = dateTimeOffset.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz");

        return iso8601String;
    }
    #endregion
}