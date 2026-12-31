/**
 * 表格列配置接口定义
 */
interface TableColumn {
  label: string;
  prop: string;
  width?: number | string;
  minWidth?: number | string;
  align?: 'left' | 'center' | 'right';
  fixed?: 'left' | 'right';
  list?: any[];
  render?: () => any;
  formatter?: (row: any) => any;
}

/**
 * 表单配置接口定义
 */
interface FormConfig {
  inline: boolean;
  labelWidth: number | string;
  size: 'small' | 'medium' | 'large';
  items: Array<{
    key: string;
    label: string;
    type: string;
    placeholder?: string;
    options?: Array<{ label: string; value: string | number }>;
  }>;
}

/**
 * 成员表格列配置
 */
export const memberTableColumns: TableColumn[] = [
  {
    label: '昵称',
    prop: 'nickName',
    width: 120,
    align: 'left',
  },
  {
    label: '账号',
    prop: 'accountNo',
    width: 140,
    align: 'left',
  },
  {
    label: '管理组织',
    prop: 'orgName',
    minWidth: 160,
    align: 'left',
    formatter: (row: any) => {
      return row.manageableOrganizationList.join(',') || '-';
    },
  },
  {
    label: '角色',
    prop: 'roleName',
    width: 160,
    align: 'left',
    formatter: (row: any) => {
      return row.roleNameList.join(',') || '-';
    },
  },
  {
    label: '操作',
    prop: 'action',
    width: 220,
    fixed: 'right',
    align: 'center',
    list: [
      { label: '查看', type: 'primary', key: 'edit' },
      { label: '移除成员', type: 'danger', key: 'delete' },
    ],

    // render: () => {
    //   return [
    //     {
    //       label: '查看',
    //       key: 'view',
    //       type: 'text',
    //       style: {
    //         color: '#1890ff',
    //       },
    //     },
    //     {
    //       label: '移除成员',
    //       key: 'remove',
    //       type: 'text',
    //       style: {
    //         color: '#ff4d4f',
    //       },
    //     },
    //   ];
    // },
  },
];

/**
 * 成员表格搜索表单配置
 */
export const memberFormConfig: FormConfig = {
  inline: true,
  labelWidth: 80,
  size: 'small',
  items: [
    {
      key: 'nickname',
      label: '昵称',
      type: 'input',
      placeholder: '请输入昵称',
    },
    {
      key: 'account',
      label: '账号',
      type: 'input',
      placeholder: '请输入账号',
    },
    {
      key: 'role',
      label: '角色',
      type: 'select',
      placeholder: '请选择角色',
      options: [],
    },
  ],
};

/**
 * 成员表格列配置（简化版）
 */
export const memberTableColumnsSimple = [
  {
    title: '昵称',
    key: 'nickname',
    width: 120,
  },
  {
    title: '账号',
    key: 'account',
    width: 150,
  },
  {
    title: '管理组织',
    key: 'organization',
    width: 180,
    formatter: (row: any) => {
      return row.manageableOrganizationList.join(',');
    },
  },
  {
    title: '角色',
    key: 'role',
    width: 120,
    formatter: (row: any) => {
      return row.roleNameList.join(',');
    },
  },
  {
    title: '操作',
    key: 'operation',
    width: 180,
    slot: 'operation',
  },
];

/**
 * 组织树数据（示例数据）
 */
export const organizationDataExample = [
  {
    id: 1,
    label: '猫酷集团商场',
    iconClass: 'el-icon-building',
    level: 1,
    children: [
      {
        id: 2,
        label: '猫酷业态层',
        iconClass: 'el-icon-menu',
        level: 2,
        children: [
          {
            level: 3,
            id: 3,
            label: '猫酷分子公司层',
            iconClass: 'el-icon-sitemap',
          },
        ],
      },
      {
        id: 4,
        label: '猫酷业态层',
        iconClass: 'el-icon-menu',
        level: 2,
        children: [
          {
            id: 5,
            label: '猫酷分子公司层',
            iconClass: 'el-icon-sitemap',
          },
          {
            id: 6,
            label: '猫酷分子公司层',
            iconClass: 'el-icon-sitemap',
          },
          {
            id: 7,
            label: '猫酷分子公司层',
            iconClass: 'el-icon-sitemap',
          },
          {
            id: 8,
            label: '猫酷分子公司层',
            iconClass: 'el-icon-sitemap',
          },
        ],
      },
    ],
  },
];
