package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * VPage纯数据类 - 仅包含页面数据和上下文信息，无任何业务逻辑
 */
@Data
public class VPageContext {

    @JsonProperty("Page")
    public IndexPage page;

    @JsonProperty("ExItemList")
    public List<IPageItem> exItemList;

    @JsonProperty("MallId")
    private Long mallId;

    @JsonProperty("UserId")
    private Long userId;

    @JsonProperty("UserName")
    private String userName;

    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @JsonProperty("IsPubModel")
    private Boolean isPubModel;

    @JsonProperty("SysResList")
    public List<SysfunctionRes> SysResList;

    @JsonProperty("RowResList")
    public List<SysfunctionRes> RowResList;

    @JsonProperty("BottomResList")
    public List<SysfunctionRes> BottomResList;

    @JsonProperty("UserInfoResList")
    public List<SysfunctionRes> UserInfoResList;

    public VPageContext() {
        this.SysResList = new ArrayList<>();
        this.RowResList = new ArrayList<>();
        this.BottomResList = new ArrayList<>();
        this.UserInfoResList = new ArrayList<>();
        this.isPubModel = true;
        this.exItemList = new ArrayList<>();
    }

    public VPageContext(IndexPage page, List<IPageItem> pageItemList,
                       Long mallID, Long userID, String userName, LocalDateTime updateTime) {
        this();
        this.page = page;
        this.exItemList = pageItemList != null ? pageItemList : new ArrayList<>();
        this.mallId = mallID;
        this.userId = userID;
        this.userName = userName;
        this.updateTime = updateTime;
    }

    public VPageContext(IndexPage page, List<IPageItem> pageItemList,
                       Long mallID, Long userID, String userName) {
        this(page, pageItemList, mallID, userID, userName, LocalDateTime.now());
    }

    public Boolean getIsPubModel() {
        return isPubModel != null ? isPubModel : true;
    }

    public void setIsPubModel(Boolean isPubModel) {
        this.isPubModel = isPubModel;
    }
}