#if Mc_ClientUser_Entity
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 用户登录记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserLoginLog: IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ProjectID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// token值
        /// </summary>
        public string Token { get; set; }
        /// <summary>
        ///最后登录的ip
        /// </summary>
        public string IP { get; set; }
        /// <summary>
        /// 登录方式
        /// </summary>
        public UserLoginWays LoginWay { get; set; }
        /// <summary>
        /// 登录设备名称
        /// </summary>
        public string DeviceName { get; set; }
        #region 旧实体遗留字段
        ///// <summary>
        ///// 手机UUID
        ///// </summary>
        //public string UUID { get; set; }
        ///// <summary>
        ///// 数据来源
        ///// </summary>
        //public DataSource Source { get; set; }
        ///// <summary>
        ///// 用户类型
        ///// </summary>
        //public UserType UserType { get; set; }
        ///// <summary>
        ///// App应用ID
        ///// </summary>
        //public int AppType { get; set; }

        ///// <summary>
        ///// android手机机器码
        ///// </summary>
        //public string IMEI { get; set; }
        ///// <summary>
        ///// 手机系统版本
        ///// </summary>
        //public string PhoneSystemVersion { get; set; }
        ///// <summary>
        ///// 手机型号
        ///// </summary>
        //public string PhoneModel { get; set; }
        ///// <summary>
        ///// 屏幕分辨率(宽)
        ///// </summary>
        //public double ScreenWidth { get; set; }
        ///// <summary>
        ///// 屏幕分辨率(高)
        ///// </summary>
        //public double ScreenHeight { get; set; }
        ///// <summary>
        ///// app版本号
        ///// </summary>
        //public int AppVersion { get; set; }
        ///// <summary>
        ///// app版本号
        ///// </summary>
        //public string AppVersionName { get; set; }
        ///// <summary>
        ///// 网口地址
        ///// </summary>
        //public string MacAddress { get; set; } 
        #endregion
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建时间的微秒(用于统计)
        /// </summary>
        public long MillisecondsTime { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public UserLoginLog()
        {
            CreateTime = DateTime.Now;
            DateTime minValue = new DateTime(1970, 1, 1);
            MillisecondsTime = Convert.ToInt64(Math.Floor((CreateTime.Date - minValue).TotalMilliseconds));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="user"></param>
        /// <param name="token"></param>
        /// <param name="projectType"></param>
        /// <param name="appType"></param>
        /// <param name="source"></param>
        /// <param name="screenHeight"></param>
        /// <param name="screenWidth"></param>
        /// <param name="phoneSystemVersion"></param>
        /// <param name="phoneModel"></param>
        /// <param name="appVersion"></param>
        /// <param name="appVersionName"></param>
        /// <param name="macAddress"></param>
        /// <param name="mallID"></param>
        //public UserLoginLog(User user, string token, int projectType, int appType, DataSource source, double screenHeight, double screenWidth, string phoneSystemVersion, string phoneModel, int appVersion, string appVersionName, string macAddress, long? mallID)
        //{
        //    this.UID = user.ID;
        //    this.UUID = user.UUID;
        //    this.IMEI = user.IMEI;
        //    this.IP = user.IP;
        //    this.Token = token;
        //    this.ProjectType = projectType;
        //    this.AppType = appType;
        //    this.Source = source;
        //    this.ScreenWidth = screenWidth;
        //    this.ScreenHeight = screenHeight;
        //    this.PhoneSystemVersion = phoneSystemVersion;
        //    this.PhoneModel = phoneModel;
        //    this.AppVersion = appVersion;
        //    this.AppVersionName = appVersionName;
        //    this.MacAddress = macAddress;
        //    this.CreateTime = DateTime.Now;
        //    this.MallID = mallID;
        //    DateTime minValue = new DateTime(1970, 1, 1);
        //    MillisecondsTime = Convert.ToInt64(Math.Floor((CreateTime.Date - minValue).TotalMilliseconds));
        //}
    }
}
