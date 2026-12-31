<template>
  <div class="navbar">
    <div class="right-menu">
      <div id="nav_avayar_left"></div>
      <!-- 头像 -->
      <div class="avatar-container right-menu-item hover-effect"
        v-if="sysInfo.sysMenuType != 2 || (sysInfo.sysMenuType == 2 && isShowAvatar)">
        <div class="avatar-wrapper">
          <img :src="userInfo.Avatar" class="user-avatar" v-if="userInfo.Avatar" />
          <img src="../../assets/avatar.png" class="user-avatar" v-else />
          <span class="username">{{ userInfo.NickName || userInfo.Name }}</span>
          <el-icon class="a_jiantou" size="14px" color="#9AA0BA">
            <CaretBottom />
          </el-icon>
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
    <iframe :src="servicesrc" ref="iframewindowService" :style="sObj" @load="loadServiceHandle"
      name="publicpage"></iframe>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, computed, onMounted, reactive } from 'vue'
import { useStore } from 'vuex'
import { formatImgUrl } from '../../utils/index'
import { CaretBottom } from '@element-plus/icons-vue'

export default defineComponent({
  components: {
    CaretBottom,
  },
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
  setup (props) {
    let store = useStore()
    let env = computed(() => store.getters.env)
    let userInfo = computed(() => store.getters.userInfo)
    let mallInfo = computed(() => store.getters.mallInfo)
    let mallToDoList = computed(() => store.getters.mallToDoList)
    let appId = computed(() => store.getters.appId)

    let sysInfo = computed(() => store.getters.sysInfo)

    let todoLength = computed(
      () =>
        mallToDoList && mallToDoList.value.reduce((prev: any, item: any) => prev + item.Count, 0),
    )
    let CustomerServiceUrl = computed(() => store.state.user.CustomerServiceUrl)

    let accountInfo = computed(() => `${import.meta.env.VITE_APP_LOCAL}a/console/pmsn-cdp/account/info`)
    let password = computed(() => `${import.meta.env.VITE_APP_LOCAL}a/console/pmsn-cdp/account/editpwd`)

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
    const baseHostUrl = import.meta.env.VITE_APP_LOCAL + 'a/publicpage/service'
    let servicesrc =
      baseHostUrl && ref(`${baseHostUrl}?projectID=${store.getters.mallId}&v=${Date.now()}`)

    const loadServiceHandle = (e: any) => {
      const PageUrl = location.href.split('?')[0]
      e.target.contentWindow.postMessage(
        {
          type: 'mp-pagedocmessage',
          fromSource: { CustomerServiceUrl: CustomerServiceUrl.value, PageUrl },
        },
        '*',
      )
    }

    const postMessage = (data: any) => {
      ; (iframewindowService as any).value.contentWindow.postMessage(
        {
          type: 'mp-pagedocmessage',
          fromSource: data,
        },
        '*',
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
      // store.dispatch('user/resetToken').then(() => {
      //   location.href = `${import.meta.env.VITE_APP_LOCAL}a/passport/logout?callbackUrl=${import.meta.env.VITE_APP_LOCAL}`
      // })
      location.href = `${import.meta.env.VITE_APP_LOCAL}a/passport/logout?callbackUrl=${import.meta.env.VITE_APP_LOCAL}`
    }

    onMounted(() => {
      getServiceMessage()
      window.onresize = () => {
        sObj.height = window.innerHeight + 'px'
      }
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
  height: 50px;
  line-height: 50px;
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
    float: right;
    height: 100%;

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
        line-height: 50px;
        display: flex;
        align-items: center;

        .user-avatar {
          cursor: pointer;
          width: 22px;
          height: 22px;
          vertical-align: middle;
          border-radius: 22px;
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
          color: #244159;
          max-width: 106px;
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
          display: inline-block;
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

.lockbody {
  overflow: hidden;
}
</style>
