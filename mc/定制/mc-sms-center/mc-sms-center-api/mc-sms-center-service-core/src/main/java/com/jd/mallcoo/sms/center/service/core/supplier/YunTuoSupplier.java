package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Component;

import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2026-04-11
 */
@Component("YunTuoSupplier")
public class YunTuoSupplier extends DefaultSupplier{

    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        try {
            // 设置当前时间戳（毫秒）
            String timeStamp = String.valueOf(DateTimeUtil.ToTimestampMs(LocalDateTime.now()));
            
            // 生成签名：md5(AUTH_APPID + appSecret + AUTH_TIMESTAMP)
            String sign = generateSign(smsSetting.getUserId(), smsSetting.getPassword(), timeStamp);
            
            // 设置请求头
            List<String> headers = new ArrayList<>();
            headers.add("content-type:application/json;charset=UTF-8");
            headers.add("AUTH_APPID:" + smsSetting.getUserId());
            headers.add("AUTH_TIMESTAMP:" + timeStamp);
            headers.add("AUTH_SIGN:" + sign);
            headers.add("API_METHOD:SMS"); // 短信类型
            
            // 可选参数
            if (smsSetting.getCompanyId() != null && !smsSetting.getCompanyId().isEmpty()) {
                headers.add("DATA_SOURCE:" + smsSetting.getCompanyId());
            }
            
            http.headers = headers;
            http.contentType = "application/json;charset=UTF-8";
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getSmsContentTemplate())) {
                content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);

                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncoding())) {
                    content = UrlHelper.urlEncodeToLowerCase(content, smsSetting.getSmsNonstandard().getContentEncoding());
                } else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                    content = UrlHelper.urlEncodeToLowerCase(content);
                }
            }
            // 构建请求参数
            Map<String, Object> requestData = new HashMap<>();
            
            // 处理手机号列表
            List<Map<String, Object>> smses = new ArrayList<>();
            String[] mobiles = mobile.split(",");
            for (int i = 0; i < mobiles.length; i++) {
                Map<String, Object> sms = new HashMap<>();
                sms.put("customSmsId", timeStamp);
                sms.put("mobile", mobiles[i].trim());
                smses.add(sms);
            }
            
            requestData.put("smses", smses);
            
            // 只使用content方式发送，不使用模板编号
            requestData.put("content", content);
            
            // 扩展码（可选）
            if (smsSetting.getSmsNonstandard() != null &&
                smsSetting.getSmsNonstandard().getSmsNonstandardArgs() != null) {
                var extendedCodeArg = smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream()
                    .filter(arg -> "extendedCode".equals(arg.getName()))
                    .findFirst()
                    .orElse(null);
                
                if (extendedCodeArg != null && !extendedCodeArg.getValue().isEmpty()) {
                    requestData.put("extendedCode", extendedCodeArg.getValue());
                }
            }
            
            http.data = com.jd.mallcoo.sms.center.common.utils.JsonUtil.obj2String(requestData);
            
        } catch (Exception ex) {
            throw new com.jd.mallcoo.sms.center.common.exception.AllowException("西安短信供应商连接失败：" + ex.getMessage());
        }
    }
    
    /**
     * 生成签名：md5(AUTH_APPID + appSecret + AUTH_TIMESTAMP)
     */
    private String generateSign(String appId, String appSecret, String timeStamp) throws NoSuchAlgorithmException {
        String signStr = appId + appSecret + timeStamp;
        return Md5Helper.StrToMd5AllToLower(signStr);
    }
    
}
