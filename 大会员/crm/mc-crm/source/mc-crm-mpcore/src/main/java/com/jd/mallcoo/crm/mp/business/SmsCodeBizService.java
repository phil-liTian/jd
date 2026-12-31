package com.jd.mallcoo.crm.mp.business;

import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.CrmServiceApi;
import com.jd.mallcoo.crm.mp.repository.OrganizeRepository;
import com.jd.mallcoo.crm.mp.repository.SmsCodeRepository;
import com.jd.mallcoo.crm.mp.repository.UserRepository;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.pojo.SmsCode;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
@Service
public class SmsCodeBizService {

    @Resource
    private SmsCodeRepository smsCodeRepository;

    @Resource
    private OrganizeRepository organizeRepository;

    @Autowired
    private UserRepository userRepository;

    @Resource
    private CrmServiceApi crmServiceApi;

    @Autowired
    private MessageKeeperContext messageKeeperContext;

    public boolean sendSmsCode(Long groupId, Long projectId, String mobile, Integer smsType) {
        Organize organize = organizeRepository.selectById(groupId);
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS);
        }

        int random = (int) ((Math.random() * 9 + 1) * 100000);
        String content = "尊敬的用户，您的验证码是" + random + "，30分钟内有效。为保障账户安全，请勿泄露。";

        SmsCode smsCode = smsCodeRepository.selectByMobile(groupId, mobile, smsType);
        if (smsCode != null) {
            LocalDateTime extime = LocalDateTime.now().plusSeconds(-60);
            if (smsCode.getCreateTime().isAfter(extime)) {
                throw new BizException(MpBizCodeEnum.SEND_SMS_CODE_RETRY_AFTER_60_SECOND);
            }
        }

        String sendResult = "成功";
        try {
            return messageKeeperContext.getKeeper(MessageTypeEnum.SMS_BIZ_MSG)
                    .save(MessageBuilder.buildSmsMsg(groupId, projectId, mobile, content));
        } catch (Exception e) {
            sendResult = e.getMessage();
            throw new BizException(MpBizCodeEnum.SEND_SMS_CODE_FAILED.getCode(), e.getMessage());
        } finally {
            SmsCode insertSmsCode = new SmsCode();
            insertSmsCode.setGroupId(groupId);
            insertSmsCode.setProjectId(projectId);
            insertSmsCode.setMobile(mobile);
            insertSmsCode.setCode(String.valueOf(random));
            insertSmsCode.setContent(content);
            insertSmsCode.setSendResult(sendResult);
            insertSmsCode.setSmsType(smsType);
            insertSmsCode.setExpiredTime(LocalDateTime.now().plusMinutes(30));
            smsCodeRepository.insert(insertSmsCode);
        }
    }

    public BizResult verifySmsCode(Long groupId, String mobile, String code, Integer smsType) {
        SmsCode smsCode = smsCodeRepository.selectByCode(groupId, mobile, code, smsType);
        if (smsCode == null) {
            return new BizResult(MpBizCodeEnum.SMS_CODE_NOT_EXISTS_OR_EXPRIED.getCode(), MpBizCodeEnum.SMS_CODE_NOT_EXISTS_OR_EXPRIED.getDesc());
        }

        return new BizResult();
    }
}
