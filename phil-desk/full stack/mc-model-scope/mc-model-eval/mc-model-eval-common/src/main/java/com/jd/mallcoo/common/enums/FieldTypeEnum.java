package com.jd.mallcoo.common.enums;

import java.util.Arrays;
import java.util.List;
import java.util.Set;

public enum FieldTypeEnum implements CommonEnum {

    MERCHANT_NAME(101, "shop", "商户名称", EvaluationTypeEnum.EXTRACTION),
    MALL_NAME(102, "mall", "商场名称", EvaluationTypeEnum.EXTRACTION),
    TRANSACTION_ID(103, "orderNbr", "交易单号", EvaluationTypeEnum.EXTRACTION),
    PAYMENT_METHOD(104, "payment", "支付方式", EvaluationTypeEnum.EXTRACTION),
    PAYABLE_AMOUNT(201, "dueAmount", "应付金额", EvaluationTypeEnum.EXTRACTION),
    ACTUAL_PAYMENT_AMOUNT(202, "tradeAmount", "实付金额", EvaluationTypeEnum.EXTRACTION),
    INVOICE_VALUE(203, "invoiceAmount", "发票金额", EvaluationTypeEnum.EXTRACTION),
    TRANSACTION_DATE(204, "tradeDateOnly", "交易日期", EvaluationTypeEnum.EXTRACTION),
    TRANSACTION_TIME(205, "tradeTimeOnly", "交易时间", EvaluationTypeEnum.EXTRACTION),
    PRINT_DATE(206, "printDateOnly", "打印日期", EvaluationTypeEnum.EXTRACTION),
    PRINT_TIME(207, "printTimeOnly", "打印时间", EvaluationTypeEnum.EXTRACTION),
    RECEIPT_TYPE(301, "type", "票据类型", EvaluationTypeEnum.CLASSIFICATION),
    TAMPER_TP(401, "tamperTp", "电子篡改", EvaluationTypeEnum.CLASSIFICATION),
    TAMPER_SC(402, "tamperSc", "翻拍屏幕", EvaluationTypeEnum.CLASSIFICATION),
    TAMPER_HW(403, "tamperHw", " 手写篡改", EvaluationTypeEnum.CLASSIFICATION),
    TAMPER_PF(404, "tamperPf", "打印伪造", EvaluationTypeEnum.CLASSIFICATION),
    TAMPER_SPLICE(405, "tamperSplice", "拼接小票", EvaluationTypeEnum.CLASSIFICATION),
    TAMPER_OB(406, "tamperOb", "遮挡小票", EvaluationTypeEnum.CLASSIFICATION),
    TEXT(501, "scannerText", "全文本", EvaluationTypeEnum.FULL_TEXT);

    private static final Set<Integer> MANUAL_RECEIPT_FIELD_CODES = Set.of(
            MERCHANT_NAME.getCode(),
            MALL_NAME.getCode(),
            TRANSACTION_ID.getCode(),
            PAYMENT_METHOD.getCode(),
            PAYABLE_AMOUNT.getCode(),
            ACTUAL_PAYMENT_AMOUNT.getCode(),
            TRANSACTION_DATE.getCode(),
            TRANSACTION_TIME.getCode());

    private final Integer code;
    private final String desc;
    private final String fieldDesc;
    private final EvaluationTypeEnum evaluationType;

    FieldTypeEnum(Integer code, String desc, String fieldDesc, EvaluationTypeEnum evaluationType) {
        this.code = code;
        this.desc = desc;
        this.fieldDesc = fieldDesc;
        this.evaluationType = evaluationType;
    }
    @Override
    public Integer getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }

    public String getFieldDesc() {
        return fieldDesc;
    }

    public EvaluationTypeEnum getEvaluationType() {
        return evaluationType;
    }

    public boolean isExtractionField() {
        return EvaluationTypeEnum.EXTRACTION.equals(evaluationType);
    }

    /** 一期识别支持的字段。 */
    public static List<FieldTypeEnum> extractionFields() {
        return Arrays.stream(values())
                .filter(FieldTypeEnum::isExtractionField)
                .toList();
    }

    /** 根据模型输出的英文名称查找一期字段类型。 */
    public static FieldTypeEnum getExtractionByDesc(String desc) {
        for (FieldTypeEnum fieldType : values()) {
            if (fieldType.isExtractionField() && fieldType.getDesc().equals(desc)) {
                return fieldType;
            }
        }
        return null;
    }

    public static boolean isExtractionCode(Integer code) {
        for (FieldTypeEnum fieldType : values()) {
            if (fieldType.isExtractionField() && fieldType.getCode().equals(code)) {
                return true;
            }
        }
        return false;
    }

    /** Doris 最终人工识别结果当前能够提供的识别字段。 */
    public static boolean isManualReceiptCode(Integer code) {
        return MANUAL_RECEIPT_FIELD_CODES.contains(code);
    }

    /** 根据中文名称查找任意字段类型。 */
    public static FieldTypeEnum getByFieldDesc(String fieldDesc) {
        for (FieldTypeEnum fieldType : values()) {
            if (fieldType.getFieldDesc().equals(fieldDesc)) {
                return fieldType;
            }
        }
        return null;
    }

    /** 根据导入文件中的中文表头查找一期字段类型。 */
    public static FieldTypeEnum getExtractionByFieldDesc(String fieldDesc) {
        for (FieldTypeEnum fieldType : values()) {
            if (fieldType.isExtractionField() && fieldType.getFieldDesc().equals(fieldDesc)) {
                return fieldType;
            }
        }
        return null;
    }
}
