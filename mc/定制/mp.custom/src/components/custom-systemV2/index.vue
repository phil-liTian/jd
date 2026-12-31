<template>
  <system ref="editSys" :sysRes="linkConfig" :isEdit="false" :mallID="mallId" :isSelect="false"></system>
</template>

<script>
import System from "@/components/SystemV2";
import {
  GetSysfunctionResList,
  GetSysfunctionUrlByObj,
  UpdateSysfunctionRes
} from "@/api/sysfunction.js";
import { mapGetters } from "vuex";
export default {
  name: "custom-system",
  components: {
    System
  },
  data() {
    return {
      linkConfig: {
        CmsType: 0
      }
    };
  },
  props: {
    sysId: {
      type: String,
      default: () => {
        return "";
      }
    },
    // 无 sysId 但已有历史跳转链接时，用其回显为自定义链接（CmsType=2）
    defaultUrl: {
      type: String,
      default: ""
    }
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted: function () {
    if (this.sysId) {
      this.getSysfunctionResList();
    } else if (this.defaultUrl) {
      this.linkConfig = { CmsType: 2, Url: this.defaultUrl };
    }
  },
  methods: {
    getSysfunctionResList() {
      GetSysfunctionResList({ resIDList: [this.sysId] }).then(res => {
        if (res.data && res.data.length > 0) {
          this.linkConfig = res.data[0];
        }
      });
    },
    getSysfunctionUrlByObj(postdata) {
      return new Promise((reslove, reject) => {
        //let postdata = this.$refs.editSys.getData();
        GetSysfunctionUrlByObj(postdata)
          .then(res => {
            if (postdata.CmsType == 0) {
              reslove(res.data || "");
            }
            if (!res.success) {
              reject(res.err);
            }
            reslove(res.data);
          })
          .catch(res => {
            console.log(res);
            reject("操作失败");
          });
      });
    },
    updateSysfunctionRes(postdata) {
      return new Promise((reslove, reject) => {
        // let postdata = this.$refs.editSys.getData();
        UpdateSysfunctionRes({ updateList: [postdata] })
          .then(res => {
            if (!res.success) {
              reject(res.err);
            }
            reslove(res.data);
          })
          .catch(res => {
            console.log(res);
            reject("操作失败");
          });
      });
    },
    getData() {
      return this.$refs.editSys.getData();
    },
    getSysfunctionData() {
      let postdata = this.$refs.editSys.getData();
      return Promise.all([
        this.getSysfunctionUrlByObj(postdata),
        this.updateSysfunctionRes(postdata)
      ])
        .then(res => {
          var data1 = res[0],
            data2 = res[1];
          return {
            Url: data1.Url,
            SysId: String(data2[0]),
            ResDesc: postdata.ResDesc,
            CmsType: postdata.CmsType
          };
        })
        .catch(res => {
          this.$message({
            type: "error",
            message: `获取链接失败`
          });
        });
    },
    async getSysfunctionDataUrl() {
      let postdata = this.$refs.editSys.getData();
      let res = await GetSysfunctionUrlByObj(postdata);
      let sysData = { ResDesc: postdata.ResDesc, CmsType: postdata.CmsType };
      console.log(res);
      sysData.Url = res.data ? res.data.Url : "";
      return sysData;
    }
  }
};
</script>
<style scoped>
.el-date-editor--datetimerange.el-input,
.el-date-editor--datetimerange.el-input__inner {
  width: 370px;
}
</style>
