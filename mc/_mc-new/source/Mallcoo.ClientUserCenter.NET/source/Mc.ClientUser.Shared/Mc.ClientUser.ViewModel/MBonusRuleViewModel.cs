using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    public class MBonusRuleViewModel
    {
        public string categoryStr = "";//业态
        public string shopStr = "";    //商户
        public string cardStr = "";    //会员卡
        public List<string> ruleItems = new List<string>();    //规则明细

        public MBonusRuleViewModel(string cg, string sh, string cd)
        {
            categoryStr = cg;
            shopStr = sh;
            cardStr = cd;
        }

        public MBonusRuleViewModel(string cg, string sh, string cd, List<string> items)
        {
            categoryStr = cg;
            shopStr = sh;
            cardStr = cd;
            ruleItems = items;
        }
    }
}
