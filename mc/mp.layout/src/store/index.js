import Vue from 'vue';
import Vuex from 'vuex';
import { getters } from './getters';
import app from './modules/app';
import user from './modules/user';
import permission from './modules/permission';

Vue.use(Vuex);

const store = new Vuex.Store({
  modules: {
    app,
    user,
    permission
  },
  getters
})

export function mapGetters(getters) {
    const computed = {};
    if (Array.isArray(getters)) {
        // 如果传入的是数组
        getters.forEach(key => {
            computed[key] = function () {
                return store.getters[key];
            };
        });
    } else if (typeof getters === 'object') {
        // 如果传入的是对象
        Object.keys(getters).forEach(key => {
            const getterKey = getters[key];
            computed[key] = function () {
                return store.getters[getterKey];
            };
        });
    }
    return computed;
}

export default store; 


