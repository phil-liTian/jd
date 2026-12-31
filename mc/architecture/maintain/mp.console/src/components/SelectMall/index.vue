<template>
  <el-dialog v-model="dialogVisible" :title="title" width="90%" :before-close="handleClose">
    <!-- 快捷操作栏 -->
    <div class="fast-bar">
      <el-checkbox v-model="checkAll" label="全部项目" :disabled="disabled" @change="handleCheckAll" />
      <el-select
        v-model="checkList"
        multiple
        collapse-tags
        collapse-tags-tooltip
        filterable
        clearable
        placeholder="请输入搜索项目关键字"
        :disabled="disabled"
        class="wd-300 mg-l-20"
        @change="handleCheckChange"
      >
        <el-option v-for="(item, index) in dataList" :key="index" :label="item.name" :value="item.id"></el-option>
      </el-select>
    </div>
    <!-- 可选数据 -->
    <el-checkbox-group v-model="checkList" :disabled="disabled" @change="handleCheckChange">
      <el-checkbox-button v-for="(item, index) in dataList" :key="index" :label="item.id">{{ item.name }}</el-checkbox-button>
    </el-checkbox-group>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button v-if="!disabled" type="primary" @click="handleSubmit">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, ref, toRefs, watch } from 'vue'
import { getMallListByGroupId } from '@/api/coupon'

export default defineComponent({
  props: {
    // 集团ID
    groupId: {
      type: [Number, String],
      required: true,
    },
    // 是否禁用
    disabled: {
      type: Boolean,
      default: false,
    },
  },
  emits: ['selectMall'],
  setup(props, context) {
    const { groupId } = toRefs(props)

    // dialog显示隐藏
    const dialogVisible = ref(false)
    // dialog标题
    const title = '券适用项目详情'
    // 全选
    const checkAll = ref(false)
    // 已选择的数据集合
    const checkList = ref<(string | number)[]>([])
    // 可选项目数据源
    const dataList = ref<any[]>([
      // { id: 35, name: '猫酷测试商场1' },
      // { id: 36, name: '猫酷测试商场2' },
    ])

    /**
     * 获取可选项目数据源
     */
    const getDataList = async () => {
      const para: any = {}
      para.groupId = groupId.value
      const res: any = await getMallListByGroupId(para)
      if (res.bizCode === 1) {
        dataList.value = res.data?.data || []
      }
    }

    // 监听集团ID变化并且有值时加载数据
    watch(
      groupId,
      (newVal) => {
        if (newVal) {
          getDataList()
        }
      },
      {
        immediate: true,
      }
    )

    // 全选
    const handleCheckAll = (val: boolean) => {
      checkList.value = val
        ? dataList.value.map((item) => {
            return item.id
          })
        : []
    }

    // 可选数据勾选
    const handleCheckChange = () => {
      checkAll.value = checkList.value.length === dataList.value.length
    }

    /**
     * 打开弹窗
     */
    const handleOpen = () => {
      handleCheckChange()
      dialogVisible.value = true
    }

    /**
     * 关闭弹窗
     */
    const handleClose = () => {
      dialogVisible.value = false
    }

    /**
     * 提交
     */
    const handleSubmit = () => {
      // 提交的数据为完整对象集合
      const result = dataList.value.filter((item) => {
        return checkList.value.includes(item.id)
      })
      context.emit('selectMall', result)
      handleClose()
    }

    return {
      dialogVisible,
      title,
      checkAll,
      checkList,
      dataList,
      handleCheckAll,
      handleCheckChange,
      handleOpen,
      handleClose,
      handleSubmit,
    }
  },
})
</script>
<style scoped lang="scss">
.fast-bar {
  display: flex;
  align-items: center;
  margin-bottom: 15px;
}
.ec-checkbox-group {
  .ec-checkbox-button {
    margin: 10px;
    :deep(.ec-checkbox-button__inner) {
      width: 120px;
      padding: 8px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      border: var(--ec-border);
      border-radius: var(--ec-border-radius-base);
    }
  }
}
</style>
