package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUserLogin;
import com.jd.mallcoo.custom.core.client.jd.dto.JdCardLevelConfig;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.jdtd.JdCardLevelLogRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.jdtd.JdCardLevelLog;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.*;

/**
 * 京东天地服务类
 *
 * @author qianbingshun
 * @date 2026-06-22
 */
@Service
public class JDTianDiService extends ServiceBase {

    /**
     * 京东天地功能开关配置Key
     */
    private static final String CONFIG_KEY_JD_TIAN_DI_ENABLE = "JD_TIAN_DI_ENABLE";

    /**
     * 操作类型：开卡升级
     */
    private static final int OPERATE_TYPE_OPEN_CARD_UPGRADE = 1;

    /**
     * 操作类型：登录升级
     */
    private static final int OPERATE_TYPE_LOGIN_UPGRADE = 2;

    /**
     * 操作类型：登录降级
     */
    private static final int OPERATE_TYPE_LOGIN_DOWNGRADE = 3;

    @Autowired
    private JdPlusService jdPlusService;

    @Autowired
    private JdCardLevelLogRepository jdCardLevelLogRepository;

    /**
     * 开绑卡消息处理
     * 新会员注册成功后查询是否为京东Plus会员，如果是则调整等级为PLUS会员
     *
     * @param request 开绑卡消息请求
     * @return 处理结果
     */
    public BizResult handleOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        Long mallId = request.getMallId();
        Long userId = request.getUserId();
        String mobile = request.getMobile();
        String cardNo = request.getCardNo();

        logger.info("handleOpenOrBindingMallCard start, mallId:{}, userId:{}, mobile:{}, cardNo:{}",
                mallId, userId, mobile, cardNo);

        // 检查是否开启京东天地功能
        if (!isJdTianDiEnabled(mallId)) {
            logger.info("商场{}未开启京东天地功能", mallId);
            return BizResultUtil.success(mallId + "商场未开启京东天地功能");
        }

        // 校验必要参数
        if (userId <= 0 || StringUtils.isBlank(mobile)) {
            logger.warn("开绑卡消息参数无效，userId:{}, mobile:{}", userId, mobile);
            return BizResultUtil.success("开绑卡消息参数无效");
        }

        try {
            // 查询是否为京东Plus会员
            boolean isPlus = jdPlusService.checkIsJdPlus(mallId, mobile);

            if (isPlus) {
                // 获取卡级配置
                JdCardLevelConfig cardLevelConfig = jdPlusService.getJdCardLevelConfig(mallId);
                String targetCardCode = cardLevelConfig.getJdPlusLevel();

                // 获取当前用户卡信息
                UserBaseResponse<GetMallCardResponse> mallCardData = clientuser.getMallCard(new GetMallCardRequest(mallId, userId));
                if (mallCardData.getCode() != 1 || mallCardData.getData() == null) {
                    logger.warn("未获取到有效会员卡，mallId:{}, userId:{}", mallId, userId);
                    return BizResultUtil.fail("未获取到有效会员卡, traceId=" + MyThreadLocalHelper.getTraceId());
                }
                GetMallCardResponse cardResponse = mallCardData.getData();
                String currentCardCode = cardResponse.getCardCode() != null ? cardResponse.getCardCode() : null;

                // 调整卡级
                boolean result = updateCardLevel(mallId, userId, targetCardCode, currentCardCode,
                        cardResponse.getCardTitle(), cardNo, mobile, true,
                        OPERATE_TYPE_OPEN_CARD_UPGRADE, "openCard");

                logger.info("开卡升级Plus会员，mallId:{}, userId:{}, result:{}", mallId, userId, result);
            }

        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            logger.warn("处理开绑卡消息异常，mallId:{}, userId:{}", mallId, userId, e);
            return BizResultUtil.fail("处理失败, traceId=" + MyThreadLocalHelper.getTraceId());
        }

        return BizResultUtil.success("处理完成, traceId=" + MyThreadLocalHelper.getTraceId());
    }

    /**
     * 用户登录消息处理（异步）
     *
     * @param request 用户登录消息请求
     * @return 处理结果
     */
    public BizResult handleUserLoginAsync(MQUserLogin request) {
        handleUserLogin(request);
        return BizResultUtil.success();
    }

    /**
     * 用户登录消息处理
     * 订阅用户登录成功事件查询当前是否是Plus会员，根据规则处理卡级
     *
     * @param request 用户登录消息请求
     */
    public void handleUserLogin(MQUserLogin request) {
        Long mallId = request.MallID;
        Long userId = request.UserID;
        String mobile = request.Mobile;

        logger.info("handleUserLogin start, mallId:{}, userId:{}, mobile:{}", mallId, userId, mobile);

        // 检查是否开启京东天地功能
        if (!isJdTianDiEnabled(mallId)) {
            logger.info("商场{}未开启京东天地功能", mallId);
            return;
        }

        // 校验必要参数
        if (userId == null || userId <= 0 || StringUtils.isBlank(mobile)) {
            logger.warn("用户登录消息参数无效，userId:{}, mobile:{}", userId, mobile);
            return;
        }

        try {
            // 获取卡级配置
            JdCardLevelConfig cardLevelConfig = jdPlusService.getJdCardLevelConfig(mallId);
            String plusCardCode = cardLevelConfig.getJdPlusLevel();
            String defaultCardCode = cardLevelConfig.getDefaultLevel();

            // 获取当前用户卡信息
            UserBaseResponse<GetMallCardResponse> mallCardData = clientuser.getMallCard(new GetMallCardRequest(mallId, userId));
            if (mallCardData.getCode() != 1 || mallCardData.getData() == null) {
                logger.warn("未获取到有效会员卡，mallId:{}, userId:{}", mallId, userId);
                throw new BizException("未获取到有效会员卡, traceId=" + MyThreadLocalHelper.getTraceId());
            }
            GetMallCardResponse cardResponse = mallCardData.getData();

            String currentCardCode = cardResponse.getCardCode() != null ? cardResponse.getCardCode() : null;
            String cardNo = cardResponse.getCardNo();
            String cardTitle = cardResponse.getCardTitle();

            // 查询是否为京东Plus会员
            boolean isPlus = jdPlusService.checkIsJdPlus(mallId, mobile);

            // 根据规则处理
            if (isPlus) {
                // 是Plus会员
                if (!plusCardCode.equals(currentCardCode)) {
                    // 当前等级!=2087 -> 等级变更(升级)
                    updateCardLevel(mallId, userId, plusCardCode, currentCardCode, cardTitle, cardNo, mobile,
                            true, OPERATE_TYPE_LOGIN_UPGRADE, "login");
                    logger.info("登录升级Plus会员，mallId:{}, userId:{}", mallId, userId);
                }
                // 是Plus会员 & 当前等级=2087 -> 无操作
            } else {
                // 不是Plus会员
                if (plusCardCode.equals(currentCardCode)) {
                    // 当前等级=2087 -> 降级到默认等级
                    updateCardLevel(mallId, userId, defaultCardCode, currentCardCode, cardTitle, cardNo, mobile,
                            false, OPERATE_TYPE_LOGIN_DOWNGRADE, "login");
                    logger.info("登录降级，mallId:{}, userId:{}", mallId, userId);
                }
                // 不是Plus会员 & 当前等级!=2087 -> 无操作
            }

        } catch (BizException e) {
            throw e;
        }  catch (Exception e) {
            logger.warn("处理用户登录消息异常，mallId:{}, userId:{}", mallId, userId, e);
        }
    }

    /**
     * 检查是否开启京东天地功能
     *
     * @param mallId 商场ID
     * @return true-开启 false-未开启
     */
    private boolean isJdTianDiEnabled(Long mallId) {
        String config = getExtConfig(mallId, CONFIG_KEY_JD_TIAN_DI_ENABLE);
        // 配置存在且值为"true"或"1"表示开启
        return "true".equalsIgnoreCase(config) || "1".equals(config);
    }

    /**
     * 更新卡级
     *
     * @param mallId           商场ID
     * @param userId           用户ID
     * @param targetCardCode 目标卡级ID
     * @param beforeCardCode 调整前卡级ID
     * @param beforeCardTitle  调整前卡级名称
     * @param cardNo           卡号
     * @param mobile           手机号
     * @param isPlusMember     是否为Plus会员
     * @param operateType      操作类型：1-开卡升级 2-登录升级 3-登录降级
     * @param triggerSource    触发来源
     * @return 是否成功
     */
    private boolean updateCardLevel(Long mallId, Long userId, String targetCardCode,
                                    String beforeCardCode, String beforeCardTitle,
                                    String cardNo, String mobile, boolean isPlusMember,
                                    int operateType, String triggerSource) {

        // 查询商场的卡级配置
        UserBaseResponse<List<MemberCardConfigModel>> mallCardSetting = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(mallId));
        if (mallCardSetting.getCode() != 1) {
            throw new BizException(mallCardSetting.getCode(), mallCardSetting.getMessage());
        }
        // 目标卡级
        Optional<MemberCardConfigModel> tagCard = mallCardSetting.getData().stream().filter(x -> Objects.equals(x.getCode(), targetCardCode)).findAny();
        Optional<MemberCardConfigModel> beforeCard = mallCardSetting.getData().stream().filter(x -> Objects.equals(x.getCode(), beforeCardCode)).findAny();
        if (tagCard.isEmpty()) {
            throw new BizException(0, "目标卡等级错误");
        }
        MemberCardConfigModel targetMemberCard = tagCard.get();
        logger.info("目标卡级：{}", JSON.toJSONString(targetMemberCard));

        // 保存日志
        JdCardLevelLog log = new JdCardLevelLog();
        log.setMallid(mallId);
        log.setUserId(userId);
        log.setMobile(mobile);
        log.setCardNo(cardNo);
        log.setBeforeCardTypeId(beforeCard.isPresent() ? beforeCard.get().getId() : null);
        log.setBeforeCardTitle(beforeCardTitle);
        log.setIsPlusMember(isPlusMember);
        log.setOperateType(operateType);
        log.setTriggerSource(triggerSource);
        log.setOperateResult(1);

        try {
            // 调用用户中心更新卡级
            UpdateMallCardRequest updateRequest = new UpdateMallCardRequest();
            updateRequest.setMallId(mallId);
            updateRequest.setuId(userId);
            updateRequest.setMobile(mobile);
            updateRequest.setUpdator("JDTianDi_System");

            Map<String, String> updateDic = new HashMap<>();
            updateDic.put("MemberCardConfigID", String.valueOf(targetMemberCard.getId()));
            updateDic.put("GraderecordRemark", "京东Plus会员卡级调整");
            updateRequest.setUpdateDic(updateDic);

            var updateRes = clientuser.updateMallCard(updateRequest);

            if (updateRes.getCode() != 1) {
                log.setOperateResult(0);
                log.setFailReason(updateRes.getMessage());
                jdCardLevelLogRepository.saveEntity(log);
                logger.warn("更新卡级失败，mallId:{}, userId:{}, msg:{}",
                        mallId, userId, updateRes.getMessage());
                return false;
            }

            // 更新日志中的目标卡级信息
            log.setAfterCardTypeId(targetMemberCard.getId());
            jdCardLevelLogRepository.saveEntity(log);

            return true;

        } catch (Exception e) {
            log.setOperateResult(0);
            log.setFailReason(e.getMessage());
            jdCardLevelLogRepository.saveEntity(log);
            logger.warn("更新卡级异常，mallId:{}, userId:{}", mallId, userId, e);
            return false;
        }
    }
}
