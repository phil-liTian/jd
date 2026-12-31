package com.jd.mallcoo.crm.mp.export.converters;

import cn.hutool.json.JSONObject;
import com.alibaba.excel.converters.Converter;
import com.alibaba.excel.enums.CellDataTypeEnum;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.GlobalConfiguration;
import com.alibaba.excel.metadata.property.ExcelContentProperty;
import org.apache.commons.lang3.StringUtils;

/**
 * 备注字段-行政区域内容转换
 *
 * @author yuanchengman
 * @date 2021-04-29
 */
public class RegionConverter implements Converter<String> {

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
            StringBuilder stringBuilder = new StringBuilder();

            JSONObject jsonObj = new JSONObject(value);
            String province = jsonObj.get("province", String.class);
            stringBuilder.append(province);
            String city = jsonObj.get("city", String.class);
            stringBuilder.append(city);
            String districts = jsonObj.get("districts", String.class);
            stringBuilder.append(districts);

            return new CellData(stringBuilder.toString());
        } catch (Exception e) {
            return new CellData(value);
        }
    }
}
