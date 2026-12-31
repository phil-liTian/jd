<template>
  <div class="leftnav">
    <h2>数据字典</h2>
    <div class="searchinput">
      <el-input v-model="keyword" prefix-icon="el-icon-search" size="small" @input="querySearch" placeholder="请输入关键字进行搜索" />
    </div>
    <div class="navlist">
      <h3 :class="{ active: !serviceid }">
        <img src="@/assets/images/logo2.png" alt="" />
        <span @click="jumpto('')">数据字典</span>
      </h3>
      <el-tree
        :data="leftmenu"
        node-key="id"
        :props="treeprops"
        :default-expanded-keys="expandedIds"
        @node-click="handleClick"
        :expand-on-click-node="false"
        :allow-drop="allowDrop"
        :allow-drag="allowDrag"
      >
        <template #default="{ node, data }">
          <span class="custom-tree-node" :class="{ active: serviceid == data.id }">
            <el-icon size="14">
              <folder v-if="data.type === 'folder'" />
              <document v-if="data.type === 'file'" />
            </el-icon>
            <span class="wordellipsis">{{ node.label }}</span>
          </span>
        </template>
      </el-tree>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { useRoute, useRouter } from 'vue-router'
import { GetServiceGroup, GetServiceList } from '@/api/docapi'
import commonJS from '@/script/common'

export default defineComponent({
  name: 'leftnav',
  props: [],
  components: {},
  setup(props) {
    const route = useRoute()
    const router = useRouter()

    let state = reactive({
      keyword: '',
      leftmenu: null,
      copyMenu: null,
      treeprops: { label: 'name' },
      docType: route.query.docType,
      serviceid: route.query.serviceID,
      expandedIds: [0],
    })
    const querySearch = async () => {
      const copyMenu: any = _.cloneDeep(state.copyMenu)
      if (state.keyword || state.keyword === '0') {
        state.leftmenu = copyMenu.filter((x: any) => {
          if (x.children) {
            x.children = x.children.filter((c: any) => {
              return c.name.includes(state.keyword) || c.pinyin.includes(state.keyword.toLowerCase())
            })
            return x.name.includes(state.keyword) || x.pinyin.includes(state.keyword.toLowerCase()) || (x.children && x.children.length > 0)
          }
        })
        const leftmenu: any = state.leftmenu
        state.expandedIds = leftmenu.map((x: any) => x.id)
      } else {
        state.leftmenu = copyMenu
        state.expandedIds = []
      }
    }
    const handleClick = (draggingNode: any) => {
      if (draggingNode.pid >= 100) return
      router.push({ path: '/a/mdocs/Oper/DocsServiceList', query: { docType: route.query.docType, serviceID: draggingNode.id } })
      state.serviceid = draggingNode.id
      state.expandedIds = [draggingNode.id]
    }

    const allowDrop = (draggingNode: any) => {
      return draggingNode.data.title.indexOf('三级 3-2-2') === -1
    }
    const initmenu = async () => {
      const res: any = await GetServiceGroup(1)
      state.copyMenu = res.map((x: any) => {
        x.pinyin = commonJS.toPinyin(x.name)
        x.children = x.children.map((c: any) => {
          c.pinyin = commonJS.toPinyin(c.name)
          return c
        })
        return x
      })
      querySearch()
    }
    const findgroup: any = (copymenu: any, id: number) => {
      for (let m of copymenu || []) {
        if (m.id == id) return [m]
        if (m.children) {
          const m_ = findgroup(m.children, id)
          if (m_) return [m_]
        }
      }
    }
    const filtergroup: any = (grouping: any) => {
      if (grouping && grouping[0].id) {
        return grouping
      } else {
        return filtergroup(grouping[0])
      }
    }

    const jumpto = (id: any) => {
      state.serviceid = id
      id = id ? id : route.query.docType
      router.push({ path: '/a/mdocs/Oper/DocsServiceList', query: { docType: route.query.docType } })
    }

    onMounted(async () => {
      initmenu()
      if (route.query.serviceID) {
        state.expandedIds = [Number(route.query.serviceID)]
      }
    })

    return {
      ...toRefs(state),
      querySearch,
      handleClick,
      allowDrop,
      jumpto,
    }
  },
})
</script>

<style lang="scss" scoped>
.leftnav {
  flex-shrink: 0;
  width: 400px;
  height: 100%;
  min-height: 100%;
  background: #fff;
  box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.06);
  h2 {
    line-height: 59px;
    font-size: 18px;
    color: #303133;
    font-weight: bold;
    padding-left: 20px;
    border-bottom: 1px solid #e4e7ed;
  }
  .searchinput {
    margin: 10px;
    display: flex;
    :deep(.el-input) {
      .el-input__inner {
        padding-left: 40px;
        font-size: 14px;
      }
      .el-input__prefix {
        left: 15px;
        font-size: 14px;
      }
    }
  }
  .navlist {
    padding: 0 10px;
    height: calc(100% - 120px);
    h3 {
      display: flex;
      line-height: 32px;
      align-items: center;
      &.active {
        background: rgba(56, 173, 255, 0.08);
        color: #38adff;
      }
      img {
        width: 21px;
        margin-left: 8px;
        margin-right: 5px;
        margin-bottom: 3px;
      }
      span {
        font-size: 14px;
        margin-right: 5px;
        cursor: pointer;
      }
      i {
        font-weight: bold;
        color: #38adff;
        cursor: pointer;
      }
    }
    :deep(.el-tree) {
      max-height: calc(100% - 30px);
      overflow-y: auto;
      .active {
        color: #38adff;
      }

      .custom-tree-node {
        display: flex;
        align-items: center;
        font-size: 14px;
        .el-icon {
          margin-right: 2px;
          margin-top: 2px;
        }
        .wordellipsis {
          display: inline-block;
        }
      }
      .active {
        color: #38adff;
      }
    }
  }
}
</style>
<style lang="scss">
.el-popper.switch-doc {
  ul {
    li {
      cursor: pointer;
      line-height: 24px;
      &:hover {
        color: #38adff;
      }
    }
  }
}
</style>
