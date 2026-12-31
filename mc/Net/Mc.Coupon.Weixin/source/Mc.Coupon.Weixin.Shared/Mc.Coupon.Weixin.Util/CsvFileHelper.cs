using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Util
{
    public class CsvFileHelper
    {
        /// <summary>
        /// csv文件转换到DataTable
        /// </summary>
        /// <param name="filepath"></param>
        /// <returns></returns>
        public static DataTable CsvToDataTable(string filepath)
        {
            DataTable table = new DataTable();
            DataColumn dc;
            DataRow dr;
            string[] aryline;
            StreamReader mysr = new StreamReader(filepath, System.Text.Encoding.Default);
            string strline;
            int line = 0;
            try
            {
                while ((strline = mysr.ReadLine()) != null)
                {
                    aryline = strline.Split(new char[] { ',' });
                    int intColCount = aryline.Length;
                    if (intColCount > 1)//列数超过1
                    {
                        //给datatable加上列名
                        if (line == 0)
                        {
                            for (int i = 0; i < intColCount; i++)
                            {
                                dc = new DataColumn(aryline[i].ToString());
                                table.Columns.Add(dc);
                            }
                        }
                        //捞出Csv文件的列标题，但是在内容中不显示
                        if (line > 0)
                        {
                            //填充数据并加入到datatable中
                            dr = table.NewRow();
                            for (int i = 0; i < intColCount; i++)
                            {
                                dr[i] = aryline[i];
                            }
                            table.Rows.Add(dr);
                        }
                        line++;
                    }
                }
                mysr.Close();
            }
            catch
            {
                mysr.Close();
            }

            return table;
        }
        /// <summary>
        /// 微信券使用明细存储本地csv文件到固定目录
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public static Tuple<string,string> SaveCsvFile(string fileName, string content)
        {
            try
            {
                var flowPath = System.AppDomain.CurrentDomain.BaseDirectory + "stockflow\\";
                var filePath = flowPath + fileName + ".csv";
                File.WriteAllText(filePath, content, Encoding.UTF8);
                return new Tuple<string, string>(filePath,string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<string, string>(string.Empty, ex.Message);
            }
        }
    }
}