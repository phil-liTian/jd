<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="sform" label-width="170px" size="large" :model="form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="模板标题">
                <el-input v-model.trim="form.title" placeholder="请输入模板标题" clearable> </el-input>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="default" :icon="Search" @click="searchHandle" round class="search-btn wd-80">搜索</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box" v-if="checkPermission('EmailTemplateManager')">
        <el-button plain size="default" type="primary" @click="addTplHandle">新增模板</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
          <el-table-column prop="title" label="模板标题" width="120"> </el-table-column>
          <el-table-column prop="note" label="备注说明" width=""></el-table-column>
          <el-table-column prop="updater" label="最近编辑人" width=""> </el-table-column>
          <el-table-column prop="updateTime" label="最近编辑时间" width=""></el-table-column>

          <el-table-column label="操作" width="220">
            <template v-slot="scope">
              <el-button type="text" size="small" @click="editTplHandle(scope.row)">编辑</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <el-pagination
          v-show="table.total > 0"
          :total="table.total"
          v-model:page="table.pageIndex"
          v-model:limit="table.pageSize"
          layout="total, prev, pager, next, jumper"
          @current-change="paginationFunc"
        />
      </div>
    </div>
  </div>
</template>

<script lang="ts" >
import { defineComponent, onMounted, reactive } from 'vue'
import { useRouter, onBeforeRouteLeave } from 'vue-router'
import { useStore } from 'vuex'
import { Search } from '@element-plus/icons-vue'
import { getPublicTemplateList } from '@/api/cdp/tpl'
import { OpenStatusOptions } from '@/utils/common'
export default defineComponent({
  name: 'CdpTplList',
  setup() {
    const router = useRouter()
    const store = useStore()

    let form = reactive({
      title: '',
    })

    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 0,
      pageData: [],
      listLoading: true,
    })

    //新增模板
    let addTplHandle = () => {
      router.push({
        name: 'CdpAddTpl',
      })
    }

    //编辑模板
    let editTplHandle = ({ id }: any) => {
      router.push({
        name: 'CdpAddTpl',
        query: { id },
      })
    }

    let getList = async () => {
      table.listLoading = true
      let data = { ...form, pageIndex: table.pageIndex, pageSize: table.pageSize }
      let res: any = await getPublicTemplateList(data)
      table.listLoading = false
      table.pageData = res?.d?.list
      table.total = res?.d?.totalCount
    }

    let searchHandle = () => {
      getList()
    }

    let paginationFunc = (cur: number) => {
      table.pageIndex = cur
      getList()
    }

    onMounted(() => {
      getList()
    })

    onBeforeRouteLeave((to, from, next) => {
      if (to.name == 'CdpAddTpl' && to.query.id) {
        store.dispatch('app/cacheComponent', [from.name])
      } else {
        store.dispatch('app/cacheComponent', [])
      }
      next()
    })

    return {
      Search,
      OpenStatusOptions,
      form,
      table,
      searchHandle,
      addTplHandle,
      editTplHandle,
      paginationFunc,
    }
  },
})
</script>
<style lang="scss">
</style>
