<template>
  <div class="navbar">
    <div class="right-menu">
      <Thins :propOptions="propOptions" :userInfo="userInfo" v-if="sysInfo.sysMenuType == 2 && todoLength" />
      <!-- 消息 -->
      <div class="inform-container right-menu-item hover-effect" v-if="sysInfo.sysMenuType == 2 && todoLength">
        <svg t="1596453257726" class="icon" viewBox="0 0 1024 1024" version="1.1" xmlns="http://www.w3.org/2000/svg"
          p-id="6878" xmlns:xlink="http://www.w3.org/1999/xlink" style="
            width: 1em;
            height: 1em;
            vertical-align: middle;
            fill: currentColor;
            overflow: hidden;
          ">
          <path
            d="M124.8 940.8c-12.8 0-25.6-9.6-32-22.4s-3.2-28.8 6.4-38.4c22.4-22.4 44.8-57.6 60.8-86.4-83.2-80-131.2-179.2-131.2-288 3.2-230.4 217.6-422.4 483.2-422.4s480 188.8 480 422.4-214.4 422.4-480 422.4c-54.4 0-108.8-9.6-163.2-25.6-57.6 16-156.8 38.4-224 38.4zM512 153.6c-227.2 0-409.6 156.8-409.6 352 0 96 44.8 185.6 128 252.8 12.8 9.6 16 28.8 9.6 44.8-9.6 16-22.4 38.4-35.2 57.6 54.4-9.6 112-22.4 137.6-28.8 6.4-3.2 12.8 0 19.2 0 48 16 99.2 25.6 150.4 25.6 227.2 0 409.6-156.8 409.6-352s-182.4-352-409.6-352z"
            p-id="6879" />
          <path
            d="M288 569.6c-32 0-57.6-25.6-57.6-57.6s25.6-57.6 57.6-57.6 57.6 25.6 57.6 57.6-22.4 57.6-57.6 57.6zM512 569.6c-32 0-57.6-25.6-57.6-57.6s25.6-57.6 57.6-57.6 57.6 25.6 57.6 57.6-25.6 57.6-57.6 57.6zM736 569.6c-32 0-57.6-25.6-57.6-57.6s25.6-57.6 57.6-57.6 57.6 25.6 57.6 57.6-25.6 57.6-57.6 57.6z"
            p-id="6880" />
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

      <!-- 咨询 -->
      <a class="service-container right-menu-item hover-effect" title="咨询客服" v-if="sysInfo.sysMenuType == 2 && !isSaas"
        :href="CustomerServiceUrl" target="_blank">
        <i class="iconfont icon-consulting"></i>
        <span class="message-service">咨询</span>
      </a>

      <!-- 帮助 -->
      <a class="service-container right-menu-item hover-effect"
        v-if="sysInfo.sysMenuType == 2 && isShowHelp && pathname != homeUrl && !isSaas" @click="isShowHandle">
        <i class="iconfont icon-question-circle"></i>
        <span class="message-service">帮助</span>
        <!-- <i class="iconfont icon-allow mg-l-5"></i> -->
      </a>

      <!-- 头像 -->
      <div class="avatar-container right-menu-item hover-effect"
        v-if="sysInfo.sysMenuType != '2' || (sysInfo.sysMenuType == 2 && isShowAvatar)">
        <div class="avatar-wrapper">
          <img :src="userInfo.Avatar" class="user-avatar" v-if="userInfo.Avatar" />
          <img src="@/assets/avatar.png" class="user-avatar" v-else />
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
          <div class="sign-out">
            <a :href="signout">退出登录</a>
          </div>
        </div>
      </div>
    </div>
    <div :style="dObj" v-if="sysInfo.sysMenuType == 2 && isShowHelp && pathname != homeUrl">
      <iframe :src="servicesrc" ref="iframewindowService" :style="sObj" @load="loadServiceHandle"
        name="publicpage"></iframe>
    </div>
  </div>
</template>

<script>
import { mapGetters } from 'vuex'
import { formatImgUrl } from '../../utils/index.js'
import Thins from './thins.vue'
import $store from '../../store/index'
export default {
  props: {
    mallName: {
      type: String,
      default: '',
    },
    isShowHelp: {
      type: Boolean,
      default: true,
    },
    homeUrl: {
      type: String,
      default: '/a/home/mall/index',
    },
    isShowAvatar: {
      type: Boolean,
      default: true,
    },
    propOptions: {
      type: Object,
      default: {},
    },
    isShowThins: {
      type: Boolean,
      default: true,
    },
  },
  components: {
    Thins
  },
  computed: {
    userInfo () {
      return $store.getters.userInfo
    },
    mallInfo () {
      return $store.getters.mallInfo
    },
    mallToDoList () {
      return $store.getters.mallToDoList
    },
    appId () {
      return $store.getters.appId
    },
    isSaas () {
      return $store.getters.isSaas
    },
    mallId () {
      return $store.getters.mallId
    },
    sysInfo () {
      return $store.getters.sysInfo
    },
    siteId () {
      return $store.getters.siteId
    },
    // ...mapGetters([
    //   'env',
    //   'userInfo',
    //   'mallInfo',
    //   'mallToDoList',
    //   'appId',
    //   'mallId',
    //   'sysInfo',
    //   'siteId',
    // ]),
    todoLength () {
      return this.mallToDoList.reduce((prev, item) => prev + item.Count, 0)
    },
    CustomerServiceUrl () {
      return $store.state.user.CustomerServiceUrl
    },
    accountInfo () {
      return `${this.propOptions.baseUrl}a/pmsn/account/info`
    },
    password () {
      return `${this.propOptions.baseUrl}a/pmsn/account/editpwd`
    },
    signout () {
      return `${this.propOptions.signoutUrl}?callbackUrl=${location.href}`
    },
  },
  data () {
    return {
      servicesrc: '',
      isShowDiv: false,
      sObj: {
        width: '100%',
        height: window.innerHeight + 'px',
        border: 0,
        overflowY: 'scroll',
      },
      dObj: {
        position: 'fixed',
        right: '0px',
        top: '0px',
        width: '0px',
      },
      pathname: location.pathname,
      dbody: document.getElementsByTagName('body')[0],
    }
  },
  created () {
    this.servicesrc = `${this.propOptions.handleUrl}?mallID=${this.mallId
      }&v=${Date.now()}`
    const photo = this.userInfo.Avatar
    const imgPath = this.propOptions.imgPath
    this.userInfo.Avatar = photo && formatImgUrl(imgPath, photo, 30, 30)
  },
  mounted () {
    this.getServiceMessage()
    window.onresize = () => {
      this.sObj.height = window.innerHeight + 'px'
    }
  },
  methods: {
    getServiceMessage () {
      const that = this
      window.addEventListener('message', (e) => {
        let { type, fromSource } = e.data
        if (type == 'mp-servicemessage') {
          let { isShow } = fromSource || {}
          if (!isShow) {
            setTimeout(() => {
              that.isShowDiv = false
              that.dbody.classList.remove('lockbody')
              that.dObj.width = '0px'
            }, 500)
          }
        }
      })
    },
    isShowHandle () {
      this.postMessage({
        isShow: true,
      })
      this.isShowDiv = true
      this.dObj.width = '545px'
      this.dbody.classList.add('lockbody')
    },
    postMessage (data) {
      this.$refs.iframewindowService.contentWindow.postMessage(
        {
          type: 'mp-pagedocmessage',
          fromSource: data,
        },
        '*'
      )
    },
    loadServiceHandle (e) {
      const PageUrl = location.href.split('?')[0]
      const CustomerServiceUrl = this.CustomerServiceUrl
      e.target.contentWindow.postMessage(
        {
          type: 'mp-pagedocmessage',
          fromSource: { CustomerServiceUrl, PageUrl },
        },
        '*'
      )
    },
  },
}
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
        line-height: 60px;

        .user-avatar {
          cursor: pointer;
          width: 30px;
          height: 30px;
          vertical-align: middle;
          border-radius: 15px;
        }

        .el-icon-caret-bottom {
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
</style>
