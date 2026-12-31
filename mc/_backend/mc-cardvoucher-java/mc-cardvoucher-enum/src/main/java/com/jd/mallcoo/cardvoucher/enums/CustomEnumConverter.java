package com.jd.mallcoo.cardvoucher.enums;

import com.fasterxml.jackson.core.JsonGenerator;
import com.fasterxml.jackson.core.JsonParser;
import com.fasterxml.jackson.databind.DeserializationContext;
import com.fasterxml.jackson.databind.JsonDeserializer;
import com.fasterxml.jackson.databind.JsonSerializer;
import com.fasterxml.jackson.databind.SerializerProvider;

import java.io.IOException;

/**
 * 自定义枚举转换器
 * 用于 Jackson 序列化和反序列化 CommonEnum 类型的枚举
 *
 * @param <T> 枚举类型
 */
public class CustomEnumConverter {

    /**
     * 枚举序列化器 - 将枚举序列化为整数code
     *
     * @param <T> 枚举类型
     */
    public static class Serializer<T extends Enum<T> & com.jd.mallcoo.cardvoucher.enums.CommonEnum> extends JsonSerializer<T> {

        @Override
        public void serialize(T value, JsonGenerator gen, SerializerProvider serializers) throws IOException {
            if (value != null) {
                gen.writeNumber(value.getCode());
            } else {
                gen.writeNull();
            }
        }
    }

    /**
     * 枚举反序列化器 - 将整数反序列化为枚举
     *
     * @param <T> 枚举类型
     */
    public static class Deserializer<T extends Enum<T> & com.jd.mallcoo.cardvoucher.enums.CommonEnum> extends JsonDeserializer<T> {

        private final Class<T> enumClass;

        public Deserializer(Class<T> enumClass) {
            this.enumClass = enumClass;
        }

        @Override
        public T deserialize(JsonParser p, DeserializationContext ctxt) throws IOException {
            if (p.currentToken().isNumeric()) {
                int code = p.getIntValue();
                return com.jd.mallcoo.cardvoucher.enums.CommonEnum.getEnum(code, enumClass);
            }
            // 尝试从字符串解析整数
            String text = p.getText();
            if (text != null && !text.isEmpty()) {
                try {
                    int code = Integer.parseInt(text);
                    return com.jd.mallcoo.cardvoucher.enums.CommonEnum.getEnum(code, enumClass);
                } catch (NumberFormatException e) {
                    throw new IOException("Unable to convert " + text + " to " + enumClass.getName(), e);
                }
            }
            return null;
        }
    }
}
