package com.jd.mallcoo.mp.mp.core.business.mall;

import com.jd.mallcoo.mp.common.enums.CRMType;
import com.jd.mallcoo.mp.common.enums.GroupBonusType;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallGroupRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallSubGroupRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ProjectConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.UserBusinessPoolRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.UserBusinessPool;
import com.jd.mallcoo.mp.pojo.entity.app.MallApply;
import com.jd.mallcoo.mp.pojo.entity.app.ProjectConfig;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.group.MallGroup;
import com.jd.mallcoo.mp.pojo.entity.group.MallSubGroup;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.ArrayList;

@Slf4j
@Component
public class MallGroupHelper {

    @Autowired
    private MallRepository mallRepo;

    @Autowired
    private ProjectConfigRepo projectConfigRepo;

    @Autowired
    private MallGroupRepo mallGroupRepo;

    @Autowired
    private MallSubGroupRepo mallSubGroupRepo;

    @Autowired
    private UserBusinessPoolRepo userBusinessPoolRepo;

    public void handleSingleProject(Mall mall, MallApply mallApply, long updatorId, String updator) {
        ProjectConfig proj = new ProjectConfig();
        proj.setName(mall.getName());
        proj.setIdList(new ArrayList<>());
        proj.getIdList().add(mall.getId());
        proj.setCreatorId(mall.getCreatorID());
        proj.setCreator(mall.getCreator());
        proj.setUpdatorId(mall.getCreatorID());
        proj.setUpdator(mall.getCreator());
        projectConfigRepo.save(proj);

        int groupCRMType = mallApply.getGroupCRMType() != null ? mallApply.getGroupCRMType() : CRMType.UnKnown.getCode();
        MallGroup mallGroup = initMallGroup(proj, mall.getName(), mallApply.getProjectType(), 
                mallApply.getGroupBonusType(), mallApply.getPrivateCRMGroupID(), groupCRMType, mallApply.getDesc());
        
        if (mallGroup != null) {
            mall.setGroupID(mallGroup.getId());

            UserBusinessPool userBusinessPool = new UserBusinessPool();
            userBusinessPool.setGroupID(mallGroup.getId());
            userBusinessPool.setBusinessType(1);
            userBusinessPool.setName(mall.getName());
            userBusinessPool.setStatus(Status.Normal.getCode());
            userBusinessPool.setIdList(new ArrayList<>());
            userBusinessPool.getIdList().add(mall.getId());
            userBusinessPoolRepo.save(userBusinessPool);

            Query query = new Query(Criteria.where("GroupID").is(mallGroup.getId()));
            Update update = new Update().set("BusinessPoolID", userBusinessPool.getId());
            mallSubGroupRepo.getMongoTemplate().updateFirst(query, update, MallSubGroup.class);
        }
    }

    public void handleGroupProject(Mall mall, MallApply mallApply, long updatorId, String updator) {
        if (mallApply.getGroupID() != null && mallApply.getGroupID() == -1) {
            createNewGroup(mall, mallApply, updatorId, updator);
        } else if (mallApply.getGroupID() != null && mallApply.getGroupID() != -1) {
            joinExistingGroup(mall, mallApply, updatorId, updator);
        }
    }

    public void createNewGroup(Mall mall, MallApply mallApply, long updatorId, String updator) {
        ProjectConfig proj = new ProjectConfig();
        proj.setName(mallApply.getAddGroupName());
        proj.setIdList(new ArrayList<>());
        proj.getIdList().add(mall.getId());
        proj.setCreatorId(mall.getCreatorID());
        proj.setCreator(mall.getCreator());
        proj.setUpdatorId(mall.getCreatorID());
        proj.setUpdator(mall.getCreator());
        projectConfigRepo.save(proj);

        int groupCRMType = mallApply.getGroupCRMType() != null ? mallApply.getGroupCRMType() : CRMType.UnKnown.getCode();
        MallGroup mallGroup = initMallGroup(proj, mallApply.getAddGroupName(), mallApply.getProjectType(),
                mallApply.getGroupBonusType(), mallApply.getPrivateCRMGroupID(), groupCRMType, mallApply.getDesc());

        if (mallGroup != null) {
            mall.setGroupID(mallGroup.getId());

            UserBusinessPool userBusinessPool = new UserBusinessPool();
            userBusinessPool.setGroupID(mallGroup.getId());
            userBusinessPool.setBusinessType(1);
            userBusinessPool.setName(mallApply.getUserBusinessMemberBonusPoolName() != null ? 
                    mallApply.getUserBusinessMemberBonusPoolName() : mall.getName());
            userBusinessPool.setStatus(Status.Normal.getCode());
            userBusinessPool.setIdList(new ArrayList<>());
            userBusinessPool.getIdList().add(mall.getId());
            userBusinessPoolRepo.save(userBusinessPool);

            Query query = new Query(Criteria.where("GroupID").is(mallGroup.getId()));
            Update update = new Update().set("BusinessPoolID", userBusinessPool.getId());
            mallSubGroupRepo.getMongoTemplate().updateFirst(query, update, MallSubGroup.class);
        }
    }

    public void joinExistingGroup(Mall mall, MallApply mallApply, long updatorId, String updator) {
        MallGroup selectMallGroup = mallGroupRepo.findById(mallApply.getGroupID());
        if (selectMallGroup == null || selectMallGroup.getId() <= 0) {
            return;
        }

        mall.setGroupID(mallApply.getGroupID());
        mall.setGroupName(selectMallGroup.getName());

        Query query = new Query(Criteria.where("GroupID").is(mallApply.getGroupID()));
        MallSubGroup mallSubGroup = mallSubGroupRepo.get(query);
        if (mallSubGroup != null) {
            mall.setSubGroupID(mallSubGroup.getId());
            mall.setSubGroupName(mallSubGroup.getName());
        }

        ProjectConfig projectConfig = projectConfigRepo.findById(selectMallGroup.getProjectConfigID());
        if (projectConfig != null && projectConfig.getId() > 0) {
            if (projectConfig.getIdList() == null) {
                projectConfig.setIdList(new ArrayList<>());
            }
            projectConfig.getIdList().add(mall.getId());
            projectConfigRepo.save(projectConfig);
        }

        if (mallApply.getUserBusinessMemberBonusPoolID() != null) {
            initUserBusinessPool(mallApply.getUserBusinessMemberBonusPoolID(), mall.getId(), true);
        }

        mallRepo.save(mall);
    }

    public MallGroup getMallGroup(ProjectConfig proj) {
        MallGroup mallGroup = new MallGroup();
        mallGroup.setName(proj.getName());
        mallGroup.setProjectConfigID(proj.getId());
        mallGroup.setStatus(Status.Normal.getCode());
        mallGroupRepo.save(mallGroup);
        return mallGroup;
    }

    public MallGroup initMallGroup(ProjectConfig proj, String name, Integer projectType, 
                                   Integer groupBonusType, Long privateCRMGroupID, int crmType, String desc) {
        MallGroup mallGroup = new MallGroup();
        mallGroup.setName(name);
        mallGroup.setProjectType(projectType);
        mallGroup.setCrmType(crmType);
        mallGroup.setGroupBonusType(groupBonusType != null ? groupBonusType : GroupBonusType.UnKnown.getCode());
        mallGroup.setPrivateCRMGroupID(privateCRMGroupID);
        mallGroup.setDesc(desc);
        mallGroup.setProjectConfigID(proj.getId());
        mallGroup.setStatus(Status.Normal.getCode());
        mallGroupRepo.save(mallGroup);
        return mallGroup;
    }

    public void handleMallGroupRelation(Mall mall, MallGroup group, long updatorId, String updator) {
        if (group.getProjectType() == 1 || 
            (group.getProjectType() == 2 && group.getGroupBonusType() != null && 
             group.getGroupBonusType() == GroupBonusType.SingleGroupBonus.getCode())) {
            
            UserBusinessPool pool = new UserBusinessPool();
            pool.setIdList(new ArrayList<>());
            pool.getIdList().add(mall.getId());
            pool.setName(mall.getName());
            pool.setGroupID(group.getId());
            pool.setBusinessType(1);
            pool.setCreator(updator);
            pool.setCreatorID(updatorId);
            pool.setCreateTime(LocalDateTime.now());
            pool.setStatus(Status.Normal.getCode());
            pool.setUpdator(updator);
            pool.setUpdateTime(LocalDateTime.now());
            pool.setUpdatorID(updatorId);
            userBusinessPoolRepo.save(pool);

            mall.setBonusPoolID(pool.getId());
            mall.setMemberPoolID(pool.getId());

            if (group.getCrmType() == CRMType.CloudGroupCRM.getCode() ||
                group.getCrmType() == CRMType.PrivateGroupCRM2.getCode()) {
                MallSubGroup subGroup = new MallSubGroup();
                subGroup.setGroupID(group.getId());
                subGroup.setGroupName(group.getName());
                subGroup.setAddress(mall.getAddress());
                subGroup.setLogo(mall.getLogo());
                subGroup.setName(mall.getName());
                subGroup.setTelphone(mall.getTelphone());
                subGroup.setEnName(mall.getEnName());
                subGroup.setDesc(mall.getDesc());
                subGroup.setCity(mall.getCity());
                subGroup.setDistrict(mall.getDistrict());
                subGroup.setCreator(updator);
                subGroup.setCreatorID(updatorId);
                subGroup.setUpdator(updator);
                subGroup.setUpdatorID(updatorId);
                subGroup.setBusinessPoolID(pool.getId());
                subGroup.setProjectConfigID(group.getProjectConfigID());
                mallSubGroupRepo.save(subGroup);

                mall.setSubGroupID(subGroup.getId());
                mall.setSubGroupName(subGroup.getName());
            }
        }

        if (group.getProjectType() == 2 && group.getGroupBonusType() != null && 
            group.getGroupBonusType() == GroupBonusType.AllGroupBonus.getCode()) {
            Query query = new Query(Criteria.where("GroupID").is(mall.getGroupID())
                    .and("Status").is(Status.Normal.getCode()));
            UserBusinessPool pool = userBusinessPoolRepo.get(query);
            if (pool != null) {
                mall.setBonusPoolID(pool.getId());
                mall.setMemberPoolID(pool.getId());

                if (pool.getIdList() == null) {
                    pool.setIdList(new ArrayList<>());
                }
                pool.getIdList().add(mall.getId());
                userBusinessPoolRepo.save(pool);

                Query subGroupQuery = new Query(Criteria.where("GroupID").is(mall.getGroupID())
                        .and("BusinessPoolID").is(pool.getId())
                        .and("Status").is(Status.Normal.getCode()));
                MallSubGroup subGroup = mallSubGroupRepo.get(subGroupQuery);
                if (subGroup != null) {
                    mall.setSubGroupID(subGroup.getId());
                    mall.setSubGroupName(subGroup.getName());
                }
            }
        }

        mallRepo.save(mall);
    }

    public void initUserBusinessPool(long poolID, long mid, boolean isMember) {
        UserBusinessPool businessPool = userBusinessPoolRepo.findById(poolID);
        if (businessPool != null) {
            if (businessPool.getIdList() == null) {
                businessPool.setIdList(new ArrayList<>());
            }
            businessPool.getIdList().add(mid);
            userBusinessPoolRepo.save(businessPool);

            if (isMember) {
                Query query = new Query(Criteria.where("BusinessPoolID").is(poolID));
                MallSubGroup mallSubGroup = mallSubGroupRepo.get(query);
                if (mallSubGroup != null && mallSubGroup.getId() > 0) {
                    Query mallQuery = new Query(Criteria.where("_id").is(mid));
                    Update update = new Update()
                            .set("SubGroupID", mallSubGroup.getId())
                            .set("SubGroupName", mallSubGroup.getName());
                    mallRepo.getMongoTemplate().updateFirst(mallQuery, update, Mall.class);
                }
            }
        }
    }
}