using Microsoft.VisualStudio.TestTools.UnitTesting;
using MongoDB.Repository;
using ShoppingMall.Open.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Test
{
    [TestClass]
    public class OrderTest
    {
        /// <summary>
        /// 自增记录仓储[MongoDB]
        /// </summary>
        AutoIncrementedRepository AutoIncrementedRep
        {
            get { return RepositoryContainer.Resolve<AutoIncrementedRepository>(); }
        }

        List<string> TPNoList = null;
        [TestMethod]
        public void AutoIncTest()
        {
            TPNoList = new List<string>();

            List<Action> actionList = new List<Action>();
            actionList.Add(AutoInc);
            actionList.Add(AutoInc);
            actionList.Add(AutoInc);
            actionList.Add(AutoInc);
            actionList.Add(AutoInc);

            Stopwatch sw = new Stopwatch();
            sw.Start();
            Parallel.Invoke(actionList.ToArray());
            sw.Stop();
            var s = sw.ElapsedMilliseconds;
            ;
            ;
            ;
            //string posNum = "9998";
            //long mallID = 1234;
            ////第三方流水号
            //OpenEntity.AutoIncremented autoIncremented = AutoIncrementedRep.FindModifyOrAdd("OrderRecorded", "TPOrderNo", 1, mallID, 1);
            ////不足9999则前面补0凑成4位，超过9999则直接累积
            //string autoIncrementedTPOrderNo = autoIncremented.IncrementID > 9999 ? autoIncremented.IncrementID.ToString() : autoIncremented.IncrementID.ToString().PadLeft(4, '0');
            ////{日期}{POS机号}{顺序号}
            //string TpOrderDefNo = string.Format("{0}{1}{2}", autoIncremented.RelationValue, posNum, autoIncrementedTPOrderNo);
            ;
            ;
            ;
        }
        private void AutoInc()
        {
            string posNum = "9998";
            long mallID = 1234;
            //第三方流水号
            OpenEntity.AutoIncremented autoIncremented = AutoIncrementedRep.FindModifyOrAdd("OrderRecorded", "TPOrderNo", 1, mallID, 1);
            //不足9999则前面补0凑成4位，超过9999则直接累积
            string autoIncrementedTPOrderNo = autoIncremented.IncrementID > 9999 ? autoIncremented.IncrementID.ToString() : autoIncremented.IncrementID.ToString().PadLeft(4, '0');
            //{日期}{POS机号}{顺序号}
            string TpOrderDefNo = string.Format("{0}{1}{2}", autoIncremented.RelationValue, posNum, autoIncrementedTPOrderNo);
            TPNoList.Add(TpOrderDefNo);
        }
    }
}
