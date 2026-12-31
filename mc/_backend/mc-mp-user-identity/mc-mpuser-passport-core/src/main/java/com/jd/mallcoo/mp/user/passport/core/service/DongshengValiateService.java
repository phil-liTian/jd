package com.jd.mallcoo.mp.user.passport.core.service;

import com.jd.mallcoo.mp.user.common.utils.RSAUtils;
import com.jd.mallcoo.mp.user.contract.client.DongshengApi;
import com.jd.mallcoo.mp.user.contract.passport.DongShengQueryUserInfoRequest;
import com.jd.mallcoo.mp.user.contract.passport.dto.DongShengQueryUserInfoResponse;
import com.jd.mallcoo.mp.user.contract.passport.dto.DongShengUserDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.util.HashMap;
import java.util.Map;

/**
 * 东升验证服务类
 * 提供手机号RSA解密和接口验证功能
 */
@Service
public class DongshengValiateService {

    private static final Logger logger = LoggerFactory.getLogger(DongshengValiateService.class);


    @Autowired
    private DongshengApi dongshengApi;

    @Value("${dongsheng.privateKey:}")
    private String privateKey;


    /**
     * 验证手机号
     * @param encryptedPhone RSA加密的手机号
     * @return 验证结果
     */
    public String valiadte(String encryptedPhone) {
        try {
            String phone = null;
            // 1、先使用RSA解密手机号
            try {
                phone = RSAUtils.decryptWithUrlSafeBase64(encryptedPhone, RSAUtils.getPrivateKey(privateKey));
            } catch (Exception e) {
                logger.error("RSA decryption failed", e);
                throw new RuntimeException(e);
            }
            logger.info("手机号解密成功");

            // 2、调用接口进行查询
            String result = queryUserInfoByPhone(phone);
            logger.info("接口查询成功，手机号：{}", phone);

            return result;
        } catch (Exception e) {
            logger.error("验证过程失败", e);
            throw new RuntimeException("手机号验证失败：" + e.getMessage());
        }
    }

    /**
     * 根据手机号查询用户信息（原始方法）
     * @param phone  手机号
     * @return 用户信息JSON字符串
     */
    private String queryUserInfoByPhone(String phone) {
        String result = "<cas:serviceResponse xmlns:cas=\"http://www.yale.edu/tp/cas\">%s</cas:serviceResponse>";

        DongShengQueryUserInfoRequest request = new DongShengQueryUserInfoRequest();
        request.setPhone(phone);

        Map<String,Object> map = new HashMap<>();
        map.put("phone",phone);
        map.put("timestamp", request.getTimestamp());

        String signingString = RSAUtils.buildSigningString(map);
        try {
            String sign = RSAUtils.generateSignature(signingString, RSAUtils.getPrivateKey(privateKey));
            request.setSign(sign);
        } catch (Exception e) {
            logger.error("signature generation failed", e);
            result = String.format(result, "<cas:authenticationFailure code=\"INVALID_TICKET\">签名生成失败</cas:authenticationFailure>");
            return result;
        }

        DongShengQueryUserInfoResponse<DongShengUserDTO> dongShengUserDTODongShengQueryUserInfoResponse = dongshengApi.queryUserInfo(request);
        if (dongShengUserDTODongShengQueryUserInfoResponse.getCode() == 200) {
            result = String.format(result, "<cas:user>" + dongShengUserDTODongShengQueryUserInfoResponse.getData().getPhone() + "</cas:user>");
            return result;
        }else {
            result = String.format(result, "<cas:authenticationFailure code=\"INVALID_TICKET\">接口调用失败</cas:authenticationFailure>");
            return result;
        }
    }
}
