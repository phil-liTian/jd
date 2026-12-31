package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.DonationCertificate;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.DonationProject;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenMemberQuestRecord;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
@Repository
public class DonationCertificateRepository extends BaseIDRepository<DonationCertificate> {
    @Autowired
    private GreenUserRepository greenUserRepository;
    @Autowired
    private GreenMemberQuestRecordRepository greenMemberQuestRecordRepository;
    /**
     * 证书
     * @return
     */
    public DonationCertificate updateCertificate(DonationProject project,long integral,long userId,String nickName){
        var where = Criteria.where("ProjectId").is(project.getId()).and("UserId").is(userId).and("IsDel").ne(true)
                .orOperator(Criteria.where("Type").is(0),Criteria.where("Type").exists(false));
        var certificate=mongoTemplate.findOne(new Query(where),DonationCertificate.class);
        if(certificate==null){
            certificate= DonationCertificate.CreateEntity(DonationCertificate.class);
            certificate.setCertificate(project.getCertificate());
            certificate.setProjectId(project.getId());
            certificate.setUserId(userId);
            certificate.setProjectName(project.getName());
            certificate.setIntegral(integral);
            certificate.setNickName(nickName);
            certificate.setMallid(project.getMallid());
            certificate.setType(0);
            certificate= saveEntity(certificate);
            greenUserRepository.updateDonate(userId,integral,1L);
            return certificate;
        }
        Update update = new Update();
        update.set("ProjectName",project.getName());
        update.inc("Integral",integral);
        update.set("Certificate",project.getCertificate());
        update.set("Type",0);
        update.set("NickName",nickName);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        certificate=mongoTemplate.findAndModify(new Query(where),update,options, DonationCertificate.class);
        greenUserRepository.updateDonate(userId,integral,null);
        return certificate;
    }

    /**
     * 获取证书数量
     * @return
     */
    public long getCertificateNum(long mallId,long userId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and("IsDel").ne(true);
       return mongoTemplate.count(new Query(where),DonationCertificate.class);
    }

    /**
     * 证书
     * @return
     */
    public DonationCertificate updateCertificate(GreenMemberQuestRecord record, long userId, String nickName){
        var where = Criteria.where("ProjectId").is(record.getQuestId()).and("UserId").is(userId).and("IsDel").ne(true).and("Type").is(1);
        var certificate=mongoTemplate.findOne(new Query(where),DonationCertificate.class);
        if(certificate==null){
            certificate= DonationCertificate.CreateEntity(DonationCertificate.class);
            certificate.setCertificate(record.getCertificate());
            certificate.setProjectId(record.getQuestId());
            certificate.setUserId(userId);
            certificate.setProjectName(record.getPlanName());
            certificate.setIntegral(record.getRewardGreenBonus()==null?0:record.getRewardGreenBonus());
            certificate.setNickName(nickName);
            certificate.setMallid(record.getMallid());
            certificate.setType(1);
            certificate= saveEntity(certificate);
            greenUserRepository.updateDonate(userId,null,1L);
            greenMemberQuestRecordRepository.UpdateCertificateStatus(record.getId(), 1,"发送证书成功",
                    new OperateLog(0,"IMS触发",LocalDateTime.now(),"发送证书成功"));
            return certificate;
        }
        Update update = new Update();
        update.set("ProjectName",record.getPlanName());
        update.inc("Integral",record.getRewardGreenBonus()==null?0:record.getRewardGreenBonus());
        update.set("Certificate",record.getCertificate());
        update.set("NickName",nickName);
        update.set("Type",1);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        certificate=mongoTemplate.findAndModify(new Query(where),update,options, DonationCertificate.class);
        greenMemberQuestRecordRepository.UpdateCertificateStatus(record.getId(), 0,"证书已发送过",
                new OperateLog(0,"IMS触发",LocalDateTime.now(),"证书已发送过"));
        return certificate;
    }

    /**
     * 获取捐赠证书
     * @param projectId
     * @param userId
     * @return
     */
    public DonationCertificate getCertificate(long projectId,long userId){
        var where = Criteria.where("ProjectId").is(projectId).and("UserId").is(userId).and("IsDel").ne(true)
                .orOperator(Criteria.where("Type").is(0),Criteria.where("Type").exists(false));
        return mongoTemplate.findOne(new Query(where),DonationCertificate.class);
    }
}
