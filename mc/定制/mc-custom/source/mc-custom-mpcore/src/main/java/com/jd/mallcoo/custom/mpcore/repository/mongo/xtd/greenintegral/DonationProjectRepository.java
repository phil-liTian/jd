package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.DonationProjectDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.DonationProjectListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.DonationProject;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2022-08-12
 */
@Repository
public class DonationProjectRepository extends BaseRepository<DonationProject> {
    /**
     * 更新项目信息
     * @return
     */
    public boolean updateProject(DonationProject project){
        Criteria criteria = Criteria.where(DBConsts.ID).is(project.getId());
        Update update = new Update();
        update.set("Name",project.getName());
        update.set("BriefIntroduction",project.getBriefIntroduction());
        update.set("Introduction",project.getIntroduction());
        update.set("Rule",project.getRule());
        update.set("Picture",project.getPicture());
        update.set("Certificate",project.getCertificate());
        update.set("Rank",project.getRank());
        update.set("Thumbnail",project.getThumbnail());
        update.set("ShowStartTime",project.getShowStartTime());
        update.set("ShowEndTime",project.getShowEndTime());
        update.set("StartTime",project.getStartTime());
        update.set("EndTime",project.getEndTime());
        update.set("MaxIntegral",project.getMaxIntegral());
        update.set("UserMaxIntegral",project.getUserMaxIntegral());
        update.set(DBConsts.UPDATOR_ID,project.getUpdatorId());
        update.set(DBConsts.UPDATOR,project.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.findAndModify(new Query(criteria), update, DonationProject.class);
        return updateResult!=null;
    }

    /**
     * 根据ID获取详情数据
     * @param id
     * @param mallId
     * @return
     */
    public DonationProject getProjectById(long id,long mallId){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(criteria), DonationProject.class);
    }

    /**
     * 获取活动分页数据
     * @param request
     * @return
     */
    public Pager<DonationProjectDto> getProjectList(DonationProjectListRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        var now=LocalDateTime.now();
        if(request.getStatus()!=null){
            criteria.and("Status").is(request.getStatus());
        }
        if(StringUtils.isNotEmpty(request.getName())){
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria=criteria.and("Name").regex(pattern);
        }
        if (request.getTimeStart() != null&&request.getTimeEnd()!=null) {
            criteria.andOperator( new Criteria().orOperator(Criteria.where("StartTime").gte(request.getTimeStart()),Criteria.where("EndTime").lte(request.getTimeEnd())));
        }else if(request.getTimeStart() != null){
            criteria.andOperator(Criteria.where("StartTime").gte(request.getTimeStart()));
        }else if(request.getTimeEnd()!=null){
            criteria.andOperator(Criteria.where("EndTime").lte(request.getTimeEnd()));
        }

        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, DonationProject.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<DonationProject> list = mongoTemplate.find(query, DonationProject.class);
        var dto = ModelConverterUtil.toVos(list, DonationProjectDto.class);
        return new Pager<DonationProjectDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     * 更新状态
     * @return
     */
    public boolean updateStatus(int status,long id){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        if(status==-1){
            update.set("IsDel",true);
        }
        update.set("Status",status);
        var result = mongoTemplate.findAndModify(new Query(criteria), update, DonationProject.class);
        return result !=null;
    }
}
