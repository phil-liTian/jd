package com.jd.mallcoo.custom.mp.contract.desensitizeds;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;
import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @Author penghaiqing3
 * @Date 2025/1/14 13:53
 * @Desc TODO
 */
public class GenericEnumConverter<T extends CommonEnum> implements Converter<T> {
    private final Class<T> enumClass;

    public GenericEnumConverter(Class<T> enumClass) {
        this.enumClass = enumClass;
    }

    @Override
    public Class supportJavaTypeKey() {
        return enumClass;
    }

    @Override
    public CellDataTypeEnum supportExcelTypeKey() {
        return CellDataTypeEnum.STRING;
    }

    @Override
    public T convertToJavaData(CellData cellData, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        return null;
    }

    @Override
    public CellData convertToExcelData(T t, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        return new CellData(t != null ? t.getCode() : null);

    }
}
