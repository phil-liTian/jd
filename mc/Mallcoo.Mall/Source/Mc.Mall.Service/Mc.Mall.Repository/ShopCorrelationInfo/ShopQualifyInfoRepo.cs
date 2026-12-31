using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository.ShopCorrelationInfo
{
    /// <summary>
    /// 商家企业资质信息 商家:资质=1:1
    /// </summary>
    public class ShopQualifyInfoRepo : MallSPBaseRepository_Mongo<ShopQualifyInfo, long>
    {
        #region 新增企业资质信息
        /// <summary>
        /// 新增企业资质信息
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task<ShopQualifyInfo> Insert_ShopQualifyInfo(ShopQualifyInfo entity)
        {
            try
            {
                await base.InsertAsync(entity: entity);
            }
            catch
            {

            }
            return entity;
        }


        #endregion

        #region 修改企业资质信息
        /// <summary>
        /// 修改企业资质信息
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task<ShopQualifyInfo> Modify_ShopQualifyInfo(ShopQualifyInfo entity)
        {
            var filter = Filter.And(Filter.Eq(nameof(ShopQualifyInfo.MallID), entity.MallID), 
                                    Filter.Eq(nameof(ShopQualifyInfo.ShopID), entity.ShopID),
                                    Filter.Eq(nameof(ShopQualifyInfo.Status), Status.Normal));
            var update = Update.Set(nameof(ShopQualifyInfo.OrganizationType), entity.OrganizationType)
                               .Set(nameof(ShopQualifyInfo.BusinessLicenseNumber), entity.BusinessLicenseNumber)
                               .Set(nameof(ShopQualifyInfo.MerchantName), entity.MerchantName)
                               .Set(nameof(ShopQualifyInfo.LegalPerson), entity.LegalPerson)
                               .Set(nameof(ShopQualifyInfo.CompanyAddress), entity.CompanyAddress)
                               .Set(nameof(ShopQualifyInfo.BusinessTimeType), entity.BusinessTimeType)
                               .Set(nameof(ShopQualifyInfo.BusinessBeginTime), entity.BusinessBeginTime)
                               .Set(nameof(ShopQualifyInfo.BusinessEndTime), entity.BusinessEndTime)
                               .Set(nameof(ShopQualifyInfo.BusinessLicenseCopy), entity.BusinessLicenseCopy)
                               .Set(nameof(ShopQualifyInfo.BusinessLicensePicture), entity.BusinessLicensePicture)
                               .Set(nameof(ShopQualifyInfo.OrganizatioNumber), entity.OrganizatioNumber)
                               .Set(nameof(ShopQualifyInfo.OrganizationTimeType), entity.OrganizationTimeType)
                               .Set(nameof(ShopQualifyInfo.OrganizationBeginTime), entity.OrganizationBeginTime)
                               .Set(nameof(ShopQualifyInfo.OrganizationEndTime), entity.OrganizationEndTime)
                               .Set(nameof(ShopQualifyInfo.OrganizationCopy), entity.OrganizationCopy)
                               .Set(nameof(ShopQualifyInfo.OrganizationPicture), entity.OrganizationPicture)
                               .Set(nameof(ShopQualifyInfo.IDDocType), entity.IDDocType)
                               .Set(nameof(ShopQualifyInfo.IDCardName), entity.IDCardName)
                               .Set(nameof(ShopQualifyInfo.IDCardNumber), entity.IDCardNumber)
                               .Set(nameof(ShopQualifyInfo.IDCardTimeType), entity.IDCardTimeType)
                               .Set(nameof(ShopQualifyInfo.IDCardBeginTime), entity.IDCardBeginTime)
                               .Set(nameof(ShopQualifyInfo.IDCardEndTime), entity.IDCardEndTime)
                               .Set(nameof(ShopQualifyInfo.IDCardCopy), entity.IDCardCopy)
                               .Set(nameof(ShopQualifyInfo.IDCardPicture), entity.IDCardPicture)
                               .Set(nameof(ShopQualifyInfo.IDCardNational), entity.IDCardNational)
                               .Set(nameof(ShopQualifyInfo.IDCardNationalPicture), entity.IDCardNationalPicture)
                               .Set(nameof(ShopQualifyInfo.IDDocName), entity.IDDocName)
                               .Set(nameof(ShopQualifyInfo.IDDocNumber), entity.IDDocNumber)
                               .Set(nameof(ShopQualifyInfo.DocPeriodType), entity.DocPeriodType)
                               .Set(nameof(ShopQualifyInfo.DocPeriodEnd), entity.DocPeriodEnd)
                               .Set(nameof(ShopQualifyInfo.IDDocCopy), entity.IDDocCopy)
                               .Set(nameof(ShopQualifyInfo.IDDocCopyPicture), entity.IDDocCopyPicture)
                               .Set(nameof(ShopQualifyInfo.UpdateID), entity.UpdateID)
                               .Set(nameof(ShopQualifyInfo.Updator), entity.Updator)
                               .Set(nameof(ShopQualifyInfo.UpdateTime), DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 删除企业资质
        /// <summary>
        /// 删除企业资质信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商家ID</param>
        /// <param name="operatorType">操作类型,默认删除【-1:删除；0:冻结；1：正常】</param>
        /// <returns></returns>
        public async Task<bool> Del_ShopQualifyInfo(long mallID,long shopID,int operatorType=-1)
        {
            var filter = Filter.And(Filter.Eq(nameof(ShopQualifyInfo.MallID), mallID), Filter.Eq(nameof(ShopQualifyInfo.ShopID), shopID));
            var update = Update.Set(nameof(ShopQualifyInfo.Status), operatorType);
            var modifyEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return modifyEntity != null;
        }
        #endregion

        #region 查询企业资质信息
        /// <summary>
        /// 根据商场与商家信息查询企业资质信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商家ID</param>
        /// <returns></returns>
        public async Task<ShopQualifyInfo> Get_ShopQualifyInfo(long mallID,long shopID)
        {
            var filter = Filter.And(Filter.Eq(nameof(ShopQualifyInfo.MallID), mallID),
                                    Filter.Eq(nameof(ShopQualifyInfo.ShopID), shopID),
                                    Filter.Eq(nameof(ShopQualifyInfo.Status), Status.Normal));
            return await base.GetAsync(filter: filter);
        }


        #endregion

        #region 判断资质数据是否存在
        /// <summary>
        /// 判断资质数据是否存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<ShopQualifyInfo> IsExists(long mallID,long shopID)
        {
            var filter = Filter.And(Filter.Eq(nameof(ShopQualifyInfo.MallID), mallID),
                                    Filter.Eq(nameof(ShopQualifyInfo.ShopID), shopID),
                                    Filter.Eq(nameof(ShopQualifyInfo.Status), Status.Normal));
            return await base.GetAsync(filter: filter, readPreference: ReadPreference.Nearest);
        }
        #endregion

        #region 判断资质新增Or修改
        /// <summary>
        /// 同步企业资质信息
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ShopQualifyInfo> SynchronizationShopQualifyInfo(ShopQualifyInfo entity)
        {
            //通过商场ID与商家ID查找数据是否存在
            var isExistsEntity = await IsExists(mallID: entity.MallID, shopID: entity.ShopID);
            #region 找到了则修改
            if (isExistsEntity!=null)
            {
                return await Modify_ShopQualifyInfo(entity: entity);
            }
            #endregion
            #region 找不到则新增数据
            else
            {
                return await Insert_ShopQualifyInfo(entity: entity);
            }
            #endregion
        }
        #endregion

    }
}
