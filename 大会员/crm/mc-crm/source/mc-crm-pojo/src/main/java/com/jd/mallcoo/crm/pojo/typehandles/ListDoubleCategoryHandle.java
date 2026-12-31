package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.CategoryDouble;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-09-24
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class ListDoubleCategoryHandle extends AbstractJsonTypeHandler<List<CategoryDouble>> {
    @Override
    protected List<CategoryDouble> parse(String json) {
        return JSON.parseArray(json, CategoryDouble.class);
    }

    @Override
    protected String toJson(List<CategoryDouble> obj) {
        return JSON.toJSONString(obj);
    }
}
