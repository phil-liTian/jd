package com.jd.paas.custom.mp.core.export.converters;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.data.ReadCellData;
import com.alibaba.excel.metadata.data.WriteCellData;
import com.alibaba.excel.metadata.property.ExcelContentProperty;
import com.jd.paas.custom.mp.contract.annotation.Mask;

/**
 * @Description 掩码转换器
 * @Author qianbingshun.1
 * @Date 2025/5/23 17:30
 **/
public class MaskConverter implements Converter<Object> {
    @Override
    public Class supportJavaTypeKey() {
        return String.class;
    }

    @Override
    public CellDataTypeEnum supportExcelTypeKey() {
        return CellDataTypeEnum.STRING;
    }

    @Override
    public Object convertToJavaData(ReadCellData cellData, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        return cellData.getStringValue();
    }

    @Override
    public WriteCellData<?> convertToExcelData(Object value, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        // 获取字段上的Mask注解
        Mask mask = excelContentProperty.getField().getAnnotation(Mask.class);
        if (mask == null || value == null) {
            return new WriteCellData<>(value == null ? "" : String.valueOf(value));
        }

        String strValue = String.valueOf(value);
        int length = mask.length();
        Mask.MaskType type = mask.type();
        Mask.MaskMode mode = mask.mode();

        String maskedValue;
        switch (type) {
            case START:
                maskedValue = maskStart(strValue, length, mode);
                break;
            case END:
                maskedValue = maskEnd(strValue, length, mode);
                break;
            case MIDDLE:
                maskedValue = maskMiddle(strValue, length, mode);
                break;
            case BOTH_ENDS:
                maskedValue = maskBothEnds(strValue, length, mode);
                break;
            default:
                maskedValue = strValue;
        }

        return new WriteCellData<>(maskedValue);
    }

    private String maskStart(String value, int length, Mask.MaskMode mode) {
        if (value.length() <= length) {
            return mode == Mask.MaskMode.MASK ? "*".repeat(value.length()) : value;
        }
        return mode == Mask.MaskMode.MASK
                ? "*".repeat(length) + value.substring(length)
                : value.substring(0, length) + "*".repeat(value.length() - length);
    }

    private String maskEnd(String value, int length, Mask.MaskMode mode) {
        if (value.length() <= length) {
            return mode == Mask.MaskMode.MASK ? "*".repeat(value.length()) : value;
        }
        return mode == Mask.MaskMode.MASK
                ? value.substring(0, value.length() - length) + "*".repeat(length)
                : "*".repeat(value.length() - length) + value.substring(value.length() - length);
    }

    private String maskMiddle(String value, int length, Mask.MaskMode mode) {
        if (value.length() <= length) {
            return mode == Mask.MaskMode.MASK ? "*".repeat(value.length()) : value;
        }
        int start = (value.length() - length) / 2;
        if (mode == Mask.MaskMode.MASK) {
            return value.substring(0, start) + "*".repeat(length) + value.substring(start + length);
        } else {
            return "*".repeat(start) + value.substring(start, start + length) + "*".repeat(value.length() - start - length);
        }
    }

    private String maskBothEnds(String value, int length, Mask.MaskMode mode) {
        if (value.length() <= length * 2) {
            return mode == Mask.MaskMode.MASK ? "*".repeat(value.length()) : value;
        }
        if (mode == Mask.MaskMode.MASK) {
            return "*".repeat(length) + value.substring(length, value.length() - length) + "*".repeat(length);
        } else {
            return value.substring(0, length) + "*".repeat(value.length() - length * 2) + value.substring(value.length() - length);
        }
    }
}
