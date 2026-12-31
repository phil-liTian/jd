package com.jd.mallcoo.service.core.service.basic;

import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.pojo.basic.CouponConfig;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.OperatingCouponConfigParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.CouponConfigModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetCouponConfigParam;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.basic.CouponConfigRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 卡券配置相关 service
 */
@Service
public class CouponConfigService {

    /**
     * 卡券配置仓储
     */
    @Autowired
    private CouponConfigRepository couponConfigRepo;

    /**
     * 获取商场关于卡券系统的配置信息
     *
     * @param param 参数
     * @return APIResponse<CouponConfigModel>
     */
    public APIResponse<CouponConfigModel> getCouponConfig(GetCouponConfigParam param) {
        APIResponse<CouponConfigModel> result = new APIResponse<>();

        if (param.getMallID() < 1) {
            result.setCode(APIClientCode.DataError.getCode());
            result.setMessage(APIClientCode.DataError.getDesc());
            return result;
        }

        CouponConfig cc = couponConfigRepo.getByMallID(param.getMallID());
        if (cc == null) {
            result.setCode(APIClientCode.DataIsNull.getCode());
            result.setMessage(APIClientCode.DataIsNull.getDesc());
            return result;
        }

        result.setData(CouponMapping.INSTANCE.couponConfigToCouponConfigModel(cc));
        result.getData().setCouponSysType(cc.getCouponSysType() == 0 ? 1 : cc.getCouponSysType());
        return result;
    }

    /**
     * 操作卡券系统配置
     *
     * @param request 接口入参
     * @return APIResponse
     */
    public APIResponse operatingCouponConfig(OperatingCouponConfigParam request) {
        APIResponse response = new APIResponse();

        CouponConfig cc = new CouponConfig();
        cc.setIsVerifyPhone(request.getIsVerifyPhone());
        cc.setIsWXAPN(request.getIsWXAPN());
        cc.setIsWXCoupon(false);
        cc.setMallID(request.getMallID());
        cc.setTypeList(request.getTypeList());
        cc.setIsAllowCancelRecord(request.getIsAllowCancelRecord());
        cc.setAllowRevokeCount(request.getAllowRevokeCount());
        cc.setAllowRevokeHours(request.getAllowRevokeHours());
        couponConfigRepo.operating(cc);

        return response;
    }
}
