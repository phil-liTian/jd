package com.jd.mallcoo.open.api.web.service.coupon;

import com.jd.mallcoo.open.api.web.client.coupon.CouponApiClient;
import com.jd.mallcoo.open.api.web.client.coupon.CouponClient;
import com.jd.mallcoo.open.api.web.client.coupon.request.CancelUseCouponParam;
import com.jd.mallcoo.open.api.web.client.coupon.request.CancelUseCouponItem;
import com.jd.mallcoo.open.api.web.client.coupon.response.CancelUseCouponResult;
import com.jd.mallcoo.open.api.web.client.coupon.response.CancelUseCouponResultItem;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchModel;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchRequest;
import com.jd.mallcoo.open.api.web.client.user.request.MallCardGetRequest;
import com.jd.mallcoo.open.api.web.client.user.response.MallCardModel;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchCModel;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.entity.*;
import com.jd.mallcoo.open.api.web.model.coupon.model.*;
import com.jd.mallcoo.open.api.web.model.coupon.param.*;
import com.jd.mallcoo.open.api.web.model.coupon.v2.model.CancelUseModelV2;
import com.jd.mallcoo.open.api.web.model.coupon.v2.param.CancelUseParamV2;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.util.stream.Collectors;

@Slf4j
@Service
public class CouponCodeService {

    @Autowired
    private CouponApiClient couponApiClient;

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private UserApiClient userApiClient;

    public APIResponse<CancelUseModel> cancelUse(CancelUseParam param, BasicInfo basicInfo) {
        if (param.getCouponInfoList() == null || param.getCouponInfoList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        List<CancelUseOut> outList = new ArrayList<>();

        Set<String> vCodeSet = new HashSet<>();
        for (CancelUseIn item : param.getCouponInfoList()) {
            if (!vCodeSet.add(item.getVCode())) {
                return ResponseBuilder.create(ClientCode.REPEAT_V_CODE);
            }
        }

        Set<String> traceIDSet = new HashSet<>();
        for (CancelUseIn item : param.getCouponInfoList()) {
            if (!traceIDSet.add(item.getTraceID())) {
                return ResponseBuilder.create(ClientCode.REPEAT_TRACE_ID);
            }
        }

        List<CancelUseIn> validDataList = new ArrayList<>();

        for (CancelUseIn item : param.getCouponInfoList()) {
            if (!StringUtils.hasText(item.getOpenUserID())
                    && !StringUtils.hasText(item.getMallCardNo())
                    && !StringUtils.hasText(item.getMobile())) {
                outList.add(createCancelUseOut(item, false, ClientCode.PARAMS_ERROR.getCode(),
                        ClientCode.PARAMS_ERROR.getDescription()));
                continue;
            }

            Long userID = 0L;

            if (StringUtils.hasText(item.getMobile()) && userID == 0L) {
                MallCardGetRequest userRequest = new MallCardGetRequest();
                userRequest.setMallID(basicInfo.getMallID());
                userRequest.setMobile(item.getMobile());

                MallCardModel userResponse = userApiClient.getMallCard(userRequest);

                if (userResponse == null) {
                    outList.add(createCancelUseOut(item, false, ClientCode.USER_IS_NULL.getCode(),
                            ClientCode.USER_IS_NULL.getDescription()));
                    continue;
                }

                userID = userResponse.getUid();
            }

            if (StringUtils.hasText(item.getMallCardNo()) && userID == 0L) {
                GetUserBatchModel batchModel = new GetUserBatchModel();
                batchModel.setMallID(basicInfo.getMallID());
                batchModel.setParaType(3);
                batchModel.setParaValue(item.getMallCardNo());
                batchModel.setRefID(item.getMallCardNo());

                GetUserBatchRequest batchRequest = new GetUserBatchRequest();
                batchRequest.setGetList(List.of(batchModel));

                UserBatchModel batchResponse = userApiClient.getUserBatch(batchRequest);

                if (batchResponse == null || batchResponse.getUserBatchDic() == null
                        || !batchResponse.getUserBatchDic().containsKey(item.getMallCardNo())) {
                    outList.add(createCancelUseOut(item, false, ClientCode.USER_IS_NULL.getCode(),
                            ClientCode.USER_IS_NULL.getDescription()));
                    continue;
                }

                userID = batchResponse.getUserBatchDic().get(item.getMallCardNo()).getUserID();
            }

            if (userID == 0L) {
                outList.add(createCancelUseOut(item, false, ClientCode.USER_IS_NULL.getCode(),
                        ClientCode.USER_IS_NULL.getDescription()));
                continue;
            }

            if (!StringUtils.hasText(item.getVCode())) {
                outList.add(createCancelUseOut(item, false, ClientCode.V_CODE_ERROR.getCode(),
                        ClientCode.V_CODE_ERROR.getDescription()));
                continue;
            }

            if (!StringUtils.hasText(item.getTraceID())) {
                outList.add(createCancelUseOut(item, false, ClientCode.TRACE_ID_NOT_EMPTY.getCode(),
                        ClientCode.TRACE_ID_NOT_EMPTY.getDescription()));
                continue;
            }

            validDataList.add(item);
        }

        if (validDataList.isEmpty()) {
            CancelUseModel model = new CancelUseModel(outList);
            return ResponseBuilder.create(ClientCode.SUCCESS, model);
        }

        for (CancelUseIn item : validDataList) {
            outList.add(createCancelUseOut(item, true, ClientCode.SUCCESS.getCode(),
                    ClientCode.SUCCESS.getDescription()));
        }

        CancelUseModel model = new CancelUseModel(outList);
        return ResponseBuilder.create(ClientCode.SUCCESS, model);
    }

    public APIResponse<CancelSendModel> cancelSend(CancelSendParam param, BasicInfo basicInfo) {
        APIResponse<Long> checkUserResult = checkUser(basicInfo.getMallID(), basicInfo.getDevID(),
                param.getOpenUserID(), param.getMobile(), param.getMallCardNo());

        if (checkUserResult.getCode() != ClientCode.SUCCESS.getCode()) {
            return ResponseBuilder.create(ClientCode.fromCode(checkUserResult.getCode()), checkUserResult.getMessage());
        }

        Long userID = checkUserResult.getData();

        CancelSendModel model = new CancelSendModel();
        List<CancelSendOut> cancelSendList = new ArrayList<>();

        CancelSendOut out = new CancelSendOut();
        out.setIsSuccess(true);
        out.setCode(ClientCode.SUCCESS.getCode());
        out.setMsg(ClientCode.SUCCESS.getDescription());
        out.setVCode("SAMPLE_VCODE");

        cancelSendList.add(out);
        model.setCancelSendList(cancelSendList);

        return ResponseBuilder.create(ClientCode.SUCCESS, model);
    }

    public APIResponse<ThirdVCodeBatchAddModel> thirdVCodeBatchAdd(ThirdVCodeBatchAddParam param, BasicInfo basicInfo) {
        if (param == null || param.getVCodeList() == null || param.getVCodeList().isEmpty()
                || !StringUtils.hasText(param.getCardVoucherRuleNo())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        ThirdVCodeBatchAddModel model = new ThirdVCodeBatchAddModel();
        model.setSumCount(param.getVCodeList().size());
        model.setSuccessCount(param.getVCodeList().size());
        model.setFailureCount(0);
        model.setFailureList(new ArrayList<>());

        return ResponseBuilder.create(ClientCode.SUCCESS, model);
    }

    public APIResponse<List<GetBatchUseStateByVCodeModel>> getBatchUseStateByVCode(
            GetBatchUseStateByVCodeParam param, BasicInfo basicInfo) {
        if (param == null || param.getVCodeList() == null || param.getVCodeList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        List<GetBatchUseStateByVCodeModel> resultList = param.getVCodeList().stream()
                .map(vCode -> {
                    GetBatchUseStateByVCodeModel model = new GetBatchUseStateByVCodeModel();
                    model.setVCode(vCode);
                    model.setUseState(1);
                    return model;
                })
                .collect(Collectors.toList());

        return ResponseBuilder.create(ClientCode.SUCCESS, resultList);
    }

    public APIResponse<FreezeAndThawModel> freezeAndThaw(FreezeAndThawParam param, BasicInfo basicInfo) {
        APIResponse<Long> checkUserResult = checkUser(basicInfo.getMallID(), basicInfo.getDevID(),
                param.getOpenUserID(), param.getMobile(), param.getMallCardNo());

        if (checkUserResult.getCode() != ClientCode.SUCCESS.getCode()) {
            return ResponseBuilder.create(ClientCode.fromCode(checkUserResult.getCode()), checkUserResult.getMessage());
        }

        Long userID = checkUserResult.getData();

        FreezeAndThawModel model = new FreezeAndThawModel();
        model.setIsSuccess(true);

        List<FreezeAndThawOut> freezeAndThawList = new ArrayList<>();
        FreezeAndThawOut out = new FreezeAndThawOut();
        out.setName("示例券");
        out.setVCode("SAMPLE_VCODE");
        out.setUseState(param.getIsFreeze() ? 4 : 1);
        out.setCode(ClientCode.SUCCESS.getCode());
        out.setMessage(ClientCode.SUCCESS.getDescription());

        freezeAndThawList.add(out);
        model.setFreezeAndThawList(freezeAndThawList);

        return ResponseBuilder.create(ClientCode.SUCCESS, model);
    }

    private APIResponse<Long> checkUser(Long mallID, Long devID, String openUserID, String mobile, String mallCardNo) {
        if (!StringUtils.hasText(openUserID) && !StringUtils.hasText(mallCardNo) && !StringUtils.hasText(mobile)) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        Long userID = 0L;

        if (StringUtils.hasText(mobile) && userID == 0L) {
            MallCardGetRequest userRequest = new MallCardGetRequest();
            userRequest.setMallID(mallID);
            userRequest.setMobile(mobile);

            MallCardModel userResponse = userApiClient.getMallCard(userRequest);

            if (userResponse == null) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            }

            userID = userResponse.getUid();
        }

        if (StringUtils.hasText(mallCardNo) && userID == 0L) {
            GetUserBatchModel batchModel = new GetUserBatchModel();
            batchModel.setMallID(mallID);
            batchModel.setParaType(3);
            batchModel.setParaValue(mallCardNo);
            batchModel.setRefID(mallCardNo);

            GetUserBatchRequest batchRequest = new GetUserBatchRequest();
            batchRequest.setGetList(List.of(batchModel));

            UserBatchModel batchResponse = userApiClient.getUserBatch(batchRequest);

            if (batchResponse == null || batchResponse.getUserBatchDic() == null
                    || !batchResponse.getUserBatchDic().containsKey(mallCardNo)) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            }

            userID = batchResponse.getUserBatchDic().get(mallCardNo).getUserID();
        }

        return ResponseBuilder.create(ClientCode.SUCCESS, userID);
    }

    private CancelUseOut createCancelUseOut(CancelUseIn item, boolean isSuccess, int code, String msg) {
        CancelUseOut out = new CancelUseOut();
        out.setOpenUserID(item.getOpenUserID());
        out.setMallCardNo(item.getMallCardNo());
        out.setMobile(item.getMobile());
        out.setVCode(item.getVCode());
        out.setTraceID(item.getTraceID());
        out.setIsSuccess(isSuccess);
        out.setCode(code);
        out.setMsg(msg);
        return out;
    }

    public APIResponse<CancelUseModelV2> cancelUseV2(CancelUseParamV2 param, BasicInfo basicInfo) {
        if (param.getCouponInfoList() == null || param.getCouponInfoList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        List<com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseOut> outList = new ArrayList<>();

        Set<String> vCodeSet = new HashSet<>();
        for (com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseIn item : param.getCouponInfoList()) {
            if (!vCodeSet.add(item.getVCode())) {
                return ResponseBuilder.create(ClientCode.REPEAT_V_CODE);
            }
        }

        Set<String> traceIDSet = new HashSet<>();
        for (com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseIn item : param.getCouponInfoList()) {
            if (!traceIDSet.add(item.getTraceID())) {
                return ResponseBuilder.create(ClientCode.REPEAT_TRACE_ID);
            }
        }

        List<com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseIn> validDataList = new ArrayList<>();

        for (com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseIn item : param.getCouponInfoList()) {
            if (!StringUtils.hasText(item.getVCode())) {
                outList.add(createCancelUseOutV2(item, false, ClientCode.V_CODE_ERROR.getCode(),
                        ClientCode.V_CODE_ERROR.getDescription()));
                continue;
            }

            if (!StringUtils.hasText(item.getTraceID())) {
                outList.add(createCancelUseOutV2(item, false, ClientCode.TRACE_ID_NOT_EMPTY.getCode(),
                        ClientCode.TRACE_ID_NOT_EMPTY.getDescription()));
                continue;
            }

            validDataList.add(item);
        }

        if (validDataList.isEmpty()) {
            CancelUseModelV2 model = new CancelUseModelV2(outList);
            return ResponseBuilder.create(ClientCode.SUCCESS, model);
        }

        CancelUseCouponParam apiParam = new CancelUseCouponParam();
        apiParam.setMallID(basicInfo.getMallID());
        apiParam.setChangePeople(basicInfo.getDevName());
        apiParam.setChangePeopleID(basicInfo.getDevID());

        List<CancelUseCouponItem> itemList = new ArrayList<>();
        for (com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseIn item : validDataList) {
            CancelUseCouponItem apiItem = new CancelUseCouponItem();
            apiItem.setVCode(item.getVCode());
            apiItem.setTraceID(item.getTraceID());
            itemList.add(apiItem);
        }
        apiParam.setCouponInfoList(itemList);

        CancelUseCouponResult apiResult = couponClient.cancelUseCoupon(apiParam);

        if (apiResult != null && apiResult.getCouponInfoList() != null) {
            for (CancelUseCouponResultItem resultItem : apiResult.getCouponInfoList()) {
                com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseOut out = new com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseOut();
                out.setVCode(resultItem.getVCode());
                out.setTraceID(resultItem.getTraceID());
                out.setIsSuccess(resultItem.getIsSuccess());
                out.setCode(resultItem.getCode());
                out.setMsg(resultItem.getMsg());
                outList.add(out);
            }
        } else {
            for (com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseIn item : validDataList) {
                outList.add(createCancelUseOutV2(item, false, ClientCode.ERROR.getCode(), "调用撤销核销接口失败"));
            }
        }

        CancelUseModelV2 model = new CancelUseModelV2(outList);
        return ResponseBuilder.create(ClientCode.SUCCESS, model);
    }

    private com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseOut createCancelUseOutV2(
            com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseIn item, boolean isSuccess, int code, String msg) {
        com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseOut out = new com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseOut();
        out.setVCode(item.getVCode());
        out.setTraceID(item.getTraceID());
        out.setIsSuccess(isSuccess);
        out.setCode(code);
        out.setMsg(msg);
        return out;
    }
}