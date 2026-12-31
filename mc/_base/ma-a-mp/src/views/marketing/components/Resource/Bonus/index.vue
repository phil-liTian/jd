<template>
  <el-form-item label="设置积分："><el-input v-model.number="form.bonus" v-input.int style="width: 100px" clearable></el-input>&nbsp;积分</el-form-item>
  <el-form-item label="积分清零时间：">
    <el-select v-model="form.bonusClearType" style="width: 120px">
      <el-option label="不单独清零" :value="0"></el-option>
      <el-option label="固定时间" :value="1"></el-option>
      <el-option label="相对时间" :value="2"> </el-option>
    </el-select>
  </el-form-item>
  <el-form-item label=" ">
    <template v-if="form.bonusClearType === 1">
      <el-date-picker
        v-model="form.bonusClearTime"
        type="date"
        placeholder="请选择时间"
        format="YYYY-MM-DD HH:mm:ss"
        :prefix-icon="customPrefix"
        :editable="false"
        @change="handleChangeDate"
        style="width: 200px"
      />&nbsp;清零
    </template>
    <template v-if="form.bonusClearType === 2">
      用户获取积分&nbsp;<el-input v-model.number="form.bonusClearAfterDays" v-input.int clearable style="width: 100px"></el-input>&nbsp;天后清零
      <el-popover placement="bottom-start" width="200">
        <template #reference>
          <Icon id="icon-info"></Icon>
        </template>
        <div class="">举个例子：若用户在2020年3月5日 17:23:59获取积分，3天后清零的话，则会在2020年3月9日 00:00:00清零</div>
      </el-popover>
    </template>
  </el-form-item>
</template>

<script setup lang="ts">
import Icon from '@/components/Icon.vue'
import dayjs from 'dayjs'

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const customPrefix = shallowRef({
  render() {
    return ''
  },
})

const handleChangeDate = (e) => {
  if (e) {
    form.value.bonusClearTime = dayjs(e).format('YYYY-MM-DD 00:00:00')
  }
}
</script>

<style lang="scss" scoped></style>
