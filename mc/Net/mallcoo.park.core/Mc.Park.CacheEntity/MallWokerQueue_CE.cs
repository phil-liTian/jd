using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 物业报修任务服务人员队列
    /// </summary>
    public class MallWokerQueue_CE
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 顺序
        /// </summary>
        public List<UserWorkGroup> Queue { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Prefix_WorkerQueue, key);
        }
    }

    /// <summary>
    /// 用户
    /// </summary>
    public class UserWorkGroup
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 用户真实姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 所选择的业务组
        /// </summary>
        public List<WorkGroupItem> WorkGroupList { get; set; }
    }

    /// <summary>
    /// 业务组
    /// </summary>
    public class WorkGroupItem
    {
        /// <summary>
        /// 用户组ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        public string Name { get; set; }
    }
}
