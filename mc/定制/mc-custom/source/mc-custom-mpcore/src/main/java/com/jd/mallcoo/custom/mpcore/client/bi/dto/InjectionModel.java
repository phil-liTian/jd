package com.jd.mallcoo.custom.mpcore.client.bi.dto;

import java.lang.reflect.Array;
import java.util.ArrayList;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/11/5 17:03
 * @Desc TODO
 */
public class InjectionModel {
    private CustomFilter filter;

    public CustomFilter getFilter() {
        return filter;
    }

    public void setFilter(CustomFilter filter) {
        this.filter = filter;
    }

    public static class  CustomFilter{
        private String operator;  // 逻辑操作符，如"and"、"or"
        private List<FilterCondition> conditions;  // 条件列表

        public String getOperator() {
            return operator;
        }

        public void setOperator(String operator) {
            this.operator = operator;
        }

        public List<FilterCondition> getConditions() {
            return conditions;
        }

        public void setConditions(List<FilterCondition> conditions) {
            this.conditions = conditions;
        }
    }

    public static class FilterCondition{
        private String code;      // 条件代码
        private String operator;  // 条件操作符，如"="
        private String dataType;  // 数据类型
        private String category;  // 分类
        private List<String> values;  // 值列表

        public String getCode() {
            return code;
        }

        public void setCode(String code) {
            this.code = code;
        }

        public String getOperator() {
            return operator;
        }

        public void setOperator(String operator) {
            this.operator = operator;
        }

        public String getDataType() {
            return dataType;
        }

        public void setDataType(String dataType) {
            this.dataType = dataType;
        }

        public String getCategory() {
            return category;
        }

        public void setCategory(String category) {
            this.category = category;
        }

        public List<String> getValues() {
            return values;
        }

        public void setValues(List<String> values) {
            this.values = values;
        }
    }
}
