package com.jd.mallcoo.synccore.service.kafka.mp.spmall;

import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.saas.ProjectSaas;
import com.jd.mallcoo.synccore.model.mp.spmall.MallRequest;
import com.jd.mallcoo.synccore.repository.information.ColumnConfigRepo;
import com.jd.mallcoo.synccore.repository.saas.DataSyncLogRepository;
import com.jd.mallcoo.synccore.repository.saas.ProjectSaasRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_MallRepository;
import com.jd.mallcoo.synccore.repository.usercenter.UserCenter_UserBusinessPoolRepository;
import com.jd.mallcoo.synccore.service.kafka.mp.SaasCommonUtil;
import com.mysql.cj.util.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.stream.Collector;
import java.util.stream.Collectors;

/**
 * The Service for Mp.Mall syncing to SAAS
 *
 * @author wangchongfei
 * @date 2021/7/22 15:54
 */
@Service
public class MP_MallService {

    @Autowired
    ProjectSaasRepository projectSaasRep;

    @Autowired
    SPMall_MallRepository spMall_mallRep;

    @Autowired
    UserCenter_UserBusinessPoolRepository userCenter_userBusinessPoolRep;

    @Autowired
    ColumnConfigRepo columnConfigRepo;

    @Autowired
    private DataSyncLogRepository dataSyncLogRep;
    /**
     * 商场数据变更
     *
     * @param request
     */
    public void syncUpdate(MallRequest request) {
        try
        {
            //数据被删除（物理删除）
            if (request.get__deleted()!=null && request.get__deleted()) {
                projectSaasRep.delete(request.getId());
            }
            //创建或修改
            else if (request.get__op().equalsIgnoreCase("c") || request.get__op().equalsIgnoreCase("u")) {
                addOrUpdateToSaas(request);
            }
        }
        catch (Exception ex)
        {
            String message=ex.toString().substring(0,ex.toString().length()>256?255: ex.toString().length());

            dataSyncLogRep.insert(request.get__collection(),""+request.getId(),"project",0,message);
        }
    }

    /**
     * 新增/更新
     * @param request
     */
    public void addOrUpdateToSaas(MallRequest request)
    {
        request=spMall_mallRep.getById(request.getId());
        if(request==null)
        {
            //spMall中不存在这条数据，则不需要更新
            return;
        }
        ProjectSaas dataNew=dataBox(request);

        //fix-20230628: 卓越需要新建一个项目，做成会员通积分不通，所以将卓越所有的积分池和会员池字段不做同步，交由人工维护
        Long zhuoyueGroupId=1818L;

        ProjectSaas dataOld=projectSaasRep.getById(request.getId());
        if(dataOld==null)
        {
            if(dataNew.getGroupId().equals(zhuoyueGroupId))
            {
                dataNew.setMemberPoolId(0L);
                dataNew.setBonusPoolId(0L);
            }
            //设置默认值，并新增
            dataNew.setProjectType(1);
            dataNew.setBizStatus(BizStatusEnum.NORMAL.getCode());
            projectSaasRep.insert(dataNew);
        }
        else
        {
            if(dataNew.getGroupId().equals(zhuoyueGroupId))
            {
                dataNew.setMemberPoolId(dataOld.getMemberPoolId());
                dataNew.setBonusPoolId(dataOld.getBonusPoolId());
            }
            //更新
            projectSaasRep.updateById(dataNew);
        }

        return;
    }

    /**
     * 数据封装
     * @param request
     * @return
     */
    public ProjectSaas dataBox(MallRequest request)
    {

      /*  var columnConfigs= columnConfigRepo.getColMap("crm_saas", "project");*/

        ProjectSaas projectSaas=new ProjectSaas();
        projectSaas.setId(request.getId());
        projectSaas.setGroupId(request.getGroupID()==null?0:request.getGroupID());
        /*projectSaas.setMemberPoolId(request.getMemberPoolID()==null?0L:request.getMemberPoolID());
        projectSaas.setBonusPoolId(request.getBonusPoolID()==null?0L:request.getBonusPoolID());*/
        projectSaas.setMemberPoolId(0L);
        projectSaas.setBonusPoolId(0L);
        var userBusinessPools=userCenter_userBusinessPoolRep.getByMallId(request.getId());
        if(userBusinessPools!=null && userBusinessPools.size()>0)
        {
            var memberPool=userBusinessPools.stream().filter(x->x.getBusinessType()==1 || x.getBusinessType()==3).collect(Collectors.toList());
            if(memberPool!=null && memberPool.size()>0) {
               projectSaas.setMemberPoolId(memberPool.get(0).getId());
            }
           var bonusPool=userBusinessPools.stream().filter(x->x.getBusinessType()==2 || x.getBusinessType()==3).collect(Collectors.toList());
           if(bonusPool!=null && bonusPool.size()>0) {
               projectSaas.setBonusPoolId(bonusPool.get(0).getId());
           }
        }

        projectSaas.setIsTest((request.getMallType()==null || request.getMallType()!=1)?0:1);
        projectSaas.setOutId("0");
        projectSaas.setPjName(request.getName());
        projectSaas.setPjNameEn(request.getENName());
        projectSaas.setAddress(request.getAddress());
        projectSaas.setProvinceId(request.getProvinceID());
        projectSaas.setProvince(request.getProvince());
        projectSaas.setCityId(request.getCityID());
        projectSaas.setCity(request.getCity());
        projectSaas.setDistrictsId(request.getDistrictID());
        projectSaas.setDistricts(request.getDistrict());

        //电话号码长度限制20
        String telphone=request.getTelphone()==null?"": request.getTelphone().substring(0,request.getTelphone().length()>20?20: request.getTelphone().length());
        projectSaas.setTelphone(telphone);

        projectSaas.setLogo(request.getLogo());
        projectSaas.setBizStatus(SaasCommonUtil.getBizStatus(request.getStatus()));
        //简介字段不同步
       /* String desc=request.getDesc();
        if(columnConfigs.containsKey("pj_desc")) {
            String maxLengthStr= columnConfigs.get("pj_desc").maxLength;
            try {

                int maxLength= Integer.parseInt(maxLengthStr);
                desc=request.getDesc().substring(0, maxLength);

            } catch (NumberFormatException e) {

                e.printStackTrace();

            }
        }
        projectSaas.setPjDesc(desc);*/

        return projectSaas;
    }
}
