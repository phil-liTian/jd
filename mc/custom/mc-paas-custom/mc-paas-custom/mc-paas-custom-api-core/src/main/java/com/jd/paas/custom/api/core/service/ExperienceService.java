package com.jd.paas.custom.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.api.contract.request.experience.ExperienceActivityDetailRequest;
import com.jd.paas.custom.api.contract.request.experience.ExperienceCardClaimRequest;
import com.jd.paas.custom.api.contract.response.experience.ExperienceActivityDetailDTO;
import com.jd.paas.custom.api.contract.response.experience.ExperienceCardClaimDTO;
import com.jd.paas.custom.api.core.client.crm3.CrmClient;
import com.jd.paas.custom.api.core.client.crm3.dto.CrmResponseModel;
import com.jd.paas.custom.api.core.client.crm3.dto.ExperienceCardGrantRequest;
import com.jd.paas.custom.api.core.client.usercenter.ClientUser;
import com.jd.paas.custom.api.core.client.usercenter.dto.*;
import com.jd.paas.custom.api.core.repository.mongo.experience.ExperienceActivityRepository;
import com.jd.paas.custom.api.core.repository.mongo.experience.ExperienceCardExchangeRepository;
import com.jd.paas.custom.api.core.repository.mongo.experience.ExperiencePasswordRepository;
import com.jd.paas.custom.common.enums.ExperienceActivityStatusEnum;
import com.jd.paas.custom.common.enums.ExperiencePasswordStatusEnum;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceActivity;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceCardExchange;
import com.jd.paas.custom.pojo.mongo.experience.ExperiencePassword;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.UUID;
import java.util.concurrent.TimeUnit;

@Service
public class ExperienceService {

    private static final Logger logger = LoggerFactory.getLogger(ExperienceService.class);
    
    // 锁相关常量
    private static final int LOCK_WAIT_TIME_SECONDS = 5;
    private static final int LOCK_LEASE_TIME_SECONDS = 30;
    private static final String LOCK_KEY_TEMPLATE = "experience_card_claim:%d:%d:%d";

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private CrmClient crmClient;

    @Autowired
    private RedissonClient redissonClient;

    @Autowired
    private ExperienceActivityRepository experienceActivityRepository;

    @Autowired
    private ExperienceCardExchangeRepository experienceCardExchangeRepository;

    @Autowired
    private ExperiencePasswordRepository experiencePasswordRepository;


    /**
     * 验证体验卡兑换请求参数
     */
    private String validateClaimRequest(ExperienceCardClaimRequest request) {
        if (request == null) {
            return "参数不能为空";
        }
        if (request.getActivityId() == null) {
            return "活动ID不能为空";
        }
        if (request.getMallId() <= 0) {
            return "商场ID不能为空或无效";
        }
        if (request.getPassword() == null || request.getPassword().trim().isEmpty()) {
            return "兑换口令不能为空";
        }
        return null; // 验证通过
    }

    /**
     * 生成分布式锁的key
     */
    private String generateLockKey(Long userId, Long activityId, Long mallId) {
        return String.format(LOCK_KEY_TEMPLATE, userId, activityId, mallId);
    }


    public ResultVO<ExperienceCardClaimDTO> claimExperienceCard(ExperienceCardClaimRequest request) {
        String traceId = UUID.randomUUID().toString().replace("-", "");
        Long currentUserId = LoginUtil.getUserId();
        LocalDateTime currentTime = LocalDateTime.now(); // 统一时间获取点
        ExperienceActivity activity = null; // 声明在方法开始，便于异常处理时回滚
        
        logger.info("[{}] 开始处理体验卡兑换请求: activityId={}, mallId={}, currentTime={}",
            traceId, request.getActivityId(), request.getMallId(), currentTime);

        // 基本参数校验
        String validationError = validateClaimRequest(request);
        if (validationError != null) {
            return new ResultVO<>(0, validationError);
        }

        // 分布式锁防止重复兑换
        String lockKey = generateLockKey(currentUserId, request.getActivityId(), request.getMallId());
        RLock lock = redissonClient.getLock(lockKey);
        
        try {
            if (!lock.tryLock(LOCK_WAIT_TIME_SECONDS, LOCK_LEASE_TIME_SECONDS, TimeUnit.SECONDS)) {
                return new ResultVO<>(0, "系统繁忙，请稍后重试");
            }

            // 1. 获取用户会员信息
            UserBaseResponse<GetMallCardResponse> mallCardRes = clientUser.getMallCard(
                new GetMallCardRequest(request.getMallId(), currentUserId,true));
            if (mallCardRes.getCode() == 403) {
                return new ResultVO<>(createResponseWithStatus(-1));
            } else if (mallCardRes.getCode() != 1) {
                // 处理其他错误情况，如参数异常等
                logger.error("[{}] 获取用户会员信息失败: code={}, msg={}", traceId, mallCardRes.getCode(), mallCardRes.getMessage());
                return new ResultVO<>(0, mallCardRes.getMessage());
            }
            
            GetMallCardResponse mallCard = mallCardRes.getData();
            if (mallCard == null) {
                logger.error("[{}] 获取用户会员信息返回数据为空", traceId);
                return new ResultVO<>(0, "获取用户会员信息失败");
            }

            // 2. 检查是否已经兑换过
            ExperienceCardExchange existingExchange = experienceCardExchangeRepository.findUserExchange(
                currentUserId, mallCard.getMobile(), request.getActivityId(), request.getMallId(), false);
            if (existingExchange != null) {
                // 返回已兑换的记录 - 状态2：已领取过
                ExperienceCardClaimDTO result = createResponseWithStatus(2, existingExchange);
                return new ResultVO<>(result);
            }

            // 2.1 检查是否有未到期的体验卡
            ExperienceCardExchange activeCard = experienceCardExchangeRepository.findActiveUserCard(
                currentUserId, mallCard.getMobile(), request.getMallId());
            if (activeCard != null && activeCard.getCardExpiryDate() != null &&
                activeCard.getCardExpiryDate().isAfter(currentTime)) {
                return new ResultVO<>(createResponseWithStatus(-2));
            }

            // 3. 先校验活动基本状态
            activity = experienceActivityRepository.findByStringId(request.getActivityId());
            if (activity == null) {
                return new ResultVO<>(createResponseWithStatus(-3));
            }
            if (activity.getActivityStatus() == null || activity.getActivityStatus() != ExperienceActivityStatusEnum.ENABLED.getCode()) {
                return new ResultVO<>(0, "本期活动已结束下期敬请期待");
            }

            // 4. 校验活动时间（活动是否开始/结束）
            if (activity.getActivityStartTime() != null && currentTime.isBefore(activity.getActivityStartTime())) {
                return new ResultVO<>(createResponseWithStatus(-5));
            }
            if (activity.getActivityEndTime() != null && currentTime.isAfter(activity.getActivityEndTime())) {
                return new ResultVO<>(createResponseWithStatus(-4));
            }

            // 5. 检查库存是否充足
            ResultVO<ExperienceCardClaimDTO> stockValidationResult = validateStock(activity, traceId);
            if (stockValidationResult != null) {
                return stockValidationResult;
            }

            // 6. 活动基本条件满足后，再校验口令
            ExperiencePassword password = experiencePasswordRepository.findByPasswordContent(request.getActivityId(),request.getPassword());
            if (password == null || password.getPublishStatus() == null || password.getPublishStatus() != ExperiencePasswordStatusEnum.ENABLED.getCode()) {
                return new ResultVO<>(createResponseWithStatus(-7));
            }

            // 7. 校验口令与活动匹配
            if (!password.getActivityId().equals(request.getActivityId())) {
                return new ResultVO<>(0, "兑换口令与活动不匹配");
            }

            // 8. 校验口令时间
            if (password.getEffectiveStartTime() != null && currentTime.isBefore(password.getEffectiveStartTime())) {
                return new ResultVO<>(createResponseWithStatus(-8));
            }
            if (password.getEffectiveEndTime() != null && currentTime.isAfter(password.getEffectiveEndTime())) {
                return new ResultVO<>(createResponseWithStatus(-9));
            }

            // 9. 检查会员等级和体验卡状态
            CardValidationResult validationResult = validateMemberLevelAndCard(
                activity, mallCard, request, currentUserId, currentTime, traceId);
            if (validationResult.getErrorResult() != null) {
                return validationResult.getErrorResult();
            }
            
            // 获取匹配的会员卡名称，用于后续设置
            String matchedCardName = validationResult.getCardName();

            // 7. 调用CRM发卡
            int validDays = activity.getCardValidDays() != null ? activity.getCardValidDays() : 30;
            ExperienceCardGrantRequest grantRequest = new ExperienceCardGrantRequest();
            grantRequest.setMobile(mallCard.getMobile());
            grantRequest.setProjectId(request.getMallId());
            grantRequest.setMemberCardConfigId(activity.getDeployCardTypeId() != null ? activity.getDeployCardTypeId() : 0L);
            grantRequest.setDatsource(0L);
            grantRequest.setEndTime(currentTime.plusDays(validDays).toLocalDate());
            grantRequest.setRemark("体验卡兑换-" + activity.getActivityName());

            CrmResponseModel<BizResult<Boolean>> grantResult = crmClient.grant(grantRequest);
            if (grantResult.getCode() != 1 || grantResult.getData() == null || grantResult.getData().getBizCode() != 1 || Boolean.FALSE.equals(grantResult.getData().getData())) {
                logger.error("[{}] CRM发卡失败: m={}, bizCode={}, msg={}", traceId, grantResult.getMessage(),
                    grantResult.getData() != null ? grantResult.getData().getBizCode() : null,
                    grantResult.getData() != null ? grantResult.getData().getMsg() : grantResult.getMessage());
                return new ResultVO<>(0, "发放体验卡失败：" + (grantResult.getData() != null ? grantResult.getData().getMsg() : grantResult.getMessage()));
            }
            
            // 8. CRM发卡成功，保存兑换记录
            ExperienceCardExchange newExchange = new ExperienceCardExchange();
            newExchange.setActivityId(activity.getId());
            newExchange.setActivityName(activity.getActivityName());
            newExchange.setUserId(currentUserId);
            newExchange.setUserName(mallCard.getUserName());
            newExchange.setUserPhone(mallCard.getMobile());
            newExchange.setUsedPassword(request.getPassword());
            newExchange.setCardTypeId(activity.getDeployCardTypeId());
            newExchange.setCardName(matchedCardName != null ? matchedCardName : activity.getDeployCardTypeName());
            newExchange.setCardValidDays(validDays);
            newExchange.setCardExpiryDate(currentTime.plusDays(validDays));
            newExchange.setMallid(request.getMallId());
            newExchange.setCreatorId(mallCard.getUID());
            newExchange.setCreator(mallCard.getUserName());
            newExchange.setCreateTime(currentTime);
            newExchange.setUpdatorId(mallCard.getUID());
            newExchange.setUpdator(mallCard.getUserName());
            newExchange.setUpdateTime(currentTime);
            newExchange.setBizStatus(1); // 1-发卡成功状态
            newExchange.setDel(false);
            
            // 根据request.getMallId()匹配activity.getDeployProjects()中的项目信息
            if (activity.getDeployProjects() != null && !activity.getDeployProjects().isEmpty()) {
                for (ExperienceActivity.DeployProject project : activity.getDeployProjects()) {
                    if (project.getDeployProjectId() != null &&
                        project.getDeployProjectId().equals(request.getMallId())) {
                        newExchange.setExchangeProjectId(project.getDeployProjectId());
                        newExchange.setExchangeProjectName(project.getDeployProjectName());
                        newExchange.setProjectRegionCode(project.getProjectRegionCode());
                        newExchange.setProjectRegionName(project.getProjectRegionName());
                        logger.info("[{}] 匹配到项目信息: projectId={}, projectName={}, regionCode={}, regionName={}",
                            traceId, project.getDeployProjectId(), project.getDeployProjectName(),
                            project.getProjectRegionCode(), project.getProjectRegionName());
                        break;
                    }
                }
            }

            try {
                experienceCardExchangeRepository.insert(newExchange);
                logger.info("[{}] 兑换记录保存成功: exchangeId={}", traceId, newExchange.getId());
            } catch (Exception e) {
                logger.error("[{}] 保存兑换记录失败，但CRM已发卡成功", traceId, e);
            }

            // 9. 更新活动的已兑换数量 +1
            try {
                int currentExchangedCount = activity.getExchangedCount() != null ? activity.getExchangedCount() : 0;
                experienceActivityRepository.updateExchangedCount(activity.getId(), currentExchangedCount + 1);
                logger.info("[{}] 活动兑换数量更新成功: activityId={}, newCount={}",
                    traceId, activity.getId(), currentExchangedCount + 1);
            } catch (Exception e) {
                logger.error("[{}] 更新活动兑换数量失败: activityId={}", traceId, activity.getId(), e);
                // 这里也不返回错误，可以通过定时任务修复
            }

            // 10. 返回成功结果
            ExperienceCardClaimDTO result = createResponseWithStatus(1, newExchange);

            logger.info("[{}] 体验卡兑换成功: userId={}, activityId={}",
                traceId, currentUserId, activity.getId());
            
            return new ResultVO<>(result);

        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            logger.error("[{}] 线程被中断", traceId, e);
            return new ResultVO<>(0, "系统繁忙，请稍后重试");
        } catch (Exception e) {
            logger.error("[{}] 兑换异常: userId={}, activityId={}, mallId={}, error={}",
                traceId, currentUserId, request.getActivityId(), request.getMallId(), e.getMessage(), e);
            
            // 如果CRM发卡成功但后续操作失败，记录警告日志
            if (activity != null) {
                logger.warn("[{}] 可能存在数据不一致: CRM发卡可能成功但本地保存失败", traceId);
            }
            
            // 返回具体的错误信息而不是通用错误
            String errorMsg = e.getMessage();
            if (errorMsg == null || errorMsg.trim().isEmpty()) {
                errorMsg = "系统异常，请稍后重试";
            }
            return new ResultVO<>(0, errorMsg);
        } finally {
            // 增强锁释放的安全性
            try {
                if (lock != null && lock.isHeldByCurrentThread()) {
                    lock.unlock();
                    logger.debug("[{}] 分布式锁已释放", traceId);
                }
            } catch (Exception e) {
                logger.error("[{}] 释放分布式锁失败", traceId, e);
            }
        }
    }

    /**
     * 创建带有业务状态的响应DTO
     * 当businessStatus为1或2时返回完整数据，其他状态只返回状态码
     */
    private ExperienceCardClaimDTO createResponseWithStatus(int businessStatus, ExperienceCardExchange exchange) {
        ExperienceCardClaimDTO result = new ExperienceCardClaimDTO();
        result.setBusinessStatus(businessStatus);
        
        // 只有成功(1)和已兑换过(2)时才返回完整业务数据
        if ((businessStatus == 1 || businessStatus == 2) && exchange != null) {
            result.setActivityId(exchange.getActivityId());
            result.setActivityName(exchange.getActivityName());
            result.setExchangeTime(exchange.getCreateTime().toString());
            result.setExperienceCardId(exchange.getId());
            result.setCardExpiryDate(exchange.getCardExpiryDate().toString());
            // 添加会员卡名称字段
            result.setCardName(exchange.getCardName());
        }
        
        return result;
    }

    /**
     * 创建只包含业务状态的响应DTO（用于错误状态）
     */
    private ExperienceCardClaimDTO createResponseWithStatus(int businessStatus) {
        return createResponseWithStatus(businessStatus, null);
    }


    /**
     * 根据活动ID获取活动详细信息
     */
    public ResultVO<ExperienceActivityDetailDTO> getActivityDetail(ExperienceActivityDetailRequest request) {
        try {
            // 1. 根据活动ID查询活动信息
            ExperienceActivity activity = experienceActivityRepository.findByStringId(request.getActivityId());
            if (activity == null) {
                return new ResultVO<>(0, "活动不存在");
            }

            // 2. 获取第一个投放项目的ID
            if (activity.getDeployProjects() == null || activity.getDeployProjects().isEmpty()) {
                return new ResultVO<>(0, "活动未配置投放项目");
            }

            // 3. 调用getMemberCardConfig接口获取会员卡配置
            GetMemberCardConfigRequest configRequest = new GetMemberCardConfigRequest(request.getMallId());
            var cardConfigResult = clientUser.getMemberCardConfig(configRequest);

            // 4. 在返回的数据中找到Code字段与deployCardTypeId匹配的数据
            MemberCardConfigModel matchedConfig = getMemberCardConfigModel(cardConfigResult, activity);

            // 5. 构建返回结果，将活动信息和匹配的卡样配置信息拼接
            ExperienceActivityDetailDTO response = getExperienceActivityDetailDTO(activity, matchedConfig);

            return new ResultVO<>(1, "", response);
            
        } catch (Exception e) {
            logger.error("获取活动详细信息失败: activityId={}", request.getActivityId(), e);
            return new ResultVO<>(0, "获取活动详细信息失败");
        }
    }

    private static MemberCardConfigModel getMemberCardConfigModel(UserBaseResponse<List<MemberCardConfigModel>> cardConfigResult, ExperienceActivity activity) {
        MemberCardConfigModel matchedConfig = null;
        if (cardConfigResult.getCode() == 1 && cardConfigResult.getData() != null) {
            for (MemberCardConfigModel config : cardConfigResult.getData()) {
                if (config.getCode() != null && config.getCode().equals(String.valueOf(activity.getDeployCardTypeId()))) {
                    matchedConfig = config;
                    break;
                }
            }
        }
        return matchedConfig;
    }

    private static ExperienceActivityDetailDTO getExperienceActivityDetailDTO(ExperienceActivity activity, MemberCardConfigModel matchedConfig) {
        ExperienceActivityDetailDTO response = new ExperienceActivityDetailDTO();

        // 设置活动信息
        response.setActivityName(activity.getActivityName());
        response.setActivityStartTime(activity.getActivityStartTime());
        response.setActivityEndTime(activity.getActivityEndTime());
        response.setActivityRuleDescription(activity.getActivityRuleDescription());
        response.setDeployCardTypeId(activity.getDeployCardTypeId());
        response.setDeployCardTypeName(activity.getDeployCardTypeName());
        response.setDeployCardCount(activity.getDeployCardCount());
        response.setCardValidDays(activity.getCardValidDays());
        response.setActivityImage(activity.getActivityImage());
        response.setDisplayImage(activity.getDisplayImage());
        response.setShareTitle(activity.getShareTitle());
        response.setShareContent(activity.getShareContent());
        response.setActivityStatus(activity.getActivityStatus());
        
        // 设置投放项目信息 - 需要类型转换
        if (activity.getDeployProjects() != null) {
            List<ExperienceActivityDetailDTO.DeployProject> dtoProjects = getDeployProjects(activity);
            response.setDeployProjects(dtoProjects);
        }

        // 设置会员卡配置信息
        if (matchedConfig != null) {
            response.setCardId(matchedConfig.getId());
            response.setCardTitle(matchedConfig.getTitle());
            response.setCardLevel(matchedConfig.getCardLevel());
            response.setCardCode(matchedConfig.getCode());
            response.setCardPhoto(matchedConfig.getPhoto());
            response.setCardIsDefault(matchedConfig.isDefault());
        }
        return response;
    }

    private static List<ExperienceActivityDetailDTO.DeployProject> getDeployProjects(ExperienceActivity activity) {
        List<ExperienceActivityDetailDTO.DeployProject> dtoProjects = new ArrayList<>();
        for (ExperienceActivity.DeployProject project : activity.getDeployProjects()) {
            ExperienceActivityDetailDTO.DeployProject dtoProject = new ExperienceActivityDetailDTO.DeployProject();
            dtoProject.setDeployProjectId(project.getDeployProjectId());
            dtoProject.setDeployProjectName(project.getDeployProjectName());
            dtoProject.setProjectRegionCode(project.getProjectRegionCode());
            dtoProject.setProjectRegionName(project.getProjectRegionName());
            dtoProject.setAddress(project.getAddress());

            if (project.getLocation() != null) {
                ExperienceActivityDetailDTO.DeployProject.Loc dtoLoc = new ExperienceActivityDetailDTO.DeployProject.Loc();
                dtoLoc.setLongitude(project.getLocation().getLongitude());
                dtoLoc.setLatitude(project.getLocation().getLatitude());
                dtoProject.setLocation(dtoLoc);
            }

            dtoProjects.add(dtoProject);
        }
        return dtoProjects;
    }

    /**
     * 会员卡验证结果包装类
     */
    private static class CardValidationResult {
        private final ResultVO<ExperienceCardClaimDTO> errorResult;
        private final String cardName;
        
        public CardValidationResult(ResultVO<ExperienceCardClaimDTO> errorResult, String cardName) {
            this.errorResult = errorResult;
            this.cardName = cardName;
        }
        
        public ResultVO<ExperienceCardClaimDTO> getErrorResult() {
            return errorResult;
        }
        
        public String getCardName() {
            return cardName;
        }
    }

    /**
     * 校验会员等级和体验卡状态
     */
    private CardValidationResult validateMemberLevelAndCard(ExperienceActivity activity,
            GetMallCardResponse mallCard, ExperienceCardClaimRequest request, Long currentUserId,
            LocalDateTime currentTime, String traceId) {
        
        if (activity.getDeployCardTypeId() == null || mallCard.getCardLevel() <= 0) {
            return new CardValidationResult(null, null); // 无需校验
        }
        
        // 使用当前商场ID查询会员卡配置
        GetMemberCardConfigRequest configRequest = new GetMemberCardConfigRequest(request.getMallId());
        var cardConfigResult = clientUser.getMemberCardConfig(configRequest);
        
        if (cardConfigResult.getCode() != 1 || cardConfigResult.getData() == null) {
            logger.warn("[{}] 获取会员卡配置失败: code={}, msg={}",
                traceId, cardConfigResult.getCode(), cardConfigResult.getMessage());
            return new CardValidationResult(null, null); // 配置获取失败，跳过校验
        }
        
        String matchedCardName = null;
        boolean configMatched = false;
        
        for (var config : cardConfigResult.getData()) {
            if (config.getCode() != null && config.getCode().equals(String.valueOf(activity.getDeployCardTypeId()))) {
                configMatched = true;
                matchedCardName = config.getTitle(); // 保存匹配的会员卡名称
                
                // 检查用户是否已持有相同类型的有效体验卡
                ResultVO<ExperienceCardClaimDTO> cardCheckResult = checkExistingCard(
                    mallCard, request, currentUserId, currentTime, traceId);
                if (cardCheckResult != null) {
                    return new CardValidationResult(cardCheckResult, matchedCardName);
                }
                
                // 检查用户等级是否已达到体验卡等级
                if (config.getCardLevel() != null && mallCard.getCardLevel() >= config.getCardLevel()) {
                    logger.info("[{}] 用户等级检查失败: userLevel={}, cardLevel={}",
                        traceId, mallCard.getCardLevel(), config.getCardLevel());
                    return new CardValidationResult(new ResultVO<>(createResponseWithStatus(-10)), matchedCardName);
                }
                break;
            }
        }
        
        // 如果没有匹配到会员卡配置，返回错误
        if (!configMatched) {
            logger.warn("[{}] 项目没有该会员卡配置: deployCardTypeId={}", traceId, activity.getDeployCardTypeId());
            return new CardValidationResult(new ResultVO<>(0, "项目没有该会员卡卡样"), null);
        }
        
        return new CardValidationResult(null, matchedCardName); // 校验通过，返回会员卡名称
    }
    
    /**
     * 检查用户是否已持有有效体验卡
     */
    private ResultVO<ExperienceCardClaimDTO> checkExistingCard(GetMallCardResponse mallCard,
            ExperienceCardClaimRequest request, Long currentUserId, LocalDateTime currentTime, String traceId) {
        
        if (mallCard.getExpireTime() == null) {
            return null; // 无过期时间，无需检查
        }
        
        // 检查三要素是否匹配：用户ID、商场ID
        boolean userIdMatch = mallCard.getUID() == currentUserId;
        boolean mallIdMatch = mallCard.getMallID() == request.getMallId();
        
        if (!userIdMatch || !mallIdMatch) {
            return null; // 不匹配，无需检查
        }
        
        // 检查体验卡是否还在有效期内
        try {
            LocalDateTime expireTime = DateTimeUtil.getLocalDateTimeFromStr(mallCard.getExpireTime(), "yyyy-MM-dd HH:mm:ss");
            if (expireTime.isAfter(currentTime)) {
                logger.info("[{}] 用户已持有有效体验卡: cardTypeId={}, expireTime={}",
                    traceId, mallCard.getCardTypeID(), expireTime);
                return new ResultVO<>(createResponseWithStatus(-2));
            }
        } catch (Exception e) {
            logger.warn("[{}] 解析体验卡过期时间失败: expireTime={}", traceId, mallCard.getExpireTime(), e);
            // 如果时间解析失败，为了安全起见，认为体验卡仍然有效
            return new ResultVO<>(createResponseWithStatus(-2));
        }
        
        return null; // 校验通过
    }
    
    /**
     * 校验库存
     */
    private ResultVO<ExperienceCardClaimDTO> validateStock(ExperienceActivity activity, String traceId) {
        if (activity.getDeployCardCount() == null || activity.getDeployCardCount() <= 0) {
            return null; // 无库存限制
        }
        
        // 使用活动中的已兑换数量字段
        int exchangedCount = activity.getExchangedCount() != null ? activity.getExchangedCount() : 0;
        logger.info("[{}] 库存检查: totalCount={}, exchangedCount={}",
            traceId, activity.getDeployCardCount(), exchangedCount);
            
        if (exchangedCount >= activity.getDeployCardCount()) {
            return new ResultVO<>(createResponseWithStatus(-6));
        }
        
        return null; // 库存充足
    }
}
