const state = {
  name: '',
}

const mutations = {
  SET_NAME: (state, data) => {
    state.name = data
  },
}

const actions = {
  setName({ commit }, data) {
    commit('SET_NAME', data)
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
