<template>
  <el-space wrap>
    <el-tag
      v-for="tag in dynamicTags"
      :key="tag"
      closable
      :disable-transitions="false"
      @close="handleClose(tag)"
    >
      {{ tag }}
    </el-tag>
    <!-- 只能输入中文英文数字，不能输入标点符号-->
    <!-- oninput="value=value.replace(/[^0-9A-Za-z\u4e00-\u9fa5]+/g,'')" -->
    <el-input
      v-if="inputVisible"
      ref="InputRef"
      v-model="inputValue"
      style="width: 100px;"
      size="small"
      v-clearEmoij
      maxlength="20"
      @keyup.enter="handleInputConfirm"
      @blur="handleInputConfirm"
    />
    <el-button v-else-if="isShowPlus && (limit < 1 || (dynamicTags.length < limit))" type="primary" link size="small" @click="showInput">添加</el-button>
  </el-space>
</template>

<script lang="ts" setup>
import { nextTick, ref } from 'vue';
import { ElInput } from 'element-plus';

const props = defineProps({
  modelValue: {
    type: [String, Array],
    default: '',
  },
  limit: { // tag的最多数量
    type: Number,
    default: 5,
  },
  // 是否显示添加
  isShowPlus: {
    type: Boolean,
    default: true,
  },
});

const emit = defineEmits(['update:modelValue']);

const number = ref(0);
const inputValue = ref('');
const dynamicTags = ref<string[]>([]);
const inputVisible = ref(false);
const InputRef = ref<InstanceType<typeof ElInput>>();

watch(
  () => props.modelValue,
  (val) => {
    if (val) {
      // 首先将值转为数组
      const list: any[] = Array.isArray(val) ? val : (props.modelValue as any).split(',');
      // 然后将数组转为对象数组
      dynamicTags.value = list;
    } else {
      dynamicTags.value = [];
      return [];
    }
  },
  { deep: true, immediate: true },
);

const handleClose = (tag: string) => {
  dynamicTags.value.splice(dynamicTags.value.indexOf(tag), 1);
  emit('update:modelValue', dynamicTags.value);
};

const showInput = () => {
  inputVisible.value = true;
  nextTick(() => {
      InputRef.value!.input!.focus();
  });
};

// 上传结束处理
function uploadedSuccessfully() {
  emit('update:modelValue', dynamicTags.value.join(','));
}

const handleInputConfirm = () => {
  if (inputValue.value) {
    dynamicTags.value.push(inputValue.value);
  }
  inputVisible.value = false;
  inputValue.value = '';
  uploadedSuccessfully();
};
</script>
