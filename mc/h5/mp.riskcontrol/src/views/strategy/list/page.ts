export default {
  title: '策略编排',
  activeMenu: 'strategy-list',
  appId: '5',
  op_appId: '4',
  // g_appId: '15',
  permission: [
    {
      appId: '4',
      permissions: null,
      validate: true,
    },
    {
      appId: '5',
      permissions: ['PrjStrategyManageView'],
    },
  ],
};
