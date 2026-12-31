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

// 状态字典
const StatusDict = {
  1: '正常',
  0: '冻结'
};

// 模拟数据
const mockPromotionSignFieldList = [
  {
    id: 1,
    desc: '姓名',
    type: 1,
    typeDesc: '文本',
    refID: 101,
    placeHolder: '请输入您的姓名',
    minLength: 2,
    maxLength: 20,
    rank: 100,
    isChecked: true,
    fieldSource: 1,
    status: 1,
    statusDesc: '正常',
    statusCss: 'label-success',
    updateTime: '2024-03-01 10:00:00',
    updator: '张三',
    creator: '系统'
  },
  {
    id: 2,
    desc: '手机号码',
    type: 1,
    typeDesc: '文本',
    refID: 102,
    placeHolder: '请输入11位手机号码',
    minLength: 11,
    maxLength: 11,
    rank: 99,
    isChecked: true,
    fieldSource: 1,
    status: 1,
    statusDesc: '正常',
    statusCss: 'label-success',
    updateTime: '2024-03-01 10:00:00',
    updator: '张三',
    creator: '系统'
  },
  {
    id: 3,
    desc: '性别',
    type: 4,
    typeDesc: '单选',
    refID: 103,
    placeHolder: '请选择性别',
    minLength: 0,
    maxLength: 0,
    rank: 98,
    isChecked: false,
    fieldSource: 2,
    status: 1,
    statusDesc: '正常',
    statusCss: 'label-success',
    updateTime: '2024-03-02 14:30:00',
    updator: '李四',
    creator: '李四'
  },
  {
    id: 4,
    desc: '出生日期',
    type: 3,
    typeDesc: '日期',
    refID: 104,
    placeHolder: '请选择出生日期',
    minLength: 0,
    maxLength: 0,
    rank: 97,
    isChecked: false,
    fieldSource: 2,
    status: 0,
    statusDesc: '冻结',
    statusCss: 'label-default',
    updateTime: '2024-03-03 09:15:00',
    updator: '王五',
    creator: '王五'
  },
  {
    id: 5,
    desc: '兴趣爱好',
    type: 5,
    typeDesc: '多选',
    refID: 105,
    placeHolder: '请选择您的兴趣爱好',
    minLength: 0,
    maxLength: 0,
    rank: 96,
    isChecked: false,
    fieldSource: 2,
    status: 1,
    statusDesc: '正常',
    statusCss: 'label-success',
    updateTime: '2024-03-04 16:20:00',
    updator: '赵六',
    creator: '赵六'
  },
  {
    id: 6,
    desc: '所在城市',
    type: 6,
    typeDesc: '下拉',
    refID: 106,
    placeHolder: '请选择所在城市',
    minLength: 0,
    maxLength: 0,
    rank: 95,
    isChecked: false,
    fieldSource: 2,
    status: 1,
    statusDesc: '正常',
    statusCss: 'label-success',
    updateTime: '2024-03-05 11:45:00',
    updator: '钱七',
    creator: '钱七'
  },
  {
    id: 7,
    desc: '个人简介',
    type: 7,
    typeDesc: '文本域',
    refID: 107,
    placeHolder: '请简单介绍一下自己',
    minLength: 10,
    maxLength: 500,
    rank: 94,
    isChecked: false,
    fieldSource: 2,
    status: 1,
    statusDesc: '正常',
    statusCss: 'label-success',
    updateTime: '2024-03-06 13:30:00',
    updator: '孙八',
    creator: '孙八'
  },
  {
    id: 8,
    desc: '上传头像',
    type: 8,
    typeDesc: '图片',
    refID: 108,
    placeHolder: '请上传个人头像',
    minLength: 0,
    maxLength: 0,
    rank: 93,
    isChecked: false,
    fieldSource: 2,
    status: 1,
    statusDesc: '正常',
    statusCss: 'label-success',
    updateTime: '2024-03-07 15:10:00',
    updator: '周九',
    creator: '周九'
  }
];

// 选项数据
const mockBasicDict = {
  101: [{ name: '男' }, { name: '女' }],
  102: [],
  103: [{ name: '男' }, { name: '女' }],
  104: [],
  105: [{ name: '运动' }, { name: '音乐' }, { name: '阅读' }, { name: '旅行' }, { name: '摄影' }, { name: '美食' }],
  106: [{ name: '北京' }, { name: '上海' }, { name: '广州' }, { name: '深圳' }, { name: '杭州' }],
  107: [],
  108: []
};

export default [
  {
    url: '/a/hui/Promotion/PromotionSignFieldListView',
    method: 'post',
    timeout: 1000,
    response: (request: any) => {
      const { pageIndex = 1, pageSize = 10, sDesc = '', sStatus = '' } = request.body || {};
      
      // 筛选数据
      let filteredList = [...mockPromotionSignFieldList];
      
      if (sDesc) {
        filteredList = filteredList.filter(item => 
          item.desc.toLowerCase().includes(sDesc.toLowerCase())
        );
      }
      
      if (sStatus !== '') {
        const status = parseInt(sStatus);
        filteredList = filteredList.filter(item => item.status === status);
      }
      
      // 分页
      const totalCount = filteredList.length;
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredList.slice(startIndex, endIndex);
      
      // 构建返回数据
      const result = {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData.map(item => ({
            id: item.id,
            desc: item.desc,
            type: item.type,
            typeDesc: item.typeDesc,
            refID: item.refID,
            placeHolder: item.placeHolder,
            minLength: item.minLength,
            maxLength: item.maxLength,
            rank: item.rank,
            isChecked: item.isChecked,
            fieldSource: item.fieldSource,
            status: item.status,
            statusDesc: item.statusDesc,
            statusCss: item.statusCss,
            updateTime: item.updateTime,
            updator: item.updator,
            creator: item.creator
          })),
          totalCount: totalCount,
          page: Number(pageIndex),
          pageSize: Number(pageSize)
        }
      };
      
      return result;
    }
  }
] as MockMethod[];