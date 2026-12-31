using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XTD
{
    /// <summary>
    /// 收集信息配置表
    /// </summary>
    public class XTDAncillaryInfoSettingRepo : CustomBaseRepository_Mongo<XTDAncillaryInfoSetting, long>
    {

    }

    /// <summary>
    /// 信息收集表
    /// </summary>
    public class XTDAncillaryInfoRepo : CustomBaseRepository_Mongo<XTDAncillaryInfo, long>
    { 
    
    }
}
