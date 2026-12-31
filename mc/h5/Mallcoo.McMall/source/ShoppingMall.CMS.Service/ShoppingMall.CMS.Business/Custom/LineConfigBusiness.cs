using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    public class LineConfigBusiness
    {
        #region GetInstance

        private static Lazy<LineConfigBusiness> _instance = new Lazy<LineConfigBusiness>(() => new LineConfigBusiness());
        public static LineConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 产线配置
        /// </summary>
        PrintProgramRepository printProgramRep => RepositoryContainer.Resolve<PrintProgramRepository>();
        /// <summary>
        /// 打印任务
        /// </summary>
        PrintTaskRepository printTaskRep => RepositoryContainer.Resolve<PrintTaskRepository>();

        /// <summary>
        /// 车间配置
        /// </summary>
        WorkShopPrintConfigRepository workShopPrintConfigRep => RepositoryContainer.Resolve<WorkShopPrintConfigRepository>();

        #region 查询产线配置
        /// <summary>
        /// 查询产线配置
        /// </summary>
        /// <param name="request">产线配置</param>
        /// <returns></returns>
        public Result<GetLineConfigListResponse> GetLineList(GetLineConfigListRequest request)
        {
            var result = new Result<GetLineConfigListResponse>();
            var response = new GetLineConfigListResponse();

            var list = printProgramRep.GetList(request.MallID);
            if(list == null ||list.Count < 1)
            {
                result.Data = response;
                return result;
            }

            response.TotalCount = list.Count;
            
            GetLineConfigListDto dto;
            foreach (var item in list)
            {
                dto = new GetLineConfigListDto();
                dto.ID = item.ID;
                dto.No = item.No;
                dto.MallID = item.MallID;
                dto.Name = item.Name;
                dto.AreaNo = item.AreaNo;
                dto.Updator = item.Updator;
                dto.WorkShopType = item.WorkShopType;
                dto.UpdateTime = item.UpdateTime.HasValue ? item.UpdateTime.Value : item.CreateTime;
                dto.Status = (int)item.Status;
                response.LineConfigDtos.Add(dto);
            }
            result.Data = response;
            return result;
        }
        #endregion

        #region 状态变更
        /// <summary>
        /// 状态更改
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result ChangeStatus(ChangeStatusRequest request,long userId,string userName)
        {
            var result = new Result();
            if(request.LineID < 1)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
            }            
            //如果下线产线 则需要把当前产线的任务调整到能正常使用的状态 若没有则不让下线
            if (request.LineStatus == 1 && request.ChangeStatus != -1)
            {
                var list = printProgramRep.GetList(request.MallID, true);
                if(list == null || list.Count < 1)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "没有可下线的产线";
                    return result;
                }
                if (list.Count == 1)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "只有一条可用的产线，无法禁用";
                    return result;
                }
            }
            var lineConfig = printProgramRep.Get(id: request.LineID);
            if(lineConfig == null || lineConfig.ID < 1)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "产线不存在";
                return result;
            }
            var lineChangeEn = printProgramRep.UpdateStatus(id: request.LineID, lineStatus: request.LineStatus, changeStatus: request.ChangeStatus,userId:userId,userName:userName);
            if(lineChangeEn == null || lineChangeEn.ID < 1)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "状态变更失败";
                return result;
            }
            //如果下线产线 则需要把当前产线的任务调整到能正常使用的状态
            if(request.LineStatus == 1 && request.ChangeStatus != -1)
            {
                var list = printProgramRep.GetList(request.MallID, true);
                if(list!=null && list.Count>0)
                {
                    if(!list[0].AreaNo.Equals(lineConfig.AreaNo))
                    {
                        printTaskRep.ResetPrintTaskByAreaNo(mallID: request.MallID, originalAreaNo: lineConfig.AreaNo, areaNo: list[0].AreaNo);
                    }
                }
            }
            return result;
        }
        #endregion

        /// <summary>
        /// 产线配置保存
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public Result SavePrintProgram(SavePrintProgramRequest request, long userId, string userName) {
            if (request.MallID <= 0 ||request.WorkShopType<=0 || string.IsNullOrWhiteSpace(request.No)
                || string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.AreaNo)) {
                return Result.Error(CodeEnum.ParamError,"参数错误");
            }
            var entity = new PrintProgram();
            if (request.ID > 0) {
                entity= printProgramRep.Get(x => x.MallID == request.MallID && x.ID == request.ID);
                if (entity == null) {
                    return Result.Error(CodeEnum.ParamError, "参数错误,未查询到指定数据");
                }
                if (entity.Status == 1) {
                    return Result.Error(CodeEnum.Error, "请先禁用后重试");
                }
                printProgramRep.UpdateOne(x => x.ID == entity.ID, x => x.Set(t => t.Name, request.Name).Set(t=>t.No,request.No)
                .Set(t => t.AreaNo, request.AreaNo).Set(t=>t.WorkShopType,request.WorkShopType)
                .Set(t=>t.UpdateTime,DateTime.Now).Set(t=>t.Updator,userName).Set(t=>t.UpdatorID,userId));
                return Result.Success();
            }
            entity.MallID=request.MallID;
            entity.Name=request.Name;
            entity.No=request.No;
            entity.AreaNo=request.AreaNo;
            entity.WorkShopType=request.WorkShopType;
            entity.CreatorID = userId;
            entity.Updator = userName;
            entity.UpdatorID = userId;
            printProgramRep.Insert(entity);
            return Result.Success();
        }


        /// <summary>
        /// 保存车间配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public Result SaveWorkShopConfig(SaveWorkShopRequest request, long userId, string userName) {
            if (request.MallID <= 0 || request.WorkShopType <= 0 || (request.LogisticyType !=(int) ThirdApiType.SF_ChangSha && request.LogisticyType != (int)ThirdApiType.SF_JiShou) || string.IsNullOrWhiteSpace(request.Sender)
                   || string.IsNullOrWhiteSpace(request.SendAddress) || string.IsNullOrWhiteSpace(request.SenderMobile))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }

            if (request.PrintAct && string.IsNullOrWhiteSpace(request.ActLink)) {
                return Result.Error(CodeEnum.ParamError, "参数错误,请配置活动相关信息");
            }
            if (!request.PrintAct) {
                request.ActLink = "";
            }
            var entity = workShopPrintConfigRep.Get(x => x.MallID == request.MallID && x.WorkShopType == request.WorkShopType);
            if (entity != null)
            {
                workShopPrintConfigRep.UpdateOne(x => x.ID == entity.ID, x => x.Set(t => t.SendAddress, request.SendAddress).Set(t => t.Sender, request.Sender)
                .Set(t => t.SenderMobile, request.SenderMobile).Set(t => t.WorkShopType, request.WorkShopType).Set(t=>t.LogisticyType,request.LogisticyType)
                .Set(t=>t.PrintAct,request.PrintAct).Set(t=>t.ActLink,request.ActLink)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, userName).Set(t => t.UpdatorID, userId));
                return Result.Success();
            }
            entity = new WorkShopPrintConfig();
            entity.MallID = request.MallID;
            entity.SendAddress = request.SendAddress;
            entity.Sender = request.Sender;
            entity.SenderMobile = request.SenderMobile;
            entity.WorkShopType = request.WorkShopType;
            entity.LogisticyType = request.LogisticyType;
            entity.PrintAct = request.PrintAct;
            entity.ActLink = request.ActLink;
            entity.CreatorID = userId;
            entity.Updator = userName;
            entity.UpdatorID = userId;
            workShopPrintConfigRep.Insert(entity);
            return Result.Success();

        }

        /// <summary>
        /// 获取车间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetWorkShopConfigModel> GetWorkShopConfig(GetWorkShopConfigRequest request) {
            var info = workShopPrintConfigRep.Get(x => x.MallID == request.MallID && x.WorkShopType == request.WorkShopType)??new WorkShopPrintConfig();
            var data = ModelConverter.ConvertObject<WorkShopPrintConfig, GetWorkShopConfigModel>(info);
            return Result<GetWorkShopConfigModel>.Success(data);
        }
    }
}
