import pinyin from 'chinese-to-pinyin'
import store from '../store'

let commonJs = {
  matchSoftly: (source, candidate) => {
    if (source.toLowerCase().includes(candidate.toLowerCase())) return true
    let parsed = pinyin(source, {
      keepRest: true,
      removeTone: true,
      removeSpace: true,
    })
    return parsed.toLowerCase().includes(candidate.toLowerCase())
  },
  //权限点控制
  _point(point) {
    let userInfo = store.state.userInfo
    //暂时默认全部有权限
    if (userInfo && userInfo.isSuperAdmin) {
      return true
    } else {
      if (userInfo && userInfo.points && userInfo.points.includes(point)) {
        return true
      } else {
        return false
      }
    }
    // return true
  },
}

export default commonJs
