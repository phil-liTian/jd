import { MockMethod } from 'vite-plugin-mock';

// 报名字段类型字典
const SignFieldTypeDict = {
  1: '文本',
  2: '数字',
  3: '日期',
  4: '单选',
  5: '多选',
  6: '下拉',
  7: '文本域',
  8: '图片',
  9: '文件'
};

export default [
  {
    url: '/a/hui/Promotion/GetSignFieldTypeDict',
    method: 'post',
    timeout: 1000,
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        data: Object.entries(SignFieldTypeDict).map(([key, value]) => ({
          key: parseInt(key),
          value: value
        }))
      };
    }
  }
] as MockMethod[];