
package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mall.service.MallGroupService;
import com.jd.mallcoo.mall.service.MallService;
import com.jd.mallcoo.mall.service.ShopService;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.pmsn.PlatformSearchRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallGroupSimpleDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallSimpleDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.ShopSimpleDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 平台信息控制器
 *
 * @author xyy
 * @date 2020-08-28
 */
@RestController
@RequestMapping({"/platform"})
public class PlatformController {
   @Autowired
   private MallGroupService mallGroupService;
   @Autowired
   private MallService mallService;
   @Autowired
   private ShopService shopService;


   /**
    * 根据商场ID查询商户列表
    */
   @PostMapping({"/shop/getByMallIds"})
   public List<ShopSimpleDTO> searchShop(@RequestBody @Validated PlatformSearchRequest request) {
      return this.shopService.getShopByMallIds(request.getMallIds());
   }

   /**
    * 根据商场ID查询商场列表
    */
   @PostMapping({"/mall/getByIds"})
   public List<MallSimpleDTO> getMallByIds(@RequestBody PlatformSearchRequest request) {
      return this.mallService.getMallSimpleListByIds(request.getMallIds());
   }

   /**
    * 查询当前用户管理的商场
    */
   @PostMapping({"/mall/current"})
   public List<MallSimpleDTO> getCurrentUserMall() {
      if (AuthContextUtil.getCurrentUser().getUserType().equals(1)) {
         return this.mallService.getAllMallList();
      } else {
         return this.mallService.getMallSimpleListByIds(AuthContextUtil.getCurrentUser().getMallIdList());
      }
   }

   /**
    * 查询当前用户管理的集团
    */
   @PostMapping({"/group/current"})
   public List<MallGroupSimpleDTO> getCurrentUserMallGroup() {
      if (AuthContextUtil.getCurrentUser().getUserType().equals(1)) {
         return this.mallGroupService.getAllMallGroups();
      } else {
         return this.mallGroupService.getGroupListByIds(AuthContextUtil.getCurrentUser().getGroupIdList());
      }
   }
}
