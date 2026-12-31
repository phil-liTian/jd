using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service
{
    /// <summary>
    /// 接口日志服务
    /// </summary>
    public class APILogService
    {
        #region 初始化

        /// <summary>
        /// 接口日志-异步仓储
        /// </summary>
        private APILogRepositoryAsync apiLogRepAsync
        {
            get { return RepositoryContainer.Resolve<APILogRepositoryAsync>(); }
        }

        #endregion

        #region 新增接口日志

        /// <summary>
        /// 新增接口日志
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task AddAPILog(APILog entity)
        {
            entity.Time = DateTime.Now;

            try
            {
                //写入Kafka,此处为webconfig中的broker的name值
                var connection = Raven.Message.Kafka.Client.GetConnection("OpenPlateformKafka");

                if (connection != null)
                {
                    //产生消息并不接收回应消息,传入topic name 值
                    connection.Producer.ProduceAndForget("OpenApiLog", Newtonsoft.Json.JsonConvert.SerializeObject(entity));
                }
            }
            catch (Exception)
            {

            }

            return apiLogRepAsync.Add(entity);
        }

        public Task AddNewAPILog(APILog entity)
        {
            entity.Time = DateTime.Now;

            try
            {
                //写入Kafka,此处为webconfig中的broker的name值
                var connection = Raven.Message.Kafka.Client.GetConnection("OpenPlateformKafka");

                if (connection != null)
                {
                    //产生消息并不接收回应消息,传入topic name 值
                    connection.Producer.ProduceAndForget("OpenPlatformLog", Newtonsoft.Json.JsonConvert.SerializeObject(entity));
                }
            }
            catch (Exception)
            {

            }

            return apiLogRepAsync.Add(entity);
        }

        #endregion
    }
}
