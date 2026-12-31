using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.Repository;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ShoppingMall.CMS.Business.Utils;

namespace ShoppingMall.CMS.Business
{
    public class GroupOrderBusiness
    {
        #region GetInstance

        private static Lazy<GroupOrderBusiness> _instance = new Lazy<GroupOrderBusiness>(() => new GroupOrderBusiness());
        public static GroupOrderBusiness GetInstance => _instance.Value;
        private GroupOrderBusiness()
        { }
        #endregion

        #region repo


        GroupOrderRepository gOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();

        DownLoadTaskRepositoryAsync downLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        #endregion

        #region 拼团订单列表查询
        public Result<GroupOrderDomain> Search(GroupOrderSearch search, CMSUserSModel currentCMSUser, bool isExport = false)
        {
            Result<GroupOrderDomain> result = new Result<GroupOrderDomain>()
            {
                Data = new GroupOrderDomain()
            };

            var filter = GetSearchWhere(search);

            var sortBy = GroupOrderRepository.Sort.Descending(r => r.CreateTime);
            search.PageSize = search.PageSize <= 0 ? 10 : search.PageSize;
            int limit = search.PageSize;
            int skip = (search.PageIndex - 1) * search.PageSize;
            var gOrders = gOrderRep.GetList(filter, null, sortBy, limit, skip);

            if (gOrders.Count > 0)
            {
                #region 商场商户
                var orderGroupByMalls = gOrders.GroupBy(A => A.MallID).Select(A => new GetBatchShopsReqModel
                {
                    MallID = A.Key,
                    shopIds = A.Select(s => s.ShopID).Distinct().ToList()
                }).Distinct().ToList();

                result.Data.Shops.AddRange(MallShopBusiness.GetInstance.GetShopByDb(orderGroupByMalls));
                #endregion

            }
            foreach (var gOrder in gOrders)
            {
                gOrder.DesensitizeFilter(currentCMSUser, isExport: isExport);
            }
            result.Data.GroupOrders = gOrders;
            result.Data.OrderCount = gOrderRep.GetList(filter).Count;
            return result;
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        private FilterDefinition<GroupOrder> GetSearchWhere(GroupOrderSearch search)
        {
            var filterList = new List<FilterDefinition<GroupOrder>>();
            filterList.Add(GroupOrderRepository.Filter.Where(x => x.Status == Status.Normal));

            //if (search.GroupID > 0)
            //{
            //    filterList.Add(GroupOrderRepository.Filter.Where(r => r.GroupID == search.GroupID));
            //}
            if (search.MallID > 0)
            {
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.MallID == search.MallID));
            }
            //if (search.ShopID > 0 && search.GroupID == 0)
            //{
            //    filterList.Add(GroupOrderRepository.Filter.Where(r => r.ShopID == search.ShopID));
            //}
            if (!string.IsNullOrWhiteSpace(search.ProductName))
            {
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.ProductName.Contains(search.ProductName)));
            }

            if (!string.IsNullOrWhiteSpace(search.GroupActivityName))
            {
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.GAName.Contains(search.GroupActivityName)));
            }
            if (!string.IsNullOrWhiteSpace(search.GroupOrderNo))
            {
                search.GroupOrderNo = search.GroupOrderNo.Trim();
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.GroupOrderNo.Contains(search.GroupOrderNo)));
            }

            #region 开团时间

            if (search.CreateTimeStart.HasValue)
            {
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.CreateTime >= search.CreateTimeStart.Value));
            }
            if (search.CreateTimeEnd.HasValue)
            {
                var time = search.CreateTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.CreateTime <= time));
            }

            #endregion

            #region 成团时间

            if (search.CompleteTimeStart.HasValue)
            {
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.GroupOrderStatus == GroupOrderStatus.Success));
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.UpdateTime >= search.CompleteTimeStart.Value));
            }
            if (search.CompleteTimeEnd.HasValue)
            {
                var time = search.CompleteTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.GroupOrderStatus == GroupOrderStatus.Success));
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.UpdateTime <= time));
            }

            #endregion

            #region 团长信息

            if (!string.IsNullOrWhiteSpace(search.LeaderName))
            {
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.LeaderName.Contains(search.LeaderName)));
            }

            if (!string.IsNullOrWhiteSpace(search.LeaderMobile))
            {
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.LeaderMobile.Contains(search.LeaderMobile)));
            }

            if (search.IsParentDiscount > 0)
            {
                if (search.IsParentDiscount == 1)
                {
                    filterList.Add(GroupOrderRepository.Filter.Where(r => r.IsParentDiscount == true));
                }
                else if (search.IsParentDiscount == 2)
                {
                    filterList.Add(GroupOrderRepository.Filter.Where(r => r.IsParentDiscount == false));
                }
            }
            #endregion

            #region 拼团类型

            if (search.GAType.HasValue && search.GAType > 0)
            {
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.GAType == search.GAType));
            }

            #endregion

            #region 拼单状态

            if (search.GroupOrderStatus.HasValue && search.GroupOrderStatus > 0)
            {
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.GroupOrderStatus == search.GroupOrderStatus));
            }

            #endregion

            #region 完成类型

            if (search.CompleteType.HasValue && search.CompleteType > 0)
            {
                filterList.Add(GroupOrderRepository.Filter.Where(r => r.CompleteType == search.CompleteType));
            }

            #endregion

            var filter = GroupOrderRepository.Filter.And(filterList);
            return filter;
        }
        #endregion

        #region 拼团订单导出

        /// <summary>
        /// 拼团订单导出逻辑
        /// </summary>
        /// <param name="search"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> GOrderExport(GroupOrderSearch search, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();

            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.GOrderList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(search.MallID, search.ShopID, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, search);

            #region 获取需要导出的数量

            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/gorder/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";

            try
            {
                #region 获取需要导出的数据总数量

                var filter = GetSearchWhere(search);

                long totalCount = gOrderRep.Count(filter);

                if (totalCount <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "暂无数据，无法导出Excel";
                    await downLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                    return result;
                }

                #endregion

                //临时目录，导出完成后会删除
                string fileName = string.Empty;

                #region 按批次循环导出
                int batchCount = (int)totalCount / exportMaxCount + 1;

                for (int i = 0; i < batchCount; i++)
                {
                    fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                    search.PageIndex = i + 1;
                    search.PageSize = exportMaxCount;

                    var searchResult = this.Search(search, user, isExport: true);

                    if (searchResult.Code != CodeEnum.Success)
                    {
                        throw new Exception("获取拼团订单数据异常");
                    }

                    if (searchResult == null || searchResult.Data.OrderCount == 0)
                    {
                        continue;
                    }

                    GOrderToExcel(searchResult, tempFilePath, fileName);
                }
                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUpload(user.ID, tempFilePath, uploadUrl, uploadBaseKey, nowTime, "gorder");

                //将导出任务置为成功
                await downLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
                #endregion
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await downLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), downloadType);
                result.SetException(ex);
                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
                return result;
            }

            #endregion

            return result;
        }

        /// <summary>
        /// 拼团订单输出到Excel中
        /// </summary>
        /// <param name="result"></param>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        private void GOrderToExcel(Result<GroupOrderDomain> result, string path, string fileName, string tableName = "Sheet1")
        {
            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();

            #region 设置Excel表格标题
            IRow headerRow = worksheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("商场名称");
            headerRow.CreateCell(1).SetCellValue("商户名称");
            headerRow.CreateCell(2).SetCellValue("拼单编号");
            headerRow.CreateCell(3).SetCellValue("开团时间");
            headerRow.CreateCell(4).SetCellValue("成团时间");
            headerRow.CreateCell(5).SetCellValue("商品名称");
            headerRow.CreateCell(6).SetCellValue("团长用户名");
            headerRow.CreateCell(7).SetCellValue("团长手机号");
            headerRow.CreateCell(8).SetCellValue("成团所需人数");
            headerRow.CreateCell(9).SetCellValue("已参团人数");
            headerRow.CreateCell(10).SetCellValue("是否有团长价");
            headerRow.CreateCell(11).SetCellValue("拼团类型");
            headerRow.CreateCell(12).SetCellValue("成团方式");
            headerRow.CreateCell(13).SetCellValue("拼单状态");
            headerRow.CreateCell(14).SetCellValue("拼团活动名称");

            #endregion

            var index = 1;

            foreach (var gOrder in result.Data.GroupOrders)
            {
                var dataRow = worksheet.CreateRow(index);

                try
                {
                    var shop = result.Data.Shops.FirstOrDefault(A => A.ShopID == gOrder.ShopID && A.MallID == gOrder.MallID);
                    dataRow.CreateCell(0).SetCellValue(shop?.MallName);
                    dataRow.CreateCell(1).SetCellValue(shop?.ShopName);
                    dataRow.CreateCell(2).SetCellValue(gOrder.GroupOrderNo);
                    dataRow.CreateCell(3).SetCellValue(gOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataRow.CreateCell(4).SetCellValue(gOrder.GroupOrderStatus == GroupOrderStatus.Success ? gOrder.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss") : "");
                    dataRow.CreateCell(5).SetCellValue(gOrder.ProductName);
                    dataRow.CreateCell(6).SetCellValue(gOrder.LeaderName);
                    dataRow.CreateCell(7).SetCellValue(gOrder.LeaderMobile);
                    dataRow.CreateCell(8).SetCellValue(gOrder.Size);
                    dataRow.CreateCell(9).SetCellValue(gOrder.Size - gOrder.RemainCount);
                    dataRow.CreateCell(10).SetCellValue(gOrder.IsParentDiscount ? "是" : "否");
                    dataRow.CreateCell(11).SetCellValue(gOrder.GAType.GetDescription());
                    dataRow.CreateCell(12).SetCellValue(gOrder.GroupOrderStatus == GroupOrderStatus.Success ? gOrder.CompleteType.GetDescription() : "");
                    dataRow.CreateCell(13).SetCellValue(gOrder.GroupOrderStatus.GetDescription());
                    dataRow.CreateCell(14).SetCellValue(gOrder.GAName);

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


        public void UpdateGroupOrderStatus(long id)
        {
            gOrderRep.UpdateOne(x => x.ID == id, t => t.Set(x => x.GroupOrderStatus, GroupOrderStatus.OnGrouping));
        }

    }
}
