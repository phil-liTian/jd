package com.jd.mallcoo.custom.core.service;

import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.MallInfoModel;
import com.jd.mallcoo.custom.core.client.mall.dto.ResponseModel;
import com.jd.mallcoo.custom.pojo.mongo.test.TestEntity;
import com.jd.mallcoo.custom.pojo.mongo.test.TestModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.ArrayList;

@Service
public class TestService extends ServiceBase {
    @Autowired
    private BaseRepository<TestEntity> TestEntityRepository;

    @Autowired
    private MallClient mallClient;

    public Boolean print(IdRequest request) {
        System.out.println(TestEntityRepository);

        var entity = TestEntity.CreateEntity(TestEntity.class);
        entity.setName("测试数据1");
        entity.setType(1);
        entity.setTestModel(new TestModel(){{
            setTestModelName("测试内部结构1");
            setTestModelType(1);
        }});
        entity.setTestModels(new ArrayList<>(){{
            add(new TestModel(){{
                setTestModelName("测试内部数组结构1");
                setTestModelType(1);
            }});
        }});
        entity.setMallid(request.getMallID());
        TestEntityRepository.saveEntity(entity);

       var list= TestEntityRepository.query();
        for (TestEntity testEntity : list) {
            System.out.println(testEntity.getId());
        }

        return false;
    }

    /**
     * 获取商场信息
     * @param mallId 商场ID
     * @return 商场信息
     */
    public MallInfoModel getMallInfo(Long mallId) {
        GetMallInfoRequest request = new GetMallInfoRequest(mallId);
        ResponseModel<MallInfoModel> response = mallClient.GetMallInfo(request);
        if (response.getCode() != 1) {
            throw new RuntimeException("获取商场信息失败: " + response.getMessage());
        }
        return response.getData();
    }
}
