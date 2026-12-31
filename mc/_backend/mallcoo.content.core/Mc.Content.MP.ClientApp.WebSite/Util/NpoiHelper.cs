using Microsoft.Net.Http.Headers;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Web;

namespace Mc.Mall.MP.WebSite.Util
{
    public static class NpoiHelper
    {
        static MemoryStream RenderToExcel(DataTable table)
        {
            MemoryStream ms = new MemoryStream();

            using (table)
            {
                IWorkbook workbook = new HSSFWorkbook();

                ISheet sheet = workbook.CreateSheet();

                IRow headerRow = sheet.CreateRow(0);

                // handling header.  
                foreach (DataColumn column in table.Columns)
                    headerRow.CreateCell(column.Ordinal).SetCellValue(column.Caption);//If Caption not set, returns the ColumnName value  

                // handling value.  
                int rowIndex = 1;
                foreach (DataRow row in table.Rows)
                {
                    IRow dataRow = sheet.CreateRow(rowIndex);

                    foreach (DataColumn column in table.Columns)
                    {
                        dataRow.CreateCell(column.Ordinal).SetCellValue(row[column].ToString());
                    }

                    rowIndex++;
                }

                //列宽自适应，只对英文和数字有效
                for (int i = 0; i <= table.Rows.Count; i++)
                {
                    sheet.AutoSizeColumn(i);
                }
                workbook.Write(ms);
                ms.Flush();
                ms.Position = 0;
            }
            return ms;
        }
        static MemoryStream RenderToExcel(IDataReader reader)
        {
            MemoryStream ms = new MemoryStream();

            using (reader)
            {
                IWorkbook workbook = new HSSFWorkbook();
                {
                    ISheet sheet = workbook.CreateSheet();
                    {
                        IRow headerRow = sheet.CreateRow(0);
                        int cellCount = reader.FieldCount;

                        // handling header.  
                        for (int i = 0; i < cellCount; i++)
                        {
                            headerRow.CreateCell(i).SetCellValue(reader.GetName(i));
                        }

                        // handling value.  
                        int rowIndex = 1;
                        while (reader.Read())
                        {
                            IRow dataRow = sheet.CreateRow(rowIndex);

                            for (int i = 0; i < cellCount; i++)
                            {
                                dataRow.CreateCell(i).SetCellValue(reader[i].ToString());
                            }

                            rowIndex++;
                        }

                        workbook.Write(ms);
                        ms.Flush();
                        ms.Position = 0;
                    }
                }
            }
            return ms;
        }
        static void SaveToFile(MemoryStream ms, string fileName)
        {
            using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                byte[] data = ms.ToArray();

                fs.Write(data, 0, data.Length);
                fs.Flush();

                data = null;
            }
        }

        static void RenderToBrowser(MemoryStream ms, Microsoft.AspNetCore.Http.HttpContext context, string fileName)
        {
            // 在.NET Core中，没有直接的方法来获取浏览器类型，但可以通过User-Agent头来进行一定程度的判断
            var userAgent = context.Request.Headers["User-Agent"].ToString();
            if (userAgent.Contains("MSIE") || userAgent.Contains("Trident"))
            {
                // 在.NET Core中，使用UrlEncoder.Default.Encode来代替HttpUtility.UrlEncode
                fileName = UrlEncoder.Default.Encode(fileName);
            }

            // 在.NET Core中，使用context.Response.Headers来添加或修改响应头
            context.Response.Headers["Content-Disposition"] = new ContentDispositionHeaderValue("attachment")
            {
                FileName = fileName
            }.ToString();

            // 设置正确的MIME类型
            context.Response.ContentType = "application/octet-stream";

            // 在.NET Core中，使用context.Response.Body.WriteAsync来发送二进制内容
            ms.Seek(0, SeekOrigin.Begin); // 重置MemoryStream的位置
            ms.CopyToAsync(context.Response.Body).ConfigureAwait(false);
        }

        public static void RenderToBrowser(DataTable table, Microsoft.AspNetCore.Http.HttpContext context, string fileName)
        {
            using (var ms = RenderToExcel(table))
            {
                RenderToBrowser(ms, context, fileName);
            }
        }
    }
}