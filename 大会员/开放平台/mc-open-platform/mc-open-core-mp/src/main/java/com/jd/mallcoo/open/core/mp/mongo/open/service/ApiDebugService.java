package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.fasterxml.jackson.databind.node.ObjectNode;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.common.utils.JsonConvert;
import com.jd.mallcoo.open.contract.mpapi.ApiDebugRequest;
import com.jd.mallcoo.open.contract.mpapi.GetAppKeyRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiDebugKeyDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiDebugResultDTO;
import com.jd.mallcoo.open.contract.proxy.client.OpenApiService;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.core.mp.mongo.open.service.debug.ApiDebugPayload;
import com.jd.mallcoo.open.core.mp.mongo.open.service.debug.ApiDebugUrl;
import com.jd.mallcoo.open.model.mongo.open.entity.App;
import com.jd.mallcoo.open.model.mongo.open.entity.AppKey;
import com.jd.mallcoo.open.repository.open.AppKeyRepository;
import com.jd.mallcoo.open.repository.open.AppRepository;
import com.jd.mallcoo.open.repository.open.DeveloperInfoRepository;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.bson.types.ObjectId;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.time.OffsetDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Map;
import java.util.UUID;
import java.util.stream.Collectors;

/**
 * 在线调试 V2 业务服务。
 *
 * <p>接口参数定义复用原有接口详情；这里只负责应用密钥查询、服务端签名和目标接口调用。
 */
@Service
public class ApiDebugService {

    /** 原调试链路的 OpenApiInterceptor 从 ThreadLocal 读取这四个请求头。 */
    private static final String[] SIGN_HEADERS = {"AppID", "PublicKey", "TimeStamp", "Sign"};

    private final AppRepository appRepository;
    private final AppKeyRepository appKeyRepository;
    private final DeveloperInfoRepository developerInfoRepository;
    private final OpenApiService openApiService;

    public ApiDebugService(AppRepository appRepository,
                           AppKeyRepository appKeyRepository,
                           DeveloperInfoRepository developerInfoRepository,
                           OpenApiService openApiService) {
        this.appRepository = appRepository;
        this.appKeyRepository = appKeyRepository;
        this.developerInfoRepository = developerInfoRepository;
        this.openApiService = openApiService;
    }

    /**
     * 查询应用可用签名密钥。
     *
     * <p>前端选择应用后调用。返回密钥编号、公钥和展示名称；私钥不返回。
     */
    public BizResult<ApiDebugKeyDTO> getAppKeyList(GetAppKeyRequest request) {
        App app = getValidApp(request.getAppId());
        ApiDebugKeyDTO result = new ApiDebugKeyDTO();
        result.setKeys(getKeys(app));
        return BizResultBuilder.Success(result);
    }

    /**
     * 执行在线调试。
     *
     * <p>不再查询接口配置。前端提交原始接口地址，服务端把域名转换为内部 openapi 地址后调用；
     * 返回给前端的请求快照始终使用原始接口地址。
     */
    public BizResult<ApiDebugResultDTO> debugApiConfig(ApiDebugRequest request) {
        // 1. 校验应用和密钥。前端只提交密钥编号，私钥始终留在服务端。
        App app = getValidApp(request.getAppId());
        if (app.getSource() == 1 && !StringUtils.hasText(app.getOuterAppId())) {
            throw new BizException(0, "魔方应用尚未配置外部 AppID");
        }
        AppKey key = getValidKey(app, request.getCredentialRef());

        // 2. 解析请求体。解析结果保留原始数值精度，避免大整数被转成 double。
        ObjectNode body = ApiDebugPayload.parse(request.getBodyText());

        // 3. 原始地址只做格式校验；内部转换地址仅服务端使用，不返回前端。
        String debugUrl = buildDebugUrl(request.getApiUrl());

        // 4. 生成签名后的请求快照，页面展示和复制都使用原始地址。
        ApiDebugResultDTO result = new ApiDebugResultDTO();
        result.setExecutionId(UUID.randomUUID().toString());
        result.setStartedAt(OffsetDateTime.now().toString());
        result.setTimeStamp(getTimeStamp());
        result.setRequest(signRequest(request.getApiUrl(), debugUrl, request.getMethod(), app, key, body, result.getTimeStamp()));
        result.setSign(getSign(app, result.getRequest()));

        // 5. 调用目标接口。即使调用失败，也返回结构化结果，方便页面展示错误信息。
        long startTime = System.nanoTime();
        try {
            result.setResponse(callTargetApi(debugUrl, result.getRequest()));
            result.setOutcome("RESPONSE_RECEIVED");
        } catch (Exception e) {
            result.setOutcome("EXECUTION_FAILED");
            result.setErrorCode("CALL_FAILED");
            result.setErrorMessage("调试调用失败；请求可能已经到达目标服务，请核实业务结果");
        }
        result.setDurationMs((System.nanoTime() - startTime) / 1000000);
        return BizResultBuilder.Success(result);
    }

    /**
     * 把前端传入的原始接口地址转换为内部 openapi 调用地址。
     */
    private String buildDebugUrl(String apiUrl) {
        try {
            return ApiDebugUrl.buildDebugUrl(apiUrl);
        } catch (Exception e) {
            throw new BizException(0, "接口地址无效");
        }
    }

    /**
     * 查询并校验应用：应用必须存在、启用、在有效期内，且所属开发者可用。
     */
    private App getValidApp(String appId) {
        if (!ObjectId.isValid(appId == null ? "" : appId)) {
            throw new BizException(0, "请选择有效应用");
        }

        App app = appRepository.getById(appId);
        if (app == null || app.getState() != 1) {
            throw new BizException(0, "应用不存在或已停用");
        }
        if (!isAppInValidTime(app)) {
            throw new BizException(0, "应用不在有效期内");
        }

        var developer = developerInfoRepository.getById(app.getDevId());
        if (developer == null || developer.getState() != 1) {
            throw new BizException(0, "应用所属开发者不可用");
        }

        return app;
    }

    /**
     * 判断非永久应用是否在有效期内。
     */
    private boolean isAppInValidTime(App app) {
        if (app.getIsPerpetual()) {
            return true;
        }

        LocalDateTime now = LocalDateTime.now();
        return app.getBeginTime() != null
                && app.getEndTime() != null
                && !now.isBefore(app.getBeginTime())
                && now.isBefore(app.getEndTime());
    }

    /**
     * 查询应用可用密钥列表。
     */
    private List<ApiDebugKeyDTO.Key> getKeys(App app) {
        return appKeyRepository.findListByAppIdAndDevId(app.getDevId(), app.getId()).stream()
                .filter(key -> isValidKey(key, app.getSource()))
                .map(this::toKey)
                .collect(Collectors.toList());
    }

    /**
     * 把密钥实体转换成前端可展示的选项；公钥用于选择核对，不包含私钥。
     */
    private ApiDebugKeyDTO.Key toKey(AppKey key) {
        ApiDebugKeyDTO.Key result = new ApiDebugKeyDTO.Key();
        result.setRef(Long.toString(key.getId()));
        result.setLabel("密钥 #" + key.getId());
        result.setPublicKey(key.getPublicKey());
        return result;
    }

    /**
     * 按前端传来的密钥编号查找密钥，并确认它仍属于当前应用且可用。
     */
    private AppKey getValidKey(App app, String credentialRef) {
        return appKeyRepository.findListByAppIdAndDevId(app.getDevId(), app.getId()).stream()
                .filter(key -> Long.toString(key.getId()).equals(credentialRef))
                .filter(key -> isValidKey(key, app.getSource()))
                .findFirst()
                .orElseThrow(() -> new BizException(0, "所选密钥不属于该应用或已失效，请重新选择"));
    }

    /**
     * 判断密钥是否可用于调试。
     *
     * <p>永久密钥直接可用；普通开放平台的临时密钥需要在有效期内；魔方协议不使用临时密钥。
     */
    private boolean isValidKey(AppKey key, int source) {
        if (!StringUtils.hasText(key.getPrivateKey()) || !StringUtils.hasText(key.getPublicKey())) {
            return false;
        }
        if (!key.getIsTemporary()) {
            return true;
        }
        if (source == 1) {
            return false;
        }

        LocalDateTime now = LocalDateTime.now();
        return key.getAnnulTime() != null
                && now.isBefore(key.getAnnulTime())
                && (key.getEndTime() == null || now.isBefore(key.getEndTime()));
    }

    /**
     * 生成签名后的请求快照。快照地址使用原始接口地址；内部地址仅用于服务端调用。
     */
    private ApiDebugResultDTO.RequestSnapshot signRequest(String apiUrl,
                                                         String debugUrl,
                                                         String method,
                                                         App app,
                                                         AppKey key,
                                                         ObjectNode body,
                                                         String timeStamp) {
        ApiDebugPayload.SigningIdentity identity = new ApiDebugPayload.SigningIdentity(
                app.getSource() == 1,
                app.getSource() == 0 ? app.getId() : app.getOuterAppId(),
                key.getPublicKey(),
                key.getPrivateKey(),
                app.getSignType());

        ApiDebugResultDTO.RequestSnapshot snapshot =
                ApiDebugPayload.sign(debugUrl, body, identity, method, timeStamp);
        snapshot.setUrl(apiUrl);
        return snapshot;
    }

    /**
     * 开放平台签名放在 Header；魔方签名放在 Body。
     */
    private String getSign(App app, ApiDebugResultDTO.RequestSnapshot request) {
        if (app.getSource() == 0) {
            return request.getHeaders().get("Sign");
        }
        return ApiDebugPayload.parse(request.getBodyText()).path("sign").asText();
    }

    /**
     * 调用目标接口，并返回响应快照。
     *
     * <p>这里复用原调试链路：OpenApiInterceptor 会从 ThreadLocal 读取签名请求头。
     * 调用结束后必须恢复原值，避免污染当前工作线程。
     */
    private ApiDebugResultDTO.ResponseSnapshot callTargetApi(String debugUrl, ApiDebugResultDTO.RequestSnapshot request) {
        Map<String, Object> oldHeaders = new java.util.LinkedHashMap<>();
        for (String name : SIGN_HEADERS) {
            oldHeaders.put(name, MyThreadLocalHelper.get(name));
        }

        try {
            for (String name : SIGN_HEADERS) {
                MyThreadLocalHelper.set(name, request.getHeaders().getOrDefault(name, ""));
            }

            Map requestBody = JsonConvert.toBean(request.getBodyText(), Map.class);
            Map responseBody = openApiService.debugOpenApi(debugUrl, requestBody);

            ApiDebugResultDTO.ResponseSnapshot response = new ApiDebugResultDTO.ResponseSnapshot();
            String bodyText = ApiDebugPayload.json(responseBody);
            response.setBodyText(bodyText);
            response.setSizeBytes(bodyText.getBytes(StandardCharsets.UTF_8).length);
            return response;
        } finally {
            for (Map.Entry<String, Object> entry : oldHeaders.entrySet()) {
                MyThreadLocalHelper.set(entry.getKey(), entry.getValue() == null ? "" : entry.getValue());
            }
        }
    }

    /**
     * 生成签名使用的时间戳，格式与原调试接口保持一致。
     */
    private String getTimeStamp() {
        return LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
    }
}
