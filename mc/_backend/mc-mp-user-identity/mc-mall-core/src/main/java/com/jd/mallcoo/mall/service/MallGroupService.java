package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.mall.dao.MallGroupDao;
import com.jd.mallcoo.mall.dao.OrganizationDao;
import com.jd.mallcoo.mall.pojo.MallGroup;
import com.jd.mallcoo.mall.pojo.Organization;
import com.jd.mallcoo.mp.user.common.DeployModel;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallGroupSimpleDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * @author damon
 * @date 2020-08-17
 */
@Service
public class MallGroupService {

   @Autowired
   private MallGroupDao mallGroupDao;

   @Autowired
   private OrganizationDao organizationDao;


   /**
    * 查询所有集团
    */
   public List<MallGroupSimpleDTO> getAllMallGroups() {
      if (DeployModel.isLocal()) {
         var result = new ArrayList<MallGroupSimpleDTO>();
         //采用本地组织表内存的集团信息代表线下部署的集团
         List<Organization> groups = organizationDao.getGroupOrgList();
         for (var group : groups) {
            result.add(new MallGroupSimpleDTO(group.getGroupId(), group.getName()));
         }
         return result;
      } else {
         List<MallGroup> list = mallGroupDao.getAllMallGroup();
         return ModelConverter.toVos(list, MallGroupSimpleDTO.class);
      }
   }

   /**
    * 根据集团ID查询集团
    */
   public List<MallGroupSimpleDTO> getGroupListByIds(List<Long> ids) {
      if (DeployModel.isLocal()) {
         var result = new ArrayList<MallGroupSimpleDTO>();
         //采用本地组织表内存的集团信息代表线下部署的集团
         List<Organization> groups = organizationDao.getByCodes(ids, 1);
         for (var group : groups) {
            result.add(new MallGroupSimpleDTO(group.getGroupId(), group.getName()));
         }
         return result;
      } else {
         List<MallGroup> list = mallGroupDao.getMallGroupListByIds(ids);
         return ModelConverter.toVos(list, MallGroupSimpleDTO.class);
      }
   }

   /**
    * 查询一个集团
    */
   public MallGroupSimpleDTO getMallGroup(Long groupId) {
      if (DeployModel.isLocal()) {
         var group = organizationDao.getByCode(groupId, 1);
         if (group != null) {
            return new MallGroupSimpleDTO(group.getGroupId(), group.getName());
         }
      } else {
         var group = mallGroupDao.getMallGroup(groupId);
         if (group != null) {
            return new MallGroupSimpleDTO(group.getId(), group.getName());
         }
      }
      return new MallGroupSimpleDTO();
   }
}
