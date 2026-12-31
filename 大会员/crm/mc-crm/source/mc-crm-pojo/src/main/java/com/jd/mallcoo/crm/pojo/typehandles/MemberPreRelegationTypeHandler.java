package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.MallCardPreRelegation;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class MemberPreRelegationTypeHandler extends AbstractJsonTypeHandler<List<MallCardPreRelegation>> {
    @Override
    protected List<MallCardPreRelegation> parse(String json) {
        return JSON.parseArray(json, MallCardPreRelegation.class);
    }

    @Override
    protected String toJson(List<MallCardPreRelegation> obj) {
        return JSON.toJSONString(obj);
    }
}
