using Mall.Entity;
using Mc.MPUserIdentity.ContractModel;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using ShoppingMall.Repository;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Protocol.Std;
using Org.BouncyCastle.Asn1.Ocsp;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商户展示配置 业务逻辑
    /// </summary>
    public class ShopShowConfigBusiness
    {
        #region GetInstance
        private static Lazy<ShopShowConfigBusiness> _lazy = new Lazy<ShopShowConfigBusiness>(() => { return new ShopShowConfigBusiness(); });
        public static ShopShowConfigBusiness GetInstance => _lazy.Value;
        private ShopShowConfigBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        private ShopShowConfigRepository ShopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 商场配置
        /// </summary>
        private MallConfigRepository MallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        /// 下载中心任务 仓储
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep
        {
            get { return RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>(); }
        }

        #endregion

        #region 获取商场下所有商户的展示配置
        /// <summary>
        /// 获取商场下所有商户的展示配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Result<ShopShowConfigModel> GetList(ShopShowConfigSearch request, CMSUserSModel currentCMSUser)
        {
            Result<ShopShowConfigModel> result = new Result<ShopShowConfigModel>();
            result.Data = new ShopShowConfigModel();

            #region 基础参数校验
            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            #endregion


            var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(currentCMSUser, request.MallID, Enum.Config.BusinessModule.ShopModule);

            //无权限
            if (authRes.Code != CodeEnum.Success)
            {
                return result;
            }
            //无授权
            if (authRes.Data != null && authRes.Data.Count == 0)
            {
                return result;
            }


            #region 默认新增一条猫酷账号的ShopShowConfig
            var mallcooShowConfig = ShopShowConfigRep.Get(x => x.MallID == request.MallID && x.ShopID == BusinessConfig.VirtulShopID);

            if (mallcooShowConfig == null)
            {
                var res = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mc.Mall.Service.ContractModel.GetMallInfoRequest() { MallID = request.MallID });

                var mallName = res.Data != null ? res.Data.MallName : "";
                var virtulShopName = ShopShowConfigBusiness.GetInstance.GetVirtulShopName(0);
                ShopShowConfig entity = new ShopShowConfig()
                {
                    MallID = request.MallID,
                    MallName = mallName,
                    ShopID = BusinessConfig.VirtulShopID,
                    ShopName = virtulShopName,
                    ShowOnShopListSortNum = 0,
                };
                ShopShowConfigRep.Insert(entity);
            }

            #endregion



            long count = 0;
            var mallconfig = MallConfigRep.GetByMallID(request.MallID) ?? new Entity.MallConfig();

            List<ShopShowConfig> shopShowConfigList = ShopShowConfigRep.GetListByMallID(out count, request.MallID, request.ShopName, request.Status, request.IsConsume, request.CanApproveReturn, mallconfig.IsUsePCL, BusinessConfig.VirtulShopID, mallconfig.IsUseGroup, request.Floor, request.PageIndex, request.PageSize, authRes.Data);
            result.Data.Count = count;

            #region 获取分账比例配置
            var rebateConfigList = RebateConfigBusiness.GetInstance.GetByShopIDs(shopShowConfigList.Select(x => x.ShopID).Distinct().ToList()).Data;
            var rebateConfigMallCoo = RebateConfigBusiness.GetInstance.GetByShopID(request.MallID, BusinessConfig.VirtulShopID).Data;
            if (rebateConfigMallCoo != null)
            {
                rebateConfigList.Add(rebateConfigMallCoo);
            }
            #endregion


            #region 拼接结果集
            result.Data.ShopShowListModelList = new List<ShopShowListModel>();


            foreach (var shopShowConfig in shopShowConfigList)
            {
                if (shopShowConfig.ShopID == BusinessConfig.VirtulShopID && (mallconfig == null || mallconfig.IsUsePCL == false))
                {
                    continue;//不展示猫酷虚拟商户号
                }

                ShopShowListModel ssModel = ModelConverter.ConvertObject<ShopShowConfig, ShopShowListModel>(shopShowConfig);
                ssModel.SSLID = shopShowConfig.ID;

                var rebateConfig = rebateConfigList.Where(x => x.ShopID == shopShowConfig.ShopID).FirstOrDefault();
                if (rebateConfig != null)
                {
                    ssModel.IsRebateConfiged = true;
                }

                result.Data.ShopShowListModelList.Add(ssModel);
            }

            #endregion
            return result;

        }

        /// <summary>
        /// 根据商户ID获取展示配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public Result<ShopShowListModel> GetShopShowConfigByShopID(long mallID, long shopID)
        {
            Result<ShopShowListModel> result = new Result<ShopShowListModel>();

            #region 基础参数校验
            if (mallID <= 0 || shopID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            var shopShowConfig = ShopShowConfigRep.Get(x => x.MallID == mallID && x.ShopID == shopID);

            result.Data = ModelConverter.ConvertObject<ShopShowConfig, ShopShowListModel>(shopShowConfig);
            return result;

        }

        #endregion

        #region 新增指定商户的展示配置（有则修改）
        /// <summary>
        /// 新增指定商户的展示配置（有则修改）
        /// </summary>
        /// <param name="entity">商户的展示配置实体</param>
        public Result AddOrUpdate(ShopShowConfigUpdateModel request, CMSUserSModel currentCMSUser)
        {
            Result result = new Result();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.ShopID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            #region 拼接配置实体
            ShopShowConfig shopShowEntity = ModelConverter.ConvertObject<ShopShowConfigUpdateModel, ShopShowConfig>(request);
            #endregion
            if (shopShowEntity.ShopID == BusinessConfig.VirtulShopID)
            {
                var shopShowConfig = ShopShowConfigRep.Get(x => x.MallID == request.MallID && x.ShopID == request.ShopID) ?? new ShopShowConfig();
                shopShowEntity.IsShowOnShopList = shopShowConfig.IsShowOnShopList;
            }
            //保存配置信息
            ShopShowConfigRep.AddOrUpdate(shopShowEntity);

            //去掉
            //if (!shopShowEntity.IsShowOnShopList) {
            //    RemoveFromGroup(shopShowEntity,currentCMSUser);
            //}
            return result;
        }

        /// <summary>
        /// 移除同步到集团的商品
        /// </summary>
        /// <param name="shopShowEntity"></param>
        /// <param name="currentCMSUser"></param>
        //private void RemoveFromGroup(ShopShowConfig shopShowEntity, CMSUserSModel currentCMSUser)
        //{
        //    if (shopShowEntity.ShopID <= BusinessConfig.VirtulShopID)
        //    {
        //        return;
        //    }
        //    using (UnitOfWork work = new UnitOfWork())
        //    {
        //        work.ProductRep.RemoveFromGroupByShopId(shopShowEntity.ShopID, currentCMSUser.ID, currentCMSUser.NickName);
        //    }
        //}
        #endregion

        #region 导出商户列表

        /// <summary>
        /// 导出商户列表
        /// </summary>
        /// <param name="search"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> ExportShopList(ShopShowConfigSearch search, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();

            DateTime nowTime = DateTime.Now;
            var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(user, search.MallID, Enum.Config.BusinessModule.ShopModule);

            //无权限
            if (authRes.Code != CodeEnum.Success)
            {
                return Result.Error(CodeEnum.PermissionDenied, "无权限");
            }
            //无授权
            if (authRes.Data != null && authRes.Data.Count == 0)
            {
                return Result.Success("暂无数据，无法导出");
            }

            //创建一条导出任务
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(search.MallID, 0, user.ID, user.Name, DownLoadType.ShopList, DownLoadStatus.ExportIn, search);

            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/shoplist/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            var mallconfig = MallConfigRep.GetByMallID(search.MallID) ?? new Entity.MallConfig();
            using (var work = new OrderUnitOfWork())
            {
                try
                {
                    #region 获取需要导出的数据总数量

                    long totalCount = ShopShowConfigRep.GetShopsCount(search.MallID, search.ShopName, search.Status);

                    if (totalCount <= 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "暂无数据，无法导出Excel";
                        await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, DownLoadType.ShopList);
                        return result;
                    }

                    #endregion

                    //文件名动态生成，
                    string fileName = string.Empty;

                    #region 按批次循环导出
                    int batchCount = (int)totalCount / exportMaxCount + 1;

                    for (int i = 0; i < batchCount; i++)
                    {
                        fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                        #region 获取商户基础信息

                        search.PageIndex = i + 1;
                        search.PageSize = exportMaxCount;

                        long count = 0;
                        var searchResult = ShopShowConfigRep.GetListByMallID(out count, search.MallID, search.ShopName, search.Status, search.IsConsume, search.CanApproveReturn, mallconfig.IsUsePCL, BusinessConfig.VirtulShopID, mallconfig.IsUseGroup, search.Floor, search.PageIndex, search.PageSize);

                        if (searchResult == null || searchResult.Count == 0)
                        {
                            continue;
                        }

                        #endregion

                        #region 获取商户商品信息
                        var shopIds = searchResult.Where(x => x.ShopID != BusinessConfig.VirtulShopID).Select(x => x.ShopID).ToList();

                        var products = work.ProductRep.GetList(x => shopIds.Contains(x.ShopID) && x.Status == Mc.Mall.Enum.Status.Normal).ToList();
                        var productsAllByShop = products.GroupBy(x => x.ShopID).ToDictionary(x => x.Key);

                        var productsOnSale = products.Where(x => x.OnSaleStatus == OnSaleStatus.OnSale);
                        var productsOnSaleByShop = productsOnSale.GroupBy(x => x.ShopID).ToDictionary(x => x.Key);

                        #endregion

                        #region 拼接导出结果集
                        List<ShopExportModel> shopExportModelList = new List<ShopExportModel>();
                        foreach (var shopConfig in searchResult)
                        {
                            if (shopConfig.ShopID == BusinessConfig.VirtulShopID)
                            {
                                continue;//不展示猫酷虚拟商户号
                            }

                            ShopExportModel shopExportModel = ModelConverter.ConvertObject<ShopShowConfig, ShopExportModel>(shopConfig);

                            shopExportModel.ProductListUrl = shopConfig.ShopID == BusinessConfig.VirtulShopID ? "" : string.Format("{0}{1}/product/list?shopID={2}", "{baseUrl}/", shopConfig.MallID, shopConfig.ShopID);
                            //全部商品数量
                            if (productsAllByShop.ContainsKey(shopConfig.ShopID))
                            {
                                shopExportModel.AllProductCount = productsAllByShop[shopConfig.ShopID].Count();

                            }
                            //已上架商品数量
                            if (productsOnSaleByShop.ContainsKey(shopConfig.ShopID))
                            {
                                shopExportModel.OnSaleProductCount = productsOnSaleByShop[shopConfig.ShopID].Count();
                            }

                            shopExportModelList.Add(shopExportModel);
                        }

                        #endregion

                        ShopListToExcel(shopExportModelList, tempFilePath, fileName);
                    }
                    //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                    var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUpload(user.ID, tempFilePath, uploadUrl, uploadBaseKey, nowTime, "shoplist");

                    //将导出任务置为成功
                    await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, DownLoadType.ShopList);

                    //删除临时目录
                    System.IO.Directory.Delete(tempFilePath, true);
                    #endregion
                }
                catch (Exception ex)
                {
                    //将导出任务置为失败
                    await DownLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), DownLoadType.ShopList);
                    result.SetException(ex);
                    //删除临时目录
                    System.IO.Directory.Delete(tempFilePath, true);
                    return result;
                }

            }
            #endregion

            return result;
        }

        /// <summary>
        /// 导出到Excel
        /// </summary>
        /// <param name="shopList"></param>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        private void ShopListToExcel(List<ShopExportModel> shopList, string path, string fileName, string tableName = "Sheet1")
        {
            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();

            #region 设置Excel表格标题
            IRow headerRow = worksheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("商场名称");
            headerRow.CreateCell(1).SetCellValue("商户名称");
            headerRow.CreateCell(2).SetCellValue("商户合同编号");
            headerRow.CreateCell(3).SetCellValue("小程序跳转链接");
            headerRow.CreateCell(4).SetCellValue("排序");
            headerRow.CreateCell(5).SetCellValue("已上架商品数量");
            headerRow.CreateCell(6).SetCellValue("全部商品数量");
            headerRow.CreateCell(7).SetCellValue("商户禁启用状态");
            headerRow.CreateCell(8).SetCellValue("消费积分是否开启");
            headerRow.CreateCell(9).SetCellValue("是否支持商场退款审核");
            #endregion

            var index = 1;

            foreach (var shop in shopList)
            {
                var dataRow = worksheet.CreateRow(index);

                try
                {
                    dataRow.CreateCell(0).SetCellValue(shop.MallName);
                    dataRow.CreateCell(1).SetCellValue(shop.ShopName);
                    dataRow.CreateCell(2).SetCellValue(shop.ContractNo);
                    dataRow.CreateCell(3).SetCellValue(shop.ProductListUrl);
                    dataRow.CreateCell(4).SetCellValue(shop.ShowOnShopListSortNum);
                    dataRow.CreateCell(5).SetCellValue(shop.OnSaleProductCount);
                    dataRow.CreateCell(6).SetCellValue(shop.AllProductCount);
                    dataRow.CreateCell(7).SetCellValue(shop.IsShowOnShopList ? "启用" : "禁用");
                    dataRow.CreateCell(8).SetCellValue(shop.IsConsume ? "是" : "否");
                    dataRow.CreateCell(9).SetCellValue(shop.CanApproveReturn ? "是" : "否");
                    index++;
                }
                catch (Exception ex)
                {
                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }
            }

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate);
            workbook.Write(fileStream);
            fileStream.Flush();
            fileStream.Close();
        }

        #endregion

        /// <summary>
        ///获取商场下被禁用的商户Id,这里只能过滤电商后台的商户配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public List<long> GetBannedShopIdsByMallId(long mallId, List<long> shopIds)
        {
            var filter = ShopShowConfigRepository.Filter.Eq(x => x.MallID, mallId);
            filter = ShopShowConfigRepository.Filter.And(filter, ShopShowConfigRepository.Filter.Where(x => !x.IsShowOnShopList));
            if (shopIds != null && shopIds.Count > 0)
            {
                filter = ShopShowConfigRepository.Filter.And(filter, ShopShowConfigRepository.Filter.In(x => x.ShopID, shopIds));
            }
            var projection = ShopShowConfigRepository.Projection.Include(x => x.ShopID);
            var shops = ShopShowConfigRep.GetList(filter, projection);
            return shops.Select(x => x.ShopID).ToList();
        }

        /// <summary>
        /// 根据商户集合获取
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetShopListByIds(long mallId, List<long> shopIds)
        {
            var filter = ShopShowConfigRepository.Filter.Eq(x => x.MallID, mallId);
            if (shopIds != null && shopIds.Count > 0)
            {
                filter = ShopShowConfigRepository.Filter.And(filter, ShopShowConfigRepository.Filter.In(x => x.ShopID, shopIds));
            }
            var projection = ShopShowConfigRepository.Projection.Include(x => x.ShopID).Include(x => x.ShopName);
            var shops = ShopShowConfigRep.GetList(filter, projection);
            return shops;
        }

        /// <summary>
        /// 修改商场抽佣比例
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result UpdateMallBrokerageScale(UpdateMallBrokerageScaleModel request)
        {
            Result result = new Result();

            var config = ShopShowConfigRep.GetShopConfigByShopID(request.MallID, request.ShopID);
            if (config == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，数据不存在";
                return result;
            }
            if (Convert.ToInt64(request.MallBrokerageScale * 100) != Convert.ToDecimal(request.MallBrokerageScale * 100))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "商场统一抽佣比例必须是0到30的数,仅保留两位小数";
                return result;
            }
            ShopShowConfigRep.UpdateMallBrokerageScale(request.MallID, request.ShopID, request.MallBrokerageScale);

            return result;
        }


        /// <summary>
        /// 变更商户第三方类别
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIDs"></param>
        /// <param name="source3tp"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdateShopSource(long mallID, IEnumerable<long> shopIDs, ProductSource3TP source3tp, long updateID, string updateName)
        {
            //清理原有的设置
            ShopShowConfigRep.ClearSourceTpByMall(mallID, updateID, updateName);

            //设置新的配置
            ShopShowConfigRep.UpdateSource(mallID, shopIDs, source3tp, updateID, updateName);
        }

        /// <summary>
        /// 更新商户 isProductChangeOnSale 字段
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isProductChangeOnSale"></param>
        /// <param name="user"></param>
        /// <exception cref="NotImplementedException"></exception>
        internal void UpdateConfigByMallID(long mallID, bool isProductChangeOnSale, CMSUserSModel user)
        {
            ShopShowConfigRep.UpdateMany(x => x.MallID == mallID && x.ShopID != BusinessConfig.VirtulShopID, x => x
            .Set(t => t.IsProductChangeOnSale, isProductChangeOnSale)
            .Set(t => t.UpdaterID, user.ID).Set(t => t.Updater, user.NickName).Set(t => t.UpdaterTime, DateTime.Now));
        }

        /// <summary>
        /// 更新 商品是否上架审核字段
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        public Result UpdProductChangeOnSale(UpdProductChangeOnSaleRequest request, CMSUserSModel user)
        {
            var entity = ShopShowConfigRep.FindOneAndUpdate(x => x.MallID == request.MallID && x.ShopID == request.ShopID, x => x.Set(t => t.IsProductChangeOnSale, request.IsProductChangeOnSale)
              .Set(t => t.UpdaterID, user.ID).Set(t => t.Updater, user.NickName).Set(t => t.UpdaterTime, DateTime.Now));
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到指定数据");
            }
            return Result.Success();
        }

        /// <summary>
        /// 更新客服状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdQwKfStatus(UpdKfStatusRequest request, CMSUserSModel user)
        {
            var entity = ShopShowConfigRep.FindOneAndUpdate(x => x.MallID == request.MallID && x.ShopID == request.ShopID,
                x => x.Set(t => t.OpenQwKf, request.IsOpen)
              .Set(t => t.UpdaterID, user.ID).Set(t => t.Updater, user.NickName).Set(t => t.UpdaterTime, DateTime.Now));
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到指定数据");
            }
            return Result.Success();
        }

        /// <summary>
        /// 更新企微客服ID
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdQwKfID(UpdQwKfUserRequest request, CMSUserSModel user)
        {
            var entity = ShopShowConfigRep.FindOneAndUpdate(x => x.MallID == request.MallID && x.ShopID == request.ShopID,
                    x => x.Set(t => t.QwKfID, request.QwKfID)
                  .Set(t => t.UpdaterID, user.ID).Set(t => t.Updater, user.NickName).Set(t => t.UpdaterTime, DateTime.Now));
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到指定数据");
            }
            return Result.Success();
        }


        /// <summary>
        /// 获取虚拟商户名称
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public string GetVirtulShopName(long mallID)
        {
            if (mallID <= 0)
            {
                var config = ShopBaseConfigBusiness.GetInstance.Get(0, BusinessConfig.VirtulShopID);
                return config?.ShopName ?? BusinessConfig.VirtulShopName;
            }
            var showConfig = ShopShowConfigRep.Get(x => x.MallID == mallID && x.ShopID == BusinessConfig.VirtulShopID);
            return showConfig?.ShopName ?? BusinessConfig.VirtulShopName;
        }

        /// <summary>
        /// 获取虚拟商户名称
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public string GetGroupVirtulShopName(long mallID)
        {

            var showConfig = ShopShowConfigRep.Get(x => x.MallID == mallID && x.ShopID > BusinessConfig.VirtulShopID);
            return showConfig?.ShopName ?? "";
        }

        /// <summary>
        /// 批量更新虚拟商户名称,保持与公共层配置一致
        /// </summary>
        /// <param name="shopName"></param>
        /// <param name="updatorId"></param>
        /// <param name="updator"></param>
        public void UpdateMallVirtulShopName(string shopName, long updatorId, string updator)
        {
            if (string.IsNullOrWhiteSpace(shopName))
            {
                return;
            }
            ShopShowConfigRep.UpdateMany(x => x.ShopID == BusinessConfig.VirtulShopID, x => x.Set(t => t.ShopName, shopName)
            .Set(t => t.UpdaterTime, DateTime.Now)
            .Set(t => t.Updater, updator)
            .Set(t => t.UpdaterID, updatorId));
        }

        /// <summary>
        /// 根据楼层获取
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetShopListByFloor(long mallId, string floor)
        {
            var filter = ShopShowConfigRepository.Filter.Eq(x => x.MallID, mallId);
            filter &= ShopShowConfigRepository.Filter.Where(x => x.FloorList != null && x.FloorList.Any(t => t.FloorName == floor));
            var projection = ShopShowConfigRepository.Projection.Include(x => x.ShopID).Include(x => x.ShopName);
            var shops = ShopShowConfigRep.GetList(filter, projection);
            return shops;
        }


        /// <summary>
        /// 是否开启微信物流助手
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Result UpdWxExpressStatus(UpdWxExpressStatusRequest request, CMSUserSModel user)
        {
            var entity = ShopShowConfigRep.FindOneAndUpdate(x => x.MallID == request.MallID && x.ShopID == request.ShopID,
                 x => x.Set(t => t.OpenWxExpress, request.IsOpen)
               .Set(t => t.UpdaterID, user.ID).Set(t => t.Updater, user.NickName).Set(t => t.UpdaterTime, DateTime.Now));
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到指定数据");
            }
            return Result.Success();
        }

        /// <summary>
        /// 微信物流助手物流公司配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Result UpdWxExpressConfig(UpdWxExpressConfigRequest request, CMSUserSModel user)
        {
            if (request.WxExpressType == 1 && (request.DeliveryIdList == null || request.DeliveryIdList.Count == 0))
            {
                return Result.Error(CodeEnum.ParamError, "请选择物流公司");
            }
            var entity = ShopShowConfigRep.FindOneAndUpdate(x => x.MallID == request.MallID && x.ShopID == request.ShopID,
                     x => x.Set(t => t.WxExpressType, request.WxExpressType).Set(t => t.DeliveryIdList, request.DeliveryIdList)
                   .Set(t => t.UpdaterID, user.ID).Set(t => t.Updater, user.NickName).Set(t => t.UpdaterTime, DateTime.Now));
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到指定数据");
            }
            return Result.Success();
        }


        /// <summary>
        /// 批量修改配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result BatchUpdateSettings(ShopConfigBatchSettingsRequest request, CMSUserSModel user)
        {
            if (request == null || request.MallID <= 0 || request.ShopIDList == null || request.ShopIDList.Count == 0
                || (!request.Status.HasValue && !request.ConsumeBonus.HasValue && !request.AuditRefund.HasValue && !request.Self.HasValue && !request.PutawayAutid.HasValue))
            {
                return Result.Error(CodeEnum.ParamError, "请传入正确的参数");
            }
            //公共库的公共商户不能修改
            if (request.ShopIDList.Contains(BusinessConfig.VirtulShopID))
            {
                return Result.Error(CodeEnum.ParamError, "公共库商户不允许修改");
            }

            //批量修改配置
            ShopShowConfigRep.BatchUpdateSettings(request.MallID, request.ShopIDList, request.Status, request.ConsumeBonus, request.AuditRefund, request.Self, request.PutawayAutid, user.ID, user.Name);

            return Result.Success();
        }


        /// <summary>
        /// 获取商场抽佣账号下拉框列表数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Result<List<GetSharePayAccountForDDLModel>>> GetSharePayAccountForDDL(GetSharePayAccountForDDLRequest request)
        {
            #region 调用 支付中心 查询账号列表接口
            var payRequest = new Mc.PayCenter.Protocol.Std.GetSharePayAccountRequest()
            {
                //所有账号类型都可能使用
                //AccountType = 2,
                Channel = 33, //电商收付通
                MallId = request.MallID
            };
            List<GetSharePayAccountForDDLModel> modelList = new List<GetSharePayAccountForDDLModel>();
            try
            {

                var payResponse = await Mc.PayCenter.Client.PayService.Instance.GetSharePayAccountAsync(payRequest);
                if (payResponse.Code != (int)Code.CodeEnum.Success)
                {
                    return Result<List<GetSharePayAccountForDDLModel>>.Error((CodeEnum)payResponse.Code, payResponse.Message);
                }
                if (payResponse.Data == null || payResponse.Data.SharePayAccounts == null || payResponse.Data.SharePayAccounts.Count == 0)
                {
                    return Result<List<GetSharePayAccountForDDLModel>>.Success(new List<GetSharePayAccountForDDLModel>());
                }
                #endregion

                #region 拼接结果集
                foreach (SharePayAccountModel item in payResponse.Data.SharePayAccounts)
                {
                    GetSharePayAccountForDDLModel model = new GetSharePayAccountForDDLModel()
                    {
                        MchId = item.MchId,
                        ShopId = item.ShopId,
                        AccountType = item.AccountType,
                        Name = item.Name
                    };
                    model.AccountTypeDesc = GetAccountTypeDesc(model.AccountType);
                    modelList.Add(model);
                }
                #endregion

            }
            catch (Exception es)
            {

            }
            return Result<List<GetSharePayAccountForDDLModel>>.Success(modelList);
        }

        /// <summary>
        /// 获取支付中心账号描述
        /// </summary>
        /// <param name="accountType">支付中心账号类型</param>
        /// <returns></returns>
        private string GetAccountTypeDesc(int accountType)
        {
            switch (accountType)
            {
                case 1:
                    return "商户";
                case 2:
                    return "商场";
                case 3:
                    return "猫酷平台";
                case 4:
                    return "个人";
                default:
                    return "其它";
            }
        }

        public void UpdateMallVirtulShopName(long shopID, string shopName, long updatorId, string updator)
        {
            if (string.IsNullOrWhiteSpace(shopName))
            {
                return;
            }
            ShopShowConfigRep.UpdateMany(x => x.ShopID == shopID, x => x.Set(t => t.ShopName, shopName)
            .Set(t => t.UpdaterTime, DateTime.Now)
            .Set(t => t.Updater, updator)
            .Set(t => t.UpdaterID, updatorId));
        }


        /// <summary>
        /// 根据楼层获取
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetShopListByFloor(long mallId, List<int> floors)
        {
            var filter = ShopShowConfigRepository.Filter.Eq(x => x.MallID, mallId);
            filter &= ShopShowConfigRepository.Filter.Where(x => x.FloorList != null && x.FloorList.Any(t => floors.Contains(t.FloorID)));
            var projection = ShopShowConfigRepository.Projection.Include(x => x.ShopID).Include(x => x.ShopName);
            var shops = ShopShowConfigRep.GetList(filter, projection);
            return shops;
        }

    }
}
