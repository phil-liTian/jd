<template>
  <div class="drawer-main">
    <el-table :data="showTableData" border style="width: 100%">
      <el-table-column prop="nameZh" label="指标名称" width="300"> </el-table-column>
      <el-table-column prop="name" label="中文描述">
        <template #default="scope">
          <el-input v-model.trim="scope.row.name" maxlength="50" disabled clearable autocomplete="off" />
        </template>
      </el-table-column>
      <el-table-column fixed="right" label="操作" width="280">
        <template #default="scope">
          <el-radio-group v-model="scope.row.isVisible" @change="submit(scope.row)">
            <el-radio :label="true">可见</el-radio>
            <el-radio :label="false">不可见</el-radio>
          </el-radio-group>
        </template>
      </el-table-column>
    </el-table>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, ref, PropType, watch, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { getEventFixedMeasure, updateEventFixedMeasure } from '@/api/measure'
export default defineComponent({
  name: 'EventMeasure',
  props: {
    condEvent: {
      type: Object,
    },
  },
  setup(props, context) {
    let route = useRoute()
    let source = route.params.source || 'bi'
    let loading = ref(false)
    let loadingText = ref('')
    let showTableData: any = reactive([])

    const getlist = async () => {
      let res: any = await getEventFixedMeasure((props.condEvent as any).id)
      showTableData.push(...res)
    }

    const valdiate = () => {
      if (showTableData.some((x: any) => !x.name)) {
        ElMessage.error('指标中文描述不能为空')
        return false
      }
      return true
    }

    const submit = async (row: any) => {
      const param = {
        commonMeasureId: row.commonMeasureId,
        condEvent: row.condEvent,
        isVisible: row.isVisible,
      }
      await updateEventFixedMeasure(param)
      ElMessage.success('保存成功')
    }

    onMounted(async () => {
      await getlist()
      setTimeout(() => {
        loading.value = false
      }, 300)
    })

    return {
      source,
      loading,
      loadingText,
      showTableData,
      submit,
      valdiate,
    }
  },
})
</script>
<style scoped lang="scss">
.drawer-main {
  .el-input {
    width: 400px;
  }
  .el-table {
    :deep(th.el-table__cell) {
      background-color: #f5f7fa !important;
    }
  }
}
</style>
