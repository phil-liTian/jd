const state = {
  // 字典数据
  dictData: {},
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
