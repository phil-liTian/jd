using Mc.MemberPro.ContractModel.Service.V1.Privilege;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 打印机相关
    /// </summary>
    public class PrinterBusiness
    {
        #region GetInstance

        private static Lazy<PrinterBusiness> _instance = new Lazy<PrinterBusiness>(() => new PrinterBusiness());
        public static PrinterBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 打印机
        /// </summary>
        PrinterRepository printerRep => RepositoryContainer.Resolve<PrinterRepository>();

        /// <summary>
        /// 本地打印程序与打印机关系
        /// </summary>
        PpHavePrinterRepository ppHavePrinterRep => RepositoryContainer.Resolve<PpHavePrinterRepository>();

        #endregion

        /// <summary>
        /// 获取产线打印机信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<GetPrinterModel>> GetPrinters(GetPrinterRequest request)
        {
            var ppHavePrinters = ppHavePrinterRep.GetList(x => x.MallID == request.MallID && x.PrintProgramId == request.PrintProgramID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (ppHavePrinters.Count == 0)
            {
                return Result<List<GetPrinterModel>>.Success(new List<GetPrinterModel>());
            }
            var printerIds = ppHavePrinters.Select(x => x.PrinterId).ToList();
            var printers = printerRep.GetList(x => printerIds.Contains(x.ID));
            var data = new List<GetPrinterModel>();
            foreach (var item in printers)
            {
                GetPrinterModel model = ModelConverter.ConvertObject<Printer, GetPrinterModel>(item);
                model.PrintTypeDescList = new List<string>();
                foreach (var it in item.printTypeList ?? new List<Enum.Custom.PrintTypeEnum>())
                {
                    model.PrintTypeDescList.Add(it.GetDescription());
                }
                model.UpdateTime = item.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
                data.Add(model);
            }
            return Result<List<GetPrinterModel>>.Success(data);
        }

        /// <summary>
        /// 保存产线打印机信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result SavePrinter(SavePrinterRequest request, CMSUserSModel user)
        {

            Result checkRes = CheckData(request);
            if (checkRes.Code != CodeEnum.Success) { return checkRes; }

            if (request.ID > 0)
            {
                var entity = printerRep.FindOneAndUpdate(x => x.ID == request.ID && x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal,
                        t => t.Set(x => x.Name, request.Name).Set(x => x.Desc, request.Desc).Set(x => x.printTypeList, request.PrintTypeList)
                        .Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, user.NickName).Set(x => x.UpdatorID, user.ID));
                if (entity == null)
                {
                    return Result.Error(CodeEnum.ParamError,"保存失败");
                }
                return Result.Success("保存成功");
            }

            Printer model=new Printer();
            model.Name = request.Name;
            model.Desc=request.Desc;
            model.MallID=request.MallID;
            model.printTypeList = request.PrintTypeList;
            model.Creator = user.NickName;
            model.CreatorID = user.ID;
            model.Updator = user.NickName;
            model.UpdatorID=user.ID;
            printerRep.Insert(model);
            PpHavePrinter ppHavePrinter = new PpHavePrinter();
            ppHavePrinter.MallID = request.MallID;
            ppHavePrinter.PrinterId = model.ID;
            ppHavePrinter.PrintProgramId = request.PrintProgramID;
            ppHavePrinter.Creator = user.NickName;
            ppHavePrinter.CreatorID = user.ID;
            ppHavePrinter.Updator = user.NickName;
            ppHavePrinter.UpdatorID = user.ID;
            ppHavePrinterRep.Insert(ppHavePrinter);
            return Result.Success($"保存成功");
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckData(SavePrinterRequest request)
        {
            if (request.MallID <= 0 || request.PrintProgramID<=0) {
                return Result.Error(CodeEnum.ParamError,"参数错误");
            }

            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Desc)) {
                return Result.Error(CodeEnum.ParamError, "请填写打印机相关信息");
            }
            request.Name= request.Name.Trim();
            if (request.PrintTypeList == null || request.PrintTypeList.Count == 0) {
                return Result.Error(CodeEnum.ParamError, "请选择打印订单类型");
            }
            return Result.Success();
        }
    }
}
