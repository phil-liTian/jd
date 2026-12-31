using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config.Custom
{
    /// <summary>
    /// 分销用户
    /// </summary>
    public class DrpUserConfig : EntityTypeConfiguration<DrpUser>
    {
        public DrpUserConfig()
        {
            this.ToTable("drp_user");
        }
    }
}
