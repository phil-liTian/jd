package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.ArrayList;
import java.util.List;

/**
 * 资格限制
 */
@Data
public class Qualification {

    @Field("HasQualification")
    private Boolean hasQualification;

    @Field("HasMobile")
    private Boolean hasMobile;

    @Field("IsAllCardGrade")
    private Boolean isAllCardGrade;

    @Field("CardQualification")
    private List<Card> cardQualification = new ArrayList<>();

    public Qualification() {
        this.cardQualification = new ArrayList<>();
    }
}
