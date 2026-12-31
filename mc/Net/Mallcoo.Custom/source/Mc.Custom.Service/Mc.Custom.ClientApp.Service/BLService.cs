using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.Gyhgy;
using Mc.Custom.ClientApp.Service.ContractModel.Gyhgy;
using Mc.Custom.Entity.YDYun;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{

    public class BLService
    {
        private static FocusPhotoRepositoryRepo focusPhotoRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<FocusPhotoRepositoryRepo>(); }
        }

        /// <summary>
        /// 查询轮播图
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static async Task<List<FocusPhoto>> GetList(long mallid)
        {
            var filter = FocusPhotoRepositoryRepo.Filter.Where(e => e.MallID == mallid && !e.IsDel && e.Status == Mall.Enum.Status.Normal);
            var sort = FocusPhotoRepositoryRepo.Sort.Descending(e => e.Rank);
            return await focusPhotoRepository.GetListAsync(filter, sort: sort);
        }

        public async Task<FocusPhotoResposeModel> FocusPhotoRepository(long mallid, long uid)
        {
            var focus = await GetList(mallid);
            if (focus == null || !focus.Any())
            {
                return new FocusPhotoResposeModel()
                {
                    Code = 0,
                    Data = null
                };
            }
            var res = focus.FirstOrDefault();

            return new FocusPhotoResposeModel()
            {
                Code = res == null ? 0 : 1,
                Data = new PhotoModel
                {
                    Title = res?.Title,
                    Photo = res?.Photo
                }
            };
        }

        /// <summary>
        /// 根据UID获取商场信息人脸信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallFaceByUserIDResponse> GetMallFaceByUserID(GetMallFaceByUserIDRequest request)
        {
            return await Face.Service.Client.APIClient.GetInstance.GetMallFaceByUserIDAsync(request);
        }
    }
}
