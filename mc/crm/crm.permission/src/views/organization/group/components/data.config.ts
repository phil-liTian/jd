/**
 * 项目组添加/编辑表单配置
 */

/**
 * 初始化表单字段配置
 * @param groupList 集团列表数据
 * @param projectList 项目列表数据
 * @param groupInfo 项目组信息（编辑时使用）
 * @returns 表单字段配置数组
 */
export const initFormItems = (projectList: any[] = []) => [
  {
    prop: 'name',
    label: '项目组名称',
    component: 'input',
    required: true,
    componentProps: {
      placeholder: '请输入项目组名称',
      maxlength: 50,
    },
  },
  {
    prop: 'code',
    label: '项目组编码',
    component: 'input',
    required: true,
    componentProps: {
      placeholder: '请输入项目组编码',
      maxlength: 50,
    },
  },
  // {
  //   prop: 'group',
  //   label: '归属集团',
  //   component: 'select',
  //   required: true,
  //   componentProps: {
  //     placeholder: '请选择归属集团',
  //     style: { width: '100%' },
  //   },
  //   options: groupList.map(item => ({
  //     label: item.label,
  //     value: item.value,
  //   })),
  // },
  // {
  //   prop: 'business',
  //   label: '关联业务',
  //   component: 'checkbox-group',
  //   componentProps: {
  //     style: { display: 'flex', gap: '20px' },
  //     options: [
  //       { label: '会员', value: 'member' },
  //       { label: '积分', value: 'point' },
  //     ],
  //   },
  // },
  
  {
    prop: 'projectIdList',
    label: '关联项目',
    component: 'select',
    componentProps: {
      placeholder: '请选择关联项目',
      style: { width: '100%' },
      multiple: true,
      options: projectList.map(item => ({
        label: item.label,
        value: item.value,
      })),
    },
    
  },
  {
    prop: 'description',
    label: '描述',
    component: 'input',
    componentProps: {
      placeholder: '请输入描述信息',
      rows: 4,
      maxlength: 500,
      type: 'textarea'
    },
  },
];