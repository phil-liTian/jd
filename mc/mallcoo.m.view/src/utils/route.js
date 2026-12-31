import { useAppStore } from '@/stores/app'
import { useRouter } from 'vue-router'

const goRoutePage = ({ url, routeType = 'push', query = {} }) => {
  const appStore = useAppStore()
  const router = useRouter()

  if (appStore.isWxMPH5) {
    wx.miniProgram.navigateTo({
      url: `/pages/index/index?url=${encodeURIComponent(url)}`,
    })
  } else if (url.startsWith('http')) {
    location.href = url
  } else {
    router[routeType].call(null, {
      path: url,
      query,
    })
  }
}
// 事件点击
function gotoPage(e) {
  const url = e.currentTarget.dataset.url
  const routeType = e.currentTarget.dataset.routetype || 'push'
  goRoutePage({ url, routeType })
}

function goAuthPage({ url = '' }) {
  const appStore = useAppStore()
  if (appStore.isWxMPH5) {
    const s = `${appStore.envConfig.domain}/a/user/${appStore.mid}/login?redirectUrl=${encodeURIComponent(url)}`
    wx.miniProgram.redirectTo({
      url: `/pages/index/index?url=${encodeURIComponent(s)}`,
    })
  } else {
    location.replace(`${appStore.envConfig.domain}/v/index/identity?mid=${appStore.mid}&redirectUrl=${encodeURIComponent(url)}`)
  }
}

const goBack = (delta = 1) => {
  const appStore = useAppStore()
  if (appStore.isWxMPH5) {
    wx.miniProgram.navigateBack({
      delta,
    })
  } else {
    history.go(delta * -1)
  }
}

export { goRoutePage, gotoPage, goAuthPage, goBack }
