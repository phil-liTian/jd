using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class ProductSpecExpensesConfig : EntityTypeConfiguration<ProductSpecExpenses>
    {
        public ProductSpecExpensesConfig()
        {
            this.ToTable("product_spec_expenses");
            this.Property(r => r.Creator).HasMaxLength(50);
            this.Property(r => r.Updator).HasMaxLength(50); 

        }
    }
}
