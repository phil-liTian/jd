package com.phil.mall.controller;

import com.phil.mall.common.api.CommonResult;
import com.phil.mall.service.WxService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.MediaType;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.ResponseBody;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/wx")
public class WxController {

    private static final Logger LOGGER = LoggerFactory.getLogger(WxController.class);

    @Autowired
    private WxService wxService;

    /**
     * 微信服务器接入校验：签名通过则原样返回 echostr。
     */
    @GetMapping("/receive")
    public String verifyServer(@RequestParam("signature") String signature,
                               @RequestParam("timestamp") String timestamp,
                               @RequestParam("nonce") String nonce,
                               @RequestParam("echostr") String echostr) {
        if (wxService.checkSignature(signature, timestamp, nonce)) {
            return echostr;
        }
        LOGGER.warn("微信接入签名校验失败");
        return "";
    }

    /**
     * 接收微信推送的消息（明文 XML），返回被动回复 XML。
     */
    @PostMapping(value = "/receive", produces = MediaType.APPLICATION_XML_VALUE + ";charset=UTF-8")
    public String receive(@RequestBody String requestXml) {
        try {
            return wxService.handleMessage(requestXml);
        } catch (Exception e) {
            LOGGER.error("处理微信消息失败", e);
            // 返回 success 让微信不再重试
            return "success";
        }
    }

    /**
     * 校验 openid 对应的验证码。
     */
    @PostMapping("/verify")
    @ResponseBody
    public CommonResult<Boolean> verify(@RequestParam("openid") String openid,
                                        @RequestParam("code") String code) {
        try {
            boolean ok = wxService.verifyCode(openid, code);
            return ok ? CommonResult.success(true) : CommonResult.validateFailed("验证码错误或已过期");
        } catch (IllegalArgumentException e) {
            LOGGER.warn("验证码校验参数错误: {}", e.getMessage());
            return CommonResult.validateFailed(e.getMessage());
        } catch (Exception e) {
            LOGGER.error("验证码校验失败", e);
            return CommonResult.failed(e.getMessage());
        }
    }
}
