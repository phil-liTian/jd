package com.example.demo.service;

import com.example.demo.entity.DemoResult;

public interface IsolationDemoService {
    DemoResult dirtyReadProblem();
    DemoResult dirtyReadSolution();
    DemoResult nonRepeatableReadProblem();
    DemoResult nonRepeatableReadSolution();
    DemoResult phantomReadProblem();
    DemoResult phantomReadSolution();
}
