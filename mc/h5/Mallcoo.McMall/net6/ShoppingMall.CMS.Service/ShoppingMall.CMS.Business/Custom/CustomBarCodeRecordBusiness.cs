using MallCoo.Framework.MongoDB;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ShoppingMall.CMS.Business.Custom.BarCode;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 商品码 生成记录
    /// </summary>
    public class CustomBarCodeRecordBusiness
    {

        #region GetInstance

        private static Lazy<CustomBarCodeRecordBusiness> _instance = new Lazy<CustomBarCodeRecordBusiness>(() => new CustomBarCodeRecordBusiness());
        public static CustomBarCodeRecordBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 商品码 生成记录
        /// </summary>
        CustomBarCodeRecordRepository customBarCodeRecordRep => RepositoryContainer.Resolve<CustomBarCodeRecordRepository>();

        /// <summary>
        /// redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep
        {
            get { return RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>(); }
        }

        /// <summary>
        /// 单个批次最大流水
        /// </summary>
        private long MAX_COUNT = 9999;



        /// <summary>
        /// 获取当前批次剩余数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetNewestRecordDto> GetNewestRecord(GetNewestRecordRequest request)
        {
            var result = new Result<GetNewestRecordDto>();

            if (request.MallID < 1000 || request.ProductID <= 0 || string.IsNullOrEmpty(request.SkuID) || string.IsNullOrEmpty(request.Batch))
            {
                result.SetError("参数错误");
                return result;
            }
            result.Data = new GetNewestRecordDto();
            result.Data.RemainCount = customBarCodeRecordRep.Get(x => x.MallID == request.MallID && x.ProductID == request.ProductID && x.SkuID == request.SkuID && x.Batch == request.Batch, sortExp: x => x.CreateTime, sortType: SortType.Descending)?.RemainCount ?? MAX_COUNT;
            using (UnitOfWork work = new UnitOfWork())
            {
                result.Data.TotalCount = work.CustomProductBatchRep.Get(x => x.SkuID == request.SkuID && x.Batch == request.Batch)?.Total ?? 0;
            }

            return result;
        }


        /// <summary>
        /// 生成条形码
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result CreateBarCode(CreateCustomBarCodeRequest request, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID < 1000 || request.ProductID <= 0 || string.IsNullOrEmpty(request.SkuID)
                || string.IsNullOrEmpty(request.Batch) || string.IsNullOrEmpty(request.SkuCode)
                || string.IsNullOrEmpty(request.Brand) || request.Count <= 0 || string.IsNullOrEmpty(request.SerialNbrRange))
            {
                result.SetError("参数错误");
                return result;
            }
            Product product = null;
            ProductSpec sku = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(x => x.MallID == request.MallID && x.ID == request.ProductID);
                if (product == null)
                {
                    result.SetError("没有获取到指定商品");
                    return result;
                }
                sku = work.ProductSpec.Get(x => x.ProductID == product.ID && x.PropertyValueIds == request.SkuID);
                if (sku == null)
                {
                    result.SetError("没有获取到指定商品SKU信息");
                    return result;
                }
                if (string.IsNullOrWhiteSpace(sku.Code))
                {
                    result.SetError("当前SKU缺少编码");
                    return result;
                }
                request.SkuCode = sku.Code.Trim();


                //分布式锁
                bool locked = rep_Redis.LockeTake(request.SkuID + "_" + request.Batch, "CreateBarCode");
                if (!locked)
                {
                    result.Code = CodeEnum.Error;
                    result.SetException(new Exception("正在处理，请稍后"));
                    return result;
                }
                var record = customBarCodeRecordRep.Get(x => x.MallID == request.MallID && x.ProductID == request.ProductID && x.SkuID == request.SkuID && x.Batch == request.Batch, sortExp: x => x.CreateTime, sortType: SortType.Descending);
                if (record != null && record.RemainCount < request.Count)
                {
                    result.SetError("当前前批次数量不足");
                    rep_Redis.LockRelease(request.SkuID + "_" + request.Batch, "CreateBarCode");
                    return result;
                }
                //创建一条导出任务
                CustomBarCodeRecord barCodeRecord = GetRecord(request, product, sku, record?.RemainCount, user);

                string guid = Guid.NewGuid().ToString("N");
                string tempBarCordPath = AppDomain.CurrentDomain.BaseDirectory + DateTime.Now.ToString("yyyyMMdd") + "/" + guid + "/" + request.SerialNbrRange + "/";
                Result<List<Tuple<string, string>>> res = GetCreateBarCode(request, record?.RemainCount ?? MAX_COUNT, tempBarCordPath, barCodeRecord, record);
                if (res.Code != CodeEnum.Success)
                {
                    result.SetError(res.Message);
                    rep_Redis.LockRelease(request.SkuID + "_" + request.Batch, "CreateBarCode");
                    return result;
                }
                string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + DateTime.Now.ToString("yyyyMMdd") + "/" + guid + "/" + request.SerialNbrRange + "/";
                string fileName = string.Format("{0}.xlsx", $"{request.SkuCode}{request.Count}-{request.SerialNbrRange}");
                ExportBarCode(res.Data, tempFilePath, fileName, tempBarCordPath);

                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, DateTime.Now, "barcode");

                if (string.IsNullOrEmpty(downloadUrl))
                {
                    result.SetError("上传服务");
                    rep_Redis.LockRelease(request.SkuID + "_" + request.Batch, "CreateBarCode");
                    return result;
                }

                //添加记录 
                barCodeRecord.Url = downloadUrl;
                customBarCodeRecordRep.Insert(barCodeRecord);
                SaveBatchRecord(work, barCodeRecord, user);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
                rep_Redis.LockRelease(request.SkuID + "_" + request.Batch, "CreateBarCode");
                return result;
            }
        }

        /// <summary>
        /// 保存批次记录
        /// </summary>
        /// <param name="barCodeRecord"></param>
        /// <param name="user"></param>
        private void SaveBatchRecord(UnitOfWork work, CustomBarCodeRecord barCodeRecord, CMSUserSModel user)
        {
            var batch = work.CustomProductBatchRep.Get(x => x.Batch == barCodeRecord.Batch && x.SkuID == barCodeRecord.SkuID);
            if (batch != null)
            {
                work.CustomProductBatchRep.UpdateTotal(batch.ID, barCodeRecord.Count);
                return;
            }
            long.TryParse(barCodeRecord.SkuID.Split(',')[0], out long wineBodyId);
            var isOver = work.CustomProductBatchRep.Count(x => x.Batch == barCodeRecord.Batch && x.WineBodyID == wineBodyId && x.SaleOver) > 0;
            batch = new CustomProductBatch(barCodeRecord.MallID, barCodeRecord.ShopID, barCodeRecord.ProductID, barCodeRecord.SkuID, barCodeRecord.Count, barCodeRecord.Batch);
            batch.SaleOver = isOver;
            work.CustomProductBatchRep.Insert(batch);
            work.Save();
        }

        /// <summary>
        /// 实体组装
        /// </summary>
        /// <param name="request"></param>
        /// <param name="product"></param>
        /// <param name="remainCount"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private CustomBarCodeRecord GetRecord(CreateCustomBarCodeRequest request, Product product, ProductSpec sku, long? remainCount, CMSUserSModel user)
        {
            CustomBarCodeRecord entity = new CustomBarCodeRecord();
            entity.MallID = product.MallID;
            entity.ShopID = product.ShopID;
            entity.ProductID = product.ID;
            entity.SkuCode = request.SkuCode;
            entity.SkuID = request.SkuID;
            entity.SkuName = sku.PropertyValueNames;
            entity.SerialNbrRange = request.SerialNbrRange;
            entity.Batch = request.Batch;
            entity.Count = request.Count;
            entity.RemainCount = (remainCount ?? MAX_COUNT) - request.Count;
            entity.CreateTime = DateTime.Now;
            entity.UpdateTime = DateTime.Now;
            entity.Creator = user.NickName;
            entity.CreatorID = user.ID;
            entity.Updator = user.NickName;
            entity.UpdatorID = user.ID;
            return entity;
        }

        /// <summary>
        /// 导出excel 
        /// </summary>
        /// <param name="barCodeList"></param>
        /// <param name="path"></param>
        /// <param name="excelName"></param>
        /// <param name="tempBarCordPath"></param>
        private void ExportBarCode(List<Tuple<string, string>> barCodeList, string path, string excelName, string tempBarCordPath)
        {
            var workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();
            int headCel = 0;
            IRow headerRow = worksheet.CreateRow(0);
            #region 设置标题
            headerRow.CreateCell(headCel).SetCellValue("序号");
            headerRow.CreateCell(++headCel).SetCellValue("条形码编号");
            //headerRow.CreateCell(++headCel).SetCellValue("条形码");
            #endregion
            var index = 1;
            ICellStyle cellStyle = workbook.CreateCellStyle();
            cellStyle.Alignment = HorizontalAlignment.Center;
            cellStyle.VerticalAlignment = VerticalAlignment.Center;
            foreach (var item in barCodeList)
            {
                string fileName = $"{tempBarCordPath}{item.Item2}.png";
                var dataRow = worksheet.CreateRow(index);
                //dataRow.Height = 50 * 50;
                dataRow.CreateCell(0).SetCellValue(index.ToString());
                dataRow.CreateCell(1).SetCellValue(item.Item1);
                var cellfirst = worksheet.GetRow(index).GetCell(0);
                cellfirst.CellStyle = cellStyle;
                var cell = worksheet.GetRow(index).GetCell(1);
                cell.CellStyle = cellStyle;

                //XSSFDrawing patriarch = (XSSFDrawing)worksheet.CreateDrawingPatriarch();
                //byte[] bytes1 = System.IO.File.ReadAllBytes(fileName);
                //int pictureIdx = workbook.AddPicture(bytes1, PictureType.PNG);
                //XSSFClientAnchor anchor = (XSSFClientAnchor)patriarch.CreateAnchor(3000, 3000, 1020 * 100000, 255 * 100000, 2, index, 2, index);
                //XSSFPicture pict = (XSSFPicture)patriarch.CreatePicture(anchor, pictureIdx);
                index++;
            }
            //worksheet.SetColumnWidth(2, 80 * 256);
            //worksheet.SetColumnWidth(1, 20 * 256);

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            using (Stream fileStream = File.Create(path + excelName))
            {
                workbook.Write(fileStream);
            }
        }

        /// <summary>
        /// 生成条形码
        /// </summary>
        /// <param name="request"></param>
        /// <param name="remainCount"></param>
        /// <returns></returns>
        private Result<List<Tuple<string, string>>> GetCreateBarCode(CreateCustomBarCodeRequest request, long remainCount, string tempPath, CustomBarCodeRecord barCodeRecord, CustomBarCodeRecord lastRecord)
        {
            var result = new Result<List<Tuple<string, string>>>();
            long start = MAX_COUNT - remainCount + 1;
            long end = start + request.Count - 1;
            if (lastRecord != null && start < lastRecord.EndNbr)
            {
                result.SetError("当前生成编号区间有重叠，请确认后重试");
                return result;
            }
            barCodeRecord.StartNbr = start;
            barCodeRecord.EndNbr = end;
            string startCount = start.ToString("0000");
            string endCount = end.ToString("0000");
            string prefix = request.SkuCode.Substring(0, 4) + request.Batch;
            var searialNbrRange = $"{request.Brand}{prefix}{startCount}-{request.Brand}{prefix}{endCount}";
            if (request.SerialNbrRange != searialNbrRange)
            {
                result.SetError("当前生成编号区间已被生成，请刷新后再试");
                return result;
            }
            List<Tuple<string, string>> barCodeList = new List<Tuple<string, string>>();
            //Font font = SetFont(20);
            for (long i = start; i <= end; i++)
            {
                string barCode = $"{request.Brand}{prefix}{i.ToString("0000")}";
                barCodeList.Add(new Tuple<string, string>(barCode, barCode));
                //GetBarCode(barCode, tempPath, font);
            }
            result.Data = barCodeList;
            return result;
        }

        /// <summary>
        /// 生成条形码图片
        /// </summary>
        /// <param name="barcodeData"></param>
        /// <param name="i"></param>
        private void GetBarCode(string barcodeData, string tempFilePath, Font font)
        {
            Code128 code128 = new Code128();
            code128.Height = 100;
            code128.Magnify = 1;
            //code128.ValueFont = new Font("宋体", 20);
            code128.ValueFont = font;
            var bmCode128 = code128.GetCodeImage(barcodeData, Code128.Encode.Code128A);

            if (!Directory.Exists(tempFilePath))
            {
                Directory.CreateDirectory(tempFilePath);
            }
            bmCode128.Save($"{tempFilePath}{barcodeData}.png");
        }

        /// <summary>
        /// 设置指定字体
        /// </summary>
        /// <param name="fontSize"></param>
        /// <returns></returns>
        private Font SetFont(int fontSize)
        {
            //路径
            string path = AppDomain.CurrentDomain.BaseDirectory + "/Content/font/思源宋体-Regular.otf";
            //读取字体文件
            PrivateFontCollection pfc = new PrivateFontCollection();
            pfc.AddFontFile(path);
            //实例化字体
            return new Font(pfc.Families[0], fontSize);

        }


        /// <summary>
        /// 获取导出记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<CustomBarCodeRecord>> GetList(GetBarCodeRecordRequest request)
        {
            var result = new PageResult<List<CustomBarCodeRecord>>();
            result.Data = new List<CustomBarCodeRecord>();
            var filter = CustomBarCodeRecordRepository.Filter.Where(x => x.MallID == request.MallID);
            if (!string.IsNullOrWhiteSpace(request.SkuID))
            {
                filter = CustomBarCodeRecordRepository.Filter.And(filter, CustomBarCodeRecordRepository.Filter.Where(x => x.SkuID == request.SkuID));
            }

            if (!string.IsNullOrWhiteSpace(request.Batch))
            {
                filter = CustomBarCodeRecordRepository.Filter.And(filter, CustomBarCodeRecordRepository.Filter.Where(x => x.Batch == request.Batch));
            }

            var project = CustomBarCodeRecordRepository.Projection.Exclude(x => x.UpdateTime)
                .Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.CreatorID)
                .Exclude(x => x.RemainCount).Exclude(x => x.SkuID);

            var sort = CustomBarCodeRecordRepository.Sort.Descending(x => x.CreateTime);
            result.Count = (int)customBarCodeRecordRep.Count(filter);
            result.Data = customBarCodeRecordRep.GetList(filter: filter, projection: project, sort: sort, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);

            return result;


        }

        public Result<CustomBarCodeRecord> GetOne(long id, long mallId)
        {
            var result = new Result<CustomBarCodeRecord>();
            result.Data = customBarCodeRecordRep.Get(x => x.ID == id && x.MallID == mallId);

            return result;
        }


        /// <summary>
        /// 获取商品批次信息
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<List<GetProductBatchDto>> GetProductBatch(long productId, long mallId)
        {
            var result = new Result<List<GetProductBatchDto>>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = from a in work.CustomProductBatchRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                            join b in work.ProductSpec.GetReadOnlyDbSet()
                            on a.SkuID equals b.PropertyValueIds
                            where a.MallID == mallId && a.ProductID == productId
                            select new GetProductBatchDto
                            {
                                Batch = a.Batch,
                                Sku = b.PropertyValueNames,
                                SkuID = b.Code,
                                Total = a.Total,
                                PropertyValueIds = b.PropertyValueIds,
                            };
                result.Data = query.OrderBy(x => x.SkuID).ThenBy(x => x.Batch).ToList();
                var dict = new Dictionary<string, Tuple<decimal, decimal>>();
                foreach (var item in result.Data)
                {
                    long.TryParse(item.PropertyValueIds.Split(',')[0], out long wineBodyId);
                    item.WineBodyID = wineBodyId;
                    if (dict.ContainsKey($"{wineBodyId}_{item.Batch}"))
                    {
                        item.DepositRate = dict[$"{wineBodyId}_{item.Batch}"].Item1;
                        item.GuidePrice = dict[$"{wineBodyId}_{item.Batch}"].Item2;
                        continue;
                    }
                    var tup = GetGuidPriceAndDepositRate(work,wineBodyId, item.Batch);
                    item.DepositRate = tup.Item1;
                    item.GuidePrice = tup.Item2;
                    dict.Add($"{wineBodyId}_{item.Batch}", tup);
                }
            }
            
            result.Data = (from a in result.Data
                           group a by new { a.WineBodyID ,a.Batch} into gp
                           select new GetProductBatchDto
                           {
                               WineBodyID = gp.Key.WineBodyID,
                               Batch=gp.Key.Batch,
                               DepositRate = gp.FirstOrDefault().DepositRate,
                               GuidePrice = gp.FirstOrDefault().GuidePrice,
                               BatchList = gp.ToList()
                           }).ToList();
            return result;
        }

        #region 刷数据
        /// <summary>
        /// 删除指定批次
        /// </summary>
        /// <param name="id"></param>
        /// <param name="batch"></param>
        public void DeleteBatch(long id, string batch = "000")
        {
            var record = customBarCodeRecordRep.Get(x => x.ID == id && x.Batch == batch);
            if (record == null) { return; }
            customBarCodeRecordRep.DeleteOne(x => x.ID == id);
            using (UnitOfWork work = new UnitOfWork())
            {
                var info = work.CustomProductBatchRep.Get(x => x.SkuID == record.SkuID && x.Batch == record.Batch);
                if (info != null)
                {
                    work.CustomProductBatchRep.Delete(info);
                }
                work.Save();
            }
        }

        public void DeleteProductBatch(long id)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var info = work.CustomProductBatchRep.Get(x => x.ID == id);
                if (info != null)
                {
                    work.CustomProductBatchRep.Delete(info);
                }
                work.Save();
            }
        }

        public void UpdateBarCodeRecod(long id, int addcount, string serialNbrRange)
        {
            //customBarCodeRecordRep.UpdateOne(x => x.ID == id, x => x.Inc(t => t.Count, addcount).Inc(t => t.RemainCount, -addcount).Set(t => t.SerialNbrRange, serialNbrRange));
            customBarCodeRecordRep.UpdateOne(x => x.ID == id, x => x.Inc(t => t.EndNbr, addcount));
        }


        #endregion


        /// <summary>
        /// 获取前一日存酒率与指导价
        /// </summary>
        /// <param name="wineBodyId">酒体ID</param>
        /// <param name="batch"></param>
        /// <returns></returns>
        public Tuple<decimal, decimal> GetGuidPriceAndDepositRate(UnitOfWork work, long wineBodyId, string batch)
        {
            string dateStr = DateTime.Now.AddDays(-1).ToString("yyyyMMdd");
            var batchQty = work.CustomProductBatchRep.GetList(x => x.WineBodyID == wineBodyId && x.Batch == batch).Sum(t => t.Total);
            var skuPriceDailys = work.SkuPriceDailyRep.GetList(x => x.WineBodyID == wineBodyId && x.Batch == batch && x.DateStr == dateStr).ToList();
            var saleQty = skuPriceDailys.Sum(t => (int?)t.SaleQty) ?? 0;
            if (saleQty > batchQty)
            {
                saleQty = (int)batchQty;
            }
            var depositQty = skuPriceDailys.Sum(t => (int?)t.DepositQty) ?? 0;
            var depositRate = BatchHelper.GetDepositRate(saleQty, depositQty);
            var batchOver = skuPriceDailys.Exists(x => x.SalePrice != x.GuidePrice);
            var guidePrice = BatchHelper.GetGuidePrice(batchOver, skuPriceDailys.FirstOrDefault()?.SalePrice??0, depositRate);
            return new Tuple<decimal, decimal>(depositRate, guidePrice);
        }

    }
}
