package com.jd.mallcoo.common.enums;

/**
 * 错误码枚举<br/>
 * 系统错误码：[1,1000)<br/>
 * 业务错误码：[1001,5000)<br/>
 *
 * @author mallcoo
 */
public enum CodeEnum implements CommonEnum {
    // 系统错误码
    /**
     * 参数错误
     */
    SUCCESS(1, "成功"),
    FAIL(2, "失败"),
    SYSTEM_PARAM_ERROR(3, "参数错误"),
    BAD_REQUEST(400, "请求参数不正确"),
    METHOD_NOT_ALLOWED(405, "请求方法不正确"),

    /**
     * 评测集不存在。
     */
    EVALUATION_SET_NOT_FOUND(1001, "评测集不存在或已删除"),
    /** 评估任务不存在。 */
    EVALUATION_TASK_NOT_FOUND(1002, "评估任务不存在或已删除"),
    /**
     * 评测集样本不存在。
     */
    EVALUATION_SET_ITEM_NOT_FOUND(1003, "评测集样本不存在或已删除"),
    /** 当前任务状态不允许该操作。 */
    EVALUATION_TASK_STATE_INVALID(1004, "当前任务状态不允许该操作"),
    /** 阶段作业前置条件未满足。 */
    EVALUATION_JOB_NOT_READY(1005, "阶段作业前置条件未满足"),
    /**
     * 文件来源缺少 OSS 地址。
     */
    FILE_SOURCE_OSS_URL_REQUIRED(1006, "文件来源必须提供 OSS 地址"),
    /** 标注工单已经创建。 */
    ANNOTATION_ALREADY_CREATED(1007, "该任务已经创建标注工单"),
    /** 报告生成后不可覆盖。 */
    REPORT_ALREADY_EXISTS(1008, "该任务报告已经生成"),
    /** 任务样本不存在。 */
    EVALUATION_TASK_SAMPLE_NOT_FOUND(1009, "评估任务样本不存在"),
    /** 人工真值不符合策略契约。 */
    GROUND_TRUTH_INVALID(1010, "人工真值不符合评估策略契约"),
    /** 外部适配器尚未接入。 */
    EXTERNAL_ADAPTER_UNAVAILABLE(1011, "外部系统适配器尚未接入"),
    /** 字段值数组违反 code:value 契约。 */
    FIELD_VALUES_INVALID(1013, "字段值数组不符合 code:value 契约"),
    /** 未上传评测集导入文件。 */
    EVALUATION_SET_IMPORT_FILE_REQUIRED(1014, "请选择评测集导入文件"),
    /** 评测集导入文件格式不受支持。 */
    EVALUATION_SET_IMPORT_FILE_UNSUPPORTED(1015, "仅支持 xls、xlsx 文件"),
    /** 评测集导入文件内容不合法。 */
    EVALUATION_SET_IMPORT_FILE_INVALID(1016, "评测集导入文件内容不合法"),
    /** 评测集导入文件超过单次行数上限。 */
    EVALUATION_SET_IMPORT_LIMIT_EXCEEDED(1017, "单次最多导入 200000 条样本"),
    /** 迭代评测集所需的候选结果缺失。 */
    EVALUATION_SET_CANDIDATE_REQUIRED(1018, "存在无可用候选结果的样本，无法按所选方式迭代评测集"),
    ;
    private final Integer code;
    private final String desc;

    CodeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
