const getMemberCardConfigs = {
  m: 1,
  e: 'success',
  d: {
    bizCode: 1,
    msg: 'success',
    data: [
      {
        id: 1,
        groupId: 1,
        memberPoolId: 1,
        title: '青铜卡22',
        code: 'aaa',
        cardLevel: 1,
        isDefault: true,
      },
      {
        id: 2,
        groupId: 1,
        memberPoolId: 1,
        title: '白银卡',
        code: 'bbb',
        cardLevel: 2,
        isDefault: false,
      },
    ],
  },
}

const getFields = {
  m: 1,
  e: 'success',
  d: {
    bizCode: 1,
    msg: 'success',
    data: [
      {
        id: 1,
        name: '用户信息',
        fieldname: 'user',
        required: false,
        checked: false,
        placeholder: '请输入用户信息',
        value: '',
        tip: '用户姓名昵称等，包含微信昵称、头像',
        default: '让您能便捷完善注册账号的头像与昵称',
        memberPoolId: 1,
        title: '青铜卡22',
        code: 'aaa',
        cardLevel: 1,
        isDefault: true,
      },
      {
        id: 2,
        name: '位置信息',
        fieldname: 'location',
        required: true,
        checked: false,
        placeholder: '请输入位置信息',
        default: '提供场内地图、提示、建议、信息收集或是判断券等业务的使用条件',
        value: '',
        memberPoolId: 1,
        title: '白银卡',
        code: 'bbb',
        cardLevel: 2,
        isDefault: false,
      },
      {
        id: 3,
        name: '地址',
        required: false,
        checked: false,
        fieldname: 'address',
        placeholder: '请输入地址信息',
        default: '线上电商等业务收货填写收货地址',
        value: '',
        memberPoolId: 1,
        title: '白银卡',
        code: 'bbb',
        cardLevel: 2,
        isDefault: false,
      },
    ],
  },
}

const getPrivacySetting = {
  m: 1,
  e: 'success',
  d: {
    bizCode: 1,
    msg: 'success',
    contractList: [
      {
        contractAddress: '186324234234',
        contractType: 2,
      },
      {
        contractAddress: 'fdb@eamil.com',
        contractType: 1,
      },
    ],
    privacyFieldList: [
      {
        defaultValue: '让您能便捷完善注册账号的头像与昵称',
        fieldDesc: '用户信息',
        fieldValue: '',
        isRequired: true,
        privacyFieldType: 1,
        remark: '用户姓名昵称等，包含微信昵称、头像',
      },
      {
        defaultValue: '让您能便捷完善注册账号的头像与昵称',
        fieldDesc: '位置信息',
        fieldValue: '',
        isRequired: true,
        privacyFieldType: 2,
        remark: '',
      },
    ],
  },
}

const saveSuccess = {
  m: 1,
  e: 'success',
  d: {},
}

const memberCardConfigs = {
  m: 1,
  e: 'success',
  d: {
    data: [
      { cardConfigId: 1, title: 'a' },
      { cardConfigId: 2, title: 'b' },
      { cardConfigId: 3, title: 'c' },
    ]
  },
}

module.exports = [
  {
    url: '/activityInfo/getActivityInfoList',
    type: 'post',
    response: () => {
      return getMemberCardConfigs
    },
  },
  {
    url: '/setting/getPrivacySetting',
    type: 'post',
    response: () => {
      return getPrivacySetting
    },
  },
  {
    url: '/getFields',
    type: 'post',
    response: () => {
      return getFields
    },
  },
  {
    url: '/saveField',
    type: 'post',
    response: () => {
      return saveSuccess
    },
  },
  {
    url: '/saveAgree',
    type: 'post',
    response: () => {
      return saveSuccess
    },
  },
  {
    url: '/memberprivilege/getPage',
    type: 'post',
    response: () => {
      return saveSuccess
    },
  },
  {
    url: '/memberprivilege/getMemberCardConfigs',
    type: 'post',
    response: () => {
      return memberCardConfigs
    },
  },
]
