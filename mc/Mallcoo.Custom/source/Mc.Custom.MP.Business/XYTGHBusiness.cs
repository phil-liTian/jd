using Mc.Custom.Entity.XYTGH;
using Mc.Custom.Enum.XYTGH;
using Mc.Custom.MP.Repository.XYTGH;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class XYTGHBusiness : BaseBusiness
    {
        private static XiaoJuRightRepository xiaoJuRightRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<XiaoJuRightRepository>(); }
        }
        private static XiaoJuRightConfigRepository xiaoJuRightConfigRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<XiaoJuRightConfigRepository>(); }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="CarNo"></param>
        /// <param name="UseStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<XiaoJuRight>, long>> GetXiaoJuRightList(long mallid, string CarNo, UseStatus? UseStatus, int pageIndex, int pageSize)
        {
            return await xiaoJuRightRepository.GetXiaoJuRightList(mallid, CarNo, UseStatus, pageIndex, pageSize);
        }
        /// <summary>
        /// 更新权益配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateRightConfig(XiaoJuRightConfig config)
        {
            if (config.Type != 1 && config.Type != 2)
            {
                return new Tuple<bool, string>(false, "参数异常");
            }
            var right = await xiaoJuRightConfigRepository.GetAsync(x => x.MallID == config.MallID&&!x.IsDel);
            if (right==null) //不存在添加
            {
                config.CreateTime = config.UpdateTime = DateTime.Now;
                config.CreatorID = config.UpdatorID = CurrentUser.UserId;
                config.Creator = config.Updator = CurrentUser.UserName;
                await xiaoJuRightConfigRepository.InsertAsync(config);
                return new Tuple<bool, string>(true,"");
            }
            UpdateDefinition<XiaoJuRightConfig> update= Builders<XiaoJuRightConfig>.Update.Set(x => x.UpdateTime,DateTime.Now).Set(x=>x.Updator, CurrentUser.UserName).Set(x => x.UpdatorID, CurrentUser.UserId);
            if (config.Type == 1)
            { //表示修改价格
                if (config.Price <= 0)
                {
                    return new Tuple<bool, string>(false, "减免金额必须大于0元");
                }
                update = Builders<XiaoJuRightConfig>.Update.Set(x => x.Price, config.Price);
            }
            else 
            {
                update = Builders<XiaoJuRightConfig>.Update.Set(x => x.ClearTime, config.ClearTime);

            }
            await xiaoJuRightConfigRepository.UpdateRightAsync(right.ID, update);
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 获取权益详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<XiaoJuRightConfig> GetRightConfig(long mallid) 
        {

            var right = await xiaoJuRightConfigRepository.GetAsync(x => x.MallID == mallid && !x.IsDel);
            if (right == null) //不存在添加
            {
                right = new XiaoJuRightConfig(){ };
            }
            return right;
        }
    }
}
