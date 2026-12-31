using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    [NotMapped]
    public class GroupViewModel:GroupFound
    {
        /// <summary>
        ///拼单编号
        /// </summary>
        public string GroupOrderId { get; set; }

        /// <summary>
        /// 拼单状态描述
        /// </summary>
        public string GroupStatusDesc { get; set; }

        /// <summary>
        /// 开团时间
        /// </summary>
        public string OpenGroupTimeDesc { get; set; }
        /// <summary>
        /// 成团时间
        /// </summary>
        public string FoundGroupSuccessTimeDesc { get; set; }
        /// <summary>
        /// 成团方式
        /// </summary>
        public string FoundGroupWayDesc { get; set; }
        /// <summary>
        /// 是否有拼主价
        /// </summary>
        public string HasMasterPriceDesc { get; set; }


        public static GroupViewModel FromGroup(GroupFound parent)
        {
            GroupViewModel child = new GroupViewModel();

            var parentType = typeof(GroupFound);
            var properties = parentType.GetProperties();

            foreach (var propertie in properties)
            {
                if (propertie.CanRead && propertie.CanWrite)
                {
                    propertie.SetValue(child, propertie.GetValue(parent, null), null);
                }
            }

            return child;
        }
    }
}
