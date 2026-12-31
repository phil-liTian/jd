<template>
  <div class="head">
    <div class="headmain">
      <div class="logo"><img src="@/assets/images/logo.png" alt="" @click="jumptohome" /></div>
      <div class="headmenu">
        <ul>
          <li v-for="(m, index) in menuList" :key="index" @click="jumpto(m)">{{ m.title }}</li>
        </ul>
        <searchdoc class="searchdoc" />
      </div>
      <div class="user"></div>
    </div>
    <div class="head-r">
      <el-button size="mini" @click="toworkbench">返回运营平台</el-button>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { getToken } from '@/utils/auth'
import searchdoc from '@/views/Doc/components/searchdoc.vue'
import config from '@/utils/config'

export default defineComponent({
  name: 'Head',
  components: { searchdoc },
  setup() {
    const router = useRouter()
    const menuList = [
      {
        title: '产品更新',
        type: '1',
        url: `/a/mdocs/Support/Detail?docType=1`,
      },
      {
        title: '使用说明',
        type: '2',
        url: `/a/mdocs/Support/Detail?docType=2`,
      },
      // {
      //   title: '运营指南',
      //   type: '3',
      //   url: `/a/mdocs/Support/Detail?docType=3`,
      // },
      {
        title: '常见问题',
        type: '4',
        url: `/a/mdocs/Support/Detail?docType=4`,
      },
      {
        title: 'API文档',
        type: '5',
        url: `/a/mdocs/Doc/Detail`,
      },
    ]
    const jumpto = (item: any) => {
      // if (item.type == 5) {
      //   router.push({ path: item.url, query: { docType: 5 } })
      // } else {
      //   window.location.href = item.url
      // }
      router.push({ path: item.url, query: { docType: item.type } })
    }
    const jumptohome = () => {
      router.push(`/a/mdocs/Doc/Home`)
    }
    const toworkbench = () => {
      location.href = `${config.baseUrl}`
    }

    return {
      menuList,
      jumpto,
      jumptohome,
      toworkbench,
    }
  },
})
</script>
<style lang="scss" scoped>
.head {
  width: 100%;
  min-width: 1000px;
  height: 72px;
  background: #fff;
  box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.06);
  position: relative;
  .headmain {
    width: 80%;
    max-width: 1000px;
    height: 100%;
    margin: 0 auto;
    display: flex;
    align-items: center;
    .logo {
      margin-right: 10px;
      img {
        height: 40px;
        cursor: pointer;
      }
    }
    .headmenu {
      flex: 1;
      display: flex;
      line-height: 32px;
      margin-left: 20px;
      ul {
        display: flex;
        li {
          color: #606266;
          font-size: 16px;
          margin: 0 15px;
          cursor: pointer;
          &:hover {
            color: #3388ff;
          }
        }
      }
      .searchdoc {
        width: 300px;
      }
    }
    .user {
    }
  }
  .head-r {
    position: absolute;
    right: 15px;
    top: 0;
    height: 100%;
    display: flex;
    align-items: center;
    .el-button {
      height: 32px;
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
      border-radius: 16px;
      font-size: 14px;
      color: #f3f7fe;
    }
  }
}
</style>
