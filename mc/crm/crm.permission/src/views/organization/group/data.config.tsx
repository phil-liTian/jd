/**
 * 项目组管理表格配置
 */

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
  render?: () => any;
  formatter?: (row: any, handleViewUsage?: (row: any) => void) => any;
  list?: any;
}

/**
 * 表单配置接口定义
 */
interface FormConfig {
  type: 'form' | 'search';
  showResetButton: boolean;
  showSubmitButton: boolean;
  baseColProps: any;
  actionColOptions: any;
  schemas: Array<{
    key: string;
    label: string;
    type: string;
    placeholder?: string;
    options?: Array<{ label: string; value: string | number }>;
  }>;
}

/**
 * 项目组表格列配置
 * @param handleViewUsage 查看使用情况的处理函数
 */
export const getGroupTableColumns = (handleViewUsage: (row: any) => void): TableColumn[] => [
  {
    label: '项目组名称',
    prop: 'name',
    minWidth: 160,
    align: 'left',
  },
  {
    label: '项目组编码',
    prop: 'code',
    width: 120,
    align: 'left',
  },
  // {
  //   label: '归属集团',
  //   prop: 'orgName',
  //   minWidth: 160,
  //   align: 'left',
  // },
  // {
  //   label: '归属集团编码',
  //   prop: 'orgCode',
  //   width: 140,
  //   align: 'left',
  // },
  // {
  //   label: '关联业务',
  //   prop: 'business',
  //   width: 140,
  //   align: 'left',
  // },
  {
    label: '关联项目',
    prop: 'project',
    minWidth: 160,
    align: 'left',
    formatter: row => {
      return <div>{row.relatedProjectNameList.join(',')}</div>;
    },
  },
  {
    label: '使用情况',
    prop: 'usage',
    width: 100,
    align: 'center',
    formatter: row => {
      return (
        <div style={{ color: '#1890ff', cursor: 'pointer' }} onClick={() => handleViewUsage(row)}>
          查看
        </div>
      );
    },
  },
  {
    label: '操作',
    prop: 'action',
    width: 120,
    fixed: 'right',
    align: 'center',
    list: [{ label: '编辑', type: 'primary', key: 'edit' }],
  },
];

/**
 * 项目组搜索表单配置
 */
export const groupFormConfig: FormConfig = {
  type: 'search',
  showResetButton: false,
  showSubmitButton: false,
  baseColProps: {
    span: 8,
  },
  actionColOptions: {
    span: 24,
    style: {
      textAlign: 'left',
      paddingLeft: '100px',
    },
  },
  schemas: [
    {
      key: 'keyword',
      label: '关键字',
      type: 'input',
      placeholder: '请输入项目组ID、项目组名称搜索',
    },
    // {
    //   key: 'businessType',
    //   label: '业务类型',
    //   type: 'select',
    //   placeholder: '请选择',
    //   options: [],
    // },
    // {
    //   key: 'orgName',
    //   label: '所属集团',
    //   type: 'select',
    //   placeholder: '请选择',
    //   options: [],
    // },
    {
      key: 'includeProject',
      label: '包含项目',
      type: 'select',
      placeholder: '请选择',
      options: [],
    },
  ],
};
