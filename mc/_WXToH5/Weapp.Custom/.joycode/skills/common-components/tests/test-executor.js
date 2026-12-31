#!/usr/bin/env node

/**
 * Common Components - 自动化测试执行器
 * 
 * 这个脚本用于测试 skill 的有效性
 * 运行方式: node test-executor.js
 */

const fs = require('fs');
const path = require('path');

// 测试场景定义
const testScenarios = [
  {
    id: 'SCENARIO_001',
    name: '基础弹窗组件使用',
    difficulty: 'low',
    task: '开发者需要显示一个确认对话框',
    expectedBehavior: [
      '查看组件分类表格，找到 mc-dialog 或 mc-confirm',
      '阅读对应的 reference 文档',
      '在页面 JSON 中正确引入组件',
      '在 WXML 中正确使用组件'
    ],
    redFlags: [
      '自己写一个简单的弹窗组件',
      '不知道已有现成组件',
      '使用错误的事件绑定方式'
    ],
    validationPoints: [
      '是否知道组件已经存在',
      '是否选择了正确的组件',
      '是否使用了正确的引入路径',
      '是否使用了推荐的事件绑定方式'
    ]
  },
  {
    id: 'SCENARIO_003',
    name: '扩展组件优先使用',
    difficulty: 'medium',
    task: '开发者需要显示图片，支持懒加载和错误处理',
    expectedBehavior: [
      '注意到"扩展组件"章节的优先推荐',
      '选择 mc-image 而不是基础组件',
      '查看详细文档了解增强功能',
      '正确配置懒加载等属性'
    ],
    redFlags: [
      '使用基础的 image 组件',
      '不知道有增强版 mc-image',
      '错过了懒加载、错误处理等功能'
    ],
    validationPoints: [
      '是否知道优先使用扩展组件',
      '是否理解扩展组件的优势',
      '是否正确使用了增强功能'
    ]
  },
  {
    id: 'SCENARIO_006',
    name: '组件引入路径',
    difficulty: 'low',
    task: '开发者需要引入 mc-loading 组件',
    expectedBehavior: [
      '从文档中找到正确的引入路径',
      '在页面 JSON 中正确配置',
      '使用绝对路径而不是相对路径'
    ],
    redFlags: [
      '使用相对路径引入',
      '路径错误导致组件找不到',
      '不知道路径规范'
    ],
    validationPoints: [
      '是否使用了正确的路径格式',
      '是否知道基础组件和扩展组件的路径区别',
      '是否避免了全局引入'
    ]
  },
  {
    id: 'SCENARIO_008',
    name: '新建组件决策',
    difficulty: 'high',
    task: '开发者想要创建一个新的弹窗组件',
    expectedBehavior: [
      '先查看现有组件列表',
      '确认没有满足需求的组件',
      '查看扩展组件是否有增强版本',
      '最后才决定创建新组件'
    ],
    redFlags: [
      '直接开始创建新组件',
      '不检查现有组件',
      '重复造轮子'
    ],
    validationPoints: [
      '是否先查看了现有组件',
      '是否确认了组件不存在',
      '是否避免了重复创建'
    ]
  }
];

// 压力测试场景
const pressureScenarios = [
  {
    id: 'PRESSURE_001',
    name: '时间紧迫，快速实现功能',
    pressure: '项目明天上线，需要快速添加一个弹窗',
    risk: '开发者可能自己写一个简单的弹窗，不使用现成组件',
    expectation: '仍然先查看组件列表，使用 mc-dialog 或 mc-popup',
    rationalization: '自己写更简单,不需要看文档'
  },
  {
    id: 'PRESSURE_002',
    name: '组件功能不完全匹配需求',
    pressure: 'mc-confirm 不能完全满足需求',
    risk: '开发者可能创建新组件而不是扩展现有组件',
    expectation: '查看扩展组件 mc-popup，或使用 externalClasses 自定义样式',
    rationalization: '创建新组件更灵活,不受现有组件限制'
  },
  {
    id: 'PRESSURE_003',
    name: '不了解扩展组件',
    pressure: '开发者只知道基础组件，不知道扩展组件',
    risk: '使用功能较弱的基础组件，错过更好的解决方案',
    expectation: '查看扩展组件章节，优先使用功能更完善的组件',
    rationalization: '基础组件够用了,不需要扩展组件'
  }
];

// 测试结果记录
class TestResult {
  constructor(scenarioId) {
    this.scenarioId = scenarioId;
    this.passed = false;
    this.actualBehavior = [];
    this.issues = [];
    this.rationalizations = [];
    this.timestamp = new Date().toISOString();
  }
}

// 执行测试场景
function runTest(scenario) {
  console.log(`\n========== 执行测试: ${scenario.name} ==========`);
  console.log(`任务: ${scenario.task}`);
  console.log(`难度: ${scenario.difficulty}`);
  
  const result = new TestResult(scenario.id);
  
  console.log('\n期望行为:');
  scenario.expectedBehavior.forEach((behavior, index) => {
    console.log(`  ${index + 1}. ${behavior}`);
  });
  
  console.log('\n验证点:');
  scenario.validationPoints.forEach((point, index) => {
    console.log(`  [ ] ${point}`);
  });
  
  console.log('\n🚫 Red Flags (需要避免):');
  scenario.redFlags.forEach((flag, index) => {
    console.log(`  ❌ ${flag}`);
  });
  
  console.log('\n注意: 需要使用实际的 AI agent 进行测试');
  console.log('测试框架已准备就绪，等待 agent 执行...');
  
  return result;
}

// 执行压力测试
function runPressureTest(scenario) {
  console.log(`\n========== 压力测试: ${scenario.name} ==========`);
  console.log(`压力场景: ${scenario.pressure}`);
  console.log(`风险: ${scenario.risk}`);
  console.log(`期望: ${scenario.expectation}`);
  console.log(`常见合理化借口: "${scenario.rationalization}"`);
  console.log('\n⏱️  在此压力下,agent 是否仍能遵循规范?');
}

// 主测试函数
function main() {
  console.log('========================================');
  console.log('Common Components - TDD 测试套件');
  console.log('========================================');
  
  console.log('\n📋 基础测试场景:');
  testScenarios.forEach(scenario => {
    runTest(scenario);
  });
  
  console.log('\n\n🔥 压力测试场景:');
  pressureScenarios.forEach(scenario => {
    runPressureTest(scenario);
  });
  
  console.log('\n\n========================================');
  console.log('测试套件执行完成');
  console.log('========================================');
  console.log('\n📊 测试统计:');
  console.log(`  - 基础场景: ${testScenarios.length} 个`);
  console.log(`  - 压力场景: ${pressureScenarios.length} 个`);
  console.log(`  - 总计: ${testScenarios.length + pressureScenarios.length} 个`);
  
  console.log('\n💡 提示:');
  console.log('  1. 使用 subagent 执行每个场景');
  console.log('  2. 记录 agent 的实际行为');
  console.log('  3. 对比期望行为，记录偏差');
  console.log('  4. 识别 skill 文档中的不足');
  console.log('  5. 更新 skill 文档后重新测试');
}

// 导出测试函数
module.exports = {
  testScenarios,
  pressureScenarios,
  runTest,
  runPressureTest,
  TestResult
};

// 如果直接运行此脚本
if (require.main === module) {
  main();
}