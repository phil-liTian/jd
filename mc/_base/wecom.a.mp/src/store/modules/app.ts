import Cookies from 'js-cookie'

const sidebarstatus: any = Cookies.get('sidebarStatus')

const state = {
  sidebar: {
    opened: sidebarstatus ? !!+sidebarstatus : true,
    withoutAnimation: false,
    isShowToggle: true,
  },
  device: 'desktop',
}

const mutations = {
  TOGGLE_SIDEBAR: (state: any) => {
    state.sidebar.opened = !state.sidebar.opened
    state.sidebar.withoutAnimation = false
    if (state.sidebar.opened) {
      Cookies.set('sidebarStatus', '1')
    } else {
      Cookies.set('sidebarStatus', '0')
    }
  },
  OPEN_SIDEBAR: (state: any) => {
    //Cookies.set("sidebarStatus", 1);
    state.sidebar.opened = true
    state.sidebar.withoutAnimation = true
  },
  CLOSE_SIDEBAR: (state: any, withoutAnimation: any) => {
    Cookies.set('sidebarStatus', '0')
    state.sidebar.opened = false
    state.sidebar.withoutAnimation = withoutAnimation
  },
  TOGGLE_DEVICE: (state: any, device: string) => {
    state.device = device
  },
  SHOW_TOGGLE: (state: any, isShow: any) => {
    state.sidebar.isShowToggle = isShow
  },
}

const actions = {
  toggleSideBar(context: any) {
    context.commit('TOGGLE_SIDEBAR')
  },
  closeSideBar(context: any, data: any) {
    context.commit('CLOSE_SIDEBAR', data.withoutAnimation)
  },
  openSideBar(context: any) {
    context.commit('OPEN_SIDEBAR')
  },
  toggleDevice(context: any, device: string) {
    context.commit('TOGGLE_DEVICE', device)
  },
  showToggle(context: any, isShow: any) {
    context.commit('SHOW_TOGGLE', isShow)
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
