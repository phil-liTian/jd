package com.jd.mallcoo.open.api.web.helper;

import com.jd.mallcoo.open.api.web.model.sms.entity.SmsRequest;
import com.jd.mallcoo.open.api.web.model.sms.entity.SmsResult;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.*;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestTemplate;

/**
 * 短信发送帮助类
 * 对应C#的SmsHelper.SmsOutSideHelper
 */
@Slf4j
@Component
public class SmsHelper {

    @Autowired
    private RestTemplate restTemplate;

    @Value("${sms.3rd.url:}")
    private String smsServiceUrl;

    /**
     * 单条短信发送
     *
     * @param request 短信请求
     * @return 发送结果
     */
    public SmsResult singleSend(SmsRequest request) {
        try {
            if (smsServiceUrl == null || smsServiceUrl.isEmpty()) {
                log.warn("短信服务URL未配置(sms.3rd.url), 跳过实际发送");
                // 开发环境下模拟成功
                return SmsResult.success();
            }

            String url = smsServiceUrl.endsWith("/") ? smsServiceUrl : smsServiceUrl + "/";
            url = url + "Sms/Send";

            // 设置来源
            request.setSource(getSource());

            HttpHeaders headers = new HttpHeaders();
            headers.setContentType(MediaType.APPLICATION_JSON);
            HttpEntity<SmsRequest> entity = new HttpEntity<>(request, headers);

            log.info("发送短信请求 - URL: {}, MallID: {}, Mobile: {}", url, request.getMallID(), request.getMobile());

            ResponseEntity<SmsResult> response = restTemplate.exchange(
                    url,
                    HttpMethod.POST,
                    entity,
                    SmsResult.class
            );

            if (response.getBody() != null) {
                SmsResult result = response.getBody();
                if (!result.isSuccess()) {
                    log.error("短信发送失败 - MallID: {}, Mobile: {}, Error: {}",
                            request.getMallID(), request.getMobile(), result.get_e());
                }
                return result;
            }

            return SmsResult.fail("短信服务返回空响应");

        } catch (Exception ex) {
            log.error("短信发送异常 - MallID: {}, Mobile: {}", request.getMallID(), request.getMobile(), ex);
            return SmsResult.fail("短信发送异常: " + ex.getMessage());
        }
    }

    /**
     * 获取来源标识
     */
    private String getSource() {
        try {
            return "mc-open-host-api";
        } catch (Exception e) {
            return "Unknown";
        }
    }
}
