package com.jd.mallcoo.service.core.service.coupon;

import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.CardVoucherType;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.pojo.basic.CouponConfig;
import com.jd.mallcoo.pojo.entity.JoinShop;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.pojo.rule.VerificationRule;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.*;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.GetCVIDetailByIDAndUserModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.GetCouponListByBusinessIDsModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.GetInfoGroupModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.GetUserAppointCouponList_LappModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetCVIDetailByIDAndUserParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetCouponListByBusinessIDsParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetInfoGroupParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetUserAppointCouponList_LappParam;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.basic.CouponConfigRepository;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfo_ESRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponAffiliateRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponDonationInfoRepository;
import com.jd.mallcoo.service.core.repository.rule.CouponRuleRepository;
import com.jd.mallcoo.service.core.repository.rule.VerificationRuleRepository;
import com.jd.mallcoo.service.core.service.core.PubService;
import com.jd.mallcoo.service.core.service.model.GetCouponInfoModel;
import com.jd.mallcoo.service.core.service.othersys.MallService;
import com.jd.mallcoo.service.core.service.rule.GetRuleInfoService;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerGetCouponInfoModel;
import com.jd.mallcoo.service.inner.contract.v1.rule.model.InnerRuleInfoModel;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class CouponInfoService {


    @Autowired
    private CardVoucherInfoRepository couponRepo;

    @Autowired
    private CardVoucherInfo_ESRepository couponEsRepo;

    @Autowired
    private CouponAffiliateRepository couponAffiliateRepo;

    @Autowired
    private MallService mallService;

    @Autowired
    private GetRuleInfoService getRuleInfoService;

    @Autowired
    private CouponConfigRepository couponConfigRepo;

    @Autowired
    private CouponRuleRepository couponRuleRepo;

    @Autowired
    private VerificationRuleRepository verificationRuleRep;

    @Autowired
    private CouponDonationInfoRepository donationRep;

    @Autowired
    private CouponCheckService couponCheckService;

    @Autowired
    private PubService pubService;

    /**
     * 获取当前用户的指定一张卡券详细信息
     * @param request
     * @return
     */
    public APIResponse<GetCVIDetailByIDAndUserModel> getCVIDetailByIDAndUser(GetCVIDetailByIDAndUserParam request) {
        APIResponse<GetCVIDetailByIDAndUserModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || (request.getCouponID() <= 0 && StringUtils.isBlank(request.getVCode()))) {
            return response.setResponse(APIClientCode.ParamError);
        }

        // 获取单张券数据详细信息
        GetCouponInfoModel getCouponInfoResponse = getCouponInfo(request.getMallID(), request.getUserID(), request.getCouponID(), request.getVCode(), request.getDataType());
        if (getCouponInfoResponse.getResponse().getCode() != APIClientCode.Success.getCode() || getCouponInfoResponse.getResponse().getData() == null) {
            response.setCode(getCouponInfoResponse.getResponse().getCode());
            response.setMessage(getCouponInfoResponse.getResponse().getMessage());
            return response;
        }
        CardVoucherInfo coupon = getCouponInfoResponse.getCoupon();
        CouponAffiliate couponAffiliate = getCouponInfoResponse.getCouponAffiliate();

        // 拼接结果集
        response.setData(CouponMapping.INSTANCE.mapInnerGetCouponInfoModelToGetCVIDetailByIDAndUserModel(getCouponInfoResponse.getResponse().getData()));
        response.getData().setCreateTime(coupon.getCreateTime());
        response.getData().setReceiveTime(coupon.getReceiveTime());

        // 特殊处理字段
        response.getData().setVCode(CouponBusiness.getVCodeByShowType(coupon.getVCode(), couponAffiliate.getShowType()));
        response.getData().setVCodeUrl(CouponBusiness.getCodeUrl(response.getData().getVCode(), URLEncoder.encode(response.getData().getVCode(), StandardCharsets.UTF_8), couponAffiliate.getShowType()));
        response.getData().setCouponDesc(CouponBusiness.generateCouponDesc(CommonEnum.getEnum(coupon.getType(), CardVoucherType.class), couponAffiliate.getDiscountAmount(), couponAffiliate.getInsteadMoney(), couponAffiliate.getInsteadTime(),
                couponAffiliate.getDeductible(), couponAffiliate.getReduceMoney(), couponAffiliate.getExchangeInfo(), couponAffiliate.getYouHuiInfo(), couponAffiliate.getDesc()));
        response.getData().setTypeName(CouponBusiness.getTypeDesc(CommonEnum.getEnum(couponAffiliate.getType(), CardVoucherType.class)));

        // 券有效期时间显示格式
        String validityPeriodForamtOld = "yyyy-MM-dd HH:mm:ss";
        response.getData().setValidityPeriodStartDesc(coupon.getEnableTime().format(DateTimeFormatter.ofPattern(validityPeriodForamtOld)));
        response.getData().setValidityPeriodEndDesc(coupon.getOverdueTime().format(DateTimeFormatter.ofPattern(validityPeriodForamtOld)));
        String validityPeriodForamtNew = "yyyy.MM.dd HH:mm";
        response.getData().setValidityPeriodStartDescNew(coupon.getEnableTime().format(DateTimeFormatter.ofPattern(validityPeriodForamtNew)));
        response.getData().setValidityPeriodEndDescNew(coupon.getOverdueTime().format(DateTimeFormatter.ofPattern(validityPeriodForamtNew)));

        response.getData().setValidityPeriodDesc(CouponBusiness.getUseSpanDesc_List(coupon.getEnableTime(), coupon.getOverdueTime(), CommonEnum.getEnum(coupon.getState(), State.class), coupon.getUseState(), couponAffiliate.getPartTimeList(), couponAffiliate.getDPTList()));

        response.getData().setOverdueTimeDesc(coupon.getOverdueTime().format(DateTimeFormatter.ofPattern("yyyy.MM.dd HH:mm")));
        response.getData().setOperatorTimeDesc(coupon.getOperatorTime().format(DateTimeFormatter.ofPattern("yyyy.MM.dd HH:mm")));
        response.getData().setPartTimeDesc(CouponBusiness.getPartTime(couponAffiliate.getPartTimeList(), couponAffiliate.getDPTList()));

        // 券logo处理
        List<JoinShop> joinShopList = CouponMapping.INSTANCE.mapJoinShops(response.getData().getJoinShopList());
        response.getData().setLogoList(CouponBusiness.getLogos(couponAffiliate.getVerification(), couponAffiliate.getMallLogo(), joinShopList, 3));

        // 是否为部分时段可用
        response.getData().setIsPartTimeUse(CouponBusiness.isPartTimeUse(couponAffiliate.getPartTimeList(), couponAffiliate.getDPTList()));
        response.getData().setPlatformType(coupon.getPlatformType());

        // 券使用按钮
        response.getData().setUseButton(CouponMapping.INSTANCE.mapUseButtonModel(couponAffiliate.getUseButton()));

        // 跳转按钮
        response.getData().setJumpButton(pubService.getJumpButton(request.getMallID(), CommonEnum.getEnum(coupon.getType(), CardVoucherType.class), couponAffiliate.getJumpButton()));

        // 备注处理
        response.getData().setRemark1(CouponMapping.INSTANCE.mapRemarkNodeModel(couponAffiliate.getRemark1()));
        response.getData().setRemark2(CouponMapping.INSTANCE.mapRemarkNodeModel(couponAffiliate.getRemark2()));
        response.getData().setRemark3(CouponMapping.INSTANCE.mapRemarkNodeModel(couponAffiliate.getRemark3()));
        response.getData().setRemark4(CouponMapping.INSTANCE.mapRemarkNodeModel(couponAffiliate.getRemark4()));
        response.getData().setRemark5(CouponMapping.INSTANCE.mapRemarkNodeModel(couponAffiliate.getRemark5()));
        response.getData().setRemark6(CouponMapping.INSTANCE.mapRemarkNodeModel(couponAffiliate.getRemark6()));
        response.getData().setRemark7(CouponMapping.INSTANCE.mapRemarkNodeModel(couponAffiliate.getRemark7()));
        response.getData().setRemark8(CouponMapping.INSTANCE.mapRemarkNodeModel(couponAffiliate.getRemark8()));
        response.getData().setRemark9(CouponMapping.INSTANCE.mapRemarkNodeModel(couponAffiliate.getRemark9()));
        response.getData().setRemark10(CouponMapping.INSTANCE.mapRemarkNodeModel(couponAffiliate.getRemark10()));

        return response;
    }

    /**
     * 根据CouponID或VCode获取指定券的明细
     * @param request
     * @return
     */
    public APIResponse<com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.CouponByIDOrVCodeModel> couponByIDOrVCode(com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.CouponByIDOrVCodeParam request) {
        APIResponse<com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.CouponByIDOrVCodeModel> response = new APIResponse<>();

        if (request == null || request.getMallID() <= 0 || (request.getCouponID() <= 0 && StringUtils.isBlank(request.getVCode()))) {
            return response.setResponse(APIClientCode.ParamError);
        }

        GetCouponInfoModel getCouponInfoResponse = getCouponInfo(request.getMallID(), 0, request.getCouponID(), request.getVCode(), 0);
        if (getCouponInfoResponse.getResponse().getCode() != APIClientCode.Success.getCode() || getCouponInfoResponse.getResponse().getData() == null) {
            response.setCode(getCouponInfoResponse.getResponse().getCode());
            response.setMessage(getCouponInfoResponse.getResponse().getMessage());
            return response;
        }
        InnerGetCouponInfoModel innerCouponModel = getCouponInfoResponse.getResponse().getData();

        response.setData(CouponMapping.INSTANCE.mapInnerGetCouponInfoModelToCouponByIDOrVCodeModel(innerCouponModel));
        response.getData().setCouponDesc(CouponBusiness.getUseSpanDescInfo(innerCouponModel.getEnableTime(), innerCouponModel.getOverdueTime()));
        java.util.List<com.jd.mallcoo.pojo.entity.DailyPartTime> dailyPartTimeList = CouponMapping.INSTANCE.mapDailyPartTimes(innerCouponModel.getDPTList());
        response.getData().setUsePartTime(CouponBusiness.getPartTime(innerCouponModel.getPartTimeList(), dailyPartTimeList));

        return response;
    }

    /**
     * 查询单张券的基本信息
     * @param request
     * @return
     */
    public APIResponse<com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.QuerySingleCouponModel> querySingleCouponBasicMessage(com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.QuerySingleCouponParam request) {
        APIResponse<com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.QuerySingleCouponModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || (request.getCardVoucherInfoID() <= 0 && StringUtils.isBlank(request.getVCode()))) {
            return response.setResponse(APIClientCode.ParamError);
        }

        // 获取单张券数据详细信息
        GetCouponInfoModel getCouponInfoResponse = getCouponInfo(request.getMallID(), 0, request.getCardVoucherInfoID(), request.getVCode(), 0);
        if (getCouponInfoResponse.getResponse().getCode() != APIClientCode.Success.getCode() || getCouponInfoResponse.getResponse().getData() == null) {
            response.setCode(getCouponInfoResponse.getResponse().getCode());
            response.setMessage(getCouponInfoResponse.getResponse().getMessage());
            return response;
        }
        CouponAffiliate couponAffiliate = getCouponInfoResponse.getCouponAffiliate();

        // 拼接结果集
        response.setData(CouponMapping.INSTANCE.mapInnerGetCouponInfoModelToQuerySingleCouponModel(getCouponInfoResponse.getResponse().getData()));
        response.getData().setCouponDesc(CouponBusiness.getUseSpanDescInfo(getCouponInfoResponse.getResponse().getData().getEnableTime(), getCouponInfoResponse.getResponse().getData().getOverdueTime()));
        response.getData().setUsePartTime(CouponBusiness.getPartTime(couponAffiliate.getPartTimeList(), couponAffiliate.getDPTList()));

        return response;
    }

    /**
     * 获取当前用户的指定一张卡券详细信息
     * @param mallID
     * @param userID
     * @param couponID
     * @param vcode
     * @param dataType
     * @return
     */
    private GetCouponInfoModel getCouponInfo(long mallID, long userID, long couponID, String vcode, int dataType) {
        APIResponse<InnerGetCouponInfoModel> response = new APIResponse<>();

        // 查询券及券附属模板信息
        CardVoucherInfo coupon = getCouponForRepo(mallID, userID, couponID, vcode, dataType);
        if (coupon == null) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return new GetCouponInfoModel(response, null, null);
        }
        CouponAffiliate couponAffiliate = couponAffiliateRepo.getByCouponID(coupon.getId());
        if (coupon == null || couponAffiliate == null) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return new GetCouponInfoModel(response, null, null);
        }
        VerificationRule vr = verificationRuleRep.getByVerisionID(coupon.getVerifiRuleVersionID());

        // 拼接结果集
        InnerGetCouponInfoModel data = CouponMapping.INSTANCE.mapCouponAffiliateToInnerGetCouponInfoModel(couponAffiliate);
        data.setState(coupon.getState());
        data.setCouponID(coupon.getId());
        data.setEnableTime(coupon.getEnableTime());
        data.setOverdueTime(coupon.getOverdueTime());
        data.setEntranceVoucherInfo(coupon.getEntranceVoucherInfo());

        // 核销相关信息
        data.setVerification(coupon.getVerification());
        data.setVerificationSource(coupon.getVerificationSource());
        data.setOperatorShopID(coupon.getOperatorShopID());
        data.setOperatorShopName(coupon.getOperatorShopName());
        data.setOperatorMallID(coupon.getOperatorMallID());
        data.setOperatorMallName(coupon.getOperatorMallName());
        data.setOperatorID(coupon.getOperatorID());
        data.setOperatorName(coupon.getOperatorName());
        data.setOperatorTime(coupon.getOperatorTime());

        data.setPICMID(coupon.getPutInCouponManageID());
        data.setUseState(coupon.getUseState());
        data.setVCode(coupon.getVCode());
        data.setUserID(coupon.getUserID());
        data.setNickName(coupon.getNickName());
        data.setMobile(coupon.getMobile());

        data.setDPTList(CouponMapping.INSTANCE.mapDailyPartTimeModels(couponAffiliate.getDPTList()));
        if (vr != null && vr.getJoinMallList() != null) {
            data.setJoinMallList(CouponMapping.INSTANCE.mapJoinMallModels(vr.getJoinMallList()));
        }
        if (vr != null && vr.getJoinShopList() != null) {
            data.setJoinShopList(CouponMapping.INSTANCE.mapJoinShopModels(vr.getJoinShopList()));
        }
        data.setDesc(CouponBusiness.generateCouponDesc(CommonEnum.getEnum(couponAffiliate.getType(), CardVoucherType.class), couponAffiliate.getDiscountAmount(), couponAffiliate.getInsteadMoney(), couponAffiliate.getInsteadTime(),
                couponAffiliate.getDeductible(), couponAffiliate.getReduceMoney(), couponAffiliate.getExchangeInfo(), couponAffiliate.getYouHuiInfo(), couponAffiliate.getDesc()));
        data.setIsCompensation(coupon.getIsCompensation());
        data.setIsCompenScale(coupon.getIsCompenScale());

        data.setIsDonation(getIsDonation(coupon, couponAffiliate.getDonationCount()));

        response.setData(data);
        return new GetCouponInfoModel(response, coupon, couponAffiliate);
    }

    /**
     * 从对应仓储中获取指定券的数据
     * @param mallID
     * @param userID
     * @param couponID
     * @param vcode
     * @param dataType
     * @return
     */
    private CardVoucherInfo getCouponForRepo(long mallID, long userID, long couponID, String vcode, int dataType) {
        if (dataType == 1) {
            return couponEsRepo.getVeryEarlyInfo(mallID, userID, couponID, vcode);
        } else {
            return couponRepo.getInfo(mallID, userID, couponID, vcode);
        }
    }

    /**
     * 获取指定券是否可以转赠
     * @param coupon
     * @param donationCount
     * @return
     */
    private boolean getIsDonation(CardVoucherInfo coupon, int donationCount) {
        // 1. 如果券上的转赠开关是关闭的，则不能转赠
        if (!coupon.getIsDonation()) {
            return false;
        }

        // 2. 查看当前券状态是否还能转赠
        if (coupon.getState() != State.Normal.getCode() || coupon.getUseState() != UseCouponState.Normal.getCode()) {
            return false;
        }

        // 3. 查看是否还有剩余转赠次数
        long useCount = donationRep.getCountByCouponID(coupon.getMallID(), coupon.getId());
        return useCount < donationCount;
    }

    /**
     * 根据事务ID集合获取对应的卡券集合
     *
     * @param request 请求参数
     * @return 卡券集合响应
     */
    public APIResponse<GetCouponListByBusinessIDsModel> getCouponListByBusinessIDs(GetCouponListByBusinessIDsParam request) {
        APIResponse<GetCouponListByBusinessIDsModel> response = new APIResponse<GetCouponListByBusinessIDsModel>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getBusinessIDList() == null || request.getBusinessIDList().size() == 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 获取券相关信息
        List<CardVoucherInfo> couponList = couponRepo.getListByBusinessIDs(request.getMallID(), request.getUID(), request.getBusinessIDList());
        if (couponList == null || couponList.size() == 0) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        List<Long> couponIDs = couponList.stream().map(x -> x.getId()).collect(Collectors.toList());
        List<CouponAffiliate> couponAffiliateList = couponAffiliateRepo.getBaseListByCouponIDs(couponIDs);
        if (couponAffiliateList == null || couponAffiliateList.size() == 0) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }

        // 处理结果集并拼接
        response.setData(new GetCouponListByBusinessIDsModel());
        response.getData().setGetCouponListByBusinessIDsDic(new HashMap<String, List<GetCouponListByBusinessIDs_Out>>());

        Map<String, List<CardVoucherInfo>> cviDic = couponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getBussinessID));

        for (String cviDicKey : cviDic.keySet()) {
            response.getData().getGetCouponListByBusinessIDsDic().put(cviDicKey, new ArrayList<GetCouponListByBusinessIDs_Out>());

            for (CardVoucherInfo cviDicValue : cviDic.get(cviDicKey)) {
                CouponAffiliate couponAffiliate = couponAffiliateList.stream()
                        .filter(x -> x.getCouponID() == cviDicValue.getId())
                        .findFirst()
                        .orElse(null);

                if (couponAffiliate == null) {
                    continue;
                }

                GetCouponListByBusinessIDs_Out outModel = new GetCouponListByBusinessIDs_Out();
                outModel.setCouponRuleID(cviDicValue.getCouponCenterRuleID());
                outModel.setCouponRuleNo(couponAffiliate.getCouponCenterRuleNo());
                outModel.setCouponID(cviDicValue.getId());
                outModel.setCVIID(cviDicValue.getId());
                outModel.setVCode(cviDicValue.getVCode());
                outModel.setName(cviDicValue.getName());
                outModel.setType(cviDicValue.getType());
                outModel.setUseState(cviDicValue.getUseState());
                outModel.setState(cviDicValue.getState());
                outModel.setShowType(couponAffiliate.getShowType());
                outModel.setValidityPeriodDesc(CouponBusiness.getUseSpanDesc_List(
                        cviDicValue.getEnableTime(),
                        cviDicValue.getOverdueTime(),
                        CommonEnum.getEnum(cviDicValue.getState(), State.class),
                        cviDicValue.getUseState(),
                        couponAffiliate.getPartTimeList(),
                        couponAffiliate.getDPTList()));
                outModel.setEnableTime(cviDicValue.getEnableTime());
                outModel.setOverdueTime(cviDicValue.getOverdueTime());

                response.getData().getGetCouponListByBusinessIDsDic().get(cviDicKey).add(outModel);

                outModel.setVCode(CouponBusiness.getVCodeByShowType(outModel.getVCode(), outModel.getShowType()));
                outModel.setCodeUrl(CouponBusiness.getCodeUrl(outModel.getVCode(), java.net.URLEncoder.encode(outModel.getVCode()), outModel.getShowType()));
            }
        }

        return response;
    }

    /**
     * 根据发券订单/券码集合，获取对应的券信息整合
     *
     * @param request 接口入参
     * @return 券信息整合结果
     */
    public APIResponse<List<GetInfoGroupModel>> getInfoGroup(GetInfoGroupParam request) {
        APIResponse<List<GetInfoGroupModel>> response = new APIResponse<List<GetInfoGroupModel>>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getUserID() <= 0 || request.getBusinessIDList() == null || request.getBusinessIDList().size() == 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 获取券信息和对应券模板基本信息 及校验
        // 券基本信息获取及验证
        List<CardVoucherInfo> couponList = couponRepo.getListByBusinessIDs(request.getMallID(), request.getUserID(), request.getBusinessIDList());
        if (couponList == null || couponList.size() == 0) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 排序：可用券排前面、其次是券模板排在一起，最后是最近过期
        List<CardVoucherInfo> allCouponList = new ArrayList<CardVoucherInfo>();
        List<Long> normalCouponIDs = new ArrayList<>();
        // 可用券
        LocalDateTime now = LocalDateTime.now();
        List<CardVoucherInfo> normalCouponList = couponList.stream()
                .filter(x -> x.getUseState() == UseCouponState.Normal.getCode() &&
                        x.getState() == State.Normal.getCode() &&
                        x.getEnableTime().compareTo(now) <= 0 &&
                        x.getOverdueTime().compareTo(now) > 0)
                .collect(Collectors.toList());

        if (normalCouponList != null && normalCouponList.size() > 0) {
            normalCouponList = normalCouponList.stream()
                    .sorted((a, b) -> {
                        int result = Long.compare(a.getCouponCenterRuleID(), b.getCouponCenterRuleID());
                        if (result == 0) {
                            return a.getOverdueTime().compareTo(b.getOverdueTime());
                        }
                        return result;
                    })
                    .collect(Collectors.toList());
            allCouponList.addAll(normalCouponList);
            normalCouponIDs = normalCouponList.stream().map(x -> x.getId()).collect(Collectors.toList());
        } else {
            normalCouponIDs = new ArrayList<Long>();
        }

        // 除可用券之外的其它券
        List<Long> finalNormalCouponIDs = normalCouponIDs;
        List<CardVoucherInfo> otherCouponList = couponList.stream()
                .filter(x -> !finalNormalCouponIDs.contains(x.getId()))
                .collect(Collectors.toList());

        if (otherCouponList != null && otherCouponList.size() > 0) {
            allCouponList.addAll(otherCouponList);
        }

        Map<Long, List<CardVoucherInfo>> couponDic = allCouponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getCouponCenterRuleID));

        // 券模板基本信息获取及验证
        List<CouponAffiliate> affiliateList = null;
        if (request.getBusinessIDList().size() > 0 && request.getRuleNo() != null && !request.getRuleNo().trim().isEmpty()) {
            // 获取指定的券模板（注：因为每一张券对应的券模板附属信息都不一样，此处取第一个）
            List<Long> allCouponIDs = couponList.stream().map(x -> x.getId()).collect(Collectors.toList());
            CouponAffiliate affiliate = couponAffiliateRepo.getByCouponIDsAndRuleNo(allCouponIDs, request.getRuleNo());
            if (affiliate != null) {
                affiliateList = new ArrayList<CouponAffiliate>();
                affiliateList.add(affiliate);
            }
        } else {
            // 获取券上对应的所有附属规则信息
            List<Long> couponIDs = couponList.stream().map(x -> x.getId()).collect(Collectors.toList());
            affiliateList = couponAffiliateRepo.getListByCouponIDs(couponIDs);
        }

        if (affiliateList == null || affiliateList.size() == 0) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }

        // 券核销商户
        List<VerificationRule> vrList = verificationRuleRep.getListByVersionIDs(
                couponList.stream().map(x -> x.getVerifiRuleVersionID()).collect(Collectors.toList())
        );

        // 商场配置口令核销
        boolean hasPasswordForVerify = mallService.hasPasswordForVerifyByMall(request.getMallID());

        // 拼接结果集
        response.setData(new ArrayList<GetInfoGroupModel>());
        List<Long> ruleIDs = affiliateList.stream()
                .map(x -> x.getCouponCenterRuleID())
                .distinct()
                .collect(Collectors.toList());

        for (Long couponCenterRuleID : ruleIDs) {
            CouponAffiliate affiliate = affiliateList.stream()
                    .filter(x -> x.getCouponCenterRuleID() == couponCenterRuleID)
                    .findFirst()
                    .orElse(null);

            GetInfoGroupModel model = CouponMapping.INSTANCE.toGetInfoGroupModel(affiliate);
            response.getData().add(model);

            // 此规则下的券聚合处理
            if (!couponDic.containsKey(couponCenterRuleID)) {
                continue;
            }

            List<CardVoucherInfo> couponForRuleList = couponDic.get(couponCenterRuleID);
            if (couponForRuleList == null) {
                continue;
            }

            List<GetInfoGroupCoupon_Out> outList = couponForRuleList.stream().map(t -> {
                return CouponMapping.INSTANCE.toGetInfoGroupCoupon_Out(t);
            }).collect(Collectors.toList());
            model.setGetInfoGroupCouponList(outList);

            for (GetInfoGroupCoupon_Out getInfoGroupCoupon : model.getGetInfoGroupCouponList()) {
                // Vcode处理
                getInfoGroupCoupon.setVCode(CouponBusiness.getVCodeByShowType(getInfoGroupCoupon.getVCode(), affiliate.getShowType()));
                // 有效期描述处理
                getInfoGroupCoupon.setValidityPeriod(CouponBusiness.getUseSpanDescInfo(getInfoGroupCoupon.getEnableTime(), getInfoGroupCoupon.getOverdueTime()));
                getInfoGroupCoupon.setValidityPeriodNear(CouponBusiness.getUseSpanDesc_List(
                        getInfoGroupCoupon.getEnableTime(),
                        getInfoGroupCoupon.getOverdueTime(),
                        CommonEnum.getEnum(getInfoGroupCoupon.getState(), State.class),
                        getInfoGroupCoupon.getUseState(),
                        affiliate.getPartTimeList(),
                        affiliate.getDPTList()
                ));

                // 跳转按钮
                getInfoGroupCoupon.setJumpButton(pubService.getJumpButton(request.getMallID(), CommonEnum.getEnum(affiliate.getType(), CardVoucherType.class), affiliate.getJumpButton()));

                // 券使用时段相关
                getInfoGroupCoupon.setPartTimeList(affiliate.getPartTimeList());
                getInfoGroupCoupon.setDPTList(CouponMapping.INSTANCE.mapDailyPartTimeModels(affiliate.getDPTList()));
                getInfoGroupCoupon.setPartTimeDesc(CouponBusiness.getPartTime(affiliate.getPartTimeList(), affiliate.getDPTList()));

                getInfoGroupCoupon.setServerTime(LocalDateTime.now());
            }

            // 核销商户（TODO：临时处理）
            VerificationRule vr = vrList.stream()
                    .filter(x -> x.getId() == couponForRuleList.get(0).getVerifiRuleVersionID())
                    .findFirst()
                    .orElse(null);

            if (vr != null && vr.getJoinMallList() != null) {
                model.setJoinMallList(CouponMapping.INSTANCE.mapJoinMallModels(vr.getJoinMallList()));
            }
            if (vr != null && vr.getJoinShopList() != null) {
                model.setJoinShopList(CouponMapping.INSTANCE.mapJoinShopModels(vr.getJoinShopList()));
            }


            // 数量计算
            model.setSumCount(model.getGetInfoGroupCouponList().size());
            model.setNormalCount((int) model.getGetInfoGroupCouponList().stream()
                    .filter(x -> x.getUseState() == UseCouponState.Normal.getCode() && x.getState() == State.Normal.getCode())
                    .count());

            // Logo处理
            model.setLogoList(CouponBusiness.getLogos(affiliate.getVerification(), affiliate.getMallLogo(), vr != null ? vr.getJoinShopList() : null, 3));
            // 口令核销
            if (hasPasswordForVerify && affiliate.getIsPwdForVerify()) {
                model.setIsPwdForVerify(true);
            }
            // 是否部分时段可用
            model.setIsPartTimeUse(CouponBusiness.isPartTimeUse(affiliate.getPartTimeList(), affiliate.getDPTList()));
        }

        return response;
    }


    /**
     * 获取某商场下用户指定的券
     *
     * @param request 请求参数
     * @return API响应
     */
    public APIResponse<GetUserAppointCouponList_LappModel> getUserAppointCouponList_Lapp(GetUserAppointCouponList_LappParam request) {
        APIResponse<GetUserAppointCouponList_LappModel> response = new APIResponse<GetUserAppointCouponList_LappModel>();

        // 基础参数校验
        if (request == null || request.getCVIIDList() == null || request.getCVIIDList().size() == 0 || request.getMallID() <= 0 || request.getUserID() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 通过券ID集合获取券详情集合
        List<CardVoucherInfo> cviList = couponRepo.getListByUserAndIDs(request.getCVIIDList(), request.getMallID(), request.getUserID());
        // 判断是否存在券
        if (cviList == null || cviList.size() == 0) {
            return response;
        }

        // 获取券对应的附属信息
        List<CouponAffiliate> couponAffiliateList = couponAffiliateRepo.getListByCouponIDs(cviList.stream().map(x -> x.getId()).collect(Collectors.toList()));
        if (couponAffiliateList == null || couponAffiliateList.size() == 0) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc() + "；找不到券对应的附属信息！");
            return response;
        }
        List<VerificationRule> vrList = verificationRuleRep.getListByVersionIDs(cviList.stream().map(x -> x.getVerifiRuleVersionID()).collect(Collectors.toList()));

        // 获取券模板信息
        List<CouponRule> couponRuleList = couponRuleRepo.getListByIDs(cviList.stream().map(x -> x.getCouponCenterRuleID()).collect(Collectors.toList()));
        List<InnerRuleInfoModel> ruleInfoList = getRuleInfoService.getRuleListByIDs(couponRuleList, false);
        if (ruleInfoList == null) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc() + "；券信息里面的券模板ID在券模板表中查询不到数据！");
        }

        CouponConfig cc = couponConfigRepo.getByMallID(request.getMallID());
        cc = cc != null ? cc : new CouponConfig() {{
            setIsWXCoupon(false);
            setIsVerifyPhone(false);
        }};

        // 结果集拼接
        response.setData(new GetUserAppointCouponList_LappModel());
        response.getData().setGetUserAppointCoupon_LappOutList(new ArrayList<GetUserAppointCouponList_Lapp_Out>());

        for (CardVoucherInfo item : cviList) {
            GetUserAppointCouponList_Lapp_Out outModel = CouponMapping.INSTANCE.toGetUserAppointCouponList_Lapp_Out(item);
            VerificationRule vr = vrList.stream().filter(x -> x.getId() == item.getVerifiRuleVersionID()).findFirst().orElse(null);
            CouponAffiliate cvr = couponAffiliateList.stream().filter(x -> x.getCouponID() == item.getId()).findFirst().orElse(null);
            if (cvr == null) {
                continue;
            }
            outModel.setName(cvr.getName());
            outModel.setSubtitle(cvr.getSubtitle());
            outModel.setSingleCosts(cvr.getSingleCosts());
            outModel.setColor(cvr.getColor());
            outModel.setReduceMoney(cvr.getReduceMoney());
            outModel.setDeductible(cvr.getDeductible());
            outModel.setDiscountAmount(cvr.getDiscountAmount());
            outModel.setDesc(cvr.getDesc());
            outModel.setCoverImage(cvr.getCoverImage());
            outModel.setConsumerHotline(cvr.getConsumerHotline());
            outModel.setPartTimeList(cvr.getPartTimeList());
            outModel.setIsShareLQLink(cvr.getIsShareLQLink());
            if (vr != null && vr.getJoinMallList() != null) {
                outModel.setJoinMallList(CouponMapping.INSTANCE.mapJoinMallModels(vr.getJoinMallList()));
            }
            if (vr != null && vr.getJoinShopList() != null) {
                outModel.setJoinShopList(CouponMapping.INSTANCE.mapJoinShopModels(vr.getJoinShopList()));
            }
            outModel.setIsPwdForVerify(cvr.getIsPwdForVerify());
            outModel.setOperationTips(cvr.getOperationTips());
            outModel.setUseDesc(cvr.getUseDesc());
            outModel.setInsteadMoney(cvr.getInsteadMoney());
            outModel.setInsteadTime(cvr.getInsteadTime());
            outModel.setExchangeInfo(cvr.getExchangeInfo());
            outModel.setYouHuiInfo(cvr.getYouHuiInfo());
            outModel.setSubsidy(cvr.getSubsidy());
            outModel.setShowType(cvr.getShowType());
            outModel.setIsVerifyPhone(cc.getIsVerifyPhone());

            response.getData().getGetUserAppointCoupon_LappOutList().add(outModel);
        }

        return response;
    }

}
