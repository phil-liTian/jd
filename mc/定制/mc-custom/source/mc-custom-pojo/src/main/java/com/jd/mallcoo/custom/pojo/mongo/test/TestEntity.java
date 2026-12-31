package com.jd.mallcoo.custom.pojo.mongo.test;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

@Document(value = "TestEntity")
@AutoRepository
public class TestEntity extends BusinessLongEntity {
    @Field("Type")
    private Integer type;
    @Field("Name")
    private String name;
    @Field("TestModel")
    private TestModel testModel;
    @Field("TestModels")
    private List<TestModel> testModels;

    public TestModel getTestModel() {
        return testModel;
    }

    public void setTestModel(TestModel testModel) {
        this.testModel = testModel;
    }

    public List<TestModel> getTestModels() {
        return testModels;
    }

    public void setTestModels(List<TestModel> testModels) {
        this.testModels = testModels;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
