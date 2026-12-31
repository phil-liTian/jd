package com.jd.mallcoo.open.api.web.service.user;

import com.jd.mallcoo.open.api.web.client.consume.ConsumeApiClient;
import com.jd.mallcoo.open.api.web.client.consume.request.ConsumeRequest;
import com.jd.mallcoo.open.api.web.client.consume.response.ConsumeResultModel;
import com.jd.mallcoo.open.api.web.client.user.UserApi;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.*;
import com.jd.mallcoo.open.api.web.client.user.response.*;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.enums.ScoreEvent;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.model.*;
import com.jd.mallcoo.open.api.web.model.user.param.*;
import com.jd.mallcoo.open.api.web.model.user.entity.UserScoreOperation;
import com.jd.mallcoo.open.api.web.repository.user.UserScoreOperationRepository;
import com.jd.mallcoo.open.api.web.service.oauth.OAuthServiceV2;
import com.jd.mallcoo.open.api.web.service.user.CommonService;
import com.jd.mallcoo.open.api.web.service.user.SensitiveInfoTools;
import com.jd.mallcoo.open.api.web.service.user.UserTools;
import com.jd.mallcoo.open.common.utils.IDHelper;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.repository.open.ext.OpenUserRepository;
import com.jd.mallcoo.open.enums.UserType;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OpenUser;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Date;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.regex.Pattern;

/**
 * 用户服务实现
 *
 * @author converted from C# AdvancedInfoController + UserService
 */
@Slf4j
@Service
public class UserService {

    @Autowired
    private UserApiClient userApiClient;

    @Autowired
    private UserApi userApi;

    @Autowired(required = false)
    private ConsumeApiClient consumeClient;

    @Autowired
    private OAuthServiceV2 oauthService;

    @Autowired
    private com.jd.mallcoo.open.api.web.service.user.AuthorityService authService;

    @Autowired
    private UserScoreOperationRepository scoreOperationRepository;

    @Autowired
    private OpenUserRepository openUserRepository;

    // =================================================================================
    // 辅助方法
    // =================================================================================

    private static String urlDecode(String value) {
        if (value == null) {
            return null;
        }
        try {
            return URLDecoder.decode(value, StandardCharsets.UTF_8);
        } catch (Exception e) {
            return value;
        }
    }

    /**
     * 将 UserTools 返回的 APIResponse 转换为 ResultVO（对应 C# ModelConverter.ConvertObject）
     */
    private static <T> ResultVO<T> toVO(APIResponse<?> src) {
        if (src == null) {
            return new ResultVO<>(ClientCode.FAIL.getCode(), ClientCode.FAIL.getDescription());
        }
        return new ResultVO<>(src.getCode(), src.getMessage() == null ? "" : src.getMessage());
    }

    private static <T> ResultVO<T> vo(ClientCode code) {
        return new ResultVO<>(code.getCode(), code.getDescription());
    }

    private static <T> ResultVO<T> vo(ClientCode code, String msg) {
        return new ResultVO<>(code.getCode(), (msg == null || msg.isEmpty()) ? code.getDescription() : msg);
    }

    private static String fmtBirthday(Date birthday) {
        if (birthday == null) {
            return "";
        }
        return new SimpleDateFormat("yyyy-MM-dd").format(birthday);
    }

    /**
     * 根据 resUser.code 返回对应的错误 ResultVO（311→UserIsNull, 403→NotMember, default→Fail）
     * 对应 C# GetMemberByMallCardNo 等中的 switch (resUser.Code)
     */
    private static <T> ResultVO<T> switchResUserCode(Integer code) {
        if (code == null) {
            return vo(ClientCode.FAIL);
        }
        switch (code) {
            case 311:
                return vo(ClientCode.USER_IS_NULL);
            case 403:
                return vo(ClientCode.NOT_MEMBER);
            default:
                return vo(ClientCode.FAIL);
        }
    }

    /**
     * 校验 SyncState，返回错误 ResultVO 或 null（表示通过）
     * 对应 C# switch (resUser.Data.SyncState)
     */
    private static <T> ResultVO<T> checkSyncState(Integer syncState) {
        if (syncState == null) {
            return null;
        }
        switch (syncState) {
            case 3:
                return vo(ClientCode.USER_UPGRADE_FAIL);
            case 0:
                return vo(ClientCode.NOT_MEMBER);
            case 1:
                return vo(ClientCode.USER_IN_THE_UPGRADE);
            default:
                return null;
        }
    }

    private GetUserForOpenRequest buildGetUserForOpenRequest(Long mallID, Long uid) {
        GetUserForOpenRequest req = new GetUserForOpenRequest();
        req.setMallID(mallID);
        req.setUid(uid);
        return req;
    }

    private GetUserForOpenRequest buildGetUserForOpenRequestRealBonus(Long mallID, Long uid) {
        GetUserForOpenRequest req = buildGetUserForOpenRequest(mallID, uid);
        req.setIsRealBonus(true);
        return req;
    }

    // =================================================================================
    // 获取用户 (C# UserService.GetUser)
    // =================================================================================

    
    public UserBatchCModel getUser(Long mallID, Integer paraType, String paraValue) {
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
    // 积分操作 (保留既有实现)
    // =================================================================================

    private String md5(String input) {
        try {
            java.security.MessageDigest md = java.security.MessageDigest.getInstance("MD5");
            byte[] array = md.digest(input.getBytes(StandardCharsets.UTF_8));
            StringBuilder sb = new StringBuilder();
            for (byte b : array) {
                sb.append(String.format("%02x", b));
            }
            String result = sb.toString();
            if (result.length() >= 24) {
                return result.substring(8, 24);
            }
            return result;
        } catch (Exception e) {
            log.error("MD5加密失败", e);
            return input;
        }
    }

    private APIResponse<Void> operationScore(String appID, String transID,
                                            Long userID, Long mallID, Double score,
                                            Integer scoreEvent, String reason) {
        BonusPostRequest request = new BonusPostRequest();
        request.setMallID(mallID);
        request.setUserID(userID);
        request.setBonusAction(scoreEvent);
        request.setBonus(score);
        request.setBonusTime(new Date());
        request.setRefID(md5(transID + appID));
        request.setReason(reason != null ? decodeReason(reason) : "");
        request.setAppChannelID(appID);
        request.setBusinessSourceID(1);
        request.setBusinessSourceData(appID);

        BonusResultModel result = userApiClient.modifyVipBonus(request);
        if (result == null) {
            return ResponseBuilder.create(ClientCode.FAIL);
        }
        return ResponseBuilder.success();
    }

    private APIResponse<Void> revokeScore(String appID, String transID, String returnTransID,
                                        Long userID, Long mallID, Double score,
                                        Integer scoreEvent, String reason, String other) {
        ModifyVipBonusRevokeRequest request = new ModifyVipBonusRevokeRequest();
        request.setMallID(mallID);
        request.setUserID(userID);
        request.setBonusAction(scoreEvent);
        request.setBonus(score);
        request.setRefID(md5(transID + appID));
        request.setRollBackRefID(md5(returnTransID + appID));
        request.setReason(reason != null ? decodeReason(reason) : "");
        request.setAppChannelID(appID);
        request.setBusinessSourceID(1);
        request.setBusinessSourceData(appID);
        request.setOther(other);

        BonusResultModel result = userApiClient.modifyVipBonusRevoke(request);
        if (result == null) {
            return ResponseBuilder.create(ClientCode.FAIL);
        }
        return ResponseBuilder.success();
    }

    private String decodeReason(String reason) {
        try {
            return URLDecoder.decode(reason, StandardCharsets.UTF_8.name());
        } catch (Exception e) {
            return reason;
        }
    }


    public APIResponse<Void> subtractScoreByOpenUserID(SubtractByOpenUserIDParam param, BasicInfo basicInfo, OpenUserModel ou) {
        return operationScore(basicInfo.getAppID(), param.getTransID(),
                ou.getUserID(), basicInfo.getMallID(), -Math.abs(param.getScore()),
                param.getScoreEvent(), param.getReason());
    }


    public APIResponse<Void> plusScoreByOpenUserID(PlusByOpenUserIDParam param, BasicInfo basicInfo, OpenUserModel ou) {
        return operationScore(basicInfo.getAppID(), param.getTransID(),
                ou.getUserID(), basicInfo.getMallID(), Math.abs(param.getScore()),
                param.getScoreEvent(), param.getReason());
    }

    
    public APIResponse<ConsumeScoreByMobileModel> consumePlusByMobile(Long mallID, PlusConsumeScoreParam param,
                                                                     String apiName, String appID) {
        UserBatchCModel user = getUser(mallID, 2, param.getMobile());
        if (user == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        if (consumeClient == null) {
            return ResponseBuilder.create(ClientCode.ERROR, "消费服务未配置");
        }
        ConsumeRequest request = new ConsumeRequest();
        request.setMallID(mallID);
        request.setTradeNO(param.getTradeNO());
        request.setAmount(param.getAmount());
        request.setShopID(param.getMcShopID() != null ? param.getMcShopID() : 0L);
        request.setShopCode(param.getCrmShopID());
        request.setTradeTime(param.getTradeTime());
        request.setUserID(user.getUserID());
        request.setDeviceID(param.getPosID());
        request.setTradeSerialNo(param.getTradeSerialNo());
        request.setIsComplate(true);
        request.setChannel(2);
        request.setBonusChannel(param.getBonusChannel());
        request.setAppChannelID(appID);
        request.setPayType(param.getPayType() != null ? param.getPayType() : 0);
        request.setBusinessSourceID(1);
        request.setBusinessSourceData(appID);

        ConsumeResultModel result = consumeClient.consume(request);
        if (result == null) {
            return ResponseBuilder.create(ClientCode.FAIL);
        }
        ConsumeScoreByMobileModel data = new ConsumeScoreByMobileModel();
        data.setOperateTime(result.getCreateTime());
        data.setScore(result.getBonus());
        data.setCurScore(result.getCurBonus());
        return ResponseBuilder.success(data);
    }

    
    public APIResponse<ConsumeScoreByCardNoModel> consumePlusByCardNo(Long mallID, PlusConsumeScoreParam param,
                                                                     String apiName, String appID) {
        UserBatchCModel user = getUser(mallID, 3, param.getMallCardNo());
        if (user == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        if (consumeClient == null) {
            return ResponseBuilder.create(ClientCode.ERROR, "消费服务未配置");
        }
        ConsumeRequest request = new ConsumeRequest();
        request.setMallID(mallID);
        request.setTradeNO(param.getTradeNO());
        request.setAmount(param.getAmount());
        request.setShopID(param.getMcShopID() != null ? param.getMcShopID() : 0L);
        request.setShopCode(param.getCrmShopID());
        request.setTradeTime(param.getTradeTime());
        request.setUserID(user.getUserID());
        request.setDeviceID(param.getPosID());
        request.setTradeSerialNo(param.getTradeSerialNo());
        request.setIsComplate(true);
        request.setChannel(2);
        request.setAppChannelID(appID);
        request.setPayType(param.getPayType() != null ? param.getPayType() : 0);
        request.setBusinessSourceID(1);
        request.setBusinessSourceData(appID);

        ConsumeResultModel result = consumeClient.consume(request);
        if (result == null) {
            return ResponseBuilder.create(ClientCode.FAIL);
        }
        ConsumeScoreByCardNoModel data = new ConsumeScoreByCardNoModel();
        data.setOperateTime(result.getCreateTime());
        data.setScore(result.getBonus());
        data.setCurScore(result.getCurBonus());
        return ResponseBuilder.success(data);
    }

    
    public APIResponse<GetScoreRecordModel> getScoreRecords(String appID, Long mallID,
                                                           GetScoreRecordByMobileParam param) {
        if (mallID == null || mallID <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        UserBatchCModel user = getUser(mallID, 2, param.getMobile());
        if (user == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        BonusHistoryRequest request = new BonusHistoryRequest();
        request.setMallID(mallID);
        request.setUserID(user.getUserID());
        request.setPageIndex(param.getPageIndex());
        request.setPageSize(param.getPageSize());

        BonusHistoryModel response = userApiClient.getBonusHistoryList(request);
        if (response == null) {
            return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
        }
        GetScoreRecordModel result = new GetScoreRecordModel();
        result.setCurScore(response.getBonus());
        result.setScoreDetailModel(new ArrayList<>());
        if (response.getBonusHistoryList() != null) {
            for (BonusHistoryItem item : response.getBonusHistoryList()) {
                ScoreDetailModel model = new ScoreDetailModel();
                model.setScoreRecordID(item.getBonusHistoryID());
                model.setScoreType(item.getBonusType());
                model.setScore(item.getBonus());
                model.setScoreTime(item.getBonusTime());
                model.setDesc(item.getDesc());
                result.getScoreDetailModel().add(model);
            }
        }
        return ResponseBuilder.success(result);
    }

    
    public APIResponse<Void> consumeSubtractByMobile(Long mallID, SubtractConsumeScoreParam param,
                                                     String apiName, String appID) {
        UserBatchCModel user = getUser(mallID, 2, param.getMobile());
        if (user == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        BonusPostRequest request = new BonusPostRequest();
        request.setMallID(mallID);
        request.setRefID(param.getTransID());
        request.setShopID(param.getMcShopID() != null ? param.getMcShopID() : 0L);
        request.setShopCode(param.getCrmShopID());
        request.setBonus(-param.getScore());
        request.setBonusTime(param.getSubtractTime());
        request.setUserID(user.getUserID());
        request.setBonusAction(12);
        request.setReason(param.getReason() != null ? decodeReason(param.getReason()) : "");
        request.setAppChannelID(appID);
        request.setBusinessSourceID(1);
        request.setBusinessSourceData(appID);

        BonusResultModel result = userApiClient.modifyVipBonus(request);
        if (result == null) {
            return ResponseBuilder.create(ClientCode.FAIL);
        }
        return ResponseBuilder.success();
    }

    
    public APIResponse<Void> consumeSubtractByMallCardNo(Long mallID, SubtractConsumeScoreParam param,
                                                         String apiName, String appID) {
        UserBatchCModel user = getUser(mallID, 3, param.getMallCardNo());
        if (user == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        BonusPostRequest request = new BonusPostRequest();
        request.setMallID(mallID);
        request.setRefID(param.getTransID());
        request.setShopID(param.getMcShopID() != null ? param.getMcShopID() : 0L);
        request.setShopCode(param.getCrmShopID());
        request.setBonus(-param.getScore());
        request.setBonusTime(param.getSubtractTime());
        request.setUserID(user.getUserID());
        request.setBonusAction(12);
        request.setReason(param.getReason() != null ? decodeReason(param.getReason()) : "");
        request.setAppChannelID(appID);
        request.setBusinessSourceID(1);
        request.setBusinessSourceData(appID);

        BonusResultModel result = userApiClient.modifyVipBonus(request);
        if (result == null) {
            return ResponseBuilder.create(ClientCode.FAIL);
        }
        return ResponseBuilder.success();
    }


    public APIResponse<Void> getDeductScoreCheck(SubtractConsumeScoreCheckParam param, BasicInfo basicInfo) {
        try {
            UserScoreOperation uso = scoreOperationRepository.getByTransIdAndAppId(param.getTransID(), basicInfo.getAppID());
            if (uso == null) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }
            return ResponseBuilder.create(uso.getIsSuccess() ? ClientCode.SUCCESS : ClientCode.FAIL);
        } catch (Exception ex) {
            log.error("getDeductScoreCheck error", ex);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }


    public APIResponse<List<GetDeductScoreRecordModel>> getDeductScoreRecord(GetDeductScoreRecordParam param, BasicInfo basicInfo) {
        try {
            List<UserScoreOperation> record = scoreOperationRepository.findListByAppIdAndShopIdAndIsSucc(
                    basicInfo.getAppID(),
                    param.getMcShopID(),
                    true,
                    ScoreEvent.COST.getValue(),
                    param.getPageIndex() != null ? param.getPageIndex() : 1,
                    param.getPageSize() != null ? param.getPageSize() : 10);
            if (record == null || record.isEmpty()) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }
            List<GetDeductScoreRecordModel> list = new ArrayList<>();
            for (UserScoreOperation x : record) {
                GetDeductScoreRecordModel model = new GetDeductScoreRecordModel();
                model.setTransID(x.getTransID());
                model.setMobile(x.getMobile());
                model.setMallCardNo(x.getCardNo());
                model.setTradeTime(x.getSuccessTime() != null ? java.util.Date.from(x.getSuccessTime().atZone(java.time.ZoneId.systemDefault()).toInstant()) : null);
                model.setScore(x.getScore());
                list.add(model);
            }
            return ResponseBuilder.create(ClientCode.SUCCESS, list);
        } catch (Exception ex) {
            log.error("getDeductScoreRecord error", ex);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    
    public APIResponse<Void> plusScoreByMobile(PlusBonusByMobileParam param, BasicInfo basicInfo) {
        MallCardGetRequest userRequest = new MallCardGetRequest();
        userRequest.setMallID(basicInfo.getMallID());
        userRequest.setMobile(param.getMobile());
        userRequest.setIsCardDegree(false);
        userRequest.setIsRealBonus(false);

        MallCardModel userResponse = userApiClient.getMallCard(userRequest);
        if (userResponse == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        return operationScore(basicInfo.getAppID(), param.getTransID(),
                userResponse.getUid(), basicInfo.getMallID(),
                Math.abs(param.getScore()), param.getScoreEvent(), param.getReason());
    }


    public APIResponse<Void> subtractScoreByMobile(SubtractBonusByMobileParam param, BasicInfo basicInfo) {
        MallCardGetRequest userRequest = new MallCardGetRequest();
        userRequest.setMallID(basicInfo.getMallID());
        userRequest.setMobile(param.getMobile());
        userRequest.setIsCardDegree(false);
        userRequest.setIsRealBonus(false);

        MallCardModel userResponse = userApiClient.getMallCard(userRequest);
        if (userResponse == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        return operationScore(basicInfo.getAppID(), param.getTransID(),
                userResponse.getUid(), basicInfo.getMallID(),
                -Math.abs(param.getScore()), param.getScoreEvent(), param.getReason());
    }


    public APIResponse<Void> revokeScoreByMobile(RevokeBonusByMobileParam param, BasicInfo basicInfo) {
        MallCardGetRequest userRequest = new MallCardGetRequest();
        userRequest.setMallID(basicInfo.getMallID());
        userRequest.setMobile(param.getMobile());
        userRequest.setIsCardDegree(false);
        userRequest.setIsRealBonus(false);

        MallCardModel userResponse = userApiClient.getMallCard(userRequest);
        if (userResponse == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        return revokeScore(basicInfo.getAppID(), param.getTransID(), param.getReturnTransID(),
                userResponse.getUid(), basicInfo.getMallID(),
                param.getScore(), param.getScoreEvent(), param.getReason(), param.getOther());
    }


    public APIResponse<Void> plusScoreByCardNo(PlusBonusByCardNoParam param, BasicInfo basicInfo) {
        MallCardGetRequest userRequest = new MallCardGetRequest();
        userRequest.setMallID(basicInfo.getMallID());
        userRequest.setCardNO(param.getCardNo());
        userRequest.setIsCardDegree(false);
        userRequest.setIsRealBonus(false);

        MallCardModel userResponse = userApiClient.getMallCard(userRequest);
        if (userResponse == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        return operationScore(basicInfo.getAppID(), param.getTransID(),
                userResponse.getUid(), basicInfo.getMallID(),
                Math.abs(param.getScore()), param.getScoreEvent(), param.getReason());
    }


    public APIResponse<Void> subtractScoreByCardNo(SubtractBonusByCardNoParam param, BasicInfo basicInfo) {
        MallCardGetRequest userRequest = new MallCardGetRequest();
        userRequest.setMallID(basicInfo.getMallID());
        userRequest.setCardNO(param.getCardNo());
        userRequest.setIsCardDegree(false);
        userRequest.setIsRealBonus(false);

        MallCardModel userResponse = userApiClient.getMallCard(userRequest);
        if (userResponse == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        return operationScore(basicInfo.getAppID(), param.getTransID(),
                userResponse.getUid(), basicInfo.getMallID(),
                -Math.abs(param.getScore()), param.getScoreEvent(), param.getReason());
    }


    public APIResponse<Void> revokeScoreByCardNo(RevokeBonusByCardNoParam param, BasicInfo basicInfo) {
        MallCardGetRequest userRequest = new MallCardGetRequest();
        userRequest.setMallID(basicInfo.getMallID());
        userRequest.setCardNO(param.getCardNo());
        userRequest.setIsCardDegree(false);
        userRequest.setIsRealBonus(false);

        MallCardModel userResponse = userApiClient.getMallCard(userRequest);
        if (userResponse == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }
        return revokeScore(basicInfo.getAppID(), param.getTransID(), param.getReturnTransID(),
                userResponse.getUid(), basicInfo.getMallID(),
                param.getScore(), param.getScoreEvent(), param.getReason(), param.getOther());
    }

    // =================================================================================
    // 会员高级信息接口 (对应 C# AdvancedInfoController)
    // =================================================================================

    /**
     * 通过Token获取会员信息接口
     * 对应 C# AdvancedInfoController.GetMemberByToken
     */
    
    public ResultVO<GetMemberByTokenModel> getMemberByToken(GetMemberByTokenParam param) {
        ResultVO<GetMemberByTokenModel> result = new ResultVO<>();
        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.code = ClientCode.BASIC_INFO_IS_NULL.getCode();
            result.msg = ClientCode.BASIC_INFO_IS_NULL.getDescription();
            return result;
        }
        // 检查UserToken的正确性
        APIResponse<CheckTokenModel> checkResult = authService.checkToken(param.getUserToken());
        if (checkResult.getCode() != ClientCode.SUCCESS.getCode()) {
            result.code = checkResult.getCode();
            result.msg = checkResult.getMessage();
            return result;
        }
        // 查询用户是否存在
        OpenUserModel ou = oauthService.getOpenUser(checkResult.getData().getUserID(),
                basicInfo.getProjectID(), basicInfo.getDevID()).join();
        if (ou == null) {
            result.code = ClientCode.DATA_IS_NULL.getCode();
            result.msg = ClientCode.DATA_IS_NULL.getDescription() + "，用户数据不存在";
            return result;
        }
        // 获取用户信息
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), checkResult.getData().getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            return toVO(UserTools.resetMemberAPICode(
                    resUser.code == null ? 0 : resUser.code, resUser.msg));
        }
        // 重置会员异步开卡状态
        result = toVO(UserTools.resetAsyncCreateCardState(
                resUser.data.getSyncState() == null ? 0 : resUser.data.getSyncState(),
                resUser.data.getSyncState() == null ? "" : resUser.data.getSyncState().toString()));
        GetMemberByTokenModel data = new GetMemberByTokenModel();
        result.data = data;
        data.setOpenUserID(ou.getOpenUserID());
        data.setNickName(resUser.data.getNickName());
        data.setAvatar(UserTools.generateAnExtranetAvatarAddress(resUser.data.getAvatar()));
        data.setMobile(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                basicInfo.getDisableOutputMobile(), resUser.data.getMobile()));
        data.setInternationalMobileCode(CommonService.getInternationalMobileCode(resUser.data.getMobile()));
        data.setUserToken(param.getUserToken());
        data.setWxOpenID(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                basicInfo.getDisableOutputWXID(), resUser.data.getWxOpenID()));
        data.setMallCardNo(resUser.data.getCardNo());
        data.setMallCardName(resUser.data.getCardTitle());
        data.setThirdPartyCardID(resUser.data.getThirdCardID());
        data.setThirdPartyCardNo(resUser.data.getCardNo());
        data.setScore(resUser.data.getBonus());
        data.setExpires(checkResult.getData().getEndTime());
        data.setMallCardTypeID(resUser.data.getCardTypeID());
        data.setUserName(resUser.data.getUserName());
        data.setGender(resUser.data.getGender() != null ? resUser.data.getGender() : 0);
        data.setAge(resUser.data.getAge());
        data.setBirthday(fmtBirthday(resUser.data.getBirthday()));
        data.setUserCreateTime(resUser.data.getUserCreateTime());
        data.setMallCardApplyTime(resUser.data.getMallCardApplyTime());
        data.setSourceMallID(resUser.data.getSourceMallID());
        return result;
    }

    /**
     * 通过会员卡号获取会员信息接口
     * 对应 C# AdvancedInfoController.GetMemberByMallCardNo
     */
    
    public ResultVO<GetMemberByCardNoModel> getMemberByMallCardNo(GetMemberByCardNoParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return vo(ClientCode.BASIC_INFO_IS_NULL);
        }
        UserBatchCModel user = getUser(basicInfo.getMallID(), 3, param.getMallCardNo());
        if (user == null) {
            return vo(ClientCode.USER_IS_NULL);
        }
        // 查询用户是否存在
        OpenUserModel ou = oauthService.getOpenUser(user.getUserID(),
                basicInfo.getProjectID(), basicInfo.getDevID()).join();
        // 获取用户信息
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), user.getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            return switchResUserCode(resUser.code);
        }
        ResultVO<GetMemberByCardNoModel> syncErr = checkSyncState(resUser.data.getSyncState());
        if (syncErr != null) {
            return syncErr;
        }
        ResultVO<GetMemberByCardNoModel> result = vo(ClientCode.SUCCESS);
        result.data = new GetMemberByCardNoModel();
        result.data.setOpenUserID(ou != null ? ou.getOpenUserID() : "");
        fillMemberModel(result.data, resUser.data, basicInfo);
        result.data.setMallCardCode(resUser.data.getCardCode());
        return result;
    }

    /**
     * 通过手机号获取会员信息接口
     * 对应 C# AdvancedInfoController.GetMemberByMobile
     */
    
    public ResultVO<GetMemberByMobileModel> getMemberByMobile(GetMemberByMobileParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return vo(ClientCode.BASIC_INFO_IS_NULL);
        }
        UserBatchCModel user = getUser(basicInfo.getMallID(), 2, param.getMobile());
        if (user == null) {
            return vo(ClientCode.USER_IS_NULL);
        }
        OpenUserModel ou = oauthService.getOpenUser(user.getUserID(),
                basicInfo.getProjectID(), basicInfo.getDevID()).join();
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequestRealBonus(basicInfo.getMallID(), user.getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            return switchResUserCode(resUser.code);
        }
        ResultVO<GetMemberByMobileModel> syncErr = checkSyncState(resUser.data.getSyncState());
        if (syncErr != null) {
            return syncErr;
        }
        ResultVO<GetMemberByMobileModel> result = vo(ClientCode.SUCCESS);
        result.data = new GetMemberByMobileModel();
        result.data.setOpenUserID(ou != null ? ou.getOpenUserID() : "");
        fillMemberModel(result.data, resUser.data, basicInfo);
        result.data.setMallCardCode(resUser.data.getCardCode());
        return result;
    }

    /**
     * 通过OpenUserID获取会员信息接口
     * 对应 C# AdvancedInfoController.GetGetMemberByOpenUserID
     */
    
    public ResultVO<GetGetMemberByOpenUserIDModel> getMemberByOpenUserID(GetGetMemberByOpenUserIDParam param) {
        ResultVO<GetGetMemberByOpenUserIDModel> result = new ResultVO<>();
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.code = ClientCode.BASIC_INFO_IS_NULL.getCode();
            result.msg = ClientCode.BASIC_INFO_IS_NULL.getDescription();
            return result;
        }
        // 查询用户是否存在
        OpenUserModel ou = oauthService.getOpenUserByOpenUserID(param.getOpenUserID()).join();
        if (ou == null) {
            result.code = ClientCode.DATA_IS_NULL.getCode();
            result.msg = ClientCode.DATA_IS_NULL.getDescription() + "，用户数据不存在";
            return result;
        }
        // 获取用户信息
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), ou.getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            return toVO(UserTools.resetMemberAPICode(
                    resUser.code == null ? 0 : resUser.code, resUser.msg));
        }
        result = toVO(UserTools.resetAsyncCreateCardState(
                resUser.data.getSyncState() == null ? 0 : resUser.data.getSyncState(),
                resUser.data.getSyncState() == null ? "" : resUser.data.getSyncState().toString()));
        result.data = new GetGetMemberByOpenUserIDModel();
        result.data.setOpenUserID(ou.getOpenUserID());
        fillMemberModel(result.data, resUser.data, basicInfo);
        return result;
    }

    /**
     * 根据会员ID更新会员状态
     * 对应 C# AdvancedInfoController.UpdateStatusByThirdPartyCardID
     */
    
    public ResultVO<Void> updateStatusByThirdPartyCardID(UpdateMemberStatusParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            ChangeMallCardStatusRequest request = new ChangeMallCardStatusRequest();
            request.setMallID(basicInfo.getMallID());
            request.setRefID(param.getThirdPartyCardID());
            request.setStatus(param.getMallCardStatus());
            ResultVO<Void> changeStatusRes = userApi.changeMallCardStatus(request);
            if (changeStatusRes.code != null && changeStatusRes.code == 403) {
                return vo(ClientCode.NOT_MEMBER);
            }
            if (changeStatusRes.code == null || changeStatusRes.code != ClientCode.SUCCESS.getCode()) {
                return vo(ClientCode.FAIL);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("updateStatusByThirdPartyCardID error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 根据会员ID更新会员信息
     * 对应 C# AdvancedInfoController.UpdateByThirdPartyCardID
     */
    
    public ResultVO<Void> updateMemberInfoByThirdPartyCardID(UpdateMemberInfoParam param) {
        try {
            Map<String, String> dict = param.getUpdateDic();
            Map<String, String> dict1 = new HashMap<>();
            double bonus = 0;
            for (String key : dict.keySet()) {
                if (key.equals("VipGrade")) {
                    if (dict.get("VipGrade") == null || dict.get("VipGrade").trim().isEmpty()) {
                        return vo(ClientCode.PARAMS_ERROR);
                    }
                    dict1.put("VipGrade", urlDecode(dict.get("VipGrade")));
                }
                if (key.equals("Bonus")) {
                    try {
                        bonus = Double.parseDouble(dict.get("Bonus"));
                        dict1.put("Bonus", dict.get("Bonus"));
                    } catch (Exception e) {
                        return vo(ClientCode.PARAMS_ERROR);
                    }
                }
                if (key.equals("ThirdPartyCardID")) {
                    if (dict.get("ThirdPartyCardID") == null || dict.get("ThirdPartyCardID").trim().isEmpty()) {
                        return vo(ClientCode.PARAMS_ERROR);
                    }
                    dict1.put("RefID", dict.get("ThirdPartyCardID"));
                }
                if (key.equals("ThirdPartyCardNo")) {
                    if (dict.get("ThirdPartyCardNo") == null || dict.get("ThirdPartyCardNo").trim().isEmpty()) {
                        return vo(ClientCode.PARAMS_ERROR);
                    }
                    dict1.put("CardNO", dict.get("ThirdPartyCardNo"));
                }
            }
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            UpdateMallCardRequest request = new UpdateMallCardRequest();
            request.setMallID(basicInfo.getMallID());
            request.setRefID_get(param.getThirdPartyCardID());
            request.setUpdateDic(dict1);
            ResultVO<Void> response = userApi.updateMallCard(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("updateMemberInfoByThirdPartyCardID error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 会员等级变更通知接口
     * 对应 C# AdvancedInfoController.UpdateGradeInform
     */
    
    public ResultVO<Void> updateGradeInform(UpdateGradeInformParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            MallCardUpGradeMQRequest request = new MallCardUpGradeMQRequest();
            request.setMallID(basicInfo.getMallID());
            request.setRefID_get(param.getThirdPartyCardID());
            request.setBeforeGradeID(urlDecode(param.getBeforeCardCode()));
            request.setAfterGradeID(urlDecode(param.getAfterCardCode()));
            request.setGradeType(param.getChangeType());
            request.setGradeChangeTime(param.getChangeTime());
            request.setDesc(urlDecode(param.getRemark()));
            request.setGradeChangeRuleID(param.getGradeChangeRuleID());
            request.setGradeChangeType(param.getGradeChangeType());
            request.setGradeChangeID(param.getGradeChangeID());
            request.setTriggerMallID(param.getTriggerMallID());
            request.setIsMessageSwitch(param.getIsMessageSwitch());
            request.setSendTime(param.getSendTime());
            request.setBusinessName(urlDecode(param.getBusinessName()));
            request.setBusinessParameter(urlDecode(param.getBusinessParameter()));
            request.setBusinessType(param.getBusinessType());

            ResultVO<Void> response = userApi.mallCardUpGradeMQ(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("updateGradeInform error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 通过会员卡号或手机号变更会员等级
     * 对应 C# AdvancedInfoController.UpdateByMallCardNoOrMobile
     */
    
    public ResultVO<Void> updateMemberGrade(UpdateMemberGradeInfoParam param) {
        try {
            Map<String, String> dict = new HashMap<>();
            if (param.getCardCode() != null && !param.getCardCode().trim().isEmpty()) {
                dict.put("VipGrade", urlDecode(param.getCardCode()));
            }
            if (param.getMallCardTypeID() != null && param.getMallCardTypeID() > 0) {
                dict.put("MemberCardConfigID", String.valueOf(param.getMallCardTypeID()));
            }
            dict.put("BusinessType", "5");
            dict.put("BusinessName", "开放平台");
            dict.put("BusinessParameter", urlDecode(param.getBusinessParameter()));
            dict.put("GraderecordRemark", urlDecode(param.getRemark()));

            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            UpdateMallCardRequest request = new UpdateMallCardRequest();
            request.setMallID(basicInfo.getMallID());
            request.setMobile(param.getMobile());
            request.setCardNO_get(param.getMallCardNo());
            request.setUpdateDic(dict);
            request.setUpdator(basicInfo.getAppID());
            request.setUpdterID(0);
            request.setDesc(urlDecode(param.getRemark()));

            ResultVO<Void> response = userApi.updateMallCard(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("updateMemberGrade error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 判断是否本应用引导开卡
     * 对应 C# AdvancedInfoController.CheckIsDevTrans
     */
    
    public ResultVO<CheckIsDevTransModel> checkIsDevTrans(CheckIsDevTransParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return vo(ClientCode.BASIC_INFO_IS_NULL);
        }
        UserBatchCModel user = null;
        if (param.getMallCardNo() != null && !param.getMallCardNo().trim().isEmpty()) {
            user = getUser(basicInfo.getMallID(), 3, param.getMallCardNo());
        } else if (param.getMobile() != null && !param.getMobile().trim().isEmpty()) {
            user = getUser(basicInfo.getMallID(), 2, param.getMobile());
        }
        if (user == null) {
            return vo(ClientCode.USER_IS_NULL);
        }
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), user.getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            return switchResUserCode(resUser.code);
        }
        if (resUser.data.getSyncState() == null
                || resUser.data.getSyncState() != SyncState.SUCCESS.getValue()) {
            return vo(ClientCode.NOT_MEMBER);
        }
        ResultVO<CheckIsDevTransModel> result = vo(ClientCode.SUCCESS);
        result.data = new CheckIsDevTransModel();
        result.data.setMembIsDevTrans(false);
        if (resUser.data.getBusinessSourceID() != null && resUser.data.getBusinessSourceID() == 1
                && resUser.data.getBusinessSourceData() != null
                && resUser.data.getBusinessSourceData().toString().equals(basicInfo.getAppID())) {
            result.data.setMembIsDevTrans(true);
        }
        return result;
    }

    /**
     * 通过微信OpenID获取会员信息接口
     * 对应 C# AdvancedInfoController.GetMemberByWXOpenID
     */
    
    public ResultVO<GetMemberByWXOpenIDModel> getMemberByWXOpenID(GetMemberByWXOpenIDParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return vo(ClientCode.BASIC_INFO_IS_NULL);
        }
        UserBatchCModel user = getUser(basicInfo.getMallID(), 6, param.getWXOpenID());
        if (user == null) {
            return vo(ClientCode.USER_IS_NULL);
        }
        OpenUserModel ou = oauthService.getOpenUser(user.getUserID(),
                basicInfo.getProjectID(), basicInfo.getDevID()).join();
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), user.getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            return switchResUserCode(resUser.code);
        }
        ResultVO<GetMemberByWXOpenIDModel> syncErr = checkSyncState(resUser.data.getSyncState());
        if (syncErr != null) {
            return syncErr;
        }
        ResultVO<GetMemberByWXOpenIDModel> result = vo(ClientCode.SUCCESS);
        result.data = new GetMemberByWXOpenIDModel();
        result.data.setOpenUserID(ou != null ? ou.getOpenUserID() : "");
        fillMemberModel(result.data, resUser.data, basicInfo);
        return result;
    }

    /**
     * 通过支付宝ID获取会员信息接口
     * 对应 C# AdvancedInfoController.GetMemberByAliUserID
     */
    
    public ResultVO<GetMemberByAliUserIDModel> getMemberByAliUserID(GetMemberByAliUserIDParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return vo(ClientCode.BASIC_INFO_IS_NULL);
        }
        UserBatchCModel user = getUser(basicInfo.getMallID(), 5, param.getAliUserID());
        if (user == null) {
            return vo(ClientCode.USER_IS_NULL);
        }
        OpenUserModel ou = oauthService.getOpenUser(user.getUserID(),
                basicInfo.getProjectID(), basicInfo.getDevID()).join();
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), user.getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            return switchResUserCode(resUser.code);
        }
        ResultVO<GetMemberByAliUserIDModel> syncErr = checkSyncState(resUser.data.getSyncState());
        if (syncErr != null) {
            return syncErr;
        }
        ResultVO<GetMemberByAliUserIDModel> result = vo(ClientCode.SUCCESS);
        result.data = new GetMemberByAliUserIDModel();
        result.data.setOpenUserID(ou != null ? ou.getOpenUserID() : "");
        fillMemberModel(result.data, resUser.data, basicInfo);
        return result;
    }

    /**
     * 线下系统会员信息变更通知接口
     * 对应 C# AdvancedInfoController.UpdateNotice
     */
    
    public ResultVO<Void> updateNotice(UpdateNoticeParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            MemberNoticeRequest request = new MemberNoticeRequest();
            request.setMallID(basicInfo.getMallID());
            request.setRefID(param.getThirdPartyCardID());
            request.setMobile(param.getMobile());

            ResultVO<Void> response = userApi.memberNotice(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("updateNotice error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 通过手机号获取用户资料接口
     * 对应 C# AdvancedInfoController.GetMemberInfoByMobile
     */
    
    public ResultVO<GetMemberInfoByMobileModel> getMemberInfoByMobile(GetMemberInfoByMobileParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return vo(ClientCode.BASIC_INFO_IS_NULL);
        }
        UserBatchCModel user = getUser(basicInfo.getMallID(), 2, param.getMobile());
        if (user == null) {
            return vo(ClientCode.USER_IS_NULL);
        }
        OpenUserModel ou = oauthService.getOpenUser(user.getUserID(),
                basicInfo.getProjectID(), basicInfo.getDevID()).join();
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), user.getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            return switchResUserCode(resUser.code);
        }
        ResultVO<GetMemberInfoByMobileModel> syncErr = checkSyncState(resUser.data.getSyncState());
        if (syncErr != null) {
            return syncErr;
        }
        ResultVO<GetMemberInfoByMobileModel> result = vo(ClientCode.SUCCESS);
        GetMemberInfoByMobileModel data = new GetMemberInfoByMobileModel();
        result.data = data;
        data.setOpenUserID(ou != null ? ou.getOpenUserID() : "");
        fillMemberModel(data, resUser.data, basicInfo);
        // 新增字段
        data.setIdNum(resUser.data.getIdNum());
        data.setEmail(resUser.data.getEmail());
        data.setEducation(resUser.data.getEducation());
        data.setMarital(resUser.data.getMarital());
        data.setHasChildren(resUser.data.getHasChildren());
        data.setChildrenCount(resUser.data.getChildrenCount());
        data.setProvincialAreas(resUser.data.getProvincialAreas());
        data.setAddress(resUser.data.getAddress());
        data.setBusiness(resUser.data.getBusiness());
        data.setIncome(resUser.data.getIncome());
        data.setConveyance(resUser.data.getConveyance());
        data.setWechat(resUser.data.getWechat());
        data.setReference(resUser.data.getReference());
        data.setHobbyList(resUser.data.getHobbyList());
        data.setThirdCardNo(resUser.data.getThirdCardNo());
        data.setIsPostal(resUser.data.getIsPostal());
        data.setFocusInfoList(resUser.data.getFocusInfoList());
        data.setAcceptInfoTypeList(resUser.data.getAcceptInfoTypeList());
        data.setShoppingInterestList(resUser.data.getShoppingInterestList());
        data.setActiveInterestList(resUser.data.getActiveInterestList());
        data.setCarNO(resUser.data.getCarNO());
        data.setInviteCode(resUser.data.getInviteCode());
        data.setRemark1(resUser.data.getRemark1());
        data.setRemark2(resUser.data.getRemark2());
        data.setRemark3(resUser.data.getRemark3());
        data.setRemark4(resUser.data.getRemark4());
        data.setRemark5(resUser.data.getRemark5());
        data.setRemark6(resUser.data.getRemark6());
        data.setRemark7(resUser.data.getRemark7());
        data.setRemark8(resUser.data.getRemark8());
        data.setRemark9(resUser.data.getRemark9());
        data.setRemark10(resUser.data.getRemark10());
        data.setRemark11(resUser.data.getRemark11());
        data.setRemark12(resUser.data.getRemark12());
        data.setRemark13(resUser.data.getRemark13());
        data.setRemark14(resUser.data.getRemark14());
        data.setRemark15(resUser.data.getRemark15());
        data.setRemark16(resUser.data.getRemark16());
        data.setRemark17(resUser.data.getRemark17());
        data.setRemark18(resUser.data.getRemark18());
        data.setRemark19(resUser.data.getRemark19());
        data.setRemark20(resUser.data.getRemark20());
        return result;
    }

    /**
     * 根据手机号更新会员信息
     * 对应 C# AdvancedInfoController.UpdateByMobile
     */
    
    public ResultVO<Void> updateMemberInfoByMobile(UpdateMemberInfoByMobileParam param) {
        try {
            param.setUserInfo(urlDecode(param.getUserInfo()));
            String noFields = CommonService.getNoneContainsField(param.getUserInfo());
            if (noFields != null && !noFields.trim().isEmpty()) {
                return vo(ClientCode.PARAMS_ERROR, "UserInfo不包含这些字段的定义：" + noFields);
            }
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            UserBatchCModel user = getUser(basicInfo.getMallID(), 2, param.getMobile());
            if (user == null) {
                return vo(ClientCode.USER_IS_NULL);
            }
            UserPostRequestV2 request = new UserPostRequestV2();
            UserPostCModel postCModel = new UserPostCModel();
            postCModel.setMallID(basicInfo.getMallID());
            postCModel.setId(user.getUserID());
            request.setUserPostCModel(postCModel);
            request.setUserInfo(param.getUserInfo());
            request.setModifySource(3);

            ResultVO<Void> response = userApi.postUser(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("updateMemberInfoByMobile error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 根据第三方CRM关联ID/手机号 更新会员手机号
     * 对应 C# AdvancedInfoController.ChangeOnlineUserMobile
     */
    
    public ResultVO<Void> changeOnlineUserMobile(ChangeOnlineUserMobileParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            ChangeOnlineUserMobileRequest request = new ChangeOnlineUserMobileRequest();
            request.setMobile(param.getMobile());
            request.setMallID(basicInfo.getMallID());
            request.setOldMobile(param.getOldMobile());
            request.setRefID(urlDecode(param.getRefID()));
            request.setRemark(urlDecode(param.getRemark()));
            request.setUpdatorID(param.getUpdatorID());
            request.setUpdator(urlDecode(param.getUpdator()));

            ResultVO<Void> response = userApi.changeOnlineUserMobile(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("changeOnlineUserMobile error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 会员注册
     * 对应 C# AdvancedInfoController.RegisterMember
     */
    
    public ResultVO<Void> registerMember(RegisterMemberParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            AddMallCardMQRequest request = new AddMallCardMQRequest();
            request.setMobile(param.getMobile());
            request.setMallID(basicInfo.getMallID());
            request.setCardNo(param.getCardNo());
            request.setCode(param.getCardTypeId());
            request.setCardTitle(urlDecode(param.getCardTypeTitle()));
            request.setCreateTime(param.getCreateTime());

            ResultVO<Void> response = userApi.addMallCardMQ(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("registerMember error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 修改用户资料
     * 对应 C# AdvancedInfoController.UpdateUserInfo
     */
    
    public ResultVO<Void> updateUserInfo(UpdateUserInfoParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            ChangeUserInfoMQRequest request = new ChangeUserInfoMQRequest();
            request.setRefID(param.getRefID());
            request.setMobile(param.getMobile());
            request.setMallID(basicInfo.getMallID());
            request.setUserName(urlDecode(param.getUserName()));
            request.setGender(param.getGender());
            request.setAge(param.getAge());
            request.setBirthday(param.getBirthday());
            request.setEmail(param.getEmail());
            request.setEducation(param.getEducation());
            request.setMarital(param.getMarital());
            request.setHasChildren(param.getHasChildren());
            request.setProvincialAreas(urlDecode(param.getProvincialAreas()));
            request.setAddress(urlDecode(param.getAddress()));
            request.setBusiness(urlDecode(param.getBusiness()));
            request.setIncome(param.getIncome());
            request.setConveyance(param.getConveyance());
            request.setWechat(urlDecode(param.getWechat()));
            request.setReference(urlDecode(param.getReference()));
            request.setInviteCode(urlDecode(param.getInviteCode()));
            request.setHobbyList(param.getHobbyList());
            request.setThirdCardNo(urlDecode(param.getThirdCardNo()));
            request.setIsPostal(param.getIsPostal());
            request.setCarNO(urlDecode(param.getCarNO()));
            request.setIdNum(param.getIdNum());
            request.setCredentialsType(param.getCredentialsType());
            request.setCredentials(urlDecode(param.getCredentials()));
            request.setChildrenBirthday1(param.getChildrenBirthday1());
            request.setChildrenBirthday2(param.getChildrenBirthday2());
            request.setChildrenBirthday3(param.getChildrenBirthday3());
            request.setChildrenCount(param.getChildrenCount());
            request.setFocusInfoList(param.getFocusInfoList());
            request.setAcceptInfoTypeList(param.getAcceptInfoTypeList());
            request.setShoppingInterestList(param.getShoppingInterestList());
            request.setActiveInterestList(param.getActiveInterestList());
            request.setRemark1(urlDecode(param.getRemark1()));
            request.setRemark2(urlDecode(param.getRemark2()));
            request.setRemark3(urlDecode(param.getRemark3()));
            request.setRemark4(urlDecode(param.getRemark4()));
            request.setRemark5(urlDecode(param.getRemark5()));
            request.setRemark6(urlDecode(param.getRemark6()));
            request.setRemark7(urlDecode(param.getRemark7()));
            request.setRemark8(urlDecode(param.getRemark8()));
            request.setRemark9(urlDecode(param.getRemark9()));
            request.setRemark10(urlDecode(param.getRemark10()));
            request.setRemark11(urlDecode(param.getRemark11()));
            request.setRemark12(urlDecode(param.getRemark12()));
            request.setRemark13(urlDecode(param.getRemark13()));
            request.setRemark14(urlDecode(param.getRemark14()));
            request.setRemark15(urlDecode(param.getRemark15()));
            request.setRemark16(urlDecode(param.getRemark16()));
            request.setRemark17(urlDecode(param.getRemark17()));
            request.setRemark18(urlDecode(param.getRemark18()));
            request.setRemark19(urlDecode(param.getRemark19()));
            request.setRemark20(urlDecode(param.getRemark20()));

            ResultVO<Void> response = userApi.changeUserInfoMQ(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("updateUserInfo error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 修改用户状态
     * 对应 C# AdvancedInfoController.ChangeUserStatus
     */
    
    public ResultVO<Void> changeUserStatus(ChangeUserStatusParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            ChangeUserStatusMQRequest request = new ChangeUserStatusMQRequest();
            request.setRefID(param.getRefID());
            request.setMobile(param.getMobile());
            request.setMallID(basicInfo.getMallID());
            request.setStatus(param.getStatus());
            request.setUpdator(urlDecode(param.getUpdator()));
            request.setUpdatorID(param.getUpdatorID());

            ResultVO<Void> response = userApi.changeUserStatusMQ(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("changeUserStatus error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 修改会员状态
     * 对应 C# AdvancedInfoController.ChangeMallCardStatus
     */
    
    public ResultVO<Void> changeMallCardStatus(ChangeMallCardStatusParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            ChangeMallCardStatusMQRequest request = new ChangeMallCardStatusMQRequest();
            request.setRefID(param.getRefID());
            request.setMobile(param.getMobile());
            request.setCardNo(param.getCardNo());
            request.setMallID(basicInfo.getMallID());
            request.setStatus(param.getStatus());
            request.setRemark(urlDecode(param.getRemark()));

            ResultVO<Void> response = userApi.changeMallCardStatusMQ(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("changeMallCardStatus error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 手机号变更
     * 对应 C# AdvancedInfoController.ChangeMobile
     */
    
    public ResultVO<Void> changeUserMobile(ChangeOnlineUserMobileParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            ChangeUserMobileMQRequest request = new ChangeUserMobileMQRequest();
            request.setRefID(param.getRefID());
            request.setMobile(param.getMobile());
            request.setOldMobile(param.getOldMobile());
            request.setMallID(basicInfo.getMallID());
            request.setRemark(urlDecode(param.getRemark()));
            request.setUpdator(urlDecode(param.getUpdator()));
            request.setUpdatorID(param.getUpdatorID());

            ResultVO<Void> response = userApi.changeUserMobileMQ(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("changeUserMobile error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 修改用户风险类型（修改用户黑白名单）
     * 对应 C# AdvancedInfoController.ChangeUserRisk
     */
    
    public ResultVO<Void> changeUserRisk(ChangeUserRiskParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            UserRiskMQRequest request = new UserRiskMQRequest();
            request.setRefID(param.getRefID());
            request.setMobile(param.getMobile());
            request.setMallID(basicInfo.getMallID());
            request.setRiskType(param.getRiskType());

            ResultVO<Void> response = userApi.userRiskMQ(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("changeUserRisk error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    /**
     * 会员保级事件
     * 对应 C# AdvancedInfoController.MallCardGradeRetain
     */
    
    public ResultVO<Void> mallCardGradeRetain(MallCardGradeRetainParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return vo(ClientCode.BASIC_INFO_IS_NULL);
            }
            MallCardGradeRetainRequest request = new MallCardGradeRetainRequest();
            request.setMallID(basicInfo.getMallID());
            request.setRefID(param.getRefID());
            request.setCurCardCode(param.getCurCardCode());
            request.setCurCardTitle(urlDecode(param.getCurCardTitle()));
            request.setTargetCardCode(param.getTargetCardCode());
            request.setTargetCardTitle(urlDecode(param.getTargetCardTitle()));
            request.setExecutionTime(param.getExecutionTime());
            request.setRemark(urlDecode(param.getRemark()));
            request.setIsMessageSwitch(param.getIsMessageSwitch());
            request.setSendTime(param.getSendTime());

            ResultVO<Void> response = userApi.mallCardGradeRetain(request);
            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return new ResultVO<>(response.code == null ? 0 : response.code, response.msg);
            }
            return vo(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("mallCardGradeRetain error", ex);
            return vo(ClientCode.ERROR);
        }
    }

    // =================================================================================
    // 基础信息获取 (从 BaseController 上下文获取)
    // =================================================================================

    /**
     * 获取基础信息（对应 C# BaseController.GetBasicInfo()）
     */
    private BasicInfo getBasicInfo() {
        try {
            var basicInfoStr = (String) com.jd.mallcoo.trace.utility.MyThreadLocalHelper.get("BasicInfo");
            if (basicInfoStr == null || basicInfoStr.isEmpty()) {
                return null;
            }
            return com.jd.mallcoo.framework.utils.JsonUtil.parseObject(basicInfoStr, BasicInfo.class);
        } catch (Exception e) {
            log.error("获取BasicInfo失败", e);
            return null;
        }
    }

    // =================================================================================
    // 字段填充辅助 (GetMemberBy* 通用字段)
    // =================================================================================

    /**
     * 填充会员信息通用字段（对应 C# 各 GetMemberBy* 方法中的字段赋值）
     * 注：调用方需先设置 OpenUserID（因不同方法 OpenUserID 取值不同）
     */
    private void fillMemberModel(MemberInfoFields target, UserCModelForOpen src, BasicInfo basicInfo) {
        target.setNickName(src.getNickName());
        target.setAvatar(UserTools.generateAnExtranetAvatarAddress(src.getAvatar()));
        target.setMobile(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                basicInfo.getDisableOutputMobile(), src.getMobile()));
        target.setInternationalMobileCode(CommonService.getInternationalMobileCode(src.getMobile()));
        target.setWxOpenID(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                basicInfo.getDisableOutputWXID(), src.getWxOpenID()));
        target.setMallCardNo(src.getCardNo());
        target.setMallCardName(src.getCardTitle());
        target.setThirdPartyCardID(src.getThirdCardID());
        target.setThirdPartyCardNo(src.getCardNo());
        target.setScore(src.getBonus());
        target.setMallCardTypeID(src.getCardTypeID());
        target.setUserName(src.getUserName());
        target.setGender(src.getGender() != null ? src.getGender() : 0);
        target.setAge(src.getAge());
        target.setBirthday(fmtBirthday(src.getBirthday()));
        target.setUserCreateTime(src.getUserCreateTime());
        target.setMallCardApplyTime(src.getMallCardApplyTime());
        target.setSourceMallID(src.getSourceMallID());
    }

    // =================================================================================
    // 基础用户信息接口 (对应 C# BaseInfoController)
    // =================================================================================

    /**
     * 中国大陆手机号校验（对应 C# Mc.Util.Verifyer.IsMobile）
     */
    private static final Pattern MOBILE_PATTERN = Pattern.compile("^1[3-9]\\d{9}$");

    private static boolean isMobile(String mobile) {
        return mobile != null && MOBILE_PATTERN.matcher(mobile).matches();
    }

    /**
     * 填充基础用户信息通用字段（对应 C# BaseInfoController 各 GetUserBy* 方法中的字段赋值）
     * 注：OpenUserID/UserToken/Expires 由调用方按方法差异自行设置
     */
    private void fillUserModel(Object target, UserCModelForOpen src, BasicInfo basicInfo,
                               String openUserID, String userToken, Long expires) {
        if (target instanceof GetUserByTokenModel) {
            GetUserByTokenModel m = (GetUserByTokenModel) target;
            m.setOpenUserID(openUserID);
            m.setNickName(src.getNickName());
            m.setAvatar(UserTools.generateAnExtranetAvatarAddress(src.getAvatar()));
            m.setMobile(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                    basicInfo.getDisableOutputMobile(), src.getMobile()));
            m.setInternationalMobileCode(CommonService.getInternationalMobileCode(src.getMobile()));
            m.setUserToken(userToken);
            m.setWxOpenID(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                    basicInfo.getDisableOutputWXID(), src.getWxOpenID()));
            m.setExpires(expires);
            m.setUserName(src.getUserName());
            m.setGender(src.getGender() != null ? src.getGender() : 0);
            m.setAge(src.getAge());
            m.setBirthday(fmtBirthday(src.getBirthday()));
            m.setUserCreateTime(src.getUserCreateTime());
        } else if (target instanceof GetUserByOpenUserIDModel) {
            GetUserByOpenUserIDModel m = (GetUserByOpenUserIDModel) target;
            m.setOpenUserID(openUserID);
            m.setNickName(src.getNickName());
            m.setAvatar(UserTools.generateAnExtranetAvatarAddress(src.getAvatar()));
            m.setMobile(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                    basicInfo.getDisableOutputMobile(), src.getMobile()));
            m.setInternationalMobileCode(CommonService.getInternationalMobileCode(src.getMobile()));
            m.setWxOpenID(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                    basicInfo.getDisableOutputWXID(), src.getWxOpenID()));
            m.setUserName(src.getUserName());
            m.setGender(src.getGender() != null ? src.getGender() : 0);
            m.setAge(src.getAge());
            m.setBirthday(fmtBirthday(src.getBirthday()));
            m.setUserCreateTime(src.getUserCreateTime());
        } else if (target instanceof GetUserByWXOpenIDModel) {
            GetUserByWXOpenIDModel m = (GetUserByWXOpenIDModel) target;
            m.setOpenUserID(openUserID);
            m.setNickName(src.getNickName());
            m.setAvatar(UserTools.generateAnExtranetAvatarAddress(src.getAvatar()));
            m.setMobile(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                    basicInfo.getDisableOutputMobile(), src.getMobile()));
            m.setInternationalMobileCode(CommonService.getInternationalMobileCode(src.getMobile()));
            m.setWxOpenID(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                    basicInfo.getDisableOutputWXID(), src.getWxOpenID()));
            m.setUserName(src.getUserName());
            m.setGender(src.getGender() != null ? src.getGender() : 0);
            m.setAge(src.getAge());
            m.setBirthday(fmtBirthday(src.getBirthday()));
            m.setUserCreateTime(src.getUserCreateTime());
        } else if (target instanceof GetUserByAliUserIDModel) {
            GetUserByAliUserIDModel m = (GetUserByAliUserIDModel) target;
            m.setOpenUserID(openUserID);
            m.setNickName(src.getNickName());
            m.setAvatar(UserTools.generateAnExtranetAvatarAddress(src.getAvatar()));
            m.setMobile(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                    basicInfo.getDisableOutputMobile(), src.getMobile()));
            m.setInternationalMobileCode(CommonService.getInternationalMobileCode(src.getMobile()));
            m.setWxOpenID(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                    basicInfo.getDisableOutputWXID(), src.getWxOpenID()));
            m.setUserName(src.getUserName());
            m.setGender(src.getGender() != null ? src.getGender() : 0);
            m.setAge(src.getAge());
            m.setBirthday(fmtBirthday(src.getBirthday()));
        }
    }

    /**
     * 获取用户信息接口[通过token]
     * 对应 C# BaseInfoController.GetUserByToken
     */
    public APIResponse<GetUserByTokenModel> getUserByToken(GetUserByTokenParam param) {
        APIResponse<GetUserByTokenModel> result = new APIResponse<>();
        if (param.getUserToken() == null || param.getUserToken().trim().isEmpty()) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return result;
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        // 检查UserToken的正确性
        APIResponse<CheckTokenModel> checkResult = authService.checkToken(param.getUserToken());
        if (checkResult.getCode() != ClientCode.SUCCESS.getCode()) {
            result.setCode(checkResult.getCode());
            result.setMessage(checkResult.getMessage());
            return result;
        }

        // 查询用户是否存在
        OpenUserModel ou = oauthService.getOpenUser(checkResult.getData().getUserID(),
                basicInfo.getProjectID(), basicInfo.getDevID()).join();
        if (ou == null) {
            result.setCode(ClientCode.USER_IS_NULL.getCode());
            result.setMessage(ClientCode.USER_IS_NULL.getDescription());
            return result;
        }

        // 获取用户信息
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), checkResult.getData().getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            APIResponse reset = UserTools.resetUserAPICode(
                    resUser.code == null ? 0 : resUser.code, resUser.msg);
            result.setCode(reset.getCode());
            result.setMessage(reset.getMessage());
            return result;
        }

        result.setCode(ClientCode.SUCCESS.getCode());
        result.setMessage(ClientCode.SUCCESS.getDescription());
        GetUserByTokenModel data = new GetUserByTokenModel();
        result.setData(data);
        fillUserModel(data, resUser.data, basicInfo, ou.getOpenUserID(), param.getUserToken(),
                checkResult.getData().getEndTime());
        return result;
    }

    /**
     * 通过用户ID获取用户信息
     * 对应 C# BaseInfoController.GetUserByOpenUserID
     */
    public APIResponse<GetUserByOpenUserIDModel> getUserByOpenUserID(GetUserByOpenUserIDParam param) {
        APIResponse<GetUserByOpenUserIDModel> result = new APIResponse<>();
        if (param.getOpenUserID() == null || param.getOpenUserID().trim().isEmpty()) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return result;
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        // 查询用户是否存在
        OpenUserModel ou = oauthService.getOpenUserByOpenUserID(param.getOpenUserID()).join();
        if (ou == null) {
            result.setCode(ClientCode.USER_IS_NULL.getCode());
            result.setMessage(ClientCode.USER_IS_NULL.getDescription());
            return result;
        }

        // 获取用户信息
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), ou.getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            APIResponse reset = UserTools.resetUserAPICode(
                    resUser.code == null ? 0 : resUser.code, resUser.msg);
            result.setCode(reset.getCode());
            result.setMessage(reset.getMessage());
            return result;
        }

        result.setCode(ClientCode.SUCCESS.getCode());
        result.setMessage(ClientCode.SUCCESS.getDescription());
        GetUserByOpenUserIDModel data = new GetUserByOpenUserIDModel();
        result.setData(data);
        fillUserModel(data, resUser.data, basicInfo, ou.getOpenUserID(), null, null);
        return result;
    }

    /**
     * 通过微信OpenID获取用户信息
     * 对应 C# BaseInfoController.GetUserByWXOpenID
     */
    public APIResponse<GetUserByWXOpenIDModel> getUserByWXOpenID(GetUserByWXOpenIDParam param) {
        APIResponse<GetUserByWXOpenIDModel> result = new APIResponse<>();
        if (param.getWXOpenID() == null || param.getWXOpenID().trim().isEmpty()) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return result;
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        // 查询用户是否存在
        UserBatchCModel ou = getUser(basicInfo.getMallID(), 6, param.getWXOpenID());
        if (ou == null) {
            result.setCode(ClientCode.USER_IS_NULL.getCode());
            result.setMessage(ClientCode.USER_IS_NULL.getDescription());
            return result;
        }

        // 获取 OpenUserID
        OpenUserModel users = oauthService.getOpenUser(ou.getUserID(),
                basicInfo.getProjectID(), basicInfo.getDevID()).join();

        // 获取用户信息
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), ou.getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            APIResponse reset = UserTools.resetUserAPICode(
                    resUser.code == null ? 0 : resUser.code, resUser.msg);
            result.setCode(reset.getCode());
            result.setMessage(reset.getMessage());
            return result;
        }

        result.setCode(ClientCode.SUCCESS.getCode());
        result.setMessage(ClientCode.SUCCESS.getDescription());
        GetUserByWXOpenIDModel data = new GetUserByWXOpenIDModel();
        result.setData(data);
        fillUserModel(data, resUser.data, basicInfo,
                users != null ? users.getOpenUserID() : "", null, null);
        return result;
    }

    /**
     * 通过支付宝id获取用户信息
     * 对应 C# BaseInfoController.GetUserByAliUserID
     */
    public APIResponse<GetUserByAliUserIDModel> getUserByAliUserID(GetUserByAliUserIDParam param) {
        APIResponse<GetUserByAliUserIDModel> result = new APIResponse<>();
        if (param.getAliUserID() == null || param.getAliUserID().trim().isEmpty()) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return result;
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        // 查询用户是否存在
        UserBatchCModel ou = getUser(basicInfo.getMallID(), 5, param.getAliUserID());
        if (ou == null) {
            result.setCode(ClientCode.USER_IS_NULL.getCode());
            result.setMessage(ClientCode.USER_IS_NULL.getDescription());
            return result;
        }

        // 获取 OpenUserID
        OpenUserModel users = oauthService.getOpenUser(ou.getUserID(),
                basicInfo.getProjectID(), basicInfo.getDevID()).join();

        // 获取用户信息
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), ou.getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            APIResponse reset = UserTools.resetUserAPICode(
                    resUser.code == null ? 0 : resUser.code, resUser.msg);
            result.setCode(reset.getCode());
            result.setMessage(reset.getMessage());
            return result;
        }

        result.setCode(ClientCode.SUCCESS.getCode());
        result.setMessage(ClientCode.SUCCESS.getDescription());
        GetUserByAliUserIDModel data = new GetUserByAliUserIDModel();
        result.setData(data);
        fillUserModel(data, resUser.data, basicInfo,
                users != null ? users.getOpenUserID() : "", null, null);
        return result;
    }

    /**
     * 新增用户接口
     * 对应 C# BaseInfoController.AddUser
     */
    public APIResponse<String> addUser(AddUserParam param) {
        APIResponse<String> result = new APIResponse<>();
        if (!isMobile(param.getMobile())
                || param.getPassword() == null || param.getPassword().length() < 6
                || param.getPassword().length() > 20) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return result;
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        UserPostRequestV2 apiParam = new UserPostRequestV2();
        UserPostCModel postCModel = new UserPostCModel();
        postCModel.setDataSource(3);
        postCModel.setMallID(basicInfo.getMallID());
        postCModel.setNewPwd(param.getPassword());
        postCModel.setNickName(param.getNickName());
        postCModel.setAvatar(param.getAvatar());
        postCModel.setMobile(param.getMobile());
        apiParam.setUserPostCModel(postCModel);

        ResultVO<UserPostResponse> apiResult = userApiClient.postUserForOpenRaw(apiParam);
        if (apiResult == null) {
            result.setCode(ClientCode.FAIL.getCode());
            result.setMessage(ClientCode.FAIL.getDescription());
            return result;
        }

        if (apiResult.code != null && apiResult.code == 314) {
            result.setCode(ClientCode.USER_PHONE_IS_REGISTERED.getCode());
            result.setMessage(ClientCode.USER_PHONE_IS_REGISTERED.getDescription());
            return result;
        }

        if (apiResult.code == null || apiResult.code != 1 || apiResult.data == null) {
            result.setCode(ClientCode.FAIL.getCode());
            result.setMessage(apiResult.msg);
            return result;
        }

        // 查询用户是否存在
        Long newUserId = apiResult.data.getUid();
        OpenUser ou = openUserRepository.getByUserIdAndDevIdAndProjectId(newUserId, basicInfo.getDevID(), basicInfo.getProjectID());
        if (ou == null) {
            ou = new OpenUser(newUserId, UserType.SP_Lapp.getCode(), basicInfo.getProjectID(), basicInfo.getDevID());
            ou.setOpenUserId(IDHelper.getBy16());
            ou = openUserRepository.addOpenUser(ou);
        }

        result.setCode(ClientCode.SUCCESS.getCode());
        result.setMessage(ClientCode.SUCCESS.getDescription());
        result.setData(ou.getOpenUserId());
        return result;
    }

    /**
     * 通过手机号给会员打标签
     * 对应 C# BaseInfoController.AddMemberTag
     */
    public APIResponse<Void> addMemberTag(AddMemberTagParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        if (param.getMobile() == null || param.getMobile().isEmpty()
                || param.getTagIDList() == null || param.getTagIDList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        AddMemberTagRequest request = new AddMemberTagRequest();
        request.setMallID(basicInfo.getMallID());
        request.setMemberTagIDList(param.getTagIDList());
        request.setMobile(param.getMobile());
        request.setRemark(urlDecode(param.getDesc()));

        ResultVO<Void> response = userApiClient.addMemberTagRaw(request);
        if (response == null || response.code == null
                || response.code != ClientCode.SUCCESS.getCode()) {
            APIResponse<Void> result = new APIResponse<>();
            result.setCode(response == null || response.code == null
                    ? ClientCode.FAIL.getCode() : response.code);
            result.setMessage(response == null ? ClientCode.FAIL.getDescription() : response.msg);
            return result;
        }
        return ResponseBuilder.create(ClientCode.SUCCESS);
    }

    /**
     * 通过手机号删除会员标签
     * 对应 C# BaseInfoController.DeleteMemberTag
     */
    public APIResponse<Void> deleteMemberTag(AddMemberTagParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        if (param.getMobile() == null || param.getMobile().isEmpty()
                || param.getTagIDList() == null || param.getTagIDList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        DeleteMemberTagRequest request = new DeleteMemberTagRequest();
        request.setMallID(basicInfo.getMallID());
        request.setMemberTagIDList(param.getTagIDList());
        request.setMobile(param.getMobile());
        request.setRemark(urlDecode(param.getDesc()));

        ResultVO<Void> response = userApiClient.deleteMemberTagRaw(request);
        if (response == null || response.code == null
                || response.code != ClientCode.SUCCESS.getCode()) {
            APIResponse<Void> result = new APIResponse<>();
            result.setCode(response == null || response.code == null
                    ? ClientCode.FAIL.getCode() : response.code);
            result.setMessage(response == null ? ClientCode.FAIL.getDescription() : response.msg);
            return result;
        }
        return ResponseBuilder.create(ClientCode.SUCCESS);
    }

    // =================================================================================
    // 基础用户信息接口 V2 (对应 C# BaseInfoV2Controller)
    // =================================================================================

    /**
     * 获取用户信息接口[通过token] V2
     * 对应 C# BaseInfoV2Controller.GetUserByToken
     */
    public APIResponse<com.jd.mallcoo.open.api.web.model.user.v2.model.GetUserByTokenModel> getUserByTokenV2(
            com.jd.mallcoo.open.api.web.model.user.v2.param.GetUserByTokenParam param) {
        APIResponse<com.jd.mallcoo.open.api.web.model.user.v2.model.GetUserByTokenModel> result = new APIResponse<>();
        if (param.getUserToken() == null || param.getUserToken().trim().isEmpty()) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return result;
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        // 检查UserToken的正确性
        APIResponse<CheckTokenModel> checkResult = authService.checkToken(param.getUserToken());
        if (checkResult.getCode() != ClientCode.SUCCESS.getCode()) {
            result.setCode(checkResult.getCode());
            result.setMessage(checkResult.getMessage());
            return result;
        }

        // 查询用户是否存在
        OpenUserModel ou = oauthService.getOpenUser(checkResult.getData().getUserID(),
                basicInfo.getProjectID(), basicInfo.getDevID()).join();
        if (ou == null) {
            result.setCode(ClientCode.USER_IS_NULL.getCode());
            result.setMessage(ClientCode.USER_IS_NULL.getDescription());
            return result;
        }

        // 获取用户信息
        ResultVO<UserCModelForOpen> resUser = userApi.getUserForOpen(
                buildGetUserForOpenRequest(basicInfo.getMallID(), checkResult.getData().getUserID()));
        if (resUser.code == null || resUser.code != 1 || resUser.data == null) {
            // 对应 C# switch (resUser.Code)
            int code = resUser.code == null ? 0 : resUser.code;
            if (code == 311) {
                result.setCode(ClientCode.USER_IS_NULL.getCode());
                result.setMessage(ClientCode.USER_IS_NULL.getDescription());
            } else {
                result.setCode(ClientCode.FAIL.getCode());
                result.setMessage(resUser.msg);
            }
            return result;
        }

        result.setCode(ClientCode.SUCCESS.getCode());
        result.setMessage(ClientCode.SUCCESS.getDescription());
        com.jd.mallcoo.open.api.web.model.user.v2.model.GetUserByTokenModel data =
                new com.jd.mallcoo.open.api.web.model.user.v2.model.GetUserByTokenModel();
        result.setData(data);
        data.setOpenUserID(ou.getOpenUserID());
        data.setNickName(resUser.data.getNickName());
        data.setAvatar(UserTools.generateAnExtranetAvatarAddress(resUser.data.getAvatar()));
        data.setMobile(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                basicInfo.getDisableOutputMobile(), resUser.data.getMobile()));
        data.setUserToken(param.getUserToken());
        data.setWxOpenID(SensitiveInfoTools.filterData(basicInfo.getCheckSensitiveInfo(),
                basicInfo.getDisableOutputWXID(), resUser.data.getWxOpenID()));
        data.setExpires(checkResult.getData().getEndTime());
        return result;
    }
}
