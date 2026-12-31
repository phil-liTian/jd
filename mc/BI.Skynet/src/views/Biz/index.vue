<template>
  <div class="pageitem" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-top dis_flex">
      <h2>业务自定义管理</h2>
      <div class="page-top-r">
        <el-input v-model="keyword" clearable autofocus placeholder="输入关键字"></el-input>
      </div>
    </div>
    <div class="page-main">
      <div class="page-search dis_flex"></div>
      <div class="page-content">
        <el-table :data="showTableData" :max-height="maxHeight" border style="width: 100%">
          <el-table-column prop="id" width="110" label="业务编号" />
          <el-table-column prop="bizName" label="业务名称"> </el-table-column>
          <el-table-column prop="paramIdField" label="自定义参数ID"> </el-table-column>
          <el-table-column prop="paramNameField" label="自定义参数名称"> </el-table-column>
          <el-table-column prop="dataSource" label="数据源" min-width="180"> </el-table-column>
          <el-table-column prop="updater" label="更新人" width="180"> </el-table-column>
          <el-table-column prop="updateTime" label="更新时间" width="180"> </el-table-column>
          <el-table-column fixed="right" v-if="$commJS._point('BusinessCustom_manage')" label="操作" width="100">
            <template #default="scope">
              <el-icon>
                <EditPen @click="edit(scope.row)" />
              </el-icon>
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
      <el-drawer title="编辑业务自定义参数" v-model="drawer" direction="rtl" @close="cancel" :destroy-on-close="true">
        <div class="drawer-main">
          <el-form ref="formref" :model="frommodel" :rules="fromrules" label-width="120px">
            <el-form-item label="业务编号" prop="id">
              <el-input disabled v-model="frommodel.id" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="业务名称" prop="bizName">
              <el-input v-model="frommodel.bizName" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label="自定义参数ID" prop="paramIdField">
              <el-input v-model="frommodel.paramIdField" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item v-if="frommodel.paramIdField" label="自定义参数名称" prop="paramNameField">
              <el-input v-model="frommodel.paramNameField" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item v-if="frommodel.paramIdField" label="数据源" prop="dataSource">
              <el-input type="textarea" v-model="frommodel.dataSource" clearable autocomplete="off" />
            </el-form-item>
          </el-form>
        </div>
        <div class="footbtns">
          <el-button class="cancel" @click="cancel">取 消</el-button>
          <el-button type="primary" @click="submit(formref)">保 存</el-button>
        </div>
      </el-drawer>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, ref, reactive, computed, watch, onMounted } from 'vue'
import { FormInstance, FormRules, ElMessage } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import { getList, updateBiz } from '@/api/biz'
import _ from 'lodash'
import commJS from '@/scripts/common'
import { fa } from 'element-plus/es/locale'
export default defineComponent({
  name: 'Biz',
  setup() {
    const route = useRoute()
    let source = route.params.source || 'bi'
    const formref = ref<FormInstance>()
    let keyword = ref('')
    let page = reactive({
      sizes: [10, 20, 30, 50, 100],
      size: 0,
      index: 1,
      total: 0,
    })
    let totalData: any = reactive([])
    let loading = ref(false)
    const defaultModel = {
      id: '',
      bizID: '',
      bizName: '',
      paramIdField: '',
      paramNameField: '',
      dataSource: '',
      updater: '',
      updateTime: '',
    }
    let getdata = async () => {
      loading.value = true
      let res: any = await getList()
      totalData.splice(0)
      totalData.push(...res)
      totalData.sort((a: any, b: any) => a.id - b.id)
      page.total = totalData.length
      loading.value = false
    }

    let showTableData = computed(() => {
      let list = [...totalData]
      if (keyword.value && keyword.value.trim().length > 0) {
        let val = keyword.value.trim()
        list = list.filter(
          (x: any) =>
            x.bizID.toString().includes(val) ||
            x.bizName.includes(val) ||
            x.paramIdField?.includes(val) ||
            x.paramNameField?.includes(val) ||
            x.dataSource?.includes(val)
        )
      }
      return list.slice((page.index - 1) * page.size, page.index * page.size)
    })

    let maxHeight = ref(0)

    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = commJS._point('entity_manage') ? height - 240 : height - 210
    }

    const handleSizeChange = (size: number) => {
      page.size = size
      page.index = 1
    }

    const handleCurrentChange = (index: number) => {
      page.index = index
    }

    let frommodel: any = reactive(Object.assign({}, defaultModel))
    const fromrules: any = reactive<FormRules>({
      dataSource: [
        {
          validator: (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入数据源')
              return
            }
            callback()
          },
          required: false,
          trigger: 'blur',
        },
      ],
      paramNameField: [
        {
          validator: (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入自定义参数名称')
              return
            }
            callback()
          },
          required: false,
          trigger: 'blur',
        },
      ],
    })
    let drawer = ref(false)

    let edit = (item: any) => {
      Object.assign(frommodel, item)
      drawer.value = true
    }

    let cancel = () => {
      Object.assign(frommodel, defaultModel)
      drawer.value = false
    }

    let submit = _.debounce(async (formEl: FormInstance | undefined) => {
      if (!formEl) return
      await formEl.validate(async (valid, fields) => {
        if (valid) {
          console.log('submit!')
          let param: any = {
            bizID: frommodel.bizID,
            bizName: frommodel.bizName,
            paramIdField: frommodel.paramIdField,
            paramNameField: frommodel.paramNameField,
            dataSource: frommodel.dataSource,
          }
          if (!frommodel.paramIdField || frommodel.paramIdField.trim().length == 0) {
            let matched = totalData.find((x: any) => x.bizID == frommodel.bizID)
            if (!matched.paramIdField || matched.paramIdField.trim().length == 0) {
              cancel()
              return
            }
          }
          await updateBiz(param)
          await getdata()
          ElMessage.success('保存成功')
          cancel()
        } else {
          console.log('error submit!', fields)
        }
      })
    }, 300)

    window.onresize = function () {
      getMaxHeight()
    }

    watch(frommodel, (input, previnput) => {
      if (frommodel.paramIdField) {
        fromrules['dataSource'][0].required = true
        fromrules['paramNameField'][0].required = true
      } else {
        frommodel.paramNameField = ''
        frommodel.dataSource = ''
        fromrules['dataSource'][0].required = false
        fromrules['paramNameField'][0].required = false
      }
    })

    onMounted(async () => {
      page.size = page.sizes[1]
      await getdata()
      getMaxHeight()
    })

    return {
      loading,
      formref,
      drawer,
      maxHeight,
      frommodel,
      fromrules,
      keyword,
      page,
      totalData,
      showTableData,
      edit,
      submit,
      cancel,
      handleSizeChange,
      handleCurrentChange,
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
  }
  .el-icon {
    margin: 0 5px;
    cursor: pointer;
    color: #5f99ff;
  }
  .el-icon-nocolor {
    margin: 0 5px;
    cursor: text;
    color: #909399;
  }
}
</style>
