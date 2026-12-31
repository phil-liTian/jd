package com.jd.mallcoo.mp.mp.core.util;

import org.bson.BsonArray;
import org.bson.BsonDocument;
import org.bson.BsonValue;

import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;

/**
 * BsonDocument 格式转换工具
 * 对应 .NET: Mallcoo.BzLog.MP.Util.BsonDocumentHelper
 * <p>
 * 递归转换 BsonDocument 中的类型值为 Mongo shell 风格字符串：
 * ObjectId → ObjectId(...)，Int32 → NumberInt(...)，Int64 → NumberLong(...)，
 * DateTime → ISODate(...)，Boolean → 原值，Null → "null"。
 * 转换会直接修改传入的 BsonDocument（与 .NET 行为一致）。
 *
 * @author mallcoo
 */
public final class BsonDocumentHelper {

    /** 日期格式化器（yyyy-MM-dd HH:mm:ss，与 .NET 一致） */
    private static final DateTimeFormatter dateTimeFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /** shell 风格字符串还原用的正则模式 */
    private static final java.util.regex.Pattern OBJECT_ID_PATTERN =
            java.util.regex.Pattern.compile("^ObjectId\\(([0-9a-fA-F]+)\\)$");
    private static final java.util.regex.Pattern NUMBER_INT_PATTERN =
            java.util.regex.Pattern.compile("^NumberInt\\((.+)\\)$");
    private static final java.util.regex.Pattern NUMBER_LONG_PATTERN =
            java.util.regex.Pattern.compile("^NumberLong\\((.+)\\)$");
    private static final java.util.regex.Pattern ISO_DATE_PATTERN =
            java.util.regex.Pattern.compile("^ISODate\\((.+)\\)$");

    private BsonDocumentHelper() {
    }

    /**
     * 递归转换 BsonDocument 中的类型值为 Mongo shell 风格字符串
     * 对应 .NET: BsonDocumentHelper.ConvertBsonDocument(BsonDocument doc)
     *
     * @param doc BsonDocument（会被原地修改）
     */
    public static void convertBsonDocument(BsonDocument doc) {
        if (doc == null) {
            return;
        }
        // 复制字段名列表，避免遍历时修改导致 ConcurrentModification
        java.util.List<String> fieldNames = new java.util.ArrayList<>(doc.keySet());
        for (String fieldName : fieldNames) {
            BsonValue value = doc.get(fieldName);
            if (value == null) {
                continue;
            }
            switch (value.getBsonType()) {
                case ARRAY:
                    convertBsonArray(doc, fieldName, value.asArray());
                    break;
                case OBJECT_ID:
                    doc.put(fieldName, new org.bson.BsonString(
                            String.format("ObjectId(%s)", value.asObjectId().getValue().toString())));
                    break;
                case BOOLEAN:
                    // Boolean 直接保留原值（与 .NET 一致）
                    break;
                case DOUBLE:
                    doc.put(fieldName, new org.bson.BsonString(
                            String.format("NumberInt(%s)", value.asDouble().getValue())));
                    break;
                case INT32:
                    doc.put(fieldName, new org.bson.BsonString(
                            String.format("NumberInt(%s)", value.asInt32().getValue())));
                    break;
                case INT64:
                    doc.put(fieldName, new org.bson.BsonString(
                            String.format("NumberLong(%s)", value.asInt64().getValue())));
                    break;
                case DOCUMENT:
                    convertBsonDocument(value.asDocument());
                    break;
                case DATE_TIME:
                    // 转换为本地时间并格式化（与 .NET ToLocalTime 一致）
                    Instant instant = Instant.ofEpochMilli(value.asDateTime().getValue());
                    LocalDateTime localDateTime = LocalDateTime.ofInstant(instant, ZoneId.systemDefault());
                    doc.put(fieldName, new org.bson.BsonString(
                            String.format("ISODate(%s)", localDateTime.format(dateTimeFormatter))));
                    break;
                case NULL:
                    doc.put(fieldName, new org.bson.BsonString("null"));
                    break;
                case UNDEFINED:
                    doc.put(fieldName, new org.bson.BsonString(""));
                    break;
                default:
                    doc.put(fieldName, new org.bson.BsonString(value.toString()));
                    break;
            }
        }
    }

    /**
     * 递归转换 BsonArray 中的元素
     *
     * @param doc       所属 BsonDocument
     * @param fieldName 字段名
     * @param bsonArray 数组值
     */
    private static void convertBsonArray(BsonDocument doc, String fieldName, BsonArray bsonArray) {
        BsonArray newArray = new BsonArray();
        for (BsonValue element : bsonArray.getValues()) {
            if (element == null) {
                newArray.add(new org.bson.BsonNull());
                continue;
            }
            switch (element.getBsonType()) {
                case DOCUMENT:
                    convertBsonDocument(element.asDocument());
                    newArray.add(element);
                    break;
                case OBJECT_ID:
                    newArray.add(new org.bson.BsonString(
                            String.format("ObjectId(%s)", element.asObjectId().getValue().toString())));
                    break;
                case BOOLEAN:
                case DOUBLE:
                case INT32:
                    newArray.add(new org.bson.BsonString(
                            String.format("NumberInt(%s)", element.toString())));
                    break;
                case INT64:
                    newArray.add(new org.bson.BsonString(
                            String.format("NumberLong(%s)", element.toString())));
                    break;
                default:
                    newArray.add(new org.bson.BsonString(element.toString()));
                    break;
            }
        }
        doc.put(fieldName, newArray);
    }

    // ==================== 反向还原（Mongo shell 风格 → 原生 BSON 类型） ====================

    /**
     * 递归把 Mongo shell 风格字符串还原为原生 BSON 类型。
     * <p>
     * 与 {@link #convertBsonDocument} 互逆：把 "ObjectId(xxx)"、"NumberInt(n)"、
     * "NumberLong(n)"、"ISODate(...)"、"null" 等 BsonString 还原为 BsonObjectId /
     * BsonInt32 / BsonInt64 / BsonDateTime / BsonNull，使 toJson() 重新输出原生 JSON。
     * <p>
     * 用途：旧日志入库时 Content 未单独设置，与 JsonDoc 同为 Mongo shell 风格字符串，
     * 切换视图时二者完全相同。通过此方法把 JsonDoc 反向还原成原生类型 JSON 作为 Content，
     * 使两个视图能呈现不同形态。
     *
     * @param doc BsonDocument（会被原地修改）
     */
    public static void restoreBsonDocument(BsonDocument doc) {
        if (doc == null) {
            return;
        }
        java.util.List<String> fieldNames = new java.util.ArrayList<>(doc.keySet());
        for (String fieldName : fieldNames) {
            BsonValue value = doc.get(fieldName);
            if (value == null) {
                continue;
            }
            switch (value.getBsonType()) {
                case ARRAY:
                    restoreBsonArray(doc, fieldName, value.asArray());
                    break;
                case DOCUMENT:
                    restoreBsonDocument(value.asDocument());
                    break;
                case STRING:
                    BsonValue restored = restoreValue(value.asString().getValue());
                    if (restored != null) {
                        doc.put(fieldName, restored);
                    }
                    break;
                default:
                    break;
            }
        }
    }

    /**
     * 递归还原 BsonArray 中的元素
     */
    private static void restoreBsonArray(BsonDocument doc, String fieldName, BsonArray bsonArray) {
        BsonArray newArray = new BsonArray();
        for (BsonValue element : bsonArray.getValues()) {
            if (element == null) {
                newArray.add(new org.bson.BsonNull());
                continue;
            }
            switch (element.getBsonType()) {
                case DOCUMENT:
                    restoreBsonDocument(element.asDocument());
                    newArray.add(element);
                    break;
                case ARRAY:
                    restoreBsonArray(null, null, element.asArray());
                    newArray.add(element);
                    break;
                case STRING:
                    BsonValue restored = restoreValue(element.asString().getValue());
                    newArray.add(restored != null ? restored : element);
                    break;
                default:
                    newArray.add(element);
                    break;
            }
        }
        if (doc != null) {
            doc.put(fieldName, newArray);
        }
    }

    /**
     * 把单个 Mongo shell 风格字符串还原为原生 BSON 值。
     *
     * @param str 待还原的字符串
     * @return 还原后的 BsonValue；不是 shell 风格字符串时返回 null（保持原值）
     */
    private static BsonValue restoreValue(String str) {
        if (str == null || str.isEmpty()) {
            return null;
        }
        // null
        if ("null".equals(str)) {
            return new org.bson.BsonNull();
        }
        // ObjectId(hex)
        java.util.regex.Matcher m = OBJECT_ID_PATTERN.matcher(str);
        if (m.matches()) {
            try {
                return new org.bson.BsonObjectId(new org.bson.types.ObjectId(m.group(1)));
            } catch (Exception e) {
                return null;
            }
        }
        // ISODate("yyyy-MM-dd HH:mm:ss")
        m = ISO_DATE_PATTERN.matcher(str);
        if (m.matches()) {
            String raw = m.group(1).trim();
            // 去掉首尾引号
            if (raw.length() >= 2 && raw.charAt(0) == '"' && raw.charAt(raw.length() - 1) == '"') {
                raw = raw.substring(1, raw.length() - 1);
            }
            try {
                LocalDateTime ldt = LocalDateTime.parse(raw, dateTimeFormatter);
                Instant instant = ldt.atZone(ZoneId.systemDefault()).toInstant();
                return new org.bson.BsonDateTime(instant.toEpochMilli());
            } catch (Exception e) {
                return null;
            }
        }
        // NumberLong(n)
        m = NUMBER_LONG_PATTERN.matcher(str);
        if (m.matches()) {
            try {
                return new org.bson.BsonInt64(Long.parseLong(m.group(1).trim()));
            } catch (NumberFormatException e) {
                return null;
            }
        }
        // NumberInt(n)
        m = NUMBER_INT_PATTERN.matcher(str);
        if (m.matches()) {
            try {
                return new org.bson.BsonInt32(Integer.parseInt(m.group(1).trim()));
            } catch (NumberFormatException e) {
                return null;
            }
        }
        return null;
    }
}
