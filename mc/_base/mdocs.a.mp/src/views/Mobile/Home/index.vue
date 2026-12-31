<template>
  <div class="Home">
    <div class="head">
      <div class="left">
        <img src="@/assets/images/logo.png" alt="" />
      </div>
      <el-button v-if="!hasToken" size="mini" @click="signIn">立即登录</el-button>
      <span v-if="hasToken && userInfo">{{ userInfo.Name }}</span>
    </div>
    <bannercom class="banner" />
    <noticecom class="notice" />
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, toRefs } from 'vue'
import { useStore } from 'vuex'
import bannercom from './bannercom.vue'
import noticecom from './noticecom.vue'
import config from '@/utils/config'
import { getToken, removeToken } from '@/utils/auth'
import { GetUserInfo } from '@/api/auth'

export default defineComponent({
  name: 'Home',
  components: { bannercom, noticecom },
  setup(props, context) {
    const store = useStore()
    let state = reactive({
      hasToken: getToken(),
      userInfo: {} as any,
    })
    state.userInfo = store.state.user.userInfo
    const init = async () => {
      if (state.hasToken && !state.userInfo.Name) {
        const userref: any = await GetUserInfo()
        const userdata = (userref && userref.d) || {}
        store.commit('user/SET_USER', userdata)
        state.userInfo = userdata
      }
    }
    init()
    const signIn = () => {
      location.href = `${config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
    }
    return {
      ...toRefs(state),
      signIn,
    }
  },
})
</script>
<style lang="scss" scoped>
.Home {
  padding-top: 10px;
  .head {
    margin: 0 10px 15px;
    display: flex;
    align-items: center;
    .left {
      flex: 1;
      img {
        width: 40%;
      }
    }
    .el-button {
      height: 32px;
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
      border-radius: 16px;
      font-size: 14px;
      color: #f3f7fe;
    }
  }
  .banner {
    width: calc(100% - 20px);
    margin: 0 10px 15px;
  }
  .notice {
    width: calc(100% - 50px);
    margin: 0 25px;
    background: #fff;
    border-radius: 12px;
  }
}
</style>
