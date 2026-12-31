<template>
  <div class="app-container">
    <select-shop
      ref="selectShopRef"
      @select="getSelectShop"
      @select-info="getSelectShopInfo"
      :data="searchData"
      :mid="mid"
      :status="status"
      :showCancelBtn="showCancelBtn"
      :showDeleteBtn="showDeleteBtn"
    ></select-shop>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import SelectShop from "@/components/SelectShop";
export default {
  name: "",
  components: {
    SelectShop
  },
  data() {
    return {
      checked: "",
      typeList: [],
      table: {
        PageIndex: 1,
        PageSize: 20
      },
      selected: {},
      listLoading: true,
      TotalCount: 0,
      tableData: [],
      aLink: "",
      status: "",
      mid: "",
      searchData: [],
      showCancelBtn: true,
      showDeleteBtn: false,
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  created() {
    this.getUrlParam();
  },
  mounted() {
    this.getMessage();
  },
  methods: {
    getQueryString(name) {
      var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
      var r = window.location.search.substr(1).match(reg); //search,查询？后面的参数，并匹配正则
      if (r != null) return unescape(r[2]);
      return null;
    },
    getUrlParam() {
      let mallId = this.getQueryString("mallId");
      let status = this.getQueryString("status");
      let showCancelBtn = this.getQueryString("showCancelBtn");
      let showDeleteBtn = this.getQueryString("showDeleteBtn");

      this.mid = mallId;

      // 商户状态
      if (status !== null) {
        this.status = status;
      }


      // 取消按钮
      if (showCancelBtn !== null) {
        if (showCancelBtn === 'true') {
          this.showCancelBtn = true
        } else {
          this.showCancelBtn = false
        }
      }

      // 删除按钮
      if (showDeleteBtn !== null) {
        if (showDeleteBtn === 'true') {
          this.showDeleteBtn = true
        } else {
          this.showDeleteBtn = false
        }
      }
    },
    getMessage() {
      window.addEventListener("message", e => {
        let { type, fromSource } = e.data;
        if (type == "mp-pagemessage") {
          let { searchData } = fromSource;
          this.searchData = searchData;
        }
      });
    },
    getSelectShop(e) {
      window.parent.postMessage(
        {
          type: "mp-shopmessage",
          operationType: e.operationType,
          fromSource: e.data
        },
        "*"
      );
    },
    getSelectShopInfo(e) {
      window.parent.postMessage(
        {
          type: "mp-shopinfomessage",
          operationType: e.operationType,
          fromSource: e.data
        },
        "*"
      );
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .el-radio {
  .el-radio__label {
    visibility: hidden;
  }
}
</style>
