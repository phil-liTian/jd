import {
  login, updatePassword, passwordChange, getSmsCode, getSmsCodeBind, checkSmsCode,checkSmsCodeBind
  , getMpUserInfo, modifyMpUserInfo, getGoogleCode, checkGoogleCode, getMobile,getPasswordKey
} from "@/api/user";
import { getLoginToken, getMpToken, removeLoginToken } from "@/utils/auth";

const getDefaultState = () => {
  return {
    mptoken: getMpToken(),
    token: getLoginToken(),
    result: null,
    gourl: window.MallcooApi.gourl || process.env.VUE_APP_BASE_GO_URL,
  };
};

const state = getDefaultState();

const mutations = {
  RESET_STATE: (state) => {
    Object.assign(state, getDefaultState());
  },
  SET_TOKEN: (state, token) => {
    state.token = token;
  },
  SET_RESULT: (state, result) => {
    state.result = result;
  },
};

const actions = {
  // user login
  login({ commit }, userInfo) {
    const { username, password } = userInfo;
    return new Promise((resolve, reject) => {
      login(userInfo)
        .then((response) => {
          const { token = "hi" } = response;
          // setToken(token);
          commit("SET_TOKEN", token);
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // user passwordChange
  passwordChange({ commit }, userInfo) {
    return new Promise((resolve, reject) => {
      passwordChange(userInfo)
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // user updatePassword
  updatePassword({ commit }, userInfo) {
    return new Promise((resolve, reject) => {
      updatePassword(userInfo)
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // user getSmsCode
  getSmsCode({ commit }, userInfo) {
    return new Promise((resolve, reject) => {
      getSmsCode(userInfo)
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // user getSmsCode
  getSmsCodeBind({ commit }, userInfo) {
    return new Promise((resolve, reject) => {
      getSmsCodeBind(userInfo)
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // user checkSmsCode
  checkSmsCode({ commit }, userInfo) {
    return new Promise((resolve, reject) => {
      checkSmsCode(userInfo)
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
    // user checkSmsCode
    checkSmsCodeBind({ commit }, userInfo) {
      return new Promise((resolve, reject) => {
        checkSmsCodeBind(userInfo)
          .then((response) => {
            commit("SET_RESULT", response);
            resolve(response);
          })
          .catch((error) => {
            reject(error);
          });
      });
    },
  // user getMpUserInfo
  getMpUserInfo({ commit }, userInfo) {
    return new Promise((resolve, reject) => {
      getMpUserInfo(userInfo)
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // user modifyMpUserInfo
  modifyMpUserInfo({ commit }, userInfo) {
    return new Promise((resolve, reject) => {
      modifyMpUserInfo(userInfo)
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // user getGoogleCode
  getGoogleCode({ commit }, userInfo) {
    return new Promise((resolve, reject) => {
      getGoogleCode(userInfo)
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // user checkGoogleCode
  checkGoogleCode({ commit }, userInfo) {
    return new Promise((resolve, reject) => {
      checkGoogleCode(userInfo)
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // user getMobile
  getMobile({ commit }) {
    return new Promise((resolve, reject) => {
      getMobile()
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // user updatePassword
  getPasswordKey({ commit }) {
    return new Promise((resolve, reject) => {
      getPasswordKey()
        .then((response) => {
          commit("SET_RESULT", response);
          resolve(response);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  submit({ }, userInfo) {
    const { username, password } = userInfo;
    return new Promise((resolve, reject) => {
      login(userInfo)
        .then((response) => {
          resolve();
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // remove token
  resetToken({ commit }) {
    return new Promise((resolve) => {
      removeLoginToken(); // must remove  token  first
      commit("RESET_STATE");
      resolve();
    });
  },
};

export default {
  namespaced: true,
  state,
  mutations,
  actions,
};
