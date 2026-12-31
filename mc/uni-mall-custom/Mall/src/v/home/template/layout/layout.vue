<!--
    此layout需要在每个页面中引用，主要的目的只是用来引用可以被全局需要的组件
    操作步骤：
      1、需要在app.json中引用本模板使用的组件
      2、在本layout template中引用相关组件
-->
<template>
  <view>
    <!--全局用户协议-->
    <mc-popprotocol
      :agreementName="layoutData && layoutData.agreement && layoutData.agreement.name"
      :agreementContent="layoutData && layoutData.agreement && layoutData.agreement.content"
      :isShow="layoutData && layoutData.agreement && layoutData.agreement.isShow"
      @AcceptCallBack="acceptCallBack"
      @NotAcceptCallBack="notAcceptCallBack"
    ></mc-popprotocol>

    <!-- 切换商场弹窗 -->
    <!-- <mc-changeMall
      :changeMallData="layoutData?layoutData.agreement:''"
      :isShowModal="layoutData&&layoutData.agreement&&layoutData.agreement.isShowModal"
      @AcceptLoacationCallBack="acceptLocationCallBack"
    ></mc-changeMall> -->
  </view>
</template>
<script>
  export default {
    props: ['layoutData'],
    methods: {
      acceptCallBack() {},
      notAcceptCallBack() {},
    },
  }
</script>
