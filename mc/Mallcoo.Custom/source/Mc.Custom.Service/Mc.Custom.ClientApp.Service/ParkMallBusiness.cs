using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.ParkMall;
using Mc.Custom.Entity.ParkMall;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class ParkMallBusiness : BaseBusiness
    {

        MLong_CustomRepostory<ShareItConfig> ShareItConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ShareItConfig>>();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        public async Task<ShareItConfigResponse> GetShareItConfig(BaseMallIdRequest request)
        {
            ShareItConfigResponse result = new ShareItConfigResponse();
            var entity = await ShareItConfigRepostory.GetAsync(x => x.MallID == request.Mallid);
            if (entity != null)
            {
                result = new ShareItConfigResponse()
                {
                    Begin = entity.Begin,
                    End = entity.End,
                    PosterImg = entity.PosterImg,
                    PosterTitle = entity.PosterTitle,
                    ShareItImg = entity.ShareItImg,
                    ShareItTitle = entity.ShareItTitle
                };
            }
            return result;
        }
    }
}
