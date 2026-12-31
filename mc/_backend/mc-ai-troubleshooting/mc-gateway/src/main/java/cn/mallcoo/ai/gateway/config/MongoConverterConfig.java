package cn.mallcoo.ai.gateway.config;

import cn.mallcoo.ai.storage.document.FaultCategory;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.core.convert.converter.Converter;
import org.springframework.data.convert.ReadingConverter;
import org.springframework.data.convert.WritingConverter;
import org.springframework.data.mongodb.core.convert.MongoCustomConversions;

import java.util.List;

/**
 * MongoDB 自定义转换器注册。
 *
 * Spring Data MongoDB 默认按 enum.name()（英文）持久化枚举，与本项目历史存量中文数据
 * （faultCategory: "配置问题" 等）不兼容。这里注册双向 Converter，强制按中文 label 读写，
 * 使实体字段类型化为 {@link FaultCategory} 的同时零迁移存量数据。
 *
 * 同一 Spring 上下文若注册多个 MongoCustomConversions 需合并于此，避免互相覆盖。
 */
@Configuration
public class MongoConverterConfig {

    @Bean
    MongoCustomConversions mongoCustomConversions() {
        return new MongoCustomConversions(List.of(new FaultCategoryWriter(), new FaultCategoryReader()));
    }

    /** 枚举 → MongoDB：写中文 label，null 透传 */
    @WritingConverter
    static class FaultCategoryWriter implements Converter<FaultCategory, String> {
        @Override
        public String convert(FaultCategory source) {
            return source == null ? null : source.getLabel();
        }
    }

    /** MongoDB → 枚举：按 label 反查，未知值兜底 UNKNOWN，避免脏数据反序列化失败 */
    @ReadingConverter
    static class FaultCategoryReader implements Converter<String, FaultCategory> {
        @Override
        public FaultCategory convert(String source) {
            return FaultCategory.fromLabel(source);
        }
    }
}
