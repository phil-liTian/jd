namespace Mc.Content.MP.ClientApp.WebSite.Models
{
    public class Customerv3Request
    {
    }

    public class CheckProjectAdvertiseStatusRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public CheckProjectAdvertiseStatusRequest() { }

        public CheckProjectAdvertiseStatusRequest(long mallID)
        {
            MallID = mallID;
        }
    }

    public class Customv3Result<T>
    {
        public T d { get; set; }

        public int m { get; set; }
        public string e { get; set; }
    }

    public class Customerv3Data
    {
        public int bizCode { get; set; }
        public string msg { get; set; }

        public bool data { get; set; }
    }
}
