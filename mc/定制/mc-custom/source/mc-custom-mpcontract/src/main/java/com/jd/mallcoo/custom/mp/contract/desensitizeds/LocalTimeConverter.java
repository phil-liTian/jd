package com.jd.mallcoo.custom.mp.contract.desensitizeds;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;

import java.time.LocalDate;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;

/**
 * @Author penghaiqing3
 * @Date 2025/10/24 13:55
 * @Desc TODO
 */
public class LocalTimeConverter implements Converter<LocalTime> {

    @Override
    public Class supportJavaTypeKey() {
        return LocalTime.class;
    }

    @Override
    public CellDataTypeEnum supportExcelTypeKey() {
        return CellDataTypeEnum.STRING;
    }

    @Override
    public LocalTime convertToJavaData(CellData cellData, ExcelContentProperty contentProperty, GlobalConfiguration globalConfiguration) {
        if (cellData.getStringValue() != null) {
            String format = "HH:mm:ss";
            // 如果有自定义格式，则使用自定义格式
            if (contentProperty != null && contentProperty.getDateTimeFormatProperty() != null) {
                format = contentProperty.getDateTimeFormatProperty().getFormat();
            }
            return LocalTime.parse(cellData.getStringValue(), DateTimeFormatter.ofPattern(format));
        }
        return null;
    }

    @Override
    public CellData convertToExcelData(LocalTime value, ExcelContentProperty contentProperty, GlobalConfiguration globalConfiguration) {
        if (value != null) {
            String format = "HH:mm:ss";
            // 如果有自定义格式，则使用自定义格式
            if (contentProperty != null && contentProperty.getDateTimeFormatProperty() != null) {
                format = contentProperty.getDateTimeFormatProperty().getFormat();
            }
            return new CellData(value.format(DateTimeFormatter.ofPattern(format)));
        }
        return new CellData("");
    }
}
