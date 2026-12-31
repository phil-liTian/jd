
using Mc.DataAccess.Model.Segment;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using model=Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Model;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Basic;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.DataAccess.Model.MallTags;
using System.Linq;

namespace Mc.OpenPlatform.ClientApp.Service.BI
{
    /// <summary>
    /// BI项目数据 访问量非常高
    /// </summary>
    public class BIProjectService
    {
        /// <summary>
        /// 项目标签列表查询
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        public async Task<APIResponse<List<model.MallTagModel>>> GetMallTags(MallTagsParam param, long mallID)
        {
            if (param == null)
            {
                return ResponseBuilder.Create<List<model.MallTagModel>>(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse<List<model.MallTagModel>>();

            //var response = await Mc.DataAccess.Client.ApiClient.GetInstance.GetMallTagsAsync(new MallTagsRequest
            //{
            //    MallID = mallID,
            //    IsShowGroup = param.IsShowGroup
            //});
            var response = await Mc.BIOpenApi.Client.ApiClient.GetInstance.GetMallTagsAsync(new MallTagsRequest
            {
                MallID = mallID,
                IsShowGroup = param.IsShowGroup
            });
            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }

            result.Code = 1;
            result.Data = response.Data.Select(x => new model.MallTagModel()
            {
                ProjectId = x.ProjectId,
                ProjectName = x.ProjectName,
                ProjectType = x.ProjectType,
                DefaultTags = x.DefaultTags,
                CustomTags = x.CustomTags,
                ThirdPartyTags = x.ThirdPartyTags

            }).ToList();
            result.Message = response.Message;


            return result;
        }


        /// <summary>
        /// 获取项目标签人数
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<model.SegmentModel>> GetSegment(SegmentParam param)
        {
            if (param == null)
            {
                return ResponseBuilder.Create<model.SegmentModel>(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse<model.SegmentModel>();

            //var response = await Mc.DataAccess.Client.ApiClient.GetInstance.GetSegmentAsync(new SegmentRequest
            //{
            //    SegmentID = param.SegmentID
            //});
            var response = await Mc.BIOpenApi.Client.ApiClient.GetInstance.GetSegmentAsync(new SegmentRequest
            {
                SegmentID = param.SegmentID
            });
            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }

            var segment = new model.SegmentModel()
            {
                Name= response.Data.Name,
                ExecuteCount= response.Data.ExecuteCount
            };

            result.Code = 1;
            result.Data = segment;
            result.Message = response.Message;


            return result;
        }

    }

}
