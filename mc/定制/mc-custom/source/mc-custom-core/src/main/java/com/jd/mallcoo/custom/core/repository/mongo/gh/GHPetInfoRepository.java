package com.jd.mallcoo.custom.core.repository.mongo.gh;

import java.time.LocalDateTime;
import java.util.List;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetAgreement;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetBreed;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetTag;
import com.mongodb.ReadPreference;

/**
 * 光环集团宠物信息 Repository
 * 所有 GHPetInfo / GHPetBreed / GHPetTag / GHPetAgreement 的 MongoDB 操作集中在此,
 * Service 层只做业务编排,不再直接持有 MongoTemplate。
 */
@Repository
public class GHPetInfoRepository extends BaseRepository<GHPetInfo> {

    private static final Logger logger = LoggerFactory.getLogger(GHPetInfoRepository.class);

    /**
     * 按 _id 查询未删除的宠物(deletePet 校验 / getPetDetail 共用)
     */
    public GHPetInfo findActivePetById(long petId) {
        Query query = new Query(Criteria.where(DBConsts.ID).is(petId)
                .and(DBConsts.IS_DEL).ne(true));
        return mongoTemplate.findOne(query, GHPetInfo.class);
    }

    /**
     * 按 _id + UserId 查询未删除的宠物(getPetDetail 专用,防止越权)
     */
    public GHPetInfo findActivePetByIdAndUser(long petId, long userId) {
        Query query = new Query(Criteria.where(DBConsts.ID).is(petId)
                .and("UserId").is(userId)
                .and(DBConsts.IS_DEL).ne(true));
        return mongoTemplate.findOne(query, GHPetInfo.class);
    }

    /**
     * 软删除宠物:记录保留,仅把 Status 改为 0。
     * 不使用 IsDel=true,因为 count / list 查询以 Status=1 为有效过滤条件,
     * 改 Status 可保证剩余数量统计准确,且记录可追溯。
     */
    public boolean softDeletePet(long petId) {
        Query query = new Query(Criteria.where(DBConsts.ID).is(petId)
                .and(DBConsts.IS_DEL).ne(true));
        Update update = new Update()
                .set(DBConsts.STATUS, 0)
                .set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var result = mongoTemplate.updateFirst(query, update, GHPetInfo.class);
        logger.info("softDeletePet petId={}, matched={}, modified={}",
                petId, result.getMatchedCount(), result.getModifiedCount());
        return result.getModifiedCount() > 0;
    }

    /**
     * 统计用户名下剩余有效宠物数(Status=1 且未删除)。
     * deletePet 删除后调用,用于判断是否需要移除会员标签。
     */
    public long countActivePetsByUser(long mallId, long userId) {
        mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
        try {
            Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and("UserId").is(userId)
                    .and(DBConsts.STATUS).is(1)
                    .and(DBConsts.IS_DEL).ne(true));
            long count = mongoTemplate.count(query, GHPetInfo.class);
            logger.info("countActivePetsByUser mallId={}, userId={}, remainCount={}",
                    mallId, userId, count);
            return count;
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 查询用户名下所有有效宠物列表(getPetList 用)
     */
    public List<GHPetInfo> findActivePetsByUser(long mallId, long userId) {
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and(DBConsts.STATUS).is(1)
                .and(DBConsts.IS_DEL).ne(true))
                .with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return mongoTemplate.find(query, GHPetInfo.class);
    }

    /**
     * 新增宠物(savePet 新增分支)
     */
    public GHPetInfo insertPet(GHPetInfo pet) {
        mongoTemplate.insert(pet);
        return pet;
    }

    /**
     * 编辑宠物(savePet 编辑分支)
     * 字段映射集中在 Repository,Service 只传实体。
     */
    public void updatePetInfo(GHPetInfo pet) {
        Query query = new Query(Criteria.where(DBConsts.ID).is(pet.getId()));
        Update update = new Update()
                .set("Name", pet.getName())
                .set("BreedId", pet.getBreedId())
                .set("BreedName", pet.getBreedName())
                .set("Type", pet.getType())
                .set("Gender", pet.getGender())
                .set("Avatar", pet.getAvatar())
                .set("Birthday", pet.getBirthday())
                .set("Weight", pet.getWeight())
                .set("Tags", pet.getTags())
                .set("UserName", pet.getUserName())
                .set("NickName", pet.getNickName())
                .set("Phone", pet.getPhone())
                .set("CardNo", pet.getCardNo())
                .set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, GHPetInfo.class);
    }

    /**
     * 查询有效品种列表(getBreedList 用)
     */
    public List<GHPetBreed> findActiveBreeds(long mallId) {
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.STATUS).is(1)
                .and(DBConsts.IS_DEL).ne(true))
                .with(Sort.by(Sort.Direction.ASC, "Sort"));
        return mongoTemplate.find(query, GHPetBreed.class);
    }

    /**
     * 按名称查找未删除品种(savePet 自动归类用)
     */
    public GHPetBreed findBreedByName(long mallId, String name) {
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("Name").is(name)
                .and(DBConsts.IS_DEL).ne(true));
        return mongoTemplate.findOne(query, GHPetBreed.class);
    }

    /**
     * 新增品种(savePet 自动归类用)
     */
    public GHPetBreed insertBreed(GHPetBreed breed) {
        mongoTemplate.insert(breed);
        return breed;
    }

    /**
     * 查询 C 端可用标签列表(getTagList 用)
     */
    public List<GHPetTag> findActiveTags(long mallId) {
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.STATUS).is(1)
                .and("IsEnable").is(1)
                .and(DBConsts.IS_DEL).ne(true));
        return mongoTemplate.find(query, GHPetTag.class);
    }

    /**
     * 查询有效服务协议(getAgreement 用)
     */
    public GHPetAgreement findActiveAgreement(long mallId) {
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.STATUS).is(1)
                .and(DBConsts.IS_DEL).ne(true));
        return mongoTemplate.findOne(query, GHPetAgreement.class);
    }
}
