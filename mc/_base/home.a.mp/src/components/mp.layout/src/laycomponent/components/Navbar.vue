<template>
  <div class="navbar">
    <div class="right-menu">
      <!-- 消息 -->
      <div class="inform-container right-menu-item hover-effect" v-if="appId == '5' && todoLength">
        <svg
          t="1596453257726"
          class="icon"
          viewBox="0 0 1024 1024"
          version="1.1"
          xmlns="http://www.w3.org/2000/svg"
          p-id="6878"
          xmlns:xlink="http://www.w3.org/1999/xlink"
          style="
            width: 1em;
            height: 1em;
            vertical-align: middle;
            fill: currentColor;
            overflow: hidden;
          "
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
        <span class="total-count">{{ todoLength > 99 ? "99+" : todoLength }}</span>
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
      <!-- <a class="service-container right-menu-item hover-effect" title="咨询客服" v-if="appId == '5'"
        :href="CustomerServiceUrl" target="_blank">
        <i class="iconfont icon-consulting"></i>
        <span class="message-service">咨询</span>
      </a> -->

      <!-- 帮助 -->
      <a
        class="service-container right-menu-item hover-effect"
        v-if="appId == '5' && isShowHelp && siteId != 0"
        @click="isShowHandle"
      >
        <i class="iconfont icon-question-circle"></i>
        <span class="message-service">帮助</span>
        <!-- <i class="iconfont icon-allow mg-l-5"></i> -->
      </a>

      <!-- 头像 -->
      <div
        class="avatar-container right-menu-item hover-effect"
        v-if="appId != '5' || (appId == '5' && isShowAvatar)"
      >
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
    <div :style="dObj" v-if="appId == '5' && isShowHelp && siteId != 0">
      <iframe
        :src="servicesrc"
        ref="iframewindowService"
        :style="sObj"
        @load="loadServiceHandle"
        name="publicpage"
      ></iframe>
    </div>
    <!-- <guide ref="guide" /> -->
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { formatImgUrl } from "../../utils/index.js";
import { previewImages } from "hevue-img-preview/v2";
// import guide from "./guide.vue";
export default {
  props: {
    mallName: {
      type: String,
      default: ""
    },
    isShowHelp: {
      type: Boolean,
      default: true
    },
    isShowAvatar: {
      type: Boolean,
      default: true
    }
  },
  components: {
    // guide
  },
  computed: {
    ...mapGetters(["env", "userInfo", "mallInfo", "mallToDoList", "appId", "mallId", "siteId"]),
    todoLength() {
      return this.mallToDoList.reduce((prev, item) => prev + item.Count, 0);
    },
    CustomerServiceUrl() {
      return this.$store.state.user.CustomerServiceUrl;
    },
    accountInfo() {
      return `//mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/a/pmsn/account/info/`;
      // return `//pmsn.mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/Account/Info/`;
    },
    password() {
      // return `//pmsn.mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/Account/Password/`;
      return `//mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/a/pmsn/account/password/`;
    },
    signout() {
      return `//passport.mp${
        this.env === "test" ? "-t" : ""
      }.mallcoo.cn/LoginOut?callbackUrl=https://mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/
`;
    }
  },
  data() {
    return {
      topTips: false,
      servicesrc: "",
      isShowDiv: false,
      sObj: {
        width: "100%",
        height: window.innerHeight + "px",
        border: 0,
        overflowY: "scroll"
      },
      dObj: {
        position: "fixed",
        right: "0px",
        top: "0px",
        width: "0px"
      },
      dbody: document.getElementsByTagName("body")[0],
      aichatUrl: ""
    };
  },
  created() {
    this.servicesrc = `${process.env.VUE_APP_BASE_SERVICE}?mallID=${this.mallId}&v=${Date.now()}`;
    this.aichatUrl = `${process.env.VUE_APP_ROOT}a/aichat/index?mallId=${
      this.mallId
    }&v=${Date.now()}&appCode=3`;
    const photo = this.userInfo.Avatar;
    this.userInfo.Avatar = photo && formatImgUrl(photo, 30, 30);
  },
  mounted() {
    this.getServiceMessage();
    window.onresize = () => {
      this.sObj.height = window.innerHeight + "px";
    };
    let $autoboots = document.querySelector(".nav_autoboots");
    let unAbleArray = [11391];
    console.log(unAbleArray.includes(this.mallId));
    if (this.appId !== "5" || unAbleArray.includes(this.mallId)) {
      return;
    }
    function loadScript(url, callback) {
      // const script = document.createElement("script");
      // script.src = url;
      // script.async = true; // 异步加载（默认行为）
      // script.onload = function() {
      //   callback(null, script);
      // };
      // script.onerror = function() {
      //   callback(new Error(`无法加载脚本: ${url}`), script);
      // };
      // Promise.resolve(() => {
      //   callback(null);
      // });
      // document.head.appendChild(script);
      callback();
    }

    loadScript("https://storage.jd.com/taro/aigc-ui/1.0.19/aigcjdfe-autobots-full.umd.js", err => {
      if (err) {
        console.error(err);
      } else {
        function getElement(id) {
          return document.getElementById(id);
        }
        $autoboots.style.display = "block";

        // 处理元素的定位和拖拽
        function updatePosition() {
          const viewportHeight = window.innerHeight;
          const viewportWidth = window.innerWidth;

          // 更新按钮元素位置
          const btnElement = getElement("nav_autoboots_btn1");
          const btnHeight = btnElement.offsetHeight;
          btnElement.style.top = viewportHeight - btnHeight - 20 + "px";
          // 更新聊天框元素位置
          const frameElement = getElement("nav_autoboots_frame");
          if (frameElement.style.display !== "none") {
            const frameWidth = frameElement.offsetWidth;
            frameElement.style.left = viewportWidth - frameWidth - 18 + "px";
            frameElement.style.top = "64px";
          }
        }

        // 按钮拖拽功能
        (function() {
          const btn = getElement("nav_autoboots_btn1");
          let isDragging = false;
          let startY, startTop;
          let startTime, endTime;

          function startDragging(e) {
            isDragging = true;
            startY = e.clientY;
            startTop = btn.offsetTop;
            startTime = new Date().getTime();
            e.preventDefault();
          }

          function drag(e) {
            if (!isDragging) return;
            const dy = e.clientY - startY;
            let newTop = startTop + dy;

            // 限制只能上下拖动
            const maxTop = window.innerHeight - btn.offsetHeight - 20;
            newTop = Math.max(20, Math.min(maxTop, newTop));

            btn.style.top = newTop + "px";
          }

          function stopDragging(e) {
            if (isDragging) {
              endTime = new Date().getTime();
              const dragDuration = endTime - startTime;
              const dragDistance = Math.abs(e.clientY - startY);

              // 如果拖动时间小于200毫秒且拖动距离小于5像素，则认为是点击
              if (dragDuration < 200 && dragDistance < 5) {
                toggleChatBubble();
              }
            }
            isDragging = false;
          }

          btn.addEventListener("mousedown", startDragging);
          document.addEventListener("mousemove", drag);
          document.addEventListener("mouseup", stopDragging);

          window.addEventListener("resize", updatePosition);
        })();

        // 切换聊天窗口显示/隐藏
        function toggleChatBubble() {
          const frame = getElement("nav_autoboots_frame");
          if (frame.style.display === "none") {
            frame.style.display = "block";
            frame.style.top = "64px";
            // 渲染AI聊天
            // window["autobots-full"].renderAiChat(
            //   {
            //     agentId: "16471",
            //     token: "e15b3fa7735a46b6beea4c99de257059",
            //     customHost: "https://mp.mallcoo.cn/api/docs",
            //     extParams: {
            //       isShowFileUpload: false, // 是否支持文件上传
            //       isShowQuestion: false
            //     }
            //   },
            //   "nav_autoboots_body"
            // );
            updatePosition(); // 更新位置

            // 设置mxgStatus为block
            setCookie("mxgStatus", "block", 30); // 有效期30天
            console.log("已设置mxgStatus为block");
          } else {
            frame.style.display = "none";
            // 设置mxgStatus为none
            setCookie("mxgStatus", "none", 30); // 有效期30天
            console.log("已设置mxgStatus为none");
          }
        }

        getElement("nav_autoboots_btn2").addEventListener("click", function() {
          toggleChatBubble();
        });
        // 在窗口大小变化时更新位置
        window.addEventListener("resize", updatePosition);

        // 聊天框拖拽功能
        const frame = getElement("nav_autoboots_frame");
        const header = frame.querySelector(".ai-chat-bubble-header");
        let isDragging = false;
        let startX, startY, startLeft, startTop;

        function startDragging(e) {
          isDragging = true;
          startX = e.clientX;
          startY = e.clientY;
          startLeft = frame.offsetLeft;
          startTop = frame.offsetTop;
          e.preventDefault();
        }

        function drag(e) {
          if (!isDragging) return;
          const dx = e.clientX - startX;
          const dy = e.clientY - startY;

          // 计算新位置
          let newLeft = startLeft + dx;
          let newTop = startTop + dy;

          // 获取窗口尺寸和元素尺寸
          const windowWidth = window.innerWidth;
          const windowHeight = window.innerHeight;
          const frameWidth = frame.offsetWidth;
          const frameHeight = frame.offsetHeight;

          // 限制边界
          newLeft = Math.max(0, Math.min(windowWidth - frameWidth, newLeft));
          newTop = Math.max(0, Math.min(windowHeight - frameHeight, newTop));

          // 应用新位置
          frame.style.left = newLeft + "px";
          frame.style.top = newTop + "px";
        }

        function stopDragging() {
          isDragging = false;
        }
        // 设置Cookie的函数
        function setCookie(name, value, days) {
          let expires = "";
          if (days) {
            const date = new Date();
            date.setTime(date.getTime() + days * 24 * 60 * 60 * 1000);
            expires = "; expires=" + date.toUTCString();
          }
          document.cookie =
            name + "=" + encodeURIComponent(value) + expires + "; path=/; domain=.mallcoo.cn";
        }
        function checkMxgStatus() {
          // 使用正则表达式获取mxgStatus
          const match = document.cookie.match(/(?:^|; )mxgStatus=([^;]*)/);
          const mxgStatus = match ? decodeURIComponent(match[1]) : null;

          if (mxgStatus === "block" && typeof toggleChatBubble === "function") {
            toggleChatBubble();
            console.log("检测到mxgStatus=block，已执行toggleChatBubble");
          }
        }
        // 检查猫小哥的上次状态
        checkMxgStatus();
        header.addEventListener("mousedown", startDragging);
        document.addEventListener("mousemove", drag);
        document.addEventListener("mouseup", stopDragging);

        document
          .querySelector(".ai-chat-bubble-header-close")
          .addEventListener("click", function() {
            toggleChatBubble();
          });
      }
    });
    this.showElementOncePerDay("nav_tips_id");
    // 使用正则表达式获取mxgStatus
    const match = document.cookie.match(/(?:^|; )mxgStatus=([^;]*)/);
    const mxgStatus = match ? decodeURIComponent(match[1]) : null;

    if (mxgStatus != "block") {
      // this.$refs["guide"].startGuide();
    }
  },
  methods: {
    getServiceMessage() {
      const that = this;
      window.addEventListener("message", e => {
        let { type, fromSource } = e.data;
        if (type == "mp-servicemessage") {
          let { isShow } = fromSource || {};
          if (!isShow) {
            setTimeout(() => {
              that.isShowDiv = false;
              that.dbody.classList.remove("lockbody");
              that.dObj.width = "0px";
            }, 500);
          }
        } else if (type == "mp-showImage") {
          // this.previewImages(e.data.url);
        }
      });
    },
    previewImages(url) {
      if (!url) return;
      previewImages(url);
    },
    showElementOncePerDay(elementId) {
      // 获取元素
      const element = document.getElementById(elementId);
      if (!element) return;

      // 生成今天的日期键
      const today = new Date().toDateString();
      const storageKey = `elementShown_${elementId}_${today}`;

      // 检查今天是否已经展示过
      const alreadyShown = localStorage.getItem(storageKey);

      if (!alreadyShown) {
        // 显示元素
        element.style.display = "block";

        // 标记为今天已展示
        localStorage.setItem(storageKey, "true");

        // 可选：设置过期时间（24小时后自动清理）
        setTimeout(() => {
          localStorage.removeItem(storageKey);
        }, 24 * 60 * 60 * 1000);
      } else {
        // 今天已经展示过，隐藏元素
        element.style.display = "none";
      }
    },
    isShowHandle() {
      this.postMessage({
        isShow: true
      });
      this.isShowDiv = true;
      this.dObj.width = "545px";
      this.dbody.classList.add("lockbody");
    },
    postMessage(data) {
      this.$refs.iframewindowService.contentWindow.postMessage(
        {
          type: "mp-pagedocmessage",
          fromSource: data
        },
        "*"
      );
    },
    loadServiceHandle(e) {
      const PageUrl = location.href.split("?")[0];
      const CustomerServiceUrl = this.CustomerServiceUrl;
      e.target.contentWindow.postMessage(
        {
          type: "mp-pagedocmessage",
          fromSource: { CustomerServiceUrl, PageUrl }
        },
        "*"
      );
    }
  }
};
</script>

<style lang="scss" scoped>
@import "../../styles/mixin.scss";
.ai-chat-bubble-header-close {
  position: absolute;
  right: -175px;
  top: 0;
  width: 50px;
  height: 100%;
  cursor: pointer;
}
.navbar {
  display: flex;
  height: 60px;
  margin-left: 55px;
  position: relative;
  background: #fff;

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
            content: "";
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

#nav_autoboots_frame {
  position: fixed;
  width: 400px;
  top: 64px;
  height: calc(100vh - 100px);
  display: none;
  z-index: 10000;
}

#nav_autoboots_body {
  height: calc(100%);
  overflow: hidden;
  border: 0.5px solid #e4e7ed;
  box-shadow: 0 3px 6px -4px rgba(0, 0, 0, 0.06), 0 6px 16px 0 rgba(0, 0, 0, 0.05),
    0 9px 28px 8px rgba(0, 0, 0, 0.06);
  border-radius: 16px;
  > iframe {
    width: 100%;
    height: 100%;
  }
}

.ai-chat-bubble-header {
  cursor: move;
  position: absolute;
  left: 50%;
  top: 0;
  width: 50px;
  height: 50px;
  transform: translateX(-50%);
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
  width: 60px;
  height: 60px;
  right: 5px;
  bottom: 20px;
  user-select: none;
  z-index: 1000;
  cursor: pointer;
  > img {
    width: 100%;
    height: 100%;
  }
  .nav_img_btn_pos {
    width: 60px;
    height: 60px;
    position: absolute;
    left: 50%;
    top: 32px;
    transform: translateX(-50%);
    // background: red;
    // border: 1px solid red;
  }
  .top_tips {
    position: absolute;
    top: -15px;
    left: 50%;
    transform: translateX(-50%);
    background: rgba(0, 0, 0, 0.75);
    // padding: 10px 15px; /* 10px->20px, 10px->10px */
    border-radius: 5px; /* 8px->16px */
    font-family: PingFangSC-Regular;
    font-size: 14px;
    color: #ffffff;
    text-align: center;
    // line-height: 41.25px;
    padding: 10px;
    &::before {
      position: absolute;
      bottom: -5px; /* 10px->10px */
      left: 50%;
      content: "";
      width: 0;
      height: 0;
      border-style: solid;
      display: block;
      transform: translateX(-50%);
      border-width: 5px 5px 0 5px; /* 6px->10px */
      border-color: rgba(0, 0, 0, 0.75) transparent transparent transparent;
    }
  }
  .nav_tips {
    width: 225px;
    height: 105px;
    position: absolute;
    right: 35px;
    top: 65%;
    transform: translateY(-50%);
  }
}
</style>
