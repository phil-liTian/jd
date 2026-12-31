package com.jd.mallcoo.service.core.service.coupon;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.common.business.component.DistanceUtil;
import com.jd.mallcoo.common.component.CouponApiUrl;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.common.utils.TupleThree;
import com.jd.mallcoo.common.apidto.mall.response.LocModel;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.pojo.rule.VerificationRule;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.CheckUseDist_Out;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.CouponInfo_CheckVCode;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.Location;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CheckUseDistModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CheckVCodeModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CheckUseDistParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CheckVCodeParam;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponAffiliateRepository;
import com.jd.mallcoo.service.core.repository.rule.VerificationRuleRepository;
import com.jd.mallcoo.service.core.service.othersys.MallService;

import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 券状态检查 service
 */
@Service
public class CouponCheckService {

    // 服务注入

    /**
     * 券仓储
     */
    @Autowired
    private CardVoucherInfoRepository couponRepo;

    /**
     * 券核销方仓储
     */
    @Autowired
    private VerificationRuleRepository vrRepo;

    /**
     * 券附属信息仓储
     */
    @Autowired
    private CouponAffiliateRepository couponAffiliateRepo;

    /**
     * 商场/商户 service
     */
    @Autowired
    private MallService mallService;

    @Autowired
    private HttpCommon httpCommon;

    /**
     * 校验VCode
     */
    public APIResponse<CheckVCodeModel> checkVCode(CheckVCodeParam request) throws Exception {
        APIResponse<CheckVCodeModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || StringUtils.isBlank(request.getVCode())) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 获取券数据信息
        CardVoucherInfo coupon = couponRepo.getBasicByVCode(request.getVCode());
        if (coupon == null) {
            response.setCode(APIClientCode.MallAndCouponNotMatched.getCode());
            response.setMessage(APIClientCode.MallAndCouponNotMatched.getDesc());
            return response;
        }

        String bodyString = httpCommon.modulInvoke(coupon.getPlatformType(), CouponApiUrl.CheckVCode_V1_Url, request);
        APIResponse<CheckVCodeModel> modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<CheckVCodeModel>>() {
        });

        // 券补贴金额处理
        checkVCodeCompen(modulResponse.getData(), request.getShopID());

        return modulResponse;
    }

    /**
     * 券补贴金额处理
     */
    private void checkVCodeCompen(CheckVCodeModel checkVCode, long useShopID) {
        if (checkVCode == null || checkVCode.getCouponInfos() == null || checkVCode.getCouponInfos().isEmpty()) {
            return;
        }

        // 获取对应的核销方信息集合
        List<Long> couponIDList = checkVCode.getCouponInfos().stream()
                .filter(x -> x.getIsCompensation() && x.getIsCompenScale())
                .map(x -> x.getID())
                .collect(Collectors.toList());
        if (couponIDList.isEmpty()) {
            return;
        }

        List<CardVoucherInfo> couponList = couponRepo.getVrIDsByIDs(couponIDList);
        List<Long> vrIDList = couponList.stream().map(x -> x.getVerifiRuleVersionID()).collect(Collectors.toList());
        List<VerificationRule> vrList = vrRepo.getListByVersionIDs(vrIDList);
        if (vrList.isEmpty()) {
            return;
        }

        for (CouponInfo_CheckVCode couponInfo : checkVCode.getCouponInfos()) {
            CardVoucherInfo coupon = couponList.stream().filter(x -> x.getId() == couponInfo.getID()).findFirst().orElse(null);
            if (coupon == null) {
                continue;
            }
            VerificationRule vr = vrList.stream().filter(x -> x.getId() == coupon.getVerifiRuleVersionID()).findFirst().orElse(null);
            if (vr == null) {
                continue;
            }

            couponInfo.setSubsidy(CouponBusiness.getSubsidy(couponInfo.getSubsidy(), couponInfo.getReduceMoney(),
                    couponInfo.getIsCompensation(), couponInfo.getIsCompenScale(), useShopID, vr));
        }
    }

    /**
     * 用户指定券与商场距离校验
     */
    public APIResponse<CheckUseDistModel> checkUseDist(CheckUseDistParam request) {
        APIResponse<CheckUseDistModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getLoc() == null ||
                ((request.getVCodeList() == null || request.getVCodeList().isEmpty()) &&
                        (request.getCouponIDList() == null || request.getCouponIDList().isEmpty()))) {
            return response.setResponse(APIClientCode.ParamError);
        }

        // 获取指定券的距离配置信息
        APIResponse apiResponse = new APIResponse();
        List<CardVoucherInfo> couponList = new ArrayList<>();
        List<CouponAffiliate> couponAffiliateList = new ArrayList<>();

        try {
            var result = getCouponUseDist(request);
            apiResponse = result.getItem1();
            couponList = result.getItem2();
            couponAffiliateList = result.getItem3();
        } catch (Exception e) {
            return response.setResponse(APIClientCode.SystemError, e.getMessage());
        }

        if (apiResponse.getCode() != APIClientCode.Success.getCode()) {
            return response.setResponse(apiResponse);
        }

        // 距离校验
        APIResponse<CheckUseDistModel> checkDistanceResponse = checkDistance(request, couponList, couponAffiliateList);

        // 处理结果集并返回
        response.setResponse(checkDistanceResponse);
        response.setData(checkDistanceResponse.getData());
        return response;
    }

    /**
     * 距离校验
     */
    private APIResponse<CheckUseDistModel> checkDistance(CheckUseDistParam request, List<CardVoucherInfo> couponList, List<CouponAffiliate> couponAffiliateList) {
        APIResponse<CheckUseDistModel> response = new APIResponse<>();
        response.setData(new CheckUseDistModel());

        // 获取用户与商场的距离
        APIResponse<Double> distanceResponse = getDistance(request.getMallID(), request.getLoc());
        if (distanceResponse.getCode() != APIClientCode.Success.getCode()) {
            return response.setResponse(distanceResponse);
        }
        response.getData().setRealDist(distanceResponse.getData());
        response.getData().setCheckUseDistList(new ArrayList<>());

        if (request.getCouponIDList() != null && !request.getCouponIDList().isEmpty()) {
            for (Long couponID : request.getCouponIDList()) {
                CardVoucherInfo coupon = couponList.stream().filter(x -> x.getId() == couponID).findFirst().orElse(null);
                if (coupon == null) {
                    return response.setResponse(APIClientCode.DataError, "券ID " + couponID + " 未找到对应券信息");
                }
                response.getData().getCheckUseDistList().add(handleDistModel(couponAffiliateList, response.getData().getRealDist(), coupon));
            }
        } else if (request.getVCodeList() != null && !request.getVCodeList().isEmpty()) {
            for (String vcode : request.getVCodeList()) {
                CardVoucherInfo coupon = couponList.stream().filter(x -> x.getVCode().equals(vcode)).findFirst().orElse(null);
                if (coupon == null) {
                    return response.setResponse(APIClientCode.DataError, "券码 " + vcode + " 未找到对应券信息");
                }
                response.getData().getCheckUseDistList().add(handleDistModel(couponAffiliateList, response.getData().getRealDist(), coupon));
            }
        }

        return response;
    }

    private CheckUseDist_Out handleDistModel(List<CouponAffiliate> couponAffiliateList, double realDist, CardVoucherInfo coupon) {
        CouponAffiliate couponAffiliate = couponAffiliateList.stream().filter(x -> x.getCouponID() == coupon.getId()).findFirst().orElse(null);
        CheckUseDist_Out checkUse = new CheckUseDist_Out();
        checkUse.setVCode(coupon.getVCode());
        checkUse.setCouponID(coupon.getId());
        checkUse.setCheckOK(true);
        if (couponAffiliate.getIsUseDist()) {
            checkUse.setCheckOK(realDist <= couponAffiliate.getDistKM());
        }
        return checkUse;
    }

    /**
     * 获取用户与商场的距离
     */
    private APIResponse<Double> getDistance(long mallID, Location userLoc) {
        APIResponse<Double> response = new APIResponse<>();

        // 获取商场位置信息
        var getMallLocResponse = getMallLoc(mallID);
        if (getMallLocResponse.getCode() != APIClientCode.Success.getCode()) {
            return response.setResponse(getMallLocResponse);
        }
        LocModel loc = getMallLocResponse.getData();

        // 计算两个位置的距离
        double distanceM = DistanceUtil.getDistance(userLoc.getLongitude(), userLoc.getLatitude(), loc.getLongitude(), loc.getLatitude());

        // 转换为千米
        response.setData(distanceM / 1000);
        return response;
    }

    /**
     * 获取券使用距离配置
     */
    private TupleThree<APIResponse, List<CardVoucherInfo>, List<CouponAffiliate>> getCouponUseDist(CheckUseDistParam request) throws Exception {
        APIResponse response = new APIResponse();

        List<CardVoucherInfo> couponList = getCouponIdens(request);
        if (couponList.isEmpty() || (couponList.size() != request.getVCodeList().size() && couponList.size() != request.getCouponIDList().size())) {
            return new TupleThree<>(response.setResponse(APIClientCode.DataError, "未找到对应券数据 或券数据缺失"), null, null);
        }

        // 获取券对应的距离配置
        List<CouponAffiliate> couponAffiliateList = couponAffiliateRepo.getBaseListByCouponIDs(couponList.stream().map(CardVoucherInfo::getId).collect(Collectors.toList()));
        if (couponAffiliateList.isEmpty() || couponAffiliateList.size() != couponList.size()) {
            return new TupleThree<>(response.setResponse(APIClientCode.DataError, "券附属数据缺失"), null, null);
        }

        return new TupleThree<>(response, couponList, couponAffiliateList);
    }

    /**
     * 根据标识获取券的另一个标识
     */
    private List<CardVoucherInfo> getCouponIdens(CheckUseDistParam request) throws Exception {
        List<CardVoucherInfo> couponList;
        if (request.getCouponIDList() != null && !request.getCouponIDList().isEmpty()) {
            // 获取券ID获取对应的券码集合
            couponList = couponRepo.getVocdesByIDs(request.getUserID(), request.getCouponIDList());
        } else {
            // 获取券码对应的券ID集合
            couponList = couponRepo.getIDsByVocdes(request.getUserID(), request.getVCodeList());
        }

        return couponList;
    }

    /**
     * 获取商场的位置信息
     */
    private APIResponse<LocModel> getMallLoc(long mallID) {
        APIResponse<LocModel> response = new APIResponse<>();

        var mallInfoResponse = mallService.getMallInfo(mallID);
        if (mallInfoResponse.getData() == null) {
            return response.setResponse(APIClientCode.DataError, "未获取到商场数据");
        }

        if (mallInfoResponse.getData().getLocation() == null) {
            return response.setResponse(APIClientCode.DataError, "未获取到商场位置数据");
        }

        response.setData(mallInfoResponse.getData().getLocation());
        return response;
    }
}
