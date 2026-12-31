using Mc.Custom.Entity.MQ;
using Mc.Custom.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public static class MQTaskBusiness
    {
        private static Newtonsoft.Json.JsonSerializerSettings JsonSerializerSettings = new Newtonsoft.Json.JsonSerializerSettings();
        public static void UseJsonSerializerSettings(Action<Newtonsoft.Json.JsonSerializerSettings> settings)
        {
            settings(JsonSerializerSettings);
        }
        public static string JsonSerialize<TEntity>(TEntity entity)
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(entity, JsonSerializerSettings);
        }
        public static TEntity JsonDeserialize<TEntity>(string inData)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<TEntity>(inData, JsonSerializerSettings);
        }
    }
    public static class MQTaskBusiness<TEntity>
    {
        private static CustomMQTaskRepository customMQTaskRepository => RepositoryContainer.Resolve<CustomMQTaskRepository>();

        public static async Task SaveTaskListAsync(string type, IEnumerable<TEntity> entitys)
        {
            //存储到数据库
            await customMQTaskRepository.SaveNewTaskListAsync(entitys.Select(o => new CustomMQTask() { Type = type, Data = MQTaskBusiness.JsonSerialize(o) }));
        }
        public static async Task SaveTaskAsync(string type, TEntity entity)
        {
            //存储到数据库
            await customMQTaskRepository.SaveNewTaskAsync(new CustomMQTask() { Type = type, Data = MQTaskBusiness.JsonSerialize(entity) });
        }

        public static async void SaveTask(string type, TEntity entity)
        {
            SaveTaskAsync(type, entity).GetAwaiter().GetResult();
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
            var list = await customMQTaskRepository.GetTaskListAsync(type, num, status);
            if (list == null)
            {
                return null;
            }
            return list.Select(o => new KeyValuePair<long, TEntity>(o.ID, MQTaskBusiness.JsonDeserialize<TEntity>(o.Data)));
        }

        public static async Task<IEnumerable<TEntity>> GetTaskListPage(string type, int pageSize, int pageIndex, int status = 0)
        {
            var list = await customMQTaskRepository.GetTaskListPageAsync(type, pageSize, pageIndex, status);
            if (list == null)
            {
                return null;
            }
            return list.Select(o => MQTaskBusiness.JsonDeserialize<TEntity>(o.Data));
        }
        public static async Task RemoveTaskList(IEnumerable<long> ids)
        {
            await customMQTaskRepository.RemoveTaskList(ids);
        }

        public static async Task RemoveTaskListByStatus(int status = 2)
        {
            await customMQTaskRepository.RemoveTaskList(status);
        }

        public static async Task<long> CountAsync(Expression<Func<CustomMQTask, bool>> exp)
        {
            return await customMQTaskRepository.CountAsync(filterExp: exp);
        }
    }
}
