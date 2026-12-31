using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.Mall.ViewModel
{
   public  class CustomAgreementViewModel
    {
        public long ID { get; set; }
        /// <summary>
        /// 提示文案
        /// </summary>
        public string TipsCopywriting { get; set; }
        /// <summary>
        /// 是否强制确认
        /// </summary>
        public bool IsForcedConfirmation { get; set; }
        /// <summary>
        /// 是否确认
        /// </summary>
        public bool IsConfirmation { get; set; }
    }
}
