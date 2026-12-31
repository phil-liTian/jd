package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/")
public class HomeController {

    @Autowired
    private ProjectRepository projectRepository;

    //fix:存在风险，DDOS攻击会打爆数据库磁盘IO
    /*@RequestMapping("/")
    public String index() {
        Project project = projectRepository.selectById(1l);
        projectRepository.update(project);
        return "hello";
    }*/



}
