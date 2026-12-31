using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Util
{
    public class CustomUtility
    {
        private static List<long> _zsskGroupIDList = new List<long>();
        /// <summary>
        /// 招商集团ID集合
        /// </summary>
        private static List<long> ZsskGroupIDList
        {
            get
            {
                if (_zsskGroupIDList.Count<=0)
                {
                    var zsskGroupIDs = System.Configuration.ConfigurationManager.AppSettings["Zssk_GroupIDs"];

                    //List<long> mallList = new List<long>();
                    if (!string.IsNullOrEmpty(zsskGroupIDs))
                    {
                        _zsskGroupIDList = zsskGroupIDs.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
                    }
                }

                return _zsskGroupIDList;
            }
        }

      
        /// <summary>
        /// 判断是否为招商集团
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public static bool IsZsskGroup(long groupId)
        {
            if (groupId <= 0)
            {
                return false;
            }
            var zsskGroupIDList = ZsskGroupIDList;
            if (zsskGroupIDList.Count>0 && zsskGroupIDList.Contains(groupId))
            {
                return true;
            }

            return false;
        }
    }
}
