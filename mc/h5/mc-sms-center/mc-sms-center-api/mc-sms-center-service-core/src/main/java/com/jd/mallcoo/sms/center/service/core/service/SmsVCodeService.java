package com.jd.mallcoo.sms.center.service.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsVCode;
import com.jd.mallcoo.sms.center.service.contract.request.SendRequest;
import com.jd.mallcoo.sms.center.service.contract.request.SendSMSCodeRequest;
import com.jd.mallcoo.sms.center.service.contract.request.VerSMSCodeRequest;
import com.jd.mallcoo.sms.center.service.core.repository.mongo.SmsVCodeRepo;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.Random;

/**
 * @author liuxiaoqing45
 * @date 2024-08-08
 */
@Service
public class SmsVCodeService {

    @Autowired
    private SmsVCodeRepo smsVCodeRepo;

    @Autowired
    private  SmsService smsService;

    /**
     * 发送验证码
     * @param request
     * @return
     */
    public BizResult SendSMSCode(SendSMSCodeRequest request) {
        //region 获取验证码
        Random random = new Random();
        char[] numbers = new char[]{'0', '1', '2', '3', '4', '5', '6', '7', '8', '9'};
        StringBuilder vCode = new StringBuilder();
        int length = request.getCodeNumber();// 验证码长度
        for (int i = 0; i < length; i++) {
            int index = random.nextInt(numbers.length); // 随机选择一个数字的索引
            vCode.append(numbers[index]); // 将随机数字添加到验证码字符串中
        }
        String verificationCode = vCode.toString();
        //endregion
        //region 插入数据库
        SmsVCode smsVCode=new SmsVCode();
        smsVCode.setMallId(request.getMallId());
        smsVCode.setCode(verificationCode);
        smsVCode.setMobile(request.getMobile());
        smsVCode.setBusinessType(request.getBusinessType());
        smsVCode.setCreateTime(LocalDateTime.now());
        smsVCode.setExpireTime(request.getExpireTime());
        smsVCode.setContent(MessageFormat.format(request.getContent(),verificationCode));
        smsVCodeRepo.save(smsVCode);
        //批量把之前的数据过期时间修改成当前时间
        smsVCodeRepo.batchUpdateExpireTime(smsVCode.getMallId(), smsVCode.getBusinessType(), smsVCode.getMobile(), smsVCode.getId());
        //endregion
        SendRequest sendRequest=new SendRequest();
        sendRequest.setMallId(smsVCode.getMallId());
        sendRequest.setSource("SMSCenter-验证码");
        sendRequest.setSmsSendType(0);
        sendRequest.setMessage(smsVCode.getContent());
        sendRequest.setMobile(smsVCode.getMobile());
        try {
            smsService.send(sendRequest,sendRequest.getSmsSendType());
            return new BizResult(1,"发送成功");
        } catch (Exception ex) {
            return new BizResult(0,"短信发送失败");
        }
    }

    /**
     * 验证验证码
     * @param request
     * @return
     */
    public BizResult VerSMSCode(VerSMSCodeRequest request){
         var smsVCode=smsVCodeRepo.getLastCode(request.getMallId(), request.getBusinessType(), request.getMobile(), request.getCode());
         if(smsVCode==null){
             return new BizResult(0,"验证码错误");
         }
         if(smsVCode.getExpireTime().isBefore(LocalDateTime.now()))
         {
             return new BizResult(0,"验证码已过期");
         }
         return new BizResult();
    }
}
