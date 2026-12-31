package com.jd.mallcoo.crm.mp.export.converters;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;
import com.google.common.base.Joiner;
import org.apache.commons.lang3.StringUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * 备注字段-多选内容转换
 *
 * @author yuanchengman
 * @date 2021-04-29
 */
public class MultiSelectConverter implements Converter<String> {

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
            List<String> list = new ArrayList<>();

            String[] arrays = value.split(",");
            for (String item : arrays) {
                if (StringUtils.isEmpty(item)) {
                    continue;
                }

                String[] secArrays = item.split(":");
                if (secArrays.length >= 2) {
                    list.add(secArrays[1]);
                } else {
                    list.add(secArrays[0]);
                }
            }

            return new CellData(Joiner.on(",").join(list));
        } catch (Exception e) {
            return new CellData(value);
        }
    }
}
