package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinMenu;
import com.jd.mallcoo.mp.common.enums.WeixinMenuPubStatus;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 微信3x5菜单 Repository
 * 对应 .NET: WeixinMenuRepo
 */
@Repository
public class WeixinMenuRepo extends SPMallBaseRepository<WeixinMenu, Long> {

    public List<WeixinMenu> getList(Long mallID, String name, WeixinMenuPubStatus pubStatus, LocalDateTime pubStartTime, LocalDateTime pubEndTime, int pageIndex, int pageSize) {
        Criteria criteria = getListCriteria(mallID, name, pubStatus, pubStartTime, pubEndTime);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("IsUsing"), Sort.Order.desc("UpdateTime")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID, String name, WeixinMenuPubStatus pubStatus, LocalDateTime pubStartTime, LocalDateTime pubEndTime) {
        Criteria criteria = getListCriteria(mallID, name, pubStatus, pubStartTime, pubEndTime);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getListCriteria(Long mallID, String name, WeixinMenuPubStatus pubStatus, LocalDateTime pubStartTime, LocalDateTime pubEndTime) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        if (name != null && !name.isEmpty()) {
            criteriaList.add(Criteria.where("Name").regex(name, "i"));
        }
        if (pubStatus != null) {
            criteriaList.add(Criteria.where("PubStatus").is(pubStatus.getValue()));
        }
        if (pubStartTime != null) {
            criteriaList.add(Criteria.where("PubTime").gte(pubStartTime));
        }
        if (pubEndTime != null) {
            criteriaList.add(Criteria.where("PubTime").lte(pubEndTime));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    public WeixinMenu get(Long id) {
        return findById(id);
    }

    /**
     * 发布当前菜单，并将当前使中的菜单置为已过期
     */
    public void setMenuPublish(Long menuID, Long uid, String name) {
        LocalDateTime now = LocalDateTime.now();
        WeixinMenu model = findById(menuID);
        if (model == null) {
            return;
        }

        // 将当前使中的菜单置为已过期
        Criteria curMenuCriteria = Criteria.where("MallID").is(model.getMallID())
                .and("ID").ne(model.getId())
                .and("PubStatus").is(WeixinMenuPubStatus.USING.getValue());
        Query curMenuQuery = Query.query(curMenuCriteria);
        List<WeixinMenu> curMenus = getMongoTemplate().find(curMenuQuery, getEntityClass());
        
        for (WeixinMenu curMenu : curMenus) {
            curMenu.setIsUsing(false);
            curMenu.setPubStatus(WeixinMenuPubStatus.EXPIRED.getValue());
            curMenu.setUpdateTime(now);
            curMenu.setUpdatorID(uid);
            curMenu.setUpdator(name);
            getMongoTemplate().findAndReplace(Query.query(Criteria.where("_id").is(curMenu.getId())),curMenu);
        }

        // 发布菜单
        model.setIsUsing(true);
        model.setPubStatus(WeixinMenuPubStatus.USING.getValue());
        model.setPubTime(now);
        model.setUpdateTime(now);
        model.setUpdatorID(uid);
        model.setUpdator(name);
        getMongoTemplate().findAndReplace(Query.query(Criteria.where("_id").is(model.getId())),model);

    }
}
