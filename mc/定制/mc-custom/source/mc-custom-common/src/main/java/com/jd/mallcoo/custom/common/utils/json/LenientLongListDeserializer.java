package com.jd.mallcoo.custom.common.utils.json;

import com.fasterxml.jackson.core.JsonParser;
import com.fasterxml.jackson.core.JsonToken;
import com.fasterxml.jackson.databind.DeserializationContext;
import com.fasterxml.jackson.databind.JsonDeserializer;

import java.io.IOException;
import java.util.ArrayList;
import java.util.List;

/**
 * 宽松的 {@code List<Long>} 反序列化器：用于 MQ/第三方推送中“配置型”数字集合字段。
 *
 * <p>这类字段常由运营在订阅平台/后台手工填写，实际推送过来的形态并不固定，本反序列化器统一兼容：
 * <ul>
 *   <li>标准数组：{@code [10228]}、{@code ["10228", 10229]}</li>
 *   <li>单值：{@code 10228}、{@code "10228"}</li>
 *   <li>字符串形态的数组：{@code "[10228]"}、{@code "[10228,10229]"}（Jackson 原生会抛 InvalidFormatException）</li>
 *   <li>分隔符拼接：{@code "10228,10229"}、{@code "10228;10229"}、{@code "10228|10229"}</li>
 *   <li>空值：{@code null}、{@code ""}、{@code "[]"} → 返回 null（视为“未配置”）</li>
 * </ul>
 *
 * <p>解析不出数字的元素会被忽略而不是抛异常：此类字段多用于开关/白名单判定，
 * 填写笔误不应导致整条消息反序列化失败、进而被 MQ 无限重投。
 */
public class LenientLongListDeserializer extends JsonDeserializer<List<Long>> {

    @Override
    public List<Long> deserialize(JsonParser parser, DeserializationContext context) throws IOException {
        List<Long> result = new ArrayList<>();
        collect(parser, result);
        return result.isEmpty() ? null : result;
    }

    private void collect(JsonParser parser, List<Long> result) throws IOException {
        JsonToken token = parser.currentToken();
        if (token == null || token == JsonToken.VALUE_NULL) {
            return;
        }
        if (token == JsonToken.START_ARRAY) {
            while (parser.nextToken() != JsonToken.END_ARRAY) {
                collect(parser, result);
            }
            return;
        }
        if (token.isNumeric()) {
            result.add(parser.getLongValue());
            return;
        }
        if (token == JsonToken.VALUE_STRING) {
            addFromText(parser.getText(), result);
        }
        // 其余形态（对象/布尔等）属于非法配置，直接忽略
    }

    /**
     * 从文本中按“数字串”切分取值，天然兼容 [ ] " 空格 , ; | 等各种包裹与分隔符
     */
    private void addFromText(String text, List<Long> result) {
        if (text == null) {
            return;
        }
        StringBuilder number = new StringBuilder();
        for (int i = 0; i < text.length(); i++) {
            char c = text.charAt(i);
            if (c >= '0' && c <= '9') {
                number.append(c);
                continue;
            }
            if (number.length() > 0) {
                addNumber(number.toString(), result);
                number.setLength(0);
            }
        }
        if (number.length() > 0) {
            addNumber(number.toString(), result);
        }
    }

    private void addNumber(String number, List<Long> result) {
        try {
            result.add(Long.parseLong(number));
        } catch (NumberFormatException ignored) {
            // 超长数字等异常形态忽略
        }
    }
}
