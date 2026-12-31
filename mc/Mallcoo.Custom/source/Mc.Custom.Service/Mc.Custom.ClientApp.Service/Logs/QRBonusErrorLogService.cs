using Mc.Custom.ClientApp.Repository.Logs;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Logs
{
    public class QRBonusErrorLogService
    {
        static QRBonusErrorLogRepo logRepo => RepositoryContainer.Resolve<QRBonusErrorLogRepo>();

        public static async Task Log(Service.ContractModel.XTD.XTDQRCodePointResponse response)
        {
            await logRepo.InsertAsync(new Entity.Logs.QRBonusErrorLog()
            {
                MallID = response.MallID,
                Code = response.Code,
                Message = response.Message,
                QRContent = response.QRContent,
                Money = response.Data == null ? null : response.Data.Money,
                ShopCode = response.ShopCode,
                ConsumeTime = response.ConsumeTime,
                CreateTime = DateTime.Now,
            });
        }
    }
}
