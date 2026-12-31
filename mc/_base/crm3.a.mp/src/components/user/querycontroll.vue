<template>
  <div>
    <span>{{ content }}</span>
  </div>
</template>

<script>
import { mapGetters } from "vuex";

export default {
  name: "QueryControll",
  props: {
    //数据权限类型，1：消费记录，2：积分记录
    bizType: {
      type: Number,
      value: 0,
    },
    getMonth: {
      type: Function,
      default: null,
    },
  },
  data() {
    return {
      // 数据权限 - CRM消费记录
      consumeCode: 101,
      // 数据权限 - CRM积分记录
      pointChangeCode: 102,
      content: "",
    };
  },
  activated() {},
  created() {
    this.init();
  },
  computed: {
    ...mapGetters(["userInfo"]),
  },
  mounted() {},
  methods: {
    init() {
      if (this.bizType) {
        if (this.bizType == 1) {
          if (
            this.userInfo.DataPermission &&
            this.userInfo.DataPermission.DataControlList.indexOf(
              this.consumeCode
            ) > -1 &&
            this.userInfo.DataPermission.IsControlQuery
          ) {
            this.content =
              "仅支持查询最近" +
              this.userInfo.DataPermission.DataControlByMonth +
              "个月内的数据";
            if(this.getMonth){
              this.getMonth(this.userInfo.DataPermission.DataControlByMonth);
            }
          }
        }

        if (this.bizType == 2) {
          if (
            this.userInfo.DataPermission &&
            this.userInfo.DataPermission.DataControlList.indexOf(
              this.pointChangeCode
            ) > -1 &&
            this.userInfo.DataPermission.IsControlQuery
          ) {
            this.content =
              "仅支持查询最近" +
              this.userInfo.DataPermission.DataControlByMonth +
              "个月内的数据";
             if(this.getMonth){
              this.getMonth(this.userInfo.DataPermission.DataControlByMonth);
            }
          }
        }
      }
    },
  },
};
</script>
<style scoped>
</style>