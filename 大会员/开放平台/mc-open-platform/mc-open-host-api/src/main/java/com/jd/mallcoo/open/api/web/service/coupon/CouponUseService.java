package com.jd.mallcoo.open.api.web.service.coupon;

import com.jd.mallcoo.open.api.web.client.coupon.CouponApiClient;
import com.jd.mallcoo.open.api.web.client.coupon.CouponClient;
import com.jd.mallcoo.open.api.web.client.coupon.request.UseCouponRequest;
import com.jd.mallcoo.open.api.web.client.coupon.request.CouponByIDOrVCodeParam;
import com.jd.mallcoo.open.api.web.client.coupon.request.BatchUseCouponParam;
import com.jd.mallcoo.open.api.web.client.coupon.request.BatchUseCouponItem;
import com.jd.mallcoo.open.api.web.client.coupon.response.CouponDetailModel;
import com.jd.mallcoo.open.api.web.client.coupon.response.BatchUseCouponResult;
import com.jd.mallcoo.open.api.web.client.coupon.response.BatchUseCouponResultItem;
import com.jd.mallcoo.open.api.web.client.coupon.response.UseCouponResult;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.model.CheckByVCodeModel;
import com.jd.mallcoo.open.api.web.model.coupon.model.UseByVCodeModel;
import com.jd.mallcoo.open.api.web.model.coupon.param.CheckByVCodeParam;
import com.jd.mallcoo.open.api.web.model.coupon.param.UseByVCodeParam;
import com.jd.mallcoo.open.api.web.model.coupon.v2.entity.BatchUseByVCodesIn;
import com.jd.mallcoo.open.api.web.model.coupon.v2.entity.BatchUseByVCodesOut;
import com.jd.mallcoo.open.api.web.model.coupon.v2.model.BatchUseByVCodesModel;
import com.jd.mallcoo.open.api.web.model.coupon.v2.param.BatchUseByVCodesParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import com.jd.mallcoo.open.api.web.util.CouponTools;
import com.jd.mallcoo.open.api.web.util.SensitiveInfoTools;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 卡券核销服务
 */
@Slf4j
@Service
public class CouponUseService {

    @Autowired
    private CouponApiClient couponApiClient;

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private ShopService shopService;

    /**
     * 券核销接口【单券核销接口】
     *
     * @param param                券核销参数
     * @param basicInfo            开发者基础信息
     * @param canUseParkingTicket  是否可以使用"停车券"类型的卡券（true：可以使用）
     * @return 券核销结果
     */
    public APIResponse<UseByVCodeModel> useByVCode(UseByVCodeParam param, BasicInfo basicInfo, boolean canUseParkingTicket) {
        APIResponse<UseByVCodeModel> result = new APIResponse<>();

        // 基础参数校验
        if (StringUtils.isBlank(param.getVCode())) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            result.setData(null);
            return result;
        }

        if (param.getMcShopID() == null) {
            param.setMcShopID(0L);
        }

        // 核销方验证及根据DevShopID获取McShopID
        APIResponse<Long> checkVerifiResponse = checkVerification(basicInfo, param.getVerification(),
                param.getMcShopID(), param.getDevShopID(), param.getCrmShopID());
        if (checkVerifiResponse.getCode() != ClientCode.SUCCESS.getCode()) {
            result.setCode(checkVerifiResponse.getCode());
            result.setMessage(checkVerifiResponse.getMessage());
            return result;
        }
        param.setMcShopID(checkVerifiResponse.getData());

        // 调用卡券核销接口
        UseCouponRequest couponParam = new UseCouponRequest();
        couponParam.setMallID(basicInfo.getMallID());
        couponParam.setVCode(param.getVCode());
        couponParam.setMcShopID(param.getMcShopID());
        couponParam.setVerification(param.getVerification());

        UseCouponResult couponResult;
        if (canUseParkingTicket) {
            // TODO: 需要在CouponApiClient中添加支持停车券的核销方法
            couponResult = couponClient.useCoupon(couponParam);
        } else {
            couponResult = couponClient.useCoupon(couponParam);
        }

        if (couponResult == null) {
            result.setCode(ClientCode.FAIL.getCode());
            result.setMessage("核销失败");
        } else {
            result.setCode(ClientCode.SUCCESS.getCode());
            result.setMessage("核销成功");
        }

        // 构建返回结果
        if (result.getCode() == ClientCode.SUCCESS.getCode()) {
            UseByVCodeModel model = new UseByVCodeModel();
            model.setVerification(param.getVerification());
            model.setMcShopID(param.getMcShopID());
            model.setCrmShopID(param.getCrmShopID());
            model.setDevShopID(getDevShopID(basicInfo, param.getMcShopID(), param.getDevShopID()));
            model.setPosid(param.getPosid());
            model.setTradeSerialNo(param.getTradeSerialNo());
            model.setOrderNo(param.getOrderNo());
            model.setThirdOperator(param.getThirdOperator());
            model.setOperatorTime(new java.util.Date());
            result.setData(model);
        }

        return result;
    }

    /**
     * 券核销检查接口
     *
     * @param param                券核销检查参数
     * @param basicInfo            开发者基础信息
     * @param canUseParkingTicket  是否可以使用"停车券"类型的卡券（true：可以使用）
     * @return 券核销检查结果
     */
    public APIResponse<CheckByVCodeModel> checkByVCode(CheckByVCodeParam param, BasicInfo basicInfo, boolean canUseParkingTicket) {
        APIResponse<CheckByVCodeModel> result = new APIResponse<>();

        // 初始化
        if (StringUtils.isBlank(param.getVCode())) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            result.setData(null);
            return result;
        }

        if (param.getMcShopID() == null) {
            param.setMcShopID(0L);
        }

        // 获取商户ID
        Long shopID = 0L;

        if (param.getMcShopID() > 0) {
            shopID = param.getMcShopID();
        } else if (StringUtils.isNotBlank(param.getCrmShopID())) {
            // 通过CrmShopID获取ShopID
            shopID = shopService.getShopID(basicInfo.getMallID(), null, param.getCrmShopID(), null, basicInfo.getDevID());
            if (shopID <= 0) {
                result.setCode(ClientCode.CRM_SHOP_ID_ERROR.getCode());
                result.setMessage(ClientCode.CRM_SHOP_ID_ERROR.getDescription());
                result.setData(null);
                return result;
            }
        } else if (StringUtils.isNotBlank(param.getDevShopID())) {
            // 通过DevShopID获取ShopID
            shopID = shopService.getShopID(basicInfo.getMallID(), null, null, param.getDevShopID(), basicInfo.getDevID());
            if (shopID <= 0) {
                result.setCode(ClientCode.DEV_SHOP_ID_ERROR.getCode());
                result.setMessage(ClientCode.DEV_SHOP_ID_ERROR.getDescription());
                result.setData(null);
                return result;
            }
        }

        // 调用卡券查询接口
        CouponByIDOrVCodeParam couponRequest = new CouponByIDOrVCodeParam();
        couponRequest.setMallID(basicInfo.getMallID());
        couponRequest.setVCode(param.getVCode());

        CouponDetailModel couponResult;
        if (canUseParkingTicket) {
            // TODO: 需要在CouponApiClient中添加支持停车券的查询方法
            couponResult = couponClient.couponByIDOrVCode(couponRequest);
        } else {
            couponResult = couponClient.couponByIDOrVCode(couponRequest);
        }

        // 转换返回结果
        if (couponResult != null) {
            CheckByVCodeModel model = new CheckByVCodeModel();
            CouponDetailModel detail = couponResult;

            model.setCouponID(detail.getCouponID());
            model.setCouponName(detail.getName());
            model.setCouponRuleNo(detail.getCouponRuleNo());
            model.setCouponSubtitle(detail.getSubtitle());
            model.setCouponType(detail.getType());
            model.setCouponDesc(detail.getDesc());
            model.setEnableTime(detail.getEnableTime());
            model.setOverdueTime(detail.getOverdueTime());
            model.setSingleCosts(detail.getSingleCosts());
            model.setSubsidy(detail.getSubsidy());
            model.setReduceMoney(detail.getReduceMoney());
            model.setDeductible(detail.getDeductible());
            model.setDiscountAmount(detail.getDiscountAmount());
            model.setInsteadMoney(detail.getInsteadMoney());
            model.setInsteadTime(detail.getInsteadTime() != null ? detail.getInsteadTime().getTime() : null);
            model.setExchangeInfo(detail.getExchangeInfo());
            model.setPromotionInfo(detail.getYouHuiInfo());
            model.setUseState(detail.getUseState());
            model.setUseTime(detail.getOperatorTime());
            model.setUseTiem(detail.getOperatorTime()); // 兼容老的玩法

            // TODO: 需要从用户信息中获取手机号
            // model.setMobile(SensitiveInfoTools.filterData(basicInfo.getIsCheckSensitiveInfo(),
            //     basicInfo.getDisableOutputMobile(), mobile));

            result.setData(model);
        }

        return result;
    }

    /**
     * 根据猫酷商户ID，获取其对应的开放商户编号
     *
     * @param basicInfo  开发者基础信息
     * @param mcShopID   猫酷商户ID
     * @param devShopID  开发者商户编号
     * @return 开发者商户编号
     */
    private String getDevShopID(BasicInfo basicInfo, Long mcShopID, String devShopID) {
        // TODO: 需要实现通过McShopID查询DevShopID的逻辑
        // 如果mcShopID > 0且devShopID为空，则需要查询第三方商户编号表获取devShopID
        if (mcShopID > 0 && StringUtils.isEmpty(devShopID)) {
            // 调用第三方商户编号查询服务
            // ThirdPartyShopCode tpsc = thirdPartyShopCodeService.get(basicInfo.getMallID(), basicInfo.getDevID(), mcShopID);
            // if (tpsc != null) {
            //     devShopID = tpsc.getThirdPartyCode();
            // }
        }

        return devShopID;
    }

    /**
     * 核销方检查
     *
     * @param basicInfo    开发者基础信息
     * @param verification 核销方
     * @param mcShopID     猫酷商场ID
     * @param devShopID    配置的开发商场ID
     * @param crmShopID    商户自定义编号
     * @return 检查结果，包含最终的McShopID
     */
    private APIResponse<Long> checkVerification(BasicInfo basicInfo, Integer verification,
                                                  Long mcShopID, String devShopID, String crmShopID) {
        APIResponse<Long> response = new APIResponse<>();
        response.setCode(ClientCode.SUCCESS.getCode());

        // 核销方校验
        switch (verification) {
            case 2:
                // 商场核销
                break;
            case 3:
                // 商家核销，必须提供商户ID
                if (mcShopID < 1 && StringUtils.isBlank(devShopID) && StringUtils.isBlank(crmShopID)) {
                    response.setCode(ClientCode.PARAMS_ERROR.getCode());
                    response.setMessage(ClientCode.PARAMS_ERROR.getDescription());
                    return response;
                }
                break;
            default:
                response.setCode(ClientCode.PARAMS_ERROR.getCode());
                response.setMessage(ClientCode.PARAMS_ERROR.getDescription());
                return response;
        }

        // 如果使用devShopID，则获取其对应的McShopID
        response.setData(mcShopID);
        if (mcShopID < 1 && StringUtils.isNotEmpty(devShopID)) {
            // TODO: 需要实现通过DevShopID查询McShopID的逻辑
            // ThirdPartyShopCode tpsc = thirdPartyShopCodeService.get(basicInfo.getMallID(), basicInfo.getDevID(), devShopID);
            // if (tpsc == null) {
            //     response.setCode(ClientCode.SHOP_CODE_ERROR.getCode());
            //     response.setMessage(ClientCode.SHOP_CODE_ERROR.getDescription());
            //     return response;
            // }
            // response.setData(tpsc.getShopID());

            // 临时实现：调用ShopService获取ShopID
            Long shopID = shopService.getShopID(basicInfo.getMallID(), null, crmShopID, devShopID, basicInfo.getDevID());
            if (shopID <= 0) {
                response.setCode(ClientCode.SHOP_CODE_ERROR.getCode());
                response.setMessage(ClientCode.SHOP_CODE_ERROR.getDescription());
                return response;
            }
            response.setData(shopID);
        }

        return response;
    }

    /**
     * 券批量核销接口（不支持停车券）
     *
     * @param param     批量核销参数
     * @param basicInfo 开发者基础信息
     * @return 批量核销结果
     */
    public APIResponse<BatchUseByVCodesModel> batchUseByVCodes(BatchUseByVCodesParam param, BasicInfo basicInfo) {
        APIResponse<BatchUseByVCodesModel> response = new APIResponse<>();

        // 基础参数校验
        if (param == null || param.getUseInfoList() == null || param.getUseInfoList().isEmpty()) {
            response.setCode(ClientCode.PARAMS_ERROR.getCode());
            response.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return response;
        }

        if (param.getMcShopID() == null) {
            param.setMcShopID(0L);
        }

        // 核销方验证及根据DevShopID获取McShopID
        APIResponse<Long> checkVerifiResponse = checkVerification(basicInfo, param.getVerification(),
                param.getMcShopID(), param.getDevShopID(), param.getCrmShopID());
        if (checkVerifiResponse.getCode() != ClientCode.SUCCESS.getCode()) {
            response.setCode(checkVerifiResponse.getCode());
            response.setMessage(checkVerifiResponse.getMessage());
            return response;
        }
        param.setMcShopID(checkVerifiResponse.getData());

        // 调用卡券批量核销开放平台券接口
        try {
            BatchUseCouponParam batchUseRequest = new BatchUseCouponParam();
            batchUseRequest.setMallID(basicInfo.getMallID());
            batchUseRequest.setShopID(param.getMcShopID());
            batchUseRequest.setOperatorID(String.valueOf(basicInfo.getDevID()));
            batchUseRequest.setOperatorName(basicInfo.getDevName());
            batchUseRequest.setIsAllSuccess(param.getIsAllSuccess());
            batchUseRequest.setPosID(param.getPosID());
            batchUseRequest.setTradeSerialNo(param.getTradeSerialNo());
            batchUseRequest.setOrderNo(param.getOrderNo());
            batchUseRequest.setThirdOperator(param.getThirdOperator());
            batchUseRequest.setOrderAmount(param.getOrderAmount());

            java.util.List<BatchUseCouponItem> useInfoList = new java.util.ArrayList<>();
            for (BatchUseByVCodesIn item : param.getUseInfoList()) {
                BatchUseCouponItem couponItem = new BatchUseCouponItem();
                couponItem.setVCode(item.getVCode());
                useInfoList.add(couponItem);
            }
            batchUseRequest.setUseInfoList(useInfoList);

            BatchUseCouponResult batchUseResponse = couponClient.batchUseCoupon(batchUseRequest);

            // 结果集拼接
            if (batchUseResponse != null) {
                BatchUseByVCodesModel model = new BatchUseByVCodesModel();
                model.setMcShopID(batchUseResponse.getMcShopID());
                model.setCrmShopID(batchUseResponse.getCrmShopID());
                model.setDevShopID(getDevShopID(basicInfo, batchUseResponse.getMcShopID(), param.getDevShopID()));
                model.setPosID(batchUseResponse.getPosID());
                model.setTradeSerialNo(batchUseResponse.getTradeSerialNo());
                model.setOrderNo(batchUseResponse.getOrderNo());
                model.setThirdOperator(batchUseResponse.getThirdOperator());

                if (batchUseResponse.getUseInfoList() != null) {
                    java.util.List<BatchUseByVCodesOut> outList = new java.util.ArrayList<>();
                    for (BatchUseCouponResultItem resultItem : batchUseResponse.getUseInfoList()) {
                        BatchUseByVCodesOut out = new BatchUseByVCodesOut();
                        out.setCouponRuleNo(resultItem.getCouponRuleNo());
                        out.setVCode(resultItem.getVCode());
                        out.setOperatorTime(resultItem.getOperatorTime());
                        out.setCode(resultItem.getCode());
                        out.setCodeMsg(resultItem.getCodeMsg());
                        outList.add(out);
                    }
                    model.setUseInfoList(outList);
                }

                response.setData(model);
                response.setCode(ClientCode.SUCCESS.getCode());
            } else {
                response.setCode(ClientCode.FAIL.getCode());
                response.setMessage("批量核销失败");
            }

        } catch (Exception e) {
            log.error("调用批量核销接口失败: error={}", e.getMessage(), e);
            response.setCode(ClientCode.ERROR.getCode());
            response.setMessage("调用批量核销接口失败: " + e.getMessage());
            response.setData(null);
        }

        return response;
    }
}
