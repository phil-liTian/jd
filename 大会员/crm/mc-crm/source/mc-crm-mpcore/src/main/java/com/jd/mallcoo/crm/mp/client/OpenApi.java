package com.jd.mallcoo.crm.mp.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.common.core.client.ApiClientProxy;
import com.jd.mallcoo.common.core.repository.OpenConfigRepository;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.common.encrypt.Encrypt;
import com.jd.mallcoo.crm.common.encrypt.EncryptInterceptor;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.model.usercenter.ChangeMobileV2Request;
import com.jd.mallcoo.crm.openapi.contract.OpenApiResult;
import com.jd.mallcoo.crm.openapi.contract.UpdateCategoryRequest;
import com.jd.mallcoo.crm.openapi.contract.UpdateShopRequest;
import com.jd.mallcoo.crm.pojo.OpenConfig;
import com.jd.mallcoo.crm.pojo.json.OpenConfigItem;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;

import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;

/**
 * 开放平台api
 *
 * @author yuanchengman
 * @date 2021-08-03
 */
@RetrofitClient(baseUrl = "${open.api.host}")
@Encrypt(handler = EncryptInterceptor.class)
public class OpenApi {

    public static final String APP_ID = "APPID";
    public static final String PUBLIC_KEY = "PUBLICKEY";
    public static final String PRIVATE_KEY = "PRIVATEKEY";

    @Value("${open.api.host}")
    private String openApiHost;

    @Autowired
    private ApiClientProxy apiClientProxy;

    @Autowired
    private OpenConfigRepository openConfigRepository;

    /**
     * 修改手机号
     *
     * @param request
     * @return
     */
    public OpenApiResult changeMpMobile(Long groupId, Long projectId, ChangeMobileV2Request request) {
        Map<String, String> map = getSignSetting(groupId, projectId);

        String appId = map.get(APP_ID);
        String publicKey = map.get(PUBLIC_KEY);
        String privateKey = map.get(PRIVATE_KEY);
        String result = apiClientProxy.post(StringUtils.appendIfMissing(openApiHost, "/") + "User/AdvancedInfo/v1/ChangeOnlineUserMobile",
                JsonUtil.serialize(request), appId, publicKey, privateKey);
        return JsonUtil.parseObject(result, OpenApiResult.class);
    }

    /**
     * 批量更新业态
     *
     * @param groupId    集团Id
     * @param projectId  项目Id
     * @param categories 业态列表
     * @return
     */
    public OpenApiResult batchUpdateCategory(Long groupId, Long projectId, List<UpdateCategoryRequest> categories) {
        Map<String, String> map = getSignSetting(groupId, projectId);

        String appId = map.get(APP_ID);
        String publicKey = map.get(PUBLIC_KEY);
        String privateKey = map.get(PRIVATE_KEY);

        Map<String, Object> param = new HashMap<>(1) {{
            put("CommercialList", categories);
        }};

        String result = apiClientProxy.post(StringUtils.appendIfMissing(openApiHost, "/") + "Mall/Commercial/v1/Update",
                JsonUtil.serialize(param), appId, publicKey, privateKey);
        return JsonUtil.parseObject(result, OpenApiResult.class);
    }

    /**
     * 批量更新商户
     *
     * @param groupId   集团Id
     * @param projectId 项目Id
     * @param shops     商户列表
     * @return
     */
    public OpenApiResult batchUpdateShop(Long groupId, Long projectId, List<UpdateShopRequest> shops) {
        Map<String, String> map = getSignSetting(groupId, projectId);

        String appId = map.get(APP_ID);
        String publicKey = map.get(PUBLIC_KEY);
        String privateKey = map.get(PRIVATE_KEY);

        Map<String, Object> param = new HashMap<>(1) {{
            put("ShopList", shops);
        }};

        String result = apiClientProxy.post(StringUtils.appendIfMissing(openApiHost, "/") + "Shop/v1/Update",
                JsonUtil.serialize(param), appId, publicKey, privateKey);
        return JsonUtil.parseObject(result, OpenApiResult.class);
    }

    private Map<String, String> getSignSetting(Long groupId, Long projectId) {
        OpenConfig config = openConfigRepository.getByGroupIdAndProjectId(groupId, projectId);
        OpenConfigItem configItem = Optional.ofNullable(config).filter(p -> p.getConfigItems() != null
                && p.getBizStatus() == BizStatusEnum.NORMAL.getCode())
                .map(OpenConfig::getConfigItems).orElseThrow(() -> {
                    throw new BizException(BizCodeEnum.FAIL.getCode(), "验签配置未设置或已冻结");
                });

        String appId = configItem.getAppId();
        String publicKey = configItem.getPublicKey();
        String privateKey = configItem.getPrivateKey();
        Map<String, String> map = new HashMap<>(3) {{
            put(APP_ID, appId);
            put(PUBLIC_KEY, publicKey);
            put(PRIVATE_KEY, privateKey);
        }};

        return map;
    }
}
