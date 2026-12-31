<template>
    <div>
        <el-dialog :title="state.title" v-model="state.dialogVisible" width="30%" @close="handleClose">
            <div>
                <el-form ref="formRef" :model="state" :rules="rules">
                    <el-form-item prop="time">
                        <el-date-picker v-model="state.time" type="datetime" format="YYYY-MM-DD HH:mm:ss" :default-time="new Date()"
                        :disabled-hours="disabledHours" :disabled-minutes="disabledMinutes" :disabled-seconds="disabledSeconds"
                            value-format="YYYY-MM-DD HH:mm:ss" placeholder="请选择上线时间" :disabledDate="disabledDate">
                        </el-date-picker>
                    </el-form-item>
                </el-form>
            </div>
            <template #footer>
                <span class="dialog-footer">
                    <el-button @click="handleClose">取 消</el-button>
                    <el-button type="primary" @click="submit">确 定</el-button>
                </span>
            </template>
        </el-dialog>
    </div>
</template>
<script setup lang="ts">
import { reactive, ref } from 'vue'
import { ElMessage } from 'element-plus'

// 定义事件
const emit = defineEmits(['event-time', 'update:modelValue'])

// 表单引用
const formRef = ref()

// 表单验证规则
const rules = {
    time: [
        { required: true, message: '请选择上线时间', trigger: 'change' }
    ]
}

// 获取当前时间并格式化
const formatDate = (date: Date) => {
    const year = date.getFullYear()
    const month = String(date.getMonth() + 1).padStart(2, '0')
    const day = String(date.getDate()).padStart(2, '0')
    const hours = String(date.getHours()).padStart(2, '0')
    const minutes = String(date.getMinutes()).padStart(2, '0')
    const seconds = String(date.getSeconds()).padStart(2, '0')
    return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`
}

const state = reactive({
    title: '选择上线时间',
    id: '',
    // time: formatDate(new Date()),
    time: '',
    dialogVisible: false
})
  const makeRange = (start, end) => {
    const result = []
    for (let i = start; i <= end; i++) {
      result.push(i)
    }
    return result
  }
const  disabledHours = function() {
    // 当前时间之前的不可选
    const currentHour = new Date().getHours()
    return makeRange(0, currentHour - 1)
}
 const disabledMinutes = function (hour) {
    const currentHour = new Date().getHours()
    if (hour>currentHour){
       return makeRange(0, 0)
    }else {
        const currentMinute = new Date().getMinutes()
        return makeRange(0, currentMinute - 1)
    }
}
const disabledSeconds = function (hour,minute) {
 const currentMinute = new Date().getMinutes()
 if (minute>currentMinute){
    return makeRange(0, 0)
 }else {
    const currentSecond = new Date().getSeconds()
    return makeRange(0, currentSecond)
 }
}

// 禁用当前日期之前的日期
const disabledDate = (time: Date) => {
    // 禁用今天之前的日期
    return time.getTime() < new Date().setHours(0, 0, 0, 0)
}
const open = ({ id }) => {
    state.id = id
    state.time = ''
    state.dialogVisible = true
    // 重置表单验证状态
    setTimeout(() => {
        formRef.value?.clearValidate()
    }, 0)
}
const handleClose = () => {
    state.dialogVisible = false
    formRef.value?.clearValidate()
}
const submit = async () => {
    // 表单验证
    if (!formRef.value) return
    try {
        await formRef.value.validate()
        // 验证通过，抛出事件给父组件
        emit('event-time', { time: state.time, id: state.id })
        // 关闭对话框
        handleClose()
    } catch (error) {
        // 验证失败
    }
}

// 暴露方法给父组件
defineExpose({
    open
})
</script>
<style lang="scss" scoped></style>
