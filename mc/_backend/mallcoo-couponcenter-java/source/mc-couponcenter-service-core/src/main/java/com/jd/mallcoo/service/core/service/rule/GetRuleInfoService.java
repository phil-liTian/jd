package com.jd.mallcoo.service.core.service.rule;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.apidto.ResponseModel;
import com.jd.mallcoo.common.apidto.mall.request.GetBatchShopsReqModel;
import com.jd.mallcoo.common.apidto.mall.request.GetBatchShopsRequest;
import com.jd.mallcoo.common.apidto.mall.response.GetBatchShopInfo;
import com.jd.mallcoo.common.apidto.mall.response.GetBatchShopsResModel;
import com.jd.mallcoo.common.apidto.mall.response.GetBatchShopsResponse;
import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.common.component.CouponApiUrl;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.utils.*;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.*;
import com.jd.mallcoo.pojo.basic.CouponConfig;
import com.jd.mallcoo.pojo.entity.DailyPartTime;
import com.jd.mallcoo.pojo.entity.JoinShop;
import com.jd.mallcoo.pojo.info.*;
import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.pojo.rule.PutInCouponManage;
import com.jd.mallcoo.pojo.rule.VerificationRule;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.*;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.GetCouponRuleListModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.GetCouponRuleList_LappModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.GetShopByCVRIDModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetCouponRuleListParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetCouponRuleList_LappParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetShopByCVRIDParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetShopByCouponIDParam;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.entity.CVRByMallIDAndIDs;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.entity.CVRSearch;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.entity.MallCommercialType;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.model.CVRByMallIDAndIDsModel;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.model.ShopVerificationModel;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.param.CVRByMallIDAndIDsParam;
import com.jd.mallcoo.service.contract.dto.v1.rule.entity.JoinShop_Commercial;
import com.jd.mallcoo.service.contract.dto.v1.rule.model.*;
import com.jd.mallcoo.service.contract.dto.v1.rule.param.*;
import com.jd.mallcoo.service.core.client.MallClient;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.basic.CouponConfigRepository;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfo_ESRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponAffiliateRepository;
import com.jd.mallcoo.service.core.repository.record.EDGetCouponRecordRepository;
import com.jd.mallcoo.service.core.repository.record.UserEDGetCouponRecordRepository;
import com.jd.mallcoo.service.core.repository.record.UserGetCouponRecordRepository;
import com.jd.mallcoo.service.core.repository.rule.CouponRuleRepository;
import com.jd.mallcoo.service.core.repository.rule.PutInCouponManageRepository;
import com.jd.mallcoo.service.core.repository.rule.VerificationRuleRepository;
import com.jd.mallcoo.service.core.service.othersys.MallService;
import com.jd.mallcoo.service.core.service.statistics.UserGetCountService;
import com.jd.mallcoo.service.inner.contract.v1.rule.model.InnerRuleInfoModel;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.*;

import java.util.stream.Collectors;

/**
 * 查询券模板信息
 */
@Service
public class GetRuleInfoService {


    @Autowired
    private HttpCommon httpCommon;


    /**
     * 券模板 数据仓储
     */
    @Autowired
    private CouponRuleRepository couponRuleRepo;

    /**
     * 投放 仓储
     */
    @Autowired
    private PutInCouponManageRepository picmRepo;

    /**
     * 每日领取记录 仓储
     */
    @Autowired
    private EDGetCouponRecordRepository edGetRepo;

    /**
     * 用户领取记录 仓储
     */
    @Autowired
    private UserGetCouponRecordRepository userGetRecordRepo;

    /**
     * 用户每日领取记录 仓储
     */
    @Autowired
    private UserEDGetCouponRecordRepository userEDGetRepo;

    /**
     * 商场服务service
     */
    @Autowired
    private MallService mallService;

    /**
     * 卡券系统配置仓储
     */
    @Autowired
    private CouponConfigRepository couponConfigRepo;

    /**
     * 券信息 仓储
     */
    @Autowired
    private CardVoucherInfoRepository couponRepo;

    /**
     * 券信息 - es仓储
     */
    @Autowired
    private CardVoucherInfo_ESRepository couponEsRepo;

    /**
     * 券附属规则信息表 - 仓储
     */
    @Autowired
    private CouponAffiliateRepository couponAffiliateRepo;

    /**
     * 核销商户表 - 仓储
     */
    @Autowired
    private VerificationRuleRepository verificationRuleRepo;

    /**
     * 用户领券限制数量service
     */
    @Autowired
    private UserGetCountService userGetCountService;

    @Autowired
    private MallClient mallClient;

    /**
     * 根据券模板ID或者编号获取对应的券中心模板信息
     *
     * @param mallID 商场ID
     * @param ruleID 券模板ID
     * @param ruleNo 券模板编号
     * @return 券模板信息
     */
    public CouponRule getRuleByIDOrNo(long mallID, long ruleID, String ruleNo) {
        CouponRule rule = null;
        if (ruleID > 0) {
            rule = couponRuleRepo.getByID(mallID, ruleID);
        } else {
            rule = couponRuleRepo.getByRuleNo(mallID, ruleNo);
        }
        return rule;
    }

    /**
     * 获取券模板模板要展示的数据
     *
     * @param request 请求参数
     * @return API响应
     */
    public APIResponse<CouponRuleTemplateModel> getRuleTemplate(GetRuleTemplateParam request) {
        APIResponse<CouponRuleTemplateModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || (request.getMallID() <= 0 && request.getGroupID() <= 0) || (request.getRuleID() <= 0 && request.getPICMID() <= 0)) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }
        if (request.getMallID() > 0 && request.getGroupID() > 0) {
            response.setCode(APIClientCode.MallWithGroupError.getCode());
            response.setMessage(APIClientCode.MallWithGroupError.getDesc());
        }

        // 获取券模板实体基本信息及验证
        InnerRuleInfoModel rule = getRuleInfoModel(request.getMallID(), request.getGroupID(), request.getRuleID(), request.getPICMID());
        if (rule == null) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 实体拼接
        response.setData(CouponMapping.INSTANCE.toCouponRuleTemplateModel(rule));

        CardVoucherType type = CommonEnum.getEnum(rule.getType(), CardVoucherType.class);
        // 券内容描述
        response.getData().setDesc(CouponBusiness.generateCouponDesc(type, rule.getDiscountAmount(), rule.getInsteadMoney(), rule.getInsteadTime(), rule.getDeductible(), rule.getReduceMoney(), rule.getExchangeInfo(), rule.getYouHuiInfo(), rule.getDesc()));
        // 券类型的描述
        response.getData().setTypeDesc(CouponBusiness.getTypeDesc(type));
        // 使用时段描述
        List<DailyPartTime> entityDPTList = CouponMapping.INSTANCE.mapDailyPartTimes(rule.getDPTList());

        response.getData().setDailyPartTimeDesc(CouponBusiness.getPartTime(rule.getPartTimeList(), entityDPTList));
        // 券Logo处理
        List<JoinShop> entityJoinShopList = CouponMapping.INSTANCE.mapJoinShops(rule.getJoinShopList());
        response.getData().setLogoList(CouponBusiness.getLogos(rule.getVerification(), rule.getMallLogo(), entityJoinShopList, 3));

        // 保持所有的券适用商场商户的顺序一致
        if (response.getData().getJoinMallList() != null && !response.getData().getJoinMallList().isEmpty()) {
            response.getData().setJoinMallList(response.getData().getJoinMallList().stream()
                    .sorted((a, b) -> Long.compare(a.getID(), b.getID()))
                    .collect(Collectors.toList()));
        }
        // 处理业态和商户信息
        if (rule.getVerification() == VerificationType.ShopVerification.getCode()) {
            response.getData().setJoinShopList(handleJoinShop(response.getData().getJoinShopList()));
        }

        return response;
    }

    /**
     * 获取对应的券模板实体
     *
     * @param mallID  商场ID
     * @param groupID 集团ID
     * @param ruleID  券模板ID
     * @param picmID  投放ID
     * @return 券模板信息
     */
    public InnerRuleInfoModel getRuleInfoModel(long mallID, long groupID, long ruleID, long picmID) {
        CouponRule rule = null;
        if (ruleID <= 0 && picmID > 0) {
            PutInCouponManage picm = picmRepo.getByID(mallID, groupID, picmID);
            if (picm != null) {
                ruleID = picm.getCouponCenterRuleID();
            }
        }
        if (ruleID > 0) {
            rule = couponRuleRepo.getByID(ruleID);
        }

        List<InnerRuleInfoModel> ruleInfoList = getRuleListByIDs(List.of(rule), true);
        if (ruleInfoList != null) {
            return ruleInfoList.stream().findFirst().orElse(null);
        }

        return null;
    }

    /**
     * 处理商户对应的业态
     *
     * @param joinShopList 核销商户集合
     * @return 处理后的核销商户集合
     */
    private List<JoinShop_Commercial> handleJoinShop(List<JoinShop_Commercial> joinShopList) {
        if (joinShopList == null || joinShopList.isEmpty()) {
            return joinShopList;
        }

        // 保持所有的券适用商场商户的顺序一致
        joinShopList = joinShopList.stream()
                .sorted((a, b) -> Long.compare(a.getID(), b.getID()))
                .collect(Collectors.toList());

        List<Long> shopIDs = joinShopList.stream().map(JoinShop_Commercial::getID).collect(Collectors.toList());

        // 获取商户基本信息
        GetBatchShopsRequest getBatchShopsRequest = new GetBatchShopsRequest();
        getBatchShopsRequest.setGetBatchShopsReqModel(new ArrayList<>());
        List<Long> mallIDs = joinShopList.stream().map(JoinShop_Commercial::getMallID).distinct().collect(Collectors.toList());
        for (Long mallID : mallIDs) {
            GetBatchShopsReqModel reqModel = new GetBatchShopsReqModel();
            reqModel.setMallID(mallID);
            reqModel.setShopIds(joinShopList.stream()
                    .filter(shop -> shop.getMallID() == mallID)
                    .map(JoinShop_Commercial::getID)
                    .collect(Collectors.toList()));
            getBatchShopsRequest.getGetBatchShopsReqModel().add(reqModel);
        }
        var getBatchShopsResponse = mallClient.getBatchShops(getBatchShopsRequest);
        if (getBatchShopsResponse.getData() == null || getBatchShopsResponse.getData().getGetBatchShopsResModelList() == null
                || getBatchShopsResponse.getData().getGetBatchShopsResModelList().isEmpty()) {
            return joinShopList;
        }

        // 结果集拼接
        for (var shopResModel : getBatchShopsResponse.getData().getGetBatchShopsResModelList()) {
            if (shopResModel.getShopList() == null || shopResModel.getShopList().isEmpty()) {
                continue;
            }

            List<JoinShop_Commercial> joinShopListForMall = joinShopList.stream()
                    .filter(shop -> shop.getMallID() == shopResModel.getMallID())
                    .collect(Collectors.toList());
            for (JoinShop_Commercial joinShop : joinShopListForMall) {
                var shop = shopResModel.getShopList().stream()
                        .filter(s -> s.getShopID() == joinShop.getID())
                        .findFirst()
                        .orElse(null);
                if (shop == null) {
                    continue;
                }

                joinShop.setCommercialTypeID(shop.getTypeID());
                joinShop.setCommercialTypeName(shop.getTypeName());
            }
        }

        return joinShopList;
    }

    /**
     * 获取投放的券模板基本信息列表
     *
     * @param request 请求参数
     * @return 响应结果
     */
    public APIResponse<List<GetRuleByPutIDsModel>> getRuleByPutIDs(GetRuleByPutIDsParam request) {
        APIResponse<List<GetRuleByPutIDsModel>> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || (request.getMallID() <= 0 && request.getGroupID() <= 0) || request.getPICMIDList() == null || request.getPICMIDList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }
        if (request.getMallID() > 0 && request.getGroupID() > 0) {
            response.setCode(APIClientCode.MallWithGroupError.getCode());
            response.setMessage(APIClientCode.MallWithGroupError.getDesc());
            return response;
        }

        // 投放ID与券模板ID的转换
        List<PutInCouponManage> picmList = picmRepo.getListByIDs(request.getMallID(), request.getGroupID(), request.getPICMIDList());
        if (picmList == null || picmList.isEmpty()) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }
        // 获取对应的券模板集合
        List<CouponRule> centerRuleList = couponRuleRepo.getListByIDs(picmList.stream().map(PutInCouponManage::getCouponCenterRuleID).collect(Collectors.toList()));
        List<InnerRuleInfoModel> ruleList = getRuleListByIDs(centerRuleList, true);
        if (ruleList == null || ruleList.isEmpty()) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }

        // 获取相关已领取数量
        // 用户已领取数量
        List<UserGetCouponRecord> userGetList = userGetCountService.getUserGetList(request.getMallID(), request.getUserID(), picmList);
        // 今日已领取数量
        List<EDGetCouponRecord> edGetList = userGetCountService.getEDGetList(request.getMallID(), picmList);
        // 用户今日已领取数量
        List<UserEDGetCouponRecord> userEDGetList = userGetCountService.getUserEDGetList(request.getMallID(), picmList, request.getUserID());

        // 结果集拼接
        response.setData(new ArrayList<>());
        for (PutInCouponManage picm : picmList) {
            InnerRuleInfoModel rule = ruleList.stream()
                    .filter(x -> x.getRuleID() == picm.getCouponCenterRuleID())
                    .findFirst()
                    .orElse(null);
            if (rule == null) {
                continue;
            }

            GetRuleByPutIDsModel model = CouponMapping.INSTANCE.toGetRuleByPutIDsModel(rule);

            response.getData().add(model);

            model.setTypeDesc(CouponBusiness.getTypeDesc2(CommonEnum.getEnum(model.getType(), CardVoucherType.class)));
            // 券logo
            List<JoinShop> entityJoinShopList = CouponMapping.INSTANCE.mapJoinShops(rule.getJoinShopList());
            model.setLogoList(CouponBusiness.getLogos(rule.getVerification(), rule.getMallLogo(), entityJoinShopList, 3));

            // 投放相关信息赋值
            mapPICMToGetRuleByPutIDsModel(model, picm, userGetList, edGetList, userEDGetList);
        }

        return response;
    }

    /**
     * 投放相关信息赋值
     */
    private void mapPICMToGetRuleByPutIDsModel(GetRuleByPutIDsModel model, PutInCouponManage picm,
                                               List<UserGetCouponRecord> userGetList, List<EDGetCouponRecord> edGetList,
                                               List<UserEDGetCouponRecord> userEDGetList) {
        // 投放信息赋值
        model.setPICMID(picm.getId());
        model.setPutStoreCount(picm.getStoreCount());
        model.setPutStoreOverCount(picm.getStoreOverGount());
        model.setEPMaxGet(picm.getEPMaxGet());
        model.setIsEPMaxGetInfinite(picm.getIsEPMaxGetInfinite());
        model.setEDMaxGet(picm.getEDMaxGet());
        model.setIsEDMaxGetInfinite(picm.getIsEDMaxGetInfinite());
        model.setEPEDMaxGet(picm.getEPEDMaxGet());
        model.setIsEPEDMaxGetInfinite(picm.getIsEPEDMaxGetInfinite() != null ? picm.getIsEPEDMaxGetInfinite() : true);
        // 对应领取数量的已领取量
        model.setEPGet(userGetCountService.findUserGet(picm.getId(), userGetList));
        model.setEDGet(userGetCountService.findEDGet(picm.getId(), edGetList));
        model.setEPEDGet(userGetCountService.findUserEDGet(picm.getId(), userEDGetList));
    }


    /**
     * 根据券ID获取其对应商户以及业态基本信息
     *
     * @param request 请求参数
     * @return API响应，包含商户和业态基本信息列表
     */
    public APIResponse<List<GetShopByCVRIDModel>> getShopByCouponID(GetShopByCouponIDParam request) {
        APIResponse<List<GetShopByCVRIDModel>> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getCouponID() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 基础数据获取及验证
        CardVoucherInfo coupon = getCouponByIDForRepo(request);
        CouponAffiliate couponAffiliate = couponAffiliateRepo.getByCouponID(request.getCouponID());
        if (coupon == null || couponAffiliate == null) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }
        VerificationRule vr = verificationRuleRepo.getByVerisionID(coupon.getVerifiRuleVersionID());
        if (vr == null) {
            return response;
        }

        // 获取当前券模板的核销商户信息
        List<JoinShopDto> joinShopList = CouponMapping.INSTANCE.mapJoinShopModels(vr.getJoinShopList());
        List<JoinMallDto> joinMallList = CouponMapping.INSTANCE.mapJoinMallModels(vr.getJoinMallList());
        response = getShopByRule(request.getMallID(), joinMallList, joinShopList);

        return response;
    }

    /**
     * 根据ID获取对应券信息
     *
     * @param request 请求参数
     * @return 券信息
     */
    private CardVoucherInfo getCouponByIDForRepo(GetShopByCouponIDParam request) {
        CardVoucherInfo coupon;
        if (request.getDataType() == 1) {
            coupon = couponEsRepo.getBasicByID(request.getCouponID());
        } else {
            coupon = couponRepo.getBasicByID(request.getCouponID());
        }

        return coupon;
    }

    /**
     * 根据券模板ID获取其对应商户以及业态基本信息
     *
     * @param request 请求参数
     * @return API响应，包含商户和业态基本信息列表
     */
    public APIResponse<List<GetShopByCVRIDModel>> getShopByCVRID(GetShopByCVRIDParam request) {
        APIResponse<List<GetShopByCVRIDModel>> response = new APIResponse<>();

        // 传入参数验证
        if (request == null || request.getCVRID() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 基础数据获取及验证
        // 通过券模板ID获取券模板信息
        CouponRule cvr = couponRuleRepo.getByID(request.getCVRID());
        if (cvr == null || cvr.getId() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }
        List<InnerRuleInfoModel> ruleInfoList = getRuleListByIDs(List.of(cvr), false);
        if (ruleInfoList == null || ruleInfoList.isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }
        InnerRuleInfoModel ruleInfo = ruleInfoList.get(0);

        // 获取对应商户描述并拼接结果集
        response = getShopByRule(request.getMallID(), ruleInfo.getJoinMallList(), ruleInfo.getJoinShopList());

        return response;
    }

    /**
     * 根据商户ID集合获取其对应商户以及业态基本信息集合
     *
     * @param currentMallID 当前商场ID
     * @param joinMallList  核销商场
     * @param joinShopList  核销商户
     * @return APIResponse<List < GetShopByCVRIDModel>>
     */
    private APIResponse<List<GetShopByCVRIDModel>> getShopByRule(long currentMallID, List<JoinMallDto> joinMallList, List<JoinShopDto> joinShopList) {
        APIResponse<List<GetShopByCVRIDModel>> response = new APIResponse<>();

        if ((joinMallList == null || joinMallList.isEmpty()) && (joinShopList == null || joinShopList.isEmpty())) {
            return response;
        }
        if (joinShopList == null) {
            joinShopList = new ArrayList<>();
        }

        // 获取商场ID集合
        List<Long> mallIDs;
        if (joinMallList != null && !joinMallList.isEmpty()) {
            mallIDs = joinMallList.stream().map(JoinMallDto::getID).collect(Collectors.toList());
        } else {
            mallIDs = joinShopList.stream().map(JoinShopDto::getMallID).collect(Collectors.toList());
        }

        // 保持所有的券适用商场商户的顺序一致
        joinMallList = joinMallList.stream().sorted((a, b) -> Long.compare(a.getID(), b.getID())).collect(Collectors.toList());

        // 获取其对应的商户和业态基本信息
        GetBatchShopsRequest getBatchShopsRequest = new GetBatchShopsRequest();
        getBatchShopsRequest.setGetBatchShopsReqModel(new ArrayList<>());

        for (Long mallID : mallIDs) {
            GetBatchShopsReqModel reqModel = new GetBatchShopsReqModel();
            reqModel.setMallID(mallID);
            reqModel.setShopIds(joinShopList.stream()
                    .filter(shop -> shop.getMallID() == mallID)
                    .map(JoinShopDto::getID)
                    .collect(Collectors.toList()));
            getBatchShopsRequest.getGetBatchShopsReqModel().add(reqModel);
        }

        ResponseModel<GetBatchShopsResponse> getBatchShopsResponse;
        try {
            getBatchShopsResponse = mallClient.getBatchShops(getBatchShopsRequest);
            if (getBatchShopsResponse.getData() == null || getBatchShopsResponse.getData().getGetBatchShopsResModelList() == null
                    || getBatchShopsResponse.getData().getGetBatchShopsResModelList().isEmpty()) {
                return response;
            }
        } catch (Exception e) {
            // 处理异常
            return response;
        }

        // 拼接结果集
        response.setData(new ArrayList<>());
        for (GetBatchShopsResModel shopsResModel : getBatchShopsResponse.getData().getGetBatchShopsResModelList()) {
            // 如果只有核销商场，没有核销商户，则只拼接核销商场信息就行
            if (shopsResModel.getShopList() == null || shopsResModel.getShopList().isEmpty()) {
                GetShopByCVRIDModel model = new GetShopByCVRIDModel();
                model.setMallID(shopsResModel.getMallID());
                model.setMallName(shopsResModel.getMallName());
                response.getData().add(model);
                continue;
            }

            // 单个商场的核销商户及所属业态处理
            Map<Integer, List<GetBatchShopInfo>> shopDic = shopsResModel.getShopList().stream()
                    .sorted((a, b) -> Long.compare(a.getShopID(), b.getShopID()))
                    .collect(Collectors.groupingBy(GetBatchShopInfo::getTypeID));

            for (Map.Entry<Integer, List<GetBatchShopInfo>> entry : shopDic.entrySet()) {
                GetShopByCVRIDModel model = new GetShopByCVRIDModel();
                model.setMallID(shopsResModel.getMallID());
                model.setMallName(shopsResModel.getMallName());
                model.setTypeID(entry.getKey());
                model.setShopList(new ArrayList<>());
                response.getData().add(model);

                for (GetBatchShopInfo shopDicValue : entry.getValue()) {
                    model.setTypeName(shopDicValue.getTypeName());
                    GetShopByCVRID_Out shopOut = new GetShopByCVRID_Out();
                    shopOut.setShopID(shopDicValue.getShopID());
                    shopOut.setShopName(shopDicValue.getName());
                    shopOut.setLogo(shopDicValue.getShopLogo());
                    model.getShopList().add(shopOut);
                }
            }
        }

        // 将当前Mall放到第一位
        if (currentMallID > 0 && response.getData() != null && !response.getData().isEmpty()) {
            List<GetShopByCVRIDModel> currentMallList = response.getData().stream()
                    .filter(x -> x.getMallID() == currentMallID)
                    .collect(Collectors.toList());
            if (!currentMallList.isEmpty()) {
                response.getData().removeIf(x -> x.getMallID() == currentMallID);
                response.getData().addAll(0, currentMallList);
            }
        }

        return response;
    }

    /**
     * 获取可以显示在前台的卡券模板集合【C端接口】
     *
     * @param request 请求参数
     * @return APIResponse<GetCouponRuleList_LappModel>
     */
    public APIResponse<GetCouponRuleList_LappModel> getCouponRuleList_Lapp(GetCouponRuleList_LappParam request) {
        APIResponse<GetCouponRuleList_LappModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getPICMIDList() == null || request.getPICMIDList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 获取相关基础信息
        List<PutInCouponManage> PICMList = picmRepo.getListByIDs(request.getMallID(), 0, request.getPICMIDList());
        if (PICMList == null || PICMList.isEmpty()) {
            return response;
        }

        // 通过卡券模板ID查询卡券信息
        List<Long> centerRuleIDs = PICMList.stream().map(PutInCouponManage::getCouponCenterRuleID).collect(Collectors.toList());
        List<CouponRule> CVRList = couponRuleRepo.getListByIDs(centerRuleIDs);
        List<InnerRuleInfoModel> ruleInfoList = getRuleListByIDs(CVRList, true);
        if (ruleInfoList == null || ruleInfoList.isEmpty()) {
            return response;
        }

        // 获取CouponConfig
        CouponConfig cc = couponConfigRepo.getByMallID(request.getMallID());
        cc = cc == null ? new CouponConfig(false, false) : cc;

        List<Long> picmIDList = PICMList.stream().map(PutInCouponManage::getId).collect(Collectors.toList());
        List<EDGetCouponRecord> edgcrList = edGetRepo.getList(request.getMallID(), picmIDList, TimeHelper.getDaysNumber());
        if (edgcrList == null) {
            edgcrList = new ArrayList<>();
        }

        List<UserGetCouponRecord> userGetRecordList = null;
        if (request.getUserID() > 0) {
            userGetRecordList = userGetRecordRepo.getList(request.getMallID(), request.getUserID(), picmIDList);
        }
        if (userGetRecordList == null) {
            userGetRecordList = new ArrayList<>();
        }

        // 结果集拼接
        response.setData(new GetCouponRuleList_LappModel());
        response.getData().setGetCouponRuleList_LappOutList(new ArrayList<>());
        for (PutInCouponManage item : PICMList) {
            GetCouponRuleList_Lapp_Out crm = new GetCouponRuleList_Lapp_Out();
            InnerRuleInfoModel cvr = ruleInfoList.stream()
                    .filter(x -> x.getRuleID() == item.getCouponCenterRuleID())
                    .findFirst()
                    .orElse(null);
            if (cvr != null) {
                crm.setCVRID(cvr.getRuleID());
                crm.setCoverImage(cvr.getCoverImage());
                crm.setIsExpire(cvr.getIndateType() == IndateType.Fixed.getCode() && cvr.getFixedDateEnd().isBefore(LocalDateTime.now()));
                crm.setName(cvr.getName());
                crm.setRuleNo(cvr.getRuleNo());
                crm.setSubtitle(cvr.getSubtitle());
                crm.setType(cvr.getType());
                crm.setSingleCosts(cvr.getSingleCosts());
                crm.setReduceMoney(cvr.getReduceMoney());
                crm.setDeductible(cvr.getDeductible());
                crm.setDiscountAmount(cvr.getDiscountAmount());
                crm.setSubsidy(cvr.getSubsidy());
                crm.setStoreCount(item.getStoreCount());
                crm.setStoreOverGount(item.getStoreOverGount());
                crm.setIsVerifyPhone(cc.getIsVerifyPhone());
                // 获取券有效期描述
                crm.setValidityDateDesc(CouponBusiness.getUseSpanDsc(cvr.getIndateType(), cvr.getFixedDateBegin(), cvr.getFixedDateEnd(),
                        cvr.getDelayEffectiveDays(), cvr.getDelayEffectiveTime(), cvr.getEffectiveDays(), cvr.getEffectiveTime(), cvr.getDateCycleType()));
            }
            crm.setPICMID(item.getId());

            if (request.getUserID() > 0) {
                crm.setEPMaxGetCount(item.getEPMaxGet());
                UserGetCouponRecord userGetRecord = userGetRecordList.stream()
                        .filter(x -> x.getPICMID() == item.getId())
                        .findFirst()
                        .orElse(null);
                if (userGetRecord == null || userGetRecord.getCount() <= 0) {
                    crm.setReceiveState(ReceiveState.NotReceive.getCode());
                } else {
                    crm.setReceiveState(ReceiveState.Receive.getCode());
                    crm.setUserGetCount(userGetRecord.getCount());
                }
            } else {
                crm.setReceiveState(ReceiveState.NotReceive.getCode());
            }
            crm.setStoreOverGount(item.getStoreOverGount());
            crm.setIsEDMaxGetInfinite(item.getIsEDMaxGetInfinite());
            crm.setIsEPMaxGetInfinite(item.getIsEPMaxGetInfinite());
            crm.setIsEPEDMaxGetInfinite(item.getIsEPEDMaxGetInfinite());

            EDGetCouponRecord edgcr = edgcrList.stream()
                    .filter(x -> x.getMallID() == item.getMallID() && x.getPICMID() == crm.getPICMID() && x.getGetTimeCount() == TimeHelper.getDaysNumber())
                    .findFirst()
                    .orElse(null);
            if (edgcr != null) {
                crm.setTodayIssuedQuantity(edgcr.getCount());
            }
            crm.setEDMaxGet(item.getEDMaxGet());

            response.getData().getGetCouponRuleList_LappOutList().add(crm);
        }

        return response;
    }


    /**
     * 通过商场ID+券模板ID批量查询券模板接口
     *
     * @param request 请求参数
     * @return 响应结果
     */
    public APIResponse<CVRByMallIDAndIDsModel> queryCVRByMallIDAndIDs(CVRByMallIDAndIDsParam request) {
        APIResponse<CVRByMallIDAndIDsModel> response = new APIResponse<>();

        // 数据校验
        if (request == null || request.getCVRSearchList() == null || request.getCVRSearchList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        long mallID = request.getCVRSearchList().get(0).getMallID();

        // 基础数据获取
        List<CouponRule> cvrList = couponRuleRepo.getListByIDs(request.getCVRSearchList().stream()
                .map(CVRSearch::getCVRID)
                .collect(Collectors.toList()));

        // 判断券模板是否存在
        if (cvrList == null || cvrList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage("券模板" + APIClientCode.DataIsNull.getDesc());
            return response;
        }

        List<InnerRuleInfoModel> ruleInfoList = getRuleListByIDs(cvrList, false);
        if (ruleInfoList == null || ruleInfoList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage("券模板" + APIClientCode.DataIsNull.getDesc());
            return response;
        }

        response.setData(new CVRByMallIDAndIDsModel());
        response.getData().setCVRModelList(new ArrayList<>());

        // 核销商户的数据获取
        List<Long> shopIDList = new ArrayList<>();
        for (InnerRuleInfoModel data : ruleInfoList) {
            if (data.getVerification() == VerificationType.ShopVerification.getCode() && data.getJoinShopList() != null && !data.getJoinShopList().isEmpty()) {
                shopIDList.addAll(data.getJoinShopList().stream().map(JoinShopDto::getID).collect(Collectors.toList()));
            }
        }

        TupleThree<List<ShopVerificationModel>, List<MallCommercialType>, Boolean> shopList = null;
        try {
            shopList = mallService.getShopVerification(ruleInfoList.get(0).getMallID(), shopIDList);
        } catch (Exception e) {
            // 异常处理
            System.out.println(e.getMessage());
        }

        // 中间数据拼接相关
        for (InnerRuleInfoModel data : ruleInfoList) {
            // 卡券描述拼接
            String desc = CouponBusiness.generateCouponDesc(CommonEnum.getEnum(data.getType(), CardVoucherType.class), data.getDiscountAmount(), data.getInsteadMoney(),
                    data.getInsteadTime(), data.getDeductible(), data.getReduceMoney(), data.getExchangeInfo(),
                    data.getYouHuiInfo(), data.getDesc());

            // 券有效期描述拼接
            String yxq = CouponBusiness.getUseSpanDsc(data.getIndateType(), data.getFixedDateBegin(), data.getFixedDateEnd(),
                    data.getDelayEffectiveDays(), data.getDelayEffectiveTime(), data.getEffectiveDays(),
                    data.getEffectiveTime(), data.getDateCycleType());

            // 商家核销数据拼接
            List<String> shoplstdic = new ArrayList<>();
            Dictionary<String, String> shoplistdic = new Hashtable<>();
            if (data.getVerification() == VerificationType.ShopVerification.getCode() && shopList != null && data.getJoinShopList() != null) {
                if (shopList.getItem1() != null) {
                    for (JoinShopDto item : data.getJoinShopList()) {
                        ShopVerificationModel item0 = shopList.getItem1().stream()
                                .filter(x -> x.getID() == item.getID())
                                .findFirst()
                                .orElse(null);
                        if (item0 != null) {
                            shoplstdic.add(item0.getMCT().getName() + ":" + item0.getName());
                        }
                    }
                }
                if (!shoplstdic.isEmpty()) {
                    for (String item : shoplstdic) {
                        String[] parts = item.split(":");
                        if (shoplistdic.get(parts[0]) != null) {
                            shoplistdic.put(parts[0], shoplistdic.get(parts[0]) + "、" + parts[1]);
                        } else {
                            shoplistdic.put(parts[0], parts[1]);
                        }
                    }
                }
            }

            // 拼接结果集
            List<DailyPartTime> dtpList = CouponMapping.INSTANCE.mapDailyPartTimes(data.getDPTList());
            CVRByMallIDAndIDs model = CouponMapping.INSTANCE.toCVRByMallIDAndIDs(data);
            model.setDesc(desc);
            model.setPartTime(CouponBusiness.getPartTime(data.getPartTimeList(), dtpList));
            model.setExpDate(yxq);
            model.setShopListDic(shoplistdic);
            response.getData().getCVRModelList().add(model);
        }

        return response;
    }

    /**
     * 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
     *
     * @param request 接口入参
     * @return API响应
     */
    public APIResponse<GetCouponRuleListModel> getCouponRuleList(GetCouponRuleListParam request) {
        APIResponse<GetCouponRuleListModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getGetCouponRuleInList() == null || request.getGetCouponRuleInList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 获取券模板相关基础数据
        List<Long> crIDList = request.getGetCouponRuleInList().stream()
                .map(GetCouponRuleList_In::getCVRID)
                .collect(Collectors.toList());
        List<CouponRule> cvrList = couponRuleRepo.getListByIDs(crIDList);
        List<InnerRuleInfoModel> ruleInfoList = getRuleListByIDs(cvrList, false);
        if (ruleInfoList == null || ruleInfoList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage("券模板" + APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 取得投放ID集合
        List<Long> picmIDList = request.getGetCouponRuleInList().stream()
                .map(GetCouponRuleList_In::getPutInID)
                .filter(id -> id != 0)
                .distinct()
                .collect(Collectors.toList());
        int i = 0;

        // 保存投放相关信息的集合
        List<PutInCouponManage> picmList = null;
        // 判断是否存在投放ID
        if (picmIDList != null && !picmIDList.isEmpty()) {
            picmList = picmRepo.getListByIDs(picmIDList);
        }

        response.setData(new GetCouponRuleListModel());
        response.getData().setGetCouponRuleOutList(new ArrayList<>());
        for (GetCouponRuleList_In item : request.getGetCouponRuleInList()) {
            response.getData().getGetCouponRuleOutList().add(new GetCouponRuleList_Out());
        }

        // 结果集处理
        // 把券模板数据补全到DTO对象中
        for (GetCouponRuleList_In item0 : request.getGetCouponRuleInList()) {
            // 券模板信息补全
            for (InnerRuleInfoModel item1 : ruleInfoList) {
                if (item0.getCVRID() == item1.getRuleID()) {
                    GetCouponRuleList_Out out = response.getData().getGetCouponRuleOutList().get(i);
                    out.setCoverImage(item1.getCoverImage() == null || item1.getCoverImage().isEmpty() ? null : item1.getCoverImage());
                    out.setIsPwdForVerify(item1.getIsPwdForVerify());
                    out.setJoinMallList(item1.getJoinMallList());
                    out.setJoinShopList(item1.getJoinShopList());
                    out.setName(item1.getName());
                    out.setRuleNo(item1.getRuleNo());
                    out.setStoreCount(item1.getStoreCount());
                    out.setStoreOverGount(item1.getStoreOverCount());
                    out.setSubtitle(item1.getSubtitle());
                    out.setType(item1.getType());
                    out.setVerification(item1.getVerification());
                    out.setWXCheckState(2);
                    out.setIsThirdVCode(item1.getIsThirdVCode());
                    out.setID(item1.getRuleID());

                    out.setSingleCosts(item1.getSingleCosts());
                    out.setReduceMoney(item1.getReduceMoney());
                    out.setDeductible(item1.getDeductible());
                    out.setDiscountAmount(item1.getDiscountAmount());
                    out.setInsteadMoney(item1.getInsteadMoney());
                    out.setInsteadTime(item1.getInsteadTime());
                    out.setSubsidy(item1.getSubsidy());
                    out.setIsCompensation(item1.getIsCompensation());
                    out.setIsCompenScale(item1.getIsCompenScale());
                    out.setValidityDateDesc(item1.getValidityDateDesc());
                    List<JoinShop> entityJoinShopList = CouponMapping.INSTANCE.mapJoinShops(item1.getJoinShopList());
                    out.setLogoList(CouponBusiness.getLogos(item1.getVerification(), item1.getMallLogo(), entityJoinShopList, 3));
                }
            }

            // 投放库存信息补全
            if (picmList != null && !picmList.isEmpty()) {
                // 查询当天的领取记录
                List<EDGetCouponRecord> edgcrList = null;
                if (picmList != null && !picmList.isEmpty()) {
                    edgcrList = edGetRepo.getList(picmList.get(0).getMallID(),
                            picmList.stream().map(PutInCouponManage::getId).collect(Collectors.toList()),
                            TimeHelper.getDaysNumber());
                }

                PutInCouponManage data = picmList.stream()
                        .filter(picm -> picm.getId() == item0.getPutInID())
                        .findFirst()
                        .orElse(null);

                EDGetCouponRecord edgcr = edgcrList != null ? edgcrList.stream()
                        .filter(item -> item.getPICMID() == item0.getPutInID())
                        .findFirst()
                        .orElse(null) : null;

                if (data != null) {
                    GetCouponRuleList_Out out = response.getData().getGetCouponRuleOutList().get(i);
                    out.setPutInStoreCount(data.getStoreCount());
                    out.setPutInStoreOverGount(data.getStoreOverGount());
                    out.setEDMaxGet(data.getEDMaxGet());
                    out.setEPMaxGet(data.getEPMaxGet());
                    out.setEPEDMaxGet(data.getEPEDMaxGet());
                    out.setEDMaxGetOverplus(edgcr == null ? data.getEDMaxGet() : (data.getEDMaxGet() - edgcr.getCount()));
                    out.setIsEDMaxGetInfinite(data.getIsEDMaxGetInfinite());
                    out.setIsEPMaxGetInfinite(data.getIsEPMaxGetInfinite());
                    out.setIsEPEDMaxGetInfinite(data.getIsEPEDMaxGetInfinite());
                    out.setPutInID(data.getId());
                }
            }
            i++;
        }

        return response;
    }

    /**
     * 将券中心的券模板记录换成券模块的券模板信息集合
     *
     * @param ruleList 券中心的券模板集合
     * @param useCache 是否使用缓存
     * @return 券模块的券模板信息集合
     */
    public List<InnerRuleInfoModel> getRuleListByIDs(List<CouponRule> ruleList, boolean useCache) {
        if (ruleList == null || ruleList.isEmpty()) {
            return null;
        }
        // 去重，防止在缓存中获取重复对象
        ruleList = ruleList.stream()
                .collect(Collectors.groupingBy(CouponRule::getId,
                        Collectors.collectingAndThen(Collectors.toList(), list -> list.get(0))))
                .values()
                .stream()
                .collect(Collectors.toList());

        // 缓存
        Tuple<List<CouponRule>, List<InnerRuleInfoModel>> getCacheTup = getRuleListByIDs_Get_Cache(ruleList, useCache);
        // 剔除缓存后，还需要去获取的券模板集合
        List<CouponRule> searchRuleList = getCacheTup.getItem1();
        // 缓存的接口返回Model集合
        List<InnerRuleInfoModel> cacheRuleInfoList = getCacheTup.getItem2();
        // 如果没有还需要去调用http查询的模板，则表示在缓存中取到了所有模板，直接返回即可
        if (searchRuleList == null || searchRuleList.isEmpty()) {
            return cacheRuleInfoList;
        }

        Map<Integer, GetRuleListByIDsParam> modulRequestMap = getRuleListByIDs_GetModulRequest(searchRuleList);

        // 调用各券模块接口
        List<InnerRuleInfoModel> ruleInfoList = getRuleListByIDs_CallModul(modulRequestMap);
        // 将结果保存到缓存中
        ruleInfoList = getRuleListByIDs_Set_Cache(cacheRuleInfoList, ruleInfoList, useCache);

        // 结果集ID转换
        getRuleListByIDs_ResponseIDConvert(ruleInfoList, ruleList);

        return ruleInfoList;
    }

    /**
     * 设置缓存
     */
    private List<InnerRuleInfoModel> getRuleListByIDs_Set_Cache(List<InnerRuleInfoModel> cacheRuleInfoList,
                                                                List<InnerRuleInfoModel> ruleInfoList,
                                                                boolean useCache) {
        // 不使用缓存时，则不用去设置缓存
        if (!useCache) {
            return ruleInfoList;
        }

        // 如果http没有获取到值，就直接用缓存的集合
        if (ruleInfoList == null || ruleInfoList.isEmpty()) {
            return cacheRuleInfoList;
        }

        // 将结果集缓存下来（缓存3分钟，ExpireTimeUtil.getNextExpireTime用来确保所有服务器在同一时间过期）
        for (InnerRuleInfoModel model : ruleInfoList) {
            // addMinutes(1) 是避开10:00
            LocalDateTime expireTime = ExpireTimeUtil.getNextExpireTime(3, ExpireTimeUtil.IntervalType.MINUTE, null).plusMinutes(1);
            //cacheManager.getCache("ruleCache").put(model.getRuleID(), model);
        }

        ruleInfoList.addAll(cacheRuleInfoList);

        return ruleInfoList;
    }

    /**
     * 获取缓存
     */
    private Tuple<List<CouponRule>, List<InnerRuleInfoModel>> getRuleListByIDs_Get_Cache(List<CouponRule> ruleList,
                                                                                         boolean useCache) {
        // 剔除缓存后，还需要去获取的券模板集合
        List<CouponRule> searchRuleList = new ArrayList<>();
        // 缓存的接口返回Model集合
        List<InnerRuleInfoModel> cacheRuleInfoList = new ArrayList<>();

        // 不使用缓存
        if (!useCache) {
            return new Tuple<>(ruleList, cacheRuleInfoList);
        }

        // 使用缓存
        for (CouponRule rule : ruleList) {
            // 找到缓存就直接用，没找到就保存到独立集合中，用于后续调用http的入参
            //InnerRuleInfoModel cacheRuleInfo = cacheManager.getCache("ruleCache").get(rule.getId(), InnerRuleInfoModel.class);
            InnerRuleInfoModel cacheRuleInfo = null;
            if (cacheRuleInfo != null) {
                cacheRuleInfoList.add(cacheRuleInfo);
            } else {
                searchRuleList.add(rule);
            }
        }

        return new Tuple<>(searchRuleList, cacheRuleInfoList);
    }

    /**
     * 获取券模块接口请求入参字典
     */
    private Map<Integer, GetRuleListByIDsParam> getRuleListByIDs_GetModulRequest(List<CouponRule> ruleList) {
        Map<Integer, GetRuleListByIDsParam> modulRequestMap = new HashMap<>();

        Map<Integer, List<CouponRule>> ruleLookup = ruleList.stream()
                .collect(Collectors.groupingBy(CouponRule::getPlatformType));

        for (Map.Entry<Integer, List<CouponRule>> entry : ruleLookup.entrySet()) {
            GetRuleListByIDsParam modulRequest = new GetRuleListByIDsParam();
            modulRequest.setRuleIDs(entry.getValue().stream()
                    .map(CouponRule::getPlatformID)
                    .collect(Collectors.toList()));
            modulRequestMap.put(entry.getKey(), modulRequest);
        }
        return modulRequestMap;
    }


    /**
     * 调用各券模块接口
     *
     * @param modulRequestDic 券模块入参
     * @return 券模块接口返回的结果列表
     */
    private List<InnerRuleInfoModel> getRuleListByIDs_CallModul(Map<Integer, GetRuleListByIDsParam> modulRequestDic) {
        List<InnerRuleInfoModel> ruleList = new ArrayList<>();

        // 调用各券模块
        APIResponse<List<InnerRuleInfoModel>> modulResponse = null;
        for (Map.Entry<Integer, GetRuleListByIDsParam> modulRequestKV : modulRequestDic.entrySet()) {
            try {
                String bodyString = httpCommon.modulInvoke(modulRequestKV.getKey(), CouponApiUrl.GetRuleListByIDs_V1_Url, modulRequestKV.getValue());
                modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<List<InnerRuleInfoModel>>>() {
                });

                // 调用成功后将结果集聚合
                if (modulResponse.getCode() == APIClientCode.Success.getCode() && modulResponse.getData() != null) {
                    for (InnerRuleInfoModel ruleInfo : modulResponse.getData()) {
                        ruleInfo.setPlatformType(modulRequestKV.getKey());
                        ruleList.add(ruleInfo);
                    }
                }
            } catch (Exception e) {
                // 异常处理
            }
        }

        return ruleList;
    }

    /**
     * 结果集ID转换
     *
     * @param ruleInfoList 券模块返回的模板信息集合
     * @param ruleList     券中心的模板集合
     */
    private void getRuleListByIDs_ResponseIDConvert(List<InnerRuleInfoModel> ruleInfoList, List<CouponRule> ruleList) {
        if (ruleInfoList == null || ruleInfoList.isEmpty()) {
            return;
        }

        for (InnerRuleInfoModel ruleInfo : ruleInfoList) {
            ruleInfoJoinConvert(ruleInfo);

            if (ruleInfo.getMallLogo() == null && ruleInfo.getJoinMallList() != null && !ruleInfo.getJoinMallList().isEmpty()) {
                ruleInfo.setMallLogo(ruleInfo.getJoinMallList().get(0).getLogo());
            }

            CouponRule rule = ruleList.stream()
                    .filter(x -> x.getPlatformID() == ruleInfo.getPlatformID() && x.getPlatformType() == ruleInfo.getPlatformType())
                    .findFirst()
                    .orElse(null);

            if (rule != null) {
                ruleInfo.setRuleID(rule.getId());
                ruleInfo.setRuleNo(rule.getRuleNo());
                ruleInfo.setPlatformID(rule.getPlatformID());
                ruleInfo.setPlatformRuleNo(rule.getPlatformRuleNo());
            }
        }
    }

    /**
     * 适用商场和核销商户转换，兼容暂时没传或传的不全的券平台
     *
     * @param ruleInfo 券模板信息
     */
    private void ruleInfoJoinConvert(InnerRuleInfoModel ruleInfo) {
        if (ruleInfo.getLevelType() == 0) {
            ruleInfo.setLevelType(LevelType.Mall.getCode());
        }

        if (ruleInfo.getJoinMallList() == null) {
            ruleInfo.setJoinMallList(new ArrayList<>());
        }
        if (ruleInfo.getJoinMallList().isEmpty()) {
            ruleInfo.getJoinMallList().add(new JoinMallDto(ruleInfo.getMallID(), String.format("商场%s", ruleInfo.getMallID())));
        }

        if (ruleInfo.getJoinShopList() == null) {
            ruleInfo.setJoinShopList(new ArrayList<>());
        }
        for (JoinShopDto joinShop : ruleInfo.getJoinShopList()) {
            if (joinShop.getMallID() > 0) {
                continue;
            }
            joinShop.setMallID(ruleInfo.getMallID());
        }
    }

    /**
     * 根据券模板ID集合获取其对应的券模板信息集合
     *
     * @param request 接口入参
     * @return 券模板要展示的数据
     */
    public APIResponse<List<GetRuleListByIDsModel>> getRuleListByIDs(GetRuleListByIDsParam request) {
        APIResponse<List<GetRuleListByIDsModel>> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getRuleIDs() == null || request.getRuleIDs().isEmpty()) {
            return response.setResponse(APIClientCode.ParamError);
        }

        // 获取其对应的公共库中记录的券模板基础信息集合
        List<CouponRule> couponRuleList = couponRuleRepo.getListByIDs(request.getRuleIDs());
        if (couponRuleList == null || couponRuleList.isEmpty()) {
            return response.setResponse(APIClientCode.DataIsNull);
        }

        // 获取其对应的各券模块中的券模板信息
        List<InnerRuleInfoModel> innerRuleList = getRuleListByIDs(couponRuleList, false);
        if (innerRuleList == null || innerRuleList.isEmpty()) {
            return response.setResponse(APIClientCode.DataIsNull);
        }

        // 拼接结果集
        List<GetRuleListByIDsModel> resultList = new ArrayList<>();
        for (InnerRuleInfoModel innerRule : innerRuleList) {
            GetRuleListByIDsModel model = CouponMapping.INSTANCE.toGetRuleListByIDsModel(innerRule);
            resultList.add(model);
        }
        response.setData(resultList);

        return response;
    }


    /**
     * 根据券模板ID获取其对应的券模板详细信息
     *
     * @param request 接口入参
     * @return 券模板详细信息
     */
    public APIResponse<GetRuleDetailByIDModel> getRuleDetailByID(GetRuleDetailByIDParam request) {
        APIResponse<GetRuleDetailByIDModel> response = new APIResponse<>();

        // 基础入参校验
        if (request == null || request.getRuleID() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 获取其对应的公共库中记录的券模板基础信息集合
        CouponRule couponRule = couponRuleRepo.getByID(request.getRuleID());
        if (couponRule == null) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 获取其对应的各券模块中的券模板信息
        List<InnerRuleInfoModel> innerRuleList = getRuleListByIDs(Arrays.asList(couponRule), false);
        if (innerRuleList == null || innerRuleList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }
        InnerRuleInfoModel innerRule = innerRuleList.get(0);

        // 拼接结果集
        response.setData(CouponMapping.INSTANCE.toGetRuleDetailByIDModel(innerRule));
        if (response.getData() != null) {
            // 使用时段描述
            if (StringUtils.isBlank(response.getData().getPartTimeDesc())) {
                List<DailyPartTime> dptList = CouponMapping.INSTANCE.mapDailyPartTimes(response.getData().getDPTList());
                response.getData().setPartTimeDesc(CouponBusiness.getPartTime(response.getData().getPartTimeList(), dptList));
            }

            // 券简介
            if (StringUtils.isBlank(response.getData().getDesc())) {
                response.getData().setDesc(CouponBusiness.generateCouponDesc(
                        CommonEnum.getEnum(response.getData().getType(), CardVoucherType.class),
                        response.getData().getDiscountAmount(),
                        response.getData().getInsteadMoney(),
                        response.getData().getInsteadTime(),
                        response.getData().getDeductible(),
                        response.getData().getReduceMoney(),
                        response.getData().getExchangeInfo(),
                        response.getData().getYouHuiInfo(),
                        response.getData().getDesc()
                ));
            }
        }

        return response;
    }

    /**
     * 获取指定集团券模板下分配到商场的券模板基础信息
     *
     * @param request 请求参数
     * @return 分配到商场的券模板基础信息列表
     */
    public APIResponse<List<GetDistributionForGroupRuleModel>> getDistributionForGroupRule(GetDistributionForGroupRuleRequest request) throws Exception {
        String bodyString = httpCommon.modulInvoke(PlatformType.Mallcoo.getCode(), CouponApiUrl.GetDistributionForGroupRule_V1_Url, request);
        var modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<List<GetDistributionForGroupRuleModel>>>() {
        });
        return modulResponse;
    }


}
