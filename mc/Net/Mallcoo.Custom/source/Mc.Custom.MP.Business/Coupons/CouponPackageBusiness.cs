using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BFC;
using Mc.Custom.Entity.Coupons.Package;
using Mc.Custom.Enum.Coupons;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.Coupons;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class CouponPackageBusiness : BaseBusiness
    {
        /// <summary>
        /// 券包仓储
        /// </summary>
        private static CouponPackageRuleRepository couponPackageRuleRepository => RepositoryContainer.Resolve<CouponPackageRuleRepository>();
        private static AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();
        private static FilterDefinitionBuilder<CouponPackageRule> Filter => CouponPackageRuleRepository.Filter;
        /// <summary>
        /// 券包订单
        /// </summary>
        private static MLong_CustomRepostory<CouponPackageOrder> couponPackageOrderRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CouponPackageOrder>>();
        private static FilterDefinitionBuilder<CouponPackageOrder> OrderFilter => MLong_CustomRepostory<CouponPackageOrder>.Filter;

        private static MLong_CustomRepostory<OrderLog> orderLogRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<OrderLog>>();
        /// <summary>
        /// 生成规则no
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<string> GenerateRuleNo(long mallID)
        {
            return await autoIncrementedRepository.GetSerialNumberWidthMallID("CouponPackageRule", "RuleNo", mallID);
        }
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="begin"></param>
        /// <param name="end"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<CouponPackageRule>,long>> GetListAsync(long mallid,string name, PackageStatus? status, DateTime? begin, DateTime? end, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(e=>e.MallID == mallid && !e.IsDel);
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(name.Trim())));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status));
            }
            if (begin.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.EndTime >= begin));
            }
            if (end.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.StartTime >= end));
            }
            var count = await couponPackageRuleRepository.CountAsync(filter);
            var list = await couponPackageRuleRepository.GetListAsync(filter, projection: CouponPackageRuleRepository.Projection.Include(e => e.ID)
                    .Include(e => e.Name).Include(e => e.StartTime).Include(e => e.EndTime).Include(e => e.BuyCount).Include(e => e.Status).Include(e => e.Price), sort: CouponPackageRuleRepository.Sort.Descending(e => e.CreateTime),
                    limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<CouponPackageRule>, long>(list,count);
        }

        public async Task UpdateCouponPackageRuleUrl(long iD, CouponPackageRule package)
        {
            await couponPackageRuleRepository.UpdateCouponPackageRuleAsync(iD, package);
        }

        public async Task<Tuple<List<CouponPackageOrder>, long>> GetOrderListAsync(long mallid, string name, string mobile,
            SendCouponStatus? sendCouponStatus, PayOrderStatus? payOrderStatus, long? uid, int pageIndex, int pageSize, long? ruleID)
        {
            var filter = OrderFilter.Where(e => e.MallID == mallid);
            if (!string.IsNullOrEmpty(name))
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e=>e.RuleName.Contains(name.Trim())));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.Mobile == mobile));
            }
            if (ruleID.HasValue)
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.RuleID == ruleID));
            }
            if (uid.HasValue)
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.UserId == uid));
            }
            if (payOrderStatus.HasValue)
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.PayOrderStatus == payOrderStatus));
            }
            if (sendCouponStatus.HasValue)
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.SendCouponStatus == sendCouponStatus));
            }
            var count = await couponPackageOrderRepository.CountAsync(filter);
            var list = await couponPackageOrderRepository.GetListAsync(filter, sort: MLong_CustomRepostory<CouponPackageOrder>.Sort.Descending(e => e.CreateTime),
                    limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<CouponPackageOrder>, long>(list, count);
        }

        public async Task<List<CouponPackageOrder>> GetAllOrderListAsync(long mallid, string name, string mobile,
            SendCouponStatus? sendCouponStatus, PayOrderStatus? payOrderStatus, long? uid,long? ruleID)
        {
            var filter = OrderFilter.Where(e => e.MallID == mallid);
            if (!string.IsNullOrEmpty(name))
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.RuleName.Contains(name.Trim())));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.Mobile == mobile));
            }
            if (ruleID.HasValue)
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.RuleID == ruleID));
            }
            if (uid.HasValue)
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.UserId == uid));
            }
            if (payOrderStatus.HasValue)
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.PayOrderStatus == payOrderStatus));
            }
            if (sendCouponStatus.HasValue)
            {
                filter = OrderFilter.And(filter, OrderFilter.Where(e => e.SendCouponStatus == sendCouponStatus));
            }
            return await couponPackageOrderRepository.GetListAsync(filter, sort: MLong_CustomRepostory<CouponPackageOrder>.Sort.Descending(e => e.CreateTime));
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CouponPackageOrder> GetOrderByID(long mallid, long id)
        {
            return await couponPackageOrderRepository.GetAsync(e=>e.ID == id && e.MallID == mallid);
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ChangeCouponPackageStatus(long id, int status)
        {
            var package = await couponPackageRuleRepository.GetAsync(id);
            if (package == null)
            {
                return new Tuple<bool, string>(false, "操作的数据不存在");
            }
            package = DefaultVal<CouponPackageRule>(package);
            if (status == -1)
            {
                var releaseResult = await ReleaseCouponstock(package);
                if (releaseResult.Item1==false) {

                    return new Tuple<bool, string>(false, releaseResult.Item2);
                }
                package.IsDel = true;
            }
            else
            {
                package.Status = (PackageStatus)status;
            }
            var result = await couponPackageRuleRepository.UpdateCouponPackageRuleAsync(package.ID, package);
            return new Tuple<bool, string>(result, result ? "" : "操作失败,请重试");
        }

        public async Task<List<OrderLog>> GetOrderLogByID(long mallid, long id)
        {
            return await orderLogRepository.GetListAsync(MLong_CustomRepostory<OrderLog>.Filter.Where(e => e.MallID == mallid && e.OrderID == id), sort: MLong_CustomRepostory<OrderLog>.Sort.Ascending(e => e.CreateTime).Ascending(e=>e.Rank));
        }

        /// <summary>
        /// 释放券库存
        /// </summary>
        /// <param name="package"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ReleaseCouponstock(CouponPackageRule package)
        {
            if (package.CouponPackages != null && package.CouponPackages.Count > 0)
            {
                var deletePutInCoupon = new List<PutInCouponEntity>();
                foreach (var item in package.CouponPackages)
                {
                    if (item.PutInCoupons != null && item.PutInCoupons.Count > 0)
                    {
                        foreach (var coupon in item.PutInCoupons)
                        {
                            if (coupon.PutInID>0)
                            {
                                deletePutInCoupon.Add(new PutInCouponEntity()
                                {
                                    ID= coupon.PutInID,
                                    CardVoucherRuleID=coupon.ID,
                                    ThirdPartyID = package.RuleNo,
                                    ThirdPartyItemID = $"{item.PackageID}_{coupon.ID}",
                                    ThirdPartyName = $"{package.Name}_{item.PackageName}",
                                    Type = (CouponCenter.Enum.CardVoucherType)coupon.VoucherType,
                                    PutInChannelID = 32,
                                });

                            }
                        }
                    }
                }
                // 券投放操作
                var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                {
                    DeletePutInCoupon = deletePutInCoupon,
                    MallID = package.MallID,
                    UserID = CurrentUser.UserId,
                    UserName = CurrentUser.UserName,
                });
                if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                    {
                        return new Tuple<bool, string>(false, $"释放券库存失败{putInRes.Message}");
                    }
                }
                else
                {
                    return new Tuple<bool, string>(false, $"释放券库存失败{putInRes.Message}");
                }
            }
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 新增券包规则
        /// </summary>
        /// <param name="package"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> CouponPackageRuleInsert(CouponPackageRule package)
        {
            package = DefaultVal<CouponPackageRule>(package);
            package.RuleNo =await GenerateRuleNo(package.MallID);
            #region 投放券
            if (package.CouponPackages != null && package.CouponPackages.Count > 0)
            {
                #region 处理券数据
                var putInCoupons = new List<PutInCouponEntity>();
                foreach (var item in package.CouponPackages)
                {
                    item.PackageID = Guid.NewGuid().ToString("N");
                    if (item.PutInCoupons!=null&&item.PutInCoupons.Count>0) {
                        var coupons = item.PutInCoupons;
                        for (int i = 0; i < coupons.Count; i++)
                        {
                            var coupon = coupons[i];
                            putInCoupons.Add(new PutInCouponEntity()
                            {
                                CardVoucherRuleID = coupon.ID,
                                EDMaxGet = coupon.TotalCount,
                                EPMaxGet = coupon.TotalCount,
                                IsEDMaxGetInfinite = true,
                                IsEPMaxGetInfinite = true,
                                PutInChannelID = 32,
                                StoreCount = coupon.TotalCount,
                                ThirdPartyID = package.RuleNo,
                                ThirdPartyItemID = $"{item.PackageID}_{coupon.ID}",
                                ThirdPartyName= $"{package.Name}_{item.PackageName}",
                                Type= (CouponCenter.Enum.CardVoucherType)coupon.VoucherType,
                            });
                        }
                    }
                }
                #endregion
                // 券投放操作
                var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                {
                    AddPutInCoupon = putInCoupons,
                    MallID = package.MallID,
                    UserID = package.CreatorID,
                    UserName = package.Creator,
                });
             
                if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                    {
                        return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                    }
                    #region 更新券的投放id
                    foreach (var item in package.CouponPackages)
                    {
                        if (item.PutInCoupons != null && item.PutInCoupons.Count > 0)
                        {
                          
                           var coupons = item.PutInCoupons;
                            for (int i = 0; i < coupons.Count; i++)
                            {
                                var putInCoupon = putInRes.Data.ItemResult.Values.Where(x => x.CardVoucherRuleID == coupons[i].ID).FirstOrDefault();
                                coupons[i].PutInID = putInCoupon.PutInID;
                            }
                        }
                    }
                    #endregion
                }
                else
                {
                    return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                }
            }
            #endregion
            await couponPackageRuleRepository.InsertAsync(package);
            return new Tuple<bool, string>(true, "");
        }

        /// <summary>
        /// 更新券包规则（部分更新）
        /// </summary>
        /// <param name="package"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateCouponPackage(CouponPackageRule package)
        {
            package = DefaultVal<CouponPackageRule>(package);
            var src_package = await couponPackageRuleRepository.GetAsync(package.ID);
            UpdateDefinition<CouponPackageRule> update = Builders<CouponPackageRule>.Update.Set(x => x.Name, package.Name).Set(x => x.Url, package.Url).Set(x=>x.StartTime,package.StartTime).Set(x=>x.EndTime,package.EndTime).Set(x=>x.Price,package.Price).Set(x => x.LimitCount, package.LimitCount).Set(x => x.Photo, package.Photo).Set(x=>x.UpdateTime,DateTime.Now).Set(x=>x.Updator, package.Updator).Set(x=>x.UpdatorID,package.UpdatorID);
            #region 投放券
            if (package.CouponPackages!=null&&package.CouponPackages.Count>0) 
            {
                #region 处理券数据
                var AddPutInCoupon = new List<PutInCouponEntity>();
                var UpdatePutInCoupon = new List<PutInCouponEntity>();
                foreach (var item in package.CouponPackages)
                {
                    if (string.IsNullOrEmpty(item.PackageID)) {//判断packageID是否存在
                        item.PackageID = Guid.NewGuid().ToString("N");
                    }
                    if (item.PutInCoupons != null && item.PutInCoupons.Count > 0)
                    {
                        var coupons = item.PutInCoupons;
                        for (int i = 0; i < coupons.Count; i++)
                        {
                            var coupon = coupons[i];
                            var putInCoupon = new PutInCouponEntity()
                            {
                                CardVoucherRuleID = coupon.ID,
                                EDMaxGet = coupon.TotalCount,
                                EPMaxGet = coupon.TotalCount,
                                IsEDMaxGetInfinite = true,
                                IsEPMaxGetInfinite = true,
                                PutInChannelID = 32,
                                StoreCount = coupon.TotalCount,
                                ThirdPartyID = src_package.RuleNo,
                                ThirdPartyItemID = $"{item.PackageID}_{coupon.ID}",
                                ThirdPartyName = $"{package.Name}_{item.PackageName}",
                                Type = (CouponCenter.Enum.CardVoucherType)coupon.VoucherType,
                            };
                            if (coupon.PutInID > 0 && coupon.UpdatePutInCount != 0)
                            { //表示投放过
                                putInCoupon.StoreCount = coupon.UpdatePutInCount;
                                putInCoupon.ID = coupon.PutInID;
                                UpdatePutInCoupon.Add(putInCoupon);
                            }
                            else if(coupon.PutInID<=0)
                            {
                                AddPutInCoupon.Add(putInCoupon);
                            }
                        }
                    }
                }
                #endregion 
                if (AddPutInCoupon.Count>0|| UpdatePutInCoupon.Count>0) {
                    // 券投放操作
                    var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                    {
                        AddPutInCoupon = AddPutInCoupon,
                        UpdatePutInCoupon = UpdatePutInCoupon,
                        MallID = package.MallID,
                        UserID = package.UpdatorID,
                        UserName = package.Updator,
                    });

                    if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                        {
                            return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                        }
                        #region 更新券的投放id
                        foreach (var item in package.CouponPackages)
                        {
                            if (item.PutInCoupons != null && item.PutInCoupons.Count > 0)
                            {

                                var coupons = item.PutInCoupons;
                                for (int i = 0; i < coupons.Count; i++)
                                {
                                    if (coupons[i].PutInID==0) {
                                        var putInCoupon = putInRes.Data.ItemResult.Values.Where(x => x.CardVoucherRuleID == coupons[i].ID).FirstOrDefault();
                                        if (putInCoupon!=null) {
                                            coupons[i].PutInID = putInCoupon.PutInID;
                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                    }
                    else
                    {
                        return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                    }

                }
              
            }
            update = update.Set(x => x.CouponPackages, package.CouponPackages);
            #endregion
            await couponPackageRuleRepository.UpdateCouponPackageRuleAsync(package.ID, update);
            return new Tuple<bool, string>(true,"");
        }
        /// <summary>
        /// 删除券
        /// </summary>
        /// <param name="package"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> DeleteCoupon(long id, long mallid, string packageid, long putinid)
        {
            var packageRule = await couponPackageRuleRepository.GetAsync(x => x.ID == id && x.MallID == mallid);
            if (packageRule==null)
            {
                return new Tuple<bool, string>(false, $"礼包不存在");
            }
            if (packageRule.CouponPackages==null|| packageRule.CouponPackages.Count<=0) {
                return new Tuple<bool, string>(false, $"套餐不存在");
            }
            if (string.IsNullOrEmpty(packageid)) 
            {
                return new Tuple<bool, string>(false, $"参数错误:packageid");
            }
            var package = packageRule.CouponPackages.Where(x => x.PackageID == packageid).FirstOrDefault();
            if (package == null)
            {
                return new Tuple<bool, string>(false, $"删除失败:套餐不存在");
            }
            if (package.PutInCoupons == null || package.PutInCoupons.Count <= 0)
            {
                return new Tuple<bool, string>(false, $"删除失败:该套餐没有券");
            }
            var coupon = package.PutInCoupons.Where(x => x.PutInID == putinid).FirstOrDefault();
            var deletePutInCoupon = new List<PutInCouponEntity>()//返回券库存
            {
                new PutInCouponEntity()
                {
                    CardVoucherRuleID = coupon.ID,
                    ID = coupon.PutInID,
                    PutInChannelID = 32,
                    ThirdPartyID = packageRule.RuleNo,
                    ThirdPartyItemID = $"{package.PackageID}_{coupon.ID}",
                    ThirdPartyName = $"{packageRule.Name}_{package.PackageName}",
                    Type = (CouponCenter.Enum.CardVoucherType)coupon.VoucherType,
                }
            };
            var res =await DeleteCoupon(deletePutInCoupon, mallid);
            if (!res.Item1) 
            {
                return new Tuple<bool, string>(false, $"{res.Item2}");
            }
            package.PutInCoupons.Remove(coupon);
            await couponPackageRuleRepository.UpdateCouponPackageRuleAsync(id, Builders<CouponPackageRule>.Update.Set(x=>x.CouponPackages, packageRule.CouponPackages));
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 删除套餐
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallid"></param>
        /// <param name="packageid"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> DeletePackage(long id, long mallid, string packageid)
        {
            var packageRule = await couponPackageRuleRepository.GetAsync(x => x.ID == id && x.MallID == mallid);
            if (packageRule == null)
            {
                return new Tuple<bool, string>(false, $"礼包不存在");
            }
            if (packageRule.CouponPackages == null || packageRule.CouponPackages.Count <= 0)
            {
                return new Tuple<bool, string>(false, $"套餐不存在");
            }
            if (string.IsNullOrEmpty(packageid))
            {
                return new Tuple<bool, string>(false, $"参数错误:packageid");
            }
            var package = packageRule.CouponPackages.Where(x => x.PackageID == packageid).FirstOrDefault();
            if (package == null)
            {
                return new Tuple<bool, string>(false, $"删除失败:套餐不存在");
            }
            if (package.PutInCoupons!=null&&package.PutInCoupons.Count>0) //返回券库存
            {
                var deletePutInCoupon = new List<PutInCouponEntity>() { };
                foreach (var item in package.PutInCoupons)
                {
                    deletePutInCoupon.Add(new PutInCouponEntity()
                    {
                        CardVoucherRuleID = item.ID,
                        ID = item.PutInID,
                        PutInChannelID = 32,
                        ThirdPartyID = packageRule.RuleNo,
                        ThirdPartyItemID = $"{package.PackageID}_{item.ID}",
                        ThirdPartyName = $"{packageRule.Name}_{package.PackageName}",
                        Type = (CouponCenter.Enum.CardVoucherType)item.VoucherType,
                    });
                }
                var res = await DeleteCoupon(deletePutInCoupon, mallid);
                if (!res.Item1)
                {
                    return new Tuple<bool, string>(false, $"{res.Item2}");
                }
            }
            packageRule.CouponPackages.Remove(package);
            await couponPackageRuleRepository.UpdateCouponPackageRuleAsync(id, Builders<CouponPackageRule>.Update.Set(x => x.CouponPackages, packageRule.CouponPackages));
            return new Tuple<bool, string>(true,"");
        }
        /// <summary>
        /// 删除券，掉券中心客户端
        /// </summary>
        /// <param name="List"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> DeleteCoupon(List<PutInCouponEntity> List,long mallid) {
            // 券投放操作
            var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
            {
                DeletePutInCoupon = List,
                MallID = mallid,
                UserID = CurrentUser.UserId,
                UserName = CurrentUser.UserName,
            });

            if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                {
                    return new Tuple<bool, string>(false, $"券删除失败{putInRes.Message}");
                }
            }
            else
            {
                return new Tuple<bool, string>(false, $"券删除失败{putInRes.Message}");
            }
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 查询礼包详情
        /// </summary>
        /// <returns></returns>
        public async Task<CouponPackageRule> GetCouponPackageRule(long id, long mallid)
        {
            var packageRule = await couponPackageRuleRepository.GetAsync(x => x.ID == id && x.MallID == mallid);
            if (packageRule != null && packageRule.CouponPackages != null && packageRule.CouponPackages.Count > 0)
            {
                #region 更新可用库存
                var ruleidList = new List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In>();
                foreach (var item in packageRule.CouponPackages)
                {
                    if (item.PutInCoupons != null && item.PutInCoupons.Count > 0)
                    {
                        foreach (var coupon in item.PutInCoupons)
                        {
                            ruleidList.Add(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In()
                            {

                                CVRID = coupon.ID
                            });
                        }
                    }
                }
                var rulesRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam
                {
                    GetCouponRuleInList = ruleidList
                });
                if (rulesRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    foreach (var item in packageRule.CouponPackages)
                    {
                        if (item.PutInCoupons != null && item.PutInCoupons.Count > 0)
                        {
                            foreach (var coupon in item.PutInCoupons)
                            {
                                var putInCoupon = rulesRes.Data.GetCouponRuleOutList.FirstOrDefault(x => x.ID == coupon.ID);
                                coupon.AvailableCount = putInCoupon.StoreOverGount;
                            }
                        }
                    }
                }
                #endregion
            }
            return packageRule;
        }
        /// <summary>
        /// 判断礼包是否可以全编辑 =>没有待支付和已完成的订单则支持该礼包所有配置均支持修改
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsEditCouponPackage(long id, long malid) 
        {
            var status = new List<PayOrderStatus>()
            {
                 PayOrderStatus.Payed,
                  PayOrderStatus.WaitPay
            };
            return !await couponPackageOrderRepository.ExistsAsync(x => x.RuleID == id && x.MallID == malid && status.Contains(x.PayOrderStatus));
        }
    }
}
