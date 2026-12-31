package com.jd.mallcoo.mp.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * BI数据分析响应
 *
 * @author mallcoo
 */
@Data
@Schema(description = "BI数据分析响应")
public class BIResponseModel {

    /**
     * 列表
     */
    @Schema(description = "列表")
    private List<Columns> columns;

    /**
     * 数据
     */
    @Schema(description = "数据")
    private List<Rows> rows;

    /**
     * 列定义
     */
    @Data
    @Schema(description = "列定义")
    public static class Columns {

        /**
         * 别名
         */
        @Schema(description = "别名")
        private String alias;

        /**
         * 标题
         */
        @Schema(description = "标题")
        private String title;

        /**
         * 完整别名
         */
        @Schema(description = "完整别名")
        private String fullAlias;
    }

    /**
     * 行数据
     */
    @Data
    @Schema(description = "行数据")
    public static class Rows {

        /**
         * 分组字段
         */
        @Schema(description = "分组字段")
        private String g0;

        /**
         * 数值
         */
        @Schema(description = "数值")
        private Long m0;
    }
}
