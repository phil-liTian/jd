import Vue from 'vue'
import Vuex from 'vuex'

Vue.use(Vuex)
const store = new Vuex.Store({
    state: {
        "ifLogin": false,
    },
    mutations: {
        setLogin(state, ifL) {
            state.ifLogin = ifL
        }
    }
})
export default store
