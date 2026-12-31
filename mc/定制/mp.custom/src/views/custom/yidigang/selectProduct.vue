<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :ResetFun="resetFun" :SearchFun="getSelectProductList" :SortChangeFun="handleSortChange">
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
                <el-form-item label="商品ID">
                  <el-input placeholder="商品ID" v-model="searchData.productID" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="商品名称">
                  <el-input placeholder="商品名称" v-model="searchData.productName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商品类型">
                  <el-select v-model="searchData.type" clearable placeholder="商户类型" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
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
          <el-button plain size="small" @click="addProduct()" type="primary">新增商品</el-button>
          <el-button plain size="small" v-if="checkPermission('YDGMPSelectProductExport')" @click="Export()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="shopID" width="80" label="商户ID"></el-table-column>
          <el-table-column prop="shopName" label="商户名称"></el-table-column>
          <el-table-column prop="productID" width="80" label="商品ID"></el-table-column>
          <el-table-column prop="productName" label="商品名称"></el-table-column>
          <!-- <el-table-column prop="bgImage" width="100" label="背景图">
            <template slot-scope="{ row }">
              <img :src="formatImgUrl(row.bgImage, 0, 0)" style="width: 80px" />
            </template>
          </el-table-column> -->
          <el-table-column prop="starProductsTag" width="120" label="人气臻品">
            <template slot-scope="{ row }">
              <span>{{ row.starProductsTag == false ? "" : "是" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="newSeasonTag" width="120" label="当季上新">
            <template slot-scope="{ row }">
              <span>{{ row.newSeasonTag == false ? "" : "是" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="rank" width="80" label="权重" sortable="custom">
            <template slot-scope="{ row }">
              <el-link type="primary" icon="el-icon-edit-outline" @click="editProduct(row)">{{ row.rank }}</el-link>
            </template>
          </el-table-column>
          <el-table-column prop="status" label="状态">
              <template slot-scope="{ row }">
                <el-button type="success" v-if="row.status == 1" @click="changeStatus(row.id, 0)"
                  >启用</el-button
                >
                <el-button type="danger" v-if="row.status == null || row.status != 1" @click="changeStatus(row.id, 1)"
                  >禁用</el-button
                >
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
              <el-button type="text" size="small" @click="editProduct(row)">编辑 </el-button>
              <el-button type="text" size="small" @click=" changeStatus(row.id, -1) ">删除
              </el-button>
            </template>
          </el-table-column>
        </template>

      </customTable>
    </div>



    
    <el-dialog title="编辑商品" :visible.sync=" isShowEditDialog " width="800px" v-if=" isShowEditDialog ">
      <el-form :model=" dialogFormData " label-width="180px" ref="dialogFormData" v-loading="loading">

        <el-form-item label="商户：" prop="shopID" style="width:85%"
          :rules=" { required: true, message: '请选择商户', trigger: 'blur' } ">
          <el-select v-model=" dialogFormData.shopID " filterable @change=" selectShopModel" clearable placeholder="商户" style="width:85%">
            <el-option v-for="    item     in     shopList    " :key=" item.shopID " :label=" item.shopName "
              :value=" item.shopID ">
            </el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="商品：" prop="productID" style="width:85%"
          :rules=" { required: true, message: '请选择商品', trigger: 'blur' } ">
          <el-select v-model=" dialogFormData.productID " filterable @change=" selectProductModel" clearable placeholder="商品" style="width:85%">
            <el-option v-for="    item     in     productList    " :key=" item.id " :label=" item.name "
              :value=" item.id ">
            </el-option>
          </el-select>
        </el-form-item>

        <!-- <el-form-item label="背景图：" prop="bgImage" :rules=" { required: true, message: '请选择商户背景图', trigger: 'blur' } ">
          <custom-upload :height="500" :width=" 500 " :check=" false " :ShowSty=" { width: 250, height: 250 } "
            fKey="bgImage" v-model=" dialogFormData "></custom-upload>
          <span class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传尺寸为500*500PX的图片</span>
        </el-form-item> -->

        <el-form-item label="人气臻品：" prop="starProductsTag">
          <el-switch v-model=" dialogFormData.starProductsTag "></el-switch>
        </el-form-item>

        <el-form-item label="当季上新：" prop="newSeasonTag">
          <el-switch v-model=" dialogFormData.newSeasonTag "></el-switch>
        </el-form-item>
        
        <el-form-item label="权重：" prop="rank" style="width:85%">
          <el-input-number v-model="dialogFormData.rank" controls-position="right" :step="1" :step-strictly="true"
            :controls="false" :min="0"></el-input-number>
        </el-form-item>

      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click=" isShowEditDialog = false ">取 消</el-button>
        <el-button type="primary" @click=" submitForm() ">确定</el-button>
      </div>
    </el-dialog>




  </div>
</template>
  
  
<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";

import { mapGetters } from "vuex";
import { GetShopList, GetProductList, GetSelectProductList, UpdateSelectProduct, DeleteShopOrProduct } from "@/api/yidigang-api";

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
          label: "人气臻品"
        },
        {
          value: 2,
          label: "当季上新"
        }
      ],
      searchData: {
        shopID: null,
        shopName: null,
        type: null,
        productID: null,
        productName:null,
        sortType: null,
      },
      productList: [],
      shopList: [],
      isShowEditDialog: false,
      dialogFormData: {
        shopID:null,
        productID: null,
        bgImage:"",
        starProductsTag: null,
        newSeasonTag: null,
        rank: null,
      },
      loading: false,

    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getShopList();

  },
  methods: {
    getSelectProductList: GetSelectProductList,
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/YiDiGangMp/DownloadSelectProductList?${parm}`;
    },
    selectShopModel(shopID) {
      console.log("change", this.shopList);
      var selectShop = this.shopList.filter(e => e.shopID == shopID)[0];
      this.dialogFormData.shopID = selectShop.shopID;
      this.dialogFormData.shopName = selectShop.shopName;
      this.dialogFormData.productID = null;
      this.dialogFormData.productName = "";
      this.productList = [];
      this.getProductList(shopID);
    },
    selectProductModel(productID){
      var selectProduct = this.productList.filter(e => e.id == productID)[0];
      this.dialogFormData.productID = selectProduct.id;
      this.dialogFormData.productName = selectProduct.name;
      this.dialogFormData.shopID = selectProduct.shopID;
      this.dialogFormData.shopName = selectProduct.shopName;
      debugger
      console.log("change", this.dialogFormData);

    },
    addProduct(){
      this.isShowEditDialog = true;
      this.dialogFormData = {
        shopID:null,
        productID: null,
        bgImage:"",
        starProductsTag: null,
        newSeasonTag: null,
        rank: null,
      }

    },
    editProduct(row){
      this.isShowEditDialog = true,
      this.dialogFormData = _.cloneDeep(row);
      this.getProductList(row.shopID);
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
    getProductList(sid) {
      var self = this;
      GetProductList({ MallID: self.mallId, shopID: sid }).then(response => {
        self.loading = false;
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          self.productList = response.d.data;
        }
      });
    },
    submitForm() {
      var self = this;
      self.$refs.dialogFormData.validate(valid => {
        if (valid) {
          self.dialogFormData.MallID = self.mallId;
          self.loading = true;
          
          UpdateSelectProduct(self.dialogFormData).then(response => {
            self.loading = false;
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "操作成功",
                  type: "success",
                  onClose: () => {
                    self.isShowEditDialog = false;
                    self.$refs.customTab.getList();
                    // window.location.reload();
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
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    resetFun() {
      var st = this.searchData.sortType;
      this.searchData = {
        shopID: null,
        shopName: null,
        type: null,
        productID: null,
        productName:null,
        sortType: st,
      };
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
        .$confirm("此操作将会" + message + "该商品, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DeleteShopOrProduct({ selectID: rid, type: 2, status: status }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                  self.$message({
                    message: message + "成功",
                    type: "success",
                    onClose: () => {
                      this.$refs.customTab.getList();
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