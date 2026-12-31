<!--
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2021-07-06 19:20:01
 * @LastEditors: yangbinbin
 * @LastEditTime: 2023-04-06 15:56:10
-->
<template>
  <MsgComponent :emailoptions="{ createtpllink }" :mopts="null" />
</template>
<script>
// import MsgComponent from "/msgmodel/@mcmidend/mp-msg";
import MsgComponent from "@mcmidend/mp-msg";
export default {
  components: { MsgComponent },
  data () {
    return {
      createtpllink: `${process.env.VUE_APP_local}a/email/tpllist`
    };
  }
};
</script>
