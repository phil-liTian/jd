using Mallcoo.LiteApp.Business.UserRiskControlClient.Model;
using Mallcoo.LiteApp.Code;

namespace Mallcoo.LiteApp.Business
{
    /// <summary>
    /// 小程序站点的exception
    /// 此异常可以throw到最外面，外层的filter会进行捕捉
    /// </summary>
    public class McException : Exception
    {
        private ApiReponseCode code;
        private string message;

        public ApiReponseCode Code { get { return code; } }
        public override string Message { get { return message; } }

        /// <summary>
        /// 完整的构造函数
        /// </summary>
        /// <param name="_code"></param>
        /// <param name="_message"></param>
        public McException(ApiReponseCode _code, string _message)
        {
            code = _code;
            message = _message;
        }

        /// <summary>
        /// 构造函数，只有code
        /// </summary>
        /// <param name="_code"></param>
        public McException(ApiReponseCode _code) : this(_code, _code.Description())
        {

        }
    }

    public class UserRiskControlException : Exception
    {
        private ApiReponseCode code;
        private string message;

        private InterceptModel data;

        public ApiReponseCode Code { get { return code; } }
        public override string Message { get { return message; } }

        public InterceptModel UserRiskControlData { get { return data; } }
        public UserRiskControlException(ApiReponseCode _code, string _message, InterceptModel _data) : this(_code, _message)
        {
            data = _data;
        }

        /// <summary>
        /// 构造函数，只有code
        /// </summary>
        /// <param name="_code"></param>
        public UserRiskControlException(ApiReponseCode _code) : this(_code, _code.Description())
        {

        }

        public UserRiskControlException(ApiReponseCode _code, string _message) 
        {
            code = _code;
            message = _message;
        }
    }
}
