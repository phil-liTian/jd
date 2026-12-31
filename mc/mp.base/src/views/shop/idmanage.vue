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
              <el-form-item label="商户">
                <el-select v-model="form.projectId" style="width: 100%" clearable filterable placeholder="请选择商户">
                  <el-option v-for="item in projectIdOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="第三方">
                <el-select v-model="form.devId" style="width: 100%" clearable placeholder="请选择第三方" filterable>
                  <el-option v-for="item in devIdOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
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
        <el-button size="default" type="primary" @click="addHandle()">新增</el-button>
      </div>

      <div class="mg-result-box">
        <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
          <el-table-column prop="shopId" label="商户ID"></el-table-column>
          <el-table-column prop="shopName" label="商户名称"></el-table-column>
          <el-table-column prop="devType" label="第三方类型">
            <template #default>
              <span>开发者</span>
            </template>
          </el-table-column>
          <el-table-column prop="devId" label="第三方ID"></el-table-column>
          <el-table-column prop="devName" label="第三方名称"></el-table-column>
          <el-table-column prop="thirdPartyCode" label="外部ID"></el-table-column>
          <el-table-column label="最后修改">
            <template #default="{ row }">
              <span>{{ `${row.updateTime ? row.updateTime + ';' : ''}${row.updater}` }}</span>
            </template>
          </el-table-column>
          <el-table-column label="操作">
            <template #default="scope">
              <el-button type="text" size="small" @click="editHandle(scope.row)">编辑</el-button>
              <el-button type="text" size="small" @click="deleteHandle(scope.row)">删除</el-button>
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
    <el-dialog :title="connect.title" v-model="connect.show" width="500px" @close="colseConnect(connectFormRef)">
      <el-form ref="connectFormRef" label-width="70px" size="large" :model="connect.form" :rules="connect.rules">
        <el-form-item label="商户" prop="projectId">
          <el-select v-model="connect.form.projectId" style="width: 100%" clearable filterable placeholder="请选择商户">
            <el-option v-for="item in projectIdOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="第三方" prop="devId">
          <el-select v-model="connect.form.devId" style="width: 100%" clearable filterable placeholder="请选择第三方" @change="selectDevHandle">
            <el-option v-for="item in devIdOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="外部ID" prop="thirdId">
          <el-input v-model="connect.form.thirdId" placeholder="请输入外部ID" maxlength="30" clearable class="wd-400"></el-input>
        </el-form-item>
      </el-form>
      <template #footer class="dialog-footer">
        <el-button @click="colseConnect(connectFormRef)">取 消</el-button>
        <el-button type="primary" @click="saveConnect(connectFormRef)" :loading="saveLoading">确 定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts">
import { onMounted, reactive, toRefs, markRaw, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useStore } from 'vuex'
import { Search } from '@element-plus/icons-vue'
import { getShops, getDevs, getIdsList, setThirdId, deleteThirdId } from '@/api/shop'

export default {
  name: 'idmanage',
  setup(): any {
    const store = useStore()
    const search: any = markRaw(Search)
    const projectId = store.getters.projectId

    const state = reactive({
      form: {
        projectId: '',
        devId: '',
      },
      projectIdOptions: [],
      devIdOptions: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        listLoading: false,
        pageData: [],
        total: 0,
      },
      connectFormRef: ref(''),
      connect: {
        title: '新增关联',
        show: false,
        form: {
          projectId: '',
          devId: '',
          thirdId: '',
          devName: '',
          id: '',
        },
        rules: {
          projectId: [{ required: true, message: '请选择商户', trigger: 'change' }],
          devId: [{ required: true, message: '请选择第三方', trigger: 'change' }],
          thirdId: [{ required: true, message: '请输入外部ID', trigger: 'blur' }],
        },
      },
      saveLoading: false,
    })

    const getShopsList = async () => {
      const res: any = await getShops({ projectId })
      if (res.m === 1 && res.d.bizCode === 1) {
        state.projectIdOptions = res.d.data.map((m: any) => {
          return {
            value: m.id,
            name: m.name,
          }
        })
      }
    }

    const getDevsList = async () => {
      const res: any = await getDevs({ projectId })
      if (res.m === 1 && res.d.bizCode === 1) {
        state.devIdOptions = res.d.data.map((m: any) => {
          return {
            value: m.devId,
            name: m.devName,
          }
        })
      }
    }

    const resetHandle = () => {
      state.form.projectId = ''
      state.form.devId = ''
    }

    const getList = async () => {
      const _data = {
        devId: state.form.devId,
        shopId: state.form.projectId,
        projectId,
        pageIndex: state.table.pageIndex,
        pageSize: state.table.pageSize,
      }
      const res: any = await getIdsList(_data)
      if (res.m === 1 && res.d.bizCode === 1) {
        state.table.pageData = res.d.data.list
        state.table.total = res.d.data.totalCount
      }
    }

    const changePage = (val: any) => {
      state.table.pageIndex = val
      getList()
    }

    const addHandle = () => {
      state.connect.show = true
    }

    const colseConnect = (formEl: any) => {
      formEl.clearValidate()
      state.connect.show = false
      state.connect.form.projectId = ''
      state.connect.form.devId = ''
      state.connect.form.thirdId = ''
      state.connect.form.devName = ''
      state.connect.form.id = ''
    }

    const editHandle = (row: any) => {
      state.connect.form.projectId = row.shopId
      state.connect.form.devId = row.devId
      state.connect.form.thirdId = row.thirdPartyCode
      selectDevHandle(row.devId)
      state.connect.form.id = row.id
      state.connect.show = true
    }

    const saveConnect = (formEl: any) => {
      formEl.validate(async (val: boolean) => {
        if (val) {
          state.saveLoading = true
          const _data: any = {
            devId: state.connect.form.devId,
            devName: state.connect.form.devName,
            shopId: state.connect.form.projectId,
            thirdPartyCode: state.connect.form.thirdId,
            projectId,
          }
          if (state.connect.form.id) _data.id = state.connect.form.id
          const res: any = await setThirdId(_data)
          state.saveLoading = false
          if (res.m === 1 && res.d.bizCode === 1) {
            ElMessage.success('关联成功')
            colseConnect(formEl)
            getList()
          } else {
            ElMessage.error(res.d.msg)
          }
        }
      })
    }

    const selectDevHandle = (val: any) => {
      const _obj = state.devIdOptions.find((f: any) => f.value === val)
      if (_obj) {
        state.connect.form.devName = _obj['name']
      }
    }

    const deleteHandle = (row: any) => {
      ElMessageBox.confirm('是否删除?', '提示', {
        confirmButtonText: '确认',
        cancelButtonText: '取消',
      })
        .then(async () => {
          const res: any = await deleteThirdId({ id: row.id })
          if (res.m === 1 && res.d.bizCode === 1) {
            ElMessage.success('删除成功')
            getList()
          } else {
            ElMessage.error(res.d.msg)
          }
        })
        .catch(() => {
          //
        })
    }

    onMounted(() => {
      getShopsList()
      getDevsList()
      getList()
    })

    return {
      search,
      ...toRefs(state),
      resetHandle,
      getList,
      changePage,
      addHandle,
      colseConnect,
      saveConnect,
      editHandle,
      deleteHandle,
      selectDevHandle,
    }
  },
}
</script>
