<template>
  <div class="navbar">
    <hamburger
      id="hamburger-container"
      :is-active="sidebar.opened"
      class="hamburger-container"
      @toggleClick="toggleSideBar"
    />
    <div class="title">宜家荟聚租户业绩分析平台</div>
    <div class="right-menu">
      <div class="dataDownLoad">
        <i class="el-icon-download"></i>
        <router-link to="/baseset/downloadcenter">下载中心</router-link>
      </div>
      <el-dropdown :hide-on-click="false" class="user-info" trigger="click">
        <span class="el-dropdown-link">
          {{userName}}
          <i class="el-icon-arrow-down el-icon--right"></i>
        </span>
        <el-dropdown-menu slot="dropdown">
          <a :href="info">
            <el-dropdown-item>设置</el-dropdown-item>
          </a>
          <a :href="exit">
            <el-dropdown-item divided>退出</el-dropdown-item>
          </a>
        </el-dropdown-menu>
      </el-dropdown>
    </div>
  </div>
</template>

<script>
import { mapGetters } from 'vuex'
import Hamburger from '@/components/Hamburger'
import { userInfo } from '@/api/mall'
import { hostname } from 'os';

export default {
  data() {
    return {
      info: 'https://pmsn.mp.mallcoo.cn/Account/Info/',
      exit: 'https://passport.mp.mallcoo.cn/LoginOut?callbackUrl=http://mp.mallcoo.cn/',
      userName: '',
    }
  },
  components: { Hamburger },
  computed: {
    ...mapGetters(['sidebar']),
  },
  methods: {
    toggleSideBar() {
      this.$store.dispatch('app/toggleSideBar')
    },
    async load() {
      if (hostname().indexOf("mp-t.mallcoo.cn") > 0) {
        this.info = 'https://pmsn.mp-t.mallcoo.cn/Account/Info/';
        this.exit = 'https://passport.mp-t.mallcoo.cn/LoginOut?callbackUrl=http://mp-t.mallcoo.cn/';
      }
      let res = await userInfo();
      this.userName = res.d.UserName;
    }
  },
  mounted() {
    this.load();
  },
}
</script>

<style lang="scss" scoped>
.navbar {
  height: 50px;
  overflow: hidden;
  position: relative;
  background: #fff;
  box-shadow: 0 1px 4px rgba(0, 21, 41, 0.08);
  padding-right: 15px;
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
  .title {
    float: left;
    font-size: 20px;
    line-height: 50px;
    margin-left: 8px;
  }
  .right-menu {
    float: right;
    font-size: 14px;
    height: 100%;
    line-height: 50px;

    &:focus {
      outline: none;
    }

    .dataDownLoad {
      float: left;
      margin-right: 20px;
      a {
        color: #333;
      }
    }
    .user-info {
      color: #333;
    }
  }
}
</style>
