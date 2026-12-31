import { FormInstance, FormItemProp, ElMessage } from "element-plus";

export const validForm = async (formEl: FormInstance | undefined) => {
  return await formEl?.validate();
};

export const resetForm = (formEl: FormInstance | undefined) => {
  formEl?.resetFields();
};

export const clearValidate = (formEl: FormInstance | undefined, clearItems: Array<FormItemProp>) => {
  formEl?.clearValidate(clearItems);
};


/**
 * 判空
 * @param val
 * @returns
 */
export const isNull = (val: string | null | undefined) => val === '' || val === null || val === undefined;


export const getParams = (key: string) => {
  const result = new URLSearchParams(window.location.search);
  return result.get(key);
};

/**
 * 导出
 * @param data
 * @param fileName
 */
export const exportExcel = (data: any, fileName: string) => {
  const blob = new Blob([data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
  console.log(blob);

  const url = window.URL.createObjectURL(blob); // 创建一个临时的url指向blob对象
  const node = document.createElement('a');
  node.href = url;
  node.download = fileName
  node.click();
  window.URL.revokeObjectURL(url);

}

/**
 ** 减法函数，用来得到精确的减法结果
 ** 调用：accSub(arg1,arg2)
 ** 返回值：arg1减去arg2的精确结果
 **/
export const accSub = (arg1: any, arg2:any) => {
  let r1, r2, m, n;

  try {
    r1 = arg1.toString().split(".")[1].length;
  } catch (e) {
    r1 = 0;
  }
  try {
    r2 = arg2.toString().split(".")[1].length;
  } catch (e) {
    r2 = 0;
  }
  m = Math.pow(10, Math.max(r1, r2)); //last modify by deeka //动态控制精度长度
  n = (r1 >= r2) ? r1 : r2;
  return ((arg1 * m - arg2 * m) / m).toFixed(n);
}

/**
 * @description 生成唯一 uuid
 * @returns {String}
 */
export function generateUUID() {
  let uuid = ''
  for (let i = 0; i < 32; i++) {
    const random = (Math.random() * 16) | 0
    if (i === 8 || i === 12 || i === 16 || i === 20) uuid += '-'
    uuid += (i === 12 ? 4 : i === 16 ? (random & 3) | 8 : random).toString(16)
  }
  return uuid
}
