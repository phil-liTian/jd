/*
 * @Author: phil
 * @Date: 2025-10-16 10:16:09
 */
import type { ColProps, FormItemProps } from 'element-plus';

// formItem属性
export type FormSchema = FormItemProps & {
  component: string;
  componentProps?: Record<string, any>;
  // 处理每个表单项的列属性
  colProps?: Partial<ColProps>;

  changeEvent?: string;
};

// form表单属性
export type FormProps = {
  baseColProps?: Partial<ColProps>;

  // 是否自动设置placeholder
  autoSetPlaceHolder?: boolean;

  // label后面是否带冒号
  colon?: boolean;

  formSize?: string;

  [key: string]: any;
};
