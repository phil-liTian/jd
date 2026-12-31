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
    public class ImportCountryCodeTask
    {
        public static CountryCodeRepo countryCodeRepo => RepositoryContainer.Resolve<CountryCodeRepo>();

        public static void ImportCountryCode()
        {

            var filePath = "D:\\国家代码文件.xlsx";

            var data = ExcelHelper.ReadExcel(filePath, 1, new NpoiDataType[] { });

            Console.WriteLine("---------------国家代码 导入 开始------------");

            var sheetName = "Sheet1";
            var dataTable = ExcelHelper.ExcelToDataTable(sheetName, filePath, true);

            IEnumerable<int> squares = Enumerable.Range(0, dataTable.Rows.Count).Select(x => x);
            List<int> numbersToShow = squares.ToList();

            Parallel.ForEach(numbersToShow, new ParallelOptions() { MaxDegreeOfParallelism = 3 },(number, loopState) =>
            {
                DataRow row = dataTable.Rows[number];
                if (row != null)
                {
                    var code = row[0].ToString();
                    var name = row[1].ToString();
                    var fname = row[2].ToString();
                    var ename = row[3].ToString();
                    var phonecode = row[4].ToString();


                    if (!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(phonecode))
                    {
                        var model = countryCodeRepo.GetCountryCodeByCode(code).GetAwaiter().GetResult();

                        if (model != null)
                        {
                            var countrymodel = new CountryCode()
                            {
                                Code = code,
                                Name = name,
                                FName = fname,
                                EName = ename,
                                PhoneCode = phonecode
                            };
                            countryCodeRepo.UpdateCountryCode(countrymodel).GetAwaiter().GetResult();

                            Console.WriteLine($"国家或地区:{name},编号:{code},更新成功");
                        }
                        else
                        {
                            var countrymodel = new CountryCode()
                            {
                                Code = code,
                                Name = name,
                                FName = fname,
                                EName = ename,
                                PhoneCode = phonecode
                            };
                            countryCodeRepo.InsertCountryCode(countrymodel).GetAwaiter().GetResult();

                            Console.WriteLine($"国家或地区:{name},编号:{code},导入成功");
                        }

                    }
                }
            });

            Console.WriteLine("---------------国家代码 导入 结束--------------");

        }

    }
}
