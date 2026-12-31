package com.jd.mallcoo.crm.mp.export.converters;

import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;
import com.jd.mallcoo.crm.enums.ShopTypeEnum;
import org.apache.commons.lang3.StringUtils;

/**
 * @author YUANCHENGMAN
 * @date 2020-11-02
 */
public class ShopTypeConverter implements Converter<Integer> {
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
        if (cellData == null || StringUtils.isBlank(cellData.getStringValue())) {
            return null;
        }

        String shopType = cellData.getStringValue();
        for (ShopTypeEnum value : ShopTypeEnum.values()) {
            if (value.getDesc().equals(shopType)) {
                return value.getCode();
            }
        }

        return null;
    }

    @Override
    public CellData convertToExcelData(Integer integer, ExcelContentProperty excelContentProperty, GlobalConfiguration globalConfiguration) throws Exception {
        if (integer == null) {
            return new CellData("");
        }

        String value;
        try {
            value = ShopTypeEnum.getEnum(integer).getDesc();
        } catch (Exception e) {
            value = integer.toString();
        }
        return new CellData(value);
    }
}
