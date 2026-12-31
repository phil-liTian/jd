import { searchRewardBRList } from "@/api/reward";

const state = {
    rewardList: [],
    apiLoading: false
}

const mutations = {
    ['GET_LIST']: (state, payload) => {
        state.rewardList = payload
        
    },
    ['SET_API_LOADING']: (state, payload) => {
        state.apiLoading = payload
        
    },

}

const actions = {
    ['GET_LIST']({ commit ,state}) {
        if (state.rewardList.length > 0 || state.apiLoading) {
            return
        }
        commit('SET_API_LOADING', true)
        searchRewardBRList({}).then(res => {
            if (res.m === 1 && res.d.bizCode == 1) {
                commit('GET_LIST', res.d.data)
            }
            commit('SET_API_LOADING', false)
        }).catch(() => {
            commit('SET_API_LOADING', false)
        })
        
    },
}

export default {
    namespaced: true,
    state,
    mutations,
    actions,
    getters: {
        rewardList: state => state.rewardList
    }
}
