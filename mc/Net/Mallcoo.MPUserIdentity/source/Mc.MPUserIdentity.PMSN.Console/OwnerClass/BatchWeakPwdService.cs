using Mc.MPUserIdentity.Repository;
using Mc.Web.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    /// <summary>
    /// 把超级管理员角色回收
    /// </summary>
    public class BatchWeakPwdService
    {
        #region 仓储
        private MPUserRepo mpuserRep
        {
            get { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }
        #endregion

        #region GetInstance
        private static readonly Lazy<BatchWeakPwdService> _lazy = new Lazy<BatchWeakPwdService>(() => { return new BatchWeakPwdService(); });
        public static BatchWeakPwdService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private BatchWeakPwdService() { }
        #endregion

        /// <summary>
        /// 批量设置弱口令标记
        /// </summary>
        public void BatchWeakPwd()
        {
            Console.WriteLine("开始执行批量将用户设置弱口令。。。");
            Console.WriteLine("开始读取账号数量。。。");
            string path = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string directory = System.IO.Path.GetDirectoryName(path);
            var data = ExcelHelper.ExcelToDataTable(directory + "//batchweakpwd.xlsx", "Sheet1", true);

            List<long> ids = new List<long>();
            foreach (DataRow row in data.Rows)
            {
                var id = row.ItemArray[0].ToString();
                var id2 = row.ItemArray[1].ToString();
                if (!string.IsNullOrWhiteSpace(id))
                {
                    ids.Add(Convert.ToInt64(id));
                }
                if (!string.IsNullOrWhiteSpace(id2))
                {
                    ids.Add(Convert.ToInt64(id2));
                }
            }

            Console.WriteLine(string.Format("需要执行的数据共{0}条", ids.Count));
            Console.WriteLine("请输入“Y”，按Enter开始执行！");
            var k = Console.ReadLine();
            if (!"Y".Equals(k))
            {
                return;
            }
            int totalTake = ids.Count / 1000;


            for (var i = 0; i <= totalTake; i++)
            {
                var start = i * 1000 + 1;
                var end = (i + 1) * 1000;
                if (end > data.Rows.Count)
                {
                    end = data.Rows.Count;
                }
                Console.WriteLine(string.Format("开始执行第{0}至{1}条数据。。。", start, end));
                var takeIds = ids.Skip(i * 1000).Take(1000).ToList();
                mpuserRep.BatchUpdateWeakPwd(takeIds);
                Console.WriteLine(string.Format("执行完毕！"));
            }

            Console.WriteLine("处理结束");
        }

    }
}
