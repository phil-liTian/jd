using Mc.Redeem.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Redeem.Entity;
using MongoDB.Driver;

namespace Mc.Redeem.MP.Business
{
    public class VoucherCodeBusiness
    {
        private static VoucherCodeRepo VoucherCodeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<VoucherCodeRepo>();
            }
        }

        /// <summary>
        /// 添加兑换码
        /// </summary>
        /// <param name="voucherCode"></param>
        /// <returns></returns>
        public static async Task Add(VoucherCode voucherCode)
        {
            await VoucherCodeRepo.InsertAsync(voucherCode);
        }

       
        public static async Task<VoucherCode> GetLastOne(long mallID)
        {
            return await VoucherCodeRepo.GetLastOne(mallID);
        }

        /// <summary>
        /// 获取兑换码列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="rCID"></param>
        /// <returns></returns>
        public static async Task<List<VoucherCode>> GetVoucherCodeList(long mallID,long rCID,int? pageIndex = null,int? pageSize=null)
        {
            return await VoucherCodeRepo.GetVoucherCodeList(mallID,rCID, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取兑换码数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="rCID"></param>
        /// <returns></returns>
        public static async Task<long> VoucherCodeListCount(long mallID, long rCID)
        {
            return await VoucherCodeRepo.VoucherCodeListCount(mallID, rCID);
        }

        /// <summary>
        /// 生成兑换码
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task GenerateCode(long ID)
        {
            var model = await RedeemCodeBusiness.GetRedeemCodeDetail(ID);
            if(model != null && model.ExportCodeStatus==Enum.ExportCodeStatus.NotGenerat)
            {
                var voucherCodeListCount = await VoucherCodeListCount(model.MallID, model.ID);
                if (voucherCodeListCount == 0)
                {
                    var voucherCodeList = new List<VoucherCode>();
                    for (var i = 0; i < model.Count; i++)
                    {
                        // 生成码
                        VoucherCode voucherCode = new VoucherCode();
                        voucherCode.Count = model.Count;
                        voucherCode.CodeStatus = Mc.Redeem.Enum.CodeStatus.Normal;
                        voucherCode.MallID = model.MallID;
                        voucherCode.RCID = model.ID;
                        voucherCode.RedeemType = model.RedeemType;
                        voucherCode.Creator = model.Creator;
                        voucherCode.CreatorID = model.CreatorID;
                        voucherCode.CreateTime = DateTime.Now;
                        voucherCodeList.Add(voucherCode);
                    }

                    await VoucherCodeRepo.InsertBatchAsync(voucherCodeList);
                    await RedeemCodeBusiness.UpdateRedeemCodeExportStatus(model.ID, Enum.ExportCodeStatus.NotExport);
                }
            }
        }

        /// <summary>
        /// 添加兑换码
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static async Task UpdateVoucherCodeVCode(long ID, string Code)
        {
            await VoucherCodeRepo.UpdateVCodeAsync(ID,Code);
        }
    }
}
