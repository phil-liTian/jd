package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.crm.contract.client.CrmServiceClient;
import com.jd.mallcoo.crm.contract.request.GetMallByIdRequest;
import com.jd.mallcoo.crm.contract.request.GetMallListByIdsRequest;
import com.jd.mallcoo.mall.dao.MallDao;
import com.jd.mallcoo.mall.pojo.Mall;
import com.jd.mallcoo.mall.pojo.Todo;
import com.jd.mallcoo.mp.user.common.DeployModel;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallSimpleDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

/**
 * @author damon
 * @date 2020-08-17
 */
@Service
public class MallService {

   @Resource
   private CrmServiceClient crmClient;

   @Autowired
   private MallDao mallDao;


   /**
    * 商场ID查询[兼容本地/线上]
    *
    * @param mallId 商场ID
    * @return 商场实体
    */
   public MallSimpleDTO getMallInfo(Long mallId) {
      if (DeployModel.isLocal()) {
         var dto = new MallSimpleDTO();
         var request = new GetMallByIdRequest();
         request.setMallId(mallId);
         var resultVO = crmClient.getMallById(request);
         if (resultVO.code.equals(1) && resultVO.data.getBizCode() == 1 && resultVO.data.getData() != null) {
            dto.setId(resultVO.data.getData().getProjectId());
            dto.setGroupId(resultVO.data.getData().getGroupId());
            dto.setName(resultVO.data.getData().getPjName());
            dto.setLogo(resultVO.data.getData().getLogo());
            dto.setEnName(resultVO.data.getData().getPjNameEn());
         }
         return dto;
      } else {
         var result = mallDao.getMall(mallId);
         return ModelConverter.toVo(result, MallSimpleDTO.class);
      }
   }


   /**
    * 商场待处理事项查询
    *
    * @param mallId 商场ID
    * @return 商场实体
    */
   public List<Todo> getMallTodoList(Long mallId) {
      return mallDao.getMallTodoList();
   }

   /**
    * 商场ID列表查询[兼容本地/线上]
    */
   public List<MallSimpleDTO> getMallListByIds(List<Long> mallIds) {
      if (DeployModel.isLocal()) {
         var result = new ArrayList<MallSimpleDTO>();
         var request = new GetMallListByIdsRequest();
         request.setMallIds(mallIds);
         var resultVO = crmClient.getMallListByIds(request);
         if (resultVO.code.equals(1) && resultVO.data.getBizCode() == 1) {
            for (var project : resultVO.data.getData()) {
               var dto = new MallSimpleDTO();
               dto.setId(project.getProjectId());
               dto.setGroupId(project.getGroupId());
               dto.setName(project.getPjName());
               dto.setLogo(project.getLogo());
               dto.setEnName(project.getPjNameEn());
               result.add(dto);
            }
         }
         return result;
      } else {
         var result = mallDao.getMallListByIds(mallIds);
         return ModelConverter.toVos(result, MallSimpleDTO.class);
      }
   }

   /**
    * 查询所有项目[兼容本地/线上]
    */
   public List<MallSimpleDTO> getAllMallList() {
      if (DeployModel.isLocal()) {
         var result = new ArrayList<MallSimpleDTO>();
         var resultVO = crmClient.getAllMallList();
         if (resultVO.code.equals(1) && resultVO.data.getBizCode() == 1) {
            for (var project : resultVO.data.getData()) {
               var dto = new MallSimpleDTO();
               dto.setId(project.getProjectId());
               dto.setGroupId(project.getGroupId());
               dto.setName(project.getPjName());
               dto.setLogo(project.getLogo());
               dto.setEnName(project.getPjNameEn());
               result.add(dto);
            }
         }
         return result;
      } else {
         var result = mallDao.getAllMallList();
         return ModelConverter.toVos(result, MallSimpleDTO.class);
      }
   }

   /**
    * 根据id查询所有正常状态的商场
    *
    * @param ids 商场id集合
    * @return List<Mall>
    */
   public List<Mall> getNormalMallListByIds(List<Long> ids) {
      return mallDao.getNormalMallListByIds(ids);
   }
}
