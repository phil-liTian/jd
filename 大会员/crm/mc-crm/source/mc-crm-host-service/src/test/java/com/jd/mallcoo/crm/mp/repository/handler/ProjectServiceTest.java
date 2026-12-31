package com.jd.mallcoo.crm.mp.repository.handler;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import com.jd.mallcoo.crm.repository.dao.ProjectMapper;
import com.jd.mallcoo.crm.rest.ServiceInitializer;
import org.junit.Assert;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class ProjectServiceTest {
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private ProjectMapper projectMapper;

    @Test
    public void test1() {
        Project project = projectRepository.selectById(1l);
        projectRepository.update(project);
    }

    @Test
    public void test2(){
        Project project = new Project();
        project.setGroupId(1L);
        project.setMemberPoolId(1L);
        project.setBonusPoolId(1L);
        project.setIsTest(0);
        project.setProjectType(0);
        project.setOutId("");
        project.setPjName("");
        project.setPjNameEn("");
        project.setAddress("");
        project.setProvinceId(0L);
        project.setProvince("");
        project.setCityId(0L);
        project.setCity("");
        project.setDistrictsId(0L);
        project.setDistricts("");
        project.setTelphone("");
        project.setLogo("");
        project.setPjDesc("");

        projectMapper.insert(project);
        Assert.assertTrue(project.getId() > 0);
    }
}
