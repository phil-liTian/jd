package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.contentconfig;

import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;

import java.util.regex.Pattern;

/**
 * 内容配置列表查询条件构建工具（可单测）
 */
public class XTDContentConfigQueryHelper {

    /**
     * 构建列表查询条件：MallID + IsDel.ne(true) + 可选 firstName 模糊 + 可选 status
     */
    public static Criteria buildListCriteria(Long mallID, String firstName, Integer status) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and(DBConsts.IS_DEL).ne(true);
        if (StringUtils.isNotEmpty(firstName)) {
            Pattern pattern = Pattern.compile("^.*" + firstName + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("FirstName").regex(pattern);
        }
        if (status != null) {
            criteria = criteria.and("Status").is(status);
        }
        return criteria;
    }
}
