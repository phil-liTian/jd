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
import config from "@/utils/config";
export default {
  components: { MsgComponent },
  data () {
    return {
      createtpllink: `${config.mpBase}/a/email/tpllist`
    };
  }
};
</script>
