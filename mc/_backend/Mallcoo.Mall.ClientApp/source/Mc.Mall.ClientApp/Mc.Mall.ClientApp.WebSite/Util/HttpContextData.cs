using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite
{
    public class HttpContextData
    {
        public const string DataSourceKey = "_DataSource";
        public const string MallIDKey = "_MallID";
        public const string TokenKey = "_Token";
        public const string UUIDKey = "_UUID";

        /// <summary>
        /// 数据来源
        /// </summary>
        public static DataSource DataSource
        {
            get
            {
                if (HttpContext.Current.Items[DataSourceKey] == null)
                {
                    return DataSource.Web;
                }
                else
                {
                    return (DataSource)HttpContext.Current.Items[DataSourceKey];
                }
            }
            set
            {
                HttpContext.Current.Items[DataSourceKey] = value;
            }

        }

        /// <summary>
        /// 商场ID
        /// </summary>
        public static long MallID
        {
            get
            {
                return (long)HttpContext.Current.Items[MallIDKey];
            }
            set
            {
                HttpContext.Current.Items[MallIDKey] = value;
            }

        }


        /// <summary>
        /// 用户Token
        /// </summary>
        public static string Token
        {
            get
            {
                if (HttpContext.Current.Items[TokenKey] == null)
                {
                    return null;
                }
                else
                {
                    return (string)HttpContext.Current.Items[TokenKey];
                }
            }
            set
            {
                HttpContext.Current.Items[TokenKey] = value;
            }

        }

        /// <summary>
        /// UUID
        /// </summary>
        public static string UUID
        {
            get
            {
                if (HttpContext.Current.Items[UUIDKey] == null)
                {
                    return null;
                }
                else
                {
                    return (string)HttpContext.Current.Items[UUIDKey];
                }
            }
            set
            {
                HttpContext.Current.Items[UUIDKey] = value;
            }

        }
    }
}