// 权限文档 https://joyspace.jd.com/spreadsheet/myl5FH6HcxizgaqyybIH
const permission = {
  1: {
    label: '营销计划_查看',
    value: 'ims_menu_plan_get',
    desc: '对应左侧 【营销 】 菜单是否可见，且对应页面是否可以访问',
  },
  2: {
    label: '规则引擎_查看',
    value: 'ims_menu_plan_rule_get',
    desc: '对应左侧 【规则】菜单是否可见，且对应页面是否可以访问',
  },
  3: {
    label: '运营管家_查看',
    value: 'ims_menu_notice_get',
    desc: '对应左侧 【运营】菜单是否可见，且对应页面是否可以访问',
  },
  4: {
    label: '营销插件_查看',
    value: 'ims_menu_plan_third_get',
    desc: '对应左侧 【插件】菜单是否可见，且对应页面是否可以访问',
  },
  5: {
    label: '营销追溯_查看',
    value: 'ims_menu_plan_track_record_get',
    desc: '对应帮助中心【消费满赠追溯】、【电商营销追溯】菜单入口是否可见',
  },
  6: {
    label: '全局推送限制_查看',
    value: 'ims_menu_global_limit_get',
    desc: '对应【全局推送限制】菜单是否可见、且页面是否可以访问',
  },
  7: {
    label: '券库存预警方式_查看',
    value: 'ims_menu_coupon_warning_get',
    desc: '对应【券库存预警方式】菜单是否可见、且页面是否可以访问',
  },
  8: {
    label: '基础配置（入口）',
    value: 'ims_menu_basic_get',
    desc: '对应【基础配置】菜单入口是否可见',
  },
  9: {
    label: '营销计划_编辑',
    value: 'ims_plan_edit',
    desc: '对应页面【创建营销计划】、【创建副本】、【编辑】、【删除】按钮是否可见',
  },
  10: {
    label: '营销计划_批量操作',
    value: 'ims_batch_plan_edit',
    desc: '对应页面【批量操作】',
  },
  11: {
    label: '营销计划_保存为模板',
    value: 'ims_plan_template_save',
    desc: '对应列表操作栏【保存为模板】按钮是否可见',
  },
  12: {
    label: '营销计划_启用/禁用',
    value: 'ims_plan_enabled',
    desc: '对应列表操作栏【启用/禁用】按钮是否可见',
  },
  13: {
    label: '营销统计_报表导出',
    value: 'ims_plan_summary_export',
    desc: '对应页面报表 右上角【导出】icon 是否可见',
  },
  14: {
    label: '营销计划_分类管理',
    value: 'ims_plan_category_edit',
    desc: '对应【添加分类】入口是否可见、【编辑 】、【 删除 】菜单是否可见',
  },
  15: {
    label: '营销资源_补发',
    value: 'ims_inner_resource_send',
    desc: '对应 【 营销资源补发 】菜单是否可见，且页面是否可以访问',
  },
  16: {
    label: '营销追溯_导出',
    value: 'ims_plan_track_record_export',
    desc: '对应页面右上角【券码拆分导出】、【订单拆分导出】、【订单合并导出】三个导出按钮是否可见',
  },
  17: {
    label: '全局推送限制_编辑',
    value: 'ims_global_limit_edit',
    desc: '对应页面【保存】按钮是否可见',
  },
  18: {
    label: '券库存预警方式_编辑',
    value: 'ims_coupon_warning_edit',
    desc: '对应页面【保存】按钮是否可见',
  },
  19: {
    label: '营销事件_管理',
    value: 'ims_event_config_edit',
    desc: '对应【营销事件】菜单是否可见，以及对应页面是否可以访问',
  },
  20: {
    label: '功能配置_管理',
    value: 'ims_function_edit',
    desc: '对应【功能配置】菜单是否可见，以及对应页面是否可以访问',
  },
  21: {
    label: '事件订阅日志_查看',
    value: 'ims_event_log_get',
    desc: '对应 【事件订阅日志】入口是否可见',
  },
  22: {
    label: '个人信息_隐私数据查看保护',
    value: 'ims_personal_privacy_look',
    desc: '继承 IMS 2.0 权限点',
  },
  23: {
    label: '个人信息_隐私数据导出保护',
    value: 'ims_personal_privacy_export',
    desc: '继承 IMS 2.0 权限点',
  },
  24: {
    label: '后台_权限管理_用户管理',
    value: '后台_权限管理_用户管理',
    desc: '用户管理',
  },
  25: {
    label: '黑名单_查看',
    value: 'ims_blacklist_get',
    desc: '黑名单',
  },
  26: {
    label: '黑名单_编辑',
    value: 'ims_blacklist_edit',
    desc: '黑名单',
  },
  27: {
    label: '第三方权益配置_管理',
    value: 'ThirdPartyBenefit',
    desc: '第三方权益配置',
  },
}
export default permission
