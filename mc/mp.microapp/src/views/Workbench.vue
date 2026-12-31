<template>
  <div class="workbench">
    <div class="workbench-main">
      <div class="group" v-for="(group, gidx) in showList" :key="gidx">
        <h3>{{ group.name }}</h3>
        <div class="itemlist">
          <div
            class="item"
            v-for="(item, itemidx) in group.childMenuList"
            :key="itemidx"
            @click="toLink(group, item)"
          >
            <span class="item-l">
              <!-- <i class="iconfont" :class="item.icon"></i> -->
              <img :src="item.icon" alt="" />
            </span>
            <span class="name">{{ item.name }}</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useStore } from 'vuex'
import { onMounted, ref } from 'vue'
import { ElMessage } from 'element-plus'
const store = useStore()
import { useRouter } from 'vue-router'
const router = useRouter()

import skynet_1 from '@/assets/images/skynet_1.png'
import skynet_2 from '@/assets/images/skynet_2.png'
import skynet_3 from '@/assets/images/skynet_3.png'
import bim_1 from '@/assets/images/bim_1.png'
import bim_2 from '@/assets/images/bim_2.png'
import bim_3 from '@/assets/images/bim_3.png'
import bim_4 from '@/assets/images/bim_4.png'
import bim_5 from '@/assets/images/bim_5.png'
import bim_6 from '@/assets/images/bim_6.png'
import bim_7 from '@/assets/images/bim_7.png'

let menus = store.state.user.menus[30]
const list = [
  {
    name: '数据中心',
    childMenuList: [
      {
        name: '元数据管理',
        color: '#357CFF',
        icon: skynet_1,
        code: 'event_view',
      },
      {
        name: '数据开发',
        color: '#16BC83',
        icon: skynet_2,
        code: 'BIM_M0004',
      },
      {
        name: '埋点管理',
        color: '#5F4DF9',
        icon: skynet_3,
        code: '后台_埋点管理_埋点列表_新增',
      },
    ],
  },
  {
    name: '基础管理',
    childMenuList: [
      {
        name: '组织管理',
        color: '#3396FA',
        icon: bim_1,
        code: 'BIM_M0001',
      },
      // {
      //   name: '用户管理',
      //   color: '#FF943D',
      //   icon: bim_2,
      // },
      // {
      //   name: '消息管理',
      //   color: '#FECF3B',
      //   icon: bim_3,
      // },
      // {
      //   name: '文档管理',
      //   color: '#81C2FF',
      //   icon: bim_4,
      // },
      {
        name: '日志管理',
        color: '#16B9BC',
        icon: bim_5,
        code: 'BIM_M0002',
      },
      {
        name: '营销管理',
        color: '#F04C5B',
        icon: bim_7,
        code: 'ims_event_config_edit',
      },
      // {
      //   name: '开放平台',
      //   color: '#A77CDC',
      //   icon: bim_6,
      // },
    ],
  },
]
const showList = ref([])
const init = () => {
  const IsSupperAdmin = store.state.user.userInfo.IsSupperAdmin
  const roles = store.state.user.roles
  showList.value = list
    .map((x) => {
      const childMenuList = x.childMenuList.filter((c) => {
        return IsSupperAdmin || roles.find((r) => r.Name == c.code)
      })
      return { ...x, childMenuList }
    })
    .filter((x) => x.childMenuList.length)
}

const toLink = (group, item) => {
  const findGroup = menus.find((x) => x.name == group.name)
  if (!findGroup) {
    ElMessage.error(`没有 ${item.name} 页面权限`)
    return
  }
  const findItem = findGroup.childMenuList.find((x) => x.name == item.name)
  if (!findItem || !findItem.childMenuList.length) {
    ElMessage.error(`没有 ${item.name} 页面权限`)
    return
  }
  let findFirst = findItem.childMenuList[0]
  if (!findFirst.url) {
    const findItem2 = findItem.childMenuList.find((x) => x.childMenuList.length)
    if (!findItem2 || !findItem2.childMenuList.length) {
      ElMessage.error(`没有 ${item.name} 页面权限`)
      return
    }
    findFirst = findItem2.childMenuList[0]
  }
  location.href = findFirst.url
}

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.workbench {
  width: 100%;
  height: 100%;
  padding-top: 20px;
  border-radius: 10px;
  .workbench-main {
    width: calc(100% - 40px);
    height: calc(100% - 20px);
    margin: 0 20px;
    background: #fff;
    padding: 20px;
    border-radius: 10px;
  }
  .group {
    margin-bottom: 60px;
    h3 {
      position: relative;
      padding-left: 10px;
      color: #444;
      font-size: 20px;
      margin-left: 20px;
      &:before {
        display: block;
        content: '';
        width: 4px;
        height: 17px;
        background: #337eef;
        border-radius: 3px;
        position: absolute;
        left: 0px;
        top: 5px;
      }
    }
    .itemlist {
      margin-top: 20px;
      display: flex;
      padding-left: 30px;
      .item {
        flex-shrink: 0;
        width: 200px;
        font-size: 16px;
        color: #444;
        display: flex;
        align-items: center;
        cursor: pointer;
        .item-l {
          flex-shrink: 0;
          width: 60px;
          height: 60px;
          border-radius: 12px;
          margin-right: 10px;
          display: flex;
          align-items: center;
          justify-content: center;
          color: #fff;
          img {
            width: 100%;
            height: 100%;
          }
          i {
            font-size: 24px;
          }
        }
        .name {
          word-break: keep-all;
        }
      }
    }
  }
}
</style>
