using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Entity
{
  public   class WeChatArticleDetailCount : BaseWeChatStatisticsEntity<string>
    {
        public string MallName { get; set; }
        public long GroupID { get; set; }
        public long ArticleID { get; set; }
        public string Title { get; set; }
        public long ReadUser { get; set; }

        public long ReadCount { get; set; }
        public long OriUser { get; set; }
        public long OriCount { get; set; }
        public long ShareUser { get; set; }
        public long ShareCount { get; set; }
        public long CollectUser { get; set; }
        public long CollectCount { get; set; }
        public long TargetUser { get; set; }
    }
}
