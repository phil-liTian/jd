package com.jd.mallcoo.open.api.web.client.user;

import com.jd.mallcoo.open.api.web.client.user.request.*;
import com.jd.mallcoo.open.api.web.client.user.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

@Component
public class UserApiClient {

    private static final Logger logger = LoggerFactory.getLogger(UserApiClient.class);

    @Resource
    private UserApi userApi;

    private <T> T execute(String methodName, Supplier<ResultVO<T>> supplier) {
        try {
            ResultVO<T> result = supplier.get();
            if (result.code == 1 || result.data != null) {
                return result.data;
            } else {
                logger.info("{} 失败", methodName);
                return null;
            }
        } catch (Exception e) {
            logger.error("{} 调用异常", methodName, e);
            return null;
        }
    }

    private void executeVoid(String methodName, Runnable runnable) {
        try {
            runnable.run();
        } catch (Exception e) {
            logger.error("{} 调用异常", methodName, e);
        }
    }

    public MallCardModel getMallCard(MallCardGetRequest request) {
        return execute("getMallCard", () -> userApi.getMallCard(request));
    }

    public UserBatchModel getUserBatch(GetUserBatchRequest request) {
        return execute("getUserBatch", () -> userApi.getUserBatch(request));
    }

    public BonusResultModel modifyVipBonus(BonusPostRequest request) {
        return execute("modifyVipBonus", () -> userApi.modifyVipBonus(request));
    }

    /**
     * 修改会员积分，返回完整结果（含 code），供业务层区分 311/403 等场景
     */
    public ResultVO<BonusResultModel> modifyVipBonusRaw(BonusPostRequest request) {
        try {
            return userApi.modifyVipBonus(request);
        } catch (Exception e) {
            logger.error("modifyVipBonus 调用异常", e);
            return null;
        }
    }

    public BonusResultModel modifyVipBonusRevoke(ModifyVipBonusRevokeRequest request) {
        return execute("modifyVipBonusRevoke", () -> userApi.modifyVipBonusRevoke(request));
    }

    /**
     * 回滚积分，返回完整结果（含 code）
     */
    public ResultVO<BonusResultModel> modifyVipBonusRevokeRaw(ModifyVipBonusRevokeRequest request) {
        try {
            return userApi.modifyVipBonusRevoke(request);
        } catch (Exception e) {
            logger.error("modifyVipBonusRevoke 调用异常", e);
            return null;
        }
    }

    public BonusHistoryModel getBonusHistoryList(BonusHistoryRequest request) {
        return execute("getBonusHistoryList", () -> userApi.getBonusHistoryList(request));
    }

    public ExpiredBonusModel getUserExpiredBonus(UserExpiredBonusRequest request) {
        return execute("getUserExpiredBonus", () -> userApi.getUserExpiredBonus(request));
    }

    public void modifyVipBonusMQ(ModifyVipBonusMQRequest request) {
        executeVoid("modifyVipBonusMQ", () -> userApi.modifyVipBonusMQ(request));
    }

    public void updateCRMConsumeBonus(UpdateCRMConsumeBonusRequest request) {
        executeVoid("updateCRMConsumeBonus", () -> userApi.updateCRMConsumeBonus(request));
    }

    public void updateCRMConsumeBonusV2(UpdateCRMConsumeBonusV2Request request) {
        executeVoid("updateCRMConsumeBonusV2", () -> userApi.updateCRMConsumeBonusV2(request));
    }

    public void crmBonusVerifyCallback(CRMBonusVerifyCallBackRequest request) {
        executeVoid("crmBonusVerifyCallback", () -> userApi.crmBonusVerifyCallback(request));
    }

    public void sendBonusLimitMQ(SendBonusLimitMQRequest request) {
        executeVoid("sendBonusLimitMQ", () -> userApi.sendBonusLimitMQ(request));
    }

    public List<MemberCardConfigModel> getMemberCardConfig(MemberCardConfigRequest request) {
        return execute("getMemberCardConfig", () -> userApi.getMemberCardConfig(request));
    }

    public UserCModelForOpen getUserForOpen(GetUserForOpenRequest request) {
        return execute("getUserForOpen", () -> userApi.getUserForOpen(request));
    }

    public OpenByMobileResponse openByMobile(OpenByMobileRequest request) {
        return execute("openByMobile", () -> userApi.openByMobile(request));
    }

    public Long openByMallCardTypeID(OpenByMallCardTypeIDRequest request) {
        return execute("openByMallCardTypeID", () -> userApi.openByMallCardTypeID(request));
    }

    public UserModel getUser(GetUserRequest request) {
        return execute("getUser", () -> userApi.getUser(request));
    }

    // ========== 消费积分相关 ==========

    public ConsumeBonusListResponse getConsumeBonusList(GetConsumeBonusRequest request) {
        return execute("getConsumeBonusList", () -> userApi.getConsumeBonusList(request));
    }

    public ConsBonusFullGiftResponse checkIsConsBonusOrFullGift(ConsBonusFullGiftRequest request) {
        return execute("checkIsConsBonusOrFullGift", () -> userApi.checkIsConsBonusOrFullGift(request));
    }

    public ReturnConsumeResponse returnConsumeForOpen(ReturnConsumeForOpenRequest request) {
        return execute("returnConsumeForOpen", () -> userApi.returnConsumeForOpen(request));
    }

    public void bonusVerifyMQ(BonusVerifyMQRequest request) {
        executeVoid("bonusVerifyMQ", () -> userApi.bonusVerifyMQ(request));
    }

    public void consumeBonusMQ(ConsumeBonusMQRequest request) {
        executeVoid("consumeBonusMQ", () -> userApi.consumeBonusMQ(request));
    }

    public void discardConsBonusMQ(DiscardConsBonusMQRequest request) {
        executeVoid("discardConsBonusMQ", () -> userApi.discardConsBonusMQ(request));
    }

    /**
     * 新增用户（开放平台），返回完整结果（含 code 与 data）
     * 对应 C# APIClient.PostUserForOpenAsync
     */
    public ResultVO<UserPostResponse> postUserForOpenRaw(UserPostRequestV2 request) {
        try {
            return userApi.postUserForOpen(request);
        } catch (Exception e) {
            logger.error("postUserForOpen 调用异常", e);
            return null;
        }
    }

    /**
     * 通过手机号给会员打标签，返回完整结果（含 code）
     * 对应 C# APIClient.AddMemberTagAsync
     */
    public ResultVO<Void> addMemberTagRaw(AddMemberTagRequest request) {
        try {
            return userApi.addMemberTag(request);
        } catch (Exception e) {
            logger.error("addMemberTag 调用异常", e);
            return null;
        }
    }

    /**
     * 通过手机号删除会员标签，返回完整结果（含 code）
     * 对应 C# APIClient.DeleteMemberTagAsync
     */
    public ResultVO<Void> deleteMemberTagRaw(DeleteMemberTagRequest request) {
        try {
            return userApi.deleteMemberTag(request);
        } catch (Exception e) {
            logger.error("deleteMemberTag 调用异常", e);
            return null;
        }
    }
}