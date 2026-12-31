package com.jd.mallcoo.crm.service;

import com.google.common.base.Joiner;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.common.utils.PinyinUtil;
import com.jd.mallcoo.crm.contract.request.ShopRequest;
import com.jd.mallcoo.crm.contract.response.dto.ShopSaveDTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ShopTypeEnum;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.crm.pojo.Shop;
import com.jd.mallcoo.crm.repository.CategoryRepository;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import com.jd.mallcoo.crm.repository.ShopRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.EnumSet;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Service
public class ShopService {
    @Autowired
    private ShopRepository shopRepository;

    @Autowired
    private ProjectRepository projectRepository;

    @Autowired
    private CategoryRepository categoryRepository;

    public List<Shop> listShopByProjectId(Long projectId) {
        return shopRepository.getShopsByProjectId(projectId);
    }

    //region 商户添加编辑
    public BizResult<ShopSaveDTO> shopAddModify(ShopRequest request) {
        if (request.getShopId() == null) {
            request.setShopId(0L);
        }
        if (request.getCommercialTypeCode() == null) {
            request.setCommercialTypeCode(0);
        }
        if (request.getSubCommercialTypeCode() == null) {
            request.setSubCommercialTypeCode(0);
        }
        BizResult<ShopSaveDTO> res = new BizResult<>();
        //region 参数判断
        if (request.getProjectId() <= 0 || StringUtils.isEmpty(request.getThirdShopId())) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        if (request.getBizStatus() != null && (request.getBizStatus() < 1 || request.getBizStatus() > 2)) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }

        if (request.getShopType() != null) {
            boolean isShopTypeEnum = false;
            for (ShopTypeEnum e : ShopTypeEnum.values()) {
                if (e.getCode() == request.getShopType()) {
                    isShopTypeEnum = true;
                    break;
                }
            }
            if (!isShopTypeEnum) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "ShopType值错误");
            }
        }

        var mallObj = projectRepository.getById(request.getProjectId()); //await mallRepo.GetAsync(g = > g.ID == request.MallID && g.Status == Status.Normal);
        if (mallObj == null) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "ProjectID[" + request.getProjectId() + "]不存在");
        }

        Category categoryObj = null;
        Category P_categoryObj = null;

        if (!StringUtils.isEmpty(request.getThirdMallCategoryId())) {
            categoryObj = categoryRepository.getThirdCategoryID(request.getProjectId(), request.getThirdMallCategoryId(), 2); //await mallCategoryRepo.GetAsync(g = > g.ThirdMallCategoryID == request.ThirdMallCategoryID && g.Level == 2 && g.MallID == request.MallID && g.Status != Status.Deleted)
            if (categoryObj == null) {
                return new BizResult(BizCodeEnum.CATEGORY_NORMAL.getCode(), "二级业态的ID不存在");
            }

            P_categoryObj = categoryRepository.getCode(request.getProjectId(), categoryObj.getParentId(), 1); //await mallCategoryRepo.GetAsync(g = > g.Code == categoryObj.ParentID && g.Level == 1 && g.MallID == request.MallID && g.Status != Status.Deleted)            ;
            if (P_categoryObj == null) {
                return new BizResult(BizCodeEnum.CATEGORY_NORMAL.getCode(), "传的二级业态的ID对应的父业态不存在");
            }
        } else {
            if (request.getSubCommercialTypeCode() > 0) {
                categoryObj = categoryRepository.getCode(request.getProjectId(), request.getSubCommercialTypeCode(), 2); //await mallCategoryRepo.GetAsync(g = > g.Code == request.SubCommercialTypeCode && g.Level == 2 && g.MallID == request.MallID && g.Status != Status.Deleted)                ;
                if (categoryObj == null) {
                    return new BizResult(BizCodeEnum.CATEGORY_NORMAL.getCode(), "二级业态的Code不存在");
                }
                P_categoryObj = categoryRepository.getCode(request.getProjectId(), categoryObj.getParentId(), 1); //await mallCategoryRepo.GetAsync(g = > g.Code == categoryObj.ParentID && g.Level == 1 && g.MallID == request.MallID && g.Status != Status.Deleted);
                if (P_categoryObj == null) {
                    return new BizResult(BizCodeEnum.CATEGORY_NORMAL.getCode(), "传的二级业态的Code对应的父业态不存在");
                }
            }
        }
        //endregion

        Shop shopObj = null;
        if (request.getShopId() > 0) {
            shopObj = shopRepository.getShopById(request.getShopId()); //await shopRepo.GetAsync(g => g.ID == request.ShopID && g.MallID == request.MallID && g.Status != Status.Deleted);
            if (shopObj != null && !shopObj.getBizStatus().equals(BizStatusEnum.DELETED.getCode()) && shopObj.getProjectId().equals(request.getProjectId())) {
                Shop shopObj2 = shopRepository.getThirdShopID(request.getProjectId(), request.getThirdShopId()); //await shopRepo.GetAsync(g = > g.ThirdShopID == request.ThirdShopID && g.MallID == request.MallID && g.Status != Status.Deleted);
                if (shopObj2 != null) {
                    if (!shopObj.getId().equals(shopObj2.getId())) {
                        return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "ThirdShopID[" + request.getThirdShopId() + "]已经存在");
                    }
                }
            } else {
                shopObj = shopRepository.getThirdShopID(request.getProjectId(), request.getThirdShopId()); //await shopRepo.GetAsync(g => g.ThirdShopID == request.ThirdShopID && g.MallID == request.MallID && g.Status != Status.Deleted);
            }
        } else {
            shopObj = shopRepository.getThirdShopID(request.getProjectId(), request.getThirdShopId());  //await shopRepo.GetAsync(g = > g.ThirdShopID == request.ThirdShopID && g.MallID == request.MallID && g.Status != Status.Deleted);
        }


        if (shopObj == null) {
            if (StringUtils.isEmpty(request.getThirdMallCategoryId()) && request.getSubCommercialTypeCode() <= 0) {
                return new BizResult(BizCodeEnum.CATEGORY_NOT_EMPTY.getCode(), "添加商户的时候ThirdMallCategoryID或者SubCommercialTypeCode必须填写一个");
            }

            if (StringUtils.isEmpty(request.getName()) || request.getShopType() == null) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
            }

            //region 添加
            List<String> pinyin = PinyinUtil.getFullAndFirstSpell(request.getName());
            shopObj = new Shop();
            //shopObj.setId();
            shopObj.setGroupId(mallObj.getGroupId());
            shopObj.setProjectId(mallObj.getId());
            shopObj.setName(request.getName());
            shopObj.setSecondaryName(request.getSecondaryName());
            shopObj.setSearchNum(request.getSearchNum());
            shopObj.setPinyin(Joiner.on(",").join(pinyin));
            shopObj.setShopCode("");
            shopObj.setCommercialTypeId(P_categoryObj.getCode());
            shopObj.setCommercialTypeName(P_categoryObj.getName());
            shopObj.setSubCommercialTypeId(categoryObj.getCode());
            shopObj.setSubCommercialTypeName(categoryObj.getName());
            shopObj.setShopType(request.getShopType());
            shopObj.setShopMode(0);
            shopObj.setLogo("");
            shopObj.setPhoto("");
            shopObj.setBizDesc(request.getDesc());
            shopObj.setWeight(1);
            shopObj.setAddress(request.getAddress());
            shopObj.setThirdShopId(request.getThirdShopId());
            shopObj.setCreaterId(0L);
            shopObj.setCreater("接口添加");
            shopObj.setCreateTime(LocalDateTime.now());
            shopObj.setUpdaterId(0L);
            shopObj.setUpdater("接口添加");
            shopObj.setUpdateTime(LocalDateTime.now());
            shopObj.setBizStatus(request.getBizStatus() != null ? request.getBizStatus() : BizStatusEnum.NORMAL.getCode());
            shopObj.setIsDelete(0);
            shopObj.setTelPhoneList(new ArrayList<>());

            shopRepository.insert(shopObj);

            //  endregion
        } else {
            //region 修改
            if (!StringUtils.isEmpty(request.getName())) {
                List<String> pinyin = PinyinUtil.getFullAndFirstSpell(request.getName());
                shopObj.setName(request.getName());
                shopObj.setPinyin(Joiner.on(",").join(pinyin));
            }

            if (!StringUtils.isEmpty(request.getThirdMallCategoryId()) || request.getSubCommercialTypeCode() > 0) {
                shopObj.setSubCommercialTypeId(categoryObj.getCode());
                shopObj.setSubCommercialTypeName(categoryObj.getName());
                shopObj.setCommercialTypeId(P_categoryObj.getCode());
                shopObj.setCommercialTypeName(P_categoryObj.getName());
            }

            if (request.getBizStatus() != null) {
                shopObj.setBizStatus(request.getBizStatus());
            }

            if (request.getShopType() != null) {
                shopObj.setShopType(request.getShopType());
            }

            shopObj.setSecondaryName(request.getSecondaryName());
            shopObj.setAddress(request.getAddress());
            shopObj.setBizDesc(request.getDesc());
            shopObj.setSearchNum(request.getSearchNum());
            shopObj.setUpdateTime(LocalDateTime.now());
            shopObj.setUpdater("接口修改");
            shopObj.setThirdShopId(request.getThirdShopId());
            shopRepository.update(shopObj);
            //endregion
        }
        ShopSaveDTO dto = new ShopSaveDTO();
        dto.setShopId(shopObj.getId());
        res.setData(dto);
        return res;

    }
    //endregion


}
