using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.Group;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Mp.Console.Mall
{
    public class MallGroupService
    {
        private static MallGroupRepo mallGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallGroupRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        public static async Task UpdateMallGroup() {
            System.Console.WriteLine("更新数据程序开始...");
            var mallGroup = await mallGroupRepo.GetListAsync(t=>t.Status != Enum.Status.Deleted);
            System.Console.WriteLine("共有数据:"+ mallGroup.Count+"条");
            foreach (var item in mallGroup)
            {
                var projectType = 1;
                var projectConfig = await projectConfigRepo.GetAsync(t=>t.ID == item.ProjectConfigID);
                if (projectConfig.IDList.Count>1) {
                    projectType = 2;
                }

                await mallGroupRepo.UpdateOneAsync(t => t.ID == item.ID, t => t.Set(x => x.ProjectType, projectType));
                System.Console.WriteLine("集团商场ID:" + item.ID + "更新成功");

            }
            System.Console.WriteLine("更新数据程序结束...");


        }
    }
}
