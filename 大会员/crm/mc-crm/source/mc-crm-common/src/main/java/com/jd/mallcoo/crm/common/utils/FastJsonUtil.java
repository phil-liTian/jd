package com.jd.mallcoo.crm.common.utils;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.alibaba.fastjson.JSONObject;
import com.alibaba.fastjson.JSONPath;
import com.alibaba.fastjson.serializer.PropertyFilter;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.util.StringUtils;

import java.math.BigDecimal;
import java.util.Arrays;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

public class FastJsonUtil {
    private static final Logger logger = LoggerFactory.getLogger(FastJsonUtil.class);

    /**
     * 序列化Json
     */
    public static String toJsonString(Object object) {
        if (Objects.isNull(object)) {
            return null;
        }
        return JSON.toJSONString(object);
    }

    /**
     * 序列化Json时删除不必要的属性
     *
     * @param object
     * @param reAttrs
     * @return String
     */
    public static String toJsonString(Object object, String... reAttrs) {
        List<String> reAttrList = Arrays.stream(reAttrs).filter(Objects::nonNull).collect(Collectors.toList());
        PropertyFilter filter = (obj, name, value) -> !reAttrList.contains(name);
        return JSON.toJSONString(object, filter);
    }


    /**
     * 根据path向json加入指定对象
     * 注意：只支持JSONObject类型
     *
     * @param json  原json串
     * @param path  需要添加的路径
     * @param value 添加的对象
     * @return 新json串
     */
    public static String put(String json, String path, Object value) {
        if (path == null || path.isEmpty() || value == null) {
            return json;
        }
        String[] keys = null;
        if (path.contains(".")) {
            keys = path.split("\\.");
        } else {
            keys = new String[]{path};
        }
        JSONObject preObject = parseObject(json);
        JSONObject object = getJSONObjectByKeys(preObject, keys);
        if (object == null) {
            return json;
        }
        object.put(keys[keys.length - 1], value);
        return toJsonString(preObject);
    }

    /**
     * 根据path删除指定属性
     *
     * @param json 原json串
     * @param path 需要删除的json路径
     * @return 新的json串
     */
    public static String remove(String json, String path) {
        if (path == null || path.isEmpty()) {
            return json;
        }
        String[] keys = null;
        if (path.contains(".")) {
            keys = path.split("\\.");
        } else {
            keys = new String[]{path};
        }
        JSONObject preObject = parseObject(json);
        JSONObject object = getJSONObjectByKeys(preObject, keys);
        if (object == null) {
            return json;
        }
        object.remove(keys[keys.length - 1]);
        return toJsonString(preObject);
    }

    /**
     * 根据path替换指定属性
     *
     * @param json 原json串
     * @param path 需要替换的json路径
     * @return 新的json串
     */
    public static String replace(String json, String path, Object value) {
        if (StringUtils.isEmpty(path)) {
            return json;
        }
        String[] keys = null;
        if (path.contains(".")) {
            keys = path.split("\\.");
        } else {
            keys = new String[]{path};
        }
        JSONObject preObject = parseObject(json);
        JSONObject object = getJSONObjectByKeys(preObject, keys);
        if (object == null) {
            return json;
        }
        object.replace(keys[keys.length - 1], value);
        return toJsonString(preObject);
    }

    private static JSONObject getJSONObjectByKeys(JSONObject preObject, String[] keys) {
        JSONObject object = preObject;
        for (int i = keys[0].equals("$") ? 1 : 0; i < keys.length - 1; i++) {
            if (object != null) {
                object = object.getJSONObject(keys[i]);
            }
        }
        return object;
    }

    /**
     * 根据path取出结果
     *
     * @param json
     * @param path
     * @return String
     */
    public static Object eval(String json, String path) {
        try {
            if (!json.contains("{") || !json.contains("}")) {
                return null;
            }
            JSONObject jsonObject = JSON.parseObject(json);
            return JSONPath.eval(jsonObject, path);
        } catch (Exception ex) {
            logger.error("evalErr", ex);
            return null;
        }
    }

    public static Object eval(JSONObject jsonObject, String path) {
        try {
            return JSONPath.eval(jsonObject, path);
        } catch (Exception ex) {
            return null;
        }
    }


    /**
     * 根据path从json中取出结果并反序列成JavaBean
     *
     * @param json json字符串
     * @param path 需要的json路径
     * @param clz  class
     * @param <T>  具体类型
     * @return res
     */
    @SuppressWarnings("unchecked")
    public static <T> T eval(String json, String path, Class<T> clz) {
        Object obj = eval(json, path);
        if (obj == null) {
            return null;
        }
        return instanceOf(obj, clz);
    }

    public static <T> T eval(JSONObject jsonObject, String path, Class<T> clz) {
        Object obj = eval(jsonObject, path);
        if (obj == null) {
            return null;
        }
        return instanceOf(obj, clz);
    }

    public static <T> T instanceOf(Object obj, Class<T> clz) {
        if (obj instanceof String) {
            return valueOf(obj, clz);
        } else if (obj instanceof Integer) {
            return valueOf(obj, clz);
        } else if (obj instanceof Long) {
            return valueOf(obj, clz);
        } else if (obj instanceof Double) {
            return valueOf(obj, clz);
        } else if (obj instanceof Float) {
            return valueOf(obj, clz);
        } else if (obj instanceof BigDecimal) {
            return valueOf(obj, clz);
        } else if (obj instanceof Boolean) {
            return valueOf(obj, clz);
        } else if (obj instanceof JSONObject) {
            return JSONObject.parseObject(JSON.toJSONString(obj), clz);
        } else if (obj instanceof JSONArray) {
            return valueOf(obj, clz);
        } else {
            return null;
        }
    }

    public static <T> T valueOf(Object obj, Class<T> clz) {
        if (clz.equals(Long.class)) {
            return (T) Long.valueOf(obj.toString());
        } else if (clz.equals(Integer.class)) {
            return (T) Integer.valueOf(obj.toString());
        } else if (clz.equals(String.class)) {
            return (T) obj.toString();
        } else if (clz.equals(Boolean.class)) {
            return (T) Boolean.valueOf(obj.toString());
        } else if (clz.equals(Double.class)) {
            return (T) Double.valueOf(obj.toString());
        } else if (clz.equals(Float.class)) {
            return (T) Float.valueOf(obj.toString());
        } else if (clz.equals(BigDecimal.class)) {
            return (T) BigDecimal.valueOf(Double.valueOf(obj.toString()));
        } else {
            return null;
        }
    }

    /**
     * 根据path从json中取出结果并反序列成JavaBean，该方法只支持array
     *
     * @param json json字符串
     * @param path 需要的json路径
     * @param clz  class
     * @param <T>  具体类型
     * @return res
     */
    public static <T> List<T> evals(String json, String path, Class<T> clz) {
        Object obj = eval(json, path);
        if (obj == null) {
            return null;
        }
        if (obj instanceof JSONArray) {
            return JSONArray.parseArray(JSON.toJSONString(obj), clz);
        }
        return null;
    }

    /**
     * 反序列化Json
     */
    public static <T> T parseObject(String json, Class<T> clazz) {
        return JSON.parseObject(json, clazz);
    }

    public static JSONObject parseObject(String json) {
        return JSON.parseObject(json);
    }
}
