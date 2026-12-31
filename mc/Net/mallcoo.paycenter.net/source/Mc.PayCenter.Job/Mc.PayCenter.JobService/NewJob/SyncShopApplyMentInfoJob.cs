using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    [DependencyIoc(typeof(SyncShopApplyMentInfoJob))]
    public class SyncShopApplyMentInfoJob : JobBase<SyncShopApplyMentInfoTask>
    {
        readonly IShopApplyMentOrderRepository _applyMentOrderRep;
        readonly IShopApplyMentsInfoRepository _shopApplyMentsInfoRep;
        readonly ISyncShopApplyMentInfoTaskRepository _taskRepository;

        public SyncShopApplyMentInfoJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 30, 1000, 50)
        {
            _applyMentOrderRep = ObjectFactory.GetInstance<IShopApplyMentOrderRepository>(_services);
            _shopApplyMentsInfoRep = ObjectFactory.GetInstance<IShopApplyMentsInfoRepository>(_services);
            _taskRepository = ObjectFactory.GetInstance<ISyncShopApplyMentInfoTaskRepository>(_services);
        }

        protected override Task<SyncShopApplyMentInfoTask> GetJobTask(int timeOfLock)
        {
            var result = _taskRepository.GetOneTask(timeOfLock);

            return result;
        }

        protected override async Task<bool> RunTask(SyncShopApplyMentInfoTask task, CancellationTokenSource token)
        {
            bool syncSuccess = false;
            try
            {
                if (task.RetryCount > 3)
                {
                    task.ErrMsg = "超出重试次数";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                if (task.ShopAccountId <= 0)
                {
                    task.ErrMsg = "参数异常";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                //获取进件工单
                var applyOrder = await _applyMentOrderRep.GetOrderByShopAccountId(task.ShopAccountId);
                if (applyOrder == null || applyOrder.ID <= 0)
                {
                    task.ErrMsg = "进件工单不存在";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                if (applyOrder.WxMerchantState != Enum.MerchantState.Finish)
                {
                    task.ErrMsg += "进件工单状态异常:" + applyOrder.WxMerchantState.Description();
                    await IncremTaskCount(task);
                    return false;
                }

                var applyMentInfo = await _shopApplyMentsInfoRep.GetInfoByShopAccountId(task.ShopAccountId);
                if (applyMentInfo == null || applyMentInfo.ID <= 0 || applyMentInfo.ShopId <= 0 || applyMentInfo.AccountType != MerchantAccountType.Shop)
                {
                    task.ErrMsg += "商户进件信息异常";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }

                var request = new Mall.Service.ContractModel.Shop.ShopQualifyRequest
                {
                    MallID = applyMentInfo.MallId,
                    ShopID = applyMentInfo.ShopId,
                    CompanyInfomation = new Mall.Service.ContractModel.Shop.CompanyInfoModel(),
                    BankInformation = null
                };

                var companyInfo = new Mall.Service.ContractModel.Shop.CompanyInfoModel
                {
                    OrganizationType = (int)applyMentInfo.OrganizationType,
                    IDDocType = (int)applyMentInfo.IDDocType
                };
                if (applyMentInfo.OrganizationType != OrganizationType.SmallBusiness)
                {
                    companyInfo.BusinessLicenseNumber = applyMentInfo.BusinessLicenseNumber;
                    companyInfo.MerchantName = applyMentInfo.MerchantName;
                    companyInfo.LegalPerson = applyMentInfo.LegalPerson;
                    companyInfo.BusinessLicenseCopy = applyMentInfo.BusinessLicenseCopy;
                    companyInfo.BusinessLicensePicture = applyMentInfo.BusinessLicensePicture;

                    companyInfo.CompanyAddress = applyMentInfo.CompanyAddress;
                    companyInfo.BusinessTimeType = (int)applyMentInfo.BusinessTimeType;
                    companyInfo.BusinessBeginTime = applyMentInfo.BusinessBeginTime;
                    companyInfo.BusinessEndTime = applyMentInfo.BusinessEndTime;
                    if (applyMentInfo.OrganizationType != OrganizationType.IndividualBusiness && applyMentInfo.BusinessLicenseNumber.Length != 18)
                    {
                        companyInfo.OrganizationCopy = applyMentInfo.OrganizationCopy??"";
                        companyInfo.OrganizationPicture = applyMentInfo.OrganizationPicture??"";
                        companyInfo.OrganizatioNumber = applyMentInfo.OrganizatioNumber??"";
                        companyInfo.OrganizationTimeType = (int)applyMentInfo.OrganizationTimeType;
                        companyInfo.OrganizationBeginTime = applyMentInfo.BusinessBeginTime;
                        companyInfo.OrganizationEndTime = applyMentInfo.OrganizationEndTime;
                    }
                }


                if (applyMentInfo.IDDocType == IdentificationType.MainlandIDcard)
                {
                    companyInfo.IDCardTimeType = (int)applyMentInfo.IDCardTimeType;
                    companyInfo.IDCardName = applyMentInfo.IDCardName;
                    companyInfo.IDCardNumber = applyMentInfo.IDCardNumber;
                    companyInfo.IDCardEndTime = applyMentInfo.IDCardEndTime;
                    companyInfo.IDCardBeginTime = applyMentInfo.IDCardBeginTime;
                    companyInfo.IDCardCopy = applyMentInfo.IDCardCopy;
                    companyInfo.IDCardPicture = applyMentInfo.IDCardPicture;
                    companyInfo.IDCardNationalPicture = applyMentInfo.IDCardNationalPicture;
                    companyInfo.IDCardNational = applyMentInfo.IDCardNational;
                }
                else
                {
                    companyInfo.IDDocName = applyMentInfo.IDDocName;
                    companyInfo.IDDocNumber = applyMentInfo.IDDocNumber;
                    companyInfo.IDDocCopy = applyMentInfo.IDDocCopy;
                    companyInfo.IDDocCopyPicture = applyMentInfo.IDDocCopyPicture;
                    companyInfo.DocPeriodEnd = applyMentInfo.DocPeriodEnd;
                    companyInfo.DocPeriodType = (int)applyMentInfo.DocPeriodType;
                }

                request.CompanyInfomation = companyInfo;
                var result = await Mc.Mall.Client.APIClient.GetInstance.SynchronizationShopQualify(request);
                if (result != null && result.Code == 1)
                {
                    if (result.Code == 1)
                    {
                        //设置已同步
                        await _applyMentOrderRep.UpdateOperateSyncState(applyOrder);
                        return true;
                    }
                    else
                    {
                        task.ErrMsg += result.Message;
                        await IncremTaskCount(task);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                task.ErrMsg += ex.Message;
                await IncremTaskCount(task);
                return false;
            }

            return syncSuccess;
        }
        protected override Task RemoveTask(SyncShopApplyMentInfoTask task)
        {
            return _taskRepository.Remove(task.ID);
        }

        protected override Task UnLockTask(SyncShopApplyMentInfoTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
        async Task IncremTaskCount(SyncShopApplyMentInfoTask task)
        {
            try
            {
                task.Interval *= 2;
                task.RetryCount++;
                if (task.Interval > 3600)
                    task.Interval = 3600;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
    }
}
