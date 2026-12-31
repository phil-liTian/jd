package com.jd.mallcoo.open.api.web.service.mall;

import com.jd.mallcoo.open.api.web.client.mall.MallClient;
import com.jd.mallcoo.open.api.web.client.mall.request.*;
import com.jd.mallcoo.open.api.web.client.mall.response.MallCategoryModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.mall.CommercialModel;
import com.jd.mallcoo.open.api.web.model.mall.InsertMallCateParam;
import com.jd.mallcoo.open.api.web.model.mall.MallCategoryV2Model;
import com.jd.mallcoo.open.api.web.model.mall.UpdateCommercialListParam;
import com.jd.mallcoo.open.api.web.model.mall.UpdateMallCateParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.util.ImageUtil;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 商场业态服务
 */
@Slf4j
@Service
public class CommercialService {

    @Autowired
    private MallClient mallClient;

    @Autowired
    private ImageUtil imageUtil;

    /**
     * 获取商场业态列表 单日800
     */
    public APIResponse<List<CommercialModel>> getList(Long mallID) {
        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            GetMallCateListRequest request = new GetMallCateListRequest();
            request.setMallID(mallID);

            List<MallCategoryModel> dataList = mallClient.getMallCategoryList(request);

            if (dataList == null) {
                return APIResponse.fail(-1, "服务调用失败");
            }

            List<CommercialModel> commercialList = dataList.stream()
                .map(t -> {
                    CommercialModel model = new CommercialModel();
                    model.setId(Long.parseLong(t.getCode()));
                    model.setName(t.getName());
                    model.setIcon(ImageUtil.getPhotoByUrl(t.getIcon()));
                    return model;
                })
                .collect(Collectors.toList());

            return APIResponse.success(commercialList);
        } catch (Exception ex) {
            log.error("CommercialService.getList error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 更新商场业态（同步） 单日40
     */
    public APIResponse<Void> update(Long mallID, UpdateCommercialListParam param) {
        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            UpdateMallCategoryListRequest request = new UpdateMallCategoryListRequest();
            request.setMallID(mallID);

            List<UpdateMallCategoryModel> categoryModels = param.getCommercialList().stream()
                .map(o -> {
                    UpdateMallCategoryModel model = new UpdateMallCategoryModel();
                    model.setCategoryID(o.getId());
                    model.setName(urlDecode(o.getName()));
                    model.setParentCategoryID(o.getParentID());
                    model.setLevel(o.getType());
                    model.setStatus(o.getStatus());
                    return model;
                })
                .collect(Collectors.toList());

            request.setMallCaregoryModelList(categoryModels);

            Boolean ok = mallClient.updateMallCategoryList(request);

            if (ok == null || !ok) {
                return APIResponse.fail(-1, "服务调用失败");
            }

            return APIResponse.success();
        } catch (Exception ex) {
            log.error("CommercialService.update error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 新增业态 一年没有访问量
     */
    public APIResponse<MallCategoryV2Model> insertMallCategory(InsertMallCateParam param, Long mallID) {
        String icon = "";

        try {
            if (StringUtils.hasText(param.getIcon()) && param.getParentID() == null) {
                ImageUtil.Upload2Result imgUpload2 = imageUtil.upload2(param.getIcon());
                if (StringUtils.hasText(imgUpload2.getErr()) && imgUpload2.getFilePath() == null) {
                    return APIResponse.fail(-1, "图片上传失败:" + imgUpload2.getErr());
                }
                icon = "sp_mall/" + imgUpload2.getFilePath();
            } else {
                icon = param.getIcon();
            }
        } catch (Exception e) {
            log.error("图片上传失败", e);
            return APIResponse.fail(-1, "图片上传失败:" + e.getMessage());
        }

        try {
            InsertMallCateRequest request = new InsertMallCateRequest();
            request.setMallID(mallID);
            request.setParentID(param.getParentID());
            request.setName(urlDecode(param.getName()));
            request.setIcon(icon);
            request.setOrder(param.getOrder());
            request.setCategoryType(param.getCategoryType());

            MallCategoryV2Model result = mallClient.insertMallCategory(request);

            if (result == null) {
                return APIResponse.fail(-1, "服务调用失败");
            }

            return APIResponse.success(result);
        } catch (Exception ex) {
            log.error("CommercialService.insertMallCategory error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 更新业态 一年没有访问量
     */
    public APIResponse<MallCategoryV2Model> updateMallCategory(UpdateMallCateParam param, Long mallID) {
        String icon = "";

        try {
            if (StringUtils.hasText(param.getIcon())) {
                ImageUtil.Upload2Result imgUpload2 = imageUtil.upload2(param.getIcon());
                if (StringUtils.hasText(imgUpload2.getErr()) && imgUpload2.getFilePath() == null) {
                    return APIResponse.fail(-1, "图片上传失败:" + imgUpload2.getErr());
                }
                icon = "sp_mall/" + imgUpload2.getFilePath();
            } else {
                icon = param.getIcon();
            }
        } catch (Exception e) {
            log.error("图片上传失败", e);
            return APIResponse.fail(-1, "图片上传失败:" + e.getMessage());
        }

        try {
            UpdateMallCateRequest request = new UpdateMallCateRequest();
            request.setId(param.getId());
            request.setMallID(mallID);
            request.setName(urlDecode(param.getName()));
            request.setIcon(icon);
            request.setOrder(param.getOrder());
            request.setCategoryType(param.getCategoryType());

            MallCategoryV2Model result = mallClient.updateMallCategory(request);

            if (result == null) {
                return APIResponse.fail(-1, "服务调用失败");
            }

            return APIResponse.success(result);
        } catch (Exception ex) {
            log.error("CommercialService.updateMallCategory error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * URL解码
     */
    private String urlDecode(String str) {
        if (!StringUtils.hasText(str)) {
            return str;
        }
        try {
            return URLDecoder.decode(str, "UTF-8");
        } catch (UnsupportedEncodingException e) {
            log.error("URL解码失败", e);
            return str;
        }
    }
}
