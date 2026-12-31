package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.TelPhone;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-27
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class TelphoneTypeHandler extends AbstractJsonTypeHandler<List<TelPhone>> {
    @Override
    protected List<TelPhone> parse(String json) {
        return JSON.parseArray(json, TelPhone.class);
    }

    @Override
    protected String toJson(List<TelPhone> obj) {
        return JSON.toJSONString(obj);
    }
}
