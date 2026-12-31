package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 发布页面视图模型 - 纯数据类，对应 .NET VPage
 * <p>
 * 仅承载数据，所有业务逻辑（读DB/写DB/SetActive等）均在 Service 层实现：
 * - 读写草稿：PageDraftService
 * - 读写发布：PagePublishService
 * </p>
 */
@Data
public class VPage {

    @JsonProperty("Page")
    private IndexPage page;

    @JsonProperty("ExItemList")
    private List<IPageItem> exItemList;

    @JsonProperty("MallId")
    private Long mallId;

    @JsonProperty("UserId")
    private Long userId;

    @JsonProperty("UserName")
    private String userName;

    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @JsonProperty("IsPubModel")
    private boolean pubModel = true;

    @JsonProperty("SysResList")
    private List<SysfunctionRes> sysResList;

    @JsonProperty("RowResList")
    private List<SysfunctionRes> rowResList;

    @JsonProperty("BottomResList")
    private List<SysfunctionRes> bottomResList;

    @JsonProperty("UserInfoResList")
    private List<SysfunctionRes> userInfoResList;

    public VPage() {
        this.exItemList = new ArrayList<>();
        this.sysResList = new ArrayList<>();
        this.rowResList = new ArrayList<>();
        this.bottomResList = new ArrayList<>();
        this.userInfoResList = new ArrayList<>();
    }

    public VPage(IndexPage page, List<IPageItem> exItemList, Long mallId, Long userId, String userName) {
        this();
        this.page = page;
        this.exItemList = exItemList != null ? exItemList : new ArrayList<>();
        this.mallId = mallId;
        this.userId = userId;
        this.userName = userName;
    }

    public VPage(IndexPage page, List<IPageItem> exItemList, Long mallId, Long userId, String userName, LocalDateTime updateTime) {
        this(page, exItemList, mallId, userId, userName);
        this.updateTime = updateTime;
    }

    /**
     * 初始化系统功能资源列表，对齐 C# VPageDraft.InitRes。
     * 将前端提交的 4 段 JSON 反序列化为 SysfunctionRes 列表，供 UpdateItems 时按 PageAsse 分发到各组件 handler。
     *
     * @param resListData         导航条/侧边栏按钮列表资源
     * @param rowResListData      通用行组件资源
     * @param bottomResListData   固底菜单资源
     * @param userInfoResListData 会员信息组件资源
     */
    public void initRes(String resListData, String rowResListData, String bottomResListData, String userInfoResListData) {
        this.sysResList = parseResList(resListData);
        this.rowResList = parseResList(rowResListData);
        this.bottomResList = parseResList(bottomResListData);
        this.userInfoResList = parseResList(userInfoResListData);
    }

    /**
     * 反序列化系统功能资源 JSON 列表，空串/异常返回空列表。
     */
    private List<SysfunctionRes> parseResList(String json) {
        if (json == null || json.isEmpty()) {
            return new ArrayList<>();
        }
        try {
            List<SysfunctionRes> list = JsonUtil.string2Obj(json,
                    new com.fasterxml.jackson.core.type.TypeReference<List<SysfunctionRes>>() {});
            return list != null ? list : new ArrayList<>();
        } catch (Exception e) {
            return new ArrayList<>();
        }
    }
}
