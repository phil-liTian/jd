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
import com.jd.mallcoo.mp.user.contract.GetCrmSmsConfigRequest;
import com.jd.mallcoo.mp.user.contract.GetCrmSmsConfigResponse;
import com.jd.mallcoo.mp.user.contract.SmsRequest;
import com.jd.mallcoo.mp.user.contract.SmsResponse;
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

    public boolean sendSmsVCode(long mallId, String mobile, SmsTypeEnum smsType) {

        boolean exists = smsVCodeDao.exists(mallId, mobile, smsType.getCode());
        if (exists) {
            throw new BizException(ExceptionEnum.SEND_SMS_CODE_LATER);
        }

        int code = (int) (1000 + Math.random() * 9000);
        String message = "尊敬的用户，您的验证码是" + code + "，30分钟内有效。为保障账户安全，请勿泄露。";

        Map map = sendSms(mallId, mobile, message);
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

    private Map sendSms(Long mallId, String mobile, String message) {
        Map map = new HashMap();
        if (DeployModel.isLocal()) {
            GetCrmSmsConfigRequest crmSmsConfigRequest = new GetCrmSmsConfigRequest();
            crmSmsConfigRequest.setProjectId(mallId);
            GetCrmSmsConfigResponse crmSmsConfigResponse = crmApi.getSmsSenderConfig(crmSmsConfigRequest);
            if(crmSmsConfigResponse.code!=1||crmSmsConfigResponse.data==null||crmSmsConfigResponse.data.data==null
                    ||crmSmsConfigResponse.data.data.getConfigItems()==null){
                map.put("success", false);
                map.put("sendResult", "获取短信配置失败");
                return map;
            }
            CrmSmsConfigItemModel crmSmsConfig = crmSmsConfigResponse.data.data.getConfigItems();
            OpenSmsRequest request = new OpenSmsRequest();
            request.setMobile(UrlUtil.urlEncode(mobile));
            request.setContent(UrlUtil.urlEncode(message));
            OpenSmsResponse response = openPlatFormApi.sendSms(request,crmSmsConfig.getAppId(),crmSmsConfig.getPublicKey(),crmSmsConfig.getPrivateKey());
            if (response == null || !"1".equals(response.getCode())) {
                map.put("success", false);
                map.put("sendResult", response.getMessage());
            }else {
                map.put("success", true);
                map.put("sendResult", "success");
            }
        } else {
            SmsRequest request = new SmsRequest();
            request.setMallId(mallId);
            request.setMobile(mobile);
            //验证码默认0
            request.setSmsSendType(SmsSendEnum.CHECK_CODE.getCode());
            request.setSource(MP_USER);
            request.setMessage(message);
            SmsResponse response = smsApi.send(request);
            if (response == null || response.getM() != 1) {
                map.put("success", false);
                map.put("sendResult", response.getE());
            }else {
                map.put("success", true);
                map.put("sendResult", "success");
            }
        }
        return map;
    }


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
}
