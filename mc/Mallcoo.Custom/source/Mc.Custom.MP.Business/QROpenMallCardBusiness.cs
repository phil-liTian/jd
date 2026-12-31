using Mc.Custom.Entity.QROpenMallCard;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.QROpenMallCard;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class QROpenMallCardBusiness
    {
        private static QROpenMallCardRepository qrOpenMallCardRepository => RepositoryContainer.Resolve<QROpenMallCardRepository>();

        private static QROpenMallCardSendGiftConfigRepository qrOpenMallCardSendGiftConfigRepository => RepositoryContainer.Resolve<QROpenMallCardSendGiftConfigRepository>();

        private static QROpenMallCardSendGiftRecordRepository qrOpenMallCardSendGiftRecordRepository => RepositoryContainer.Resolve<QROpenMallCardSendGiftRecordRepository>();

        public static async Task Add(QROpenMallCardInfo model)
        {
            model.UseTime = null;
            await qrOpenMallCardRepository.InsertAsync(model);
        }

        public static async Task<List<QROpenMallCardInfo>> Adds(IEnumerable<QROpenMallCardInfo> models)
        {
            var addList = new List<QROpenMallCardInfo>();
            var errList = new List<QROpenMallCardInfo>();
            foreach (var model in models)
            {
                if (await qrOpenMallCardRepository.ExistsAsync(o => o.MallID == model.MallID && o.CardNo == model.CardNo))
                {
                    errList.Add(model);
                    continue;
                }
                model.UseTime = null;
                addList.Add(model);
            }
            if (addList.Count > 0)
            {
                await qrOpenMallCardRepository.InsertBatchAsync(addList);
            }
            return errList;
        }

        public static async Task<Tuple<List<QROpenMallCardInfo>, long>> GetList(long mallID, int pageSize, int pageIndex, bool? isUse, string cardNo = "", string mobile = "")
        {
            return await qrOpenMallCardRepository.GetList(mallID, pageSize, pageIndex, isUse, cardNo, mobile);
        }

        public static async Task<List<QROpenMallCardInfo>> GetAll(long mallID)
        {
            return await qrOpenMallCardRepository.GetList(mallID);
        }


        public static async Task SaveSendGiftConfigAsync(QROpenMallCardSendGiftConfig entity, bool isSaveQRData = false)
        {
            await qrOpenMallCardSendGiftConfigRepository.Save(entity, isSaveQRData);
        }
        public static async Task<QROpenMallCardSendGiftConfig> GetSendGiftConfigAsync(long mallId, long id)
        {
            return await qrOpenMallCardSendGiftConfigRepository.GetAsync(o => o.MallID == mallId && o.ID == id);
        }
        public static async Task<List<QROpenMallCardSendGiftConfig>> GetSendGiftConfigListAsync(long mallId, bool? isSingelQR, BasicStatus? status)
        {
            return await qrOpenMallCardSendGiftConfigRepository.GetListAsync(mallId, isSingelQR, status);
        }

        public static async Task<Tuple<List<QROpenMallCardSendGiftConfig>, long>> GetSendGiftConfigListAsync(long mallId, bool? isSingelQR, BasicStatus? status, int pageIndex, int pageSize)
        {
            return await qrOpenMallCardSendGiftConfigRepository.GetListAsync(mallId, isSingelQR, status, pageIndex: pageIndex, pageSize
                : pageSize);
        }

        public static async Task<bool> SendGiftConfigChangeStatus(QROpenMallCardSendGiftConfig entity)
        {
            if (entity.ID == 0)
            {
                return false;
            }
            else
            {
                entity.UpdateTime = DateTime.Now;

                await qrOpenMallCardSendGiftConfigRepository.ChangeStatus(entity);
                return true;
            }
        }

        public static async Task SaveSendGiftRecordListAsync(IEnumerable<QROpenMallCardSendGiftRecord> entitys)
        {
            await qrOpenMallCardSendGiftRecordRepository.InsertBatchAsync(entitys);
        }

        public static async Task<List<QROpenMallCardSendGiftRecord>> GetSendGiftRecordListAsync(long mallId, long? configId, bool? isUse)
        {
            return await qrOpenMallCardSendGiftRecordRepository.GetListAsync(mallId, configId, isUse);
        }

        public static async Task<Tuple<List<QROpenMallCardSendGiftRecord>, long>> GetSendGiftRecordListAsync(long mallId, long? configId, bool? isUse, int pageIndex, int pageSize)
        {
            return await qrOpenMallCardSendGiftRecordRepository.GetListAsync(mallId, configId, isUse, pageIndex: pageIndex, pageSize
                : pageSize);
        }
    }
}
