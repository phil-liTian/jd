package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mp.user.contract.auth.dto.ArticleDTO;
import com.jd.mallcoo.mp.user.contract.auth.dto.WeixinContentDTO;
import com.jd.mallcoo.mp.user.enums.ResponseMsgTypeEnum;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;
import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 18:44
 */
@RestController
@RequestMapping("/scanCode")
@Validated
public class ScanCodeController {

    private final String PIC_DESC = "${picDesc}";

    private final String PIC_URL = "${picUrl}";

    private final String SCAN_CODE_URL = "${scanCodeUrl}";

    /**
     * 微信回调
     *
     * @return
     */
    @RequestMapping(value = "/callBackScanMpUserCode", method = {RequestMethod.GET, RequestMethod.POST})
    public WeixinContentDTO callBackScanMpUserCode() {
        ArticleDTO articleDTO = new ArticleDTO();

        articleDTO.setDescription(PIC_DESC);
        articleDTO.setPicUrl(PIC_URL);
        articleDTO.setTitle("快来激活猫管家商户工具吧");
        articleDTO.setUrl(SCAN_CODE_URL);

        List<ArticleDTO> list = new ArrayList<>();
        list.add(articleDTO);

        WeixinContentDTO contentDTO = new WeixinContentDTO();
        contentDTO.setMsgType(ResponseMsgTypeEnum.NEWS.getCode());
        contentDTO.setArticleList(list);
        return contentDTO;
    }
}
