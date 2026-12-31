using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Entity;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    ///// <summary>
    ///// 刷新已领取但没有领取时间的卡券数据
    ///// </summary>
    //public class CouponReceiveTimeFlush
    //{
    //    #region GetInstance
    //    private static Lazy<CouponReceiveTimeFlush> _lazy = new Lazy<CouponReceiveTimeFlush>(() => { return new CouponReceiveTimeFlush(); });
    //    public static CouponReceiveTimeFlush GetInstance
    //    {
    //        get { return _lazy.Value; }
    //    }
    //    private CouponReceiveTimeFlush() { }
    //    #endregion

    //    #region Init
    //    /// <summary>
    //    /// 卡券信息-异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();
    //    #endregion

    //    /// <summary>
    //    /// 每批次获取的数据量
    //    /// </summary>
    //    private const int LIMIT = 1000;

    //    /// <summary>
    //    /// 总共处理的数据条数
    //    /// </summary>
    //    private int SumCount = 0;

    //    /// <summary>
    //    /// 记录ID的文件名
    //    /// </summary>
    //    private string IDFileName = DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";
    //    /// <summary>
    //    /// 记录ID的文件路径
    //    /// </summary>
    //    private string IDFilePath = AppDomain.CurrentDomain.BaseDirectory;

    //    /// <summary>
    //    /// 刷新所有已领取但没有领取时间的数据
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task Flush()
    //    {
    //        Console.WriteLine("开始处理数据");

    //        IDFilePath = IDFilePath + IDFileName;

    //        List<long> idList = ReadIDForFile();

    //        List<long> okIDList = new List<long>();
    //        for (int i = 0; i < idList.Count; i++)
    //        {
    //            okIDList.Add(idList[i]);
    //            if (okIDList.Count == 1000 || i == (idList.Count - 1))
    //            {
    //                await FlushReceiveTime(okIDList);
    //                okIDList.Clear();
    //            }
    //        }

    //        Console.WriteLine("写入的文件目录：{0}", IDFilePath);
    //        Console.WriteLine("恭喜，流程完成，共刷新数据“{0}”条", SumCount);
    //    }

    //    /// <summary>
    //    /// 刷新所有已领取但没有领取时间的数据
    //    /// </summary>
    //    /// <returns></returns>
    //    private async Task FlushReceiveTime(List<long> cviIDList)
    //    {
    //        var preCount = 0;
    //        #region 分批次获取券数据
    //        var projection = CardVoucherInfoRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.ReceiveTime).Include(x => x.ReceiveState).Include(x => x.CreateTime);
    //        var filter = CardVoucherInfoRepositoryAsync.Filter.Where(x => cviIDList.Contains(x.ID));
    //        var cviList = await CouponRepAsync.GetListAsync(filter: filter, projection: projection, readPreference: ReadPreference.PrimaryPreferred);
    //        if (cviList == null || cviList.Count == 0) { return; }
    //        #endregion

    //        var minDate = DateTime.Now.AddYears(-10);

    //        #region 拼接及处理券数据
    //        List<string> IDList = new List<string>();
    //        foreach (var cvi in cviList)
    //        {
    //            await CouponRepAsync.UpdateOneAsync(x => x.ID == cvi.ID, CardVoucherInfoRepositoryAsync.Update.Set(x => x.ReceiveTime, cvi.CreateTime).Set(x => x.UpdateTime, DateTime.Now));

    //            IDList.Add(cvi.ID.ToString());

    //            SumCount++;
    //            preCount++;
    //        }
    //        RecordIDInFile(IDList);
    //        #endregion

    //        Console.WriteLine("当前批次数据处理完成，处理了“{0}”条数据，开始处理下一批次数据", preCount);
    //    }
        
    //    /// <summary>
    //    /// 将ID写入文件，一行一个ID
    //    /// </summary>
    //    /// <param name="IDList"></param>
    //    private void RecordIDInFile(List<string> IDList)
    //    {
    //        System.IO.File.AppendAllLines(IDFilePath, IDList);
    //    }

    //    /// <summary>
    //    /// 从文件中将ID全部读取出来
    //    /// </summary>
    //    /// <returns></returns>
    //    private List<long> ReadIDForFile()
    //    {
    //        var readFilePath = AppDomain.CurrentDomain.BaseDirectory + "卡券已领取没有领取时间all.txt";

    //        List<string> idStringList = System.IO.File.ReadAllLines(readFilePath).ToList();

    //        List<long> idList = idStringList.Select(x => long.Parse(x)).ToList();

    //        return idList;
    //    }
    //}
}
