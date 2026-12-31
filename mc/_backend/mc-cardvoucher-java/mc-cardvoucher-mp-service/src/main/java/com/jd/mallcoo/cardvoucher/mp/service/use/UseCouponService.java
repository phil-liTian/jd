package com.jd.mallcoo.cardvoucher.mp.service.use;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.use.VerificationModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.use.VerifiCouponModel;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.UseCoupon_Input;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.UseCouponModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.UseCouponParam;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * 用券service
 * 对应 C#: Mc.CardVoucher.MP.Service.Use.UseCouponService
 */
@Service
public class UseCouponService {

    private static final DateTimeFormatter DATE_TIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Autowired
    private CMSService cmsService;

    @Autowired
    private CardVoucherRuleService cvrService;

    @Autowired
    private CardVoucherInfoRepository couponRepository;

    @Autowired
    private CouponClient couponClient;

    /**
     * 商场核销
     *
     * @param operatorMallID 操作商场ID
     * @param vcodeList      券码列表
     * @param operatorID     操作人ID
     * @param operatorName   操作人名称
     * @return 响应
     */
    public MPResponse<VerificationModel> mallVerification(long operatorMallID, List<String> vcodeList,
                                                           long operatorID, String operatorName) {
        return verification(operatorMallID, 0, vcodeList, operatorID, operatorName);
    }

    /**
     * 商户核销
     *
     * @param mallID         商场ID
     * @param operatorShopID 操作商户ID
     * @param vcodeList      券码列表
     * @param operatorID     操作人ID
     * @param operatorName   操作人名称
     * @return 响应
     */
    public MPResponse<VerificationModel> shopVerification(long mallID, long operatorShopID, List<String> vcodeList,
                                                          long operatorID, String operatorName) {
        return verification(mallID, operatorShopID, vcodeList, operatorID, operatorName);
    }

    /**
     * 核销指定券【支持商场或商户来核销】
     *
     * @param mallID       操作商场ID
     * @param operatShopID 操作商户ID
     * @param vcodeList    要核销的券码集合
     * @param operatorID   核销人ID
     * @param operatorName 核销人姓名
     * @return 响应
     */
    private MPResponse<VerificationModel> verification(long mallID, long operatShopID, List<String> vcodeList,
                                                       long operatorID, String operatorName) {
        MPResponse<VerificationModel> response = new MPResponse<>();

        // 获取核销券接口入参对象
        UseCouponParam param = getUseRequest(mallID, operatShopID, vcodeList, operatorID, operatorName);

        CouponResult<UseCouponModel> useCouponResult = couponClient.use(param);
        // V2版本核销
        response.setCode(useCouponResult.getCode());
        response.setMessage(useCouponResult.getMessage());
        if (useCouponResult.getCode() != Code.Success.getCode()
                || useCouponResult.getData() == null
                || useCouponResult.getData().getUseInfoList() == null
                || useCouponResult.getData().getUseInfoList().isEmpty()) {
            return response;
        }

        // 结果集处理
        response.setData(handUseModel(vcodeList, useCouponResult.getData()));
        return response;
    }

    /**
     * 核销成功的结果集处理
     *
     * @param vcodeList    券码列表
     * @param useRawModel  使用券模型
     * @return 核销模型
     */
    private VerificationModel handUseModel(List<String> vcodeList, UseCouponModel useRawModel) {
        List<CardVoucherInfo> couponList = couponRepository.getListByVCodeListForMpUse(vcodeList);
        var ruleEntity = cvrService.getByID(useRawModel.getUseInfoList().get(0).getCvrID());

        VerificationModel model = new VerificationModel();
        model.setName(ruleEntity.getName());
        model.setRuleNo(ruleEntity.getRuleNo());
        model.setTypeDesc(CommonEnum.getEnum(ruleEntity.getType(), CardVoucherType.class).getDesc());
        model.setDesc(CouponBusiness.generateCouponDesc(ruleEntity));
        model.setCouponList(new ArrayList<>(couponList.size()));

        for (CardVoucherInfo coupon : couponList) {
            VerifiCouponModel couponModel = new VerifiCouponModel();
            couponModel.setVCode(coupon.getVCode());
            couponModel.setOperatorBodyName(coupon.getVerification() == VerificationType.MallVerification.getCode()
                    ? coupon.getOperatorMallName()
                    : (coupon.getVerification() == VerificationType.ShopVerification.getCode()
                    ? coupon.getOperatorShopName() : ""));
            couponModel.setOperatorName(coupon.getOperatorName());
            couponModel.setOperatorTimeDesc(coupon.getOperatorTime() != null && coupon.getOperatorTime().isAfter(TimeUtil.getLocalDateTimeMin())
                    ? coupon.getOperatorTime().format(DATE_TIME_FORMATTER) : "");
            couponModel.setReceiveTimeDesc(coupon.getReceiveTime() != null && coupon.getReceiveTime().isAfter(TimeUtil.getLocalDateTimeMin())
                    ? coupon.getReceiveTime().format(DATE_TIME_FORMATTER) : "");
            couponModel.setMobile(coupon.getMobile());
            couponModel.setUseStateDesc(CommonEnum.getEnum(coupon.getUseState(), UseCouponState.class).getDesc());
            model.getCouponList().add(couponModel);
        }

        return model;
    }

    /**
     * 获取核销券接口入参对象
     *
     * @param operatMallID 核销商场ID
     * @param operatShopID 核销商户ID，没有传0
     * @param vcodeList    要核销的券码集合
     * @param operatorID   核销人ID
     * @param operatorName 核销人姓名
     * @return 使用券参数
     */
    private UseCouponParam getUseRequest(long operatMallID, long operatShopID, List<String> vcodeList,
                                         long operatorID, String operatorName) {
        String shopName = "";
        String mallName = "";
        if (operatMallID > 0) {
            mallName = cmsService.getByMallName(operatMallID);
        }

        if (operatShopID > 0) {
            shopName = cmsService.getShopName(operatShopID);
        }

        // 拼接v2版本券核销参数
        UseCouponParam param = new UseCouponParam();
        param.setChangeChannel(CouponChangeChannelV2.MP.getCode());
        param.setChangePlatform(CouponChangePlatformV2.Web.getCode());
        param.setIsAllSuccess(true);
        param.setMallID(operatMallID);
        param.setMallName(mallName);
        param.setOperatorID(operatorID);
        param.setOperatorName(operatorName);
        param.setUseShopID(operatShopID);
        param.setUseShopName(shopName);
        param.setUseInfoList(new ArrayList<>(vcodeList.size()));

        for (String vcode : vcodeList) {
            UseCoupon_Input input = new UseCoupon_Input();
            input.setVCode(vcode);
            param.getUseInfoList().add(input);
        }

        return param;
    }
}
