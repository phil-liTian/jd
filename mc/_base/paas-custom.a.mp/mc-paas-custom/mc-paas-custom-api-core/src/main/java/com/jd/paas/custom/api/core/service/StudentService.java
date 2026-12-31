package com.jd.paas.custom.api.core.service;

import cn.hutool.core.date.DatePattern;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.request.QueryVerifyPageConfigRequest;
import com.jd.paas.custom.api.contract.request.StudentVerifyRequest;
import com.jd.paas.custom.api.contract.response.StudentVerifyEventDTO;
import com.jd.paas.custom.api.contract.response.StudentVerifyResultDTO;
import com.jd.paas.custom.api.contract.response.VerifyPageConfigDTO;
import com.jd.paas.custom.api.core.client.medal.ClientMedal;
import com.jd.paas.custom.api.core.client.medal.dto.GrantMedalByMobileForOpenRequest;
import com.jd.paas.custom.api.core.client.medal.dto.GrantMedalByMobileForOpenResponse;
import com.jd.paas.custom.api.core.client.medal.dto.MedalBaseResponse;
import com.jd.paas.custom.api.core.client.op.ClientOpService;
import com.jd.paas.custom.api.core.client.op.dto.BaseWXAPIResponse;
import com.jd.paas.custom.api.core.client.op.dto.GetMiniAccessTokenRequest;
import com.jd.paas.custom.api.core.client.op.dto.StudentVerificationResult;
import com.jd.paas.custom.api.core.client.usercenter.ClientUser;
import com.jd.paas.custom.api.core.client.usercenter.dto.GetMallCardRequest;
import com.jd.paas.custom.api.core.client.usercenter.dto.GetMallCardResponse;
import com.jd.paas.custom.api.core.client.usercenter.dto.UserBaseResponse;
import com.jd.paas.custom.api.core.repository.mongo.AutoIncrementedRepository;
import com.jd.paas.custom.api.core.repository.mongo.StudentVerifyRecordRepository;
import com.jd.paas.custom.api.core.repository.mongo.VerifyPageSettingRepository;
import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.enums.OperatorTypeEnum;
import com.jd.paas.custom.common.enums.VerifySourceEnum;
import com.jd.paas.custom.common.enums.VerifyStatusEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.JsonUtil;
import com.jd.paas.custom.common.utils.McHttpUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.pojo.mongo.student.StudentVerifyRecord;
import com.jd.paas.custom.pojo.mongo.student.VerifyPageSetting;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 10:55
 * @Desc 学生服务
 */
@Service
public class StudentService {
    @Autowired
    private StudentVerifyRecordRepository studentVerifyRecordRepository;
    @Autowired
    private VerifyPageSettingRepository verifyPageSettingRepository;
    @Autowired
    private ClientOpService clientOpService;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;
    @Autowired
    private ClientMedal clientMedal;
    @Autowired
    private RedissonClient redissonClient;
    @Autowired
    private RabbitTemplate rabbitTemplate;

    public BizResult<VerifyPageConfigDTO> verifyPageConfig(QueryVerifyPageConfigRequest request) {
        VerifyPageSetting setting = verifyPageSettingRepository.queryByMallId(request.getMallId());
        if (setting == null)
            return BizResultUtil.fail("学生认证配置不存在");
        VerifyPageConfigDTO pageDto = ModelConverterUtil.toVo(setting, VerifyPageConfigDTO.class);
        StudentVerifyRecord validVerifyRecord = studentVerifyRecordRepository.findValidVerifyRecord(request.getMallId(), LoginUtil.getUserId());
        if (validVerifyRecord != null) {
            pageDto.setVerified(true);
            pageDto.setVerifyDate(LocalDateTimeUtil.format(validVerifyRecord.getCreateTime(), DatePattern.NORM_DATE_PATTERN));
        }
        return BizResultUtil.success(pageDto);
    }

    @Value("${rabbitmq.paas.custom.exchange}")
    private String customExchange;

    @Value("${rabbitmq.paas.custom.student.verify.routing.key}")
    private String studentVerifyRoutingKey;

    public BizResult<StudentVerifyResultDTO> studentVerify(StudentVerifyRequest request) {
        if (StringUtils.isBlank(request.getAppId()) || StringUtils.isBlank(request.getMiniOpenId()))
            return BizResultUtil.fail("appId、miniOpenId均不能为空");
        // 查询会员信息
        UserBaseResponse<GetMallCardResponse> mallCard_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(), LoginUtil.getUserId()));
        if (mallCard_res.getCode() != 1)
            return BizResultUtil.fail(mallCard_res.getCode(), "会员无效," + mallCard_res.getMessage());
        // 认证配置
        VerifyPageSetting setting = verifyPageSettingRepository.queryByMallId(request.getMallId());
        if (setting == null)
            return BizResultUtil.fail("学生认证配置不存在");
        if (setting.getAdvancedConfig() == null || StringUtils.isBlank(setting.getAdvancedConfig().getMedalId())) {
            return BizResultUtil.fail("学生勋章ID未配置");
        }

        RLock lock = redissonClient.getLock(String.format("%s:%s_%s", "verify", request.getMallId(), LoginUtil.getUserId()));
        try {
            lock.lock();
            // 查询认证状态
            StudentVerifyRecord validVerifyRecord = studentVerifyRecordRepository.findValidVerifyRecord(request.getMallId(), LoginUtil.getUserId());
            if (validVerifyRecord != null) {
                return BizResultUtil.fail("您已认证，无需重复认证");
            }

            StudentVerifyRecord newRecord = saveStudentVerifyRecord(mallCard_res.getData(),
                    setting.getAdvancedConfig().getMedalId(), request);
            
            // 认证成功发送rabbitmq事件
            sendStudentVerifyEvent(newRecord);
        } catch (Exception ex) {
            return BizResultUtil.fail(ex.getMessage());
        } finally {
            lock.unlock();
        }

        return BizResultUtil.success(new StudentVerifyResultDTO(true));
    }

    private void sendStudentVerifyEvent(StudentVerifyRecord record) {
        // 创建消息对象，可以根据需要包含更多信息
        StudentVerifyEventDTO event = new StudentVerifyEventDTO();
        event.setMallId(record.getMallId());
        event.setBeInvitedUserId(record.getUserId());
        event.setAuthTime(record.getCreateTime());
        VerifySourceEnum anEnum = CommonEnum.getEnum(record.getVerifySource(), VerifySourceEnum.class);
        event.setAuthSource(anEnum.getCode());
        event.setAuthSourceDesc(anEnum.getDesc());
        event.setInviteUserId(0L);
        if(anEnum == VerifySourceEnum.INVITED) {
            event.setInviteUserId(Long.parseLong(record.getCustomParam()));
        }
        event.setCustomParam(record.getCustomParam());
        // 发送消息到RabbitMQ
        rabbitTemplate.convertAndSend(customExchange, studentVerifyRoutingKey, JsonUtil.obj2String(event));
    }

    private boolean sendMedal(long mallId, String mobile, long medalId) {
        GrantMedalByMobileForOpenRequest grantMedalByMobileForOpenRequest = new GrantMedalByMobileForOpenRequest();
        grantMedalByMobileForOpenRequest.setMallID(mallId);
        grantMedalByMobileForOpenRequest.setMedalID(medalId);
        grantMedalByMobileForOpenRequest.setMobile(mobile);
        MedalBaseResponse<GrantMedalByMobileForOpenResponse> grantMedalResponse = clientMedal.grantMedalByMobile(grantMedalByMobileForOpenRequest);
        if (grantMedalResponse.getCode() != 1)
            throw new BizException("勋章发放失败," + grantMedalResponse.getMessage());
        return true;
    }

    private StudentVerifyRecord saveStudentVerifyRecord(GetMallCardResponse mallCard, String medalId, StudentVerifyRequest request) {
        // 实现学生认证逻辑
        validateStudentInfo(request);
        // 发放勋章
        sendMedal(request.getMallId(),
                mallCard.getMobile(), Long.parseLong(medalId));
        // 保存认证记录
        StudentVerifyRecord studentVerifyRecord = new StudentVerifyRecord();
        studentVerifyRecord.setMallId(mallCard.getMallID());
        String nextCode = autoIncrementedRepository.getNextCode("SVR", "StudentVerifyRecord", "VerifyNo", "0000000");
        studentVerifyRecord.setVerifyNo(nextCode);
        studentVerifyRecord.setUserId(LoginUtil.getUserId());
        studentVerifyRecord.setCardNo(mallCard.getCardNo());
        studentVerifyRecord.setMobile(mallCard.getMobile());
        studentVerifyRecord.setVerifySource(VerifySourceEnum.USER.getCode());
        studentVerifyRecord.setCustomParam("");
        if (request.getInviteUserId() != null && request.getInviteUserId().longValue() > 0) {
            studentVerifyRecord.setCustomParam(request.getInviteUserId().toString());
            studentVerifyRecord.setVerifySource(VerifySourceEnum.INVITED.getCode());
        } else if (StringUtils.isNotBlank(request.getScanParam())) {
            studentVerifyRecord.setCustomParam(request.getScanParam());
            studentVerifyRecord.setVerifySource(VerifySourceEnum.SCAN.getCode());
        }
        studentVerifyRecord.setOperatorType(OperatorTypeEnum.Certify.getCode());
        studentVerifyRecord.setVerifyStatus(VerifyStatusEnum.PASSED.getCode());
        studentVerifyRecord.setStartTime(LocalDateTime.now().withHour(0).withMinute(0).withSecond(0));
        studentVerifyRecord.setEndTime(studentVerifyRecord.getStartTime().plusDays(180));
        studentVerifyRecord.setMedalId(medalId);
        studentVerifyRecord.setCreatorId(mallCard.getUID());
        studentVerifyRecord.setCreator(mallCard.getUserName());
        studentVerifyRecord.setCreateTime(LocalDateTime.now());
        studentVerifyRecord.setUpdatorId(mallCard.getUID());
        studentVerifyRecord.setUpdator(mallCard.getUserName());
        studentVerifyRecord.setUpdateTime(LocalDateTime.now());
        studentVerifyRecord.setBizStatus(1);
        studentVerifyRecord.setDel(false);
        studentVerifyRecordRepository.save(studentVerifyRecord);
        return studentVerifyRecord;
    }

    private boolean validateStudentInfo(StudentVerifyRequest request) {
        // 查询token
        BaseWXAPIResponse<String> token_res = clientOpService.GetMiniAccessToken(new GetMiniAccessTokenRequest(request.getMallId(), request.getAppId()));
        if (token_res.getCode() != 1)
            throw new BizException("获取token失败," + token_res.getMessage());
        // 调用微信接口
        String checkRequest = String.format("{\"openid\":\"%s\",\"wx_studentcheck_code\":\"%s\"}",
                request.getMiniOpenId(), request.getStudentCheckCode());
        StudentVerificationResult ver_result = new McHttpUtil<StudentVerificationResult>().post("https://api.weixin.qq.com/intp/quickcheckstudentidentity?access_token=" + token_res.getData(), checkRequest, StudentVerificationResult.class);
        if (ver_result.getErrCode() != 0) {
            throw new BizException("学生认证失败," + ver_result.getErrMsg());
        }
        if (ver_result.getBindStatus() != 3) {
            throw new BizException("未完成学生认证流程");
        }
        return true;
    }
}



