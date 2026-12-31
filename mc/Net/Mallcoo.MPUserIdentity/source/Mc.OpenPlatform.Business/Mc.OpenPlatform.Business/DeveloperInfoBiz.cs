using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository;

namespace Mc.OpenPlatform.Business
{
    /// <summary>
    /// 开发者信息表
    /// </summary>
    public class DeveloperInfoBiz
    {
        /// <summary>
        /// 开发者信息表仓储
        /// </summary>
        private DeveloperInfoRepo entityRep { get { return RepositoryContainer.Resolve<DeveloperInfoRepo>(); } }

        /// <summary>
        /// 通过开发者ID查询开发者信息
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public DeveloperInfo GetById(long ID)
        {
            return entityRep.Get(ID);
        }

        /// <summary>
        /// 新增开发者
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public DeveloperInfo Add(DeveloperInfo entity)
        {
            return entityRep.Insert(entity);
        }
    }
}
