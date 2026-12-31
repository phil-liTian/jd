package com.jd.mallcoo.service.core.service.openapi;

import cn.hutool.core.collection.CollectionUtil;
import com.jd.mallcoo.common.serviceclientcode.ClientCode_OpenAPI;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.service.contract.OpenAPIResponse;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.*;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.*;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.*;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.coupon.*;
import com.jd.mallcoo.service.core.service.coupon.ThirdPartyVCodeService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.ArrayList;
import java.util.stream.Collectors;
import java.time.LocalDateTime;
import java.util.concurrent.CompletableFuture;

/**
 * 开放平台 券码相关
 */
@Service
public class OpenVCodeService {

    // 服务注入

    /**
     * 券仓储
     */
    @Autowired
    private CardVoucherInfoRepository couponRepo;

    @Autowired
    private ThirdPartyVCodeService tpVCodeService;

    /**
     * 上传第三方券码
     *
     * @param request 请求参数
     * @return
     */
    public OpenAPIResponse<ThirdVCodeBatchAddModel> thirdVCodeBatchAdd(ThirdVCodeBatchAddParam request) throws Exception {
        com.jd.mallcoo.service.contract.dto.v1.rule.param.ThirdVCodeBatchAddParam _request = CouponMapping.INSTANCE.mapThirdVCodeBatchAddParam(request);
        var rawResult = tpVCodeService.thirdVCodeBatchAdd(_request);
        OpenAPIResponse<ThirdVCodeBatchAddModel> openResult = new OpenAPIResponse<>();
        openResult.setCode(rawResult.getCode());
        openResult.setMessage(rawResult.getMessage());
        openResult.setData(CouponMapping.INSTANCE.mapThirdVCodeBatchAddModelOpenApi(rawResult.getData()));
        return openResult;
    }

    /**
     * 根据券码获取对应的券信息（private，本service内使用）【单张券】
     *
     * @param mallID 商场ID
     * @param vCode 券码
     * @return
     */
    public CardVoucherInfo getCVIInfo(long mallID, String vCode) {
        List<CardVoucherInfo> couponList = getCVIInfoList(mallID, List.of(vCode));
        if (CollectionUtil.isNotEmpty(couponList)) {
            return couponList.get(0);
        }
        return null;
    }

    /**
     * 根据券码获取对应的券信息（兼容猫酷券和第三方券）【多张券】
     *
     * @param mallID 商场ID
     * @param vCodeList 券码集合
     * @return
     */
    public List<CardVoucherInfo> getCVIInfoList(long mallID, List<String> vCodeList) {
        List<CardVoucherInfo> cviList = couponRepo.getBasicListByVCodes(mallID, vCodeList);
        if (cviList == null) {
            cviList = new ArrayList<>();
        }

        List<String> tpVCodeList = new ArrayList<>();

        if (cviList.size() < vCodeList.size()) {
            for (String vCode : vCodeList) {
                if (cviList.stream().noneMatch(x -> x.getVCode().equals(vCode))) {
                    tpVCodeList.add(vCode);
                }
            }
        }

        if (!tpVCodeList.isEmpty()) {
            List<GetTPVCodeInfoListModel> tpvcList = tpVCodeService.getTPVCodeInfoList(mallID, vCodeList);
            if (tpvcList != null && !tpvcList.isEmpty()) {
                List<Long> tp_cviIDs = tpvcList.stream()
                        .map(m -> m.getCardVoucherInfoID())
                        .collect(Collectors.toList());
                List<CardVoucherInfo> tp_cviList = couponRepo.getListByIDsAndPlatform(tp_cviIDs, PlatformType.Mallcoo.getCode());
                if (tp_cviList != null && !tp_cviList.isEmpty()) {
                    cviList.addAll(tp_cviList);
                }
            }
        }
        return cviList;
    }

    /**
     * 根据券码批量查询券状态【第三方平台专用】
     *
     * @param request
     * @param getBatchUseStateByVCodeMaxCount 每批次获取的最大数据量
     * @return
     */
    public OpenAPIResponse<List<GetBatchUseStateByVCodeModel>> getBatchUseStateByVCode(GetBatchUseStateByVCodeParam request, int getBatchUseStateByVCodeMaxCount) {
        OpenAPIResponse<List<GetBatchUseStateByVCodeModel>> response = new OpenAPIResponse<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getVCodeList() == null || request.getVCodeList().isEmpty()) {
            response.setCode(ClientCode_OpenAPI.ParameterError.getCode());
            response.setMessage(ClientCode_OpenAPI.ParameterError.getDesc());
            return response;
        }
        // 去掉为null的VCode
        request.setVCodeList(request.getVCodeList().stream()
                .filter(x -> x != null && !x.trim().isEmpty())
                .collect(Collectors.toList()));
        if (request.getVCodeList().isEmpty()) {
            response.setCode(ClientCode_OpenAPI.ParameterError.getCode());
            response.setMessage(ClientCode_OpenAPI.ParameterError.getDesc());
            return response;
        }
        // 限制数量验证
        if (request.getVCodeList().size() > getBatchUseStateByVCodeMaxCount) {
            response.setCode(ClientCode_OpenAPI.DataOverflow.getCode());
            response.setMessage(String.format("%s[限制数量：%d]", ClientCode_OpenAPI.DataOverflow.getDesc(), getBatchUseStateByVCodeMaxCount));
            return response;
        }

        // 获取券信息集合
        List<CardVoucherInfo> couponList = getCVIInfoList(request.getMallID(), request.getVCodeList());
        if (couponList == null || couponList.isEmpty()) {
            response.setCode(ClientCode_OpenAPI.DataIsNull.getCode());
            response.setMessage(ClientCode_OpenAPI.DataIsNull.getDesc());
            return response;
        }

        // 拼接结果集
        response.setData(new ArrayList<>(couponList.size()));
        for (CardVoucherInfo coupon : couponList) {
            // vcode处理，兼容第三方code，保持跟接收的vcode一致
            String vcode = coupon.getVCode();
            if (coupon.getIsThirdVCode() != null && coupon.getIsThirdVCode()) {
                vcode = request.getVCodeList().stream()
                        .filter(x -> x.equals(coupon.getVCode()))
                        .findFirst()
                        .orElse(request.getVCodeList().stream()
                                .filter(x -> coupon.getVCode().contains(x))
                                .findFirst()
                                .orElse(null));
            }

            // 未使用的券已到过期时间，还没来得及过期的状态处理
            if (coupon.getUseState() == UseCouponState.Normal.getCode() && coupon.getOverdueTime().isBefore(LocalDateTime.now())) {
                coupon.setUseState(UseCouponState.Expire.getCode());
            }

            response.getData().add(new GetBatchUseStateByVCodeModel(vcode, coupon.getUseState()));
        }

        response.setCode(ClientCode_OpenAPI.Success.getCode());
        response.setMessage(ClientCode_OpenAPI.Success.getDesc());
        return response;
    }
}
