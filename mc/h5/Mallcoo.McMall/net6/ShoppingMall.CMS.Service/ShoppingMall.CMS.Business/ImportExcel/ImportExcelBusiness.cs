using MongoDB.Driver;
using ShoppingMall.Repository;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ImportExcel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class ImportExcelBusiness
    {
        #region GetInstance

        private static Lazy<ImportExcelBusiness> _instance = new Lazy<ImportExcelBusiness>(() => new ImportExcelBusiness());
        public static ImportExcelBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region init
        ImportDeliveryTaskRepository deliveryTaskRep
        {
            get { return RepositoryContainer.Resolve<ImportDeliveryTaskRepository>(); }
        }
        #endregion


        #region 批量发货导入相关

        /// <summary>
        /// 获取导入记录
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public PageResult<List<ImportDeliveryTask>> GetRecords(ImportDeliveryRecordsSearch search)
        {
            var result = new PageResult<List<ImportDeliveryTask>>();
            var filterList = new List<FilterDefinition<ImportDeliveryTask>>();
            if (search.GroupID > 0)
            {
                filterList.Add(ImportDeliveryTaskRepository.Filter.Where(x => x.GroupID == search.GroupID));
            }
            if (!string.IsNullOrEmpty(search.OrderNo))
            {
                filterList.Add(ImportDeliveryTaskRepository.Filter.Where(x => x.OrderNo.Contains(search.OrderNo)));
            }
            if (search.DeliveryStatus != 0)
            {
                filterList.Add(ImportDeliveryTaskRepository.Filter.Where(x => x.DeliveryStatus == search.DeliveryStatus));
            }
            if (search.StartTime.HasValue)
            {
                filterList.Add(ImportDeliveryTaskRepository.Filter.Where(x => x.CreateTime >= search.StartTime.Value));
            }
            if (search.EndTime.HasValue)
            {
                filterList.Add(ImportDeliveryTaskRepository.Filter.Where(x => x.CreateTime <= search.EndTime.Value));
            }
            filterList.Add(ImportDeliveryTaskRepository.Filter.Where(x => x.MallID == search.MallID));
            filterList.Add(ImportDeliveryTaskRepository.Filter.Where(x => x.ShopID == search.ShopID));

            var filter = ImportDeliveryTaskRepository.Filter.And(filterList);
            var sort = ImportDeliveryTaskRepository.Sort.Descending(r => r.CreateTime);
            result.Count = (int)deliveryTaskRep.Count(filter);
            result.Data = deliveryTaskRep.GetList(filter: filter, sort: sort, skip: (search.PageIndex - 1) * search.PageSize, limit: search.PageSize);
            return result;
        }


        /// <summary>
        /// 把excel中的数据导入表中
        /// </summary>
        /// <param name="fs"></param>
        /// <param name="fileExt"></param>
        /// <returns></returns>
        public Result ImportExcelData(Stream fs, string fileExt, long mallID, long shopID, long UID, string userName,long groupId=0)
        {
            var result = new Result();
            IWorkbook workbook;
            if (fileExt == ".xlsx") { workbook = new XSSFWorkbook(fs); }
            else if (fileExt == ".xls") { workbook = new HSSFWorkbook(fs); }
            else { workbook = null; }
            if (workbook == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "文件格式不正确";
                return result;
            }
            ISheet sheet = workbook.GetSheetAt(0);
            IRow header = sheet.GetRow(sheet.FirstRowNum);
            var list = new List<ImportDeliveryTask>();

            try
            {
                //数据
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {
                    ImportDeliveryTask dr = new ImportDeliveryTask();
                    dr.GroupID = groupId;
                    dr.OrderNo = sheet.GetRow(i).GetCell(0) == null ? "" : sheet.GetRow(i).GetCell(0).ToString();
                    dr.ExpressCompany = sheet.GetRow(i).GetCell(1) == null ? "" : sheet.GetRow(i).GetCell(1).ToString();
                    dr.ExpressNum = sheet.GetRow(i).GetCell(2) == null ? "" : sheet.GetRow(i).GetCell(2).ToString();
                    dr.UpdateTime = DateTime.Now;
                    dr.Creator = userName;
                    dr.CreatorId = UID;
                    dr.MallID = mallID;
                    dr.ShopID = shopID;
                    //订单号为空不保存
                    if (string.IsNullOrEmpty(dr.OrderNo))
                    {
                        continue;
                    }
                    if (string.IsNullOrEmpty(dr.OrderNo) && string.IsNullOrEmpty(dr.ExpressNum) && string.IsNullOrEmpty(dr.ExpressCompany))
                    {
                        continue;
                    }
                    if (string.IsNullOrEmpty(dr.OrderNo) || string.IsNullOrEmpty(dr.ExpressNum) || string.IsNullOrEmpty(dr.ExpressCompany))
                    {
                        dr.DeliveryStatus = Enum.DeliveryStatus.Fail;
                        dr.Message = "缺少必要数据";
                    }
                    //去除空格以及转成小写
                    dr.OrderNo = dr.OrderNo.Trim().ToLower();
                    list.Add(dr);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = "表数据解析错误";
            }

            if (list.Count > 0)
            {
                deliveryTaskRep.InsertBatch(list);
            }
            return result;
        }

        #endregion
    }
}
