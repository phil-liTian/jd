using CustomConsole.DB;
using CustomConsole.DB.Entity;
using CustomConsole.HeYue;
using CustomConsole.Task;
using CustomConsole.Task.Gift;
using CustomConsole.Task.TrdTool;
using CustomConsole.TestMallCard;
using CustomConsole.Util;
using CustomConsole.XHJ;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Entity.InnerAuth;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CustomConsole
{
    /// <summary>
    /// 刷数据专用
    /// </summary>
    class Program
    {
        static int count = 1;
        static string dest_path = "";
        static readonly LimitService limit = new LimitService(1000, 1);
        static readonly byte[] aesKeyBytes = { 0x12, 0x34, 0x56, 0x78, 0x90, 0xAB, 0xCD, 0xEF, 0x12, 0x34, 0x56, 0x78, 0x90, 0xAB, 0xCD, 0xEF };

        static CustomUtilRepostory<WYPosition> wyPositionRepostory 
            => RepositoryContainer.Resolve<CustomUtilRepostory<WYPosition>>();

        static OtherUtilRepostory<UserRole> userRoleRepostory
            => RepositoryContainer.Resolve<OtherUtilRepostory<UserRole>>();


        static void Main(string[] args)
        {
            // ServiceConfig.Init();
            Console.WriteLine("开始执行_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            try
            {
                //WuShangDataDeal.Invoke().GetAwaiter().GetResult();
                //HeLongChangeMethod.ChangeMethods().GetAwaiter().GetResult();
                //ToolsSyncInterfaceTestToProd.SyncMallMethods(777).GetAwaiter().GetResult();
                //ToolsSyncInterfaceTestToProd.SyncMallMethods(888).GetAwaiter().GetResult();
                //ToolsSyncInterfaceTestToProd.SyncMallMethods(10000).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("执行完成_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            Console.ReadLine();
        }

        static void BatchInvoke()
        {
            var bag = new ConcurrentBag<int>();
            Parallel.For(0, 200, async (i) =>
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();
                var res = await HttpMonitor.Invoke("https://m-t.mallcoo.cn/api/custom/common/GetKeywordList", Newtonsoft.Json.JsonConvert.SerializeObject(new { MallID = 10008 }));
                sw.Stop();
                if (res.Contains("失败"))
                {
                    bag.Add(1);
                }
                Console.WriteLine(sw.ElapsedMilliseconds + ":" + i + "-" + Thread.CurrentThread.ManagedThreadId + "：" + res);
                if (bag.Count > 0)
                {
                    Console.WriteLine("失败：" + bag.Count);
                }
            });

            Parallel.For(0, 200, (i) =>
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();
                var res = HttpMonitor.InvokeSync("https://m-t.mallcoo.cn/api/custom/common/GetKeywordList", Newtonsoft.Json.JsonConvert.SerializeObject(new { MallID = 10008 }));
                sw.Stop();
                if (res.Contains("失败"))
                {
                    bag.Add(1);
                }
                Console.WriteLine(sw.ElapsedMilliseconds + ":" + i + "-" + Thread.CurrentThread.ManagedThreadId + "：" + res);
                if (bag.Count > 0)
                {
                    Console.WriteLine("失败：" + bag.Count);
                }
            });
        }


        /// <summary>
        /// 获得指定路径下所有文件名
        /// </summary>
        /// <param name="sw">文件写入流</param>
        /// <param name="path">文件写入流</param>
        /// <param name="indent">输出时的缩进量</param>
        public static void getFileName(string path)
        {
            DirectoryInfo root = new DirectoryInfo(path);

            foreach (FileInfo f in root.GetFiles())
            {
                if (Path.GetExtension(f.FullName) == ".cs")
                {
                    try
                    {
                        File.Copy(f.FullName, dest_path + "/" + f.Name);
                    }
                    catch { }
                    Console.WriteLine(count + "---" + f.Name);
                    count++;
                }
            }
        }


        /// <summary>
        /// 获得指定路径下所有子目录名
        /// </summary>
        /// <param name="sw">文件写入流</param>
        /// <param name="path">文件夹路径</param>
        /// <param name="indent">输出时的缩进量</param>
        public static void getDirectory(string path)
        {
            getFileName(path);
            DirectoryInfo root = new DirectoryInfo(path);
            foreach (DirectoryInfo d in root.GetDirectories())
            {
                getDirectory(d.FullName);
            }
        }



        static void Limit()
        {
            int i = 0;
            int okCount = 0;
            int noCount = 0;
            Stopwatch w = new Stopwatch();
            w.Start();
            while (i < 1000000)
            {
                var ret = limit.IsContinue();
                if (ret)
                {
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + "-pass");
                    okCount++;
                }
                else
                {
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + "-reject");
                    noCount++;
                }
                i++;
            }
            w.Stop();
            Console.WriteLine($"共用{w.ElapsedMilliseconds},允许：{okCount},  拦截：{noCount}");
        }


    }





    public class Test
    {
        public async Task<bool> EnqueueAsync()
        {
            return await System.Threading.Tasks.Task.Run(() =>
            {
                Parallel.For(1, 10000, e =>
                {
                    Console.WriteLine(e);
                });
                return true;
            });
        }
    }
}
