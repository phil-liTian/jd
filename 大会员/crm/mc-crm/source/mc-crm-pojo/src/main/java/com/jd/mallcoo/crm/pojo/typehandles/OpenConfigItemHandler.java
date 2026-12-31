package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.OpenConfigItem;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-22
 */
@MappedTypes({Object.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class OpenConfigItemHandler extends AbstractJsonTypeHandler<OpenConfigItem> {
    @Override
    protected OpenConfigItem parse(String json) {
        return JSON.parseObject(json, OpenConfigItem.class);
    }

    @Override
    protected String toJson(OpenConfigItem obj) {
        return JSON.toJSONString(obj);
    }
}
