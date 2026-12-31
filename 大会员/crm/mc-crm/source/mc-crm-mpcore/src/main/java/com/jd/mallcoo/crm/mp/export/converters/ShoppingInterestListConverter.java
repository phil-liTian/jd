package com.jd.mallcoo.crm.mp.export.converters;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;
import com.google.common.base.Joiner;
import com.jd.mallcoo.crm.enums.ShoppingInterestEnum;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-19
 */
public class ShoppingInterestListConverter implements Converter<List<Integer>> {
    @Override
    public Class supportJavaTypeKey() {
        return Integer.class;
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
        String value;
        if (CollectionUtils.isEmpty(integers)) {
            value = "";
        } else {
            try {
                List<String> values = new ArrayList<>();
                for (Integer integer : integers) {
                    values.add(ShoppingInterestEnum.getEnum(integer).getDesc());
                }
                value = Joiner.on("，").join(values);
            } catch (Exception e) {
                value = "";
            }
        }
        return new CellData(value);
    }
}
