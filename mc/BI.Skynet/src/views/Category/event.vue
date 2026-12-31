<template>
  <div>
    <div class="page-search-c">
      <el-input class="input_round" size="large" v-model.trim="keyword" autofocus clearable placeholder="请输入内容" @input="searchEvt">
        <template #prefix>
          <el-icon class="el-input__icon">
            <search />
          </el-icon> </template
      ></el-input>
      <el-button type="primary" round size="large" v-if="$commJS._point('eventCategory_manage')" @click="add">+新建事件分类</el-button>
    </div>
    <div class="page-content">
      <el-table :data="showList" :max-height="maxHeight" border style="width: 100%">
        <el-table-column prop="id" label="ID" width="180"> </el-table-column>
        <el-table-column prop="nameZh" label="中文描述" width="180"> </el-table-column>d
        <el-table-column prop="nameEn" label="英文描述"> </el-table-column>
        <el-table-column prop="position" label="显示顺序"> </el-table-column>
        <el-table-column prop="updaterName" label="更新人"> </el-table-column>
        <el-table-column prop="updateTime" label="更新时间"> </el-table-column>
        <el-table-column v-if="$commJS._point('eventCategory_manage')" fixed="right" label="操作" width="100">
          <template #default="scope">
            <el-button type="text" @click="edit(scope.row)">编辑</el-button>
            <el-button :class="{ disabled_del: !scope.row.canDel }" type="text" @click="del(scope.row)">删除</el-button>
            <!-- <el-icon>
              <EditPen @click="edit(scope.row)" />
            </el-icon>
            <el-icon :class="{ disabled_del: !scope.row.canDel }">
              <Delete @click="del(scope.row)" />
            </el-icon> -->
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        :current-page="currentPage"
        :page-sizes="[10, 20, 30, 40]"
        :page-size="pagesize"
        layout="total, sizes, prev, pager, next, "
        :total="tableData.length">
      </el-pagination>
    </div>
  </div>
  <el-drawer v-model="drawer" direction="rtl" :destroy-on-close="true">
    <template #header>
      <el-text class="drawer-title">{{ isedit ? '编辑事件分类' : '新建事件分类' }}</el-text>
    </template>
    <div class="drawer-main">
      <el-form ref="formref" :model="frommodel" :rules="fromrules" label-width="130px" status-icon>
        <el-form-item label="ID" prop="id" v-if="frommodel.id">
          <el-input v-model="frommodel.id" disabled clearable autocomplete="off" />
        </el-form-item>
        <el-form-item label="中文描述" prop="nameZh">
          <el-input v-model="frommodel.nameZh" clearable autocomplete="off" />
        </el-form-item>
        <el-form-item label="英文描述" prop="nameEn">
          <el-input v-model="frommodel.nameEn" clearable autocomplete="off" />
        </el-form-item>
        <el-form-item label="显示顺序" prop="position">
          <el-input v-model.trim="frommodel.position" maxlength="5" clearable @input="correctPosition" autocomplete="off" />
        </el-form-item>
      </el-form>
    </div>
    <div class="footbtns">
      <el-button class="cancel" round @click="cancel">取消</el-button>
      <el-button type="primary" round @click="submit">保存</el-button>
    </div>
  </el-drawer>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import evtdata from './evtclass'
import { getEveCatList, insertEveCat, updateEveCat, delEveCat } from '@/api/entity'
import commJS from '@/scripts/common'

export default defineComponent({
  name: 'EventCategory',
  setup() {
    //组合式API 按逻辑块 分开写
    let tableData = ref([{}])
    let showList = ref([{}])
    const formref = ref(null)

    let maxHeight = ref(0)
    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = commJS._point('eventCategory_manage') ? height - 270 : height - 240
    }

    const getdata = () => {
      getEveCatList().then((v: any) => {
        tableData.value = v
        filterList()
      })
    }

    //关键字
    let keyword = ref('')
    const searchEvt = () => {
      filterList()
    }

    //表格操作
    let currentPage = ref(1)
    let pagesize = ref(20)
    const handleSizeChange = (val: number) => {
      pagesize.value = val
      filterList()
    }
    const handleCurrentChange = (val: number) => {
      currentPage.value = val
      filterList()
    }
    const del = async (item: any) => {
      if (item.canDel) {
        ElMessageBox.confirm('确认要删除吗？', { roundButton: true })
          .then(async () => {
            delEveCat(item.id).then((v: any) => {
              getdata()
            })
          })
          .catch(() => {})
      } else {
        ElMessageBox.confirm('分类已绑定事件，不支持删除!', {
          showCancelButton: false,
          roundButton: true,
        })
          .then(async () => {})
          .catch(() => {})
      }
    }

    let frommodel: any = reactive(Object.assign({}, { position: 0 }))
    const fromrules = reactive({
      nameZh: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入中文描述')
              return
            }
            const res = hasName(frommodel, 'nameZh') as any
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
      nameEn: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入英文描述')
              return
            }
            const res = hasName(frommodel, 'nameEn') as any
            if (res == false) {
              callback('英文描述已存在！')
            } else {
              callback()
            }
          },
          required: true,
          trigger: 'blur',
        },
      ],
      position: [{ required: true, message: '请输入显示顺序', trigger: 'blur' }],
    })
    // 判断是否已存在
    const hasName = (thisNameZh: any, code: string) => {
      const copylist = JSON.parse(JSON.stringify(tableData.value))
      for (var i = 0; i < copylist.length; i++) {
        if (copylist[i][code] == thisNameZh[code] && copylist[i].id != thisNameZh.id) {
          return false
        }
      }
      return true
    }
    //新建
    let isedit = ref(false)
    let drawer = ref(false)
    let showdetail = ref([{}])
    const add = () => {
      const adddata = _.cloneDeep(evtdata.adddata)
      showdetail.value = adddata.filter((x: any) => {
        return x.code !== 'id'
      })
      showdetail.value.forEach((x: any) => {
        frommodel[x.code] = x.default
      })
      isedit.value = false
      drawer.value = true
    }
    //编辑
    const edit = (item: any) => {
      const editdata = _.cloneDeep(evtdata.editdata)
      showdetail.value = editdata.map((x: { default: any; code: string }) => {
        x.default = item[x.code]
        return x
      })
      showdetail.value.forEach((x: any) => {
        frommodel[x.code] = x.default
      })
      drawer.value = true
      isedit.value = true
    }
    const submit = () => {
      let from = formref.value as any
      from.validate((valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        saveFile()
      })
    }
    const saveFile = () => {
      if (isedit.value) {
        updateEveCat(frommodel).then((v: any) => {
          getdata()
        })
      } else {
        insertEveCat(frommodel).then((v: any) => {
          getdata()
        })
      }
      drawer.value = false
    }
    const cancel = () => {
      drawer.value = false
    }

    const filterList = () => {
      const copylist = _.cloneDeep(tableData.value)
      const keywords = keyword.value?.toLowerCase()
      const keywordlist = copylist.filter(
        (x: any) => x.nameZh.toLowerCase().includes(keywords) || x.nameEn.toLowerCase().includes(keywords) || x.nameEn.toLowerCase().includes(keywords)
      )
      const listidx = pagesize.value * (currentPage.value - 1)
      showList.value = keywordlist.splice(listidx, pagesize.value)
    }

    let correctPosition = () => {
      if (frommodel.position) {
        frommodel.position = frommodel.position.toString().replace(/[^\d]/g, '')
      }
    }

    onMounted(async () => {
      await getdata()
      getMaxHeight()
    })

    window.onresize = function () {
      getMaxHeight()
    }
    return {
      maxHeight,
      tableData,
      keyword,

      currentPage,
      pagesize,
      handleSizeChange,
      handleCurrentChange,
      del,
      showList,

      fromrules,
      isedit,
      drawer,
      showdetail,
      add,
      edit,
      cancel,
      saveFile,
      searchEvt,
      frommodel,
      formref,
      submit,
      correctPosition,
    }
  },
})
</script>

<style scoped lang="scss">
.pageitem {
  .page-main {
    height: 100%;
    background: #fff;
    padding: 15px;
    .page-content {
      height: calc(100% - 140px);
    }
    .page-search-c {
      align-items: center;
      justify-content: space-between;
      display: flex;
      margin-bottom: 16px;
      .el-input {
        max-width: 200px;
        margin-right: 10px;
      }
      // .el-button {
      //   border: 1px solid #5f99ff;
      //   color: #5f99ff;
      //   border-radius: 30px;
      //   min-width: 80px;
      //   background: none !important;
      // }
    }
  }
  .el-icon {
    margin: 0 5px;
    cursor: pointer;
    color: #5f99ff;
  }
  .disabled_del {
    color: #aaaaaa;
    cursor: not-allowed;
  }
  .el-table {
    :deep(th.el-table__cell) {
      background-color: #f5f7fa !important;
    }
  }
}
</style>
