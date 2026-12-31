interface Range {
  state: any
  payload: any
}
export default {
  state: () => ({
    docinfos: {},
    docmenus: [],
  }),
  mutations: {
    setdocinfos(state: any, payload: any) {
      state.docinfos = payload
    },
    setdocmenus(state: any, payload: any) {
      state.docmenus = payload
    },
  },
  actions: {},
  getters: {},
}
