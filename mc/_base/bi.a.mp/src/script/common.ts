import pinyin from 'chinese-to-pinyin'
import storeGlobal from '@/stores/global'
import { getMenuV3Load } from '@/api/baseapi'
// 全局方法
const commonJs = {
  isSameGroup(item, d) {
    let samename = true
    let curevt = []
    d.forEach((g) => {
      if (g.child[0].properties && g.child.length > 1) {
        g.child.forEach((c) => {
          const cur = c.properties.find((p) => {
            return p.code == item.code && p.name == item.name
          })
          if (cur) {
            curevt = g.child
          }
        })
      }
    })
    curevt.forEach((c) => {
      const cur = c.properties.find((p) => {
        return p.name == item.name
      })
      if (!cur) {
        samename = false
      }
    })
    return curevt.length > 0 ? samename : false
  },
  matchSoftly(source, candidate) {
    if (source.toLowerCase().includes(candidate.toLowerCase())) return true

    let parsed = pinyin(source, {
      keepRest: true,
      removeTone: true,
      removeSpace: true,
    })
    return parsed.toLowerCase().includes(candidate.toLowerCase())
  },
  deepEqual(obj1, obj2) {
    if (obj1 === obj2) return true
    if (typeof obj1 !== 'object' || obj1 === null || typeof obj2 !== 'object' || obj2 === null) {
      return false
    }

    const keys1 = Object.keys(obj1)
    const keys2 = Object.keys(obj2)

    if (keys1.length !== keys2.length) return false

    for (let key of keys1) {
      if (!keys2.includes(key) || !commonJs.deepEqual(obj1[key], obj2[key])) {
        return false
      }
    }

    return true
  },
  async _salejudge(route: any) {
    const globalStore = storeGlobal()
    let defaultMenus = globalStore.defaultMenus
    const code = route.meta.code
    if (!defaultMenus) {
      let meta = await getMenuV3Load()
      if (meta && meta.data) {
        defaultMenus = JSON.parse(JSON.stringify(meta.data))
        // 数据面板 获取销控 + 权限都满足的菜单
        defaultMenus.defaultMenus = defaultMenus.defaultMenus.filter((x) => x.permissionValidate && x.maintValidate.m == 1)
        const curmenu = meta.data.defaultMenus.find((x) => x.code === code)
        // 如果菜单为空 跳到当前菜单销控报错
        if (defaultMenus.defaultMenus.length == 0) {
          if (curmenu && curmenu.maintValidate.m >= 20000) {
            MpGoHandle.init(curmenu.maintValidate)
          }
          return
        }
        globalStore.setDefaultMenus(defaultMenus)
      }
    }
  },
  // 校验权限
  _point(item?: string) {
    const globalStore = storeGlobal()
    const authInfo = globalStore.$state.basicInfo.authInfo
    if (authInfo && authInfo.isSuperAdmin) {
      return true
    } else {
      const points = authInfo?.points || []
      return points.includes(item)
    }
  },
}

export default commonJs
