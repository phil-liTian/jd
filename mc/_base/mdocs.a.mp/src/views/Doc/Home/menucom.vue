<template>
  <div class="menucom">
    <ul>
      <li class="item" v-for="(menu, index) in menuList" :key="index">
        <img :src="menu.imgsrc" alt="" />
        <div class="content">
          <h3>{{ menu.title }}</h3>
          <span>{{ menu.content }}</span>
          <el-button size="mini" @click="linkhrf(menu)">点击查看</el-button>
        </div>
      </li>
    </ul>
  </div>
</template>

<script lang="ts">
import { defineComponent } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import config from '@/utils/config'

import opt1 from '@/assets/images/opt1.png'
import opt2 from '@/assets/images/opt2.png'
import opt3 from '@/assets/images/opt3.png'
import opt4 from '@/assets/images/opt4.png'

export default defineComponent({
  name: 'menucom',
  components: {},
  setup() {
    const router = useRouter()
    const menuList = [
      {
        title: '使用说明',
        id: 2,
        content: '产品功能使用说明或使用手册，可查看平台内相关功能使用方法和步骤',
        imgsrc: opt1,
      },
      {
        title: '运营指南',
        id: 3,
        content: '购物中心优秀运营案例分析，会员拉新、活跃度提升等尽在运营案例',
        imgsrc: opt2,
      },
      {
        title: '常见问题',
        id: 4,
        content: '购物中心功能使用常见问题查看',
        imgsrc: opt3,
      },
      {
        title: 'API文档',
        id: 5,
        content: '面向开发者，接口对接文档查看',
        imgsrc: opt4,
      },
    ]
    const linkhrf = (item: any) => {
      if (item.id == 5) {
        router.push({ path: `/a/mdocs/Doc/Detail`, query: { docType: item.id } })
      } else {
        router.push({ path: `/a/mdocs/Support/Detail`, query: { docType: item.id } })
      }
    }
    return {
      menuList,
      linkhrf,
    }
  },
})
</script>

<style lang="scss" scoped>
.menucom {
  width: 80%;
  max-width: 1200px;
  margin: 30px auto;
  ul {
    overflow: hidden;
    li {
      width: calc(25% - 30px);
      float: left;
      margin: 0 20px;
      box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.06);
      &:first-of-type {
        margin-left: 0;
      }
      &:last-of-type {
        margin-right: 0;
      }
      img {
        width: 100%;
        max-width: 270px;
        height: 200px;
      }
      .content {
        background: #fff;
        height: 154px;
        text-align: center;
        position: relative;
        h3 {
          font-weight: normal;
          font-size: 18px;
          line-height: 40px;
          color: #303133;
        }
        span {
          display: block;
          margin: 0 20px;
          font-size: 14px;
          color: #606266;
        }
        .el-button {
          position: absolute;
          left: 50%;
          margin-left: -48px;
          bottom: 20px;
          height: 34px;
          background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
          border-radius: 17px;
          font-size: 16px;
          color: #f3f7fe;
        }
      }
    }
  }
}
</style>
