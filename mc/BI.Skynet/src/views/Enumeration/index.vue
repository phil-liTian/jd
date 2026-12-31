<template>
  <div class="pageitem">
    <div class="pagebox">
      <div class="page-top-v2 dis_flex">
        <h2>枚举管理</h2>
      </div>
      <div class="page-main">
        <div class="page-search dis_flex_between">
          <el-input class="input_round" size="large" v-model.trim="keyword" clearable autofocus placeholder="请输入关键字" @input="searchEnum"
            ><template #prefix>
              <el-icon class="el-input__icon">
                <search />
              </el-icon> </template
          ></el-input>
          <el-button type="primary" round size="large" v-if="$commJS._point('enum_manage')" @click="add">+新建枚举类型</el-button>
        </div>
        <div class="page-content">
          <el-table
            :data="tableData"
            :max-height="maxHeight"
            border
            style="width: 100%"
            :default-sort="{ prop: 'updateTime', order: 'descending' }"
            @sort-change="onSort">
            <el-table-column prop="id" align="left" sortable label="ID" width="180">
              <template #default="scope">
                <el-button type="text" @click="editDetail(scope.row)">{{ scope.row.id }}</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="code" align="left" label="枚举类型" width="180"> </el-table-column>
            <el-table-column prop="name" align="left" label="中文描述"> </el-table-column>
            <el-table-column prop="updaterName" align="left" label="更新人"> </el-table-column>
            <el-table-column prop="updateTime" align="left" sortable label="更新时间"> </el-table-column>
            <el-table-column v-if="$commJS._point('enum_manage')" fixed="right" align="left" label="操作" width="100">
              <template #default="scope">
                <el-button type="text" @click="editEnum(scope.row)">编辑</el-button>
                <el-button type="text" @click="del(scope.row)">删除</el-button>
                <!-- <el-icon>
                  <EditPen @click="editEnum(scope.row)" />
                </el-icon>
                <el-icon>
                  <Delete @click="del(scope.row)" />
                </el-icon> -->
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            :current-page="page.index"
            :page-sizes="page.sizes"
            :page-size="page.size"
            layout="total, sizes, prev, pager, next, "
            :total="page.total">
          </el-pagination>
        </div>
      </div>

      <el-drawer v-model="drawer" direction="rtl" @close="cancel" :destroy-on-close="true">
        <template #header>
          <el-text class="drawer-title">{{ enumfrommodel.id == 0 ? '新建枚举类型' : '编辑枚举类型' }}</el-text>
        </template>
        <div class="drawer-main">
          <el-form ref="formref" :model="enumfrommodel" :rules="enumfromrules" label-width="90px" status-icon>
            <el-form-item label="ID" prop="id" v-if="enumfrommodel.id">
              <el-input disabled v-model="enumfrommodel.id" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="枚举类型" prop="code">
              <el-input v-model.trim="enumfrommodel.code" @input="correctCode" maxlength="50" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="中文描述" prop="name">
              <el-input v-model.trim="enumfrommodel.name" maxlength="50" clearable autocomplete="off" />
            </el-form-item>
          </el-form>
        </div>
        <div class="footbtns">
          <el-button class="cancel" round @click="cancel">取消</el-button>
          <el-button type="primary" round @click="submit()">保存</el-button>
        </div>
      </el-drawer>
      <el-drawer v-model="drawer2" direction="rtl" @close="cancel2" :destroy-on-close="true">
        <template #header>
          <el-text class="drawer-title">枚举维护</el-text>
        </template>
        <EnumValues @close="cancel2" :enumId="enumId" :enumCode="enumCode" />
      </el-drawer>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import EnumValues from './values.vue'
import { getEnums, addEnum, updateEnum, validateEnum, deleteEnum } from '@/api/eventfield'
import commJS from '@/scripts/common'

export default defineComponent({
  name: 'Enumclass',
  components: { EnumValues },
  setup() {
    //组合式API 按逻辑块 分开写
    let maxHeight = ref(0)
    const defaultModel = { id: '', code: '', name: '' }
    let originData = reactive([{}])
    let totalData = reactive([{}])
    let tableData = reactive([{}])
    let keyword = ref('')
    const formref = ref(null)
    let page = reactive({
      sizes: [10, 20, 30, 50, 100],
      size: 20,
      index: 1,
      total: 0,
    })

    const getdata = async () => {
      let res = (await getEnums(keyword.value)) as any
      totalData.splice(0)
      originData.splice(0)
      originData.push(...res)
      totalData.push(...res)
      page.total = totalData.length
      page.index = 1
      handlePaging()
    }

    const handlePaging = () => {
      let data = totalData.slice((page.index - 1) * page.size, page.index * page.size)
      tableData.splice(0)
      tableData.push(...data)
    }

    let enumfrommodel = reactive(Object.assign({}, defaultModel))

    const enumfromrules = reactive({
      code: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入枚举类型')
              return
            }
            let validateModel = { id: '', code: '' }
            validateModel.id = enumfrommodel.id
            validateModel.code = enumfrommodel.code
            const res = (await validateEnum(validateModel)) as any
            if (res == false) {
              callback('枚举类型已存在！')
            } else {
              callback()
            }
          },
          required: true,
          trigger: 'blur',
        },
      ],
      name: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入中文描述')
              return
            }
            let validateModel = { id: '', name: '' }
            validateModel.id = enumfrommodel.id
            validateModel.name = enumfrommodel.name
            const res = (await validateEnum(validateModel)) as any
            if (res == false) {
              callback('中文描述已存在！')
            } else {
              callback()
            }
          },
          required: true,
          trigger: 'blur',
        },
      ],
    })

    const onSort = (column: any) => {
      if (column.order) {
        let field = column.prop
        if (column.order == 'ascending') {
          if (field == 'id') {
            totalData.sort((a: any, b: any) => a.id - b.id)
          } else {
            totalData.sort((a: any, b: any) => (a.updateTime || '').replace(/-|:|\s/g, '') - (b.updateTime || '').replace(/-|:|\s/g, ''))
          }
        } else {
          if (field == 'id') {
            totalData.sort((a: any, b: any) => b.id - a.id)
          } else {
            totalData.sort((a: any, b: any) => (b.updateTime || '').replace(/-|:|\s/g, '') - (a.updateTime || '').replace(/-|:|\s/g, ''))
          }
        }
      } else {
        totalData.splice(0)
        totalData.push(...originData)
      }
      handlePaging()
    }

    const handleSizeChange = (size: number) => {
      page.size = size
      page.index = 1
      handlePaging()
    }

    const handleCurrentChange = (index: number) => {
      page.index = index
      handlePaging()
    }

    const del = (item: any) => {
      ElMessageBox.confirm('确认要删除吗？', { roundButton: true })
        .then(async () => {
          await deleteEnum(item.id)
          await getdata()
          ElMessage.success('删除成功')
        })
        .catch(() => {})
    }

    //新建编辑
    let drawer = ref(false)
    let drawer2 = ref(false)
    let enumId = ref(0)
    let enumCode = ref('')

    const add = () => {
      drawer.value = true
    }

    const editEnum = (item: any) => {
      drawer.value = true
      Object.assign(enumfrommodel, item)
    }

    const editDetail = (item: any) => {
      drawer2.value = true
      enumId.value = item.id
      enumCode.value = item.code
    }

    const cancel = () => {
      Object.assign(enumfrommodel, defaultModel)
      drawer.value = false
    }

    const cancel2 = () => {
      drawer2.value = false
    }

    const ok = async () => {
      try {
        if (enumfrommodel.id) {
          await updateEnum(enumfrommodel)
        } else {
          await addEnum(enumfrommodel)
        }
        ElMessage.success('保存成功')
        getdata()
        Object.assign(enumfrommodel, defaultModel)
        drawer.value = false
      } catch (error) {}
    }

    const submit = () => {
      let from = formref.value as any
      from.validate((valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        ok()
      })
    }
    //搜索
    const searchEnum = () => {
      getdata()
    }

    let correctCode = () => {
      if (enumfrommodel.code) {
        enumfrommodel.code = enumfrommodel.code.replace(/[\u4e00-\u9fa5]/g, '')
      }
    }

    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = commJS._point('enum_manage') ? height - 270 : height - 240
    }

    onMounted(async () => {
      totalData.splice(0)
      tableData.splice(0)
      await getdata()
      getMaxHeight()
      window.onresize = () => {
        getMaxHeight()
      }
    })

    return {
      maxHeight,
      tableData,
      totalData,
      keyword,
      page,
      drawer,
      drawer2,
      enumfromrules,
      enumfrommodel,
      enumId,
      enumCode,
      handleSizeChange,
      handleCurrentChange,
      onSort,
      del,
      add,
      editEnum,
      editDetail,
      cancel,
      cancel2,
      submit,
      formref,
      searchEnum,
      correctCode,
    }
  },
})
</script>

<style scoped lang="scss">
.page-main .page-content {
  height: calc(100% - 138px);
}
.pageitem {
  .page-main {
    height: 100%;
    padding: 15px;
  }
  .el-icon {
    margin-left: 10px;
    cursor: pointer;
    color: #5f99ff;
  }
}
.el-table {
  :deep(th.el-table__cell) {
    background-color: #f5f7fa !important;
  }
}
</style>
