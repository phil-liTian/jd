using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Text;

namespace Mc.ClientUser.MP.WebSite.Util
{
    /// <summary>
    /// excel操作类
    /// by tangnie 2013.9.5
    /// </summary>
    public class ExcelHelper
    {

        /// <summary>
        /// 
        /// </summary>
        public ExcelHelper()
        {

        }

        #region 判断是否是2007
        /// <summary>
        /// 判断是否是2007
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static bool IsExcel2007(string filePath)
        {
            switch (GetExtFileTypeName(filePath))
            {
                case ".xls":
                    return false;
                case ".xlsx":
                    return true;
                default:
                    throw new Exception("你要检查" + filePath + "是2007版本的Excel文件还是之前版本的Excel文件，但是这个文件不是一个有效的Excel文件。");
            }
        }
        #endregion

        #region 从excel中获取数据
        /// <summary>
        /// 从excel中获取数据
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="no_HDR">第一行不是標題：true;第一行是標題：false;</param>
        /// <param name="isSheel">查询是否为sheel的表,true|查只为sheel的,false|查全部，不做判断</param>
        /// <param name="sheetName">表名(不填查全部,)</param>
        /// <returns></returns>
        public static DataSet GetExcelToDataSet(string filePath, bool no_HDR, bool isSheel = false, string sheetName = "")
        {
            string strConn = GetExcelConnectionString(filePath, no_HDR);
            OleDbConnection conn = new OleDbConnection(strConn);
            DataSet ds = new DataSet();
            try
            {
                conn.Open();
                if (string.IsNullOrEmpty(sheetName))
                {
                    DataTable dt = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "table" });
                    foreach (DataRow row in dt.Rows)
                    {
                        if (isSheel)
                        {
                            if (!row["TABLE_NAME"].ToString().EndsWith("$"))
                            {
                                continue;
                            }
                        }
                        //TABLE_NAME
                        OleDbDataAdapter odda = new OleDbDataAdapter(string.Format("SELECT * FROM [{0}]", row["TABLE_NAME"]), conn);                    //("select * from [Sheet1$]", conn);
                        odda.Fill(ds, row["TABLE_NAME"].ToString());
                    }
                }
                else
                {
                    OleDbDataAdapter odda = new OleDbDataAdapter(string.Format("SELECT * FROM [{0}]", sheetName), conn);
                    odda.Fill(ds);
                }
                conn.Close();
                return ds;
            }
            catch
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// 从excel中获取数据
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="no_HDR">第一行不是標題：true;第一行是標題：false;</param>
        /// <param name="sheetName">表名</param>
        /// <returns></returns>
        public static DataTable GetExcelToDataTable(string filePath, bool no_HDR, string sheetName)
        {
            if (string.IsNullOrEmpty(sheetName))
            {
                throw new Exception("表名不能为空");
            }
            return GetExcelToDataSet(filePath, no_HDR, false, sheetName).Tables[0];
        }
        #endregion

        #region 创建指定的excel
        /// <summary>
        /// 创建指定的excel(会把双引号转为单引号)
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="dt">数据</param>
        /// <param name="sheetName">不传值,则为默认值表;传值,对应表必须要有对应字段</param>
        /// <param name="maxrow">限制行数,0为不限制</param>
        /// <returns></returns>
        public static bool WriteExcelByDataTable(string filePath, DataTable dt, string sheetName = "导出数据", int maxrow = 0)
        {
            if (string.IsNullOrEmpty(sheetName))
            {
                throw new Exception("表名不能为空");
            }
            List<string> tables = GetExcelSheetNames(filePath);
            StringBuilder strSQL = new StringBuilder();
            if (tables.Contains(sheetName))
            {
                using (OleDbConnection conn = new OleDbConnection(GetExcelConnectionStringByWrite(filePath)))
                {
                    conn.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = conn;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        StringBuilder strfield = new StringBuilder();
                        StringBuilder strvalue = new StringBuilder();
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            strfield.Append("[" + dt.Columns[j].ColumnName + "]");
                            //strvalue.Append("\"" + dt.Rows[i][j].ToString().Replace("\"", "'") + "\"");
                            string value = dt.Rows[i][j].ToString().Replace("\"", "'");
                            if (value.Length > 255)
                            {
                                value = value.Remove(255);
                            }
                            strvalue.Append("\"" + value + "\"");
                            if (j != dt.Columns.Count - 1)
                            {
                                strfield.Append(",");
                                strvalue.Append(",");
                            }
                        }
                        if (maxrow == 0)//不需要限制一個表的行數
                        {
                            cmd.CommandText = strSQL.Append(" insert into [" + sheetName + "]( ").Append(strfield.ToString()).Append(") values (").Append(strvalue).Append(")").ToString();
                        }
                        else
                        {
                            //加1才可才防止i=0的情況只寫入一行
                            string sheetNameT = sheetName + ((i + 1) / maxrow + (Math.IEEERemainder(i + 1, maxrow) == 0 ? 0 : 1)).ToString();
                            if (!tables.Contains(sheetNameT))
                            {
                                tables = GetExcelSheetNames(filePath);
                                string[] cols = new string[dt.Columns.Count];

                                for (int k = 0; k < dt.Columns.Count; k++)
                                {
                                    cols[k] = dt.Columns[k].ColumnName;
                                }
                                if (!(CreateSheet(filePath, sheetNameT, cols)))
                                {
                                    throw new Exception("在" + filePath + "上创建表" + sheetName + "失败.");
                                }
                                else
                                {
                                    tables = GetExcelSheetNames(filePath);
                                }
                            }
                            cmd.CommandText = strSQL.Append(" insert into [" + sheetNameT + "]( ").Append(strfield.ToString()).Append(") values (").Append(@strvalue).Append(")").ToString();
                        }
                        cmd.ExecuteNonQuery();
                        strSQL.Remove(0, strSQL.Length);
                    }
                }
            }
            else
            {
                using (OleDbConnection conn = new OleDbConnection(GetExcelConnectionStringByWrite(filePath)))
                {
                    conn.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = conn;
                    //創建表
                    string[] cols = new string[dt.Columns.Count];
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        cols[i] = dt.Columns[i].ColumnName;
                    }

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        StringBuilder strfield = new StringBuilder();
                        StringBuilder strvalue = new StringBuilder();
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            strfield.Append("[" + dt.Columns[j].ColumnName + "]");
                            strvalue.Append("\"" + dt.Rows[i][j].ToString().Replace("\"", "'") + "\"");
                            if (j != dt.Columns.Count - 1)
                            {
                                strfield.Append(",");
                                strvalue.Append(",");
                            }
                        }

                        if (maxrow == 0)//不需要限制一個表的行數
                        {
                            if (!tables.Contains(sheetName))
                            {
                                if (!(CreateSheet(filePath, sheetName, cols)))
                                {
                                    throw new Exception("在" + filePath + "上创建表" + sheetName + "失败.");
                                }
                                else
                                {
                                    tables = GetExcelSheetNames(filePath);
                                }
                            }
                            cmd.CommandText = strSQL.Append(" insert into [" + sheetName + "]( ").Append(strfield.ToString()).Append(") values (").Append(strvalue).Append(")").ToString();
                        }
                        else
                        {
                            //加1才可才防止i=0的情況只寫入一行
                            string sheetNameT = sheetName + ((i + 1) / maxrow + (Math.IEEERemainder(i + 1, maxrow) == 0 ? 0 : 1)).ToString();
                            if (!tables.Contains(sheetNameT))
                            {
                                for (int ii = 0; ii < dt.Columns.Count; ii++)
                                {
                                    cols[ii] = dt.Columns[ii].ColumnName;
                                }
                                if (!(CreateSheet(filePath, sheetNameT, cols)))
                                {
                                    throw new Exception("在" + filePath + "上创建表" + sheetName + "失败.");
                                }
                                else
                                {
                                    tables = GetExcelSheetNames(filePath);
                                }
                            }
                            cmd.CommandText = strSQL.Append(" insert into [" + sheetNameT + "]( ").Append(strfield.ToString()).Append(") values (").Append(strvalue).Append(")").ToString();
                        }
                        cmd.ExecuteNonQuery();
                        strSQL.Remove(0, strSQL.Length);
                    }
                    conn.Close();
                }
            }
            return true;
        }
        #endregion


        #region 在Excel文件中創建表
        /// <summary>
        /// 在Excel文件中創建表
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="sheetName"></param>
        /// <param name="cols"></param>
        /// <returns></returns>
        public static bool CreateSheet(string filePath, string sheetName, string[] cols)
        {
            try
            {
                if (sheetName.Trim() == "")
                {
                    throw new Exception("需要提供表名。");
                }
                if (cols.Equals(null))
                {
                    throw new Exception("创建表需要提供字段列表。");
                }
                using (OleDbConnection conn = new OleDbConnection(GetExcelConnectionStringByWrite(filePath)))
                {
                    conn.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = conn;
                    if (sheetName.LastIndexOf('$') > 0)
                    {
                        sheetName = sheetName.Substring(sheetName.Length - 1);
                    }
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 3600;
                    StringBuilder sql = new StringBuilder();
                    sql.Append("CREATE TABLE [" + sheetName + "](");
                    foreach (string s in cols)
                    {
                        sql.Append("[" + s + "] text,");
                    }
                    sql = sql.Remove(sql.Length - 1, 1);
                    sql.Append(")");
                    cmd.CommandText = sql.ToString();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                throw;
            }
        }

        #endregion


        #region private方法
        /// <summary>
        /// 获取excel读操作的链接
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="no_HDR"></param>
        /// <returns></returns>
        private static string GetExcelConnectionString(string filePath, bool no_HDR)
        {
            if (no_HDR)
            {
                if (IsExcel2007(filePath))
                {
                    return "Provider= Microsoft.Ace.OleDB.12.0;Data Source='" + filePath + "';Extended Properties='Excel 12.0; HDR=NO; IMEX=1';";
                }
                else
                {
                    return "Provider=Microsoft.Jet.OLEDB.4.0;Data Source ='" + filePath + "';Extended Properties='Excel 8.0; HDR=NO; IMEX=1'";
                }
            }
            else
            {
                if (IsExcel2007(filePath))
                {
                    return "Provider= Microsoft.Ace.OleDB.12.0;Data Source='" + filePath + "';Extended Properties='Excel 12.0; HDR=Yes; IMEX=1';";
                }
                else
                {
                    return "Provider=Microsoft.Jet.OLEDB.4.0;Data Source ='" + filePath + "';Extended Properties='Excel 8.0; HDR=Yes; IMEX=1';";
                }
            }
        }

        /// <summary>
        /// 获取excel写操作的链接
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private static string GetExcelConnectionStringByWrite(string filePath)
        {
            if (IsExcel2007(filePath))
            {
                return "Provider= Microsoft.Ace.OleDB.12.0;Data Source='" + filePath + "';Extended Properties='Excel 12.0; IMEX=0';";
            }
            else
            {
                return "Provider=Microsoft.Jet.OLEDB.4.0;Data Source ='" + filePath + "';Extended Properties='Excel 8.0; IMEX=0'";
            }
        }

        #region 获得Excel表中的表名
        /// <summary>
        /// 获得Excel表中的表名
        /// 值是类似这样的：Sheet1$表1$表2$表3$ 
        /// </summary>
        /// <returns>Excel文件所有工作表名(工作簿)</returns>
        private static List<string> GetExcelSheetNames(string filePath)
        {
            filePath = GetExcelConnectionString(filePath, true);
            List<string> sheetNames = new List<string>();
            using (OleDbConnection con = new OleDbConnection(filePath))
            {
                con.Open();
                DataTable sheetName = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "table" });
                con.Close();
                foreach (DataRow var in sheetName.Rows)
                {
                    sheetNames.Add(var[2].ToString());
                }
            }
            return sheetNames;
        }
        #endregion

        #region 取文件的擴展名
        /// <summary>
        /// 取文件的擴展名
        /// </summary>
        /// <param name="FileName">文件名稱</param>
        /// <returns>string</returns>
        private static string GetExtFileTypeName(string FileName)
        {
            string sFile = FileName;// myFile.PostedFile.FileName;
            sFile = sFile.Substring(sFile.LastIndexOf("\\") + 1);
            sFile = sFile.Substring(sFile.LastIndexOf(".")).ToLower();
            return sFile;
        }
        #endregion

        #endregion

    }
}
