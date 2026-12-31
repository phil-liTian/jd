package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.BarShopMallCategory;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class ListBarShopMallCategoryTypeHandle extends AbstractJsonTypeHandler<List<BarShopMallCategory>> {

    @Override
    protected List<BarShopMallCategory> parse(String json) {
        return JSON.parseArray(json, BarShopMallCategory.class);
    }

    @Override
    protected String toJson(List<BarShopMallCategory> obj) {
        return JSON.toJSONString(obj);
    }
}
