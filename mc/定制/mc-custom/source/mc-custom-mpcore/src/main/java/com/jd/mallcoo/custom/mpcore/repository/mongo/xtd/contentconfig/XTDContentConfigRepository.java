package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.contentconfig;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.contentconfig.XTDContentConfigDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig.XTDContentConfigListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig.XTDContentConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 新天地 内容配置 Repository
 */
@Repository
public class XTDContentConfigRepository extends BaseRepository<XTDContentConfig> {

    /**
     * 根据 id + mallId 查单条
     */
    public XTDContentConfig getConfigById(long id, long mallId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(criteria), XTDContentConfig.class);
    }

    /**
     * 全量更新（编辑用）
     */
    public boolean updateConfig(XTDContentConfig config) {
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(config.getMallid()).and(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("Rank", config.getRank());
        update.set("FirstName", config.getFirstName());
        update.set("FirstImage", config.getFirstImage());
        update.set("Modules", config.getModules());
        update.set("DisplayType", config.getDisplayType());
        update.set("Status", config.getStatus());
        update.set(DBConsts.UPDATOR_ID, config.getUpdatorId());
        update.set(DBConsts.UPDATOR, config.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var result = mongoTemplate.findAndModify(new Query(where), update, XTDContentConfig.class);
        return result != null;
    }

    /**
     * 分页列表：MallID + IsDel.ne(true) + 可选 firstName 模糊 + 可选 status；排序 Rank ASC, _id DESC
     */
    public Pager<XTDContentConfigDto> getConfigList(XTDContentConfigListRequest request) {
        Criteria criteria = XTDContentConfigQueryHelper.buildListCriteria(request.getMallID(), request.getFirstName(), request.getStatus());
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, XTDContentConfig.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Order.asc("Rank"), Sort.Order.desc(DBConsts.ID)));

        List<XTDContentConfig> list = mongoTemplate.find(query, XTDContentConfig.class);
        var dto = ModelConverterUtil.toVos(list, XTDContentConfigDto.class);
        return new Pager<XTDContentConfigDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     * 更新状态（status=-1 即逻辑删除，带 mallId 双重校验）
     */
    public boolean updateStatus(int status, long id, long mallId) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        if (status == -1) {
            update.set("IsDel", true);
        }
        update.set("Status", status);
        var result = mongoTemplate.findAndModify(new Query(criteria), update, XTDContentConfig.class);
        return result != null;
    }
}
