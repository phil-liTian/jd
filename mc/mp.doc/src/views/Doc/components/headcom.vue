<template>
  <div class="head">
    <div class="headmain">
      <div class="logo">
        <img src="@/assets/images/logo.png" alt="" @click="jumptohome" />
        <searchdoc />
      </div>
      <div class="headmenu">
        <ul>
          <li v-for="(m, index) in menuList" :class="{ active: m.type == docType }" @click="jumpto(m)" :key="index">{{ m.title }}</li>
        </ul>
      </div>
      <div class="head-r">
        <el-button size="mini" @click="toworkbench">返回运营平台</el-button>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import searchdoc from './searchdoc.vue'
import config from '@/utils/config'

export default defineComponent({
  name: 'Head',
  components: { searchdoc },
  setup() {
    const route = useRoute()
    const router = useRouter()

    let state = reactive({
      docType: route.query.docType,
      menuList: [{}],
      docID: route.query.docID,
    })
    state.menuList = [
      {
        title: '产品更新',
        type: 1,
        url: `/a/mdocs/Support/Detail?docType=1`,
      },
      {
        title: '使用说明',
        type: 2,
        url: `/a/mdocs/Support/Detail?docType=2`,
      },
      // {
      //   title: '运营指南',
      //   type: 3,
      //   url: `/a/mdocs/Support/Detail?docType=3`,
      // },
      {
        title: '常见问题',
        type: 4,
        url: `/a/mdocs/Support/Detail?docType=4`,
      },
      {
        title: 'API文档',
        type: 5,
        url: `/a/mdocs/Doc/Detail`,
      },
    ]

    const jumpto = (item: any) => {
      // if (item.type == 5) {
      //   state.docType = item.type
      //   router.push({ path: item.url, query: { docType: 5 } })
      // } else {
      //   window.location.href = item.url
      // }
      router.push({ path: item.url })
    }
    const jumptohome = () => {
      router.push({ path: `/a/mdocs/Doc/Home` })
    }
    const toworkbench = () => {
      location.href = `${config.baseUrl}`
    }

    return {
      ...toRefs(state),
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
  height: 130px;
  padding: 0 44px;
  background: #fff;
  box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.06);
  .headmain {
    height: 100%;
    margin: 0 auto;
    .logo {
      height: 70px;
      margin-right: 10px;
      display: flex;
      align-items: center;
      img {
        height: 39px;
        margin-right: 53px;
        cursor: pointer;
      }
    }
    .headmenu {
      margin-top: 10px;
      line-height: 24px;
      ul {
        height: 100%;
        display: flex;
        li {
          color: #606266;
          font-size: 16px;
          margin-right: 35px;
          cursor: pointer;
          &:hover,
          &.active {
            color: #3388ff;
            &::after {
              content: '';
              display: block;
              width: 20px;
              height: 4px;
              margin: 5px auto 0;
              background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
              border-radius: 2px;
            }
          }
        }
      }
    }
    .head-r {
      position: absolute;
      right: 15px;
      top: 0;
      height: 72px;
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
}
</style>
