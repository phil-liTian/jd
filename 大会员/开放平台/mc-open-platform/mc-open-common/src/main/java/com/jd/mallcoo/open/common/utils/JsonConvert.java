package com.jd.mallcoo.open.common.utils;

import com.fasterxml.jackson.annotation.JsonInclude;
import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.SerializationFeature;
import com.fasterxml.jackson.databind.node.ObjectNode;
import com.fasterxml.jackson.datatype.jsr310.JavaTimeModule;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.util.StringUtils;

import java.io.IOException;
import java.text.SimpleDateFormat;
import java.util.Map;

/**
 * @author fanweihua3
 */
public class JsonConvert {

    private static ObjectMapper om = new ObjectMapper();
    private static final Logger logger = LoggerFactory.getLogger(JsonConvert.class);

    static {

        // 对象的所有字段全部列入，还是其他的选项，可以忽略null等
        om.setSerializationInclusion(JsonInclude.Include.NON_NULL);
        // 设置Date类型的序列化及反序列化格式
        om.setDateFormat(new SimpleDateFormat("yyyy-MM-dd HH:mm:ss"));

        // 忽略空Bean转json的错误
        om.configure(SerializationFeature.FAIL_ON_EMPTY_BEANS, false);
        // 忽略未知属性，防止json字符串中存在，java对象中不存在对应属性的情况出现错误
        om.configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);

        // 注册一个时间序列化及反序列化的处理模块，用于解决jdk8中localDateTime等的序列化问题
        om.registerModule(new JavaTimeModule());
    }

    /**
     * 对象 => json字符串
     *
     * @param obj 源对象
     */
    public static <T> String toJson(T obj) {

        String json = null;
        if (obj != null) {
            try {
                json = om.writeValueAsString(obj);
            } catch (JsonProcessingException e) {
                throw new IllegalArgumentException(e.getMessage());
            }
        }
        return json;
    }

    /**
     * json字符串 => 对象
     *
     * @param json  源json串
     * @param clazz 对象类
     * @param <T>   泛型
     */
    public static <T> T toBean(String json, Class<T> clazz) {

        return toBean(json, clazz, null);
    }

    /**
     * json字符串 => 对象
     *
     * @param json 源json串
     * @param type 对象类型
     * @param <T>  泛型
     */
    public static <T> T toBean(String json, TypeReference<T> type) {

        return toBean(json, null, type);
    }


    /**
     * json => 对象处理方法
     * <br>
     * 参数clazz和type必须一个为null，另一个不为null
     * <br>
     * 此方法不对外暴露，访问权限为private
     *
     * @param json  源json串
     * @param clazz 对象类
     * @param type  对象类型
     * @param <T>   泛型
     */
    private static <T> T toBean(String json, Class<T> clazz, TypeReference<T> type) {

        T obj = null;
        if (!StringUtils.isEmpty(json)) {
            try {
                if (clazz != null) {
                    obj = om.readValue(json, clazz);
                } else {
                    obj = om.readValue(json, type);
                }
            } catch (IOException e) {
                throw new IllegalArgumentException(e.getMessage());
            }
        }
        return obj;
    }

    /**
     * 将json字符串转换为JsonNode
     */
    public static JsonNode convertJsonNode(String json) {

        JsonNode rootNode = null;
        try {
            rootNode = om.readTree(json);
        } catch (JsonProcessingException e) {
            logger.error("JsonProcessingException", e);
            throw new BizException(BizCodeEnum.DATA_FORMAT_ERROR);
        }

        return rootNode;
    }

    public static ObjectMapper getObjectMapper() {
        return om;
    }

    /**
     * objectNode转成 json字符串
     */
    public static String convertObjectNode(ObjectNode objectNode) {

        String jsonStr = null;

        try {
            jsonStr = om.writeValueAsString(objectNode);
        } catch (JsonProcessingException e) {
            logger.error("JsonProcessingException", e);
            throw new BizException(BizCodeEnum.DATA_FORMAT_ERROR);
        }

        return jsonStr;
    }

    /**
     * objectNode转成 Map
     */
    public static Map convertObjectNodeToMap(ObjectNode objectNode) {

        Map map = null;

        try {
            map = om.convertValue(objectNode, Map.class);
        } catch (IllegalArgumentException e) {
            logger.error("IllegalArgumentException", e);
            throw new BizException(BizCodeEnum.DATA_FORMAT_ERROR);
        }

        return map;
    }

}

