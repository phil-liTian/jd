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
              <el-form-item label="集团">
                <el-select v-model="form.groupId" style="width: 100%" clearable filterable placeholder="请选择集团" @change="selectGroupHandle">
                  <el-option v-for="item in groupIdOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="集团下属商场">
                <el-select v-model="form.projectId" style="width: 100%" clearable placeholder="请选择集团下属商场" filterable>
                  <el-option v-for="item in projectIdOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="default" :icon="search" @click="getList" round class="search-btn wd-80">搜索</el-button>
            <el-button size="default" @click="resetHandle" round class="search-btn wd-80 grey-btn">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box">
        <el-button size="default" type="primary" @click="goGroupDetail()">新增集团</el-button>
      </div>

      <div class="mg-result-box">
        <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
          <el-table-column prop="id" label="ID"></el-table-column>
          <el-table-column prop="id" label="集团编号"></el-table-column>
          <el-table-column prop="name" label="集团名称"></el-table-column>
          <el-table-column prop="projects" label="集团下属商场"></el-table-column>
          <el-table-column label="最近修改">
            <template #default="{ row }">
              <span>{{ `${row.updater ? row.updater + ';' : ''}${row.updateTime}` }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="ruleName" label="操作">
            <template #default="scope">
              <el-button type="text" size="small" @click="goGroup(scope.row)">访问</el-button>
              <el-button type="text" size="small" @click="goGroupDetail(scope.row)">基本信息编辑</el-button>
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
          @current-change="changePage"
        />
      </div>
    </div>
  </div>
</template>
<script lang="ts">
import { onMounted, reactive, toRefs, markRaw, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useStore } from 'vuex'
import { Search } from '@element-plus/icons-vue'
import { getGroups, getProjectsByGroup, getGroupList } from '@/api/group'
import { useRouter } from 'vue-router'

export default {
  name: 'groupList',
  setup(): any {
    const store = useStore()
    const router = useRouter()
    const search: any = markRaw(Search)

    const state = reactive({
      form: {
        groupId: '',
        projectId: '',
      },
      groupIdOptions: [],
      projectIdOptions: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        listLoading: false,
        pageData: [],
        total: 0,
      },
      mallID: store.getters.mallId,
      selectFormRef: ref(''),
    })

    const getGroupsList = async () => {
      const res: any = await getGroups()
      if (res.m === 1 && res.d.bizCode === 1) {
        state.groupIdOptions = res.d.data.map((m: any) => {
          return {
            value: m.id,
            name: m.name,
          }
        })
      }
    }

    const selectGroupHandle = async (val: any) => {
      state.form.projectId = ''
      state.projectIdOptions = []
      if (!val) return
      const res: any = await getProjectsByGroup({ groupId: val })
      if (res.m === 1 && res.d.bizCode === 1) {
        state.projectIdOptions = res.d.data.map((m: any) => {
          return {
            value: m.id,
            name: m.name,
          }
        })
      }
    }

    const resetHandle = () => {
      state.form.groupId = ''
      selectGroupHandle('')
    }

    const getList = async () => {
      const _data = {
        groupId: state.form.groupId,
        projectId: state.form.projectId,
        pageIndex: state.table.pageIndex,
        pageSize: state.table.pageSize,
      }
      const res: any = await getGroupList(_data)
      if (res.m === 1 && res.d.bizCode === 1) {
        state.table.pageData = res.d.data.list
        state.table.total = res.d.data.totalCount
        const _list = res.d.data.list
        if (_list && _list.length) {
          state.table.pageData = _list.map((m: any) => {
            if (m.projects && m.projects.length) {
              let _p = m.projects.map((_m: any) => _m.name).join(', ')
              m.projects = filterTxt(_p)
            }
            return m
          })
        }
      }
    }

    const filterTxt = (val: string) => {
      if (!val || !val.length) return ''
      if (val.length > 20) {
        return val.slice(0, 20) + '...'
      }
      return val
    }

    const changePage = (val: any) => {
      state.table.pageIndex = val
      getList()
    }

    const goGroup = (row: any) => {
      router.push('')
    }

    const goGroupDetail = (row: any) => {
      if (!row) {
        router.push({ path: '/a/base/group/detail' })
      } else {
        router.push({ path: '/a/base/group/detail', query: { id: row.id } })
      }
    }

    onMounted(() => {
      getGroupsList()
      getList()
    })

    return {
      search,
      ...toRefs(state),
      selectGroupHandle,
      resetHandle,
      getList,
      changePage,
      goGroup,
      goGroupDetail,
    }
  },
}
</script>
