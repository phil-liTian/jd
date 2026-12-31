package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.mall.dao.SmsVCodeDao;
import com.jd.mallcoo.mall.enums.SmsTypeEnum;
import com.jd.mallcoo.mall.pojo.SmsVCode;
import com.jd.mallcoo.mp.user.common.DeployModel;
import com.jd.mallcoo.mp.user.common.client.proxy.OpenPlatFormApi;
import com.jd.mallcoo.mp.user.common.client.proxy.OpenSmsRequest;
import com.jd.mallcoo.mp.user.common.client.proxy.OpenSmsResponse;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.UrlUtil;
import com.jd.mallcoo.mp.user.contract.sms.GetCrmSmsConfigRequest;
import com.jd.mallcoo.mp.user.contract.sms.GetCrmSmsConfigResponse;
import com.jd.mallcoo.mp.user.contract.sms.SmsRequest;
import com.jd.mallcoo.mp.user.contract.sms.SmsResponse;
import com.jd.mallcoo.mp.user.contract.client.CrmApi;
import com.jd.mallcoo.mp.user.contract.client.SmsApi;
import com.jd.mallcoo.mp.user.contract.dto.CrmSmsConfigItemModel;
import com.jd.mallcoo.mp.user.enums.SmsSendEnum;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.HashMap;
import java.util.Map;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/8 13:41
 */
@Service
public class SmsVCodeService {

    @Autowired
    private SmsVCodeDao smsVCodeDao;

    @Resource
    private SmsApi smsApi;

    @Resource
    private CrmApi crmApi;

    @Resource
    private OpenPlatFormApi openPlatFormApi;

    private final String MP_USER = "mpuser";

    private final int CHECK_NUM_LIMIT = 5;

    /**
     * 发送短信验证码
     * @param mallId 商场
     * @param mobile 手机号
     * @param smsType 发送类型
     * @return 发送结果
     */
    public boolean sendSmsVCode(long mallId, String mobile, SmsTypeEnum smsType) {

        //验证一分钟内是否重复发送
        boolean exists = smsVCodeDao.exists(mallId, mobile, smsType.getCode());
        if (exists) {
            throw new BizException(ExceptionEnum.SEND_SMS_CODE_LATER);
        }

        int code = (int) (1000 + Math.random() * 9000);
        String message = "尊敬的用户，您的验证码是" + code + "，30分钟内有效。为保障账户安全，请勿泄露。";

        Map<String, Object> map = sendSms(mallId, mobile, message);

        boolean success = (Boolean) map.get("success");
        String sendResult = (String) map.get("sendResult");

        smsVCodeDao.delete(mallId, mobile, smsType.getCode());

        SmsVCode smsVCode = new SmsVCode();
        smsVCode.setStatus(StatusEnum.NORMAL.getCode());
        smsVCode.setMallId(mallId);
        smsVCode.setMobile(mobile);
        smsVCode.setContent(message);
        smsVCode.setSendResult(sendResult);
        smsVCode.setSmsType(smsType.getCode());
        smsVCode.setVCode(String.valueOf(code));

        smsVCodeDao.insert(smsVCode);

        return success;
    }

    /**
     * 发送验证码
     */
    private Map<String, Object> sendSms(Long mallId, String mobile, String message) {

        Map<String, Object> map = new HashMap<>();

        SmsRequest request = new SmsRequest();
        request.setMallId(mallId);
        request.setMobile(mobile);
        request.setSmsSendType(SmsSendEnum.CHECK_CODE.getCode());
        request.setSource(MP_USER);
        request.setMessage(message);

        try {
            SmsResponse response = smsApi.send(request);
            if (response == null) {
                map.put("success", false);
                map.put("sendResult", "验证码发送失败");
            } else if (response.getM() != 1) {
                map.put("success", false);
                map.put("sendResult", response.getE());
            } else {
                map.put("success", true);
                map.put("sendResult", "success");
            }
        } catch (Exception e) {
            map.put("success", false);
            map.put("sendResult", e.getMessage());
        }

        return map;
    }

    /**
     * 验证短信验证码
     */
    public void verifySmsVCode(long mallId, String mobile, SmsTypeEnum smsType, String code) throws BizException {
        SmsVCode smsVCode = smsVCodeDao.findOne(mallId, mobile, smsType.getCode());
        if (smsVCode == null) {
            throw new BizException(ExceptionEnum.SMS_CODE_NOT_FOUND);
        } else {
            if (!code.equals(smsVCode.getVCode())) {
                if (smsVCode.getCheckNumber() >= CHECK_NUM_LIMIT) {
                    smsVCodeDao.deleteOne(smsVCode.getId());
                    throw new BizException(ExceptionEnum.SMS_CODE_VERIFY_FREQUENTLY);
                } else {
                    smsVCodeDao.incrCheckNum(smsVCode.getId());
                    throw new BizException(ExceptionEnum.SMS_CODE_VERIFY_FAILED);
                }
            }
        }
    }

    public SmsVCode getLastByMobile(String mobile) {
        return smsVCodeDao.getLastByMobile(mobile);
    }
}
