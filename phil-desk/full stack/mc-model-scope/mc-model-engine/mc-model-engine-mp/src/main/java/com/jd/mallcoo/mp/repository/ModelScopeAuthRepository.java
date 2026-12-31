package com.jd.mallcoo.mp.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.auth.ModelScopeAuthEntity;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.regex.Pattern;

/** ModelScope 权限数据访问。 */
@Repository
public class ModelScopeAuthRepository extends BaseRepository<ModelScopeAuthEntity, Long> {

    /** 按用户名分页查询有效权限记录。 */
    public Pager<ModelScopeAuthEntity> getPageList(String username, int pageIndex, int pageSize) {
        Query query = buildPageQuery(username);
        long totalCount = super.count(query);
        Pager<ModelScopeAuthEntity> pager = new Pager<>(pageIndex, pageSize);
        if (totalCount > 0) {
            query.with(Sort.by(Sort.Direction.ASC, "username"));
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            pager.setData(super.getList(query));
            pager.setTotalCount(totalCount);
        }
        return pager;
    }

    /** 按规范化用户名查询有效权限记录。 */
    public ModelScopeAuthEntity getByUsername(String username) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("username").is(username));
        return super.get(query);
    }

    /** 按规范化用户名查询权限记录，包含已撤销数据。 */
    public ModelScopeAuthEntity getAnyByUsername(String username) {
        Query query = new Query(Criteria.where("username").is(username));
        return super.get(query);
    }

    /** 覆盖已有用户的权限，并恢复可能已撤销的记录。 */
    public void updatePermissions(Long id, List<ModelScopePermission> permissions) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("permissions", permissions);
        update.set("biz_status", BizStatusEnum.NORMAL.getCode());
        super.updateOne(query, update);
    }

    /** 撤销用户名对应的有效权限。 */
    public void deleteByUsername(String username) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("username").is(username));
        Update update = AuthRepUtil.buildUpdate();
        update.set("biz_status", BizStatusEnum.DELETED.getCode());
        super.updateOne(query, update);
    }

    private Query buildPageQuery(String username) {
        Query query = generateNormalQuery();
        Criteria usernameCriteria = StrUtil.isNotBlank(username)
                ? Criteria.where("username").regex(
                        Pattern.compile(Pattern.quote(username.trim()), Pattern.CASE_INSENSITIVE))
                : Criteria.where("username").exists(true).ne(null);
        query.addCriteria(usernameCriteria);
        return query;
    }
}
