// 后台权限
const qyPermisstion = {
  /**
   * 互通账号配置列表权限
   */
  AccountConfigList: 'AccountConfigList',
  /**
   * 互通账号配置新增/编辑权限
   */
  AccountConfigSave: 'AccountConfigSave',
  /**
   * 账号充值/退还权限
   */
  AccountConfigChange: 'AccountConfigChange',
  /**
   * 充值记录列表查询权限
   */
  AccountConfigOperateList: 'AccountConfigOperateList',
  /**
   * 充值记录导出权限
   */
  AccountConfigOperateExport: 'AccountConfigOperateExport',
  /**
   * 解绑授权权限
   */
  CancelAuth: 'CancelAuth',
  /**
   * 入口配置管理权限
   */
  EnterManage: 'EnterManage',
  /**
   * 账号管理权限
   */
  UserList: 'UserList',
  /**
   * 账号启用停用权限
   */
  UpdateUserStatus: 'UpdateUserStatus',
  /**
   * 账号角色配置权限
   */
  UpdateUserRole: 'UpdateUserRole',
  /**
   * 标签列表权限
   */
  TagList: 'TagList',
  /**
   * 标签操作权限
   */
  UpdateTag: 'UpdateTag',
  /**
   * 上下游管理权限
   */
  CorpChainList: 'CorpChainList',

  /**
   * 上下游绑定/解绑权限
   */
  CorpChainBind: 'CorpChainBind',
  /**
   * 客户联系人列表权限
   */
  ContactList: 'ContactList',
  /**
   * 客户联系人二维码列表权限
   */
  ContactQrCodeList: 'ContactQrCodeList',
  /**
   * 客户联系人二维码下载
   */
  ContactQrCodeDownload: 'ContactQrCodeDownload',
  /**
   * 客户联系人名片下载
   */
  ContactCardDownload: 'ContactCardDownload',
  /**
   * 新增联系人二维码
   */
  AddQrCodeConfig: 'AddQrCodeConfig',
  /**
   * 编辑联系人二维码规则
   */
  UpdateQrCodeConfig: 'UpdateQrCodeConfig',
  /**
   * 欢迎语配置管理
   */
  WelcomeConfig: 'WelcomeConfig',
  /**
   * 客户群列表权限
   */
  CorpGroupList: 'CorpGroupList',
  /**
   * 客户群管理权限（客户群新增编辑）
   */
  CorpGroupManage: 'CorpGroupManage',
  /**
   * 客户群二维码列表权限
   */
  CorpGroupQrCodeList: 'CorpGroupQrCodeList',
  /**
   * 客户群二维码下载权限
   */
  CorpGroupQrCodeDownLoad: 'CorpGroupQrCodeDownLoad',
  /**
   * 新增客户群二维码
   */
  AddGroupQrCodeConfig: 'AddGroupQrCodeConfig',
  /**
   * 编辑客户群二维码规则
   */
  UpdateGroupQrCodeConfig: 'UpdateGroupQrCodeConfig',
  /**
   * 客户管理列表
   */
  CorpCustomerList: 'CorpCustomerList',
  /**
   * 客户标签管理
   */
  CorpCustomerTagManage: 'CorpCustomerTagManage',
  /**
   * 客户备注管理
   */
  CorpCustomerRemarkManage: 'CorpCustomerRemarkManage',
  /**
   * 项目客服列表
   */
  CorpKfList: 'CorpKfList',
  /**
   * 客户备注管理
   */
  CorpKfEdit: 'CorpKfEdit',
  /**
   * 素材列表
   */
  MaterialList: 'MaterialList',
  /**
   * 素材编辑
   */
  MaterialEdit: 'MaterialEdit',
  /**
   * 部门列表
   */
  DepartmentList: 'DepartmentList',
  /**
   * 部门关系列表
   */
  MallDepartmentList: 'MallDepartmentList',
  /**
   * 部门项目关系编辑
   */
  MallDepartmentEdit: 'MallDepartmentEdit',
  /**
   * 活动列表
   */
  ActivityList: 'ActivityList',
  /**
   * 新增/编辑活动
   */
  ActivityEdit: 'ActivityEdit',
  /**
   * 任务列表
   */
  JobList: 'JobList',
  /**
   * 新增/编辑任务
   */
  JobEdit: 'JobEdit',
  /**
   * 营销道具列表
   */
  MarketingList: 'MarketingList',
  /**
   * 获客助手列表
   */
  CustomerAcquisitionList: 'CustomerAcquisitionList',
  /**
   * 获客助手编辑、新增
   */
  CustomerAcquisitionEdit: 'CustomerAcquisitionEdit',
  /**
   * 权益投放列表
   */
  EquityInvestmentJobList: 'EquityInvestmentJobList',
  /**
   * 权益投放编辑、新增
   */
  EquityInvestmentJobEdit: 'EquityInvestmentJobEdit',
  /**
   * 知识库列表
   */
  KnowledgeBaseList: 'KnowledgeBaseList',
  /**
   * 知识库导入
   */
  KnowledgeBaseUpload: 'KnowledgeBaseUpload',
  /**
   * 知识库导出
   */
  KnowledgeBaseExport: 'KnowledgeBaseExport',
  /**
   * 知识库编辑、新增
   */
  KnowledgeBaseEdit: 'KnowledgeBaseEdit',
  /**
   * 话术库列表
   */
  ScriptLibraryList: 'ScriptLibraryList',
  /**
   * 话术库导入
   */
  ScriptLibraryUpload: 'ScriptLibraryUpload',
  /**
   * 话术库导出
   */
  ScriptLibraryExport: 'ScriptLibraryExport',
  /**
   * 话术库编辑、新增
   */
  ScriptLibraryEdit: 'ScriptLibraryEdit',
  /**
   * 会话存档配置
   */
  MsgAuditEditConfig: 'MsgAuditEditConfig',
  /**
   * 会话存档
   */
  MsgAuditList: 'MsgAuditList',
}

export default qyPermisstion
