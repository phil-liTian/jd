<template>
  <div>{{info}}</div>
</template>

<script>
import request from '@/utils/request'
//import { request } from 'http';
export default {
  components: { request },
  data() {
    return {
      info: "info",
      isLoadOver: false,
      MallID: 0,
      selectMall: "",
      selectPark: "",
      selectParkSupplier: "",
      mallname: ""
    }
  },
  mounted() {
    request({
      url:'http://m-t.mallcoo.cn/api/custom/',
      action: 'MallExtentionConfig/GetMallExtentionConfig',
      data: { MallID: 10228, ConfigKey: "WeixinCardBagOpenAPIConfig1" },
      useForm: true
    }).then(response => {
      //console.log(response.d.ConfigValue);
      this.info = response.d.ConfigValue
    })
  },
  computed: {

  },
  methods: {
    testSelectMall() {
      this.selectMall = "10005_长泰广场";
    }
  }
}
</script>
