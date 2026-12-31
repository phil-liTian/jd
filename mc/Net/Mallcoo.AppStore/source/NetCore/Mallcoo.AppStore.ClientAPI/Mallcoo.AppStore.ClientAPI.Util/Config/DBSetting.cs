using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.AppStore.ClientAPI.Util
{
    /// <summary>
    /// DB配置项
    /// </summary>
    public class DBSetting
    {
        public DBConfig SP_AppStore { get; set; }
    }
    public class DBConfig
    {
        public string ConnString { get; set; }
        public string DbName { get; set; }
    }
}
