<template>
  <div class="header">
    <!-- <div class="logo"><img src="../assets/images/logo.png" alt="" /></div>
    <div class="head-right">
      <ul class="dis_flex">
        <li class="user ">
          <el-dropdown trigger="click">
            <div class="el-dropdown-link dis_flex">
              <span v-if="userInfo != null">{{ userInfo.name }}</span>
              <i class="el-icon-arrow-down"></i>
            </div>
            <el-dropdown-menu slot="dropdown" class="thmemBottomMenu">
              <el-dropdown-item><a :href="changepwd">修改密码</a></el-dropdown-item>
              <el-dropdown-item @click.native="signout"><a>退出</a></el-dropdown-item>
            </el-dropdown-menu>
          </el-dropdown>
        </li>
      </ul>
    </div> -->
  </div>
</template>

<script>
import BI_config from '@/utils/config'
import { removeToken } from '@/utils/auth'
import { mapState } from 'vuex'
// import InitUserly from '@/plugin/userly.js'
export default {
  data() {
    return {
      changepwd: BI_config.changePwd,
    }
  },
  computed: {
    ...mapState({
      userInfo: state => state.userInfo,
    }),
  },
  created() {
    //路由权限 没权限跳转404
    const metapoint = this.$route.meta && this.$route.meta.points
    if (metapoint) {
      if (!this.$commJs._point(metapoint)) {
        this.$router.push({ path: `${BI_config.manageProxy}/404` })
      }
    }
    let projectID = this.$route.params.projectID
    if (projectID && !this.userInfo.isSuperAdmin) {
      if (projectID == 1) {
        this.$router.push({ path: `${BI_config.manageProxy}/404` })
        return
      }
      if (!this.userInfo.projectIDs.some(x => x == -1 || x == projectID)) {
        this.$router.push({ path: `${BI_config.manageProxy}/404` })
        return
      }
    }
  },
  methods: {
    signout() {
      // removeToken()
      // location.reload()
      location.href = `${BI_config.mpUrl}/a/passport/logout?callbackUrl=${BI_config.mpUrl}`
    },
  },
  mounted() {
    const user = this.userInfo
    // if (user) {
    //   InitUserly({ mallId: '', visitorId: user.id, userName: user.name, userType: user.userType, mallName: '' })
    // }
  },
}
</script>

<style lang="scss" scoped>
.header {
  .logo {
    float: left;
    width: 240px;
    height: 100%;
    background: #409fff;
    display: flex;
    align-items: center;
    justify-content: center;
    img {
      height: 30px;
    }
  }
  .head-right {
    float: right;
    margin-right: 20px;
    height: 60px;
    display: flex;
    align-items: center;
    .el-dropdown {
      .el-dropdown-link {
        cursor: pointer;
      }
      > span {
        display: inline-block;
        height: 62px;
        padding: 0 15px;
        cursor: pointer;
        // &:hover {
        //   background: #b6c2cd;
        // }
        > h4 {
          float: left;
          font-weight: normal;
          color: #fff;
          line-height: 60px;
          margin-right: 10px;
        }
        img {
          border-radius: 50%;
          margin-top: 15px;
          vertical-align: middle;
        }
      }
    }
  }
}
.thmemBottomMenu {
  li {
    a {
      color: #333;
    }
  }
}
</style>
