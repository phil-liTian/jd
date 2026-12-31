package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.MallCardSetting;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 商场卡券设置 Repository (MP 管理后台)
 * 原 C#: MallCardSettingRepo
 * 继承: ClientUserBase_OPLog_Repository_Mongo<MallCardSetting, string>
 * 数据库: SP_UserCenter (ClientUser 数据库)
 *
 * 注意：数据库字段名使用 @Field 注解值
 * MallID
 Settings, Status, CreateTime
 UpdateTime
 */
@Repository
public class MallCardSettingRepo extends ClientUserBaseRepository<MallCardSetting, Long> {

    /**
     * 根据商场ID获取卡券设置
     */
    public MallCardSetting findByMallID(Long mallId) {
        Query query = new Query(Criteria.where("MallID").is(mallId));
        return get(query);
    }

    /**
     * 根据String类型的ID更新记录
     * @param id 记录ID（String类型）
     * @param entity 实体对象
     */
    public void update(String id, MallCardSetting entity) {
        getMongoTemplate().findAndReplace(Query.query(Criteria.where("_id").is(id)), entity);
    }
}
