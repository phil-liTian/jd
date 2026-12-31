using Mc.CatCoupon.API.ClientCode;

namespace Mc.CatCoupon.API.Business
{
    public class McException : Exception
    {
        private APIClientCode code;
        private string message;

        public APIClientCode Code { get { return code; } }
        public override string Message { get { return message; } }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="_code"></param>
        /// <param name="_message"></param>
        public McException(APIClientCode _code, string _message)
        {
            code = _code;
            message = _message;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="_code"></param>
        public McException(APIClientCode _code)
        {
            code = _code;
            message = _code.GetDesc();
        }


    }
}
