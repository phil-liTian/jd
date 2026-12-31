using System.Threading.Tasks;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IMallService))]
    public class MallService:IMallService
    {
        //readonly IPpMallRepository _ppMallRepository;
        readonly ISpMallRepository _spMallRepository;
        public MallService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            //_ppMallRepository = ObjectFactory.GetInstance<IPpMallRepository>();
            _spMallRepository = ObjectFactory.GetInstance<ISpMallRepository>(_services);
        }

        public async Task<string> GetMallNameById(long mallId)
        {
            return await _spMallRepository.GetSpMallName(mallId);
               
        }

        public async Task<string> GetMallTelById(long mallId)
        {
            return await _spMallRepository.GetSpMallTel(mallId);
        }

        public async Task<bool> GetConsumeBonus()
        {



            //Mall.Client.APIClient.GetInstance.GetShopListAsync

            return true;

            ////退货退积分
            //var refundRequest = 
            //{
            //    ReturnSerialNo = task.ReturnSerialNo,
            //    UID = task.UserID,
            //    Channel = ClientUser.Enum.ReturnChannelType.AliPay,
            //    ReturnAmount = task.RefundAmount,
            //    ReturnDateTime = task.RefundTime,
            //    SerialNumberStrong = new ClientUser.Service.ContractModel.SerialNumberStrong
            //    {
            //        MallID = task.MallID,
            //        ShopCode = task.ShopCode,
            //        ShopID = task.ShopId,
            //        TradeNo = task.TradeNo
            //    }
            //};
            //var refundResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeForOpenAsync(refundRequest);
        }
    }
}
