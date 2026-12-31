using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 组合问卷
    /// </summary>
    public class GroupSurveyRequest:BaseMallIdRequest
    {
        public long? GroupId { get; set; }
    }
}
