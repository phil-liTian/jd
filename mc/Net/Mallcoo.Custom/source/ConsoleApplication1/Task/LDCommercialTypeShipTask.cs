using CustomConsole.Util;
using Mc.Custom.ClientApp.Repository.Mall;
using Mc.Custom.Entity.Mall;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Task
{
    public class LDCommercialTypeShipTask
    {
        public static CommercialTypeShipRepo commercialTypeShipRepo => RepositoryContainer.Resolve<CommercialTypeShipRepo>();

        public static void ImportCommercialType()
        {

            var filePath = "C:\\Users\\PHQ\\Desktop\\副本业态更新宁波.xlsx";

            var data = ExcelHelper.ReadExcel(filePath, 2, new NpoiDataType[] { });


            var sheetName = "Sheet1";
            var dataTable = ExcelHelper.ExcelToDataTable(sheetName, filePath, true);
            var crm_first_com = "";
            var mc_11225_first_com_id = "";
            var mc_11226_first_com_id = "";
            
            foreach (DataRow row in dataTable.Rows)
            {
                var crm_second_com = row[0].ToString();
                var crm_temp_first_com = row[1].ToString();
                if(string.IsNullOrEmpty(crm_temp_first_com))
                {
                    crm_first_com = crm_second_com;
                }
                var crm_com_name = row[2].ToString();
                var crm_com_brand = row[3].ToString();

                var mc_11225_second_com_id = row[6].ToString();
                if (string.IsNullOrEmpty(crm_temp_first_com))
                {
                    mc_11225_first_com_id = mc_11225_second_com_id;
                }
                var mc_11226_second_com_id = row[9].ToString();
                if (string.IsNullOrEmpty(crm_temp_first_com))
                {
                    mc_11226_first_com_id = mc_11226_second_com_id;
                }
                if (!string.IsNullOrEmpty(crm_temp_first_com) && !string.IsNullOrEmpty(crm_first_com))
                {
                    // 本地测试 mallid 16  武汉天地测试
                    // 线上测试mallid 10781
                    Console.WriteLine($"crm-{crm_first_com},crm-{crm_second_com},11225-{mc_11225_first_com_id},11225-{mc_11225_second_com_id},11226-{mc_11226_first_com_id},11226-{mc_11226_second_com_id}");
                    commercialTypeShipRepo.InsertAsync(new Mc.Custom.Entity.LD.CommercialTypeShip
                    {
                        CreateTime = DateTime.Now,
                        Crm_Brand_Type = crm_com_brand,
                        Crm_First_Code = crm_first_com,
                        Crm_Second_Code = crm_second_com,
                        Crm_Name = crm_com_name,
                        Mallcoo_First_Code = mc_11225_first_com_id,
                        Mallcoo_Second_Code = mc_11225_second_com_id,
                        MallID = 11225,
                    }).GetAwaiter().GetResult();

                    commercialTypeShipRepo.InsertAsync(new Mc.Custom.Entity.LD.CommercialTypeShip
                    {
                        CreateTime = DateTime.Now,
                        Crm_Brand_Type = crm_com_brand,
                        Crm_First_Code = crm_first_com,
                        Crm_Second_Code = crm_second_com,
                        Crm_Name = crm_com_name,
                        Mallcoo_First_Code = mc_11226_first_com_id,
                        Mallcoo_Second_Code = mc_11226_second_com_id,
                        MallID = 11226,
                    }).GetAwaiter().GetResult();
                    // 武汉天地测试
                    commercialTypeShipRepo.InsertAsync(new Mc.Custom.Entity.LD.CommercialTypeShip
                    {
                        CreateTime = DateTime.Now,
                        Crm_Brand_Type = crm_com_brand,
                        Crm_First_Code = crm_first_com,
                        Crm_Second_Code = crm_second_com,
                        Crm_Name = crm_com_name,
                        Mallcoo_First_Code = mc_11226_first_com_id,
                        Mallcoo_Second_Code = mc_11226_second_com_id,
                        MallID = 10781,
                    }).GetAwaiter().GetResult();
                }
                
            }

            Console.WriteLine("---------------业态 导入 结束--------------");

        }

    }
}
