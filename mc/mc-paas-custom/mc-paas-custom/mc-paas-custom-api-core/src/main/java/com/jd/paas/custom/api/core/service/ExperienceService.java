package com.jd.paas.custom.api.core.service;

import cn.hutool.core.collection.CollectionUtil;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.request.experience.ExperienceActivityDetailRequest;
import com.jd.paas.custom.api.contract.request.experience.ExperienceCardClaimRequest;
import com.jd.paas.custom.api.contract.request.page.ModuleRequest;
import com.jd.paas.custom.api.contract.response.experience.CardValidationResult;
import com.jd.paas.custom.api.contract.response.experience.ExperienceActivityDetailDTO;
import com.jd.paas.custom.api.contract.response.experience.ExperienceCardClaimDTO;
import com.jd.paas.custom.api.contract.response.experience.ExperienceCardClaimEventDTO;
import com.jd.paas.custom.api.contract.response.experience.MemberTagDTO;
import com.jd.paas.custom.api.contract.response.page.ElementDTO;
import com.jd.paas.custom.api.contract.response.page.MetaDataDTO;
import com.jd.paas.custom.api.contract.response.page.ModuleResponse;
import com.jd.paas.custom.api.core.client.crm3.CrmClient;
import com.jd.paas.custom.api.core.client.crm3.dto.CrmResponseModel;
import com.jd.paas.custom.api.core.client.crm3.dto.ExperienceCardGrantRequest;
import com.jd.paas.custom.api.core.client.usercenter.ClientUser;
import com.jd.paas.custom.api.core.client.usercenter.dto.*;
import com.jd.paas.custom.api.core.repository.mongo.experience.*;
import com.jd.paas.custom.common.enums.ExperienceBusinessStatusEnum;
import com.jd.paas.custom.common.enums.ExperiencePasswordStatusEnum;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import com.jd.paas.custom.common.utils.JsonUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceActivity;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceActivityRedemption;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceCardExchange;
import com.jd.paas.custom.pojo.mongo.experience.ExperiencePassword;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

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

    @Autowired
    private CustomPageService customPageService;

    @Autowired
    private ExperienceActivityRedemptionRepository experienceActivityRedemptionRepository;

    @Autowired
    private ExperienceRedemptionRepository experienceRedemptionRepository;

    @Autowired
    private RabbitTemplate rabbitTemplate;

    @Value("${rabbitmq.paas.custom.exchange}")
    private String customExchange;

    /**
     * 体验卡发放事件key
     */
    @Value("${rabbitmq.paas.custom.experience.routing.key}")
    private String experienceRoutingKey;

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

    public ResultVO<ExperienceCardClaimDTO> adviceClaimExperienceCard(ExperienceCardClaimRequest request) {
        ResultVO<ExperienceCardClaimDTO> experienceCardClaimDTOResultVO = claimExperienceCard(request);
        ExperienceActivity activity = experienceActivityRepository.findByStringId(request.getActivityId());
        if (activity != null) {
            if(Optional.ofNullable(activity.getSupportJump()).orElse(false) == true && activity.getJumpConfig() != null){
                ExperienceCardClaimDTO defExperienceCardClaimDto = getExperienceCardClaimDTO(experienceCardClaimDTOResultVO, activity);
                experienceCardClaimDTOResultVO.data = defExperienceCardClaimDto;
            }
        }
        return experienceCardClaimDTOResultVO;
    }

    private static ExperienceCardClaimDTO getExperienceCardClaimDTO(ResultVO<ExperienceCardClaimDTO> experienceCardClaimDTOResultVO, ExperienceActivity activity) {
        ExperienceCardClaimDTO defExperienceCardClaimDto = experienceCardClaimDTOResultVO.data;
        if (defExperienceCardClaimDto == null)
            defExperienceCardClaimDto = new ExperienceCardClaimDTO();
        ExperienceCardClaimDTO.JumpConfigDto jumpConfigDto = new ExperienceCardClaimDTO.JumpConfigDto();
        jumpConfigDto.setJumpBtnName(activity.getJumpConfig().getJumpBtnName());
        jumpConfigDto.setJumpId(activity.getJumpConfig().getJumpId());
        jumpConfigDto.setJumpUrl(activity.getJumpConfig().getJumpUrl());
        defExperienceCardClaimDto.setSupportJump(true);
        defExperienceCardClaimDto.setJumpConfig(jumpConfigDto);
        return defExperienceCardClaimDto;
    }

    public ResultVO<ExperienceCardClaimDTO> claimExperienceCard(ExperienceCardClaimRequest request) {
        String traceId = UUID.randomUUID().toString().replace("-", "");
        Long currentUserId = LoginUtil.getUserId();
        LocalDateTime currentTime = LocalDateTime.now();
        ExperienceActivity activity = null;
        Long matchedActivityRedemptionId = null;
        Long matchedRedemptionId = null;
        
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
           // validateUserEligibilityAndActivityStatus(request, currentUserId, currentTime, traceId);
            // 1. 获取用户会员信息
            UserBaseResponse<GetMallCardResponse> mallCardRes = clientUser.getMallCard(
                    new GetMallCardRequest(request.getMallId(), currentUserId, true));
            if (mallCardRes.getCode() == 403) {
                return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.NO_MEMBER_CARD.getCode()));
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
            //2026.4.17说明没有体验卡或者手动失效了体验卡
            if(mallCard.getExpireTime() != null){
                // 2. 检查是否已经兑换过
                ExperienceCardExchange existingExchange = experienceCardExchangeRepository.findUserExchange(
                        currentUserId, mallCard.getMobile(), request.getActivityId(), request.getMallId(), false);
                if (existingExchange != null) {
                    // 返回已兑换的记录 - 状态2：已领取过
                    ExperienceCardClaimDTO result = createResponseWithStatus(ExperienceBusinessStatusEnum.ALREADY_CLAIMED.getCode(), existingExchange);
                    return new ResultVO<>(result);
                }

                // 2.1 检查是否有未到期的体验卡
                ExperienceCardExchange activeCard = experienceCardExchangeRepository.findActiveUserCard(
                        currentUserId, mallCard.getMobile(), request.getMallId());
                if (activeCard != null && activeCard.getCardExpiryDate() != null &&
                        activeCard.getCardExpiryDate().isAfter(currentTime)) {
                    return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.HAS_ACTIVE_CARD.getCode()));
                }
            }

            // 3. 先校验活动基本状态
            activity = experienceActivityRepository.findByStringId(request.getActivityId());
            if (activity == null) {
                return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.ACTIVITY_NOT_FOUND.getCode()));
            }
            if (activity.getActivityStatus() == null || activity.getActivityStatus() != 1) {
                return new ResultVO<>(0, "本期活动已结束下期敬请期待");
            }
            if (activity.getRedemptionType() == null){
                return new ResultVO<>(0, "活动兑换模式是必填的");
            }

            // 4. 校验活动时间（活动是否开始/结束）
            if (activity.getActivityStartTime() != null && currentTime.isBefore(activity.getActivityStartTime())) {
                return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.ACTIVITY_NOT_STARTED.getCode()));
            }
            if (activity.getActivityEndTime() != null && currentTime.isAfter(activity.getActivityEndTime())) {
                return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.ACTIVITY_ENDED.getCode()));
            }


            // 2025.11.18 新增业态业主判断
            boolean isOwner = false;
            Long ownerTagId = null;
            ModuleResponse ownerModuleResponse = null;

            if (activity.getIndustryList() != null && !activity.getIndustryList().isEmpty()) {
                // 检查活动是否包含业主卡兑换模块
                if (!activity.getIndustryList().contains("OwnerCardExchangeSettingsModule")) {
                    logger.info("[{}] 活动不包含业主卡兑换模块，用户无法参与此活动: userId={}, cardTypeID={}",
                            traceId, currentUserId, mallCard.getCardTypeID());
                    return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.OWNER_ONLY.getCode()));
                }

                // 如果包含业主卡兑换模块，则进行业主身份验证
                ModuleRequest moduleRequest = new ModuleRequest();
                moduleRequest.setMallId(request.getMallId());
                moduleRequest.setModuleId("OwnerCardExchangeSettingsModule");
                ownerModuleResponse = customPageService.getModuleByModuleId(moduleRequest);

                // 验证业主身份并获取标签ID - 直接获取第一个元素
                if (ownerModuleResponse != null && ownerModuleResponse.getElementList() != null && !ownerModuleResponse.getElementList().isEmpty()) {
                    ElementDTO elementDTO = ownerModuleResponse.getElementList().get(0);
                    HashMap<String, MetaDataDTO> properties = elementDTO.getProperty();
                    if (properties != null) {
                        // 获取所有必要的配置项
                        MetaDataDTO ownersCardID = properties.get("OwnersCardID");
                        MetaDataDTO ownersTagID = properties.get("OwersTagID");
                        MetaDataDTO residentialMallID = properties.get("ResidentialMallID");

                        // 检查配置项是否完整
                        if (ownersCardID == null || ownersCardID.getValue() == null ||
                                ownersTagID == null || ownersTagID.getValue() == null ||
                                residentialMallID == null || residentialMallID.getValue() == null) {

                            logger.error("[{}] 业主卡兑换模块配置不完整: ownersCardID={}, ownersTagID={}, residentialMallID={}",
                                    traceId,
                                    ownersCardID != null ? ownersCardID.getValue() : "null",
                                    ownersTagID != null ? ownersTagID.getValue() : "null",
                                    residentialMallID != null ? residentialMallID.getValue() : "null");

                            return new ResultVO<>(0, "业主卡兑换模块配置不完整");
                        }
                        ownerTagId = Long.parseLong(ownersTagID.getValue());

                        long residentialMallId = Long.parseLong(residentialMallID.getValue());
                        logger.info("[{}] 获取到住宅商场ID: mallId={}", traceId, residentialMallId);

                        // 通过用户手机号查询住宅商场下的会员卡信息
                        UserBaseResponse<GetMallCardResponse> residentialCardRes = clientUser.getMallCard(
                                new GetMallCardRequest(residentialMallId, 0, null, mallCard.getMobile()));

                        // 验证查询结果
                        if (residentialCardRes.getCode() == 1) {
                            // 验证卡类型是否匹配业主卡类型
                            GetMallCardResponse residentialCard = residentialCardRes.getData();
                            if (String.valueOf(residentialCard.getCardTypeID()).equals(ownersCardID.getValue())) {
                                isOwner = true;
                            }
                        }
                    } else {
                        logger.error("[{}] 业主卡兑换模块属性为空", traceId);
                        return new ResultVO<>(0, "业主卡兑换模块配置不完整");
                    }
                } else {
                    logger.error("[{}] 业主卡兑换模块元素为空", traceId);
                    return new ResultVO<>(0, "业主卡兑换模块配置不完整");
                }

                // 如果活动需要业主身份但用户不是业主，则返回业务状态码-11
                if (!isOwner) {
                    logger.info("[{}] 用户不是业主，无法参与此活动: userId={}, cardTypeID={}",
                            traceId, currentUserId, mallCard.getCardTypeID());
                    return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.OWNER_ONLY.getCode()));
                }
            }

            // 5. 检查库存是否充足
            ResultVO<ExperienceCardClaimDTO> stockValidationResult = validateStock(activity, traceId);
            if (stockValidationResult != null) {
                return stockValidationResult;
            }

            // 6. 检查会员等级和体验卡状态
            CardValidationResult validationResult = validateMemberLevelAndCard(activity, mallCard, request, currentUserId, currentTime, traceId);
            if (validationResult.getErrorResult() != null) {
                return validationResult.getErrorResult();
            }

            // 获取匹配的会员卡名称，用于后续设置
            String matchedCardName = validationResult.getCardName();

            // 7. 校验口令或兑换码
            if (activity.getRedemptionType() ==0){
                // 校验口令
                ExperiencePassword password = experiencePasswordRepository.findByPasswordContent(request.getActivityId(),request.getPassword());
                if (password == null || password.getPublishStatus() == null || password.getPublishStatus() != ExperiencePasswordStatusEnum.ENABLED.getCode()) {
                    return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.INVALID_PASSWORD.getCode()));
                }

                // 校验口令与活动匹配
                if (!password.getActivityId().equals(request.getActivityId())) {
                    return new ResultVO<>(0, "兑换口令与活动不匹配");
                }

                // 校验口令时间
                if (password.getEffectiveStartTime() != null && currentTime.isBefore(password.getEffectiveStartTime())) {
                    return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.PASSWORD_NOT_EFFECTIVE.getCode()));
                }
                if (password.getEffectiveEndTime() != null && currentTime.isAfter(password.getEffectiveEndTime())) {
                    return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.PASSWORD_EXPIRED.getCode()));
                }
            }else {
                List<ExperienceActivityRedemption> activityRedemptions = experienceActivityRedemptionRepository.findByActivityIdAndStatusIn(request.getActivityId(), Arrays.asList(2, 3));
                if (activityRedemptions == null || activityRedemptions.isEmpty()) {
                    return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.NO_REDEMPTION_CODE.getCode()));
                }
                ExperienceActivityRedemption matchedRedemption = activityRedemptions.stream()
                        .filter(ar -> ar.getRedemptionCode().equals(request.getPassword()))
                        .findFirst()
                        .orElse(null);
                if (matchedRedemption == null) {
                    return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.REDEMPTION_CODE_ERROR.getCode()));
                }
                if (matchedRedemption.getStatus() == 3) {
                    return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.REDEMPTION_CODE_USED.getCode()));
                }
                matchedActivityRedemptionId = matchedRedemption.getId();
                matchedRedemptionId = matchedRedemption.getRedemptionId();
            }


            // 8. 调用CRM发卡
            int validDays = activity.getCardValidDays() != null ? activity.getCardValidDays() : 30;
            LocalDate cardValidStartTime = activity.getCardValidStartTime();
            LocalDate cardValidEndTime = activity.getCardValidEndTime();
            ExperienceCardGrantRequest grantRequest = new ExperienceCardGrantRequest();
            grantRequest.setMobile(mallCard.getMobile());
            grantRequest.setProjectId(request.getMallId());
            grantRequest.setMemberCardConfigId(activity.getDeployCardTypeId() != null ? activity.getDeployCardTypeId() : 0L);
            grantRequest.setDatsource(0L);
            if (activity.getDeployCardType()==1){
                grantRequest.setStartTime(currentTime.toLocalDate());
//                grantRequest.setEndTime(currentTime.plusDays(validDays).toLocalDate());
            }else {
                grantRequest.setStartTime(cardValidStartTime);

            }
            grantRequest.setEndTime(cardValidEndTime);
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
            newExchange.setIndustryList(activity.getIndustryList());
            newExchange.setUserId(currentUserId);
            newExchange.setUserName(mallCard.getUserName());
            newExchange.setUserPhone(mallCard.getMobile());
            if (activity.getRedemptionType() == 0){
                newExchange.setUsedPassword(request.getPassword());
            }else {
                newExchange.setUsedRedemption(request.getPassword());
            }
            newExchange.setCardTypeId(activity.getDeployCardTypeId());
            newExchange.setCardName(matchedCardName != null ? matchedCardName : activity.getDeployCardTypeName());
            newExchange.setCardValidDays(activity.getCardValidDays());
            if (activity.getDeployCardType()==1){
                newExchange.setCardExpiryStart(currentTime.toLocalDate());
//                newExchange.setCardExpiryDate(currentTime.plusDays(validDays));
            }else {
                newExchange.setCardExpiryStart(cardValidStartTime);
            }
            newExchange.setCardExpiryDate(cardValidEndTime.atStartOfDay());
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
                logger.info("[{}] 活动兑换数量更新成功: activityId={}, newCount={}", traceId, activity.getId(), currentExchangedCount + 1);
                if (activity.getRedemptionType() == 1 && matchedActivityRedemptionId != null) {
                    experienceActivityRedemptionRepository.updateStatusById(matchedActivityRedemptionId, 3);
                    experienceRedemptionRepository.updateStatusByCode(matchedRedemptionId, 3);
                }
            } catch (Exception e) {
                logger.error("[{}] 更新活动兑换数量失败: activityId={}", traceId, activity.getId(), e);
            }

            // 添加业主标签
            if (isOwner) {
                try {
                    AddMemberTagRequest tagRequest = new AddMemberTagRequest();
                    tagRequest.setMallID(request.getMallId());
                    tagRequest.setMobile(mallCard.getMobile());
                    tagRequest.setMemberTagIDList(List.of(ownerTagId));

                    clientUser.addMemberTag(tagRequest);
                    logger.info("[{}] 添加业主标签成功: mallId={}, mobile={}, tagId={}",
                            traceId, request.getMallId(), mallCard.getMobile(), ownerTagId);
                } catch (Exception e) {
                    logger.error("[{}] 添加业主标签失败: mallId={}, mobile={}, tagId={}",
                            traceId, request.getMallId(), mallCard.getMobile(), ownerTagId, e);
                    // 标签添加失败不影响主流程
                }
            }

            // 10. 返回成功结果
            ExperienceCardClaimDTO result = createResponseWithStatus(ExperienceBusinessStatusEnum.SUCCESS.getCode(), newExchange);

            // 11. 体验卡领取事件（异步通知下游，失败不影响主流程）
            sendExperienceCardClaimEvent(activity, newExchange);

            logger.info("[{}] 体验卡兑换成功: userId={}, activityId={}", traceId, currentUserId, activity.getId());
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
        if ((businessStatus == ExperienceBusinessStatusEnum.SUCCESS.getCode() || businessStatus == ExperienceBusinessStatusEnum.ALREADY_CLAIMED.getCode()) && exchange != null) {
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
            String traceId = UUID.randomUUID().toString().replace("-", "");
            Long currentUserId = LoginUtil.getUserId();
            LocalDateTime currentTime = LocalDateTime.now(); // 统一时间获取点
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
        response.setIndustryList(activity.getIndustryList());
        response.setDeployCardTypeId(activity.getDeployCardTypeId());
        response.setDeployCardTypeName(activity.getDeployCardTypeName());
        response.setDeployCardCount(activity.getDeployCardCount());
        response.setCardValidDays(activity.getCardValidDays());
        response.setActivityImage(activity.getActivityImage());
        response.setDisplayImage(activity.getDisplayImage());
        response.setShareTitle(activity.getShareTitle());
        response.setShareContent(activity.getShareContent());
        response.setShareEnabled(activity.getShareEnabled());
        response.setActivityStatus(activity.getActivityStatus());
        response.setSupportJump(activity.getSupportJump());
        if(activity.getJumpConfig()!=null)
            response.setJumpConfig(ModelConverterUtil.toVo(activity.getJumpConfig(), ExperienceCardClaimDTO.JumpConfigDto.class));
        //标识未领取，可以展示兑换按钮
        response.setBusinessStatus(ExperienceBusinessStatusEnum.NOT_CLAIMED.getCode());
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
     * 会员标签查询
     * @param request
     * @return
     */
    public ResultVO<MemberTagDTO> getMemberTags(BaseMallIdRequest request) {
        MemberTagDTO memberTagDTO = new MemberTagDTO();
        memberTagDTO.setHasOwnerTag(false);
        memberTagDTO.setTagList(new ArrayList<>());
        UserBaseResponse<GetMemberTagByUserIDResponse> memberTags_res = clientUser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest(request.getMallId(), LoginUtil.getUserId()));
        if(memberTags_res.getCode()!=1 || memberTags_res.getData() == null || CollectionUtils.isEmpty(memberTags_res.getData().getMemberTagList())){
            return new ResultVO<>(memberTagDTO);
        }
        // 如果包含业主卡兑换模块，则进行业主身份验证
        ModuleRequest moduleRequest = new ModuleRequest();
        moduleRequest.setMallId(request.getMallId());
        moduleRequest.setModuleId("OwnerCardExchangeSettingsModule");
        ModuleResponse moduleRes = customPageService.getModuleByModuleId(moduleRequest);

        // 验证业主身份并获取标签ID - 直接获取第一个元素
        if (moduleRes != null && CollectionUtil.isNotEmpty(moduleRes.getElementList())) {
            HashMap<String, MetaDataDTO> properties = Optional.ofNullable(moduleRes.getElementList().get(0)).orElse(new ElementDTO()).getProperty();
            if (properties != null && properties.size() > 0 && properties.containsKey("OwersTagID")) {
                // 获取所有必要的配置项
                Long ownersTagId = Long.parseLong(Optional.ofNullable(properties.get("OwersTagID").getValue()).orElse("0"));
                MemberTagModel ownerTag = memberTags_res.getData().getMemberTagList().stream().filter(e -> e.getId().longValue() == ownersTagId.longValue()).findFirst().orElse(null);
                memberTagDTO.setHasOwnerTag(ownerTag != null);
                memberTagDTO.setOwnerTag(ownerTag==null?"":ownerTag.getTagName());
            }
        }
        List<String> tags = memberTags_res.getData().getMemberTagList().stream().map(e -> e.getTagName()).collect(Collectors.toList());
        memberTagDTO.setTagList(tags);
        return new ResultVO<>(memberTagDTO);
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
                ResultVO<ExperienceCardClaimDTO> cardCheckResult = checkExistingCard(mallCard, request, currentUserId, currentTime, traceId);
                if (cardCheckResult != null) {
                    return new CardValidationResult(cardCheckResult, matchedCardName);
                }
                
                // 检查用户等级是否已达到体验卡等级
                if (config.getCardLevel() != null && mallCard.getCardLevel() >= config.getCardLevel()) {
                    logger.info("[{}] 用户等级检查失败: userLevel={}, cardLevel={}",
                        traceId, mallCard.getCardLevel(), config.getCardLevel());
                    return new CardValidationResult(new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.LEVEL_TOO_HIGH.getCode())), matchedCardName);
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
                return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.HAS_ACTIVE_CARD.getCode()));
            }
        } catch (Exception e) {
            logger.warn("[{}] 解析体验卡过期时间失败: expireTime={}", traceId, mallCard.getExpireTime(), e);
            // 如果时间解析失败，为了安全起见，认为体验卡仍然有效
            return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.HAS_ACTIVE_CARD.getCode()));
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
            return new ResultVO<>(createResponseWithStatus(ExperienceBusinessStatusEnum.OUT_OF_STOCK.getCode()));
        }
        
        return null; // 库存充足
    }

    /**
     * 发送体验卡领取事件到 RabbitMQ。
     *
     * 重构原因：
     * 1. 原代码 {@code rabbitTemplate.convertAndSend(customExchange, experienceRoutingKey, JsonUtil.obj2String(event))}
     *    中的 {@code event} 变量未定义，存在编译/运行问题；事件 payload 没有显式构建，含义不清晰。
     * 2. 消息发送是非主链路，发送异常不应影响"用户已成功领卡"的主流程，需要做异常兜底。
     * 3. 抽取为独立方法符合单一职责，便于复用、单元测试与日志聚合，
     *    与项目中已有 {@code StudentService#sendStudentVerifyEvent} 模式保持一致。
     *
     * 注意：
     * - 该方法吞掉异常但记录 ERROR 日志；如业务对一致性要求很高，
     *   后续可结合本地消息表/事务消息保证最终一致性。
     */
    private void sendExperienceCardClaimEvent(ExperienceActivity activity,
                                              ExperienceCardExchange exchange) {
        try {
            ExperienceCardClaimEventDTO event = new ExperienceCardClaimEventDTO();
            event.setExchangeId(exchange.getId());
            event.setActivityId(activity.getId());
            event.setActivityName(activity.getActivityName());
            event.setMallId(exchange.getMallid());
            event.setUserId(exchange.getUserId());
            event.setUserPhone(exchange.getUserPhone());
            event.setCardTypeId(exchange.getCardTypeId());
            event.setCardName(exchange.getCardName());
            event.setCardExpiryStart(exchange.getCardExpiryStart() != null
                    ? LocalDateTimeUtil.formatNormal(exchange.getCardExpiryStart()) : null);
            event.setCardExpiryDate(exchange.getCardExpiryDate() != null
                    ? LocalDateTimeUtil.formatNormal(exchange.getCardExpiryDate()) : null);
            event.setClaimTime(exchange.getCreateTime() != null
                    ? LocalDateTimeUtil.formatNormal(exchange.getCreateTime()) : null);
            event.setRedemptionType(activity.getRedemptionType());
            event.setUsedCode(activity.getRedemptionType() != null && activity.getRedemptionType() == 0
                    ? exchange.getUsedPassword() : exchange.getUsedRedemption());

            rabbitTemplate.convertAndSend(customExchange, experienceRoutingKey, JsonUtil.obj2String(event));
            logger.info("体验卡领取事件发送成功: exchangeId={}, activityId={}", exchange.getId(), activity.getId());
        } catch (Exception e) {
            // 事件发送失败不影响主流程（用户已成功领取体验卡）
            logger.error("体验卡领取事件发送失败: exchangeId={}, activityId={}",
                    exchange.getId(), activity.getId(), e);
        }
    }
}
