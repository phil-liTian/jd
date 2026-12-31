using MallCoo.Framework.MongoDB;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    public class APPAdvertisementService
    {
        private readonly APPAdvertisementRepo appAdvertisementRepo;

        public APPAdvertisementService(APPAdvertisementRepo appAdvertisementRepo)
        {
            this.appAdvertisementRepo = appAdvertisementRepo;
        }

        public async Task<APPAdvertisementResponse> GetAPPAdvertisement(GetAPPAdvertisementRequest request)
        {
            var result = new APPAdvertisementResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            APPAdvertisementModel model = new APPAdvertisementModel();
            var time = DateTime.Now;
            try
            {
                APPAdvertisement entity = null;

                if (request.MallID != 0) { 
                    entity = await appAdvertisementRepo.GetAsync(x => x.MallID == request.MallID && x.ProjectAppID==0 && x.Status == Enum.Status.Normal && x.StartTime < time && x.EndTime >= time, null, t => t.ID, SortType.Descending);
                }
                if (entity == null)
                {
                    if (request.AppID != 0)
                    {
                        entity = await appAdvertisementRepo.GetAsync(x => x.ProjectAppID == request.AppID && x.Status == Enum.Status.Normal && x.StartTime < time && x.EndTime >= time, null, t => t.ID, SortType.Descending);
                    }
                }
                 
                //if (request.MallID > 0)
                //{
                //    entity = await appAdvertisementRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Enum.Status.Normal && x.StartTime < time && x.EndTime >= time, null, t => t.ID, SortType.Descending);
                //}
                //else
                //{
                //    entity = await appAdvertisementRepo.GetAsync(x => x.ProjectAppID == request.AppID && x.Status == Enum.Status.Normal && x.StartTime < time && x.EndTime >= time, null, t => t.ID, SortType.Descending);
                //}

                if (entity != null)
                {
                    model.ID = entity.ID;
                    model.MallID = entity.MallID;
                    model.AdvertisementName = entity.AdvertisementName;
                    model.AdvertisementType = entity.AdvertisementType;
                    model.StartTime = entity.StartTime;
                    model.EndTime = entity.EndTime;
                    model.AnimationEffects = entity.AnimationEffects;
                    model.Url = entity.Url;
                    model.AdvertisementPhoto = entity.AdvertisementPhoto;
                    model.BGColor = entity.BGColor;
                }
                else
                {
                    result.Code = CodeEnum.DataIsNull.GetValue();
                    result.Message = "暂无数据";
                    return result;
                }
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = e.ToString();
            }
            result.Data = model;
            return result;
        }
    }
}
