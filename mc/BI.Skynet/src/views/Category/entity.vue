<template>
  <div>
    <div class="page-search-c">
      <el-input class="input_round" size="large" v-model.trim="keyword" autofocus clearable placeholder="请输入内容" @input="filterList">
        <template #prefix>
          <el-icon class="el-input__icon">
            <search />
          </el-icon> </template
      ></el-input>
      <el-button type="primary" round size="large" v-if="$commJS._point('eventCategory_manage')" @click="add">+新建实体属性分类</el-button>
    </div>
    <div class="page-content">
      <el-table :data="showList" :max-height="maxHeight" border style="width: 100%">
        <el-table-column prop="categoryId" label="ID" width="180"> </el-table-column>
        <el-table-column prop="entityZh" label="所属实体" width="180"> </el-table-column>
        <el-table-column prop="nameZh" label="中文描述" width="180"> </el-table-column>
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
        :current-page="page.index"
        :page-sizes="page.sizes"
        :page-size="page.size"
        layout="total, sizes, prev, pager, next, "
        :total="page.total">
      </el-pagination>
    </div>
  </div>
  <el-drawer v-model="drawer" direction="rtl" :destroy-on-close="true">
    <template #header>
      <el-text class="drawer-title">{{ frommodel.categoryId ? '编辑实体属性分类' : '新建实体属性分类' }}</el-text>
    </template>
    <div class="drawer-main">
      <el-form ref="formref" :model="frommodel" :rules="fromrules" label-width="130px" status-icon>
        <el-form-item label="ID" prop="categoryId" v-if="frommodel.categoryId">
          <el-input v-model="frommodel.categoryId" disabled clearable autocomplete="off" />
        </el-form-item>
        <el-form-item label="所属实体" prop="entity">
          <el-select v-model="frommodel.entity" :disabled="frommodel.categoryId">
            <el-option v-for="(item, index) in actors" clearable :key="index" :label="item.name" :value="item.entity"> </el-option>
          </el-select>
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
import { getEntityCategories, deleteEntityCategory, insertEntityCategory, updateEntityCategory, getActors } from '@/api/entity'
import commJS from '@/scripts/common'

export default defineComponent({
  name: 'EntityCategory',
  setup() {
    //组合式API 按逻辑块 分开写
    let tableData = ref([] as any)
    let originData = ref([] as any)
    let actors = ref([] as any)
    let showList = ref([] as any)
    let drawer = ref(false)
    let page = reactive({
      sizes: [10, 20, 30, 50, 100],
      size: 0,
      index: 1,
      total: 0,
    })
    let keyword = ref('')
    let formref = ref(null)
    let frommodel: any = reactive({ position: 0 })
    let maxHeight = ref(0)
    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = commJS._point('eventCategory_manage') ? height - 270 : height - 240
    }

    const getActorOptions = async () => {
      let res = await getActors()
      actors.value = res
    }

    const getdata = async () => {
      let res: any = await getEntityCategories()
      res.forEach((category: any) => {
        let finded: any = actors.value.find((x: any) => x.entity == category.entity)
        if (finded) {
          category.entityZh = finded.name
        } else {
          category.entityZh = category.entity
        }
      })
      tableData.value = [...res]
      originData.value = [...res]
      filterList()
    }

    const filterList = () => {
      let list = [...originData.value]
      let keywords = keyword.value?.toLowerCase()
      if (keywords && keywords.length > 0) {
        list = list.filter(
          (x: any) => x.entity.toLowerCase().includes(keywords) || x.nameZh.toLowerCase().includes(keywords) || x.nameEn.toLowerCase().includes(keywords)
        )
      }
      tableData.value = list
      page.total = tableData.value.length
      page.index = 1
      handlePaging()
    }

    const handlePaging = () => {
      showList.value = tableData.value.slice((page.index - 1) * page.size, page.index * page.size)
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

    const del = async (item: any) => {
      if (item.canDel) {
        ElMessageBox.confirm('确认要删除吗？', { roundButton: true })
          .then(async () => {
            await deleteEntityCategory({ id: item.categoryId })
            await getdata()
          })
          .catch(() => {})
      } else {
        ElMessageBox.confirm('分类已绑定实体属性，不支持删除!', {
          showCancelButton: false,
          roundButton: true,
        })
          .then(() => {})
          .catch(() => {})
      }
    }

    const edit = (item: any) => {
      Object.assign(frommodel, item)
      drawer.value = true
    }

    const fromrules = reactive({
      entity: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请选择所属实体')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      nameZh: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入中文描述')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      position: [{ required: true, message: '请输入显示顺序', trigger: 'blur' }],
    })

    const add = () => {
      Object.assign(frommodel, defaultModel)
      drawer.value = true
    }
    const defaultModel = {
      categoryId: 0,
      entity: '',
      nameZh: '',
      nameEn: '',
      position: 0,
    }

    const submit = () => {
      let from = formref.value as any
      from.validate(async (valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        if (frommodel.categoryId && frommodel.categoryId > 0) {
          await updateEntityCategory(frommodel)
        } else {
          await insertEntityCategory(frommodel)
        }
        cancel()
        await getdata()
      })
    }

    const cancel = () => {
      drawer.value = false
      Object.assign(frommodel, defaultModel)
    }

    let correctPosition = () => {
      if (frommodel.position) {
        frommodel.position = frommodel.position.toString().replace(/[^\d]/g, '')
      }
    }

    onMounted(async () => {
      page.size = page.sizes[1]
      await getActorOptions()
      await getdata()
      getMaxHeight()
    })

    window.onresize = function () {
      getMaxHeight()
    }
    return {
      maxHeight,
      tableData,
      originData,
      keyword,
      handleSizeChange,
      handleCurrentChange,
      del,
      showList,
      page,
      fromrules,
      drawer,
      add,
      edit,
      cancel,
      frommodel,
      formref,
      submit,
      correctPosition,
      filterList,
      actors,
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
