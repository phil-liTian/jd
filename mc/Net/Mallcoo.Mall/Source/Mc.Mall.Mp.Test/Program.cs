using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.MP.Repository.Group;
using MongoDB.Repository;

namespace Mc.Mall.Mp.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===========================刷集团子集团:开始（" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "）==========================================\r\n");
            
            Console.WriteLine("执行中...\r\n");
            try
            {
                MallGroupRepo mallGroupRepo = RepositoryContainer.Resolve<MallGroupRepo>();
                mallGroupRepo.RunMallGroup().Wait();
            }
            catch (Exception e)
            {
                Console.WriteLine(e+"\r\n");
            }
            Console.WriteLine("执行完成\r\n");
            Console.WriteLine("===========================刷集团子集团:结束（" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "）==========================================\r\n");
            Console.ReadLine();

        }
    }
}
