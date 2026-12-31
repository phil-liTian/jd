package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class GiftInfoListRequest {
    @JsonProperty("mid")
    public Long MallID;
    @JsonProperty("m")
    public Long UID;
    @JsonProperty("cid")
    public Long CategoryID;
    @JsonProperty("bs")
    public Integer BonusSort;// 积分排序 0:asc,1:desc
    @JsonProperty("pi")
    public Integer PageIndex;
    @JsonProperty("ps")
    public Integer PageSize;
    /// <summary>
    /// 是否客服台礼品
    /// </summary>
    public Boolean IsMPGift;

    /// <summary>
    /// 关键字
    /// </summary>
    public String KeyWord;

    /**
     * 库存来源
     * 1:非CRM礼品
     * 2:CRM礼品
     * 3:同步礼品
     */
    public Integer GiftType;
    /// <summary>
    /// 我可兑换
    /// </summary>
    @JsonProperty("ce")
    public Integer CanExchange;

    /// <summary>
    /// 礼品分类(多个分类)
    /// </summary>
    @JsonProperty("cids")
    public List<Long> CategoryIDs;

    /// <summary>
    /// 搜索字段 1：最新(日期倒序) 2：最热（权重倒叙）
    /// </summary>
    @JsonProperty("st")
    public Integer SearchType;

    /// <summary>
    /// 不看售罄
    /// </summary>
    public Integer NotSellOut;
    /// <summary>
    /// 根据ids选择商品
    /// </summary>
    public List<Long> Ids;
}
