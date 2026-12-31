package com.jd.mallcoo.open.api.web.service.sms;

import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.enums.SMSType;
import com.jd.mallcoo.open.api.web.helper.SmsHelper;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.sms.entity.SMSVCode;
import com.jd.mallcoo.open.api.web.model.sms.entity.SmsRequest;
import com.jd.mallcoo.open.api.web.model.sms.entity.SmsResult;
import com.jd.mallcoo.open.api.web.repository.sms.SMSVCodeRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.Random;

/**
 * 短信服务
 * SMS Service
 */
@Slf4j
@Service
public class SMSService {

    @Autowired
    private SMSVCodeRepository smsVCodeRepository;

    @Autowired
    private SmsHelper smsHelper;

    /**
     * 发送验证码
     * 单日访问量: 300次
     *
     * @param appID       应用ID
     * @param publicKey   公钥
     * @param mallID      商场ID
     * @param mobile      手机号
     * @param smsType     短信类型
     * @param expiredTime 过期时间(分钟),默认30分钟
     * @return 响应结果
     */
    public APIResponse<Long> sendVCode(String appID, String publicKey, Long mallID, String mobile,
                                       SMSType smsType, Long expiredTime) {
        if (mallID == null || mallID <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        try {
            log.info("发送验证码开始 - MallID: {}, Mobile: {}, SMSType: {}", mallID, mobile, smsType);

            // 设置默认过期时间
            if (expiredTime == null || expiredTime <= 0) {
                expiredTime = 30L;
            }

            LocalDateTime now = LocalDateTime.now();
            LocalDateTime exTime = now.minusSeconds(60);

            // 查询最近60秒内是否已发送验证码
            SMSVCode existingCode = smsVCodeRepository.getByAppIdAndMallIdAndMobileAndSmsType(appID, mallID, mobile, smsType);
            if (existingCode != null && existingCode.getCreateTime() != null
                    && existingCode.getCreateTime().isAfter(exTime)) {
                return ResponseBuilder.create(ClientCode.TRY_AGAIN_LATER);
            }

            // 生成6位验证码
            Random random = new Random();
            String code = String.valueOf(100000 + random.nextInt(900000));

            // 调用短信服务发送验证码
            String message = String.format("尊敬的用户，您的验证码是%s，%d分钟内有效。为保障账户安全，请勿泄露。",
                    code, expiredTime);
            SmsRequest smsRequest = SmsRequest.buildCheckCode(mallID, mobile, message);
            SmsResult smsSendRes = smsHelper.singleSend(smsRequest);

            if (!smsSendRes.isSuccess()) {
                log.error("短信发送失败 - MallID: {}, Mobile: {}, Error: {}", mallID, mobile, smsSendRes.get_e());
                return ResponseBuilder.create(ClientCode.FAIL, "短信发送失败");
            }

            // 保存验证码记录到MongoDB
            SMSVCode model = new SMSVCode();
            model.setAppID(appID);
            model.setPublicKey(publicKey);
            model.setMallID(mallID);
            model.setMobile(mobile);
            model.setSmsType(smsType);
            model.setCreateTime(now);
            model.setExpiredTime(now.plusMinutes(expiredTime));
            model.setVCode(code);
            model.setId(appID + mobile + code + (smsType != null ? smsType.getCode() : 0));
            smsVCodeRepository.insert(model);

            log.info("验证码发送成功 - MallID: {}, Mobile: {}", mallID, mobile);

            return ResponseBuilder.success(0L);

        } catch (Exception ex) {
            log.error("发送验证码异常 - MallID: {}, Mobile: {}", mallID, mobile, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 发送短消息
     * 单日访问量: 300次
     *
     * @param basicInfo 基础信息
     * @param mobile    手机号
     * @param content   短信内容
     * @return 响应结果
     */
    public APIResponse<Void> sendMsg(BasicInfo basicInfo, String mobile, String content) {
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (!StringUtils.hasText(mobile) || !StringUtils.hasText(content)) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "手机号和短信内容不能为空");
        }

        try {
            log.info("发送短消息开始 - MallID: {}, Mobile: {}, ContentLength: {}",
                    basicInfo.getMallID(), mobile, content.length());

            // 调用短信服务发送短信
            SmsRequest smsRequest = SmsRequest.buildContent(basicInfo.getMallID(), mobile, content);
            SmsResult smsSendRes = smsHelper.singleSend(smsRequest);

            if (!smsSendRes.isSuccess()) {
                log.error("短信发送失败 - MallID: {}, Mobile: {}, Error: {}",
                        basicInfo.getMallID(), mobile, smsSendRes.get_e());
                return ResponseBuilder.create(ClientCode.FAIL, "短信发送失败");
            }

            log.info("短消息发送成功 - MallID: {}, Mobile: {}", basicInfo.getMallID(), mobile);

            return ResponseBuilder.success();

        } catch (Exception ex) {
            log.error("发送短消息异常 - MallID: {}, Mobile: {}",
                    basicInfo.getMallID(), mobile, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }
}
