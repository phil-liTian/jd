<template>
  <div class="leftnav">
    <h2>文档列表</h2>
    <div class="search">
      <searchdoc @changedoc="changedoc" />
    </div>
    <div class="navlist">
      <h3 :class="{ active: !docID }">
        <img src="@/assets/images/logo2.png" alt="" />
        <span @click="jumpto('')">{{ lists[docType] }}</span>
        <el-popover popper-class="switch-doc" placement="bottom" title="" :width="100" trigger="click">
          <template #reference>
            <el-icon size="14">
              <Switch />
            </el-icon>
          </template>
          <ul>
            <li @click="jumpto(1)">产品更新</li>
            <li @click="jumpto(2)">使用说明</li>
            <li @click="jumpto(3)">运营指南</li>
            <li @click="jumpto(4)">常见问题</li>
            <li @click="jumpto(5)">API文档</li>
            <li @click="jumpto(16)">内部文档</li>
          </ul>
        </el-popover>
      </h3>
      <!-- <div class="nav-tabs">
        <ul>
          <li v-for="item in [1, 2, 3, 4, 5, 16]" @click="jumpto(item)" :class="{ active: docType == item }">{{ lists[item] }}</li>
        </ul>
      </div> -->
      <el-tree
        :data="leftmenu"
        :key="treekey"
        node-key="id"
        :props="treeprops"
        :default-expanded-keys="expandedIds"
        @node-drag-start="handleDragStart"
        @node-drag-enter="handleDragEnter"
        @node-drag-leave="handleDragLeave"
        @node-drag-over="handleDragOver"
        @node-drag-end="handleDragEnd"
        @node-drop="handleDrop"
        @node-click="handleClick"
        :expand-on-click-node="false"
        draggable
        :allow-drop="allowDrop"
        :allow-drag="allowDrag"
      >
        <template #default="{ node, data }">
          <span class="custom-tree-node" :class="{ active: docID == data.id }">
            <el-icon size="14">
              <folder v-if="data.category === 'folder'" />
              <document v-if="data.category === 'article'" />
            </el-icon>
            <span class="wordellipsis"
              >{{ node.label }}<i v-if="docstate[data.state]">（{{ docstate[data.state] }}）</i></span
            >
          </span>
        </template>
      </el-tree>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted } from 'vue'
import { useStore } from 'vuex'
import { useRoute, useRouter } from 'vue-router'
import searchdoc from '@/views/Oper/components/searchdoc.vue'
import { PostRectifyOrder, GetOperMenu } from '@/api/docapi'

export default defineComponent({
  name: 'leftnav',
  props: [],
  components: { searchdoc },
  setup(props) {
    const route = useRoute()
    const router = useRouter()
    const store = useStore()

    let state = reactive({
      leftmenu: null,
      treekey: 0,
      treeprops: { label: 'title' },
      docType: Number(route.query.docType),
      docID: route.query.docID,
      expandedIds: [0],
      docstate: {
        draft: '草稿',
        // online: '上线',
        offline: '下线',
      },
      lists: {
        1: '产品更新',
        2: '使用说明',
        3: '运营指南',
        4: '常见问题',
        5: 'API文档',
        16: '内部文档',
      },
    })
    const handleDragStart = () => {}
    const handleDragEnter = () => {}
    const handleDragLeave = () => {}
    const handleDragOver = () => {}
    const handleDragEnd = async (draggingNode: any, dropNode: any, dropType: string, ev: any) => {
      const copymenu = JSON.parse(JSON.stringify(state.leftmenu))
      let changeArr: Array<{}> = []
      if (dropType === 'inner') {
        let grouping = findgroup(copymenu, dropNode.data.id)
        grouping = filtergroup(grouping)
        changeArr = grouping.map((x: any) => {
          const children = x.children.map((child: any) => {
            child.children = []
            child.pid = dropNode.data.id
            return child
          })
          x.children = children
          return x
        })
      } else {
        if (dropNode.data.pid >= 100) {
          let grouping = findgroup(copymenu, dropNode.data.pid)
          grouping = filtergroup(grouping)
          changeArr = grouping.map((x: any) => {
            const children = x.children.map((child: any) => {
              child.children = []
              child.pid = dropNode.data.pid
              return child
            })
            x.children = children
            return x
          })
        } else {
          changeArr = copymenu.map((x: any) => {
            x.children = []
            x.pid = dropNode.data.pid
            return x
          })
        }
      }
      await PostRectifyOrder(changeArr)
      initmenu()
    }
    const handleDrop = (draggingNode: any, dropNode: any, type: any) => {
      if (dropNode.data.title === '二级 3-1') {
        return type !== 'inner'
      } else {
        return true
      }
    }
    const handleClick = (draggingNode: any) => {
      router.push({ path: '/a/mdocs/Oper/doclist', query: { docType: route.query.docType, docID: draggingNode.id } })
      state.docID = draggingNode.id
      state.expandedIds = [draggingNode.id]
      store.commit('setdocinfos', draggingNode)
    }

    const allowDrop = (draggingNode: any) => {
      return draggingNode.data.title.indexOf('三级 3-2-2') === -1
    }
    const initmenu = async () => {
      const res: any = await GetOperMenu(Number(route.query.docType))
      state.leftmenu = res
      store.commit('setdocmenus', res)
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
      state.docID = id
      id = id ? id : route.query.docType
      router.push({ path: '/a/mdocs/Oper/doclist', query: { docType: id } })
      state.expandedIds = []
    }
    const changedoc = () => {
      state.treekey++
      setTimeout(() => {
        state.docID = route.query.docID
      })
    }

    onMounted(async () => {
      initmenu()
      if (route.query.docID) {
        state.expandedIds = [Number(route.query.docID)]
      }
    })

    return {
      ...toRefs(state),
      handleDragStart,
      handleDragEnter,
      handleDragLeave,
      handleDragOver,
      handleDragEnd,
      handleDrop,
      handleClick,
      allowDrop,
      jumpto,
      changedoc,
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
  .search {
    margin: 10px;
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
    .nav-tabs {
      ul {
        display: flex;
        flex-wrap: wrap;
        li {
          width: 80px;
          border: 1px solid #a5d1fd;
          padding: 2px 8px;
          margin: 5px 5px 5px 2px;
          border-radius: 3px;
          text-align: center;
          cursor: pointer;
          &.active {
            color: #1989fa;
            background: #ecf5ff;
          }
        }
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
        width: calc(100% - 25px);
        .el-icon {
          margin-right: 2px;
        }
        .wordellipsis {
          display: inline-block;
          i {
            color: #ccc;
          }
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
