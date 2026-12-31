package com.jd.mallcoo.crm.mp.export.converters;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;
import com.jd.mallcoo.crm.enums.AuditStatusEnum;

/**
 * @author yuanchengman
 * @date 2021-11-26
 */
public class AuditStatusConverter implements Converter<Integer> {
    @Override
    public Class supportJavaTypeKey() {
        return Integer.class;
    }

    @Override
    public CellDataTypeEnum supportExcelTypeKey() {
        return CellDataTypeEnum.STRING;
    }

    @Override
    public Integer convertToJavaData(CellData cellData, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        return null;
    }

    @Override
    public CellData convertToExcelData(Integer integer, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        if (integer == null) {
            return new CellData("");
        }

        String value;
        try {
            value = AuditStatusEnum.getEnum(integer).getDesc();
        } catch (Exception e) {
            value = integer.toString();
        }
        return new CellData(value);
    }
}
