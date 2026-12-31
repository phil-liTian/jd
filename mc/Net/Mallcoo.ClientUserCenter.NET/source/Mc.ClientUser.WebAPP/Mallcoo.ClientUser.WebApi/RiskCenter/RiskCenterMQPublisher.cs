using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.ClientUser.MQ;
using Newtonsoft.Json;

namespace Mallcoo.ClientUser.WebApi.RiskCenter;

public static class RiskCenterMQPublisher
{
    private static readonly string Exchange = "mbp.riskcenter.topic";
    private static readonly string RoutingKey = "mbp.riskcenter.RISK_DISPOSAL_RESULT";

    public static void Publish(RiskDispositionMQPayload payload)
    {
        try
        {
            var res= MQClientRiskCenter.Instance.mqClient.Publish<string>(
                JsonConvert.SerializeObject(payload, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }),
                RoutingKey,
                Exchange
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine("MQ消息发送异常. businessId=" + payload.businessId + ", category=" + payload.dispositionCategory + ", " + ex.Message);
        }
    }
}
