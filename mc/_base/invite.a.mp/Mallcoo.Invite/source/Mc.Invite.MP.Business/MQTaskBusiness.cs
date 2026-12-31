using Mc.Invite.Entity;
using Mc.Invite.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MP.Business
{
    public class MQTaskBusiness<TEntity>
    {
        private static MQTaskRepository<TEntity> mqTaskRepository => RepositoryContainer.Resolve<MQTaskRepository<TEntity>>();
        public static async Task SaveTaskList(string type, IEnumerable<TEntity> entitys)
        {
            //存储到数据库
            await mqTaskRepository.SaveNewTaskList(entitys.Select(o => new MQTask<TEntity>() { Type = type, Data = o }));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="num"></param>
        /// <param name="status">状态，0:待处理，1:已处理（正常情况下不会留存），2:处理失败</param>
        /// <returns></returns>
        public static async Task<IEnumerable<KeyValuePair<long, TEntity>>> GetTaskList(string type, int num, int status = 0)
        {
            var list = await mqTaskRepository.GetTaskListAsync(type, num, status);
            if (list == null)
            {
                return null;
            }
            return list.Select(o => new KeyValuePair<long, TEntity>(o.ID, o.Data));
        }

        public static async Task<IEnumerable<TEntity>> GetTaskListPage(string type, int pageSize, int pageIndex, int status = 0)
        {
            var list = await mqTaskRepository.GetTaskListPageAsync(type, pageSize, pageIndex, status);
            if (list == null)
            {
                return null;
            }
            return list.Select(o => o.Data);
        }
        public static async Task RemoveTaskList(IEnumerable<long> ids)
        {
            await mqTaskRepository.RemoveTaskList(ids);
        }

        public static async Task RemoveTaskListByStatus(int status = 2)
        {
            await mqTaskRepository.RemoveTaskList(status);
        }

        public static async Task<long> CountAsync(Expression<Func<MQTask<TEntity>, bool>> exp)
        {
            return await mqTaskRepository.CountAsync(filterExp: exp);
        }
    }
}
