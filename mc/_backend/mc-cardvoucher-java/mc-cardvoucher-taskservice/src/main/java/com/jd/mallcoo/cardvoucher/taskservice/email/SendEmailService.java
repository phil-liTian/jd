package com.jd.mallcoo.cardvoucher.taskservice.email;

import com.jd.mallcoo.cardvoucher.enums.CodeEnum;
import com.jd.mallcoo.cardvoucher.taskservice.email.request.SendEmailRequest;
import com.jd.mallcoo.cardvoucher.taskservice.email.response.EmailResponseBase;
import com.jd.mallcoo.cardvoucher.taskservice.email.response.SendEmailModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.web.client.RestTemplate;

import java.util.function.Supplier;

/**
 * 发送邮件服务
 * 对应 C#: SendEmailService
 */
@Slf4j
@Service
public class SendEmailService {


    @Autowired
    private RestTemplate restTemplate;

    /**
     * 邮件服务基础URL
     */
    private String emailServiceUrl = "http://email-service";

    private SendEmailService() {
    }

    /**
     * 推送邮件
     *
     * @param request 发送邮件请求
     * @return 发送结果
     */
    public ResultVO<String> send(SendEmailRequest request) {
        ResultVO<String> result = new ResultVO<>();
        result.code = CodeEnum.SUCCESS.getCode();
        result.msg = "Success";

        try {
            String url = emailServiceUrl + "/mail/mailSend";
            EmailResponseBase<SendEmailModel> response = restTemplate.postForObject(url, request, EmailResponseBase.class);

            if (response == null) {
                result.code = CodeEnum.FAIL.getCode();
                result.msg = "邮件服务无响应";

            } else if (response.getCode() != 1) {
                result.code = CodeEnum.FAIL.getCode();
                result.msg = response.getMessage();
            } else if (response.getData() == null || response.getData().getStatus() != 1) {
                result.code = CodeEnum.FAIL.getCode();
                result.msg = response.getData() != null ? response.getData().getErrReason() : "发送邮件失败";
            }
        } catch (Exception ex) {
            log.error("SendEmailService send error", ex);
            result.code = CodeEnum.FAIL.getCode();
            result.msg = ex.getMessage();
        }

        return result;
    }

}
