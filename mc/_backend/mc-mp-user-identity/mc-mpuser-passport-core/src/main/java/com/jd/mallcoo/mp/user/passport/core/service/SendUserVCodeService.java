package com.jd.mallcoo.mp.user.passport.core.service;

import com.jd.mallcoo.mp.user.passport.core.dao.SendUserVCodeDao;
import com.jd.mallcoo.framework.utils.HttpUtil;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.sms.SmsRequest;
import com.jd.mallcoo.mp.user.contract.sms.SmsResponse;
import com.jd.mallcoo.mp.user.enums.SmsSendEnum;
import com.jd.mallcoo.mp.user.pojo.SendUserVCode;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Random;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/19 14:29
 */
@Service
public class SendUserVCodeService {

    @Autowired
    private SendUserVCodeDao sendUserVCodeDao;


    /**
     * 发送验证码
     *
     * @param mallId
     * @param mobile
     * @return
     */
    public void sendVCode(long mallId, String mobile) throws Exception {
        //发送前判断1分钟只能不能持续发送
        Random rad = new Random(1000);
        int code = rad.nextInt(10000);
        String message = "尊敬的用户，您的验证码是" + code + "，30分钟内有效。为保障账户安全，请勿泄露。";

        if (!sendUserVCodeDao.checkSmsSend(mallId, mobile)) {
            throw new BizException(ExceptionEnum.SEND_SMS_CODE_LATER);
        }

        SmsRequest smsRequest = new SmsRequest();
        smsRequest.setMallId(mallId);
        smsRequest.setMessage(message);
        smsRequest.setMobile(mobile);
        smsRequest.setSmsSendType(SmsSendEnum.CHECK_CODE.getCode());
        SmsResponse response = HttpUtil.post("", smsRequest, SmsResponse.class);//TODO
        if (response.getM() != 1) {
            throw new BizException(ExceptionEnum.SEND_SMS_CODE_FAILED);
        }

        SendUserVCode entity = new SendUserVCode();
        entity.setContent(message);
        entity.setMallId(mallId);
        entity.setMobile(mobile);
        entity.setSendResult("验证码发送成功,请注意查收");
        entity.setCode(String.valueOf(code));
        sendUserVCodeDao.saveSendUserVCode(entity);

    }

    /**
     * 验证短信验证码正确性
     *
     * @param mallId 商场ID
     * @param mobile 手机号
     * @param vCode  验证码
     * @return
     */
    public void verifySmsCode(long mallId, String mobile, String vCode) throws Exception {
        if (!sendUserVCodeDao.verifySmsCode(mallId, mobile, vCode)) {
            throw new BizException(ExceptionEnum.SMS_CODE_NOT_FOUND);
        }
    }
}
