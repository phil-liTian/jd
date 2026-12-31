using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data.ClientWraper
{
    public interface IUserCenterConfigClientWrap
    {

        /// <summary>
        /// 获取美团会员卡配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<ClientWrapResponse<bool>> GetMeiTuanConfigByMallId(long mallID);
    }
}
