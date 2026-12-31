<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{
            this.searchData.type == 1
              ? "便民服务列表"
              : this.searchData.type == 2
              ? "礼品包装列表"
              : this.$route.meta.title
          }}
        </h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getReceiveServiceItemList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="名称">
                  <el-input placeholder="名称" v-model="searchData.title" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="gotoGlobalConfig()" type="primary"
            >全局配置</el-button
          >
          <el-button plain size="small" @click="gotoEdit()" type="primary">新增</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="100" label="ID"></el-table-column>
          <el-table-column prop="itemNo" label="编号"></el-table-column>
          <el-table-column prop="name" label="名称"></el-table-column>
          <el-table-column prop="photo" label="ICON">
            <template slot-scope="{ row }">
              <el-image width="60" height="60" :src="formatImgUrl(row.icon, 80, 80)"> </el-image>
            </template>
          </el-table-column>
          <el-table-column prop="photo" label="展示缩略图">
            <template slot-scope="{ row }">
              <el-image width="60" height="60" :src="formatImgUrl(row.photo, 80, 80)"> </el-image>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="rank" width="150" label="权重"></el-table-column> -->
           <el-table-column prop="inventoryCount" label="总库存" width="100">
            <template slot-scope="{ row }">
              <el-link
                type="primary"
                                icon="el-icon-edit-outline"
                @click="
                  UpPutInCount = true;
                  updateRow = row;
                "
                >{{ row.inventoryCount }}</el-link
              >
            </template>
          </el-table-column>
          <el-table-column prop="inventory" width="150" label="剩余库存"></el-table-column>
          <el-table-column prop="url" label="打开内容" width="180"> 
            <template slot-scope="{ row }">
              <span v-if=" row.noDetail == null || row.noDetail == false ">{{ detailUrl + row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="createTimeStr" label="创建时间/创建人">
            <template slot-scope="{ row }">
              <span>{{ row.createTimeStr }},{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTimeStr" label="修改时间/修改人">
            <template slot-scope="{ row }">
              <span>{{ row.updateTimeStr }},{{ row.updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="200" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="gotoEdit(row.id)">编辑 </el-button>
              <el-button type="text" size="small" @click="gotoDelete(row.id, -1)">删除 </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    
    <el-dialog width="30%" title="修改投放量" :visible.sync="UpPutInCount" append-to-body>
      <el-input-number v-model="UpdatePutInCount"></el-input-number>
      <span slot="footer" class="dialog-footer">
        <el-button
        size="small"
          @click="
            UpPutInCount = false;
            UpdatePutInCount = 0;
          "
          >取 消</el-button
        >
        <el-button size="small" type="primary" @click="UpPutInCountClick">确 定</el-button>
      </span>
    </el-dialog>

  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import { GetReceiveServiceItemList, UpdateReceiveItemPutInNum, DeleteReceiveServiceItemInfo } from "@/api/hj-api";

export default {
  components: {
    customTable
  },
  data() {
    return {
      formData: {},
      detailUrl: "",
      updateRow: null,
      UpdatePutInCount: 0,
      UpPutInCount: false,
      searchData: {
        type:1,
        title: ""
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.searchData.type = this.$route.query.type || "1";
    this.detailUrl = `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/wxhj/serviceDetail?id=`;
    // this.getRentalConfigList();
    // this.getRentalGlobalConfig();
    document.title = this.searchData.type == 1
              ? "便民服务列表"
              : this.searchData.type == 2
              ? "礼品包装列表"
              : this.$route.meta.title;
  },
  methods: {
    getReceiveServiceItemList: GetReceiveServiceItemList,
        resetFun() {
      this.searchData.title = "";
    },
    UpPutInCountClick() {
      // if (this.updateRow.inventoryCount + this.UpdatePutInCount > this.updateRow.storeOverCount) {
      //   this.$message.warning("投放量不能超过可用库存");
      //   return;
      // }
      debugger;
      this.updateRow.inventoryCount += this.UpdatePutInCount;
      this.updateRow.updatePutInCount = this.UpdatePutInCount;
      this.updateRow.inventory += this.UpdatePutInCount;
      // this.updateRow.storeOverCount -= this.UpdatePutInCount;
      this.UpPutInCount = false;
      this.UpdatePutInCount = 0;
      UpdateReceiveItemPutInNum(this.updateRow).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
              message: "更新库存数量成功",
              type: "success",
              onClose: () => {
                // this.getGiftCouponList();
                // window.location.reload();
                //  this.$router.go(-1);
              }
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    gotoDelete(gid, type) {
      var self = this;
      self
        .$confirm(
          "此操作将会" +
            (type == 1 ? "上线" : type == 0 ? "下线" : "删除") +
            "该物品, 是否确认?",
          "提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
        .then(() => {
          debugger;
          DeleteReceiveServiceItemInfo({ id: gid, status: type }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "修改成功",
                  type: "success",
                  onClose: () => {
                    // self.getGiftActivityList();
                    window.location.reload();
                  }
                });
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => {});
    },
    // getReceiveServiceItemList() {
    //   var self = this;
    //   GetReceiveServiceItemList(self.searchData).then(res => {
    //     if (res.m == 1) {
    //       if (res.d.bizCode == 1) {
    //         if (res.d.data) {
    //           self.formData = _.cloneDeep(res.d.data);
    //         }
    //       } else {
    //         self.$message.error(res.d.msg);
    //       }
    //     } else {
    //     }
    //   });
    // },
    gotoEdit(id) {
      if (id) {
        this.$router.push(
          `convenientEdit?mallid=${this.mallId}&id=${id}&type=${this.searchData.type}`
        );
      } else {
        this.$router.push(`convenientEdit?mallid=${this.mallId}&type=${this.searchData.type}`);
      }
    },
    gotoGlobalConfig() {
      this.$router.push(`convenientConfig?mallid=${this.mallId}&type=${this.searchData.type}`);
    }
  }
};
</script>
<style lang="scss" scoped>
</style>