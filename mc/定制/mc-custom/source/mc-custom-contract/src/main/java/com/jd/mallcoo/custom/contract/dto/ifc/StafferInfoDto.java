package com.jd.mallcoo.custom.contract.dto.ifc;

/**
 * @author liuxiaoqing45
 * @date 2025-05-22
 */
public class StafferInfoDto {

    /**
     * id
     */
    private int id;
    /**
     * 员工编号
     */
    private String ygbh;
    /**
     * 个人密码 注:为空时不启用用户密码 ,(门禁密码长度必须小于或等于6位 )
     */
    private String grmm;
    /**
     * 员工姓名
     */
    private String xm;
    /**
     * 所属部门机构
     */
    private String ssbmjg;
    /**
     * 性别（0：男，1：女）
     */
    private Integer xb;
    /**
     *职务
     */
    private String zw;
    /**
     *
     */
    private String zjhm;
    /**
     * 照片(Base64）
     */
    private String zp;
    /**
     * 出生日期（yyyy-MM-dd）
     */
    private String csrq;
    /**
     * 联系方式（不填置空）
     */
    private String lxfs;
    /**
     * 联系地址
     */
    private String lxdz;
    /**
     * 备注
     */
    private String bz;
    private boolean scbj;
    private boolean xtczybj;
    private String scsj;
    /**
     * 排序号(不填默认为1）
     */
    private int pxh;
    private String kxlh;
    private String deptName;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getYgbh() {
        return ygbh;
    }

    public void setYgbh(String ygbh) {
        this.ygbh = ygbh;
    }

    public String getGrmm() {
        return grmm;
    }

    public void setGrmm(String grmm) {
        this.grmm = grmm;
    }

    public String getXm() {
        return xm;
    }

    public void setXm(String xm) {
        this.xm = xm;
    }

    public String getSsbmjg() {
        return ssbmjg;
    }

    public void setSsbmjg(String ssbmjg) {
        this.ssbmjg = ssbmjg;
    }

    public Integer getXb() {
        return xb;
    }

    public void setXb(Integer xb) {
        this.xb = xb;
    }

    public String getZw() {
        return zw;
    }

    public void setZw(String zw) {
        this.zw = zw;
    }

    public String getZjhm() {
        return zjhm;
    }

    public void setZjhm(String zjhm) {
        this.zjhm = zjhm;
    }

    public String getZp() {
        return zp;
    }

    public void setZp(String zp) {
        this.zp = zp;
    }

    public String getCsrq() {
        return csrq;
    }

    public void setCsrq(String csrq) {
        this.csrq = csrq;
    }

    public String getLxfs() {
        return lxfs;
    }

    public void setLxfs(String lxfs) {
        this.lxfs = lxfs;
    }

    public String getLxdz() {
        return lxdz;
    }

    public void setLxdz(String lxdz) {
        this.lxdz = lxdz;
    }

    public String getBz() {
        return bz;
    }

    public void setBz(String bz) {
        this.bz = bz;
    }

    public boolean isScbj() {
        return scbj;
    }

    public void setScbj(boolean scbj) {
        this.scbj = scbj;
    }

    public boolean isXtczybj() {
        return xtczybj;
    }

    public void setXtczybj(boolean xtczybj) {
        this.xtczybj = xtczybj;
    }

    public String getScsj() {
        return scsj;
    }

    public void setScsj(String scsj) {
        this.scsj = scsj;
    }

    public int getPxh() {
        return pxh;
    }

    public void setPxh(int pxh) {
        this.pxh = pxh;
    }

    public String getKxlh() {
        return kxlh;
    }

    public void setKxlh(String kxlh) {
        this.kxlh = kxlh;
    }

    public String getDeptName() {
        return deptName;
    }

    public void setDeptName(String deptName) {
        this.deptName = deptName;
    }
}
