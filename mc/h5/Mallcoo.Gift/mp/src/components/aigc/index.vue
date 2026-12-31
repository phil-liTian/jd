<template>
  <div class="ai_main">
    <iframe style="width: 980px; height: 550px; border-style: none; border-radius: 12px !important;" :src="obj.url" id="aiIframe"
     @load="loadHandle" frameborder="0"></iframe>
  </div>
</template>
<script setup>
const props = defineProps({
  obj: {//配置
    type: Object,
    default: null,
  },
  modelValue: {//名称
    type: String,
    default: '',
  },
})
const emit = defineEmits(['update:modelValue','cancel'])
//iframe加载完成以后处理函数
let loadHandle = () => {
  let iframeObj = document.querySelector('#aiIframe').contentWindow
  // 附初始值
  iframeObj.postMessage(
    {
      type: 'mp-ai-input',
      data: {
        key: props.modelValue,
      },
    },
    '*'
  )
  //监听iframe内部被点击后传值
  window.addEventListener('message', (e) => {
    console.log(e.data,"e.data")
    let { type, data } = e.data
    if (type == 'mp-ai-ouput') {
       emit('update:modelValue', data)
       emit('cancel')
    }
    if(type=="mp-ai-close"){//关闭
      emit('cancel')
    }
    
  })
}
</script>
