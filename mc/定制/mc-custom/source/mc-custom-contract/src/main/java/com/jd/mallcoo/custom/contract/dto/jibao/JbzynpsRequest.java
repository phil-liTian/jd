package com.jd.mallcoo.custom.contract.dto.jibao;

public class JbzynpsRequest {
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 性别
     */
    private String sex;
    /**
     * 年龄
     */
    private Integer age;
    /**
     * 收入(可区间)
     */
    private String salary;
    /**
     * 职业
     */
    private String job;
    /**
     * 是否会员
     */
    private String member;
    /**
     * 会员等级
     */
    private String member_lever;
    /**
     * 倍市得商场对应层级code
     */
    private String code;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getSex() {
        return sex;
    }

    public void setSex(String sex) {
        this.sex = sex;
    }

    public Integer getAge() {
        return age;
    }

    public void setAge(Integer age) {
        this.age = age;
    }

    public String getSalary() {
        return salary;
    }

    public void setSalary(String salary) {
        this.salary = salary;
    }

    public String getJob() {
        return job;
    }

    public void setJob(String job) {
        this.job = job;
    }

    public String getMember() {
        return member;
    }

    public void setMember(String member) {
        this.member = member;
    }

    public String getMember_lever() {
        return member_lever;
    }

    public void setMember_lever(String member_lever) {
        this.member_lever = member_lever;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
