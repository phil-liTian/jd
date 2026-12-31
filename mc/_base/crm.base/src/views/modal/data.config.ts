/*
 * @Author: phil
 * @Date: 2025-12-01 15:46:34
 */

/**
 * 模态框示例配置
 */
export const modalExamples = [
  {
    id: 'simple',
    title: '基础模态框',
    description: '展示JDModal组件的基本用法，包括标题、宽度设置和基本事件处理',
    component: 'simple-demo.vue',
    route: '/modal/simple',
    features: ['基础用法', '事件处理', '简单表单']
  },
  {
    id: 'advanced',
    title: '高级模态框',
    description: '展示JDModal组件的高级功能，包括自定义按钮、样式配置和复杂内容',
    component: 'advanced-demo.vue',
    route: '/modal/advanced',
    features: [
      '自定义按钮文本',
      '隐藏底部按钮',
      '自定义按钮样式',
      '表单集成',
      '事件日志',
      '多种内容类型'
    ]
  }
];

/**
 * 获取模态框示例列表
 */
export const getModalExamples = () => {
  return modalExamples;
};

/**
 * 根据ID获取特定示例
 */
export const getModalExampleById = (id: string) => {
  return modalExamples.find(example => example.id === id);
};
