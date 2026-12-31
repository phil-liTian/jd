const state = {
  // 字典数据
  dictData: {
    // 券类型
    cardVoucherTypeDict: [
      {
        key: 0,
        value: '全部',
      },
      {
        key: 1,
        value: '代金券',
      },
      {
        key: 2,
        value: '折扣券',
      },
      {
        key: 3,
        value: '兑换券',
      },
      {
        key: 5,
        value: '停车券',
      },
      {
        key: 4,
        value: '优惠券',
      },
      {
        key: 7,
        value: '入场券',
      },
    ],
    // 券状态
    cardVoucherStatusDict: [
      {
        key: 0,
        value: '全部',
      },
      {
        key: 1,
        value: '正常',
      },
      {
        key: 2,
        value: '冻结',
      },
      {
        key: 3,
        value: '已过期',
      },
      {
        key: 4,
        value: '未生效',
      },
      {
        key: 5,
        value: '草稿',
      },
    ],
    // 核销方
    verificationOptions: [
      { value: 0, name: '全部' },
      { value: 2, name: '商场' },
      { value: 3, name: '商户' },
    ],
    putInLevelTypeOptions: [
      { value: 0, name: '全部' },
      { value: 1, name: '商场' },
      { value: 2, name: '集团' },
    ],
    useStateOptions: [
      { value: 0, name: '全部' },
      { value: 1, name: '已使用' },
      { value: 2, name: '已过期' },
      { value: 3, name: '未使用' },
      { value: 5, name: '已作废' },
    ],
  },
}

const mutations = {
  commitDictData: (state: any, data: any) => {
    state.dictData = data
  },
}

const actions = {
  setDictData: (context: any, data: any) => {
    context.commit('commitDictData', data)
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
