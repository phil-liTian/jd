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
    /// 钱包记录
    /// </summary>
    public class DrpVaultXactConfig : EntityTypeConfiguration<DrpVaultXact>
    {
        public DrpVaultXactConfig()
        {
            this.ToTable("drp_vault_xact");
        }
    }
}
