package com.jd.mallcoo.crm.mp.export.converters;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-19
 */
public class ListIntConverter implements Converter<List<Integer>> {
    @Override
    public Class supportJavaTypeKey() {
        return List.class;
    }

    @Override
    public CellDataTypeEnum supportExcelTypeKey() {
        return CellDataTypeEnum.STRING;
    }

    @Override
    public List<Integer> convertToJavaData(CellData cellData, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        return null;
    }

    @Override
    public CellData convertToExcelData(List<Integer> integers, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        if (CollectionUtils.isEmpty(integers)) {
            return new CellData("");
        }

        StringBuilder sb = new StringBuilder();
        for (Integer integer : integers) {
            sb.append(integer);
            sb.append("，");
        }
        return new CellData(sb.toString());
    }
}
