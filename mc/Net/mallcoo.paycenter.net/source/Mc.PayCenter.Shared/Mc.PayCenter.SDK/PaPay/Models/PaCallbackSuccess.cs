namespace Mc.PayCenter.SDK.PaPay.Models
{
    public class PaCallbackSuccess:PaPayBase
    {
        [HttpParam("successLable")]
        public string SuccessLable { get; set; }

        public PaCallbackSuccess()
        {
            SuccessLable = "S";
        }
    }
}
