using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Core
{
    /// <summary>
    /// 控制台工具类
    /// </summary>
    public class ConsoleUtil
    {
        /// <summary>
        /// 输入缓冲区的大小
        /// </summary>
        private const int READ_LINE_BUFF_SIZE = 2048;

        #region 可接收很多行输入的Console.ReadLine;
        /// <summary>
        /// 可接收很多行输入的Console.ReadLine;
        /// </summary>
        /// <returns></returns>
        public static string ReadLineBig()
        {
            Stream inStream = Console.OpenStandardInput(READ_LINE_BUFF_SIZE);
            Console.SetIn(new StreamReader(inStream, Console.InputEncoding, false, READ_LINE_BUFF_SIZE));
            return Console.ReadLine();
        }
        #endregion
    }
}
