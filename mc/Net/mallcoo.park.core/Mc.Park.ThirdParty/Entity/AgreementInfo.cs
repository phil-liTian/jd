using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class AgreementInfo
    {
        public string agreement_status { get; set; }

        public string agreement_url { get; set; }

        public AgreementInfo(string appId, string car_number)
        {
            agreement_status = "";
            agreement_url = string.Format(
                "https://mycar-parkingplatform.alipay-eco.com/pbizplatform/park/parking/withHold?isvAppId={0}&carNumber={1}",
                appId,
                car_number
                );
        }
    }
}
