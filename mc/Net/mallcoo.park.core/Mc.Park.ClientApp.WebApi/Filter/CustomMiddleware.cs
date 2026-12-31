using System.Formats.Asn1;

namespace Mc.Park.ClientApp.WebApi.Filter
{
    public class CustomMiddleware:IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            if (context.Request.ContentType == "application/json")
            {
                if(!string.IsNullOrWhiteSpace(context.Request.Path.Value))
                {
                    // 处理小程序非登录用户非法传值，等小程序升级后去除
                    // 仅对 ParkFee 和 Park 以及  非会员开票的接口
                    if (context.Request.Path.Value.IndexOf("/ParkFee/") > -1 || context.Request.Path.Value.IndexOf("/Park/") > -1 || context.Request.Path.Value.IndexOf("/Invoice/ApplyIC") > -1 || context.Request.Path.Value.IndexOf("/Invoice/List") > -1)
                    {
                        string jsonBody = string.Empty;
                        using (var reader = new StreamReader(context.Request.Body))
                        {
                            jsonBody = await reader.ReadToEndAsync();
                        }
                        if (!string.IsNullOrWhiteSpace(jsonBody) && jsonBody.IndexOf("\"UID\":{}") > -1)
                        {
                            dynamic requeBdodyObject = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(jsonBody);
                            var value = requeBdodyObject.UID;
                            long.TryParse(value.ToString(), out long tempUid);
                            if (tempUid == 0)
                            {
                                var bodyFix = jsonBody.Replace("\"UID\":{}", "\"UID\":0");
                                context.Request.Body = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(bodyFix));
                            }
                        }
                        else
                        {
                            context.Request.Body = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(jsonBody));
                        }
                    }
                }
            }
          
            await next(context);
        }
    }
}
