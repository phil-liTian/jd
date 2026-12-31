<template>
  <div class="breadcrumb">
    <img class="logo" src="@/assets/images/logo2.png" alt="" />
    <el-breadcrumb class="wordellipsis" separator="/">
      <el-breadcrumb-item>{{ lists[docType] }}</el-breadcrumb-item>
      <el-breadcrumb-item v-for="(item, index) in breadlist" :key="index">{{ item }}</el-breadcrumb-item>
    </el-breadcrumb>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, toRefs, onMounted, computed, watch } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { useRoute, useRouter } from 'vue-router'
import { GetOperMenu } from '@/api/docapi'

export default defineComponent({
  name: 'Breadcrumb',
  props: {},
  setup() {
    const route = useRoute()
    const store = useStore()
    const lists = {
      1: '产品更新',
      2: '使用说明',
      3: '运营指南',
      4: '常见问题',
      5: 'API文档',
      16: '内部文档',
    }
    let state = reactive({
      docType: route.query.docType,
      docID: route.query.docID,
      menus: [],
      breadlist: [],
    })

    const getlist = async () => {
      if (store.state.about.docmenus.length > 0) {
        state.menus = _.cloneDeep(store.state.about.docmenus)
      } else {
        const res: any = await GetOperMenu(Number(route.query.docType))
        store.commit('setdocmenus', res)
        return
      }
      const docchain = await docloop(state.menus)
      let newbreads: any = []
      if (docchain.length > 0) {
        newbreads = await breadloop(newbreads, docchain)
        state.breadlist = newbreads
      }
    }

    const docloop = (children: any) => {
      const list = children.filter((x: any) => {
        if (x.children.length > 0) {
          x.children = docloop(x.children)
        }
        return x.id == state.docID || x.children.length > 0
      })
      return list
    }
    const breadloop = (newbreads: any, docchain: any) => {
      if (docchain.length > 0) {
        newbreads.push(docchain[0].title)
        if (docchain[0].children) {
          breadloop(newbreads, docchain[0].children)
        } else {
          return newbreads
        }
      }
      return newbreads
    }

    let docmenus = computed(() => store.state.about.docmenus)
    watch(docmenus.value, (newValue, oldValue) => {
      getlist()
    })
    onMounted(async () => {
      getlist()
    })

    return {
      ...toRefs(state),
      lists,
    }
  },
})
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style scoped lang="scss">
.breadcrumb {
  height: 60px;
  display: flex;
  align-items: center;
  padding-left: 20px;
  margin-bottom: 20px;
  border-bottom: 1px solid #e4e7ed;
  .logo {
    width: 24px;
    margin-right: 5px;
  }
  :deep(.el-breadcrumb) {
    display: flex;
    .el-breadcrumb__item {
      span {
        color: #303133;
        font-weight: bold;
        font-size: 18px;
      }
    }
  }
}
</style>
