package com.jd.mallcoo.custom.mpcore.utils;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * @author liuxiaoqing45
 * @date 2026-03-30
 */
public class LocalDateTimeConverter implements Converter<LocalDateTime> {

    private static final String DEFAULT_FORMAT = "yyyy-MM-dd HH:mm:ss";

    @Override
    public Class<LocalDateTime> supportJavaTypeKey() {
        return LocalDateTime.class;
    }

    @Override
    public CellDataTypeEnum supportExcelTypeKey() {
        return CellDataTypeEnum.STRING;
    }

    @Override
    public LocalDateTime convertToJavaData(CellData cellData, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) {
        String cellValue = cellData.getStringValue();
        if (cellValue == null || cellValue.trim().isEmpty()) {
            return null;
        }
        DateTimeFormatter formatter = getFormatter(excelContentProperty);
        return LocalDateTime.parse(cellValue, formatter);
    }

    @Override
    public CellData<?> convertToExcelData(LocalDateTime value, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) {
        if (value == null) {
            return new CellData<>("");
        }
        DateTimeFormatter formatter = getFormatter(excelContentProperty);
        return new CellData<>(value.format(formatter));
    }

    private DateTimeFormatter getFormatter(ExcelContentProperty excelContentProperty) {
        if (excelContentProperty == null || excelContentProperty.getDateTimeFormatProperty() == null) {
            return DateTimeFormatter.ofPattern(DEFAULT_FORMAT);
        }
        return DateTimeFormatter.ofPattern(excelContentProperty.getDateTimeFormatProperty().getFormat());
    }
}
