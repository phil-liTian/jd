using MallCoo.Framework.MongoDB;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.BaseRepository
{
    public class GiftDataAccess : MongoDataAccess
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="options"></param>
        public GiftDataAccess(MongoClientOptions options) : base(options)
        {

        }
    }

}
