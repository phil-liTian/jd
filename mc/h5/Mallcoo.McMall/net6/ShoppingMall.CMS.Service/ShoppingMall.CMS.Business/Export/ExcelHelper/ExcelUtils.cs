using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel.Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Export.ExcelHelper
{
    /// <summary>
    /// excel 导出
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ExcelUtils<T> where T : ExcelModelBase
    {

        private XSSFWorkbook workbook;

        public ISheet worksheet;

        public ExcelUtils()
        {
            this.workbook = new XSSFWorkbook();
            this.worksheet = workbook.CreateSheet();
        }


        /// <summary>
        /// 添加表头
        /// </summary>
        /// <param name="headerList"></param>
        public ExcelUtils<T> SetHeader()
        {
            var headerRow = worksheet.CreateRow(0);
            Type t = typeof(T);
            var pList = t.GetProperties();
            foreach (var p in pList)
            {
                var tt = p.GetCustomAttributes(typeof(ExcelFieldAttribute), false).FirstOrDefault();
                if (tt != null)
                {
                    var cellIndex = ((ExcelFieldAttribute)tt).CellIndex;
                    var cellName = ((ExcelFieldAttribute)tt).CellName;
                    headerRow.CreateCell(cellIndex).SetCellValue(cellName);
                }
            }
            return this;
        }

        /// <summary>
        /// 添加表头
        /// </summary>
        /// <param name="headerList"></param>
        public ExcelUtils<T> SetHeaderForAuto()
        {
            var headerRow = worksheet.CreateRow(0);
            Type t = typeof(T);
            var pList = t.GetProperties();
            int index = 0;
            foreach (var p in pList)
            {
                var tt = p.GetCustomAttributes(typeof(ExcelColAttribute), false).FirstOrDefault();
                if (tt != null)
                {
                    var cellName = ((ExcelColAttribute)tt).CellName;
                    headerRow.CreateCell(index).SetCellValue(cellName);
                    index++;
                }
            }
            return this;
        }

        /// <summary>
        /// 填充所有数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tb"></param>
        public ExcelUtils<T> SetRows(IEnumerable<T> tb)
        {
            if (tb == null || tb.Count() == 0)
            {
                return this;
            }
            var index = 1;
            foreach (var r in tb)
            {
                var row = worksheet.CreateRow(index);
                this.SetRow(row, r);
                index++;
            }
            return this;
        }

        /// <summary>
        /// 填充单行数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="row"></param>
        /// <param name="rowData"></param>
        public void SetRow(IRow row, T rowData)
        {
            Type t = typeof(T);
            var pList = t.GetProperties();
            foreach (var p in pList)
            {
                string cellValue = t.GetProperty(p.Name).GetValue(rowData)?.ToString()??"";
                var tt = p.GetCustomAttributes(typeof(ExcelFieldAttribute), false).FirstOrDefault();
                if (tt != null)
                {
                    var cellIndex = ((ExcelFieldAttribute)tt).CellIndex;
                    row.CreateCell(cellIndex).SetCellValue(cellValue);
                }
            }
        }


        /// <summary>
        /// 填充单行数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="row"></param>
        /// <param name="rowData"></param>
        public void SetRow(int rowIndex, T rowData)
        {
            var row = worksheet.CreateRow(rowIndex);
            this.SetRow(row, rowData);
        }

        /// <summary>
        /// 填充单行数据
        /// </summary>
        /// <param name="rowIndex"></param>
        /// <param name="rowData"></param>
        public void SetRowForAuto(int rowIndex, T rowData) {
            var row = worksheet.CreateRow(rowIndex);
            this.SetRowForAuto(row, rowData);
        }
        /// <summary>
        /// 填充单行数据 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="row"></param>
        /// <param name="rowData"></param>
        public void SetRowForAuto(IRow row, T rowData)
        {
            Type t = typeof(T);
            var pList = t.GetProperties();
            int cellIndex = 0;
            foreach (var p in pList)
            {
                string cellValue = t.GetProperty(p.Name).GetValue(rowData)?.ToString() ?? "";
                var tt = p.GetCustomAttributes(typeof(ExcelColAttribute), false).FirstOrDefault();
                if (tt != null)
                {
                    row.CreateCell(cellIndex).SetCellValue(cellValue);
                    cellIndex++;
                }
            }
        }

        /// <summary>
        /// 合并 todo 
        /// </summary>
        public void Merge(int startRow, int endRow, int stattCell, int endCell)
        {
            if (startRow == endRow && stattCell == endCell) {
                return;
            }
            worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(startRow, endRow, stattCell, endCell));
        }

        /// <summary>
        /// 写入文件中
        /// </summary>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        public void WriteToFile(string path, string fileName)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            if (!fileName.EndsWith(".xlsx")) {
                fileName += "x";
            }
          
            using (FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate))
            {
                workbook.Write(fileStream);
            }
        }
    }
}
