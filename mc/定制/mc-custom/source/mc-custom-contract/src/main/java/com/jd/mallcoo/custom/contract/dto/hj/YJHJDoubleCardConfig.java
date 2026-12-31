package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonAlias;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 荟聚联名双卡（支付宝碰一碰开卡升级联名会员）研发配置。
 *
 * <p>对应商场扩展配置 Key：{@code YJHJDoubleCard}，配置值形如：
 * <pre>
 * {"CardFild":"Remark20","HTY":"Remark18","YTH":"Remark19","bind":"5492","Unbind":"998"}
 * </pre>
 *
 * <p>配置项由运营在后台手工录入，键名大小写可能存在差异，故对读取字段补充 {@link JsonAlias}。
 */
public class YJHJDoubleCardConfig {

    /**
     * 联名卡标识存放的会员扩展字段名（如 Remark20）
     */
    @JsonProperty("CardFild")
    @JsonAlias({"cardFild", "CardField", "cardField"})
    private String cardFild;

    /**
     * 航天游会员号存放的会员扩展字段名（如 Remark18）
     */
    @JsonProperty("HTY")
    @JsonAlias({"hty"})
    private String hty;

    /**
     * 银通汇会员号存放的会员扩展字段名（如 Remark19）
     */
    @JsonProperty("YTH")
    @JsonAlias({"yth"})
    private String yth;

    /**
     * 绑定（开通联名会员）时的目标会员卡等级配置 ID，
     * 即调用会员卡升级接口 {@code clientUser.updateMallCard} 时的入参 {@code MemberCardConfigID}
     */
    @JsonProperty("bind")
    @JsonAlias({"Bind"})
    private String bind;

    /**
     * 解绑（取消联名会员）时的目标会员卡等级配置 ID
     */
    @JsonProperty("Unbind")
    @JsonAlias({"unbind", "UnBind"})
    private String unbind;

    public String getCardFild() {
        return cardFild;
    }

    public void setCardFild(String cardFild) {
        this.cardFild = cardFild;
    }

    public String getHty() {
        return hty;
    }

    public void setHty(String hty) {
        this.hty = hty;
    }

    public String getYth() {
        return yth;
    }

    public void setYth(String yth) {
        this.yth = yth;
    }

    public String getBind() {
        return bind;
    }

    public void setBind(String bind) {
        this.bind = bind;
    }

    public String getUnbind() {
        return unbind;
    }

    public void setUnbind(String unbind) {
        this.unbind = unbind;
    }
}
