using ICSharpCode.SharpZipLib.Zip;
using MallCoo.Framework.MongoDB;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using Nest;
using Newtonsoft.Json;
using NLog.Layouts;
using NPOI.OpenXml4Net.OPC.Internal;
using NPOI.SS.UserModel;
using NPOI.XSSF.Streaming;
using System.Data;
using System.Text.RegularExpressions;
namespace Mc.Park.OrderExportService
{
    public class OrderExportService
    {
        private OrderExportTaskLogRepo orderExportTaskLogRepo = RepositoryContainer.Resolve<OrderExportTaskLogRepo>();
        private OrderExportTaskRepo orderExportTaskRepo = RepositoryContainer.Resolve<OrderExportTaskRepo>();
        private static string UploadBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UploadBasePath"];
        private List<BsonDocument> GetDataFormDB(string taskId, string conStr, string dbName, string colName, string filterStr, string sorterStr, BsonDocument projection, string beginId = "", string skipExp = "{$gt:{0}}", int limit = 10000)
        {
            try
            {
                var filter = BsonDocument.Parse(filterStr);
                var sorter = BsonDocument.Parse(sorterStr);

                var client = new MongoClient(conStr);

                var databaseSettings = new MongoDatabaseSettings();
                databaseSettings.ReadPreference = ReadPreference.SecondaryPreferred;
                var database = client.GetDatabase(dbName, databaseSettings);

                var collectionSettings = new MongoCollectionSettings();
                collectionSettings.ReadPreference = ReadPreference.SecondaryPreferred;
                var collection = database.GetCollection<BsonDocument>(colName, collectionSettings);

                if (!string.IsNullOrWhiteSpace(beginId))
                {
                    if (filter.Contains("_id")) filter.Remove("_id");
                    filter.Add(new BsonElement("_id", BsonDocument.Parse(string.Format(skipExp, beginId))));
                }

                var query = collection.Find(new QueryDocument(filter));
                query.Sort(new SortByDocument(sorter));
                query.Project(projection);
                query.Limit(limit > 100000 ? 100000 : limit);

                return query.ToList();
            }
            catch (Exception ex)
            {
                orderExportTaskLogRepo.InsertAsync(new OrderExportTaskLog(taskId, ex.ToString()));
                return new List<BsonDocument>();
            }
        }
        private readonly ILogger _logger = RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<OrderExportService>();

        public async Task HandleExport()
        {
            // 先通过DatabaseName 来处理电影订单导出 && n.DatabaseName == "SP_Cinema"
            DateTime startTime = DateTime.Now.AddDays(-7);
            var exportList = await orderExportTaskRepo.GetListAsync(n => n.ExportStatus == Enum.ExportStatus.PrepareExport && n.CreateTime >= startTime
            , null, n => n.CreateTime, SortType.Descending, 10, 0);
            exportList.ForEach(async task =>
            {
                try
                {
                    await orderExportTaskLogRepo.InsertAsync(new OrderExportTaskLog(task.ID, string.Format("ID为{0}的导出任务正在导出中", task.ID)));
                    // 更新导出状态
                    var model = await orderExportTaskRepo.FindOneAndUpdateAsync(x => x.ID == task.ID && x.ExportStatus == Enum.ExportStatus.PrepareExport, u => u.Set(x => x.ExportStatus, Enum.ExportStatus.Exporting).Set(x => x.StartTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    if (model != null)
                    {
                        await ExcuteExportTask(task);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message);
                }
            });
        }

        private async Task ExcuteExportTask(Entity.OrderExportTask task)
        {
            try
            {
                DateTime nowTime = DateTime.Now;
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, task.BusinessName,
                    nowTime.Year.ToString(), nowTime.Month.ToString(), nowTime.Day.ToString(), nowTime.ToString("HH_mm_ss_fff"), (task.UserID == -1 ? "anonymous" : task.UserID.ToString()));
                string pathFile = Path.Combine(path, "TempFile");
                if (!Directory.Exists(pathFile)) Directory.CreateDirectory(pathFile);

                string beginId = string.Empty;
                var projection = new BsonDocument();
                task.Fields.ForEach(x => projection.Add(new BsonElement(x, 1)));
                var data = GetDataFormDB(task.ID, task.ConnectionString, task.DatabaseName, task.CollectionName, task.Filter, task.Sorter, projection, beginId, task.SkipExp, task.limit);
                //var hsw = new HSSFWorkbook();
                #region 是否有敏感权限点，没有敏感权限点就隐藏手机号
                if (task.IsSensitive == false)
                {
                    if (task.CollectionName == "ParkFeeOrder")
                    {
                        data.ForEach(x =>
                        {
                            task.Fields.ForEach(y =>
                            {
                                var names = y.Split('.');
                                if (names[0] == "MemberInfo")
                                {
                                    if (names[1] == "Mobile")
                                        x[names[0]][names[1]] = Regex.Replace(x[names[0]][names[1]].ToString(), "(\\d{3})\\d{4}(\\d{4})", "$1****$2");
                                }
                            });
                        });
                    }
                }
                #endregion
                int i = 0;
                do
                {
                    GenerateExcelFile(task.CollectionName, task.Fields, task.DisplayFieldNames, data, string.Concat(pathFile, "/", string.Format("{0}{2}({1}).xlsx", task.CollectionName, i + 1, task.FirstRangeTime)), task.Extensions);
                    i++;
                    if (data.Count > 0)
                    {
                        beginId = data.Last()["_id"].ToString();
                        data = GetDataFormDB(task.ID, task.ConnectionString, task.DatabaseName, task.CollectionName, task.Filter, task.Sorter, projection, beginId, task.SkipExp, task.limit);
                    }
                } while (data.Count > 0);

                //如果需要导出两张表，则循环第二次
                if (task.IsHasTwoCollection && !string.IsNullOrEmpty(task.SecondCollectionName))
                {
                    beginId = "";
                    data = GetDataFormDB(task.ID, task.ConnectionString, task.DatabaseName, task.SecondCollectionName, task.SecondFilter, task.Sorter, projection, beginId, task.SkipExp, task.limit);
                    do
                    {
                        GenerateExcelFile(task.CollectionName, task.Fields, task.DisplayFieldNames, data, string.Concat(pathFile, "/", string.Format("{0}{2}({1}).xlsx", task.SecondCollectionName, i + 1, task.SecondRangeTime)), task.Extensions);
                        i++;

                        beginId = data.Last()["_id"].ToString();
                        data = GetDataFormDB(task.ID, task.ConnectionString, task.DatabaseName, task.SecondCollectionName, task.SecondFilter, task.Sorter, projection, beginId, task.SkipExp, task.limit);

                    } while (data.Count > 0);
                }

                var zipFile = YasuoFiles(path, pathFile);
                var zipName = Path.GetFileName(zipFile);
                string fileKey = "ParkFeeOrderExport/" + task.MallID;
                //_logger.LogError("zipFile:" + zipFile);
                //Tuple<string, string> uploadResult = PubUtil.UpLoadFilesToOSS(UploadBasePath, fileKey, zipFile);
                var uploadResult = MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(UploadBasePath, fileKey, zipFile, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
                //删除临时目录
                Directory.Delete(path, true);
                if (!string.IsNullOrEmpty(uploadResult.Item1))
                {
                    _logger.LogError(uploadResult.Item1);
                    throw new Exception(uploadResult.Item1);
                }

                if (string.IsNullOrEmpty(uploadResult.Item2))
                {
                    _logger.LogError("uploadResult.Item2 is empty!uploadResult" + Newtonsoft.Json.JsonConvert.SerializeObject(uploadResult));
                }

                // 更新导出状态
                await orderExportTaskRepo.FindOneAndUpdateAsync(x => x.ID == task.ID, u => u.Set(x => x.ExportStatus, Enum.ExportStatus.ExportedSuccess).Set(x => x.FileName, zipName).Set(x => x.EndTime, DateTime.Now).Set(x => x.DownLoadUrl, uploadResult.Item2), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                await orderExportTaskLogRepo.InsertAsync(new OrderExportTaskLog(task.ID, ex.ToString()));
                await orderExportTaskRepo.FindOneAndUpdateAsync(x => x.ID == task.ID, u => u.Set(x => x.ExportStatus, Enum.ExportStatus.ExportedFail).Set(x => x.EndTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            }
        }
        /// <summary>
        /// 生成Excel文件
        /// </summary>
        /// <param name="collectionName"></param>
        /// <param name="FieldNames"></param>
        /// <param name="DisplayFieldNames"></param>
        /// <param name="data"></param>
        /// <param name="fileName"></param>
        private void GenerateExcelFile(string collectionName, List<string> FieldNames, List<string> DisplayFieldNames, List<BsonDocument> data, string fileName, List<Entity.Extension> extensions)
        {

            DataTable dt = new DataTable();
            Dictionary<string, DataTable> dic = new Dictionary<string, DataTable>();
            FieldNames.ForEach(x =>
            {
                try
                {
                    if (DisplayFieldNames[FieldNames.IndexOf(x)].IndexOf("（分）") > -1 || DisplayFieldNames[FieldNames.IndexOf(x)].IndexOf("（分钟）") > -1)
                    {
                        dt.Columns.Add(DisplayFieldNames[FieldNames.IndexOf(x)].Replace("（分）", "（元）"), typeof(double));
                    }
                    else if (DisplayFieldNames[FieldNames.IndexOf(x)].IndexOf("积分") > -1)
                    {
                        dt.Columns.Add(DisplayFieldNames[FieldNames.IndexOf(x)].Replace("（分）", "（元）"), typeof(long));
                    }
                    else
                    {
                        dt.Columns.Add(DisplayFieldNames[FieldNames.IndexOf(x)].Replace("（分）", "（元）"));
                    }
                }
                catch (Exception ex)
                {
                    if (DisplayFieldNames[FieldNames.IndexOf(x)].IndexOf("（分）") > -1 || DisplayFieldNames[FieldNames.IndexOf(x)].IndexOf("（分钟）") > -1)
                    {
                        dt.Columns.Add(DisplayFieldNames[FieldNames.IndexOf(x)].Replace("（分）", "（元）") + FieldNames.IndexOf(x), typeof(double));
                    }
                    else if (DisplayFieldNames[FieldNames.IndexOf(x)].IndexOf("积分") > -1)
                    {
                        dt.Columns.Add(DisplayFieldNames[FieldNames.IndexOf(x)].Replace("（分）", "（元）") + FieldNames.IndexOf(x), typeof(long));
                    }
                    else
                    {
                        dt.Columns.Add(DisplayFieldNames[FieldNames.IndexOf(x)].Replace("（分）", "（元）") + FieldNames.IndexOf(x));
                    }
                }
            });

            data.ForEach(x =>
            {
                DataRow dr = dt.NewRow();
                FieldNames.ForEach(y =>
                {

                    try
                    {
                        BsonValue bsonValue;
                        var names = y.Split('.');
                        switch (names.Length)
                        {
                            case 2:
                                bsonValue = x[names[0]][names[1]];
                                break;
                            case 3:
                                bsonValue = x[names[0]][names[1]][names[2]];
                                break;
                            case 4:
                                bsonValue = x[names[0]][names[1]][names[2]][names[3]];
                                break;
                            default:
                                bsonValue = x[y];
                                break;
                        }

                        var value = bsonValue.ToString();
                        switch (bsonValue.BsonType)
                        {
                            case BsonType.Null:
                            case BsonType.Undefined:
                                if (DisplayFieldNames[FieldNames.IndexOf(y)].IndexOf("（分）") > -1 || DisplayFieldNames[FieldNames.IndexOf(y)].IndexOf("（分钟）") > -1 || DisplayFieldNames[FieldNames.IndexOf(y)].IndexOf("积分") > -1)
                                {
                                    dr[FieldNames.IndexOf(y)] = "0";
                                }
                                else
                                {
                                    dr[FieldNames.IndexOf(y)] = "";
                                }
                                break;
                            case BsonType.DateTime:
                                dr[FieldNames.IndexOf(y)] = DateTime.Parse(value).ToString("yyyy-MM-dd HH:mm:ss");

                                break;
                            default:
                                var extension = extensions.Where(e => e.Field == y).FirstOrDefault();
                                if (extension != null)
                                {
                                    //相减
                                    if (extension.FieldDict.StartsWith("Minus|"))
                                    {
                                        var fieldArr = extension.FieldDict.Split('|', '-');
                                        decimal val = 0.0m;
                                        for (int i = 2; i < fieldArr.Length; i++)
                                        {
                                            val += decimal.Parse(x[fieldArr[i]].ToString());
                                        }
                                        var val1 = (double)(decimal.Parse(x[fieldArr[1]].ToString()) - val);
                                        if (DisplayFieldNames[FieldNames.IndexOf(y)].IndexOf("（分）") > -1)
                                        {
                                            val1 = val1 / 100.0;
                                        }
                                        dr[FieldNames.IndexOf(y)] = val1;
                                    }
                                    else if (extension.FieldDict.StartsWith("Plus|"))  //相加
                                    {
                                        var fieldArr = extension.FieldDict.Split('|', '+');
                                        decimal val = 0.0m;
                                        for (int i = 2; i < fieldArr.Length; i++)
                                        {
                                            val += decimal.Parse(x[fieldArr[i]].ToString());
                                        }
                                        var val1 = (double)(decimal.Parse(x[fieldArr[1]].ToString()) + val);
                                        if (DisplayFieldNames[FieldNames.IndexOf(y)].IndexOf("（分）") > -1)
                                        {
                                            val1 = val1 / 100.0;
                                        }
                                        dr[FieldNames.IndexOf(y)] = val1;
                                    }
                                    else
                                    {
                                        var fieldDic = JsonConvert.DeserializeObject<Dictionary<string, string>>(extension.FieldDict);
                                        dr[FieldNames.IndexOf(y)] = fieldDic.ContainsKey(value) ? fieldDic[value] : value;
                                    }
                                }
                                else
                                {
                                    if (DisplayFieldNames[FieldNames.IndexOf(y)].IndexOf("（分）") > -1)
                                    {
                                        dr[FieldNames.IndexOf(y)] = (double)(decimal.Parse(value) / (decimal)100.0);
                                    }
                                    else
                                    {
                                        SetCellValue(dr, bsonValue, FieldNames.IndexOf(y));
                                    }
                                }
                                break;
                        }
                        //}
                    }
                    catch (Exception)
                    {
                        if (DisplayFieldNames[FieldNames.IndexOf(y)].IndexOf("（分）") > -1 || DisplayFieldNames[FieldNames.IndexOf(y)].IndexOf("（分钟）") > -1 || DisplayFieldNames[FieldNames.IndexOf(y)].IndexOf("积分") > -1)
                        {
                            dr[FieldNames.IndexOf(y)] = "0";
                        }
                        else
                        {
                            dr[FieldNames.IndexOf(y)] = "";
                        }
                    }
                });

                dt.Rows.Add(dr);
            });


            // 写入到文件 

            dic.Add(collectionName, dt);
            //ExcelHelper.ExportExcel(dt, pathFile, fileName.Replace(pathFile, ""));
            //ExportExcel_SXSSFWB(dt, pathFile, fileName.Replace(pathFile, "").Trim('\\'));
            ExportExcel_SXSSFWB(dic, fileName);
        }

        public static void ExportExcel_SXSSFWB(Dictionary<string, DataTable> dic_dt, string filePath)
        {
            if (dic_dt == null || dic_dt.Count == 0 || string.IsNullOrEmpty(filePath))
            {
                return;
            }

            string directoryName = Path.GetDirectoryName(filePath);
            SXSSFWorkbook sXSSFWorkbook = new SXSSFWorkbook();
            foreach (KeyValuePair<string, DataTable> item in dic_dt)
            {
                ISheet sheet = sXSSFWorkbook.CreateSheet(item.Key);
                IRow row = sheet.CreateRow(0);
                foreach (DataColumn column in item.Value.Columns)
                {
                    ICell cell = row.CreateCell(column.Ordinal);
                    cell.SetCellValue(column.Caption);
                }

                int num = 1;
                foreach (DataRow row3 in item.Value.Rows)
                {
                    IRow row2 = sheet.CreateRow(num);
                    foreach (DataColumn column2 in item.Value.Columns)
                    {
                        ICell cell2 = row2.CreateCell(column2.Ordinal);
                        if (column2.DataType == typeof(double) || column2.DataType == typeof(long) || column2.DataType == typeof(decimal))
                        {
                            if (double.TryParse(row3[column2].ToString(), out var result))
                            {
                                cell2.SetCellValue(result);
                            }
                            else
                            {
                                cell2.SetCellValue((row3[column2] == null) ? "" : row3[column2].ToString());
                            }
                        }
                        else if (column2.DataType == typeof(int))
                        {
                            if (int.TryParse(row3[column2].ToString(), out var result2))
                            {
                                cell2.SetCellValue(result2);
                            }
                            else
                            {
                                cell2.SetCellValue((row3[column2] == null) ? "" : row3[column2].ToString());
                            }
                        }
                        else
                        {
                            cell2.SetCellValue((row3[column2] == null) ? "" : row3[column2].ToString());
                        }
                    }

                    num++;
                }
            }

            if (!Directory.Exists(directoryName))
            {
                Directory.CreateDirectory(directoryName);
            }

            FileStream fileStream = new FileStream(filePath, FileMode.OpenOrCreate);
            sXSSFWorkbook.Write(fileStream);
            fileStream.Close();
            sXSSFWorkbook.Dispose();
        }


        public static void ExportExcel_SXSSFWB(DataTable dataTable, string path, string fileName, string tableName = "Sheet1")
        {
            if (dataTable == null || dataTable.Rows.Count == 0 || string.IsNullOrEmpty(path))
            {
                return;
            }

            SXSSFWorkbook sXSSFWorkbook = new SXSSFWorkbook();
            ISheet sheet = sXSSFWorkbook.CreateSheet(tableName);
            IRow row = sheet.CreateRow(0);
            foreach (DataColumn column in dataTable.Columns)
            {
                ICell cell = row.CreateCell(column.Ordinal);
                cell.SetCellValue(column.Caption);
            }

            int num = 1;
            foreach (DataRow row3 in dataTable.Rows)
            {
                IRow row2 = sheet.CreateRow(num);
                foreach (DataColumn column2 in dataTable.Columns)
                {
                    ICell cell2 = row2.CreateCell(column2.Ordinal);
                    if (column2.DataType == typeof(double) || column2.DataType == typeof(long) || column2.DataType == typeof(decimal))
                    {
                        if (double.TryParse(row3[column2].ToString(), out var result))
                        {
                            cell2.SetCellValue(result);
                        }
                        else
                        {
                            cell2.SetCellValue((row3[column2] == null) ? "" : row3[column2].ToString());
                        }
                    }
                    else if (column2.DataType == typeof(int))
                    {
                        if (int.TryParse(row3[column2].ToString(), out var result2))
                        {
                            cell2.SetCellValue(result2);
                        }
                        else
                        {
                            cell2.SetCellValue((row3[column2] == null) ? "" : row3[column2].ToString());
                        }
                    }
                    else
                    {
                        cell2.SetCellValue((row3[column2] == null) ? "" : row3[column2].ToString());
                    }
                }

                num++;
            }

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            FileStream fileStream = new FileStream(path.TrimEnd('\\') + "\\" + fileName, FileMode.OpenOrCreate);
            sXSSFWorkbook.Write(fileStream);
            fileStream.Close();
            sXSSFWorkbook.Dispose();
        }

        private void SetCellValue(DataRow dr, BsonValue value, int FieldNames)
        {
            switch (value.BsonType)
            {
                case BsonType.Double:
                    dr[FieldNames] = double.Parse(value.ToString());
                    break;
                case BsonType.Int32:
                    dr[FieldNames] = int.Parse(value.ToString());
                    break;
                case BsonType.Int64:
                    dr[FieldNames] = long.Parse(value.ToString());
                    break;
                case BsonType.Boolean:
                    dr[FieldNames] = bool.Parse(value.ToString());
                    break;
                default:
                    dr[FieldNames] = value.ToString();
                    break;
            }
        }
        private string YasuoFiles(string pathFile, string zipFileDir)
        {
            string timeStr = DateTime.Now.ToString("yyyyMMddHHmmssffffff");
            string zipFile = string.Concat(pathFile, Path.AltDirectorySeparatorChar, timeStr, ".zip");

            //FastZip fz = new FastZip();
            //fz.CreateEmptyDirectories = true;
            //fz.CreateZip(zipFile, zipFileDir, true, "");

            if (!System.IO.Directory.Exists(pathFile))
            {
                Directory.CreateDirectory(pathFile);
            }
            string saveDirectory = string.Concat(pathFile, Path.AltDirectorySeparatorChar);
            string fileOriginPath = pathFile + Path.AltDirectorySeparatorChar + "TempFile";
            //_logger.LogError("saveDirectory:" + saveDirectory);
            var isSuc = Mc.Park.OrderExportService.Util.ZipHelper.ZipFile(fileOriginPath, Path.Combine(saveDirectory, timeStr), out string errStr, "");
            if (!isSuc)
            {
                _logger.LogError("isSuc:" + isSuc);
                _logger.LogError("errStr:" + errStr);
            }
            return zipFile;
        }
    }
}
