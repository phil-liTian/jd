using CustomConsole.Util;
using Mc.Custom.ClientApp.Repository.Itc;
using Mc.Custom.ClientApp.Repository.Mall;
using Mc.Custom.Entity.ITC;
using Mc.Custom.Entity.Mall;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole
{
    public class HGYMallcardBonusClrearTask
    {
        private static ItcMallCardInfoRepo itcMallCardInfoRepo => RepositoryContainer.Resolve<ItcMallCardInfoRepo>();

        public static async System.Threading.Tasks.Task MallcardBonusClrearPlane(long mallid = 10069,string fileName = "mallcardlist1.xls")
        {
            var filePath =  "File/" + fileName;
            Console.WriteLine($"---------------{fileName}导入 开始------------");

            var sheetName = "Sheet1";
            var dataTable = ExcelHelper.ExcelToDataTable(sheetName, filePath, true);

            var index = 1;
            foreach (DataRow row in dataTable.Rows)
            {
                if (row != null)
                {
                    var uid_s = row[0].ToString();
                    long uid = 0;
                    if (long.TryParse(uid_s, out uid) && uid > 0)
                    {
                        var cardno = row[1].ToString();
                        var mobile = row[3].ToString();
                        try
                        {
                            var itcMallCardInfo = await itcMallCardInfoRepo.GetAsync(o => o.MallID == mallid
                                && o.UID == uid && !o.IsClear);
                            if (itcMallCardInfo == null)
                            {
                                itcMallCardInfo = new ItcMallCardInfo
                                {
                                    MallID = mallid,
                                    UID = uid,
                                    IsClear = false
                                };
                            }
                            itcMallCardInfo.Mobile = mobile;
                            itcMallCardInfo.CardNo = cardno;
                            var createtime = DateTime.Parse(row[5].ToString());
                            itcMallCardInfo.CreateTime = createtime;
                            itcMallCardInfo.ClearTime = createtime.AddYears(1);
                            Console.WriteLine($"序号{index}:{itcMallCardInfo.Mobile},{itcMallCardInfo.CardNo},{itcMallCardInfo.UID},{createtime}");
                            
                            await itcMallCardInfoRepo.FindOneAndUpdateAsync(o => o.MallID == mallid
                               && o.UID == uid && !o.IsClear, itcMallCardInfo, true);
                            index++;
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }
            Console.WriteLine($"---------------{fileName}导入 结束------------");
        }

    }
}
