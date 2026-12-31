Mc.Mall.Client nuget主要包含Mc.Mall.Client.dll、Mc.Mall.Enum.dll、Mc.Mall.Service.ContractModel.dll及相关xml文件。


1、
服务端地址：
http://mall.service-t.mallcoo.cn
http://mall.service-p.mallcoo.cn
http://mall.service.mallcoo.cn

#nuget中安装以下包
Raven.Rpc.HttpProtocol
Raven.Rpc.IContractModel

2、global 中初始化

            string MallServiceUrl = "http://localhost:57552";//
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(MallServiceUrl));


3、示例

var req = new Mc.Mall.Service.ContractModel.GetMallInfoRequest(){
    MallID = 10005
};
var res = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(req);
if (res.Code == 1)
{
    //成功处理
}
