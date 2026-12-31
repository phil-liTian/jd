using Mc.Mall.Entity;
using Mc.Mall.Repository.ShopCorrelationInfo;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.ContractModel.Shop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ShopCorrelationInfo
{
    /// <summary>
    /// 商户相关service  --  主要包含商户进件信息管理
    /// </summary>
    public class ShopCorrelationService
    {
        #region 仓储
        /// <summary>
        /// 商家资质信息
        /// </summary>
        private static ShopQualifyInfoRepo shopQualifyInfoRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ShopQualifyInfoRepo>(); }
        }

        /// <summary>
        /// 商家银行信息
        /// </summary>
        private static ShopBankInfoRepo shopBankRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ShopBankInfoRepo>(); }
        }
        #endregion

        #region 同步数据
        /// <summary>
        /// 同步商家资质【企业信息与提现银行信息】数据
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        public async Task<ResponseModel> SynchronizationShopQualify(ShopQualifyRequest param)
        {
            var result = new ResponseModel();
            #region 判断参数

            if (param==null || param.MallID < 1 || param.ShopID<1 || (param.BankInformation==null && param.CompanyInfomation==null))
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }

            #endregion

            #region 数据转换
            var shopQualifyInfoEntity = new ShopQualifyInfo();
            var shopBankInfoEntity = new ShopBankInfo();
            if(param.CompanyInfomation!=null)
            {
                #region 商家信息
                shopQualifyInfoEntity = ModelConvertJson.ConvertModel<CompanyInfoModel, ShopQualifyInfo>(param.CompanyInfomation);
                shopQualifyInfoEntity.MallID = param.MallID;
                shopQualifyInfoEntity.ShopID = param.ShopID;
                shopQualifyInfoEntity.CreateID = param.OperatorID;
                shopQualifyInfoEntity.CreateTime = DateTime.Now;
                shopQualifyInfoEntity.Creator = param.Operator;
                shopQualifyInfoEntity.UpdateID = param.OperatorID;
                shopQualifyInfoEntity.UpdateTime = DateTime.Now;
                shopQualifyInfoEntity.Updator = param.Operator;
                shopQualifyInfoEntity.Status = Enum.Status.Normal;

                #endregion
            }
            if(param.BankInformation!=null)
            {
                #region 银行信息
                shopBankInfoEntity = ModelConvertJson.ConvertModel<ShopBankInfoModel, ShopBankInfo>(param.BankInformation);
                shopBankInfoEntity.MallID = param.MallID;
                shopBankInfoEntity.ShopID = param.ShopID;
                shopBankInfoEntity.CreateID = param.OperatorID;
                shopBankInfoEntity.CreateTime = DateTime.Now;
                shopBankInfoEntity.Creator = param.Operator;
                shopBankInfoEntity.UpdateID = param.OperatorID;
                shopBankInfoEntity.UpdateTime = DateTime.Now;
                shopBankInfoEntity.Updator = param.Operator;
                shopBankInfoEntity.Status = Enum.Status.Normal;
                #endregion
            }

            #endregion

            #region 调用数据
            if (shopQualifyInfoEntity.MallID>0 && shopQualifyInfoEntity.ShopID>0 && shopQualifyInfoEntity.OrganizationType>0)
            {
                await shopQualifyInfoRepo.SynchronizationShopQualifyInfo(entity: shopQualifyInfoEntity);
            }
             if(shopBankInfoEntity.MallID>0 && shopBankInfoEntity.ShopID>0 && shopBankInfoEntity.AccountBank > 0)
            {
                await shopBankRepo.SynchronizationShopQualifyInfo(entity: shopBankInfoEntity);
            }
            #endregion


            return result;
        }

        #endregion

        #region 查询数据
        /// <summary>
        /// 获取商户资质【企业信息与提现银行】信息
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        public async Task<ShopQualifyResponse> GetShopQualifyInfo(GetShopQualifyRequest param)
        {
            var result = new ShopQualifyResponse();
            var returnModel = new ShopQualifyModel();
            #region 判断参数

            if (param==null || param.MallID < 1 || param.ShopID < 1 )
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            #region 判断查询数据
            returnModel.MallID = param.MallID;
            returnModel.ShopID = param.ShopID;

            #region 查询企业信息
            if (param.SearchType==1 || param.SearchType==2)
            {
                var companyEn = await shopQualifyInfoRepo.Get_ShopQualifyInfo(mallID: param.MallID, shopID: param.ShopID); 
                if(companyEn!=null)
                {
                    //把企业信息转换为返回model
                    var shopQulifyInfoReturnModel = ModelConvertJson.ConvertModel<ShopQualifyInfo, CompanyInfoReturnModel>(companyEn);
                    returnModel.CompanyInfomation = shopQulifyInfoReturnModel;
                }
            }
            #endregion

            #region 查询银行信息
            if (param.SearchType==1 || param.SearchType==3)
            {
                var bankInfoList = await shopBankRepo.Get_ShopBankInfoList(mallID: param.MallID, shopID: param.ShopID);
                if(bankInfoList!=null && bankInfoList.Count>0)
                {
                    var bankInfoReturnModel = ModelConvertJson.ConvertModel<ShopBankInfo, ShopBankInfoReturnModel>(bankInfoList.FirstOrDefault());
                    returnModel.BankInformation = bankInfoReturnModel;
                }
            }
            #endregion

            #endregion

            #region 赋值返回Data
            result.Data = returnModel;
            #endregion

            return result;

        }

        #endregion

    }
}
