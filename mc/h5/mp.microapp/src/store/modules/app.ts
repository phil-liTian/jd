import Cookies from 'js-cookie'

function handleLayout(layout: any, child_to: any) {
  if (layout) {
    const { paths, isExclude } = layout
    const p = child_to.pathname || child_to.fullPath
    if (paths?.length) {
      return (
        (paths.some((s) => s.test(p)) && !isExclude) || (!paths.some((s) => s.test(p)) && isExclude)
      )
    } else {
      return isExclude
    }
  }
  return false
}

const state = {
  sidebar: {
    isShowToggle: true,
    opened: sessionStorage.getItem('sidebarOpened') == 'false' ? false : true,
    withoutAnimation: false,
    header: true,
    withoutMenu: true,
  },
  device: 'desktop',
  catch_components: [],
  childAppRoute: {},
}

const mutations = {
  TOGGLE_SIDEBAR: (state: any) => {
    state.sidebar.opened = !state.sidebar.opened
    state.sidebar.withoutAnimation = false
    sessionStorage.setItem('sidebarOpened', state.sidebar.opened ? 'true' : 'false')
    // if (state.sidebar.opened) {
    //   Cookies.set("sidebarStatus", "1");
    // } else {
    //   Cookies.set("sidebarStatus", "0");
    // }
  },
  OPEN_SIDEBAR: (state: any) => {
    //Cookies.set("sidebarStatus", 1);
    state.sidebar.opened = true
    state.sidebar.withoutAnimation = true
  },
  SHOW_TOGGLE: (state: any, isShow: boolean) => {
    state.sidebar.isShowToggle = isShow
  },
  CLOSE_SIDEBAR: (state: any, withoutAnimation: any) => {
    Cookies.set('sidebarStatus', '0')
    state.sidebar.opened = false
    state.sidebar.withoutAnimation = withoutAnimation
  },
  TOGGLE_DEVICE: (state: any, device: string) => {
    state.device = device
  },
  ADDCACHE_COMPONENT: (state: any, data: any) => {
    state.catch_components = data
  },
  DELETECACHE_COMPONENT: (state: any, data: any) => {
    state.catch_components.some((item: string, index: number, arr: []) => {
      if (item === data) {
        arr.splice(index, 1)
      }
    })
  },
  SET_CHILDAPPROUTE: (state: any, data: any) => {
    state.childAppRoute = data
  },
  SET_LAYOUT: (state: any, data: any) => {
    const { micro_to, child_to } = data
    const { layout1, layout2, layout3 } = micro_to.meta
    if (handleLayout(layout1, child_to)) {
      Cookies.set('sidebarStatus', '0')
      state.sidebar.opened = sessionStorage.getItem('sidebarOpened') == 'false' ? false : true
    } else {
      state.sidebar.opened = sessionStorage.getItem('sidebarOpened') == 'false' ? false : true
    }
    if (handleLayout(layout2, child_to)) {
      state.sidebar.header = false
    } else {
      state.sidebar.header = true
    }
    if (
      handleLayout(layout3, child_to) ||
      (child_to && child_to.fullPath.includes('isiframe')) ||
      (child_to && child_to.fullPath.includes('pageType=insightPuppeteer'))
    ) {
      state.sidebar.withoutMenu = true
    } else {
      state.sidebar.withoutMenu = false
    }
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
  showToggle(context: any, data: any) {
    context.commit('SHOW_TOGGLE', data.isShow)
  },
  toggleDevice(context: any, device: string) {
    context.commit('TOGGLE_DEVICE', device)
  },
  cacheComponent(context: any, data: any) {
    context.commit('ADDCACHE_COMPONENT', data)
  },
  deleteComponent(context: any, data: any) {
    context.commit('DELETECACHE_COMPONENT', data)
  },
  setChildAppRoute(context: any, data: any) {
    context.commit('SET_CHILDAPPROUTE', data)
  },
  setLayout(context: any, data: any) {
    context.commit('SET_LAYOUT', data)
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
