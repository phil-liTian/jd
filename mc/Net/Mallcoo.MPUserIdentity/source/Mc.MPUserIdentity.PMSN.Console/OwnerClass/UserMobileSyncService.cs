using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using Mc.Web.Util;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    public class UserMobileSyncService
    {
        #region 仓储
        private MPUserRepo mpuserRep
        {
            get { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }
        private CmsUserTemporaryRepo tempRep
        {
            get { return RepositoryContainer.Resolve<CmsUserTemporaryRepo>(); }
        }
        #endregion

        #region 实例
        private static readonly Lazy<UserMobileSyncService> _lazy = new Lazy<UserMobileSyncService>(() => { return new UserMobileSyncService(); });
        public static UserMobileSyncService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private UserMobileSyncService() { }
        #endregion

        public void SyncMobile()
        {
            Console.WriteLine(string.Format("正在获取文件……"));
            string path = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string directory = System.IO.Path.GetDirectoryName(path);
            string[] files = Directory.GetFiles(directory + @"\", "*.xlsx");
            Console.WriteLine(string.Format("共有{0}个文件", files.Length));
            foreach (string file in files)
            {
                Console.WriteLine(string.Format("准备读取Excel位置:{0}", file));
                Console.WriteLine("Excel数据读取中......");
                DataTable table = ExcelHelper.ExcelToDataTable(file, "sheet1", true);
                Console.WriteLine(string.Format("该Excel共有{0}条数据", table.Rows.Count));
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    var row = table.Rows[i];
                    if (row.ItemArray.Length < 3)
                    {
                        Console.WriteLine("第{0}行数据更新失败,原因：数据不完整", i+1);
                        continue;
                    }
                    var name = row.ItemArray[1];
                    if (name == null)
                    {
                        Console.WriteLine("第{0}行数据更新失败,原因：商户猫管家账号为空", i + 1);
                        continue;
                    }
                    var mobile = row.ItemArray[2];
                    if (mobile == null)
                    {
                        Console.WriteLine("第{0}行数据更新失败,原因：手机号为空", i + 1);
                        continue;
                    }

                    Console.WriteLine("正在更新第{0}行数据", i + 1);
                    try
                    {

                         var a = mpuserRep.UpdateOne(
                            x => x.Name == name.ToString().Trim() && x.Status == 1,
                            u => u.Set(x => x.Mobile, mobile.ToString().Trim())
                        );                        
                        //Console.WriteLine("第{0}行数据更新成功", i + 1);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("第{0}行数据更新失败,原因：{1}", i+1, ex.Message);
                    }

                }
            }
            Console.WriteLine("数据已全部更新！");
        }

    }
}
