package com.jd.mallcoo.mp.mp.core.service;

import com.jd.mallcoo.mp.mp.core.util.BsonDocumentHelper;
import com.jd.mallcoo.mp.pojo.entity.BzLog;
import org.bson.BsonDocument;
import org.springframework.stereotype.Component;

/**
 * 业务日志内容解析器抽象类
 * 对应 .NET: Mallcoo.BzLog.MP.Util.ReflectionHelper.ReflectionBzLog
 * <p>
 * .NET 中通过 Assembly.LoadFrom 动态加载 DLL 并反射读取 XML 文档注释生成字段中文标签，
 * Java 无等价物，改为抽象类预留扩展点。
 * 默认实现 {@link DefaultBzLogContentResolver} 使用原始 jsonDoc（BsonDocumentHelper 格式化前的版本）作为 Content，
 * 使切换视图在 Content（原始 JSON）与 JsonDoc（Mongo shell 风格）之间产生可见差异。
 * 后续可通过注解或元数据表实现字段标签解析。
 *
 * @author mallcoo
 */
public abstract class BzLogContentResolver {

    /**
     * 解析业务日志内容
     * <p>
     * 根据日志的业务类型、实体名称、DLL 路径等信息，解析 JsonDoc 生成可读的 Content 内容。
     *
     * @param bzLog 业务日志实体
     * @return 解析后的内容字符串
     */
    public abstract String resolveContent(BzLog bzLog);

    /**
     * 默认实现：使用原始 JsonDoc 作为 Content
     * <p>
     * 新日志入库时 BzLogMQService 已把 BsonDocumentHelper 格式化前的原始 JSON 存入 Content 字段，
     * 被读取时 Content 非空且与 JsonDoc 不同，直接返回即可。
     * <p>
     * 旧日志入库时 Content 未单独设置，与 JsonDoc 同为 Mongo shell 风格字符串（ObjectId(...)、
     * NumberInt(...)、ISODate(...)），切换视图时二者完全相同。此兜底分支把 JsonDoc 反解析为
     * BsonDocument，调用 {@link BsonDocumentHelper#restoreBsonDocument} 把 shell 风格字符串
     * 还原为原生 BSON 类型，再取 toJson() 得到原生 JSON 作为 Content，使两个视图呈现不同形态。
     *
     * @author mallcoo
     */
    @Component
    public static class DefaultBzLogContentResolver extends BzLogContentResolver {

        @Override
        public String resolveContent(BzLog bzLog) {
            if (bzLog == null) {
                return null;
            }
            String jsonDoc = bzLog.getJsonDoc();
            if (jsonDoc == null || jsonDoc.trim().isEmpty()) {
                return null;
            }
            // 入库时已设置 Content 为原始 JSON，直接返回
            String content = bzLog.getContent();
            if (content != null && !content.trim().isEmpty() && !content.equals(jsonDoc)) {
                return content;
            }
            // 兜底：旧日志 Content 与 JsonDoc 相同（均为 Mongo shell 风格），反向还原为原生类型 JSON
            try {
                BsonDocument doc = BsonDocument.parse(jsonDoc);
                BsonDocumentHelper.restoreBsonDocument(doc);
                return doc.toJson();
            } catch (Exception e) {
                return jsonDoc;
            }
        }
    }
}
