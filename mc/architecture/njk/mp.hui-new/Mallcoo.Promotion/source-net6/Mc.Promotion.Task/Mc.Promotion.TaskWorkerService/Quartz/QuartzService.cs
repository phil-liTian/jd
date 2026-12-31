using Quartz.Impl;

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService.QuartzJobs
{
    public class QuartzService
    {
        #region 构造
        private readonly TriggerFactory _triggerFactory;
        public QuartzService(TriggerFactory triggerFactory)
        {
            _triggerFactory = triggerFactory;
        }
        #endregion

        public NameValueCollection GetIMSQuartzConfig()
        {
            string jobPrefix = StdSchedulerFactory.PropertyJobStorePrefix;
            NameValueCollection properties = new NameValueCollection();

         /*   properties[jobPrefix + "." + StdSchedulerFactory.PropertyDataSourceConnectionString] = AppSettings.Key("ConnectionStrings:MedusaQuartz");
            properties[StdSchedulerFactory.PropertySchedulerInstanceName] = "PromotionQuartzWS";
            properties[jobPrefix + ".collectionPrefix"] = "PrmotionTaskQuartzWS";//正式 = "Quartz"
            properties[jobPrefix + ".misfireThreshold"] = "300000";
            properties[StdSchedulerFactory.PropertySchedulerInstanceId] = "AUTO";
            properties[StdSchedulerFactory.PropertyThreadPoolPrefix + ".threadCount"] = "20";
            properties[StdSchedulerFactory.PropertyJobStoreType] = typeof(MongoDbJobStore).AssemblyQualifiedName;
            //properties[StdSchedulerFactory.PropertyJobStoreType] = "Quartz.Spi.MongoDbJobStore.MongoDbJobStore, Quartz";
            properties["quartz.serializer.type"] = "binary";
            properties["quartz.plugin.timeZoneConverter.type"] = typeof(Quartz.Plugin.TimeZoneConverter.TimeZoneConverterPlugin).AssemblyQualifiedName;// "Quartz.Plugin.TimeZoneConverter.TimeZoneConverterPlugin, Quartz.Plugins.TimeZoneConverter";
            */
            return properties;
        }

    }
}
