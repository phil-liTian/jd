<template>
  <component :is="temps[row.dataType + 'filter']" :row="row" :isDisabled="isDisabled" @changeitem="changeitem" />
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import DateTimefilter from './DateTimefilter.vue'
import Stringfilter from './Stringfilter.vue'
import Longfilter from './Longfilter.vue'
import Enumfilter from './Enumfilter.vue'

const temps = {
  DateTimefilter: DateTimefilter,
  Stringfilter: Stringfilter,
  Longfilter: Longfilter,
  Decimalfilter: Longfilter,
  Integerfilter: Longfilter,
  Doublefilter: Longfilter,
  Enumfilter: Enumfilter
}

const props = defineProps<{
  row?: any
  isDisabled?: any
}>()
const emit = defineEmits(['changeitem'])
const changeitem = (i, item) => {
  emit('changeitem', i, item)
}
</script>
