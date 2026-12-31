using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel.WeChat
{
    public class BaseWeChatResponse
    {
        public int errcode { get; set; }
        public string errmsg { get; set; }
    }
    public class BaseWeChatResponse<TEntity> : BaseWeChatResponse
        where TEntity : BaseWeChatResponseListItemModel
    {
        public List<TEntity> list { get; set; }
    }

    public class BaseWeChatResponseListItemModel
    {
        public string ref_date { get; set; }
        [JsonIgnore]
        public DateTime Date
        {
            get
            {
                return DateTime.Parse(ref_date);
            }
        }
    }
}
