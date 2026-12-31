<template>
  <div class="ai_main">
    <iframe width="800" height="600" src="/a/publicpage/ai?mallId=10223" id="aiIframe" @load="loadHandle" frameborder="0"></iframe>
  </div>
</template>
<script lang="ts" setup>
//iframe加载完成以后处理函数
let loadHandle = () => {
  let iframeObj = document.querySelector('#aiIframe').contentWindow
  // 附初始值
  iframeObj.postMessage(
    {
      type: 'mp-ai-input',
      data: {
        key: '测试活动名称',
      },
    },
    '*'
  )
  //监听iframe内部被点击后传值
  window.addEventListener('message', (e) => {
    let { type, data } = e.data
    if (type == 'mp-ai-ouput') {
      alert(data)
    }
  })
}
</script>
