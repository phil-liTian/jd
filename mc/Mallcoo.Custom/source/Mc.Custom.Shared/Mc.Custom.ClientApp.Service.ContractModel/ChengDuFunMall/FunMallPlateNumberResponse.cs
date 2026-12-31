using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.ChengDuFunMall
{
    /// <summary>
    /// 
    /// </summary>
    public class FunMallPlateNumberResponse : ResponseModel<PlateNumberModel>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class PlateNumberModel
    {
        /// <summary>
        /// 
        /// </summary>
        public int number { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> carList { get; set; }
    }
}
