package com.jd.mallcoo.crm.mp.export.converters;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;
import org.apache.commons.lang3.StringUtils;

/**
 * 备注字段-单选内容转换
 *
 * @author yuanchengman
 * @date 2021-04-29
 */
public class SingleSelectConverter implements Converter<String> {

    @Override
    public Class supportJavaTypeKey() {
        return String.class;
    }

    @Override
    public CellDataTypeEnum supportExcelTypeKey() {
        return CellDataTypeEnum.STRING;
    }

    @Override
    public String convertToJavaData(CellData cellData, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        return null;
    }

    @Override
    public CellData convertToExcelData(String value, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        if (StringUtils.isEmpty(value)) {
            return new CellData("");
        }

        try {
            String[] arrays = value.split(":");
            if (arrays.length >= 2) {
                return new CellData(arrays[1]);
            }

            return new CellData(arrays[0]);
        } catch (Exception e) {
            return new CellData(value);
        }
    }
}
