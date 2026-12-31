package com.jd.mallcoo.service.core.service.coupon;

import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.common.business.DateTimeBusiness;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.CouponChangeChannelV2;
import com.jd.mallcoo.enums.basic.VerificationType;
import com.jd.mallcoo.pojo.entity.JoinShop;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.pojo.rule.VerificationRule;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.CouponPageByUID_Out;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.CouponPageByUIDModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.GetMyCouponListModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.CouponPageByUIDParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetMyCouponListBaseParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetMyCouponListParam;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfo_ESRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponAffiliateRepository;
import com.jd.mallcoo.service.core.repository.rule.CouponRuleRepository;
import com.jd.mallcoo.service.core.repository.rule.PutInCouponManageRepository;
import com.jd.mallcoo.service.core.repository.rule.VerificationRuleRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.util.List;
import java.util.ArrayList;
import java.util.Map;
import java.util.stream.Collectors;


/**
 * 我的券 相关service
 */
@Service
public class MyCouponService {


    /**
     * 券表 - 仓储
     */
    @Autowired
    private CardVoucherInfoRepository couponRepo;

    /**
     * 券表 - ES仓储
     */
    @Autowired
    private CardVoucherInfo_ESRepository couponEsRepo;

    /**
     * 券附属信息表 - 仓储
     */
    @Autowired
    private CouponAffiliateRepository couponAffiliateRepo;

    /**
     * 券模板表 - 仓储
     */
    @Autowired
    private CouponRuleRepository ruleRepo;

    /**
     * 投放表 - 仓储
     */
    @Autowired
    private PutInCouponManageRepository picmRepo;

    /**
     * 核销商户 - 仓储
     */
    @Autowired
    private VerificationRuleRepository verificationRuleRepo;

    /**
     * 根据UID查询该用户所有指定的券（分页）
     *
     * @param request          请求参数
     * @param couponMaxPageSize 获取用户券列表的每页最多可获取条数
     * @return APIResponse<CouponPageByUIDModel>
     */
    public APIResponse<CouponPageByUIDModel> couponPageByUID(CouponPageByUIDParam request, int couponMaxPageSize) {
        APIResponse<CouponPageByUIDModel> response = new APIResponse<>();

        // 参数校验
        if (request == null || request.getMallID() <= 0 || request.getUserID() <= 0 || request.getPageSize() <= 0 || request.getMinID() < 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }
        if (request.getPageSize() > couponMaxPageSize) {
            response.setCode(APIClientCode.PageSizeOut.getCode());
            response.setMessage(APIClientCode.PageSizeOut.getDesc() + "，Max：" + couponMaxPageSize);
            return response;
        }

        // 获取卡券相关信息
        Map.Entry<List<CardVoucherInfo>, Long> cviResult = couponRepo.getPageByUIDAndTypeState(request.getMallID(), request.getUserID(), request.getCardVoucherType(), request.getUseCouponState(), request.getMinID(), request.getPageSize());
        if (cviResult == null || cviResult.getKey().isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 获取其对应的券附属信息列表
        List<Long> couponIDs = cviResult.getKey().stream().map(CardVoucherInfo::getId).collect(Collectors.toList());
        List<CouponAffiliate> couponAffiliateList = couponAffiliateRepo.getListByCouponIDs(couponIDs);
        if (couponAffiliateList == null || couponAffiliateList.isEmpty()) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }

        // 拼接返回结果集
        CouponPageByUIDModel data = new CouponPageByUIDModel();
        data.setCount(cviResult.getValue());
        data.setCouponPageByUIDList(new ArrayList<>());

        for (CardVoucherInfo cviInfo : cviResult.getKey()) {
            CouponAffiliate couponAffiliate = couponAffiliateList.stream()
                    .filter(x -> x.getCouponID() == cviInfo.getId())
                    .findFirst()
                    .orElse(null);

            if (couponAffiliate == null) {
                response.setCode(APIClientCode.DataError.getCode());
                response.setMessage(APIClientCode.DataError.getDesc());
                return response;
            }

            CouponPageByUID_Out model = new CouponPageByUID_Out();
            model.setCouponID(cviInfo.getId());
            model.setVCode(cviInfo.getVCode());
            model.setCouponRuleNo(couponAffiliate.getCouponCenterRuleNo());
            model.setDeductible(couponAffiliate.getDeductible());
            model.setDiscountAmount(couponAffiliate.getDiscountAmount());
            model.setEnableTime(cviInfo.getEnableTime());
            model.setOverdueTime(cviInfo.getOverdueTime());
            model.setExchangeInfo(couponAffiliate.getExchangeInfo());
            model.setInsteadMoney(couponAffiliate.getInsteadMoney());
            model.setInsteadTime(couponAffiliate.getInsteadTime());
            model.setName(couponAffiliate.getName());
            model.setReduceMoney(couponAffiliate.getReduceMoney());
            model.setSubtitle(couponAffiliate.getSubtitle());
            model.setType(couponAffiliate.getType());
            model.setUseState(cviInfo.getUseState());
            model.setShowType(couponAffiliate.getShowType());
            model.setYouHuiInfo(couponAffiliate.getYouHuiInfo());
            model.setSubsidy(couponAffiliate.getSubsidy());
            model.setIsCompensation(cviInfo.getIsCompensation());

            data.getCouponPageByUIDList().add(model);
        }

        response.setData(data);
        return response;
    }

    /**
     * 我的券列表分页查询（支持多种组合条件，查询某个用户的券列表）
     *
     * @param request 请求参数
     * @return APIResponse<List<GetMyCouponListModel>>
     */
    public APIResponse<List<GetMyCouponListModel>> getMyCouponList(GetMyCouponListParam request) {
        APIResponse<List<GetMyCouponListModel>> response = new APIResponse<>();

        // 基础参数校验及处理
        APIResponse checkResponse = getMyCoupon_CheckRequest(request);
        if (checkResponse.getCode() != APIClientCode.Success.getCode()) {
            return response.setResponse(checkResponse);
        }
        if (request.getMinID() > 0 && request.getPageIndex() > 1) {
            return response.setResponse(APIClientCode.ParamError, "请勿同时使用两种分页方式");
        }
        if (request.getPageType() == 2 && request.getPageIndex() < 1) {
            return response.setResponse(APIClientCode.ParamError, "按照页码分页时，请正确传入页码和分页方式类型");
        }

        // 基础数据获取及基本校验
        int limit = getMyCouponLimit(request, request.getPageSize());

        // 获取券集合
        List<CardVoucherInfo> couponList = getMyCouponListForRepo(request, limit);
        if (couponList.isEmpty()) {
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 获取其对应的附属券模板数据
        List<Long> couponIDs = couponList.stream().map(CardVoucherInfo::getId).collect(Collectors.toList());
        List<CouponAffiliate> couponAffiliateList = couponAffiliateRepo.getListByCouponIDs(couponIDs);
        if (couponAffiliateList.isEmpty()) {
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 核销商户集合
        List<VerificationRule> vrList = verificationRuleRepo.getListByVersionIDs(couponList.stream().map(CardVoucherInfo::getVerifiRuleVersionID).collect(Collectors.toList()));

        // 普通过滤
        couponList = normalFilter(vrList, couponList, request);
        // "当前有效券" 的查询类别处理
        couponList = getMyCouponListUsable(couponAffiliateList, vrList, couponList, request);

        // 拼接结果集
        response.setData(new ArrayList<>());
        for (CardVoucherInfo cvi : couponList) {
            CouponAffiliate couponAffiliate = couponAffiliateList.stream()
                    .filter(x -> x.getCouponID() == cvi.getId())
                    .findFirst()
                    .orElse(null);
            if (couponAffiliate == null) {
                continue;
            }
            VerificationRule vr = vrList.stream()
                    .filter(x -> x.getId() == cvi.getVerifiRuleVersionID())
                    .findFirst()
                    .orElse(null);

            GetMyCouponListModel myCouponModel = getMyCouponModel(cvi, couponAffiliate, vr, request.getJoinShopIDList());
            response.getData().add(myCouponModel);
        }

        return response;
    }

    /**
     * 从指定数据源中获取对应用户券集合
     *
     * @param request 请求参数
     * @param limit 限制数量
     * @return 用户券集合
     */
    private List<CardVoucherInfo> getMyCouponListForRepo(GetMyCouponListParam request, int limit) {
        List<CardVoucherInfo> couponList;
        if (request.getSearchType() == 4) {
            couponList = couponEsRepo.getListByMyVeryEarlyCoupon(request, limit);
        } else {
            couponList = couponRepo.getListByMyCoupon(request, limit);
        }

        return couponList;
    }

    /**
     * 获取数据库Limit数量
     * @param request 基础用户券查询接口入参对象
     * @param pageSize 每页条数
     * @return int
     */
    private int getMyCouponLimit(GetMyCouponListBaseParam request, int pageSize) {
        // 是否需要查大量数据出来
        if (myCouponIsLarge(request)) {
            return 500;
        }

        return pageSize;
    }

    /**
     * 是否要查大量用户券数据出来
     * @param request GetMyCouponListBaseParam
     * @return boolean
     */
    private boolean myCouponIsLarge(GetMyCouponListBaseParam request) {
        // 当前可用券 或 模糊搜索，都需要查大量数据出来在内存中过滤
        if (myCouponIsUsable(request) || myCouponIsNormalFilter(request)) {
            return true;
        }

        return false;
    }

    /**
     * 判断是否要查询当前可用券
     * @param request GetMyCouponListBaseParam
     * @return boolean
     */
    private boolean myCouponIsUsable(GetMyCouponListBaseParam request) {
        if (request.getSearchType() == 2) { // 当查询 当前有效券 时，不能在数据库中直接分页，必须要全部查询出来之后重新过滤，再分页
            return true;
        }

        return false;
    }


    /**
     * 是否需要普通过滤
     * @param request GetMyCouponListBaseParam
     * @return boolean
     */
    private boolean myCouponIsNormalFilter(GetMyCouponListBaseParam request) {
        // 模糊搜索，需要查询出大量数据来过滤
        if (request.getKeyword() != null && !request.getKeyword().trim().isEmpty()) {
            return true;
        }

        return false;
    }

    /**
     * 普通过滤
     *
     * @param vrList     核销规则列表
     * @param couponList 券列表
     * @param request    请求参数
     * @return 过滤后的券列表
     */
    private List<CardVoucherInfo> normalFilter(List<VerificationRule> vrList, List<CardVoucherInfo> couponList, GetMyCouponListBaseParam request) {
        // 是否需要做普通过滤
        if (!myCouponIsNormalFilter(request)) {
            return couponList;
        }

        // 过滤后的新的券集合
        List<CardVoucherInfo> newCouponList = new ArrayList<>(couponList.size());
        // 可用券之外的独立搜索
        for (CardVoucherInfo coupon : couponList) {
            VerificationRule vr = vrList.stream()
                    .filter(x -> x.getId() == coupon.getVerifiRuleVersionID())
                    .findFirst()
                    .orElse(null);

            // 关键字搜索
            if (!keywordFilter(request.getKeyword(), coupon, vr)) {
                continue;
            }

            newCouponList.add(coupon);
        }

        return newCouponList;
    }

    /**
     * 关键字搜索过滤
     *
     * @param keyword 关键字
     * @param coupon  券实体
     * @param vr      券核销对象实体
     * @return 是否通过过滤
     */
    private boolean keywordFilter(String keyword, CardVoucherInfo coupon, VerificationRule vr) {
        // 1. 没有传入模糊搜索值，则不用过滤掉
        if (keyword == null || keyword.trim().isEmpty()) {
            return true;
        }

        String keywordUpper = keyword.toUpperCase();

        // 2. 如果券名称匹配，则不用过滤掉
        if (coupon.getName().toUpperCase().contains(keywordUpper)) {
            return true;
        }

        // 3. 如果不是商户核销，则要过滤掉
        if (coupon.getVerification() != VerificationType.ShopVerification.getCode()) {
            return false;
        }

        // 4. 如果是商户核销，但是没有具体的适用商户，则要过滤掉
        if (vr == null || vr.getJoinShopList() == null || vr.getJoinShopList().isEmpty()) {
            return false;
        }

        // 5. 如果所有适用商户名都不匹配，则要过滤掉
        boolean existsShop = vr.getJoinShopList().stream()
                .anyMatch(x -> x.getName() != null && !x.getName().trim().isEmpty() && x.getName().toUpperCase().contains(keywordUpper));

        return existsShop;
    }

    /**
     * "当前有效券"的数据做特殊分页处理
     *
     * @param couponAffiliateList 券附属信息集合
     * @param vrList              核销商户集合
     * @param couponList          券信息集合
     * @param request             接口请求入参
     */
    private List<CardVoucherInfo> getMyCouponListUsable(List<CouponAffiliate> couponAffiliateList, List<VerificationRule> vrList,
                                                        List<CardVoucherInfo> couponList, GetMyCouponListParam request) {
        // 当查询 当前有效券时，不能在数据库中直接分页，必须要全部查询出来重新过滤，之后再分页
        if (!myCouponIsUsable(request)) {
            return couponList;
        }

        List<Long> usableCouponIDList = getMyCouponDataFilter(couponAffiliateList, vrList, couponList, request.getChangeChannel(), request.getVerification(), request.getJoinShopIDList());
        return couponList.stream()
                .filter(x -> usableCouponIDList.contains(x.getId()))
                .limit(request.getPageSize())
                .collect(Collectors.toList());
    }

    /**
     * 筛选符合要求的券ID集合【剩余的可用性校验】
     *
     * @param couponAffiliateList 券附属规则信息集合
     * @param vrList              券核销商户规则集合
     * @param couponList          券集合
     * @param changeChannel       业务来源
     * @param verification        核销类型
     * @param joinShopIDList      参与核销商户ID集合
     * @return 符合要求的券ID集合
     */
    private List<Long> getMyCouponDataFilter(List<CouponAffiliate> couponAffiliateList, List<VerificationRule> vrList, List<CardVoucherInfo> couponList,
                                             Integer changeChannel, Integer verification, List<Long> joinShopIDList) {
        // 当天所属星期转换为数字
        int nowWeek = DateTimeBusiness.getDayOfWeek();

        return couponList.stream()
                .filter(coupon -> {
                    CouponAffiliate couponAffiliate = couponAffiliateList.stream()
                            .filter(x -> x.getCouponID() == coupon.getId())
                            .findFirst()
                            .orElse(null);
                    VerificationRule vr = vrList.stream()
                            .filter(x -> x.getId() == coupon.getVerifiRuleVersionID())
                            .findFirst()
                            .orElse(null);

                    if (couponAffiliate == null) {
                        return false;
                    }

                    // 可用时段 校验
                    if (couponAffiliate.getPartTimeList() != null && !couponAffiliate.getPartTimeList().contains(nowWeek)) {
                        return false;
                    }

                    if (couponAffiliate.getDPTList() != null && !couponAffiliate.getDPTList().isEmpty()) {
                        StringBuilder errorMsg = new StringBuilder();
                        if (CouponBusiness.verifyPartTime(couponAffiliate.getDPTList(),errorMsg)) {
                            return false;
                        }
                    }

                    // 券适用业务 校验
                    if (changeChannel != null && !couponAffiliate.getIsAllApplyBusiness() && !couponAffiliate.getApplyChannelList().contains(changeChannel)) {
                        return false;
                    }

                    // 核销方和核销商户验证
                    if (verification != null) {
                        if (couponAffiliate.getVerification() != verification) {
                            return false;
                        }

                        // 核销商户验证
                        if (verification == VerificationType.ShopVerification.getCode() && joinShopIDList != null && !joinShopIDList.isEmpty()) {
                            List<Long> ruleJoinShopIDList = vr != null ? vr.getJoinShopList().stream().map(JoinShop::getID).collect(Collectors.toList()) : null;
                            // 看券的核销商户集合中，是否完全包含了传入的核销商户集合
                            if (ruleJoinShopIDList == null || !joinShopIDList.stream().allMatch(ruleJoinShopIDList::contains)) {
                                return false;
                            }
                        }
                    }

                    return true;
                })
                .map(CardVoucherInfo::getId)
                .collect(Collectors.toList());
    }


    /**
     * 我的券列表数量查询（支持多种组合条件，查询某个用户的券数量）
     *
     * @param request 请求参数
     * @return API响应
     */
    public APIResponse<Long> getMyCouponCount(GetMyCouponListBaseParam request) {
        APIResponse<Long> response = new APIResponse<>();

        // 基础参数校验及处理
        APIResponse checkResponse = getMyCoupon_CheckRequest(request);
        if (checkResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setResponse(checkResponse);
            return response;
        }

        return getMyCouponCountFilter(request);
    }

    /**
     * 获取用户券数量过滤
     *
     * @param request 请求参数
     * @return API响应
     */
    public APIResponse<Long> getMyCouponCountFilter(GetMyCouponListBaseParam request) {
        APIResponse<Long> response = new APIResponse<>();

        if (request.getSearchType() == 4) {
            long count = couponEsRepo.getCountByMyVeryEarlyCoupon(request);
            response.setData(count);
        } else {
            if (!myCouponIsLarge(request)) {
                long count = couponRepo.getCountByMyCoupon(request);
                response.setData(count);
            } else {
                return getMyCouponCount_Usable(request);
            }
        }
        return response;
    }

    /**
     * "当前有效期"的数据做特殊数量计算处理
     *
     * @param request 请求参数
     * @return API响应
     */
    private APIResponse<Long> getMyCouponCount_Usable(GetMyCouponListBaseParam request) {
        APIResponse<Long> response = new APIResponse<>();

        // 基础数据获取及基本校验
        GetMyCouponListParam pageRequest = CouponMapping.INSTANCE.mapGetMyCouponListBaseParamToGetMyCouponListParam(request);
        // 获取券集合
        List<CardVoucherInfo> couponList = couponRepo.getListByMyCoupon(pageRequest, getMyCouponLimit(pageRequest, pageRequest.getPageSize()));
        if (couponList == null || couponList.isEmpty()) {
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }
        // 获取其对应的附属券模板数据
        List<Long> couponIDs = couponList.stream().map(CardVoucherInfo::getId).collect(Collectors.toList());
        List<CouponAffiliate> couponAffiliateList = couponAffiliateRepo.getListByCouponIDs(couponIDs);
        if (couponAffiliateList == null || couponAffiliateList.isEmpty()) {
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }
        // 核销商户集合
        List<VerificationRule> vrList = verificationRuleRepo.getListByVersionIDs(couponList.stream().map(CardVoucherInfo::getVerifiRuleVersionID).collect(Collectors.toList()));

        // 券正常过滤
        couponList = normalFilter(vrList, couponList, request);

        // 当前可用券过滤
        if (myCouponIsUsable(request)) {
            List<Long> usableCouponIDList = getMyCouponDataFilter(couponAffiliateList, vrList, couponList, request.getChangeChannel(), request.getVerification(), request.getJoinShopIDList());
            couponList = couponList.stream().filter(x -> usableCouponIDList.contains(x.getId())).collect(Collectors.toList());
        }

        response.setData((long) couponList.size());
        return response;
    }

    /**
     * 拼接返回的券信息Model
     *
     * @param cvi             券实体
     * @param couponAffiliate 券附属信息实体
     * @param vr              核销规则实体
     * @param joinShopIDList  核销商户ID集合
     * @return 券信息Model
     */
    private GetMyCouponListModel getMyCouponModel(CardVoucherInfo cvi, CouponAffiliate couponAffiliate, VerificationRule vr, List<Long> joinShopIDList) {
        GetMyCouponListModel myCouponModel = CouponMapping.INSTANCE.mapCouponAffiliateToGetMyCouponListModel(couponAffiliate);
        myCouponModel.setCouponID(cvi.getId());
        myCouponModel.setName(cvi.getName());
        myCouponModel.setEnableTime(cvi.getEnableTime());
        myCouponModel.setOverdueTime(cvi.getOverdueTime());
        myCouponModel.setValidityPeriodDesc(CouponBusiness.getUseSpanDescListOld(cvi.getEnableTime(), cvi.getOverdueTime()));
        myCouponModel.setValidityPeriodDescNew(CouponBusiness.getUseSpanDesc_List(cvi.getEnableTime(), cvi.getOverdueTime(), CommonEnum.getEnum( cvi.getState(), State.class), cvi.getUseState(), couponAffiliate.getPartTimeList(), couponAffiliate.getDPTList()));
        myCouponModel.setVCode(CouponBusiness.getVCodeByShowType(cvi.getVCode(), couponAffiliate.getShowType()));
        myCouponModel.setCodeUrl(CouponBusiness.getCodeUrl(myCouponModel.getVCode(), URLEncoder.encode(myCouponModel.getVCode(), StandardCharsets.UTF_8), couponAffiliate.getShowType()));
        myCouponModel.setUseState(cvi.getUseState());
        myCouponModel.setState(cvi.getState());
        myCouponModel.setPICMID(cvi.getPutInCouponManageID());
        myCouponModel.setThirdPartyID(cvi.getThirdPartyID());
        myCouponModel.setThirdPartyItemID(cvi.getThirdPartyItemID());
        myCouponModel.setBussinessID(cvi.getBussinessID());
        myCouponModel.setLogoList(CouponBusiness.getLogos(couponAffiliate.getVerification(), couponAffiliate.getMallLogo(), vr != null ? vr.getJoinShopList() : null,3));
        myCouponModel.setIsPartTimeUse(CouponBusiness.isPartTimeUse(couponAffiliate.getPartTimeList(), couponAffiliate.getDPTList()));
        myCouponModel.setPlatformType(cvi.getPlatformType());
        myCouponModel.setIsCompensation(cvi.getIsCompensation());

        // 券补差金额计算
        long useShopID = 0;
        if (joinShopIDList != null && !joinShopIDList.isEmpty()) {
            // 注：多个核销商户时没法计算，此处为了兼容，仅取第一个商户
            useShopID = joinShopIDList.get(0);
        }
        myCouponModel.setSubsidy(CouponBusiness.getSubsidy(couponAffiliate.getSubsidy(), couponAffiliate.getReduceMoney(), cvi.getIsCompensation(), cvi.getIsCompenScale(), useShopID, vr));

        if(vr!=null&& vr.getJoinMallList()!=null){
            myCouponModel.setJoinMallList(CouponMapping.INSTANCE.mapJoinMallModels(vr.getJoinMallList()));
        }
        if(vr!=null && vr.getJoinShopList()!=null){
            myCouponModel.setJoinShopList(CouponMapping.INSTANCE.mapJoinShopModels(vr.getJoinShopList()));
        }

        myCouponModel.setIsThirdVCode(couponAffiliate.getIsThirdVCode());

        return myCouponModel;
    }


    /**
     * 我的券 接口基础入参校验、去重
     *
     * @param request 请求参数
     * @return APIResponse
     */
    private APIResponse getMyCoupon_CheckRequest(GetMyCouponListBaseParam request) {
        APIResponse response = new APIResponse();

        // 基本的必填参数验证
        if (request == null || request.getMallID() <= 0 || request.getUserID() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 集合去重
        if (request.getCouponTypeList() != null && !request.getCouponTypeList().isEmpty()) {
            request.setCouponTypeList(request.getCouponTypeList().stream().distinct().collect(Collectors.toList()));
        }
        if (request.getPICMIDList() != null && !request.getPICMIDList().isEmpty()) {
            request.setPICMIDList(request.getPICMIDList().stream().distinct().collect(Collectors.toList()));
        }
        if (request.getThirdPartyIDList() != null && !request.getThirdPartyIDList().isEmpty()) {
            request.setThirdPartyIDList(request.getThirdPartyIDList().stream().distinct().collect(Collectors.toList()));
        }
        if (request.getThirdPartyItemIDList() != null && !request.getThirdPartyItemIDList().isEmpty()) {
            request.setThirdPartyItemIDList(request.getThirdPartyItemIDList().stream().distinct().collect(Collectors.toList()));
        }
        if (request.getBusinessIDList() != null && !request.getBusinessIDList().isEmpty()) {
            request.setBusinessIDList(request.getBusinessIDList().stream().distinct().collect(Collectors.toList()));
        }
        if (request.getVCodeList() != null && !request.getVCodeList().isEmpty()) {
            request.setVCodeList(request.getVCodeList().stream().distinct().collect(Collectors.toList()));
        }

        if (request.getKeyword() != null && !request.getKeyword().isEmpty()) {
            request.setKeyword(request.getKeyword().trim());
        }

        return response;
    }
}
