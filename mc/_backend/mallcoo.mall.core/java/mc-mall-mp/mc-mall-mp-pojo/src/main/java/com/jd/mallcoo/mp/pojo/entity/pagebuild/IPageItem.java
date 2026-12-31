package com.jd.mallcoo.mp.pojo.entity.pagebuild;


/**
 * 页面元素接口
 */
public interface IPageItem  {

    /**
     * 首页组件，目前有：首页导航、滚动屏、首页菜单、通用行组件等
     *
     * @return 页面组件类型
     */
    Integer getPageAsse();

    /**
     * 设置页面组件类型
     *
     * @param pageAsse 页面组件类型
     */
    void setPageAsse(Integer pageAsse);

    /**
     * 组件ID（根据类型确定在滚屏表、首页菜单表、行组组件表）
     *
     * @return 组件ID
     */
    Long getPageAsseID();

    /**
     * 设置组件ID
     *
     * @param pageAsseID 组件ID
     */
    void setPageAsseID(Long pageAsseID);
}
