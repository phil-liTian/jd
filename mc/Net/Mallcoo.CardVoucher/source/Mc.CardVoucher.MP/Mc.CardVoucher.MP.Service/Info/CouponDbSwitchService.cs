using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.Basic;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Basic;
using Mc.CardVoucher.MP.Repository.DorisDB;
using MongoDB.Repository;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Info
{
    /// <summary>
    /// 券明细查询service（支持切换db）
    /// </summary>
    public class CouponDbSwitchService
    {
        #region GetInstance
        private static Lazy<CouponDbSwitchService> _lazy = new Lazy<CouponDbSwitchService>(() => { return new CouponDbSwitchService(); });
        public static CouponDbSwitchService GetInstance => _lazy.Value;
        private CouponDbSwitchService() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券详细信息服务
        /// </summary>
        private CardVoucherInfoService cviService = new CardVoucherInfoService();

        /// <summary>
        /// 卡券信息 - ES - 仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync_ES couponEsRep
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync_ES>(); }
        }

        /// <summary>
        /// 卡券信息 - Doris - 仓储
        /// </summary>
        private CardVoucherInfoRepository_Doris couponDorisRep => RepositoryContainer.Resolve<CardVoucherInfoRepository_Doris>();

        /// <summary>
        /// 开关配置仓储
        /// </summary>
        private SwitchConfigRepository switchConfigRep => RepositoryContainer.Resolve<SwitchConfigRepository>();
        #endregion

        #region 券核销分页查询[后台]

        /// <summary>
        /// 分页查询[后台]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Tuple<List<CardVoucherInfo>, long>> GetMPVerificationPageList(VoucherDetailsListView param)
        {
            SwitchConfig config = await GetConfigByEsDoris();
            if (config.SwitchState == SwitchBusiness.ES_DORIS_SWITCH_STATE_Doris)
            {
                return await couponDorisRep.GetMPVerificationPageList(param);
            }
            else
            {
                return await couponEsRep.GetMPVerificationPageList(param);
            }
        }
        #endregion

        #region 分页查询[后台]-页码分页
        /// <summary>
        /// 分页查询[后台]
        /// </summary>
        /// <param name="param">券明细查询条件DTO</param>
        /// <returns></returns>
        public async Task<Tuple<List<CardVoucherInfo>, long>> GetPageList(VoucherDetailsListView param)
        {
            SwitchConfig config = await GetConfigByEsDoris();
            if (config.SwitchState == SwitchBusiness.ES_DORIS_SWITCH_STATE_Doris)
            {
                return await couponDorisRep.GetPageList(param);
            }
            else
            {
                return await couponEsRep.GetPageList(param);
            }
        }
        #endregion

        #region 分页查询[后台]-无页码分页（上一页下一页）
        /// <summary>
        /// 分页查询[后台]
        /// </summary>
        /// <param name="param">券明细查询条件DTO</param>
        /// <returns></returns>
        public async Task<Tuple<List<CardVoucherInfo>, long>> GetPageWithOutPageNumber(VoucherDetailsListViewNoNumber param)
        {
            SwitchConfig config = await GetConfigByEsDoris();
            if (config.SwitchState == SwitchBusiness.ES_DORIS_SWITCH_STATE_Doris)
            {
                return await couponDorisRep.GetPageWithOutPageNumber(param);
            }
            else
            {
                return await couponEsRep.GetPageWithOutPageNumber(param);
            }
        }
        #endregion

        #region 券明细列表导出查询
        /// <summary>
        /// 券明细列表导出查询
        /// </summary>
        /// <param name="selectWhereJson"></param>
        /// <param name="limit"></param>
        /// <param name="searchAfterID"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetExportList(string selectWhereJson, int limit, long? searchAfterID)
        {
            SwitchConfig config = await GetConfigByEsDoris();
            if (config.SwitchState == SwitchBusiness.ES_DORIS_SWITCH_STATE_Doris)
            {
                VoucherDetailsListViewNoNumber param = Newtonsoft.Json.JsonConvert.DeserializeObject<VoucherDetailsListViewNoNumber>(selectWhereJson);
                return await couponDorisRep.GetExportList(param, limit, searchAfterID);
            }
            else
            {
                var tup_CouponList = await couponEsRep.GetExportList(selectWhereJson, limit, searchAfterID);
                return tup_CouponList.Item1;
            }
        }
        /// <summary>
        /// 获取要导出的总数量
        /// </summary>
        /// <param name="selectWhereJson"></param>
        /// <returns></returns>
        public async Task<long> GetExportCount(string selectWhereJson)
        {
            SwitchConfig config = await GetConfigByEsDoris();
            if (config.SwitchState == SwitchBusiness.ES_DORIS_SWITCH_STATE_Doris)
            {
                VoucherDetailsListViewNoNumber param = Newtonsoft.Json.JsonConvert.DeserializeObject<VoucherDetailsListViewNoNumber>(selectWhereJson);
                return await couponDorisRep.GetExportCount(param);
            }
            else
            {
                return await couponEsRep.GetExportCount(selectWhereJson);
            }
        }

        #endregion


        #region 获取查询条件

        /// <summary>
        /// 获取查询条件拼接成的json字符串
        /// </summary>
        /// <param name="param">券明细查询条件DTO</param>
        /// <returns></returns>
        public async Task<string> GetSelectWhereJson(VoucherDetailsListViewBase param)
        {
            SwitchConfig config = await GetConfigByEsDoris();
            if (config.SwitchState == SwitchBusiness.ES_DORIS_SWITCH_STATE_Doris)
            {
                return Newtonsoft.Json.JsonConvert.SerializeObject(param);
                //return couponDorisRep.GetSelectWhereJson(param);
            }
            else
            {
                return couponEsRep.GetSelectWhereJson(param);
            }
        }
        #endregion



        #region 猫管家券核销列表导出任务用

        /// <summary>
        /// 猫管家券核销列表导出任务用 - 列表分页
        /// </summary>
        /// <param name="request">查询条件对象</param>
        /// <param name="pageSize">每页条数</param>
        /// <param name="pageIndex">当前页码</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetUseDetailList(UseDetailExportParam request, int pageIndex, int pageSize)
        {
            SwitchConfig config = await GetConfigByEsDoris();
            if (config.SwitchState == SwitchBusiness.ES_DORIS_SWITCH_STATE_Doris)
            {
                return await couponDorisRep.GetUseDetailList(request, pageIndex, pageSize);
            }
            else
            {
                return await couponEsRep.GetUseDetailList(request, pageIndex, pageSize);
            }
        }

        /// <summary>
        /// 猫管家券核销列表导出任务用 - 总数据量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long> GetUseDetailListTotalCount(UseDetailExportParam request)
        {
            SwitchConfig config = await GetConfigByEsDoris();
            if (config.SwitchState == SwitchBusiness.ES_DORIS_SWITCH_STATE_Doris)
            {
                return await couponDorisRep.GetUseDetailListTotalCount(request);
            }
            else
            {
                return await couponEsRep.GetUseDetailListTotalCount(request);
            }
        }

        #endregion



        #region switch配置处理
        /// <summary>
        /// 获取es/doris的配置
        /// </summary>
        /// <returns></returns>
        private async Task<SwitchConfig> GetConfigByEsDoris()
        {
            SwitchConfig config = await switchConfigRep.GetByName(SwitchBusiness.ES_DORIS_SWITCH_NAME);
            if (config == null)
            {
                //没配置时默认走es
                config = new SwitchConfig()
                {
                    TypeName = SwitchBusiness.ES_DORIS_SWITCH_NAME,
                    SwitchState = SwitchBusiness.ES_DORIS_SWITCH_STATE_ES
                };
            };

            return config;
        }

        /// <summary>
        /// 新增一条指定配置
        /// </summary>
        /// <param name="name"></param>
        /// <param name="state"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task<ContractModel.Result> AddConfig(SwitchConfigRequest request)
        {
            SwitchConfig config = await switchConfigRep.GetByName(request.TypeName);
            if (config != null)
            {
                return new ContractModel.Result() { Code = Enum.Code.DataAlreadyExists, Message = "配置已存在，无法新增" };
            }

            SwitchConfig entity = new SwitchConfig()
            {
                TypeName = request.TypeName,
                SwitchState = request.SwitchState,
                Desc = request.Desc,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };
            await switchConfigRep.Add(entity);

            return new ContractModel.Result();
        }
        /// <summary>
        /// 修改指定配置
        /// </summary>
        /// <param name="name"></param>
        /// <param name="state"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task<ContractModel.Result> UpdateConfig(SwitchConfigRequest request)
        {
            SwitchConfig config = await switchConfigRep.GetByName(request.TypeName);
            if (config == null)
            {
                return new ContractModel.Result() { Code = Enum.Code.DataEmpty, Message = "未找到对应配置数据" };
            }

            await switchConfigRep.UpdateByName(request.TypeName, request.SwitchState, request.Desc);
            return new ContractModel.Result();
        }

        #endregion
    }
}
