package com.jd.mallcoo.service.core.service.coupon;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.component.CouponApiUrl;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.GetTPVCodeInfoListModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetTPVCodeInfoListParam;
import com.jd.mallcoo.service.contract.dto.v1.rule.model.ThirdVCodeBatchAddModel;
import com.jd.mallcoo.service.contract.dto.v1.rule.param.ThirdVCodeBatchAddParam;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;
import java.util.stream.StreamSupport;

/**
 * 第三方券码 service【注：目前仅猫酷券在用】
 */
@Service
public class ThirdPartyVCodeService {


    @Autowired
    private HttpCommon httpCommon;

    /**
     * 批量新增第三方券码到数据库中
     *
     * @param request 请求参数
     * @return APIResponse<ThirdVCodeBatchAddModel>
     */
    public APIResponse<ThirdVCodeBatchAddModel> thirdVCodeBatchAdd(ThirdVCodeBatchAddParam request) throws Exception {
        String bodyString = httpCommon.modulInvoke(PlatformType.Mallcoo.getCode(), CouponApiUrl.ThirdVCodeBatchAdd_V1_Url, request);
        var modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<ThirdVCodeBatchAddModel>>() {
        });
        return modulResponse;
    }

    /**
     * 根据券码集合，获取其对应的第三方券码信息
     *
     * @param mallID    商场ID
     * @param vcodeList 第三方券码集合
     * @return List<GetTPVCodeInfoListModel>
     */
    public List<GetTPVCodeInfoListModel> getTPVCodeInfoList(long mallID, List<String> vcodeList) {
        GetTPVCodeInfoListParam request = new GetTPVCodeInfoListParam();
        request.setMallID(mallID);
        request.setVCodeList(vcodeList);
        APIResponse<List<GetTPVCodeInfoListModel>> res = null;
        try {
            String bodyString = httpCommon.modulInvoke(PlatformType.Mallcoo.getCode(), CouponApiUrl.GetTPVCodeInfoList_V1_Url, request);
            res = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<List<GetTPVCodeInfoListModel>>>() {
            });
        } catch (Exception e) {
            res = new APIResponse<>().setResponse(APIClientCode.Failure, e.toString());
        }
        return res.getData();
    }
}
