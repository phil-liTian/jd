package com.jd.mallcoo.mp.common.client.bi.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;
import java.util.Map;

/**
 * BI响应模型
 * 对应 C#: BIResponseModel
 */
@Data
@Accessors(chain = true)
public class BIResponseModel {

    /** 列定义 */
    private List<Columns> columns;

    /** 行数据 */
    private List<Rows> rows;

    /** 元数据 */
    private Map<String, Object> meta;

    /**
     * 列定义
     */
    @Data
    @Accessors(chain = true)
    public static class Columns {
        /** 别名 */
        private String alias;

        /** 完整别名 */
        private String fullAlias;

        /** 标题 */
        private String title;

        /** 数据类型 */
        private String dataType;
    }

    /**
     * 行数据
     */
    @Data
    @Accessors(chain = true)
    public static class Rows {
        /** 分组字段值 - 动态属性 */
        private String g0;
        private String g1;
        private String g2;
        private String g3;
        private String g4;
        private String g5;

        /** 度量字段值 - 动态属性 */
        private Long m0;
        private Long m1;
        private Long m2;
        private Long m3;
        private Long m4;
        private Long m5;

        /** 扩展属性 */
        private Map<String, Object> extra;
    }
}
