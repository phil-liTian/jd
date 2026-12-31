package com.jd.mallcoo.service.core.service.coupon;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.component.CouponApiUrl;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.donation.model.CreateDonationModel;
import com.jd.mallcoo.service.contract.dto.v1.donation.model.GetDonationInfoByNoModel;
import com.jd.mallcoo.service.contract.dto.v1.donation.param.CreateDonationParam;
import com.jd.mallcoo.service.contract.dto.v1.donation.param.GetDonationInfoByNoParam;
import com.jd.mallcoo.service.contract.dto.v1.donation.param.ReceiveDonationParam;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Service;

/**
 * 券转赠service
 */
@Service
public class DonationService {

    @Autowired
    private HttpCommon httpCommon;


    /**
     * 生成转赠接口
     *
     * @param request 请求参数
     * @return 转赠结果
     */
    public APIResponse<CreateDonationModel> createDonation(CreateDonationParam request) throws Exception {
        String bodyString = httpCommon.modulInvoke(PlatformType.Mallcoo.getCode(), CouponApiUrl.CreateDonation_V1_Url, request);
        var modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<CreateDonationModel>>() {
        });
        return modulResponse;
        // TODO 执行成功后的非猫酷券接口后续逻辑（比如：写转赠记录、……）
    }

    /**
     * 领取转赠接口
     *
     * @param request 请求参数
     * @return 领取结果
     */
    public APIResponse receiveDonation(ReceiveDonationParam request) throws Exception {
        String bodyString = httpCommon.modulInvoke(PlatformType.Mallcoo.getCode(), CouponApiUrl.ReceiveDonation_V1_Url, request);
        var modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse>() {
        });
        return modulResponse;

        // TODO 执行成功后的非猫酷券接口后续逻辑（比如：修改转赠记录为已转赠、变更券所有人、写券生命周期、……）
    }

    /**
     * 获取转赠领取信息接口
     *
     * @param request 请求参数
     * @return 转赠领取信息
     */
    public APIResponse<GetDonationInfoByNoModel> getDonationInfoByNo(GetDonationInfoByNoParam request) throws Exception {
        String bodyString = httpCommon.modulInvoke(PlatformType.Mallcoo.getCode(), CouponApiUrl.GetDonationInfoByNo_V1_Url, request);
        var modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<GetDonationInfoByNoModel>>() {
        });
        return modulResponse;

    }
}
