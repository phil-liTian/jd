package com.jd.mallcoo.open.core.mp.mongo.open.service.debug;

import com.fasterxml.jackson.core.JsonParser;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.node.ObjectNode;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.common.utils.MD5Util;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiDebugResultDTO.RequestSnapshot;
import com.jd.mallcoo.open.contract.mpapi.pojo.Param;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Objects;
import java.util.Optional;

/**
 * 在线调试的请求参数处理和签名工具。
 */
public final class ApiDebugPayload {

    private static final int MAX_TEXT_LENGTH = 256 * 1024;
    private static final int MAX_DEPTH = 32;

    private static final ObjectMapper JSON = new ObjectMapper()
            .enable(JsonParser.Feature.STRICT_DUPLICATE_DETECTION)
            .enable(DeserializationFeature.FAIL_ON_TRAILING_TOKENS)
            .enable(DeserializationFeature.USE_BIG_DECIMAL_FOR_FLOATS);

    private ApiDebugPayload() {
    }

    /**
     * 解析请求体，保留大整数和小数的原始精度。
     */
    public static ObjectNode parse(String text) {
        if (text == null || text.length() > MAX_TEXT_LENGTH) {
            throw new BizException(0, "请求参数不能为空且不能超过 256 KB 字符");
        }
        try {
            JsonNode node = JSON.readTree(text);
            if (node == null || !node.isObject()) {
                throw new BizException(0, "请求参数必须是 JSON 对象");
            }
            checkDepth(node, 0);
            return (ObjectNode) node;
        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            throw new BizException(0, "请求 JSON 格式错误，请检查重复字段、引号和逗号");
        }
    }

    public static String json(Object value) {
        try {
            return JSON.writeValueAsString(value);
        } catch (Exception e) {
            throw new BizException(0, "请求数据无法序列化");
        }
    }

    public static String digest(String value) {
        return hash(value, "SHA-256");
    }

    private static String hash(String value, String algorithm) {
        try {
            byte[] bytes = MessageDigest.getInstance(algorithm).digest(value.getBytes(StandardCharsets.UTF_8));
            StringBuilder hex = new StringBuilder();
            for (byte item : bytes) {
                hex.append(String.format(Locale.ROOT, "%02x", item & 255));
            }
            return hex.toString();
        } catch (Exception e) {
            throw new IllegalStateException("签名算法不可用", e);
        }
    }

    private static void checkDepth(JsonNode node, int depth) {
        if (depth > MAX_DEPTH) {
            throw new BizException(0, "参数嵌套不能超过 32 层");
        }
        if (node.isContainerNode()) {
            node.forEach(child -> checkDepth(child, depth + 1));
        }
    }

    /**
     * 生成签名后的调试请求快照。
     */
    public static RequestSnapshot sign(String url, ObjectNode input, SigningIdentity identity, String method, String timeStamp) {
        ObjectNode body = input.deepCopy();
        RequestSnapshot snapshot = new RequestSnapshot();
        snapshot.setUrl(url);
        snapshot.setMethod("POST");

        Map<String, String> headers = new LinkedHashMap<>();
        headers.put("Content-Type", "application/json; charset=utf-8");
        headers.put("Accept", "application/json");

        if (identity.mallcube) {
            signMallCubeRequest(body, identity, method, timeStamp);
        } else {
            signOpenApiRequest(headers, body, identity, timeStamp);
        }

        snapshot.setHeaders(headers);
        snapshot.setBodyText(json(body));
        return snapshot;
    }

    private static void signOpenApiRequest(Map<String, String> headers, ObjectNode body,
                                           SigningIdentity identity, String timeStamp) {
        String material = "{publicKey:" + identity.publicKey
                + ",timeStamp:" + timeStamp
                + ",data:" + json(body)
                + ",privateKey:" + identity.privateKey + "}";
        try {
            headers.put("Sign", MD5Util.getMD5(material));
        } catch (Exception e) {
            throw new BizException(0, "签名生成失败");
        }
        headers.put("AppID", identity.appId);
        headers.put("PublicKey", identity.publicKey);
        headers.put("TimeStamp", timeStamp);
    }

    private static void signMallCubeRequest(ObjectNode body, SigningIdentity identity,
                                            String method, String timeStamp) {
        body.remove("sign");
        body.put("app_id", identity.appId);
        body.put("timestamp", timeStamp);
        body.put("method", method);

        Map<String, Object> values = JSON.convertValue(body, new TypeReference<LinkedHashMap<String, Object>>() {
        });
        String material = buildMallCubeMaterial(values, identity.privateKey);
        String algorithm = identity.signType == 1 ? "MD5" : "SHA-256";
        body.put("sign", hash(material, algorithm));
    }

    private static String buildMallCubeMaterial(Map<String, Object> values, String privateKey) {
        List<String> names = new ArrayList<>(values.keySet());
        names.sort((left, right) -> {
            int result = left.toLowerCase(Locale.ROOT).compareTo(right.toLowerCase(Locale.ROOT));
            return result == 0 ? left.compareTo(right) : result;
        });

        StringBuilder material = new StringBuilder();
        for (String name : names) {
            Object value = values.get(name);
            if (value != null && !value.toString().trim().isEmpty()) {
                material.append(name).append('=').append(value).append('&');
            }
        }
        return material.append("key=").append(privateKey).toString();
    }

    /**
     * 将管理端配置的内部参数名转换为外部调用参数。
     */
    public static List<Param> externalParameters(List<Param> params) {
        List<Param> result = new ArrayList<>();
        if (params == null) {
            return result;
        }

        for (Param original : params) {
            if (original.getName() == null) {
                continue;
            }
            appendExternalParameter(result, original);
        }
        return result;
    }

    private static void appendExternalParameter(List<Param> result, Param original) {
        String name = original.getName();
        if (original.getIsPublic() && name.startsWith("BasicInfo_")) {
            return;
        }
        if (original.getIsPublic() && "Common_ShopID".equals(name)) {
            result.add(field("McShopID", "Long", "猫酷门店编号；与 CrmShopID、DevShopID 任选一种"));
            result.add(field("CrmShopID", "String", "CRM 门店编号"));
            result.add(field("DevShopID", "String", "开发者门店编号"));
            return;
        }

        String externalName = original.getIsPublic() && name.startsWith("Common_")
                ? name.substring("Common_".length())
                : name;
        Param copy = field(externalName, original.getDataType(), original.getDesc());
        copy.setIsRequire(original.getIsRequire());
        copy.setIsSensitive(original.getIsSensitive());
        copy.setEnumData(original.getEnumData());
        copy.setHasEnum(original.getHasEnum());
        copy.setChildren(externalParameters(original.getChildren()));
        result.add(copy);
    }

    private static Param field(String name, String type, String desc) {
        Param field = new Param();
        field.setName(name);
        field.setDataType(type);
        field.setDesc(desc);
        return field;
    }

    /**
     * 按接口定义校验请求参数。
     */
    public static void validate(JsonNode object, List<Param> params, String prefix) {
        if (params == null) {
            return;
        }

        for (Param param : params) {
            String path = prefix + param.getName();
            JsonNode value = object.get(param.getName());
            if (value == null || value.isNull()) {
                checkRequired(param, path);
                continue;
            }

            checkValueType(value, param, path);
            checkRequiredText(value, param, path);
            checkEnum(value, param, path);
            validateChildren(value, param, path);
        }
    }

    private static void checkRequired(Param param, String path) {
        if (param.getIsRequire()) {
            throw new BizException(0, path + " 为必填参数");
        }
    }

    private static void checkRequiredText(JsonNode value, Param param, String path) {
        if (param.getIsRequire() && value.isTextual() && value.textValue().trim().isEmpty()) {
            throw new BizException(0, path + " 不能为空");
        }
    }

    private static void checkValueType(JsonNode value, Param param, String path) {
        String type = Optional.ofNullable(param.getDataType()).orElse("String").toLowerCase(Locale.ROOT);
        boolean valid = true;

        if (type.equals("integer") || type.equals("int")) {
            valid = value.isIntegralNumber() && value.canConvertToInt();
        } else if (type.equals("long")) {
            valid = value.isIntegralNumber() && value.canConvertToLong();
        } else if (Arrays.asList("double", "float", "decimal", "bigdecimal", "number").contains(type)) {
            valid = value.isNumber();
        } else if (type.equals("boolean") || type.equals("bool")) {
            valid = value.isBoolean();
        } else if (type.startsWith("list") || type.startsWith("array") || type.endsWith("[]")) {
            valid = value.isArray();
        } else if (type.equals("object") || type.equals("map") || hasChildren(param)) {
            valid = value.isObject();
        } else if (type.equals("string") || type.equals("datetime") || type.equals("date")) {
            valid = value.isTextual();
        }

        if (!valid) {
            throw new BizException(0, path + " 应为 " + param.getDataType());
        }
    }

    private static boolean hasChildren(Param param) {
        return param.getChildren() != null && !param.getChildren().isEmpty();
    }

    private static void checkEnum(JsonNode value, Param param, String path) {
        if (param.getEnumData() == null || param.getEnumData().isEmpty()) {
            return;
        }
        boolean matched = param.getEnumData().stream()
                .anyMatch(item -> Objects.equals(item.getValue(), value.asText()));
        if (!matched) {
            throw new BizException(0, path + " 不在可选枚举范围内");
        }
    }

    private static void validateChildren(JsonNode value, Param param, String path) {
        if (value.isObject()) {
            validate(value, param.getChildren(), path + ".");
            return;
        }
        if (!value.isArray() || !hasChildren(param)) {
            return;
        }

        for (int i = 0; i < value.size(); i++) {
            if (!value.get(i).isObject()) {
                throw new BizException(0, path + "[" + i + "] 应为对象");
            }
            validate(value.get(i), param.getChildren(), path + "[" + i + "].");
        }
    }

    /**
     * 不生成 toString，避免日志或异常中泄露私钥。
     */
    public static final class SigningIdentity {
        private final boolean mallcube;
        private final String appId;
        private final String publicKey;
        private final String privateKey;
        private final int signType;

        public SigningIdentity(boolean mallcube, String appId, String publicKey, String privateKey, int signType) {
            this.mallcube = mallcube;
            this.appId = appId;
            this.publicKey = publicKey;
            this.privateKey = privateKey;
            this.signType = signType;
        }
    }
}
