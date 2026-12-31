<template>
  <el-menu-item
    class="ec-item-swl"
    :class="{ istophighlignt: istophighlignt, one_li: ckey.includes('one') }"
    :key="ckey"
    :index="index"
    :data-title="item.name"
    :data-url="item.url"
    :data-target="item.target"
  >
    <i v-if="ckey.includes('one')" class="one_i iconfont" :class="iconName"></i>
    <span
      :data-href="linkHandle(item.url)"
      :data-target="TargetOption[item.target]"
      @click="handleLink"
      style="width: 100%"
    >
      {{ item.name }}
    </span>
  </el-menu-item>
</template>
<script>
import { TargetOption } from '../../../utils/index'
import microApp from '@micro-zoe/micro-app'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'

export default {
  name: 'LayoutIndex',
  props: {
    item: {
      type: Object,
      default: () => ({}),
    },
    index: {
      type: String,
      default: '',
    },
    ckey: {
      type: String,
      default: '',
    },
    istophighlignt: {
      type: Boolean,
      default: false,
    },
    iconName: {
      type: String,
      default: '',
    },
  },
  setup(props) {
    const route = useRoute()
    const router = useRouter()
    const store = useStore()

    const linkHandle = (url) => {
      if (!url) {
        return ''
      }
      if (url.startsWith('//')) {
        url = `${location.protocol}${url}`
      }
      if (!/^https?:\/\//.test(url)) {
        url = `${location.protocol}//${url}`
      }

      return url
    }

    // 根据url获取'/a/console/项目名称'
    const getProjectName = (url) => {
      const str = url.includes('/console/')
        ? url.match(/\/a\/console\/[a-zA-Z0-9-]+/)?.[0]
        : url.match(/\/a\/[a-zA-Z0-9-]+/)?.[0]
      const projectName = url.includes('/console/') ? str?.substr(11) : str?.substr(3)
      return projectName
    }

    const findConsoleRoute = (arr, keyName) => {
      let flag = false
      for (let i = 0; i < arr.length; i++) {
        const f = arr[i]
        if (f.children) {
          flag = findConsoleRoute(f.children, keyName)
          if (flag) break
        } else {
          if (f.path && f.path.match(/\/([^\/]*)/)[1] === keyName) {
            flag = true
            break
          }
        }
      }
      return flag
    }

    const handleLink = (e) => {
      let { href, target } = e.target.dataset
      href = href.replace(/\{mallID\}/g, store.getters.mallId)

      console.log('点击链接菜单:', {
        name: props.item.name,
        url: href,
        target: target,
        type: 'external',
      })

      // 新窗口打开
      if (target === '_blank') {
        window.open(href, target)
        return
      }
      // 非新窗口打开
      const currProjectName = getProjectName(window.location.href)
      const forwardProjectName = getProjectName(href)
      const hrefLocation = new URL(href)
      // 判断地址栏参数中是否包含_host参数，如果有则在下发路由跳转命令中进行保持
      if (route.query._host) {
        if (hrefLocation.search.includes('?')) {
          hrefLocation.search += `&_host=${route.query._host}`
        } else {
          hrefLocation.search += `?_host=${route.query._host}`
        }
      }
      if (!hrefLocation.pathname.includes('/console/')) {
        hrefLocation.pathname =
          hrefLocation.pathname.split(forwardProjectName)[0] +
          'console/' +
          forwardProjectName +
          hrefLocation.pathname.split(forwardProjectName)[1]
      }
      let path = `${hrefLocation.pathname}${hrefLocation.search}`
      // 访问同一子应用下其他路由
      if (currProjectName === forwardProjectName) {
        if (window.location.pathname === hrefLocation.pathname) {
          // pathname相同情况下交互方式，因为相同path，micro-app下并不会因为参数变化而刷新路由
          window.open(`${window.location.origin}${path}`, target)
        } else {
          microApp.setData(forwardProjectName, {
            type: 'navigate', // 路由跳转
            data: {
              path,
              target,
            },
          })
        }
        return
      }
      const routesList = router.options.routes
      const isConsoleRoute = findConsoleRoute(routesList, forwardProjectName)
      // 访问基座下其他子应用路由
      if (isConsoleRoute) {
        // router.push(path.replace('/a/console', '')) // 该方式在打开vite子应用时会抱js错误，目前问题已反馈官方团队等待修复
        // nextTick(() => {
        //   microApp.setData(forwardProjectName, {
        //     type: 'navigate', // 路由跳转
        //     data: {
        //       path,
        //       target,
        //     },
        //   })
        // })
        router.replace(path.replace('/a/console', ''))
        setTimeout(() => {
          microApp.setData(forwardProjectName, {
            type: 'navigate', // 路由跳转
            data: {
              path,
              target,
            },
          })
        }, 200)
        return
      }
      // 访问外部站点
      window.open(href, target)
    }

    return { TargetOption, linkHandle, handleLink }
  },
}
</script>
