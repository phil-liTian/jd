const getDefaultState = () => {
  return {
    mallId: '',
  }
}

const state = getDefaultState()

const mutations = {
  SET_MALLID: (state: any, data: any): void => {
    let { mallId } = data
    mallId = mallId || ''
    state.mallId = mallId && Number(mallId)
  },
}

const actions = {
  setMallId(context: any, mallId: number): void {
    context.commit('SET_MALLID', { mallId })
  },
}
export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
