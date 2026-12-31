package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;

import java.util.ArrayList;
import java.util.List;

/**
 * 页面组件操作抽象基类 - 对应 .NET VPageItem
 *
 * <p>纯逻辑载体，不持有任何 Spring Bean / DB 依赖。
 * 三个钩子方法由子类按组件类型实现：
 * <ul>
 *   <li>{@link #setData(IPageItem)}      — 将新值 merge 到从 DB 读取的原始记录</li>
 *   <li>{@link #getResList()}            — 返回组件持有的所有可跳转资源列表</li>
 *   <li>{@link #getOrgResIDList(IPageItem)} — 返回原始记录中各资源的旧 ID 列表</li>
 *   <li>{@link #convertPubModel()}       — 发布时清除草稿专用字段（_t 等）</li>
 * </ul>
 *
 * <p>update 流程编排由 {@link VPageItemService} 负责，不在本类中。
 */
public abstract class VPageItem {

    /** 当前组件数据（前端提交或从草稿复制来的） */
    public IPageItem pageItem;

    /** 组件持有的系统功能资源列表（由 updateItems 按 PageAsse 分发灌入），对齐 C# VPageItem.SysResList */
    public List<SysfunctionRes> sysResList = new ArrayList<>();

    public VPageItem(IPageItem pageItem) {
        this.pageItem = pageItem;
    }

    /**
     * 设置组件系统功能资源列表，对齐 C# VPageItem 构造里 InitSysResList。
     */
    public void setSysResList(List<SysfunctionRes> sysResList) {
        this.sysResList = sysResList != null ? sysResList : new ArrayList<>();
    }

    /**
     * 将新值 merge 到从 DB 读取的原始记录，返回合并后的对象
     * 对应 .NET: VPageItem.SetData(orgPageItem)
     */
    public IPageItem setData(IPageItem orgPageItem) {
        return orgPageItem;
    }

    /**
     * 返回组件当前持有的所有资源（用于 updateSysRes / copyNewRes）
     * 对应 .NET: VPageItem.GetResList()
     */
    public List<ISysfunctionRes> getResList() {
        return null;
    }

    /**
     * 返回原始记录中各资源的旧 ID 列表（用于 copySysRes / copyNewRes）
     * 对应 .NET: VPageItem.GetOrgResIDList(orgPageItem)
     */
    public List<Long> getOrgResIDList(IPageItem orgPageItem) {
        return null;
    }

    /**
     * 发布时清除草稿专用字段，防止 _t 写入发布表
     * 对应 .NET: VPageItem.ConvertPubModel()
     */
    public void convertPubModel() {
    }

    /**
     * 是否需要写独立子表。
     * <p>对应 C# VPageItem.Update() 的空实现语义：容器型组件（电商/秒杀/浮标/商户等）
     * 不写独立子表，只通过 SaveContainer 存到 IndexPage 容器字段。
     * 这些组件的 handler 应重写返回 false，使 updateItems 跳过 repo 写入（repo 为 null）。
     * 默认 true（普通组件需写子表）。
     */
    public boolean needPersist() {
        return true;
    }
}
