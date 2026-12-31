package com.jd.mallcoo.mp.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import com.jd.mallcoo.pojo.mongo.auth.ModelScopeAuthChangeLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.regex.Pattern;

/** ModelScope 权限变更历史数据访问。 */
@Repository
public class ModelScopeAuthChangeLogRepository extends BaseRepository<ModelScopeAuthChangeLog, Long> {

    /** 按目标用户名分页查询历史，最新操作优先。 */
    public Pager<ModelScopeAuthChangeLog> getPageList(String username, int pageIndex, int pageSize) {
        Query query = buildPageQuery(username);
        long totalCount = super.count(query);
        Pager<ModelScopeAuthChangeLog> pager = new Pager<>(pageIndex, pageSize);
        if (totalCount > 0) {
            query.with(Sort.by(Sort.Direction.DESC, "_id"));
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            pager.setData(super.getList(query));
            pager.setTotalCount(totalCount);
        }
        return pager;
    }

    private Query buildPageQuery(String username) {
        Query query = generateNormalQuery();
        Criteria usernameCriteria = StrUtil.isNotBlank(username)
                ? Criteria.where("target_username").regex(
                        Pattern.compile(Pattern.quote(username.trim()), Pattern.CASE_INSENSITIVE))
                : Criteria.where("target_username").exists(true).ne(null);
        query.addCriteria(usernameCriteria);
        return query;
    }
}
