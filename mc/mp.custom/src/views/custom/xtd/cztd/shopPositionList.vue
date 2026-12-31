<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="商户简称：">
                  <el-input v-model="searchData.shopShortName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商户：">
                  <el-select v-model="searchData.shopID" clearable filterable>
                    <el-option v-for="item in shopData" :value="item.id" :label="`${item.name}【${item.id}】`"
                      :key="item.id"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态：">
                  <el-select v-model="searchData.Status" placeholder="请选择" clearable>
                    <el-option label="已上线" :value="1"> </el-option>
                    <el-option label="已下线" :value="0"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="模版类型：">
                  <el-select v-model="searchData.versionType" placeholder="请选择" clearable>
                    <el-option label="A模版" :value="1"> </el-option>
                    <el-option label="B模版" :value="2"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button size="small" type="primary" plain @click="addMap()">地图配置</el-button>
          <el-button size="small" type="primary" plain @click="addMerchant()">新增商户配置</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="id" label="唯一编号" width="80" align="center"></el-table-column>
            <el-table-column prop="shopName" label="商户名称" width="280"> \
              <template slot-scope="{ row }">
                {{ `${row.shopName}【${row.shopID}】` }}
              </template>
            </el-table-column>
            <el-table-column prop="shopShortName" label="商户简称" width="100"> </el-table-column>
            <el-table-column prop="versionType" label="版本类型" width="100">
              <template slot-scope="{ row }">
                {{ row.versionType == 1 ? "A版本" : row.versionType == 2 ? "B版本" : "-" }}
              </template>
            </el-table-column>
            <el-table-column prop="locX" label="坐标X" width="80"> </el-table-column>
            <el-table-column prop="locY" label="坐标Y" width="80"> </el-table-column>
            <el-table-column prop="sysDesc" label="跳转描述" width="180">
              <template slot-scope="{ row }">
                {{ isNullOrEmpty(row.url) ? "" : row.sysDesc }}
              </template>
            </el-table-column>
            <el-table-column prop="url" label="打开链接" width="300"> </el-table-column>

            <el-table-column label="状态" width="100">
              <template slot-scope="{ row }">
                {{ row.status == 1 ? "已上线" : "未上线" }}
              </template>
            </el-table-column>

            <el-table-column prop="createTime" label="创建时间" width="200">
              <template slot-scope="{ row }">
                {{ $moment(row.createTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>

            <el-table-column prop="updateTime" label="修改人/修改时间" width="300">
              <template slot-scope="{ row }">
                {{ `${row.updator}/${$moment(row.updateTime).format("YYYY-MM-DD HH:mm:ss")}` }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" width="200" label="操作" fixed="right" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="editMerchant(row.id)">编辑</el-button>
                <el-button type="text" size="small" @click="offMerchant(row.id, row.shopName)"
                  v-if="row.status == 1">下线</el-button>
                <el-button type="text" size="small" @click="onlineMerchant(row.id, row.shopName)"
                  v-if="row.status != 1">上线</el-button>
                <el-button type="text" size="small" @click="deleteMerchant(row.id, row.shopName)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            :limit.sync="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>


    <!-- /** 弹框视图 */ -->
    <el-dialog :visible.sync="dialogEditMerchantInfoVisible" title="编辑商户配置">
      <el-form :model="editMerchantInfo" v-loading="confirmLoading" label-position="right" label-width="180px"
        ref="editMerchantInfo">
        <el-row :gutter="24">
          <el-col :span="24">
            
            <el-form-item label="版本类型：" prop="versionType" :rules="{ required: true, message: '请选择版本类型', trigger: 'change' }">
              <el-select v-model="editMerchantInfo.versionType" placeholder="请选择版本类型" style="width: 200px">
                <el-option label="A版本" :value="1"></el-option>
                <el-option label="B版本" :value="2"></el-option>
              </el-select>
            </el-form-item>
            
            <el-form-item label="商户：" v-if="editMerchantInfo.id <= 0" :rules="{ required: true, message: '请选择商户', trigger: 'blur' }">
              <el-select v-model="editMerchantInfo.shopID" clearable filterable @change="changeShop">
                <el-option v-for="item in shopData" :value="item.id" :label="`${item.name}【${item.id}】`"
                  :key="item.id"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="商户ID：" prop="shopID" v-if="editMerchantInfo.shopID > 0">
              <span>{{ editMerchantInfo.shopID }}</span>
            </el-form-item>
            <el-form-item label="商户名称：" prop="shopName" v-if="editMerchantInfo.shopID > 0">
              <span>{{ editMerchantInfo.shopName }}</span>
            </el-form-item>

            <el-form-item label="商户简称：" prop="shopShortName">
              <el-input v-model="editMerchantInfo.shopShortName" placeholder="请输入商户简称"  style="width: 200px" ></el-input>
            </el-form-item>

            <el-form-item label="坐标X：" prop="locX" :rules="{ required: true, message: '请输入坐标轴Y的值', trigger: 'blur' }">
              <el-input v-model="editMerchantInfo.locX" placeholder="请输入坐标轴Y的值" style="width: 200px" type="number">
              </el-input>
            </el-form-item>

            <el-form-item label="坐标Y：" prop="locY" :rules="{ required: true, message: '请输入坐标轴Y的值', trigger: 'blur' }">
              <el-input v-model="editMerchantInfo.locY" placeholder="请输入坐标轴Y的值" style="width: 200px" type="number">
              </el-input>
            </el-form-item>

            <el-form-item label="打开内容：" prop="sysID" label-width="120px">
              <custom-system ref="editSys" :key="editMerchantInfo.sysID" :sysId="editMerchantInfo.sysID" v-model="editMerchantInfo.sysID"></custom-system>
            </el-form-item>

          </el-col>

        </el-row>

        <el-form-item>
          <el-button type="primary" @click="saveEditMerchantInfo()">保存</el-button>
          <el-button @click="dialogEditMerchantInfoVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>


    <el-dialog :visible.sync="dialogEditMapInfoVisible" title="编辑地图配置">
      <el-form :model="editMapInfo" v-loading="confirmMapLoading" label-position="right" label-width="150px"
        ref="editMapInfo">
        <el-row :gutter="24">
          <el-col :span="20">

            <el-form-item label="A版本名称：" prop="versionNameA">
              <el-input v-model="editMapInfo.versionNameA" placeholder="请输入A版本名称" style="width: 300px"></el-input>
            </el-form-item>
            
            <el-form-item label="A版本地图：" prop="imageUrlA"
              :rules="[{ required: true, message: '请选择A版本地图', trigger: 'change' }]">
              <custom-upload :height="775" :width="1269" :check="false" :ShowSty="{
                width: 318,
                height: 194
              }" fKey="imageUrlA" v-model="editMapInfo"></custom-upload>
              <span class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传图片宽度尺寸为1269PX*775PX的图片</span>
            </el-form-item>

            
            <el-form-item label="A版本背景图片：" prop="backgroundImageUrlA">
              <custom-upload :height="775" :width="1269" :check="false" :ShowSty="{
                width: 318,
                height: 194
              }" fKey="backgroundImageUrlA" v-model="editMapInfo"></custom-upload>
              <span class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传图片宽度尺寸为1269PX*775PX的图片</span>
            </el-form-item>


            <el-form-item label="B版本名称：" prop="versionNameB">
              <el-input v-model="editMapInfo.versionNameB" placeholder="请输入B版本名称" style="width: 300px"></el-input>
            </el-form-item>


            <el-form-item label="B版本地图：" prop="imageUrlB"
              :rules="[{ required: true, message: '请选择B版本地图', trigger: 'change' }]">
              <custom-upload :height="775" :width="1269" :check="false" :ShowSty="{
                width: 318,
                height: 194
              }" fKey="imageUrlB" v-model="editMapInfo"></custom-upload>
              <span class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传图片宽度尺寸为1269PX*775PX的图片</span>
            </el-form-item>


            <el-form-item label="B版本背景图片：" prop="backgroundImageUrlB">
              <custom-upload :height="775" :width="1269" :check="false" :ShowSty="{
                width: 318,
                height: 194
              }" fKey="backgroundImageUrlB" v-model="editMapInfo"></custom-upload>
              <span class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传图片宽度尺寸为1269PX*775PX的图片</span>
            </el-form-item>
          </el-col>

        </el-row>

        <el-form-item>
          <el-button type="primary" @click="saveEditMapInfo()">保存</el-button>
          <el-button @click="dialogEditMapInfoVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>

  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-systemV2";

import {
  GetMerchantMapConfig,
  SaveMerchantMapConfig,
  GetMerchantPositionList,
  GetMerchantPositionDetail,
  ChangeMerchantPositionStatus,
  SaveMerchantPositionDetail,

  getShopInfo
} from "@/api/xtd-api";
import { mapGetters } from "vuex";
import { GetShops } from "@/api/shjl-api";
export default {
  components: { Pagination, customSystem, customUpload },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        shopShortName: "",
        shopID: "",
        status: "",
        versionType: ""
      },
      editMerchantInfo: {
        id: 0,
        shopID: null,
        shopName: "",
        shopShortName: "",
        url: "",
        sysID: "",
        sysDesc: "",
        locX: null,
        locY: null,
        versionType: null
      },
      editMapInfo: {
        versionNameA: "",
        versionNameB: "",
        imageUrlA: "",
        imageUrlB: "",
        backgroundImageUrlA: "",
        backgroundImageUrlB: ""
      },
      shopData: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      statusEnum: {
        1: "已上线",
        0: "已下线"
      },
      dialogEditMerchantInfoVisible: false,
      dialogEditMapInfoVisible: false,
      confirmLoading: false,
      confirmMapLoading: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  watch: {
    dialogEditMerchantInfoVisible(newVal) {
      // 当弹框关闭时，重置表单数据
      if (!newVal) {
        this.resetEditMerchantInfo();
      }
    }
  },
  mounted() {
    this.getList();
    this.getShopData();
  },
  methods: {
    resetEditMerchantInfo() {
      // 重置编辑商户信息表单数据到初始状态
      this.editMerchantInfo = {
        id: 0,
        shopID: null,
        shopName: "",
        shopShortName: "",
        url: "",
        sysID: "",
        sysDesc: "",
        locX: null,
        locY: null,
        versionType: null
      };
      
      // 如果有表单引用，重置表单校验状态
      if (this.$refs.editMerchantInfo) {
        this.$refs.editMerchantInfo.resetFields();
      }
    },
    async saveEditMerchantInfo() {
      var sysData = await this.$refs.editSys.getSysfunctionData();

      this.$refs.editMerchantInfo.validate(valid => {
        if (valid) {
          this.editMerchantInfo.sysID = sysData.SysId;
          this.editMerchantInfo.sysDesc = sysData.ResDesc;
          this.editMerchantInfo.url = sysData.Url;
          SaveMerchantPositionDetail({ ...this.editMerchantInfo }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("操作成功!");
                this.getList(1);
                this.dialogEditMerchantInfoVisible = false;
              } else {
                this.$message.error(response.d.msg || "网络异常，请稍后重试！");
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        }
      });
    },
    saveEditMapInfo() {
      this.$refs.editMapInfo.validate(valid => {
        if (valid) {
          SaveMerchantMapConfig({ ...this.editMapInfo }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("操作成功!");
                this.dialogEditMapInfoVisible = false;
              } else {
                this.$message.error(response.d.msg || "网络异常，请稍后重试！");
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        }
      });
    },
    addMerchant() {
      this.getShopData();
      this.editMerchantInfo = _.cloneDeep({
        id: 0,
        shopID: null,
        shopName: "",
        shopShortName: "",
        url: "",
        sysID: "",
        sysDesc: "",
        locX: null,
        locY: null,
        versionType: null
      });
      this.dialogEditMerchantInfoVisible = true;
    },
    addMap() {
      GetMerchantMapConfig({ }).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1) {
            if(response.d.data != null){
              this.editMapInfo = _.cloneDeep({ ...response.d.data });
            }
            this.dialogEditMapInfoVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试！");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试！");
        }
      });
    },
    changeShop(shopID) {
      if (shopID) {
        getShopInfo({ id: shopID }).then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1) {
              this.editMerchantInfo = {
                ...this.editMerchantInfo,
                ...{ shopID: response.d.data.ShopId, shopName: response.d.data.ShopName }
              };
            } else {
              this.$message.error(response.d.msg || "网络异常，请稍后重试！");
            }
          } else {
            this.$message.error(response.e || "网络异常，请稍后重试！");
          }
        });
      }
    },
    getShopData() {
      GetShops({}).then(response => {
        this.shopData = response.data.data;
      });
    },
    editMerchant(id) {
      this.getShopData();
      GetMerchantPositionDetail({ Id: id }).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1) {
            this.editMerchantInfo = _.cloneDeep({ ...response.d.data });
            this.dialogEditMerchantInfoVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试！");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试！");
        }
      });
    },
    deleteMerchant(id, name) {
      this.$confirm(`将对【${name}】执行删除操作, 是否确认?`, "删除", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          ChangeMerchantPositionStatus({ id: id, status: -1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("删除成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => { });
    },
    offMerchant(id, name) {
      this.$confirm(`将对【${name}】执行下线操作, 是否确认?`, "下线", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          ChangeMerchantPositionStatus({ id: id, status: 0 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("下线成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => { });
    },
    onlineMerchant(id, name) {
      this.$confirm(`将对【${name}】执行上线操作, 是否确认?`, "上线", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          ChangeMerchantPositionStatus({ id: id, status: 1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("上线成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => { });
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }

      GetMerchantPositionList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
        //判断是否为空字符或null
        isNullOrEmpty(value) {
      if (value == null || String.prototype.trim.call(value) === "") {
        return true;
      }
      else {
        return false;
      }
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}

.max {
  width: 100%;
}

.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}

.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>