<template>
  <div class="navbar">
    <div class="right-menu">
      <!-- 消息 -->
      <div class="inform-container right-menu-item hover-effect" v-if="sysInfo.sysMenuType == 2 && todoLength">
        <svg
          t="1596453257726"
          class="icon"
          viewBox="0 0 1024 1024"
          version="1.1"
          xmlns="http://www.w3.org/2000/svg"
          p-id="6878"
          xmlns:xlink="http://www.w3.org/1999/xlink"
          style="width: 1em; height: 1em; vertical-align: middle; fill: currentColor; overflow: hidden"
        >
          <path
            d="M124.8 940.8c-12.8 0-25.6-9.6-32-22.4s-3.2-28.8 6.4-38.4c22.4-22.4 44.8-57.6 60.8-86.4-83.2-80-131.2-179.2-131.2-288 3.2-230.4 217.6-422.4 483.2-422.4s480 188.8 480 422.4-214.4 422.4-480 422.4c-54.4 0-108.8-9.6-163.2-25.6-57.6 16-156.8 38.4-224 38.4zM512 153.6c-227.2 0-409.6 156.8-409.6 352 0 96 44.8 185.6 128 252.8 12.8 9.6 16 28.8 9.6 44.8-9.6 16-22.4 38.4-35.2 57.6 54.4-9.6 112-22.4 137.6-28.8 6.4-3.2 12.8 0 19.2 0 48 16 99.2 25.6 150.4 25.6 227.2 0 409.6-156.8 409.6-352s-182.4-352-409.6-352z"
            p-id="6879"
          />
          <path
            d="M288 569.6c-32 0-57.6-25.6-57.6-57.6s25.6-57.6 57.6-57.6 57.6 25.6 57.6 57.6-22.4 57.6-57.6 57.6zM512 569.6c-32 0-57.6-25.6-57.6-57.6s25.6-57.6 57.6-57.6 57.6 25.6 57.6 57.6-25.6 57.6-57.6 57.6zM736 569.6c-32 0-57.6-25.6-57.6-57.6s25.6-57.6 57.6-57.6 57.6 25.6 57.6 57.6-25.6 57.6-57.6 57.6z"
            p-id="6880"
          />
        </svg>
        <span class="message-service">消息</span>
        <!-- <span class="point"></span> -->
        <span class="total-count">{{ todoLength > 99 ? '99+' : todoLength }}</span>
        <div class="pop">
          <header>待处理事项</header>
          <div class="list">
            <ul>
              <li v-for="(item, index) in mallToDoList" :key="index">
                <a :href="item.Url">
                  <label class="label-name">{{ item.Name }}</label>
                  <em class="peading-tag">{{ item.Count }}</em>
                </a>
              </li>
            </ul>
          </div>
        </div>
      </div>
      <div class="nav_autoboots" style="display: none">
        <img src="https://i1.mallcoo.cn/sp_mall/840c118d-0261-44d8-99b2-749dbd7c8578.gif" id="nav_autoboots_btn1" />
        <img src="https://i1.mallcoo.cn/sp_mall/890c4b41-01f6-4fbe-9c39-fe05382b5630.png" id="nav_autoboots_btn2" style="height: 60px; cursor: pointer" />
        <div id="nav_autoboots_frame" class="ai-chat-bubble" style="display: none">
          <div class="ai-chat-bubble-header" style="border-bottom: none">
            <div class="ai-chat-bubble-header-img"><img src="https://i1.mallcoo.cn/sp_mall/8e0b1810-debc-43ab-be86-367005fb2c18.png" width="50px" />猫馆长</div>
            <div class="ai-chat-bubble-header-close">
              <img
                src="data:image/png;base64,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"
                alt="关闭"
              />
            </div>
          </div>
          <div id="nav_autoboots_body"></div>
        </div>
      </div>

      <!-- 咨询 -->
      <!-- <a class="service-container right-menu-item hover-effect" title="咨询客服" v-if="sysInfo.sysMenuType == 2" :href="CustomerServiceUrl" target="_blank">
        <i class="iconfont icon-consulting"></i>
        <span class="message-service">咨询</span>
      </a> -->

      <!-- 帮助 -->
      <a class="service-container right-menu-item hover-effect" v-if="sysInfo.sysMenuType == 2 && isShowHelp" @click="isShowHandle">
        <i class="iconfont icon-question-circle"></i>
        <span class="message-service">帮助</span>
        <!-- <i class="iconfont icon-allow mg-l-5"></i> -->
      </a>

      <!-- 头像 -->
      <div class="avatar-container right-menu-item hover-effect" v-if="sysInfo.sysMenuType != 2 || (sysInfo.sysMenuType == 2 && isShowAvatar)">
        <div class="avatar-wrapper">
          <img :src="userInfo.Avatar" class="user-avatar" v-if="userInfo.Avatar" />
          <img src="../../assets/avatar.png" class="user-avatar" v-else />
          <span class="username">{{ userInfo.NickName || userInfo.Name }}</span>
          <svg-icon icon-class="icon-jiantou"></svg-icon>
        </div>
        <div class="pop">
          <div class="item2">
            <ul>
              <li>
                <a :href="accountInfo">个人信息</a>
              </li>
              <li>
                <a :href="password">修改密码</a>
              </li>
            </ul>
          </div>
          <div class="sign-out" @click="handleSignout">退出登录</div>
        </div>
      </div>
    </div>
  </div>
  <div :style="dObj" v-if="sysInfo.sysMenuType == 2 && isShowHelp && servicesrc">
    <iframe :src="servicesrc" ref="iframewindowService" :style="sObj" @load="loadServiceHandle" name="publicpage"></iframe>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, computed, onMounted, reactive } from 'vue'
import { useStore } from 'vuex'
import { formatImgUrl } from '../../utils/index'

export default defineComponent({
  props: {
    mallName: {
      type: String,
      default: '',
    },
    isShowHelp: {
      type: Boolean,
      default: true,
    },
    isShowAvatar: {
      type: Boolean,
      default: true,
    },
  },
  setup(props) {
    let store = useStore()
    let env = computed(() => store.getters.env)
    let userInfo = computed(() => store.getters.userInfo)
    let mallInfo = computed(() => store.getters.mallInfo)
    let mallToDoList = computed(() => store.getters.mallToDoList)
    let appId = computed(() => store.getters.appId)

    let sysInfo = computed(() => store.getters.sysInfo)

    let todoLength = computed(() => mallToDoList && mallToDoList.value.reduce((prev: any, item: any) => prev + item.Count, 0))
    let CustomerServiceUrl = computed(() => store.state.user.CustomerServiceUrl)

    let accountInfo = computed(() => `${process.env.VUE_APP_LOCAL}a/pmsn/account/info`)
    let password = computed(() => `${process.env.VUE_APP_LOCAL}a/pmsn/account/editpwd`)

    const photo = userInfo.value.Avatar
    userInfo.value.Avatar = photo && formatImgUrl(photo, 30, 30)

    let dbody = document.getElementsByTagName('body')[0]
    let isShowDiv = ref(false)
    let iframewindowService = ref(null)
    let sObj = reactive({
      width: '100%',
      height: window.innerHeight + 'px',
      border: 0,
      overflowY: 'scroll',
    })
    let dObj = reactive({ position: 'fixed', right: '0px', top: '0px', width: '0px' })

    // 帮助组件基础域名地址
    const baseHostUrl = process.env.VUE_APP_HELPSERVICE_URL
    let servicesrc = baseHostUrl && ref(`${baseHostUrl}?mallID=${store.getters.mallId}&v=${Date.now()}`)

    const loadServiceHandle = (e: any) => {
      const PageUrl = location.href.split('?')[0]
      e.target.contentWindow.postMessage(
        {
          type: 'mp-pagedocmessage',
          fromSource: { CustomerServiceUrl: CustomerServiceUrl.value, PageUrl },
        },
        '*'
      )
    }

    const postMessage = (data: any) => {
      ;(iframewindowService as any).value.contentWindow.postMessage(
        {
          type: 'mp-pagedocmessage',
          fromSource: data,
        },
        '*'
      )
    }

    const getServiceMessage = () => {
      window.addEventListener('message', (e) => {
        let { type, fromSource } = e.data
        if (type == 'mp-servicemessage') {
          let { isShow } = fromSource || {}
          if (!isShow) {
            setTimeout(() => {
              isShowDiv.value = false
              dbody.classList.remove('lockbody')
              dObj.width = '0px'
            }, 500)
          }
        }
      })
    }

    const isShowHandle = () => {
      postMessage({ isShow: true })
      isShowDiv.value = true
      dObj.width = '545px'
      dbody.classList.add('lockbody')
    }

    // 退出登录
    const handleSignout = () => {
      store.dispatch('user/resetToken').then(() => {
        location.href = `${process.env.VUE_APP_LOCAL}a/passport/login?callbackUrl=${process.env.VUE_APP_LOCAL}`
      })
    }

    onMounted(() => {
      getServiceMessage()
      let _window: any = window
      window.onresize = () => {
        sObj.height = window.innerHeight + 'px'
      }

      let $autoboots: any = document.querySelector('.nav_autoboots')
      if (
        appId.value != 5 ||
        ![
          11482, 12710, 12708, 12266, 12100, 11200, 11108, 12775, 12583, 12135, 11509, 11615, 11982, 11980, 11978, 10010, 10881, 12689, 10377, 10013, 10017,
          10016, 10862, 10535, 10073, 11644, 13075, 11530, 11887, 12684,
        ].includes(store.getters.mallId)
      ) {
        return
      }
      function loadScript(url: any, callback: any) {
        const script = document.createElement('script')
        script.src = url
        script.async = true // 异步加载（默认行为）

        script.onload = function () {
          callback(null, script)
        }

        script.onerror = function () {
          callback(new Error(`无法加载脚本: ${url}`), script)
        }

        document.head.appendChild(script)
      }

      loadScript('https://storage.jd.com/taro/aigc-ui/1.0.19/aigcjdfe-autobots-full.umd.js', (err: any) => {
        if (err) {
          console.error(err)
        } else {
          function getElement(id: any) {
            return document.getElementById(id)
          }
          $autoboots.style.display = 'block'

          // 处理元素的定位和拖拽
          function updatePosition() {
            const viewportHeight = window.innerHeight
            const viewportWidth = window.innerWidth

            // 更新按钮元素位置
            const btnElement: any = getElement('nav_autoboots_btn1')
            const btnHeight: any = btnElement.offsetHeight
            btnElement.style.top = viewportHeight - btnHeight - 20 + 'px'
            // 更新聊天框元素位置
            const frameElement: any = getElement('nav_autoboots_frame')
            if (frameElement.style.display !== 'none') {
              const frameWidth = frameElement.offsetWidth
              frameElement.style.left = viewportWidth - frameWidth - 18 + 'px'
              frameElement.style.top = '64px'
            }
          }

          // 按钮拖拽功能
          ;(function () {
            const btn: any = getElement('nav_autoboots_btn1')
            let isDragging = false
            let startY: any, startTop: any
            let startTime: any, endTime

            function startDragging(e: any) {
              isDragging = true
              startY = e.clientY
              startTop = btn.offsetTop
              startTime = new Date().getTime()
              e.preventDefault()
            }

            function drag(e: any) {
              if (!isDragging) return
              const dy = e.clientY - startY
              let newTop = startTop + dy

              // 限制只能上下拖动
              const maxTop = window.innerHeight - btn.offsetHeight - 20
              newTop = Math.max(20, Math.min(maxTop, newTop))

              btn.style.top = newTop + 'px'
            }

            function stopDragging(e: any) {
              if (isDragging) {
                endTime = new Date().getTime()
                const dragDuration = endTime - startTime
                const dragDistance = Math.abs(e.clientY - startY)

                // 如果拖动时间小于200毫秒且拖动距离小于5像素，则认为是点击
                if (dragDuration < 200 && dragDistance < 5) {
                  toggleChatBubble()
                }
              }
              isDragging = false
            }

            btn.addEventListener('mousedown', startDragging)
            document.addEventListener('mousemove', drag)
            document.addEventListener('mouseup', stopDragging)

            window.addEventListener('resize', updatePosition)
          })()

          // 切换聊天窗口显示/隐藏
          function toggleChatBubble() {
            const frame: any = getElement('nav_autoboots_frame')
            if (frame.style.display === 'none') {
              frame.style.display = 'block'
              frame.style.top = '64px'
              // 渲染AI聊天
              const autobotsfull: any = _window['autobots-full']
              autobotsfull.renderAiChat(
                {
                  agentId: '16471',
                  token: 'e15b3fa7735a46b6beea4c99de257059',
                  customHost: 'https://mp.mallcoo.cn/api/docs',
                  extParams: {
                    isShowFileUpload: false, // 是否支持文件上传
                    isShowQuestion: false,
                  },
                },
                'nav_autoboots_body'
              )
              updatePosition() // 更新位置
            } else {
              frame.style.display = 'none'
            }
          }

          getElement('nav_autoboots_btn2')?.addEventListener('click', function () {
            toggleChatBubble()
          })
          // 在窗口大小变化时更新位置
          window.addEventListener('resize', updatePosition)

          // 聊天框拖拽功能
          const frame: any = getElement('nav_autoboots_frame')
          const header = frame.querySelector('.ai-chat-bubble-header')
          let isDragging = false
          let startX: any, startY: any, startLeft: any, startTop: any

          function startDragging(e: any) {
            isDragging = true
            startX = e.clientX
            startY = e.clientY
            startLeft = frame.offsetLeft
            startTop = frame.offsetTop
            e.preventDefault()
          }

          function drag(e: any) {
            if (!isDragging) return
            const dx = e.clientX - startX
            const dy = e.clientY - startY

            // 计算新位置
            let newLeft = startLeft + dx
            let newTop = startTop + dy

            // 获取窗口尺寸和元素尺寸
            const windowWidth = window.innerWidth
            const windowHeight = window.innerHeight
            const frameWidth = frame.offsetWidth
            const frameHeight = frame.offsetHeight

            // 限制边界
            newLeft = Math.max(0, Math.min(windowWidth - frameWidth, newLeft))
            newTop = Math.max(0, Math.min(windowHeight - frameHeight, newTop))

            // 应用新位置
            frame.style.left = newLeft + 'px'
            frame.style.top = newTop + 'px'
          }

          function stopDragging() {
            isDragging = false
          }

          header.addEventListener('mousedown', startDragging)
          document.addEventListener('mousemove', drag)
          document.addEventListener('mouseup', stopDragging)

          document.querySelector('.ai-chat-bubble-header-close')?.addEventListener('click', () => {
            frame.style.display = 'none'
          })
        }
      })
    })

    return {
      isShowDiv,
      sObj,
      dObj,
      servicesrc,
      iframewindowService,
      loadServiceHandle,
      isShowHandle,
      env,
      userInfo,
      mallInfo,
      mallToDoList,
      appId,
      todoLength,
      CustomerServiceUrl,
      accountInfo,
      password,
      sysInfo,
      handleSignout,
    }
  },
})
</script>
<style lang="scss" scoped>
@import '../../styles/mixin.scss';
.navbar {
  height: 60px;
  line-height: 60px;
  margin-left: 55px;
  position: relative;
  background: #fff;
  min-width: 500px;
  .hamburger-container {
    line-height: 46px;
    height: 100%;
    float: left;
    cursor: pointer;
    transition: background 0.3s;
    -webkit-tap-highlight-color: transparent;

    &:hover {
      background: rgba(0, 0, 0, 0.025);
    }
  }

  .firstNav {
    float: left;
    line-height: 60px;
    font-size: 16px;
    margin-left: 30px;
    li {
      display: inline-block;
      a {
        display: block;
        @include w1920 {
          padding: 0 22px;
        }
        @include w1440 {
          padding: 0 14px;
        }
        @include w1280 {
          padding: 0 10px;
        }
        color: blue;
        span {
          position: relative;
          display: block;
          &::before {
            content: '';
            position: absolute;
            bottom: 6px;
            left: 50%;
            height: 2px;
            width: 0;
            background: #fff;
            transition: all 0.3s;
          }
        }
        &:hover {
          color: blue;
          span::before {
            width: 100%;
            left: 0%;
          }
        }
      }
      &.active {
        span::before {
          width: 100%;
          left: 0%;
        }
      }
    }
  }
  .right-menu {
    // float: right;
    height: 100%;
    display: flex;
    justify-content: flex-end;
    &:focus {
      outline: none;
    }

    .right-menu-item {
      display: inline-block;
      padding: 0 12px;
      height: 100%;
      font-size: 18px;
      color: #5a5e66;
      vertical-align: text-bottom;

      &.hover-effect {
        cursor: pointer;
        transition: background 0.3s;

        &:hover {
          background: rgba(0, 0, 0, 0.08);
        }
      }
    }

    // 客服
    .service-container {
      line-height: 60px;
      color: #606266;
      &:hover {
        color: #606266;
      }
    }

    .message-service {
      margin-left: 5px;
      font-size: 14px;
      color: #606266;
    }

    // 通知红点
    .inform-container {
      line-height: 60px;
      &:hover {
        color: #606266;
      }
      position: relative;
      color: #606266;
      .point {
        position: absolute;
        top: 22px;
        right: 10px;
        width: 4px;
        height: 4px;
        border-radius: 2px;
        background: rgb(255, 106, 0);
      }
      .total-count {
        background-color: #f56b6c;
        color: #fff;
        border-radius: 12px;
        font-size: 12px;
        padding: 1px 5px;
        margin-left: 5px;
      }

      // 用户信息
      .pop {
        cursor: default;
        width: 240px;
        transform: translate(0px, -10px);
        z-index: 10;
        top: 100%;
        right: 0px;
        display: block;
        position: absolute;
        visibility: hidden;
        opacity: 0;
        box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;
        box-sizing: border-box;
        background-color: rgb(255, 255, 255);
        min-width: 120px;
        font-size: 14px;
        color: #666;
        border-width: 1px;
        border-style: solid;
        border-color: rgba(0, 0, 0, 0.1);
        transition: all 360ms ease 0s;
        line-height: 40px;
        header {
          background: #f4f4f4;
          padding-left: 12px;
          color: #303133;
        }
        ul,
        li {
          list-style: none;
          margin: 0px;
          padding: 0px;
        }
        .list {
          a {
            display: block;
            padding-left: 12px;
            &:hover {
              background: #eee;
            }
          }
          .label {
            float: left;
          }
          .label-name {
            font-weight: normal;
          }
          .peading-tag {
            float: right;
            font-style: normal;
            height: 18px;
            line-height: 18px;
            margin: 12px 10px 0 0;
            text-align: center;
            border-radius: 12px;
            background: rgba(255, 98, 98, 0.1);
            color: #ff6262;
            font-size: 14px;
            padding: 0 7px;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
          }
        }
      }
      &:hover .pop {
        visibility: visible;
        opacity: 1;
      }
    }

    .avatar-container {
      line-height: 30px;
      margin-right: 10px;
      .avatar-wrapper {
        position: relative;
        line-height: 60px;

        .user-avatar {
          cursor: pointer;
          width: 30px;
          height: 30px;
          vertical-align: middle;
          border-radius: 15px;
        }

        .ec-icon-caret-bottom {
          cursor: pointer;
          position: absolute;
          right: -20px;
          top: 20px;
          font-size: 12px;
        }
        .username {
          margin-left: 6px;
          margin-right: 6px;
          font-size: 14px;
        }
      }
      // 用户信息
      .pop {
        cursor: default;
        width: 240px;
        transform: translate(0px, -10px);
        z-index: 10;
        top: 100%;
        right: 0px;
        display: block;
        position: absolute;
        visibility: hidden;
        opacity: 0;
        box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;
        box-sizing: border-box;
        background-color: rgb(255, 255, 255);
        min-width: 120px;
        font-size: 14px;
        color: rgb(51, 51, 51);
        border-width: 1px;
        border-style: solid;
        border-color: rgba(0, 0, 0, 0.1);
        transition: all 360ms ease 0s;
        ul,
        li {
          list-style: none;
          margin: 0px;
          padding: 0px;
        }
        .item2 {
          padding: 15px 0;
          a {
            display: block;
            padding-left: 12px;
            &:hover {
              background: #f5f5f5;
            }
          }
        }
        .sign-out {
          box-sizing: border-box;
          cursor: pointer;
          text-align: center;
          color: #ff6a00;
          display: block;
          width: 100%;
          text-overflow: ellipsis;
          white-space: nowrap;
          height: 36px;
          line-height: 34px;
          outline: medium;
          text-decoration: none;
          transition: all 0.3s ease-out 0s;
          border-width: 1px;
          border-style: solid;
          border-color: transparent;
          background: #f5f5f5;
          padding: 0px 12px;
        }
      }
      &:hover {
        .pop {
          visibility: visible;
          opacity: 1;
        }
        .svg-icon {
          transform: rotate(-180deg);
        }
      }
    }
  }
}
#nav_autoboots_frame {
  position: fixed;
  width: 520px;
  top: 64px;
  height: calc(100vh - 100px);
  display: none;
}

#nav_autoboots_body {
  height: calc(100% - 64px);
}

.ai-chat-bubble-header {
  height: 64px;
  cursor: move;
}

.ai-chat-bubble-header-img {
  display: flex;
  align-items: center;
  height: 50px;
  width: 50px;
  background: none;
}

.ai-chat-bubble-header-img img {
  width: 100%;
}

#nav_autoboots_btn1 {
  position: fixed;
  width: 70px;
  height: 76px;
  right: 20px;
  bottom: 20px;
  user-select: none;
  z-index: 1000;
  cursor: pointer;
}
</style>
