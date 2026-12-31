package com.jd.mallcoo.crm.mp.export.converters;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;

/**
 * 性别转换。
 * 0：空，1：男，2：女。
 *
 * @author YUANCHENGMAN
 * @date 2020-10-19
 */
public class GenderConverter implements Converter<Integer> {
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
        switch (integer) {
            case 1:
                value = "男";
                break;
            case 2:
                value = "女";
                break;
            default:
                value = "";
                break;
        }
        return new CellData(value);
    }
}
