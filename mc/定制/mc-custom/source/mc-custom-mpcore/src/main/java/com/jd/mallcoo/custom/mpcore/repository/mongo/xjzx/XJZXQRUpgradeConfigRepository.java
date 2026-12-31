package com.jd.mallcoo.custom.mpcore.repository.mongo.xjzx;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xjzx.XJZXQRUpgradeConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 新嘉中心 - 扫码升级活动配置数据访问
 */
@Repository
public class XJZXQRUpgradeConfigRepository extends BaseRepository<XJZXQRUpgradeConfig> {

    /**
     * 更新活动状态
     */
    public XJZXQRUpgradeConfig updateStatus(long id, int status) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Status", status);
        return mongoTemplate.findAndModify(new Query(criteria), update, XJZXQRUpgradeConfig.class);
    }

    /**
     * 更新已导出数量
     */
    public void updateExportedNum(long id, int exportedNum) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("ExportedNum", exportedNum);
        mongoTemplate.updateFirst(new Query(criteria), update, XJZXQRUpgradeConfig.class);
    }

    /**
     * 根据ID和MallID获取配置
     */
    public XJZXQRUpgradeConfig getConfig(long mallID, long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("MallID").is(mallID);
        return mongoTemplate.findOne(new Query(criteria), XJZXQRUpgradeConfig.class);
    }
}