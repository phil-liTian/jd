package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pmsn.core.domain.SiteSimple;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import com.jd.mallcoo.mp.user.pojo.Site;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;
import java.util.TimeZone;
import java.util.regex.Pattern;

/**
 * 站点仓储
 *
 * @author damon
 * @date 2020-08-13
 */
@Component
public class SiteDao {
    private static final String ID = "id";
    private static final String NAME = "Name";
    private static final String STATUS = "Status";
    private static final String DOMAIN_NAME = "DomainName";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String UPDATOR = "Updator";
    private static final String UPDATOR_ID = "UpdatorID";

    /**
     * 默认排序
     */
    private final static Sort DEFAULT_SORT = Sort.by(Sort.Order.desc(ID));

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 分页查询站点列表
     *
     * @param name      站点名称
     * @param status    站点状态
     * @param pageIndex 页索引，从0开始
     * @param pageSize  页大小
     * @return
     */
    public Pager<Site> listSites(String name, StatusEnum status, int pageIndex, int pageSize) {
        Criteria criteria = new Criteria();
        if (!name.isEmpty()) {
            // 忽略大小写模糊匹配
            Pattern pattern = Pattern.compile("^.*" + name + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.and(NAME).regex(pattern);
        }
        if (status != null) {
            criteria.and(STATUS).is(status);
        }

        List<Site> sites = new ArrayList<>();

        Query countQuery = new Query(criteria);
        long totalCount = mongoTemplate.count(countQuery, Site.class);

        // 数量大于0时，才去查询具体结果
        if (totalCount > 0) {
            Query query = new Query()
                    .limit(pageSize).skip(pageIndex * pageSize)
                    .addCriteria(criteria)
                    .with(DEFAULT_SORT);

            sites = mongoTemplate.find(query, Site.class);
        }

        Pager<Site> pager = new Pager<>(pageIndex, pageSize, totalCount, sites);

        return pager;
    }

    /**
     * 查询站点列表
     *
     * @param name   站点名称，模糊匹配
     * @param status 站点状态
     * @return
     */
    public List<Site> listSites(String name, StatusEnum status) {
        Criteria criteria = new Criteria();
        if (!name.isEmpty()) {
            // 忽略大小写模糊匹配
            Pattern pattern = Pattern.compile("^.*" + name + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.and(NAME).regex(pattern);
        }
        if (status != null) {
            criteria.and(STATUS).is(status);
        }

        Query query = new Query(criteria).with(DEFAULT_SORT);
        List<Site> sites = mongoTemplate.find(query, Site.class);

        return sites;
    }

    /**
     * 查询站点列表，返回字段：站点id、站点名称、站点状态
     *
     * @param name   站点名称，模糊匹配
     * @param status 站点状态
     * @return
     */
    public List<SiteSimple> listSimpleSites(String name, StatusEnum status) {
        Criteria criteria = new Criteria();
        if (name != null && !name.isEmpty()) {
            // 忽略大小写模糊匹配
            Pattern pattern = Pattern.compile("^.*" + name + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.and(NAME).regex(pattern);
        }
        if (status != null) {
            criteria.and(STATUS).is(status.getCode());
        }

        Query query = new Query(criteria).with(DEFAULT_SORT);
        query.fields().include(ID);
        query.fields().include(NAME);
        query.fields().include(STATUS);

        List<Site> sites = mongoTemplate.find(query, Site.class);
        List<SiteSimple> list = ModelConverter.toVos(sites, SiteSimple.class);
        return list;
    }

    /**
     * 通过站点id集合查询站点，只返回站点id、站点名称，不过滤站点状态（历史版本需要展示已停用站点）
     *
     * @param ids 站点id集合
     * @return
     */
    public List<SiteSimple> listSimpleSitesByIds(List<Integer> ids) {
        if (ids == null || ids.isEmpty()) {
            return new ArrayList<>();
        }

        Query query = new Query(Criteria.where(ID).in(ids)).with(DEFAULT_SORT);
        query.fields().include(ID);
        query.fields().include(NAME);

        List<Site> sites = mongoTemplate.find(query, Site.class);
        return ModelConverter.toVos(sites, SiteSimple.class);
    }

    /**
     * 查询在指定站点id数组中的站点列表
     *
     * @param siteIds 站点id数组
     * @return
     */
    public List<Site> listSites(@NonNull List<Integer> siteIds) {
        if (siteIds.isEmpty()) {
            return new ArrayList<>();
        }

        Criteria criteria = new Criteria().and(ID).in(siteIds);

        Query query = new Query(criteria).with(DEFAULT_SORT);
        List<Site> sites = mongoTemplate.find(query, Site.class);

        return sites;
    }

    /**
     * 站点名称是否存在
     *
     * @param siteName       站点名称
     * @param excludedSiteId 排除的站点id，有值则该站点id对应的数据不在查询范围内
     * @return
     */
    public boolean isNameExsit(@NonNull String siteName, Long excludedSiteId) {
        Criteria criteria = new Criteria()
                .and(NAME).is(siteName)
                .and(STATUS).is(StatusEnum.NORMAL.getCode());
        if (excludedSiteId != null) {
            criteria.and(ID).ne(excludedSiteId);
        }

        Query query = new Query(criteria);
        boolean exist = mongoTemplate.exists(query, Site.class);

        return exist;
    }

    /**
     * 更新指定站点的内容
     *
     * @param siteId    站点id
     * @param siteName  站点名称
     * @param domain    站点域名
     * @param status    站点状态
     * @param updatorId 更新者id
     * @param updator   更新者用户名
     */
    public void updateSite(long siteId, String siteName, String domain, StatusEnum status, long updatorId, String updator) {
        Query query = new Query(Criteria.where(ID).is(siteId));
        Update update = new Update()
                .set(STATUS, status)
                .set(NAME, siteName)
                .set(DOMAIN_NAME, domain)
                .set(UPDATE_TIME, getDateNow())
                .set(UPDATOR, updator)
                .set(UPDATOR_ID, updatorId);
        mongoTemplate.findAndModify(query, update, Site.class);
    }

    /**
     * 获取当前东八区时间的字符串格式
     *
     * @return 当前东八区时间的字符串格式
     */
    private String getDateNow() {
        SimpleDateFormat dateFormat = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        dateFormat.setTimeZone(TimeZone.getTimeZone("GMT+8"));

        return dateFormat.format(new Date());
    }

    /**
     * 获取所有的站点
     */
    public List<Site> getAllSite() {
        Query query = new Query(Criteria.where(STATUS).is(1));
        return mongoTemplate.find(query, Site.class);
    }
}
