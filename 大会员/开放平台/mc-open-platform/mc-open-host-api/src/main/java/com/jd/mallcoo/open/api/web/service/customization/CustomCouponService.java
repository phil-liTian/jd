package com.jd.mallcoo.open.api.web.service.customization;

import com.jd.mallcoo.open.api.web.client.coupon.CouponApiClient;
import com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponByVCodeRequest;
import com.jd.mallcoo.open.api.web.client.coupon.request.UseCouponRequest;
import com.jd.mallcoo.open.api.web.client.coupon.response.GetCouponByVCodeResult;
import com.jd.mallcoo.open.api.web.client.coupon.response.UseCouponResult;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.model.customization.coupon.CheckAndUseByVCodeModel;
import com.jd.mallcoo.open.api.web.model.customization.coupon.CheckAndUseByVCodeParam;
import com.jd.mallcoo.open.api.web.model.customization.coupon.GetByVCodeParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 定制券服务
 */
@Slf4j
@Service
public class CustomCouponService {

    @Autowired
    private CouponApiClient couponApiClient;

    /**
     * 券核销接口
     *
     * @param mallID   商场ID
     * @param param    核销参数
     * @return 核销结果
     */
    public APIResponse<CheckAndUseByVCodeModel> checkAndUseByVCode(Long mallID, CheckAndUseByVCodeParam param) {
        try {
            // 1. 先检查券状态
            GetCouponByVCodeRequest checkRequest = new GetCouponByVCodeRequest();
            checkRequest.setMallID(mallID);
            checkRequest.setVCode(param.getVCode());
            checkRequest.setMcShopID(param.getMcShopID());

            ResultVO<GetCouponByVCodeResult> checkResult = couponApiClient.getCouponByVCode(checkRequest);
            if (checkResult == null || checkResult.code != 1) {
                return ResponseBuilder.create(ClientCode.FAIL, (CheckAndUseByVCodeModel) null,
                    checkResult != null ? checkResult.msg : "券码验证失败");
            }

            GetCouponByVCodeResult couponInfo = checkResult.data;
            if (couponInfo == null) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }

            // 2. 核销券
            UseCouponRequest useRequest = new UseCouponRequest();
            useRequest.setMallID(mallID);
            useRequest.setVCode(param.getVCode());
            useRequest.setMcShopID(param.getMcShopID());

            ResultVO<UseCouponResult> useResult = couponApiClient.useCouponCanNotUsePark(useRequest);
            if (useResult == null || useResult.code != 1) {
                return ResponseBuilder.create(ClientCode.FAIL, (CheckAndUseByVCodeModel) null,
                    useResult != null ? useResult.msg : "券核销失败");
            }

            // 3. 构建返回结果
            CheckAndUseByVCodeModel model = new CheckAndUseByVCodeModel();
            model.setCouponID(couponInfo.getCouponID());
            model.setCouponName(couponInfo.getCouponName());
            model.setCouponType(couponInfo.getCouponType());
            model.setUseState(2); // 已核销

            return ResponseBuilder.create(ClientCode.SUCCESS, model);

        } catch (Exception e) {
            log.error("券核销失败: mallID={}, vCode={}, error={}", mallID, param.getVCode(), e.getMessage(), e);
            return ResponseBuilder.create(ClientCode.ERROR, (CheckAndUseByVCodeModel) null, "核销失败: " + e.getMessage());
        }
    }

    /**
     * 通过券码核销停车券
     *
     * @param mallID   商场ID
     * @param param    券码参数
     * @return 核销结果
     */
    public APIResponse<Void> parkingTicketUseByVCode(Long mallID, GetByVCodeParam param) {
        try {
            // 1. 先获取券信息，检查是否为停车券
            GetCouponByVCodeRequest checkRequest = new GetCouponByVCodeRequest();
            checkRequest.setMallID(mallID);
            checkRequest.setVCode(param.getVCode());

            ResultVO<GetCouponByVCodeResult> checkResult = couponApiClient.getCouponByVCode(checkRequest);
            if (checkResult == null || checkResult.code != 1) {
                return ResponseBuilder.create(ClientCode.FAIL,
                    checkResult != null ? checkResult.msg : "券码验证失败");
            }

            GetCouponByVCodeResult couponInfo = checkResult.data;
            if (couponInfo == null) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }

            // 2. 检查券类型是否为停车券(CouponType == 5)
            if (couponInfo.getCouponType() == null || couponInfo.getCouponType() != 5) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "此接口仅支持停车券核销");
            }

            // 3. 核销停车券
            UseCouponRequest useRequest = new UseCouponRequest();
            useRequest.setMallID(mallID);
            useRequest.setVCode(param.getVCode());

            ResultVO<UseCouponResult> useResult = couponApiClient.useCoupon(useRequest);
            if (useResult == null || useResult.code != 1) {
                return ResponseBuilder.create(ClientCode.FAIL,
                    useResult != null ? useResult.msg : "停车券核销失败");
            }

            return ResponseBuilder.create(ClientCode.SUCCESS);

        } catch (Exception e) {
            log.error("停车券核销失败: mallID={}, vCode={}, error={}", mallID, param.getVCode(), e.getMessage(), e);
            return ResponseBuilder.create(ClientCode.ERROR, "核销失败: " + e.getMessage());
        }
    }
}
