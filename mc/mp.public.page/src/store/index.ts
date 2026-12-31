import { createStore } from 'vuex'
import service from './modules/service'
import getters from './getters'

const modules = { service }

export default createStore({
  modules,
  getters,
})
