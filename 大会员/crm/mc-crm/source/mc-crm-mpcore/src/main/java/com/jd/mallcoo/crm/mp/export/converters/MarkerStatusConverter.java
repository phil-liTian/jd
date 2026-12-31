package com.jd.mallcoo.crm.mp.export.converters;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;
import com.jd.mallcoo.crm.enums.OriginSystemEnum;

public class MarkerStatusConverter implements Converter<Integer> {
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
//        try {
//            value = OriginSystemEnum.getEnum(integer).getDesc();
//        } catch (Exception e) {
//            value = integer.toString();
//        }
        if (integer == 0) {
            value = "";
        } else if (integer == 1) {
            value = "黑名单";
        } else if (integer == 2) {
            value = "白名单";
        } else {
            value = "";
        }
        return new CellData(value);
    }
}
