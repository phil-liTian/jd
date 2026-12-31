<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :ResetFun="resetFun" :SearchFun="getSelectShopList"
        :SortChangeFun="handleSortChange">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="商户ID">
                  <el-input placeholder="商户ID" v-model="searchData.shopID" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商户名称">
                  <el-input placeholder="商户名称" v-model="searchData.shopName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商户类型">
                  <el-select v-model="searchData.type" clearable placeholder="商户类型" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.status" clearable>
                    <el-option :label="'启用'" :value="1"></el-option>
                    <el-option :label="'禁用'" :value="0"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="addShop()" type="primary">新增商户</el-button>
          <el-button plain size="small" v-if="checkPermission('YDGMPSelectShopExport')" @click="Export()"
            type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="shopID" width="80" label="商户ID"></el-table-column>
          <el-table-column prop="shopName" label="商户名称"></el-table-column>
          <el-table-column prop="commercialTypeName" width="160" label="一级业态名称"></el-table-column>
          <el-table-column prop="subCommercialTypeName" width="170" label="二级业态名称"></el-table-column>
          <el-table-column prop="bgImage" width="100" label="背景图">
            <template slot-scope="{ row }">
              <img :src="formatImgUrl(row.bgImage, 0, 0)" style="width: 80px" />
            </template>
          </el-table-column>
          <el-table-column prop="selectedShopTag" width="120" label="精选商户外层">
            <template slot-scope="{ row }">
              <span>{{ row.selectedShopTag == false ? "" : "是" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="newShopTag" width="120" label="新店内层">
            <template slot-scope="{ row }">
              <span>{{ row.newShopTag == false ? "" : "是" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="recommendedShopTag" width="120" label="新店外层">
            <template slot-scope="{ row }">
              <span>{{ row.recommendedShopTag == false ? "" : "是" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="rank" label="权重" sortable="custom">
            <template slot-scope="{ row }">
              <el-link type="primary" icon="el-icon-edit-outline" @click="isShowEditDialog = true;
              dialogFormData = _.cloneDeep(row);">{{ row.rank }}</el-link>
            </template>
          </el-table-column>
          <el-table-column prop="status" label="状态">
            <template slot-scope="{ row }">
              <el-button type="success" v-if="row.status == 1" @click="changeStatus(row.id, 0)">启用</el-button>
              <el-button type="danger" v-if="row.status == null || row.status != 1"
                @click="changeStatus(row.id, 1)">禁用</el-button>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" width="150" label="创建时间/创建人" sortable="custom">
            <template slot-scope="{ row }">
              <span>{{ row.createTime }}<br />{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" width="150" label="修改时间/修改人" sortable="custom">
            <template slot-scope="{ row }">
              <span>{{ row.updateTime }}<br />{{ row.updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="180" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="isShowEditDialog = true;
              dialogFormData = _.cloneDeep(row);">编辑 </el-button>
              <el-button type="text" size="small" @click=" changeStatus(row.id, -1)">删除
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>




    <el-dialog title="编辑商户" :visible.sync="isShowEditDialog" width="800px" v-if="isShowEditDialog">
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData" v-loading="loading">

        <el-form-item label="商户：" prop="shopID" style="width:85%"
          :rules="{ required: true, message: '请选择商户', trigger: 'blur' }">
          <el-select v-model="dialogFormData.shopID" filterable @change="selectShopModel" clearable placeholder="商户"
            style="width:85%">
            <el-option v-for="    item     in     shopList    " :key="item.shopID" :label="item.shopName"
              :value="item.shopID">
            </el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="背景图：" prop="bgImage" :rules="{ required: true, message: '请选择商户背景图', trigger: 'blur' }">
          <custom-upload :height="686" :width="686" :check="false" :ShowSty="{ width: 250, height: 250 }" fKey="bgImage"
            v-model="dialogFormData"></custom-upload>
          <span class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传尺寸为686x686PX的图片</span>
        </el-form-item>

        <el-form-item label="精选商户外层：" prop="selectedShopTag">
          <el-switch v-model="dialogFormData.selectedShopTag"></el-switch>
        </el-form-item>


        <el-form-item label="新店内层：" prop="newShopTag">
          <el-switch v-model="dialogFormData.newShopTag" @change="changeTagSwitch(2)"></el-switch>
        </el-form-item>


        <el-form-item label="新店外层：" prop="recommendedShopTag">
          <el-switch v-model="dialogFormData.recommendedShopTag" @change="changeTagSwitch(3)"></el-switch>
        </el-form-item>

        <el-form-item label="权重：" prop="rank" style="width:85%">
          <el-input-number v-model="dialogFormData.rank" controls-position="right" :step="1" :step-strictly="true"
            :controls="false" :min="0"></el-input-number>
        </el-form-item>

      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click=" isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click=" submitForm()">确定</el-button>
      </div>
    </el-dialog>




  </div>
</template>
  
  
<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";

import { mapGetters } from "vuex";
import { GetShopList, GetSelectShopList, UpdateSelectShop, DeleteShopOrProduct } from "@/api/yidigang-api";

export default {
  components: {
    customTable,
    customUpload
  },
  data() {
    return {
      statusTypes: [
        {
          value: 1,
          label: "精选商户外层"
        },
        {
          value: 2,
          label: "新店内层"
        },
        {
          value: 3,
          label: "新店外层"
        }
      ],
      searchData: {
        shopID: null,
        shopName: null,
        type: null,
        sortType: null
      },
      isShowEditDialog: false,
      dialogFormData: {
        shopID: null,
        bgImage: "",
        selectedShopTag: null,
        newShopTag: null,
        recommendedShopTag: null,
        rank: null,
      },
      shopList: null,
      loading: false,
      // selectShop: null,
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getShopList();
  },
  methods: {
    getSelectShopList: GetSelectShopList,
    handleSortChange({ prop, order }) {
      if (order == null) {
        this.searchData.sortType = null;
      } else {
        if (prop == "rank") {
          this.searchData.sortType = order == "ascending" ? 2 : 1;
        } else if (prop == "createTime") {
          this.searchData.sortType = order == "ascending" ? 4 : 3;

        } else if (prop == "updateTime") {
          this.searchData.sortType = order == "ascending" ? 6 : 5;
        }
      }
      this.$refs.customTab.getList();
    },
    Export() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/YiDiGangMp/DownloadSelectShopList?${parm}`;
    },
    changeTagSwitch(type) {
      if (type == 3) {
        if (this.dialogFormData.recommendedShopTag) {
          this.dialogFormData.newShopTag = true;
        }
      } else if (type == 2) {
        if (this.dialogFormData.newShopTag == false) {
          this.dialogFormData.recommendedShopTag = false;
        }
      }

    },
    addShop() {
      this.isShowEditDialog = true;
      this.dialogFormData = {
        shopID: null,
        bgImage: "",
        selectedShopTag: null,
        newShopTag: null,
        recommendedShopTag: null,
        rank: null,
      }
    },
    selectShopModel(giftId) {
      console.log("change", this.shopList);
      debugger;
      var selectShop = this.shopList.filter(e => e.shopID == giftId)[0];
      this.dialogFormData = Object.assign(this.dialogFormData, selectShop);
    },
    getShopList() {
      var self = this;
      GetShopList({ MallID: self.mallId }).then(response => {
        self.loading = false;
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          self.shopList = response.d.data;
        }
      });
    },
    submitForm() {
      var self = this;
      self.$refs.dialogFormData.validate(valid => {
        if (valid) {
          self.dialogFormData.MallID = self.mallId;
          self.loading = true;
          var selectShop = self.shopList.filter(e => e.shopID == self.dialogFormData.shopID)[0];
          self.dialogFormData = Object.assign(this.dialogFormData, selectShop);

          UpdateSelectShop(self.dialogFormData).then(response => {
            self.loading = false;
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "操作成功",
                  type: "success",
                  onClose: () => {
                    self.isShowEditDialog = false;
                    self.$refs.customTab.getList();
                  }
                });
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        }
      });
    },

    resetFun() {
      var st = this.searchData.sortType;
      this.searchData = {
        shopID: null,
        shopName: null,
        type: null,
        sortType: st
      };
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else if (status == 0) return "danger";
      else return "info";
    },
    orderStatusStrInit(status) {
      if (status == 1) return "正常";
      else if (status == 0) return "禁用";
      else return "未知";
    },
    changeStatus(rid, status) {
      var self = this;
      var message = "";
      if (status == 1) message = "启用";
      else if (status == 0) message = "禁用";
      else message = "删除";

      self
        .$confirm("此操作将会" + message + "该商户, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DeleteShopOrProduct({ selectID: rid, type: 1, status: status }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: message + "成功",
                  type: "success",
                  onClose: () => {
                    self.$refs.customTab.getList();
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
        .catch(() => { });

    },
    gotoEdit(id) {
      if (id) {
        this.$router.push(`ruleEdit?mallid=${this.mallId}&id=${id}`);
      } else {
        this.$router.push(`ruleEdit?mallid=${this.mallId}`);
      }
    },
    gotoRecord(id) {
      if (id) {
        this.$router.push(`PointDeductionList?mallid=${this.mallId}&id=${id}`);
      }
    }

  }
};
</script>
<style lang="scss" scoped></style>