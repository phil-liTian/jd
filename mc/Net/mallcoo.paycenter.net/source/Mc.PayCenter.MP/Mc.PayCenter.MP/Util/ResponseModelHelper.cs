using Mc.PayCenter.MP.Models;

namespace Mc.PayCenter.MP.Util
{
    public class ResponseModelHelper
    {
        /**
 * 转换类型数据
 */
        public static ResponseModelOld<T> TransformOPServiceResponseToOldResponse<T>(OPService.ContractModel.ResponseModel<T> request)
        {
            ResponseModelOld<T> result = new ResponseModelOld<T>();
            result.Code = (int)request.Code;
            result.Data = request.Data;
            result.Message = request.Message;
            return result;
        }

    }
}
