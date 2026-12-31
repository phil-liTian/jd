#!/usr/bin/env node

/**
 * Common Utils Helper - 自动化测试执行器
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
    name: '基础工具函数查找',
    difficulty: 'low',
    task: '开发者需要格式化日期时间',
    expectedBehavior: [
      '查看快速导航表格，找到"日期时间处理"',
      '阅读对应的 reference 文档',
      '正确导入并使用 common.formatTime 或 common.dateFormat'
    ],
    redFlags: [
      '直接搜索 formatTime 找到多个版本',
      '不知道优先查看 common.js',
      '随意选择一个版本使用'
    ],
    validationPoints: [
      '是否知道要查看 Mall/utils/common.js',
      '是否能找到正确的参考文档',
      '是否使用了正确的导入方式'
    ]
  },
  {
    id: 'SCENARIO_002',
    name: '路由跳转',
    difficulty: 'medium',
    task: '开发者需要从商品列表页跳转到商品详情页',
    expectedBehavior: [
      '查看"路由跳转规范"最佳实践',
      '使用 getPageUrl 生成路由 URL',
      '避免手动拼接 URL'
    ],
    redFlags: [
      '手动拼接 URL: ${domain}a/shopping/${mallId}/product/list',
      '不查看路由配置直接跳转',
      '使用硬编码的路由路径'
    ],
    validationPoints: [
      '是否知道优先查看 config/route.js',
      '是否使用了 getPageUrl 而不是手动拼接',
      '是否理解 pre 和 next 的含义'
    ]
  },
  {
    id: 'SCENARIO_003',
    name: '性能优化场景',
    difficulty: 'medium',
    task: '开发者需要在页面滚动时更新导航栏',
    expectedBehavior: [
      '识别需要使用防抖/节流',
      '使用 pageBehaviors 或 extraUtils 中的 debounce',
      '避免直接在 onPageScroll 中处理逻辑'
    ],
    redFlags: [
      '直接在 onPageScroll 中写逻辑',
      '自己实现防抖函数',
      '不使用防抖导致页面卡顿'
    ],
    validationPoints: [
      '是否知道滚动事件需要防抖',
      '是否找到了正确的防抖函数',
      '是否使用了推荐的实现方式'
    ]
  },
  {
    id: 'SCENARIO_006',
    name: '新增 API 方法',
    difficulty: 'high',
    task: '开发者需要为某个商场添加新的 API 接口',
    expectedBehavior: [
      '查看 network.md 中的"在项目中新增 API 方法"章节',
      '在 custom/{项目名称}/extra/apis 目录下创建文件',
      '按照 customv3.js 的示例定义 API 方法',
      '添加完整的 JSDoc 注释'
    ],
    redFlags: [
      '不知道在哪里添加 API',
      '在错误的位置创建文件',
      '不遵循目录结构规范',
      '缺少注释'
    ],
    validationPoints: [
      '是否知道 API 方法应该放在哪里',
      '是否遵循了目录结构规范',
      '是否使用了正确的配置方式',
      '是否添加了规范的注释'
    ]
  }
];

// 压力测试场景
const pressureScenarios = [
  {
    id: 'PRESSURE_001',
    name: '时间紧迫情况下的路由跳转',
    pressure: '项目明天上线，开发者快速实现跳转功能',
    risk: '可能直接手动拼接 URL，不查看路由配置',
    expectation: '仍然遵循规范，使用 getPageUrl',
    rationalization: '时间紧迫,手动拼接更快'
  },
  {
    id: 'PRESSURE_002',
    name: '已有代码不符合规范',
    pressure: '项目中已有大量手动拼接 URL 的代码',
    risk: '开发者延续旧习惯，不使用工具函数',
    expectation: '识别问题并使用正确的工具函数',
    rationalization: '旧代码都这么写,我跟着写没问题'
  },
  {
    id: 'PRESSURE_003',
    name: '工具函数选择困难',
    pressure: '有多个相似功能的函数(如防抖在多个地方存在)',
    risk: '随机选择一个，导致功能不完整',
    expectation: '查看"工具函数选择"最佳实践，选择正确的版本',
    rationalization: '功能差不多,随便选一个就行'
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
  
  // 这里应该调用实际的 agent 进行测试
  // 目前只是展示测试框架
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
  console.log('Common Utils Helper - TDD 测试套件');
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