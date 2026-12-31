package com.jd.mallcoo.cardvoucher.mp.service.log.oplog;

import com.jd.mallcoo.cardvoucher.common.utils.JsonUtils;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;

import java.util.ArrayList;
import java.util.List;

/**
 * 业务方法内填充操作日志内容；切面成功后读取并清空。
 * <p>
 * 单条：{@link #before}/{@link #after}；多条：{@link #add}（有 add 时忽略 before/after）。
 */
public final class OpLogContext {

    private static final ThreadLocal<Holder> CONTEXT = ThreadLocal.withInitial(Holder::new);

    private OpLogContext() {
    }

    public static void before(Object value) {
        holder().before = value;
    }

    public static void after(Object value) {
        holder().after = value;
    }

    /**
     * 追加一条日志。同一方法内可多次调用；一旦使用 add，将忽略 before/after。
     */
    public static void add(String table, LogType type, Object before, Object after) {
        holder().adds.add(new AddItem(table, type, before, after));
    }

    static Holder take() {
        Holder h = CONTEXT.get();
        CONTEXT.remove();
        return h;
    }

    public static void clear() {
        CONTEXT.remove();
    }

    private static Holder holder() {
        return CONTEXT.get();
    }

    static String toContent(Object value) {
        if (value == null) {
            return null;
        }
        if (value instanceof String text) {
            return text;
        }
        return JsonUtils.obj2String(value);
    }

    static final class Holder {
        Object before;
        Object after;
        final List<AddItem> adds = new ArrayList<>();

        boolean hasContent() {
            return !adds.isEmpty() || before != null || after != null;
        }

        /**
         * 有 add 则只返回 add；否则用注解 table/type + before/after 生成一条。
         */
        List<WriteItem> toWriteItems(String annotationTable, LogType annotationType) {
            if (!adds.isEmpty()) {
                List<WriteItem> items = new ArrayList<>(adds.size());
                for (AddItem item : adds) {
                    items.add(new WriteItem(
                            item.table,
                            item.type,
                            toContent(item.before),
                            toContent(item.after)));
                }
                return items;
            }
            return List.of(new WriteItem(
                    annotationTable,
                    annotationType,
                    toContent(before),
                    toContent(after)));
        }
    }

    private static final class AddItem {
        final String table;
        final LogType type;
        final Object before;
        final Object after;

        AddItem(String table, LogType type, Object before, Object after) {
            this.table = table;
            this.type = type;
            this.before = before;
            this.after = after;
        }
    }

    static final class WriteItem {
        final String table;
        final LogType type;
        final String contentBefore;
        final String contentAfter;

        WriteItem(String table, LogType type, String contentBefore, String contentAfter) {
            this.table = table;
            this.type = type;
            this.contentBefore = contentBefore;
            this.contentAfter = contentAfter;
        }
    }
}
