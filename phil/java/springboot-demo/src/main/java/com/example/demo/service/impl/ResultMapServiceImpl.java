package com.example.demo.service.impl;

import com.example.demo.entity.EmployeeWithProjects;
import com.example.demo.entity.EmployeeWithResume;
import com.example.demo.mapper.ResultMapMapper;
import com.example.demo.service.ResultMapService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
public class ResultMapServiceImpl implements ResultMapService {

    @Autowired
    private ResultMapMapper resultMapMapper;

    @Override
    public List<EmployeeWithResume> findAllWithResume() {
        return resultMapMapper.findAllWithResume();
    }

    @Override
    public EmployeeWithResume findWithResumeById(Long id) {
        return resultMapMapper.findWithResumeById(id);
    }

    @Override
    public List<EmployeeWithProjects> findAllWithProjects() {
        return resultMapMapper.findAllWithProjects();
    }

    @Override
    public EmployeeWithProjects findWithProjectsById(Long id) {
        return resultMapMapper.findWithProjectsById(id);
    }
}
