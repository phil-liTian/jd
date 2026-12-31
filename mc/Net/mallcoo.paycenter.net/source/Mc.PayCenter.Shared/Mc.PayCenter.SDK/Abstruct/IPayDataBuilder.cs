namespace Mc.PayCenter.SDK.Abstruct
{
    public interface IPayDataBuilder 
    {
        TRequest CreateRequest<TRequest>(object order, object account) where TRequest:class ,IPayRequest,new();
        string MakeSign<TRequest>(TRequest request) where TRequest : IPayRequest;
        string ToPostData<TRequest>(TRequest request);
        bool ValidateSign(string notify,string publicKey);
        TRequest FromString<TRequest>(string notify);
    }
}
