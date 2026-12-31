package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;

/**
 * 系统功能资源接口
 * 对应C#: ISysfunctionRes
 */
public interface ISysfunctionRes {

    /**
     * 获取系统功能资源ID
     *
     * @return 系统功能资源ID
     */
    Long getSysfunctionResID();

    /**
     * 设置系统功能资源ID
     *
     * @param sysfunctionResID 系统功能资源ID
     */
    void setSysfunctionResID(Long sysfunctionResID);

    /**
     * 获取资源描述
     *
     * @return 资源描述
     */
    String getResDesc();

    void setResDesc(String resDesc);

    /**
     * 获取URL
     *
     * @return URL
     */
    String getUrl();

    void setUrl(String s);

    Integer getTarOption();

    void setTarOption(Integer o);
}
