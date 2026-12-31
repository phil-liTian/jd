package com.jd.mallcoo.open.api.web.service.user;

import com.jd.mallcoo.open.api.web.client.consume.ConsumeApiClient;
import com.jd.mallcoo.open.api.web.client.consume.request.ConsumeRequestV2;
import com.jd.mallcoo.open.api.web.client.consume.response.ConsumeResultModel;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.BonusHistoryRequest;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchModel;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchRequest;
import com.jd.mallcoo.open.api.web.client.user.request.MallCardGetRequest;
import com.jd.mallcoo.open.api.web.client.user.response.BonusHistoryItem;
import com.jd.mallcoo.open.api.web.client.user.response.BonusHistoryModel;
import com.jd.mallcoo.open.api.web.client.user.response.MallCardModel;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchCModel;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.entity.UserScoreOperation;
import com.jd.mallcoo.open.api.web.model.user.model.OpenUserModel;
import com.jd.mallcoo.open.api.web.model.user.v2.model.ConsumeScoreByCardNoModel;
import com.jd.mallcoo.open.api.web.model.user.v2.model.ConsumeScoreByMobileModel;
import com.jd.mallcoo.open.api.web.model.user.v2.model.GetScoreRecordModel;
import com.jd.mallcoo.open.api.web.model.user.v2.param.GetScoreRecordParam;
import com.jd.mallcoo.open.api.web.model.user.v2.param.PlusConsumeScoreParam;
import com.jd.mallcoo.open.api.web.repository.user.UserScoreOperationRepository;
import com.jd.mallcoo.open.api.web.service.oauth.OAuthServiceV2;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;

/**
 * 用户积分服务实现 V2
 * 转换自 C# Mc.OpenPlatform.ClientApp.Service.User.UserServiceV2
 */
@Slf4j
@Service
public class UserV2Service {

    @Autowired
    private UserApiClient userApiClient;

    @Autowired(required = false)
    private ConsumeApiClient consumeClient;

    @Autowired
    private OAuthServiceV2 oauthService;

    @Autowired
    private UserScoreOperationRepository scoreOperationRepository;

    // =================================================================================
    // 获取用户 (对应 C# UserServiceV2.GetUser)
    // =================================================================================

    private UserBatchCModel getUser(Long mallID, int paraType, String paraValue) {
        List<GetUserBatchModel> getList = new ArrayList<>();
        GetUserBatchModel batchModel = new GetUserBatchModel();
        batchModel.setMallID(mallID);
        batchModel.setParaType(paraType);
        batchModel.setParaValue(paraValue);
        batchModel.setRefID(String.valueOf(paraType));
        getList.add(batchModel);

        GetUserBatchRequest request = new GetUserBatchRequest();
        request.setGetList(getList);

        UserBatchModel response = userApiClient.getUserBatch(request);
        if (response == null || response.getUserBatchDic() == null ||
                !response.getUserBatchDic().containsKey(String.valueOf(paraType))) {
            return null;
        }
        return response.getUserBatchDic().get(String.valueOf(paraType));
    }

    // =================================================================================
    // 用户积分操作记录 (对应 C# UserServiceV2.AddOrEditUserScoreOperation)
    // =================================================================================

    private void addOrEditUserScoreOperation(String appID, String transID, String openUserID, long uid,
                                             String apiName, UserScoreOperation uso, Integer code, String err,
                                             Double score, String tradeID) {
        if (uso == null) {
            UserScoreOperation entity = new UserScoreOperation();
            entity.setAppID(appID);
            entity.setTransID(transID);
            entity.setOpenUserID(openUserID);
            entity.setUserID(uid);
            entity.setIsSuccess(false);
            entity.setType(com.jd.mallcoo.open.api.web.enums.ScoreOperationType.PLUS.getValue());
            entity.setApiName(apiName);
            entity.setId(md516(transID + appID));
            entity.setScore((int) (score == null ? 0 : score));
            entity.setErrorDesc(err);
            entity.setTradeID(tradeID);
            if (code != null && code == ClientCode.SUCCESS.getCode()) {
                entity.setIsSuccess(true);
                entity.setSuccessTime(java.time.LocalDateTime.now());
            }
            scoreOperationRepository.insert(entity);
        } else {
            if (code != null && code == ClientCode.SUCCESS.getCode()) {
                scoreOperationRepository.updateStateById(uso.getId());
            } else {
                scoreOperationRepository.updateStateByIdAndErrorDesc(uso.getId(), err);
            }
        }
    }

    private String md516(String input) {
        try {
            java.security.MessageDigest md = java.security.MessageDigest.getInstance("MD5");
            byte[] array = md.digest(input.getBytes(StandardCharsets.UTF_8));
            StringBuilder sb = new StringBuilder();
            for (byte b : array) {
                sb.append(String.format("%02x", b));
            }
            String result = sb.toString();
            return result.length() >= 24 ? result.substring(8, 24) : result;
        } catch (Exception e) {
            return input;
        }
    }

    private String decodeDesc(String desc) {
        if (desc == null || desc.isEmpty()) {
            return "";
        }
        try {
            return URLDecoder.decode(desc, StandardCharsets.UTF_8.name());
        } catch (Exception e) {
            return desc;
        }
    }

    // =================================================================================
    // 消费增加积分 (对应 C# UserServiceV2.ConsumePlusByMobile/CardNo/OpenID)
    // =================================================================================

    
    public APIResponse<ConsumeScoreByMobileModel> consumePlusByMobile(PlusConsumeScoreParam param, BasicInfo basicInfo) {
        Long mallID = basicInfo.getMallID();
        String appID = basicInfo.getAppID();
        String apiName = basicInfo.getApiName();
        UserScoreOperation uso = null;
        long uid = 0;
        try {
            uso = scoreOperationRepository.getByTransIdAndAppId(param.getTransID(), appID);
            if (uso != null && Boolean.TRUE.equals(uso.getIsSuccess())) {
                return ResponseBuilder.create(ClientCode.REPEAT_SUBMIT_TO_SUCCESS);
            }

            UserBatchCModel user = getUser(mallID, 2, param.getMobile());
            if (user == null) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            }
            uid = user.getUserID();
            if (consumeClient == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "消费服务未配置");
            }

            ResultVO<ConsumeResultModel> cbRes = consumeClient.consumeV2Raw(buildV2Request(mallID, param, uid, appID, basicInfo));
            return handleConsumePlus(cbRes, appID, param.getTransID(), uid, apiName, uso,
                    ConsumeScoreByMobileModel::new, UserV2Service::fillMobile);
        } catch (Exception ex) {
            addOrEditUserScoreOperation(appID, param.getTransID(), "", uid, apiName, uso,
                    ClientCode.ERROR.getCode(), ex.getMessage(), null, null);
            log.error("consumePlusByMobile V2 error", ex);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    
    public APIResponse<ConsumeScoreByCardNoModel> consumePlusByCardNo(PlusConsumeScoreParam param, BasicInfo basicInfo) {
        Long mallID = basicInfo.getMallID();
        String appID = basicInfo.getAppID();
        String apiName = basicInfo.getApiName();
        UserScoreOperation uso = null;
        long uid = 0;
        try {
            uso = scoreOperationRepository.getByTransIdAndAppId(param.getTransID(), appID);
            if (uso != null && Boolean.TRUE.equals(uso.getIsSuccess())) {
                return ResponseBuilder.create(ClientCode.REPEAT_SUBMIT_TO_SUCCESS);
            }

            UserBatchCModel user = getUser(mallID, 3, param.getMallCardNo());
            if (user == null) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            }
            uid = user.getUserID();
            if (consumeClient == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "消费服务未配置");
            }

            ResultVO<ConsumeResultModel> cbRes = consumeClient.consumeV2Raw(buildV2Request(mallID, param, uid, appID, basicInfo));
            return handleConsumePlus(cbRes, appID, param.getTransID(), uid, apiName, uso,
                    ConsumeScoreByCardNoModel::new, UserV2Service::fillCardNo);
        } catch (Exception ex) {
            addOrEditUserScoreOperation(appID, param.getTransID(), "", uid, apiName, uso,
                    ClientCode.ERROR.getCode(), ex.getMessage(), null, null);
            log.error("consumePlusByCardNo V2 error", ex);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    
    public APIResponse<ConsumeScoreByMobileModel> consumePlusByOpenID(PlusConsumeScoreParam param, BasicInfo basicInfo) {
        Long mallID = basicInfo.getMallID();
        String appID = basicInfo.getAppID();
        String apiName = basicInfo.getApiName();
        UserScoreOperation uso = null;
        long uid = 0;
        try {
            uso = scoreOperationRepository.getByTransIdAndAppId(param.getTransID(), appID);
            if (uso != null && Boolean.TRUE.equals(uso.getIsSuccess())) {
                return ResponseBuilder.create(ClientCode.REPEAT_SUBMIT_TO_SUCCESS);
            }

            UserBatchCModel user = getUser(mallID, 6, param.getWxOpenID());
            if (user == null) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            }
            uid = user.getUserID();
            if (consumeClient == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "消费服务未配置");
            }

            ConsumeRequestV2 request = buildV2Request(mallID, param, uid, appID, basicInfo);
            request.setTradeNO(param.getTransID());
            ResultVO<ConsumeResultModel> cbRes = consumeClient.consumeV2Raw(request);
            return handleConsumePlus(cbRes, appID, param.getTransID(), uid, apiName, uso,
                    ConsumeScoreByMobileModel::new, UserV2Service::fillMobile);
        } catch (Exception ex) {
            addOrEditUserScoreOperation(appID, param.getTransID(), "", uid, apiName, uso,
                    ClientCode.ERROR.getCode(), ex.getMessage(), null, null);
            log.error("consumePlusByOpenID V2 error", ex);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    private ConsumeRequestV2 buildV2Request(Long mallID, PlusConsumeScoreParam param, long uid,
                                            String appID, BasicInfo basicInfo) {
        ConsumeRequestV2 request = new ConsumeRequestV2();
        request.setMallID(mallID);
        request.setShopID(param.getMcShopID() != null ? param.getMcShopID() : 0L);
        request.setShopCode(param.getCrmShopID());
        request.setPayAmount(param.getPayAmount());
        request.setTradeTime(param.getTradeTime());
        request.setUserID(uid);
        request.setDeviceID(param.getPosID());
        request.setTradeSerialNo(param.getTradeSerialNo());
        request.setIsComplate(true);
        request.setChannel(2);
        request.setBonusChannel(param.getBonusChannel());
        request.setAppChannelID(appID);
        request.setAppChannelName(basicInfo.getAppName());
        request.setTotalAmount(param.getTotalAmount());
        request.setPromotionAmount(param.getPromotionAmount());
        request.setConsumePromotionList(toPromotionList(param.getConsumePromotionList()));
        request.setConsumePayList(toPayList(param.getConsumePayList()));
        request.setBusinessSourceID(1);
        request.setBusinessSourceData(appID);
        request.setDesc(decodeDesc(param.getRemark()));
        return request;
    }

    private List<com.jd.mallcoo.open.api.web.model.consume.model.ConsumePromotion> toPromotionList(
            List<PlusConsumeScoreParam.ConsumePromotion> src) {
        if (src == null) {
            return null;
        }
        List<com.jd.mallcoo.open.api.web.model.consume.model.ConsumePromotion> list = new ArrayList<>();
        for (PlusConsumeScoreParam.ConsumePromotion p : src) {
            com.jd.mallcoo.open.api.web.model.consume.model.ConsumePromotion t =
                    new com.jd.mallcoo.open.api.web.model.consume.model.ConsumePromotion();
            t.setAmount(p.getAmount());
            t.setType(p.getType());
            t.setName(p.getName());
            list.add(t);
        }
        return list;
    }

    private List<com.jd.mallcoo.open.api.web.model.consume.model.ConsumePay> toPayList(
            List<PlusConsumeScoreParam.ConsumePay> src) {
        if (src == null) {
            return null;
        }
        List<com.jd.mallcoo.open.api.web.model.consume.model.ConsumePay> list = new ArrayList<>();
        for (PlusConsumeScoreParam.ConsumePay p : src) {
            com.jd.mallcoo.open.api.web.model.consume.model.ConsumePay t =
                    new com.jd.mallcoo.open.api.web.model.consume.model.ConsumePay();
            t.setAmount(p.getAmount());
            list.add(t);
        }
        return list;
    }

    /**
     * 消费加积分统一结果处理（对应 C# ConsumePlusBy* 中 403/2101/失败/成功分支 + 审计）
     */
    private <T> APIResponse<T> handleConsumePlus(ResultVO<ConsumeResultModel> cbRes, String appID, String transID, long uid,
                                                 String apiName, UserScoreOperation uso,
                                                 java.util.function.Supplier<T> modelSupplier,
                                                 java.util.function.BiConsumer<T, ConsumeResultModel> dataFiller) {
        Integer cbCode = cbRes == null ? null : cbRes.code;

        if (cbCode != null && cbCode == 403) {
            addOrEditUserScoreOperation(appID, transID, "", uid, apiName, uso, cbCode, cbRes.msg, null, null);
            return ResponseBuilder.create(ClientCode.NOT_MEMBER);
        }
        if (cbCode != null && cbCode == 2101) {
            addOrEditUserScoreOperation(appID, transID, "", uid, apiName, uso, cbCode, cbRes.msg, null, null);
            T dm = null;
            if (cbRes.data != null) {
                dm = modelSupplier.get();
                dataFiller.accept(dm, cbRes.data);
            }
            return ResponseBuilder.create(ClientCode.CONSUME_HAS_BONUS, dm);
        }
        if (cbCode == null || cbCode != ClientCode.SUCCESS.getCode() || cbRes.data == null) {
            addOrEditUserScoreOperation(appID, transID, "", uid, apiName, uso,
                    cbCode, cbRes == null ? "" : cbRes.msg, null, null);
            return ResponseBuilder.create(ClientCode.FAIL, cbRes == null ? null : cbRes.msg);
        }

        T data = modelSupplier.get();
        dataFiller.accept(data, cbRes.data);

        addOrEditUserScoreOperation(appID, transID, "", uid, apiName, uso,
                ClientCode.SUCCESS.getCode(), ClientCode.SUCCESS.getDescription(),
                cbRes.data.getBonus(), cbRes.data.getTradeID());
        return ResponseBuilder.success(data);
    }

    private static void fillMobile(ConsumeScoreByMobileModel m, ConsumeResultModel d) {
        m.setScore(d.getBonus());
        m.setCurScore(d.getCurBonus());
        m.setOperateTime(new Date());
    }

    private static void fillCardNo(ConsumeScoreByCardNoModel m, ConsumeResultModel d) {
        m.setScore(d.getBonus());
        m.setCurScore(d.getCurBonus());
        m.setOperateTime(new Date());
    }

    // =================================================================================
    // 积分明细 (对应 C# UserServiceV2.GetScoreRecords)
    // =================================================================================

    
    public APIResponse<GetScoreRecordModel> getScoreRecords(GetScoreRecordParam param, BasicInfo basicInfo) {
        Long mallID = basicInfo.getMallID();
        if (mallID == null || mallID <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        try {
            APIResponse<Long> userRes = getUserID(mallID, param.getMobile(), param.getMallCardNo(), param.getOpenUserID(), basicInfo);
            if (userRes.getCode() != 1 || userRes.getData() == null || userRes.getData() <= 0) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            }

            BonusHistoryRequest request = new BonusHistoryRequest();
            request.setMallID(mallID);
            request.setUserID(userRes.getData());
            request.setPageIndex(param.getPageIndex());
            request.setPageSize(param.getPageSize());

            BonusHistoryModel scoreListRes = userApiClient.getBonusHistoryList(request);
            if (scoreListRes == null) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }
            GetScoreRecordModel result = new GetScoreRecordModel();
            result.setCurScore(scoreListRes.getBonus());
            result.setScoreDetailModel(new ArrayList<>());
            if (scoreListRes.getBonusHistoryList() != null) {
                for (BonusHistoryItem x : scoreListRes.getBonusHistoryList()) {
                    GetScoreRecordModel.ScoreDetailModel model = new GetScoreRecordModel.ScoreDetailModel();
                    model.setScoreRecordID(x.getBonusHistoryID() == null ? null : x.getBonusHistoryID().toString());
                    model.setScoreType(x.getBonusType() == null ? null : x.getBonusType().toString());
                    model.setScore(x.getBonus());
                    model.setScoreTime(x.getBonusTime());
                    model.setDesc(x.getDesc());
                    result.getScoreDetailModel().add(model);
                }
            }
            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("getScoreRecords V2 error", ex);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 通过 手机号/会员卡号/OpenUserID 换取猫酷系统下的用户ID (对应 C# UserService.GetUserID)
     */
    private APIResponse<Long> getUserID(Long mallID, String mobile, String mallCardNo, String openUserID, BasicInfo basicInfo) {
        APIResponse<Long> result = new APIResponse<>();
        long userID = 0;
        MallCardGetRequest userParam = new MallCardGetRequest();
        userParam.setMallID(mallID);
        userParam.setIsCardDegree(false);
        userParam.setIsRealBonus(false);

        // 通过手机号查询
        if (mobile != null && !mobile.isEmpty()) {
            userParam.setMobile(mobile);
            userParam.setCardNO("");
            try {
                MallCardModel mallCardResult = userApiClient.getMallCard(userParam);
                if (mallCardResult != null) {
                    userID = mallCardResult.getUid();
                } else {
                    result.setCode(ClientCode.NOT_MEMBER.getCode());
                }
            } catch (Exception ex) {
                result.setCode(ClientCode.USER_IS_NULL.getCode());
                result.setMessage(ex.getMessage());
                return result;
            }
        }

        // 通过会员卡号查询
        if (userID < 1 && mallCardNo != null && !mallCardNo.isEmpty()) {
            userParam.setMobile("");
            userParam.setCardNO(mallCardNo);
            try {
                MallCardModel mallCardResult = userApiClient.getMallCard(userParam);
                if (mallCardResult != null) {
                    userID = mallCardResult.getUid();
                } else {
                    result.setCode(ClientCode.USER_IS_NULL.getCode());
                    return result;
                }
            } catch (Exception ex) {
                result.setCode(ClientCode.USER_IS_NULL.getCode());
                result.setMessage(ex.getMessage());
                return result;
            }
        }

        // 通过openUserID查询
        if (userID < 1 && openUserID != null && !openUserID.isEmpty()) {
            try {
                OpenUserModel ou = oauthService.getOpenUserByOpenUserID(openUserID).join();
                if (ou == null) {
                    result.setCode(ClientCode.DATA_IS_NULL.getCode());
                    result.setMessage(ClientCode.DATA_IS_NULL.getDescription() + "，用户数据不存在");
                    return result;
                }
                com.jd.mallcoo.open.api.web.client.user.request.GetUserForOpenRequest req =
                        new com.jd.mallcoo.open.api.web.client.user.request.GetUserForOpenRequest();
                req.setMallID(mallID);
                req.setUid(ou.getUserID());
                com.jd.mallcoo.open.api.web.client.user.response.UserCModelForOpen resUser =
                        userApiClient.getUserForOpen(req);
                if (resUser != null) {
                    userID = resUser.getUid();
                } else {
                    result.setCode(ClientCode.USER_IS_NULL.getCode());
                    return result;
                }
            } catch (Exception ex) {
                result.setCode(ClientCode.USER_IS_NULL.getCode());
                result.setMessage(ex.getMessage());
                return result;
            }
        } else if (userID < 1) {
            result.setCode(ClientCode.USER_IS_NULL.getCode());
            result.setMessage(ClientCode.USER_IS_NULL.getDescription());
            return result;
        }

        result.setCode(1);
        result.setData(userID);
        return result;
    }
}
