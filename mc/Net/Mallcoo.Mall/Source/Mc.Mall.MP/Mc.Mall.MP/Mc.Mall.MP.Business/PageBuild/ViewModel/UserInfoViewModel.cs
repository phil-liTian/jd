using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuild.ViewModel
{
    public class UserInfoViewModel: Entity.UserInfoPageItem
    {
        public string _UserInfoBgPhotoUrl { get; set; }
        public int _DisplayBtnCount { get; set; }
    }
}
