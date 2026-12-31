package com.jd.mallcoo.service.core.service.openapi;

import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.common.serviceclientcode.ClientCode_OpenAPI;
import com.jd.mallcoo.common.utils.DurationUtil;
import com.jd.mallcoo.common.utils.TimeHelper;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.CardVoucherType;
import com.jd.mallcoo.enums.basic.IndateType;
import com.jd.mallcoo.pojo.basic.PutInChannel;
import com.jd.mallcoo.pojo.info.EDGetCouponRecord;
import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.pojo.rule.PutInCouponManage;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.OpenAPIResponse;
import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.GetAllPut_Out;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.GetAllPutByPageModel;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.GetAllPutByRuleModel;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.GetPutInCouponRuleManageModel;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetAllPutByPageParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetAllPutByRuleParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetPutInCouponRuleManageParam;
import com.jd.mallcoo.service.contract.dto.v2.openapi.model.GetPutInCouponRuleManageModelV2;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.record.EDGetCouponRecordRepository;
import com.jd.mallcoo.service.core.repository.rule.CouponRuleRepository;
import com.jd.mallcoo.service.core.repository.rule.PutInChannelRepository;
import com.jd.mallcoo.service.core.repository.rule.PutInCouponManageRepository;
import com.jd.mallcoo.service.core.service.othersys.MallService;
import com.jd.mallcoo.service.core.service.rule.GetRuleInfoService;
import com.jd.mallcoo.service.inner.contract.v1.rule.model.InnerRuleInfoModel;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class OpenPutInService {


    @Autowired
    private MallService mallService;

    @Autowired
    private PutInCouponManageRepository picmRepo;

    @Autowired
    private EDGetCouponRecordRepository edGetRepo;

    @Autowired
    private CouponRuleRepository ruleRepo;

    @Autowired
    private GetRuleInfoService getRuleInfoService;

    @Autowired
    private PutInChannelRepository picRepo;

    // 获取券模板与对应投放库存信息接口【第三方平台专用】
    public APIResponse<List<GetPutInCouponRuleManageModel>> getPutInCouponRuleManage(GetPutInCouponRuleManageParam param) throws Exception {
        APIResponse<List<GetPutInCouponRuleManageModel>> result = new APIResponse<>();

        // 参数判断
        OpenAPIResponse<List<PutInCouponManage>> checkParamResult = checkParam(param);
        if (checkParamResult.getCode() != ClientCode_OpenAPI.Success.getCode()) {
            result.setCode(checkParamResult.getCode());
            result.setMessage(checkParamResult.getMessage());
            return result;
        }
        List<PutInCouponManage> picmList = checkParamResult.getData();

        // 通过卡券模板ID查询卡券模板信息
        List<Long> CVRIDList = picmList.stream().map(PutInCouponManage::getCouponCenterRuleID).collect(Collectors.toList());
        List<CouponRule> CVRList = ruleRepo.getListByIDsAndMall(CVRIDList,param.getMallID());
        if (CVRList == null || CVRList.isEmpty()) {
            result.setCode(APIClientCode.ParamError.getCode());
            result.setMessage(APIClientCode.ParamError.getDesc() + "...");
            return result;
        }
        List<InnerRuleInfoModel> ruleInfoList = getRuleInfoService.getRuleListByIDs(CVRList,false);
        if (ruleInfoList == null || ruleInfoList.isEmpty()) {
            result.setCode(APIClientCode.DataIsNull.getCode());
            result.setMessage("券模板" + APIClientCode.DataIsNull.getDesc());
            return result;
        }

        // 查询当天的领取记录
        List<EDGetCouponRecord> edgcrList = edGetRepo.getList(param.getMallID(), picmList.stream().map(PutInCouponManage::getId).collect(Collectors.toList()), TimeHelper.getDaysNumber());

        // 获取商场名称
        String mallName = mallService.getMallName(param.getMallID());

        // 拼接返回值
        result.setData(new ArrayList<>());
        for (PutInCouponManage item : picmList) {
            InnerRuleInfoModel ruleInfo = ruleInfoList.stream().filter(x -> x.getRuleID() == item.getCouponCenterRuleID()).findFirst().orElse(null);

            GetPutInCouponRuleManageModel model = new GetPutInCouponRuleManageModel();
            model.setPICMID(CouponBusiness.picmIDEncrypt(item.getId()));
            model.setEPMaxGet(item.getEPMaxGet());
            model.setEDMaxGet(item.getEDMaxGet());
            model.setIsEDMaxGetInfinite(item.getIsEDMaxGetInfinite());
            model.setIsEPMaxGetInfinite(item.getIsEPMaxGetInfinite());
            EDGetCouponRecord edgcr = edgcrList.stream().filter(item1 -> item1.getPICMID() == item.getId()).findFirst().orElse(null);
            model.setEDMaxGetOverplus(edgcr == null ? item.getEDMaxGet() : (item.getEDMaxGet() - edgcr.getCount()));
            model.setStoreCount(item.getStoreCount());
            model.setStoreOverGount(item.getStoreOverGount());
            model.setConsumerHotline(ruleInfo.getConsumerHotline());
            model.setCouponDesc(CouponBusiness.generateCouponDesc(CommonEnum.getEnum(ruleInfo.getType(), CardVoucherType.class), ruleInfo.getDiscountAmount(), ruleInfo.getInsteadMoney(), ruleInfo.getInsteadTime(), ruleInfo.getDeductible(), ruleInfo.getReduceMoney(), ruleInfo.getExchangeInfo(), ruleInfo.getYouHuiInfo(), ruleInfo.getDesc()));
            model.setCouponName(ruleInfo.getName());
            model.setCouponRuleNo(ruleInfo.getRuleNo());
            model.setCouponSubtitle(ruleInfo.getSubtitle());
            model.setCouponType(ruleInfo.getType());
            model.setDelayEffectiveDays(ruleInfo.getDelayEffectiveDays());
            model.setDPTList(ruleInfo.getDPTList());
            model.setEffectiveDays(ruleInfo.getEffectiveDays());
            model.setFixedDateBegin(ruleInfo.getFixedDateBegin());
            model.setFixedDateEnd(ruleInfo.getFixedDateEnd());
            model.setIndateType(ruleInfo.getIndateType());
            model.setDateCycleType(ruleInfo.getDateCycleType());
            model.setIsFixedDate(model.getIndateType() == IndateType.Fixed.getCode());
            model.setIsEmptyValidityDate(model.getIndateType() == IndateType.Empty.getCode());
            model.setDelayEffectiveTime(DurationUtil.convert(ruleInfo.getDelayEffectiveTime()));
            model.setEffectiveTime(DurationUtil.convert(ruleInfo.getEffectiveTime()));
            model.setIsPwdForVerify(ruleInfo.getIsPwdForVerify());
            model.setJoinShopList(ruleInfo.getJoinShopList());
            model.setMallID(param.getMallID());
            model.setMallName(mallName);
            model.setOperationTips(ruleInfo.getOperationTips());
            model.setPartTimeList(ruleInfo.getPartTimeList());
            model.setShowType(ruleInfo.getShowType());
            model.setUseDesc(ruleInfo.getUseDesc());
            model.setVerification((int) ruleInfo.getVerification());
            result.getData().add(model);
        }

        result.setCode(APIClientCode.Success.getCode());
        result.setMessage(APIClientCode.Success.getDesc());
        return result;
    }

    // 获取券模板与对应投放库存信息接口【第三方平台专用】V2
    public OpenAPIResponse<List<GetPutInCouponRuleManageModelV2>> getPutInCouponRuleManageV2(GetPutInCouponRuleManageParam param) throws Exception {
        OpenAPIResponse<List<GetPutInCouponRuleManageModelV2>> result = new OpenAPIResponse<>();

        // 参数判断
        OpenAPIResponse<List<PutInCouponManage>> checkParamResult = checkParam(param);
        if (checkParamResult.getCode() != ClientCode_OpenAPI.Success.getCode()) {
            result.setCode(checkParamResult.getCode());
            result.setMessage(checkParamResult.getMessage());
            return result;
        }
        List<PutInCouponManage> picmList = checkParamResult.getData();

        // 通过卡券模板ID查询卡券模板信息
        List<Long> CVRIDList = picmList.stream().map(PutInCouponManage::getCouponCenterRuleID).collect(Collectors.toList());
        List<CouponRule> CVRList = ruleRepo.getListByIDsAndMall(CVRIDList,param.getMallID());
        if (CVRList == null || CVRList.isEmpty()) {
            result.setCode(ClientCode_OpenAPI.ParameterError.getCode());
            result.setMessage(ClientCode_OpenAPI.ParameterError.getDesc() + "...");
            return result;
        }
        List<InnerRuleInfoModel> ruleInfoList = getRuleInfoService.getRuleListByIDs(CVRList,false);
        if (ruleInfoList == null || ruleInfoList.isEmpty()) {
            result.setCode(ClientCode_OpenAPI.DataIsNull.getCode());
            result.setMessage("券模板" + ClientCode_OpenAPI.DataIsNull.getDesc());
            return result;
        }

        // 查询当天的领取记录
        List<EDGetCouponRecord> edgcrList = edGetRepo.getList(param.getMallID(), picmList.stream().map(PutInCouponManage::getId).collect(Collectors.toList()), TimeHelper.getDaysNumber());

        // 获取商场名称
        String mallName = mallService.getMallName(param.getMallID());

        // 拼接返回值
        result.setData(new ArrayList<>());
        for (PutInCouponManage picm : picmList) {
            GetPutInCouponRuleManageModelV2 model = getModelV2(ruleInfoList, edgcrList, picm);
            model.setMallName(mallName);
            result.getData().add(model);
        }

        result.setCode(ClientCode_OpenAPI.Success.getCode());
        result.setMessage(ClientCode_OpenAPI.Success.getDesc());
        return result;
    }

    // 获取返回ModelV2
    private GetPutInCouponRuleManageModelV2 getModelV2(List<InnerRuleInfoModel> ruleInfoList, List<EDGetCouponRecord> edgcrList, PutInCouponManage picm) throws Exception {
        InnerRuleInfoModel ruleInfo = ruleInfoList.stream().filter(x -> x.getRuleID() == picm.getCouponCenterRuleID()).findFirst().orElse(null);

        GetPutInCouponRuleManageModelV2 model = CouponMapping.INSTANCE.mapInnerRuleInfoModelToGetPutInCouponRuleManageModelV2(ruleInfo);

        model.setPICMID(CouponBusiness.picmIDEncrypt(picm.getId()));
        model.setEPMaxGet(picm.getEPMaxGet());
        model.setEDMaxGet(picm.getEDMaxGet());
        model.setEPEDMaxGet(picm.getEPEDMaxGet());
        model.setIsEDMaxGetInfinite(picm.getIsEDMaxGetInfinite());
        model.setIsEPMaxGetInfinite(picm.getIsEPMaxGetInfinite());
        model.setIsEPEDMaxGetInfinite(picm.getIsEPEDMaxGetInfinite());
        EDGetCouponRecord edgcr = edgcrList.stream().filter(item1 -> item1.getPICMID() == picm.getId()).findFirst().orElse(null);
        model.setEDMaxGetOverplus(edgcr == null ? picm.getEDMaxGet() : (picm.getEDMaxGet() - edgcr.getCount()));
        model.setStoreCount(picm.getStoreCount());
        model.setStoreOverCount(picm.getStoreOverGount());
        model.setDesc(CouponBusiness.generateCouponDesc(CommonEnum.getEnum(ruleInfo.getType(),CardVoucherType.class), ruleInfo.getDiscountAmount(), ruleInfo.getInsteadMoney(), ruleInfo.getInsteadTime(), ruleInfo.getDeductible(), ruleInfo.getReduceMoney(), ruleInfo.getExchangeInfo(), ruleInfo.getYouHuiInfo(), ruleInfo.getDesc()));
        if (model.getIsEPEDMaxGetInfinite() == null) {
            model.setIsEPEDMaxGetInfinite(true);
        }
        return model;
    }

    // 获取券模板与对应投放库存信息接口【第三方平台专用】 入参校验
    private OpenAPIResponse<List<PutInCouponManage>> checkParam(GetPutInCouponRuleManageParam param) {
        OpenAPIResponse<List<PutInCouponManage>> result = new OpenAPIResponse<>();

        // 必填值判断
        if (param.getPicmIDList() == null || param.getPicmIDList().isEmpty() || param.getMallID() < 1) {
            result.setCode(ClientCode_OpenAPI.ParameterError.getCode());
            result.setMessage(ClientCode_OpenAPI.ParameterError.getDesc() + ".");
            return result;
        }

        List<Long> PICMIDList;

        try {
            PICMIDList = CouponBusiness.picmIDDecrypt(param.getPicmIDList());
        } catch (Exception e) {
            result.setCode(ClientCode_OpenAPI.ParameterError.getCode());
            result.setMessage(ClientCode_OpenAPI.ParameterError.getDesc() + "..");
            return result;
        }

        // 获取投放数据
        List<PutInCouponManage> picmList = picmRepo.getListByIDs(param.getMallID(), 0, PICMIDList);
        if (picmList == null || picmList.isEmpty()) {
            result.setCode(ClientCode_OpenAPI.ParameterError.getCode());
            result.setMessage(ClientCode_OpenAPI.ParameterError.getDesc() + "...");
            return result;
        }

        result.setData(picmList);
        return result;
    }


    /**
     * 获取指定券模板下所有的投放信息【第三方平台专用】
     *
     * @param request 请求参数
     * @return 投放信息响应
     */
    public OpenAPIResponse<GetAllPutByRuleModel> getAllPutByRule(GetAllPutByRuleParam request) throws Exception {
        OpenAPIResponse<GetAllPutByRuleModel> response = new OpenAPIResponse<>();
        // 基础入参校验
        if (request == null || StringUtils.isBlank(request.getRuleNo())) {
            return response.setFail(ClientCode_OpenAPI.ParameterError,null);
        }

        // 获取对应券模板
        InnerRuleInfoModel rule = getRuleForNo(request);
        if (rule == null) {
            return response.setFail(ClientCode_OpenAPI.DataError,null);
        }

        // 券投放信息集合
        List<PutInCouponManage> picmList = picmRepo.getAllByRule(request.getMallID(), rule.getRuleID());
        // 获取其对应的所有投放渠道信息
        List<PutInChannel> picList = picRepo.getListByIDs(picmList.stream().map(PutInCouponManage::getPutInChannelID).collect(Collectors.toList()));

        // 拼接结果集
        response.setData(getAllPutByRuleModel(rule, picmList, picList));

        return response;
    }

    /**
     * 拼接结果集
     *
     * @param rule 券规则
     * @param picmList 投放管理列表
     * @param picList 投放渠道列表
     * @return 结果模型
     */
    private GetAllPutByRuleModel getAllPutByRuleModel(InnerRuleInfoModel rule, List<PutInCouponManage> picmList, List<PutInChannel> picList) throws Exception {
        GetAllPutByRuleModel model = new GetAllPutByRuleModel();
        model.setName(rule.getRuleNo());
        model.setStoreCount(rule.getStoreCount());
        model.setStoreOverCount(rule.getStoreOverCount());
        model.setPutList(new ArrayList<>());

        for (PutInCouponManage picm : picmList) {
            PutInChannel pic = picList.stream()
                    .filter(x -> x.getId() == picm.getPutInChannelID())
                    .findFirst()
                    .orElse(null);

            GetAllPut_Out putOut = new GetAllPut_Out();
            putOut.setID(CouponBusiness.picmIDEncrypt(picm.getId()));
            putOut.setStoreCount(picm.getStoreCount());
            putOut.setStoreOverCount(picm.getStoreOverGount());
            putOut.setPutInChannelID(picm.getPutInChannelID());
            putOut.setPutInChannelName(pic != null ? pic.getName() : null);
            putOut.setThirdPartyID(picm.getThirdPartyID());
            putOut.setThirdPartyName(picm.getThirdPartyName());
            putOut.setThirdPartyItemID(picm.getThirdPartyItemID());
            putOut.setCreateTime(picm.getCreateTime());

            model.getPutList().add(putOut);
        }

        return model;
    }

    /**
     * 根据编号获取对应券模板信息
     *
     * @param request 请求参数
     * @return 券规则信息模型
     */
    private InnerRuleInfoModel getRuleForNo(GetAllPutByRuleParam request) {
        // 获取其对应的券中心模板
        CouponRule rule = ruleRepo.getByRuleNo(request.getMallID(), request.getRuleNo());
        if (rule == null) {
            return null;
        }

        List<InnerRuleInfoModel> ruleList = getRuleInfoService.getRuleListByIDs(Arrays.asList(rule),false);
        if (ruleList == null || ruleList.isEmpty()) {
            return null;
        }

        return ruleList.get(0);
    }

    /**
     * 分页获取指定商场所有的投放信息【第三方平台专用】
     *
     * @param request 请求参数
     * @return 投放信息列表
     */
    public OpenAPIResponse<List<GetAllPutByPageModel>> getAllPutByPage(GetAllPutByPageParam request) throws Exception {
        OpenAPIResponse<List<GetAllPutByPageModel>> response = new OpenAPIResponse<>();

        // 基础入参校验
        if (request == null || request.getPageIndex() <= 0 || request.getPageSize() <= 0) {
            return response.setFail(ClientCode_OpenAPI.ParameterError,null);
        }
        if (request.getPageSize() > 500) {
            return response.setFail(ClientCode_OpenAPI.ParameterError, "每批次最多只能获取 500 条数据");
        }

        // 券投放信息集合
        List<PutInCouponManage> picmList = picmRepo.getAllByPage(request);

        // 拼接结果集
        response.setData(getAllPutByPageModel(picmList));
        return response;
    }

    /**
     * 拼接结果集
     *
     * @param picmList 券投放信息列表
     * @return 结果集
     */
    private List<GetAllPutByPageModel> getAllPutByPageModel(List<PutInCouponManage> picmList) throws Exception {
        // 获取期对应的所有投放渠道信息
        List<PutInChannel> picList = picRepo.getListByIDs(picmList.stream()
                .map(PutInCouponManage::getPutInChannelID)
                .distinct()
                .collect(Collectors.toList()));

        // 获取其对应的券中心模板
        List<CouponRule> ruleList = ruleRepo.getListByIDs(picmList.stream()
                .map(PutInCouponManage::getCouponCenterRuleID)
                .distinct()
                .collect(Collectors.toList()));

        List<GetAllPutByPageModel> modelList = new ArrayList<>(picmList.size());
        for (PutInCouponManage picm : picmList) {
            PutInChannel pic = picList.stream()
                    .filter(x -> x.getId() == picm.getPutInChannelID())
                    .findFirst()
                    .orElse(null);

            CouponRule rule = ruleList.stream()
                    .filter(x -> x.getId() == picm.getCouponCenterRuleID())
                    .findFirst()
                    .orElse(null);

            GetAllPutByPageModel putOut = new GetAllPutByPageModel();
            putOut.setRuleNo(rule.getRuleNo());
            putOut.setID(CouponBusiness.picmIDEncrypt(picm.getId()));
            putOut.setPutStoreCount(picm.getStoreCount());
            putOut.setPutStoreOverCount(picm.getStoreOverGount());
            putOut.setPutInChannelID(picm.getPutInChannelID());
            putOut.setPutInChannelName(pic != null ? pic.getName() : null);
            putOut.setThirdPartyID(picm.getThirdPartyID());
            putOut.setThirdPartyName(picm.getThirdPartyName());
            putOut.setThirdPartyItemID(picm.getThirdPartyItemID());
            putOut.setCreateTime(picm.getCreateTime());

            modelList.add(putOut);
        }

        return modelList;
    }
}


