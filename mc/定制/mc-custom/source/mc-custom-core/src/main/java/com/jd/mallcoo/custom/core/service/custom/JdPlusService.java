package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.RSAUtil;
import com.jd.mallcoo.custom.core.client.jd.dto.JdCardLevelConfig;
import com.jd.mallcoo.custom.core.client.jd.dto.JdPlusAppConfig;
import com.jd.mallcoo.custom.core.config.JdConfig;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.open.api.sdk.DefaultJdClient;
import com.jd.open.api.sdk.request.JD_PLUS.PlusGetPlusStatusByMobileRequest;
import com.jd.open.api.sdk.response.JD_PLUS.PlusGetPlusStatusByMobileResponse;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.security.PublicKey;
import java.util.HashMap;
import java.util.Map;

/**
 * 京东Plus服务类
 *
 * @author qianbingshun
 * @date 2026-06-22
 */
@Service
public class JdPlusService extends ServiceBase {

    /**
     * 京东Plus应用配置Key
     */
    private static final String CONFIG_KEY_JD_PLUS_APP = "JD_PLUS_APP";

    /**
     * 京东卡级配置Key
     */
    private static final String CONFIG_KEY_JD_CARD_LEVEL = "JD_CARD_LEVEL";

    /**
     * Plus会员结果码(3001表示是Plus会员)
     */
    private static final Integer IS_PLUS_MEMBER = 3001;

    @Autowired
    private JdConfig jdConfig;

    /**
     * 检查用户是否为京东Plus会员
     *
     * @param mallId 商场ID
     * @param mobile 手机号
     * @return true-是Plus会员 false-不是Plus会员
     */
    public boolean checkIsJdPlus(Long mallId, String mobile) {
        logger.info("checkIsJdPlus start, mallId:{}, mobile:{}", mallId, mobile);

        if (mallId == null || StringUtils.isBlank(mobile)) {
            logger.warn("checkIsJdPlus参数无效，mallId:{}, mobile:{}", mallId, mobile);
            return false;
        }

        try {
            // 获取京东Plus应用配置
            JdPlusAppConfig plusAppConfig = getJdPlusAppConfig(mallId);
            if (plusAppConfig == null || StringUtils.isBlank(plusAppConfig.getAppKey())) {
                logger.warn("商场{}未配置京东Plus应用参数", mallId);
                return false;
            }

            // 加密手机号
            String encryptedMobile = encryptMobile(mobile);
            if (StringUtils.isBlank(encryptedMobile)) {
                logger.warn("手机号加密失败，mobile:{}", mobile);
                return false;
            }

            // 创建京东客户端
            String serverUrl = jdConfig.getApiGateway();
            DefaultJdClient client = new DefaultJdClient(serverUrl, null,
                    plusAppConfig.getAppKey(), plusAppConfig.getAppSecret());

            // 构建请求
            PlusGetPlusStatusByMobileRequest request = new PlusGetPlusStatusByMobileRequest();
            request.setMobile(encryptedMobile);
            request.setSystemId(plusAppConfig.getSystemId());

            logger.info("checkIsJdPlus call jingdong.plus.getPlusStatusByMobile, mallId:{}, mobile:{}",
                    mallId, mobile);

            // 执行请求
            logger.info("checkIsJdPlus call jingdong.plus.getPlusStatusByMobile request: {}", JSON.toJSONString(request));
            PlusGetPlusStatusByMobileResponse response = client.execute(request);
            logger.info("checkIsJdPlus response, mallId:{}, mobile:{}, result:{}", mallId, mobile, response != null ? JSON.toJSONString(response) : "null");

            // 判断是否是plus会员（resultCode==3001）
            if (response.getPllusPinsStatusResult() != null && IS_PLUS_MEMBER.equals(response.getPllusPinsStatusResult().getResultCode())) {
                return true;
            }

            logger.info("用户mobile:{}不是京东Plus会员", mobile);
            return false;

        } catch (Exception e) {
            logger.error("查询京东Plus状态异常，mallId:{}, mobile:{}", mallId, mobile, e);
            return false;
        }
    }

    /**
     * 获取京东Plus应用配置
     *
     * @param mallId 商场ID
     * @return 京东Plus应用配置
     */
    public JdPlusAppConfig getJdPlusAppConfig(Long mallId) {
        return getExtConfig(mallId, CONFIG_KEY_JD_PLUS_APP, configValue -> {
            if (StringUtils.isBlank(configValue)) {
                return null;
            }
            return JSONObject.parseObject(configValue, JdPlusAppConfig.class);
        });
    }

    /**
     * 获取京东卡级配置
     *
     * @param mallId 商场ID
     * @return 京东卡级配置
     */
    public JdCardLevelConfig getJdCardLevelConfig(Long mallId) {
        return getExtConfig(mallId, CONFIG_KEY_JD_CARD_LEVEL, configValue -> {
            if (StringUtils.isBlank(configValue)) {
                // 返回默认配置
                return new JdCardLevelConfig();
            }
            return JSONObject.parseObject(configValue, JdCardLevelConfig.class);
        });
    }

    /**
     * 加密手机号
     *
     * @param mobile 手机号
     * @return 加密后的字符串
     */
    private String encryptMobile(String mobile) {
        try {
            String publicKeyStr = jdConfig.getPlusPublicKey();
            if (StringUtils.isBlank(publicKeyStr)) {
                logger.error("京东Plus公钥未配置");
                return null;
            }
            return RSAUtil.encryptForBase64(jdConfig.getPlusPublicKey(), mobile.getBytes());
        } catch (Exception e) {
            logger.error("手机号加密失败", e);
            return null;
        }
    }
}
