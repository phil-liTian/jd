<template>
  <div class="navbar">
    <!-- <hamburger :is-active="sidebar.opened" class="hamburger-container" @toggleClick="toggleSideBar" /> -->
    <div class="firstNav">
      <ul>
        <li v-for="(item, index) in firstNav" :key="index" :class="siteId === index ? 'active' : ''">
          <a :href="item.Url"
            ><span>{{ item.Title }}</span></a
          >
        </li>
      </ul>
    </div>
    <div class="right-menu">
      <!-- 咨询留言 -->
      <div class="service-container right-menu-item hover-effect" title="咨询客服" v-if="appId === '5'">
        <svg
          t="1591341495258"
          class="icon"
          style="width: 1em; height: 1em;vertical-align: middle;fill: currentColor;overflow: hidden;"
          viewBox="0 0 1024 1024"
          version="1.1"
          xmlns="http://www.w3.org/2000/svg"
          p-id="6653"
          data-spm-anchor-id="a313x.7781069.0.i8"
        >
          <path
            d="M512 127.9c51.9 0 102.2 10.1 149.5 30.2 45.7 19.3 86.8 47 122.1 82.3s63 76.4 82.3 122.1c20 47.3 30.2 97.6 30.2 149.5S886 614.2 865.9 661.5c-19.3 45.7-47 86.8-82.3 122.1s-76.4 63-122.1 82.3c-47.3 20-97.6 30.2-149.5 30.2S409.8 886 362.5 865.9c-45.7-19.3-86.8-47-122.1-82.3s-63-76.4-82.3-122.1c-20-47.3-30.2-97.6-30.2-149.5s10.1-102.2 30.2-149.5c19.3-45.7 47-86.8 82.3-122.1s76.4-63 122.1-82.3c47.3-20 97.6-30.2 149.5-30.2m0-64C264.5 63.9 63.9 264.5 63.9 512S264.5 960.1 512 960.1 960.1 759.5 960.1 512 759.5 63.9 512 63.9z"
            fill=""
            p-id="6654"
          ></path>
          <path
            d="M480 736h64v64h-64zM476.9 686.3c-0.3-9.3-0.4-42.2-0.4-46.8 0-27.3 3.9-50.8 11.6-70.6 5.7-14.9 14.8-30 27.4-45.1 9.3-11.1 25.9-27.2 50-48.4 24-21.2 39.7-38.1 46.9-50.7s10.8-26.4 10.8-41.3c0-27-10.5-50.7-31.6-71.2-21.1-20.4-46.9-30.7-77.5-30.7-29.6 0-54.3 9.3-74.1 27.8-19.8 18.5-32.8 47.4-39 86.8l-71.4-8.5c6.4-52.7 25.5-93.1 57.3-121.1s73.7-42 125.9-42c55.3 0 99.4 15 132.3 45.1 32.9 30.1 49.4 66.5 49.4 109.2 0 24.7-5.8 47.4-17.4 68.3s-34.2 46.2-67.9 76c-22.6 20.1-37.4 34.8-44.4 44.4-6.9 9.5-12.1 20.4-15.4 32.8-3.3 12.3-5.3 58.4-5.8 86.2h-66.7v-0.2z"
            fill=""
            p-id="6655"
          ></path>
        </svg>
      </div>

      <!-- 通知 -->
      <div class="inform-container right-menu-item hover-effect" v-if="appId === '5'">
        <svg
          t="1591338165627"
          class="icon"
          style="width: 1em; height: 1em;vertical-align: middle;fill: currentColor;overflow: hidden;"
          viewBox="0 0 1024 1024"
          version="1.1"
          xmlns="http://www.w3.org/2000/svg"
          p-id="4085"
          data-spm-anchor-id="a313x.7781069.0.i0"
        >
          <path
            d="M215.08 806l60.84-106.43c2.7-4.58 4.19-9.97 4.19-15.36v-287.9c0-104.58 98.64-221.53 230.75-221.53s230.87 116.94 230.87 221.53v287.9c0 5.39 1.44 10.78 4.07 15.36L806.7 806H215.08z m295.78 122.43c-39.64 0-72.75-25.3-85.64-60.44H596.5c-12.89 35.14-45.94 60.44-85.64 60.44m0-833.96c11.23 0 20.31 8.48 26.14 21.13-8.65-0.86-17.06-2.88-26.14-2.88-9.08 0-17.49 2.01-26.16 2.88 5.85-12.65 14.91-21.13 26.16-21.13m372.75 720.42l-79.4-138.79V396.32c0-107.2-81.08-223.23-199.32-265.72-5.75-56.82-43.95-98.23-94.02-98.23-49.99 0-88.34 41.42-94.04 98.23C298.69 173.1 217.6 289.13 217.6 396.32V676.1l-83.26 145.57c-5.56 9.63-5.41 21.41 0.12 30.97 5.56 9.56 15.86 15.36 26.97 15.36H359.6c14.54 69.87 76.82 122.5 151.27 122.5 74.52 0 136.78-52.63 151.27-122.5h199.58c17.27 0 31.24-13.8 31.24-30.95 0-8.73-3.53-16.58-9.35-22.16"
            p-id="4086"
          ></path>
        </svg>
        <span class="point"></span>
        <div class="pop">
          <header>待处理事项</header>
          <div class="list">
            <ul>
              <li v-for="(item, index) in mallToDoList" :key="index">
                <a :href="item.Url"
                  ><label>{{ item.Name }}</label
                  ><em class="peading-tag">{{ item.Count }}</em></a
                >
              </li>
            </ul>
          </div>
        </div>
      </div>

      <!-- 头像 -->
      <div class="avatar-container right-menu-item hover-effect">
        <div class="avatar-wrapper">
          <img src="@/assets/avatar.png" class="user-avatar" />
        </div>
        <div class="pop">
          <div class="item1">
            <div class="mallname">{{ mallInfo.MallName }}</div>
            <div class="username">{{ name }}</div>
          </div>
          <div class="item2">
            <ul>
              <li><a :href="accountInfo">个人信息</a></li>
              <li><a :href="password">修改密码</a></li>
            </ul>
          </div>
          <div class="sign-out">
            <a :href="signout">退出登录</a>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from 'vuex'
import Hamburger from '@/components/Hamburger'

export default {
  data() {
    return {
      firstNav: [],
    }
  },
  components: {
    Hamburger,
  },
  created() {
    this.env = this.$store.state.settings.env
    if (this.$store.state.user.appId == '5') {
      this.firstNav = this.$store.state.user.menus[this.$store.state.user.appId]
    } else {
      this.firstNav = []
    }
  },
  computed: {
    ...mapGetters(['sidebar', 'name', 'mallInfo', 'mallToDoList', 'appId', 'siteId']),
    accountInfo() {
      return `//pmsn.mp${this.env === 'test' ? '-t' : ''}.mallcoo.cn/Account/Info/`
    },
    password() {
      return `//pmsn.mp${this.env === 'test' ? '-t' : ''}.mallcoo.cn/Account/Password/`
    },
    signout() {
      return `//passport.mp${this.env === 'test' ? '-t' : ''}.mallcoo.cn/LoginOut?callbackUrl=http://mp${this.env === 'test' ? '-t' : ''}.mallcoo.cn/`
    },
  },
  watch: {
    $route() {
      if (this.$store.state.user.appId == '5') {
        this.firstNav = this.$store.state.user.menus[this.$store.state.user.appId]
      } else {
        this.firstNav = []
      }
      // to , from 分别表示从哪跳转到哪，都是一个对象
      // to.path  ( 表示的是要跳转到的路由的地址 eg: /home );
    },
  },
  methods: {
    toggleSideBar() {
      this.$store.dispatch('app/toggleSideBar')
    },
    async logout() {
      await this.$store.dispatch('user/logout')
      this.$router.push(`/mp/login?redirect=${this.$route.fullPath}`)
    },
  },
}
</script>

<style lang="scss" scoped>
@import '@/styles/mixin';
.navbar {
  height: 50px;
  position: relative;
  background: #0085d7;
  // box-shadow: 0 1px 4px 0px rgba(0, 0, 0, 0.16);
  min-width: 1020px;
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
    line-height: 50px;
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
        color: #fff;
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
          color: #fff;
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
      line-height: 50px;
      color: #fff;
      &:hover {
        color: #fff;
      }
    }

    // 通知红点
    .inform-container {
      line-height: 50px;
      &:hover {
        color: #fff;
      }
      position: relative;
      color: #fff;
      .point {
        position: absolute;
        top: 16px;
        right: 10px;
        width: 4px;
        height: 4px;
        border-radius: 2px;
        background: rgb(255, 106, 0);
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
        header {
          background: #f4f4f4;
          padding-left: 12px;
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
          .peading-tag {
            float: right;
            font-style: normal;
            height: 18px;
            line-height: 18px;
            margin: 20px 10px 0 0;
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

        .item1 {
          border-bottom: 1px solid #eee;
          line-height: 40px;
          .mallname {
            background: #f4f4f4;
            padding-left: 12px;
          }
          .username {
            padding-left: 12px;
          }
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
      &:hover .pop {
        visibility: visible;
        opacity: 1;
      }
    }
  }
}
</style>
