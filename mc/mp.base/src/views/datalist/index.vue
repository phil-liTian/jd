<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box flex-content">
        <div class="left">
          <el-tree ref="treeRef" :data="dataList" :props="defaultTreeProps" node-key="id" :default-expanded-keys="expandedKeys" @node-click="handleNodeClick" />
        </div>
        <div class="right">
          <div>
            <div class="mg-operation-box" style="border-top: none">
              数据字典列表
              <el-button size="default" :icon="plus" type="primary" @click="addHandle">新增</el-button>
              <el-button size="default" :icon="sort" type="primary" @click="saveSort">保存排序</el-button>
            </div>

            <div class="mg-result-box" style="width: 100%">
              <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading" max-height="523">
                <el-table-column prop="label" label="名称"></el-table-column>
                <el-table-column prop="code" label="code"></el-table-column>
                <el-table-column prop="desc" label="描述"></el-table-column>
                <el-table-column prop="createTime" label="创建时间"></el-table-column>
                <el-table-column prop="creater" label="创建人"></el-table-column>
                <el-table-column prop="status" label="状态">
                  <template #default="{ row }">
                    <span>{{ statusOptions[row.status] }}</span>
                  </template>
                </el-table-column>
                <el-table-column label="操作">
                  <template #default="{ row, $index }">
                    <el-button type="text" size="small" @click="editHandle(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="deleteHandle(row)">删除</el-button>
                    <el-button type="text" size="small" :disabled="$index === 0" @click="moveHandle(row, $index, 0)">置顶</el-button>
                    <el-button type="text" size="small" :disabled="$index === 0" @click="moveHandle(row, $index, -1)">上移</el-button>
                    <el-button type="text" size="small" :disabled="$index === table.pageData.length - 1" @click="moveHandle(row, $index, 1)">下移</el-button>
                    <el-button type="text" size="small" :disabled="$index === table.pageData.length - 1" @click="moveHandle(row, $index, 2)">置底</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </div>
        </div>
      </div>
    </div>
    <el-dialog :title="datas.title" v-model="datas.show" width="500px" @close="colsedatas(datasFormRef)">
      <el-form ref="datasFormRef" label-width="70px" size="large" :model="datas.form" :rules="datas.rules">
        <el-form-item label="code" prop="code">
          <el-input v-model="datas.form.code" placeholder="请输入code" maxlength="30" clearable class="wd-400"></el-input>
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="datas.form.name" placeholder="请输入名称" maxlength="30" clearable class="wd-400"></el-input>
        </el-form-item>
        <el-form-item label="描述" prop="desc">
          <el-input v-model="datas.form.desc" placeholder="请输入描述" maxlength="199" clearable class="wd-400"></el-input>
        </el-form-item>
      </el-form>
      <template #footer class="dialog-footer">
        <el-button @click="colsedatas(datasFormRef)">取 消</el-button>
        <el-button type="primary" @click="savedatas(datasFormRef)" :loading="saveLoading">确 定</el-button>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts">
import { onMounted, reactive, toRefs, markRaw, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Sort, Plus } from '@element-plus/icons-vue'
import { getDataList, saveBasicData, deleteBasicData, getMaxCode, saveDataSort } from '@/api/shop'

export default {
  name: 'groupList',
  setup(): any {
    const sort: any = markRaw(Sort)
    const plus: any = markRaw(Plus)
    const treeRef: any = ref()

    const state = reactive<any>({
      dataList: [],
      defaultTreeProps: {
        children: 'children',
        label: 'label',
      },
      statusOptions: {
        1: '正常',
        2: '冻结',
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        listLoading: false,
        pageData: [],
        total: 0,
      },
      datasFormRef: ref(''),
      datas: {
        title: '新增字典',
        show: false,
        form: {
          code: '',
          name: '',
          desc: '',
          id: '',
          parentId: '',
        },
        rules: {
          code: [{ required: true, message: '请输入code', trigger: 'blur' }],
          name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
          desc: [{ required: true, message: '请输入描述', trigger: 'blur' }],
        },
      },
      saveLoading: false,
      currentId: '',
      currentCode: '',
      expandedKeys: [0],
    })

    const getDatas = async () => {
      const res: any = await getDataList()
      if (res.m === 1 && res.d.bizCode === 1) {
        state.dataList = randerData([res.d.data])
        getTable(state.dataList[0])
      }
    }

    const randerData = (list: any) => {
      if (!list || !list.length) return []
      const _list = list.map((m: any) => {
        return {
          label: m.name,
          children: randerData(m.children),
          id: m.id,
          code: m.code,
          desc: m.dataDesc,
          createTime: m.createTime,
          creater: m.creater,
          status: m.bizStatus,
          parentId: m.parentId,
          sort: m.sort,
        }
      })
      _list.sort((s1: any, s2: any) => s1.sort - s2.sort)
      return _list
    }

    const handleNodeClick = (item: any) => {
      getTable(item)
    }

    const getTable = (item: any) => {
      state.currentId = item.id
      state.currentCode = item.code
      state.table.pageData = item.children
    }

    const addHandle = async () => {
      state.datas.form.parentId = state.currentId
      state.datas.show = true
      const res: any = await getMaxCode(state.currentId || 0)
      if (res.m === 1 && res.d.bizCode === 1) {
        state.datas.form.code = res.d.data
      } else {
        ElMessage.error(res.d.msg)
      }
    }

    const colsedatas = (formEl: any) => {
      formEl.clearValidate()
      state.datas.show = false
      state.datas.form.code = ''
      state.datas.form.name = ''
      state.datas.form.desc = ''
      state.datas.form.id = ''
      state.datas.form.parentId = ''
    }

    const editHandle = (row: any) => {
      state.datas.form.code = row.code
      state.datas.form.name = row.label
      state.datas.form.desc = row.desc
      state.datas.form.id = row.id
      state.datas.form.parentId = row.parentId
      state.datas.show = true
    }

    const savedatas = (formEl: any) => {
      formEl.validate(async (val: boolean) => {
        if (val) {
          const _data: any = {
            code: state.datas.form.code,
            dataDesc: state.datas.form.desc,
            name: state.datas.form.name,
            parentId: state.datas.form.parentId || 0,
          }
          let renderType = 'add'
          if (state.datas.form.id) {
            _data.id = state.datas.form.id
            renderType = 'edit'
          }
          state.saveLoading = true
          const res: any = await saveBasicData(_data)
          state.saveLoading = false
          if (res.m === 1 && res.d.bizCode === 1) {
            ElMessage.success('保存成功')
            colsedatas(formEl)
            renderDataList(res.d.data, renderType)
          } else {
            ElMessage.error(res.d.msg)
          }
        }
      })
    }

    const renderDataList = (m: any, type: string) => {
      let _data = m
      if (type === 'add' || type === 'edit') {
        _data = {
          label: m.name,
          children: m.children,
          id: m.id,
          code: m.code,
          desc: m.dataDesc,
          createTime: m.createTime,
          creater: m.creater,
          status: m.bizStatus,
          parentId: m.parentId,
          sort: m.sort,
        }
      }
      setChildrenData(state.dataList, _data, type)
    }

    const setChildrenData = (list: any, _data: any, type: string) => {
      if (!list || !list.length) return
      list.forEach((f: any) => {
        if (f.id === state.currentId) {
          if (type === 'add') {
            f.children.push(_data)
          }
          if (type === 'edit') {
            f.children.forEach((i: any, index: number) => {
              if (i.id === _data.id) {
                f.children.splice(index, 1, _data)
              }
            })
          }
          if (type === 'delete') {
            const index = f.children.findIndex((i: any) => i.id === _data.id)
            f.children.splice(index, 1)
          }
        } else {
          setChildrenData(f.children, _data, type)
        }
      })
    }

    const deleteHandle = (row: any) => {
      ElMessageBox.confirm('是否删除?', '提示', {
        confirmButtonText: '确认',
        cancelButtonText: '取消',
      })
        .then(async () => {
          const res: any = await deleteBasicData({ id: row.id })
          if (res.m === 1 && res.d.bizCode === 1) {
            ElMessage.success('删除成功')
            renderDataList(row, 'delete')
          } else {
            ElMessage.error(res.d.msg)
          }
        })
        .catch(() => {
          //
        })
    }

    const moveHandle = (row: any, index: number, type: number) => {
      state.table.pageData.splice(index, 1)
      if (type === 0) {
        state.table.pageData.unshift(row)
        return
      }
      if (type === 2) {
        state.table.pageData.push(row)
        return
      }
      state.table.pageData.splice(index + type, 0, row)
    }

    const saveSort = async () => {
      const _data = state.table.pageData.map((m: any, i: number) => {
        return {
          id: m.id,
          sort: i + 1,
        }
      })
      const res: any = await saveDataSort(_data)
      if (res.m === 1 && res.d.bizCode === 1) {
        ElMessage.success('保存成功')
        updateTree()
      } else {
        ElMessage.error(res.d.msg)
      }
    }

    const updateTree = () => {
      const key = state.dataList[0].id
      const data = [...state.dataList[0].children]
      treeRef.value.updateKeyChildren(key, data)
    }

    onMounted(() => {
      getDatas()
    })

    return {
      sort,
      plus,
      treeRef,
      ...toRefs(state),
      handleNodeClick,
      addHandle,
      colsedatas,
      editHandle,
      savedatas,
      deleteHandle,
      moveHandle,
      saveSort,
    }
  },
}
</script>

<style lang="scss" scoped>
.flex-content {
  display: flex;
  .left {
    width: 300px;
    flex: none;
    height: 600px;
    padding-left: 10px;
    border: 1px solid #ebeef5;
    overflow-y: hidden;
  }
  .right {
    flex: 1;
    width: 600px;
    border: 1px solid #ebeef5;
    margin-left: 15px;
  }
}
</style>
