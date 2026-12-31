package com.jd.mallcoo.custom.mpcore.utils;


import com.jd.mallcoo.custom.mp.contract.response.receipt.model.ConditionOperatorDto;
import com.jd.mallcoo.custom.mp.contract.response.receipt.model.ConditionPropDto;
import com.jd.mallcoo.custom.mp.contract.response.receipt.model.ConditionValueDto;

import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;

/**
 * IFS 小票活动
 * 营销规则引擎核心类
 * 负责解析和执行营销规则
 */
public class RuleEngine {


    /**
     * 营销条件配置列表
     */
    private static final List<ConditionPropDto> MARKETING_PROPS = Arrays.asList(
            new ConditionPropDto("consumptionDate", "消费日期（相对）", "string", true, true),
            new ConditionPropDto("consumptionDateFixed", "消费日期（固定）", "date", true, true),
            new ConditionPropDto("shopname", "店铺名", "string", true, false),
            new ConditionPropDto("shopCode", "店铺自定义编号", "string", true, false),
            new ConditionPropDto("shopID", "店铺ID", "string", true, false),
            new ConditionPropDto("shopFloorName", "店铺所在楼层", "string", true, false),
            new ConditionPropDto("commercialtypename", "商户一级业态", "string", true, false),
            new ConditionPropDto("subcommercialtypename", "商户二级业态", "string", true, true, false)
    );

    /**
     * 条件代码到配置的映射
     */
    private static final Map<String, ConditionPropDto> CODE_TO_CONFIG = new HashMap<>();

    static {
        // 初始化映射关系
        for (ConditionPropDto prop : MARKETING_PROPS) {
            CODE_TO_CONFIG.put(prop.getCode(), prop);
        }
    }

    // 日期格式化器
    private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd");
    private static final DateTimeFormatter DATETIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /**
     * 评估规则组是否匹配给定数据
     * @param ruleGroup 规则组
     * @param data 待验证数据
     * @return 匹配结果
     */
    public RuleEvaluationResult evaluate(ConditionOperatorDto ruleGroup, Map<String, Object> data) {
        if (ruleGroup == null || ruleGroup.getConditions().isEmpty()) {
            return new RuleEvaluationResult(true, "空规则组，默认匹配");
        }

        List<String> evaluationDetails = new ArrayList<>();
        String operator = ruleGroup.getOperator();
        List<ConditionValueDto> conditions = ruleGroup.getConditions();

        if ("or".equalsIgnoreCase(operator)) {
            return evaluateOrConditions(conditions, data, evaluationDetails);
        } else if ("and".equalsIgnoreCase(operator)) {
            return evaluateAndConditions(conditions, data, evaluationDetails);
        } else {
            return new RuleEvaluationResult(false, "不支持的逻辑操作符: " + operator);
        }
    }

    /**
     * 评估OR条件组
     */
    private RuleEvaluationResult evaluateOrConditions(List<ConditionValueDto> conditions, Map<String, Object> data, List<String> details) {
        for (ConditionValueDto condition : conditions) {
            boolean result = evaluateCondition(condition, data);
            String detail = String.format("条件 [%s %s %s] = %s",
                    condition.getCode(), condition.getOperator(), condition.getValues(), result);
            details.add(detail);

            if (result) {
                return new RuleEvaluationResult(true, "OR条件匹配成功", details);
            }
        }
        return new RuleEvaluationResult(false, "所有OR条件都不匹配", details);
    }

    /**
     * 评估AND条件组
     */
    private RuleEvaluationResult evaluateAndConditions(List<ConditionValueDto> conditions, Map<String, Object> data, List<String> details) {
        for (ConditionValueDto condition : conditions) {
            boolean result = evaluateCondition(condition, data);
            String detail = String.format("条件 [%s %s %s] = %s",
                    condition.getCode(), condition.getOperator(), condition.getValues(), result);
            details.add(detail);

            if (!result) {
                return new RuleEvaluationResult(false, "AND条件中存在不匹配项", details);
            }
        }
        return new RuleEvaluationResult(true, "所有AND条件都匹配", details);
    }

    /**
     * 评估单个条件
     */
    private boolean evaluateCondition(ConditionValueDto condition, Map<String, Object> data) {
        String fieldCode = condition.getCode();
        String operator = condition.getOperator();
        List<String> values = condition.getValues();

        Object fieldValue = data.get(fieldCode);
        if (fieldValue == null) {
            return false;
        }

        String fieldValueStr = fieldValue.toString();

        switch (operator.toLowerCase()) {
            case "in":
                return evaluateIn(fieldValueStr, values, fieldCode);
            case "notin":
                return !evaluateIn(fieldValueStr, values, fieldCode);
            case "equals":
                return evaluateEquals(fieldValueStr, values, fieldCode);
            case "notequals":
                return !evaluateEquals(fieldValueStr, values, fieldCode);
            case "contains":
                return evaluateContains(fieldValueStr, values, fieldCode);
            case "notcontains":
                return !evaluateContains(fieldValueStr, values, fieldCode);
            case "derange":
                return evaluateDateRange(fieldValueStr, values);
            default:
                return false;
        }
    }

    /**
     * 评估IN操作符
     */
    private boolean evaluateIn(String fieldValue, List<String> values, String fieldCode) {
        // 如果是日期字段，需要特殊处理
        if (isDateField(fieldCode)) {
            return evaluateInForDate(fieldValue, values);
        }
        return values.contains(fieldValue);
    }

    /**
     * 评估EQUALS操作符
     */
    private boolean evaluateEquals(String fieldValue, List<String> values, String fieldCode) {
        if (values.isEmpty()) {
            return false;
        }

        String targetValue = values.get(0);

        // 处理日期相关的特殊值
        if (isDateField(fieldCode)) {
            return evaluateDateEquals(fieldValue, targetValue);
        }

        return fieldValue.equals(targetValue);
    }

    /**
     * 评估CONTAINS操作符
     */
    private boolean evaluateContains(String fieldValue, List<String> values, String fieldCode) {
        // 如果是日期字段，需要特殊处理
        if (isDateField(fieldCode)) {
            return evaluateContainsForDate(fieldValue, values);
        }

        for (String value : values) {
            if (fieldValue.contains(value)) {
                return true;
            }
        }
        return false;
    }

    /**
     * 评估日期范围
     */
    private boolean evaluateDateRange(String fieldValue, List<String> values) {
        if (values.size() < 2) {
            return false;
        }

        try {
            LocalDate fieldDate = parseDate(fieldValue);
            LocalDate startDate = LocalDate.parse(values.get(0), DATE_FORMATTER);
            LocalDate endDate = LocalDate.parse(values.get(1), DATE_FORMATTER);

            return !fieldDate.isBefore(startDate) && !fieldDate.isAfter(endDate);
        } catch (Exception e) {
            return false;
        }
    }

    /**
     * 评估日期相等性
     */
    private boolean evaluateDateEquals(String fieldValue, String targetValue) {
        try {
            LocalDate fieldDate = parseDate(fieldValue);

            switch (targetValue) {
                case "当日":
                    return fieldDate.equals(LocalDate.now());
                case "本周":
                    return isInCurrentWeek(fieldDate);
                case "周一":
                    return fieldDate.getDayOfWeek() == DayOfWeek.MONDAY;
                case "周二":
                    return fieldDate.getDayOfWeek() == DayOfWeek.TUESDAY;
                case "周三":
                    return fieldDate.getDayOfWeek() == DayOfWeek.WEDNESDAY;
                case "周四":
                    return fieldDate.getDayOfWeek() == DayOfWeek.THURSDAY;
                case "周五":
                    return fieldDate.getDayOfWeek() == DayOfWeek.FRIDAY;
                case "周六":
                    return fieldDate.getDayOfWeek() == DayOfWeek.SATURDAY;
                case "周日":
                    return fieldDate.getDayOfWeek() == DayOfWeek.SUNDAY;
                default:
                    // 检查是否为每月X日的格式
                    if (targetValue.startsWith("每月") && targetValue.endsWith("日")) {
                        return evaluateMonthlyDay(fieldDate, targetValue);
                    }
                    // 尝试解析为具体日期
                    LocalDate targetDate = LocalDate.parse(targetValue, DATE_FORMATTER);
                    return fieldDate.equals(targetDate);
            }
        } catch (Exception e) {
            return false;
        }
    }

    /**
     * 评估日期字段的IN操作符
     */
    private boolean evaluateInForDate(String fieldValue, List<String> values) {
        for (String value : values) {
            // 对每个值进行日期相等性判断
            if (evaluateDateEquals(fieldValue, value)) {
                return true;
            }
        }
        // 如果没有匹配的日期值，回退到字符串比较
        return values.contains(fieldValue);
    }

    /**
     * 评估日期字段的CONTAINS操作符
     */
    private boolean evaluateContainsForDate(String fieldValue, List<String> values) {
        for (String value : values) {
            // 对于日期字段的contains，可以检查日期格式的包含关系
            // 例如："2025-10-20" contains "2025-10" 或 "10-20"
            if (fieldValue.contains(value)) {
                return true;
            }

            // 也可以检查特殊日期值
            if (evaluateDateEquals(fieldValue, value)) {
                return true;
            }
        }
        return false;
    }

    /**
     * 解析日期字符串
     */
    private LocalDate parseDate(String dateStr) {
        try {
            // 尝试解析完整的日期时间格式
            if (dateStr.contains(" ")) {
                LocalDateTime dateTime = LocalDateTime.parse(dateStr, DATETIME_FORMATTER);
                return dateTime.toLocalDate();
            } else {
                // 尝试解析日期格式
                return LocalDate.parse(dateStr, DATE_FORMATTER);
            }
        } catch (Exception e) {
            throw new RuntimeException("无法解析日期: " + dateStr, e);
        }
    }
    /**
     * 判断日期是否在本周内
     */
    private boolean isInCurrentWeek(LocalDate fieldDate) {
        LocalDate now = LocalDate.now();
        LocalDate startOfWeek = now.with(DayOfWeek.MONDAY);
        LocalDate endOfWeek = now.with(DayOfWeek.SUNDAY);

        return !fieldDate.isBefore(startOfWeek) && !fieldDate.isAfter(endOfWeek);
    }

    /**
     * 评估每月X日的匹配
     */
    private boolean evaluateMonthlyDay(LocalDate fieldDate, String targetValue) {
        try {
            // 提取"每月X日"中的数字
            String dayStr = targetValue.substring(2, targetValue.length() - 1);
            int targetDay = Integer.parseInt(dayStr);

            // 验证日期范围
            if (targetDay < 1 || targetDay > 31) {
                return false;
            }

            // 检查字段日期的日是否匹配目标日
            return fieldDate.getDayOfMonth() == targetDay;
        } catch (Exception e) {
            return false;
        }
    }

    /**
     * 判断是否为日期字段
     */
    private boolean isDateField(String fieldCode) {
        ConditionPropDto config = getConfigByCode(fieldCode);
        return config != null && ("date".equals(config.getValType()) ||
                "string".equals(config.getValType()) && fieldCode.toLowerCase().contains("date"));
    }

    /**
     * 根据条件代码获取配置
     */
    public static ConditionPropDto getConfigByCode(String code) {
        return CODE_TO_CONFIG.get(code);
    }


    /**
     * 规则评估结果类
     */
    public static class RuleEvaluationResult {
        private final boolean matched;
        private final String message;
        private final List<String> details;

        public RuleEvaluationResult(boolean matched, String message) {
            this.matched = matched;
            this.message = message;
            this.details = new ArrayList<>();
        }

        public RuleEvaluationResult(boolean matched, String message, List<String> details) {
            this.matched = matched;
            this.message = message;
            this.details = details != null ? new ArrayList<>(details) : new ArrayList<>();
        }

        public boolean isMatched() {
            return matched;
        }

        public String getMessage() {
            return message;
        }

        public List<String> getDetails() {
            return new ArrayList<>(details);
        }

        @Override
        public String toString() {
            StringBuilder sb = new StringBuilder();
            sb.append("匹配结果: ").append(matched ? "成功" : "失败").append("\n");
            sb.append("说明: ").append(message).append("\n");
            if (!details.isEmpty()) {
                sb.append("详细信息:\n");
                for (String detail : details) {
                    sb.append("  - ").append(detail).append("\n");
                }
            }
            return sb.toString();
        }
    }
}