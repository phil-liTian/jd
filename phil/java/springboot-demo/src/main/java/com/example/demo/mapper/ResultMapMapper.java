package com.example.demo.mapper;

import com.example.demo.entity.EmployeeWithProjects;
import com.example.demo.entity.EmployeeWithResume;
import org.apache.ibatis.annotations.Mapper;

import java.util.List;

@Mapper
public interface ResultMapMapper {

    /** 一对一：查询员工及其简历（LEFT JOIN，<association> 映射） */
    List<EmployeeWithResume> findAllWithResume();

    EmployeeWithResume findWithResumeById(Long id);

    /** 一对多：查询员工及其所有项目经历（LEFT JOIN，<collection> 映射） */
    List<EmployeeWithProjects> findAllWithProjects();

    EmployeeWithProjects findWithProjectsById(Long id);
}
