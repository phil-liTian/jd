using ShoppingMall.Entity;
using System.Data.Entity.ModelConfiguration;

namespace ShoppingMall.Repository.EF.Config
{
    /// <summary>
    /// 分类
    /// </summary>
    public class CategoryConfig : EntityTypeConfiguration<Category>
    {
        public CategoryConfig()
        {
            this.ToTable("category");
        }
    }
}
