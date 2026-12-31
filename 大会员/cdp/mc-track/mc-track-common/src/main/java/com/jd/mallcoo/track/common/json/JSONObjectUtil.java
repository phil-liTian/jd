package com.jd.mallcoo.track.common.json;

import com.alibaba.fastjson.JSONObject;

/**
 * JSON 工具类，提供 JSON 对象的扁平化和键名替换功能。
 */
public class JSONObjectUtil {

    /**
     * 扁平化 JSON 对象，使用点号拼接嵌套字段名称
     *
     * @param jsonObject 待处理的 JSON 对象
     * @return 扁平化后的 JSON 对象
     */
    public static JSONObject flatten(JSONObject jsonObject) {
        var flattenedJson = new JSONObject();
        for (var entry : jsonObject.entrySet()) {
            if (!(entry.getValue() instanceof JSONObject)) {
                flattenedJson.put(entry.getKey(), entry.getValue());
                continue;
            }

            var nestedJson = flatten((JSONObject) entry.getValue());
            for (var nestedEntry : nestedJson.entrySet()) {
                flattenedJson.put(entry.getKey() + "." + nestedEntry.getKey(), nestedEntry.getValue());
            }
        }

        return flattenedJson;
    }

    /**
     * 替换 JSON 对象中的键名，处理特殊字符
     *
     * @param jsonObject 待处理的 JSON 对象
     * @param oldKeyChar 待替换的字符
     * @param newKeyChar 替换后的字符
     * @return 键名替换后的 JSON 对象
     */
    public static JSONObject replaceKey(JSONObject jsonObject, char oldKeyChar, char newKeyChar) {
        var replacedJson = new JSONObject();
        for (var entry : jsonObject.entrySet()) {
            if (!(entry.getValue() instanceof JSONObject)) {
                replacedJson.put(entry.getKey().replace(oldKeyChar, newKeyChar), entry.getValue());
                continue;
            }

            var nestedJson = flatten((JSONObject) entry.getValue());
            replacedJson.put(entry.getKey().replace(oldKeyChar, newKeyChar), nestedJson);
        }

        return replacedJson;
    }
}
