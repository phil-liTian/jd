using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Util
{
    /// <summary>
    /// Excel帮助类
    /// </summary>
    public class ExcelHelper
    {
        #region 读取 Excel 文件内容到 DataTable 中
        /// <summary>
        /// 读取 Excel 文件内容到 DataTable 中
        /// </summary>
        /// <returns></returns>
        public static DataTable ReadExcel()
        {
            Console.WriteLine("请输入要读取的文件名(包含磁盘的完整物理路径)");
            string fileName = Console.ReadLine();

            #region 输入的文件校验
            if (string.IsNullOrWhiteSpace(fileName))
            {
                Console.WriteLine("文件名不能为空，请重新操作！");
                Console.WriteLine("------------------------------------------");
                ReadExcel();
            }
            if (!File.Exists(fileName))
            {
                Console.WriteLine("未找到该文件，请重新输入");
                Console.WriteLine("------------------------------------------");
                ReadExcel();
            }
            #endregion

            return Mc.CardVoucher.Entity.Util.ExcelToDataTable(fileName, isFirstRowColumn: true);
        }
        #endregion
    }
}
