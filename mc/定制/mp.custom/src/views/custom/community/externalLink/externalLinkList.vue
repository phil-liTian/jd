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
                <el-form-item label="商户Id">
                  <el-input
                    placeholder="输入商家名称或商家id"
                    v-model="searchData.ShopName"
                    clearable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="内容类型">
                  <el-select v-model="searchData.Type" clearable style="width:100%">
                    <el-option :label="'商户'" :value="1"></el-option>
                    <el-option :label="'公共'" :value="2"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="addLink" type="primary">新增</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="ID" label="编号" align="center"></el-table-column>
            <el-table-column prop="Type" label="内容类型" align="center">
              <template slot-scope="{ row }">
                {{ row.Type == 1 ? "商户" : row.Type == 2 ? "公共" : "未知" }}
              </template>
            </el-table-column>
            <el-table-column prop="Thumbnail" label="缩略图">
              <template slot-scope="{ row }">
                <img :src="formatImgUrl(row.Thumbnail, 0, 0)" style="width: 80px" />
              </template>
            </el-table-column>
            <el-table-column prop="ShopName" label="商户名称">
              <template slot-scope="{ row }">
                {{ row.Type == 1 ? row.ShopInfo.Name : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="ShopId" label="商户id">
              <template slot-scope="{ row }">
                {{ row.Type == 1 ? row.ShopInfo.Id : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="Title" label="标题"></el-table-column>
            <!-- <el-table-column prop="CreateTime" label="创建时间"></el-table-column>
            <el-table-column prop="UpdateTime" label="更新时间/操作人">
              <template slot-scope="{ row }">
                {{row.UpdateTime}}/{{row.UpdatorId}}
              </template>
            </el-table-column> -->
            <el-table-column label="操作" width="250" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row.ID)">编辑</el-button>
                <el-button type="text" size="small" @click="delLink(row.ID)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
    <el-dialog
      :title="dialogTitle"
      :visible.sync="isShowEditDialog"
      width="60%"
      v-if="isShowEditDialog"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item label="内容类型">
          <el-select v-model="dialogFormData.Type" clearable>
            <el-option :label="'商户'" :value="1"></el-option>
            <el-option :label="'公共'" :value="2"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="商户名称" v-if="dialogFormData.Type == 1">
          <el-select v-model="dialogFormData.ShopId" clearable filterable @change="changeShop">
            <el-option
              v-for="item in shopData"
              :value="item.id"
              :label="`${item.name}【${item.id}】`"
              :key="item.id"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="商户Id" v-if="dialogFormData.ShopId">
          {{ dialogFormData.ShopId }}
        </el-form-item>
        <el-form-item
          label="标题："
          prop="Title"
          class="wd-700"
          :rules="[{ required: true, message: '请填写标题', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.Title"></el-input>
        </el-form-item>

        <el-form-item
          label="图片："
          prop="Thumbnail"
          :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]"
        >
          <custom-upload
            :height="120"
            :width="120"
            :check="false"
            :ShowSty="{
              width: 120,
              height: 120
            }"
            fKey="Thumbnail"
            v-model="dialogFormData"
            tipwidth="375px"
          ></custom-upload>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >建议上传尺寸为120PX*120PX的图片</span
          >
        </el-form-item>
        <el-form-item label="打开内容：" prop="systemId">
          <custom-system
            ref="editSys"
            :sysId="dialogFormData.SystemId"
            v-model="dialogFormData.SystemId"
          ></custom-system>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="saveLink">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";
import { formatImgUrl } from "@/utils";
import { getExternalLinkList, updateExternalLink, getExternalLink,deleteExternalLink } from "@/api/community-api";
import { GetShops } from "@/api/shjl-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customUpload, customSystem },
  data() {
    return {
      searchData: {
        ShopName: "",
        type: "",
        pageIndex: 1,
        pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      isShowEditDialog: false,
      isShowEditRankDialog: false,
      dialogFormData: {
        Name: "",
        Thumbnail: "",
        TagNo: "",
        Id: ""
      },
      dialogTitle: "",
      shopData: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
    this.getShopData();
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    changeShop(id) {
      if (id) {
        var shop = this.shopData.find(x => x.id == id);
        if (shop) {
          this.dialogFormData.ShopId = shop.id;
          this.dialogFormData.ShopName = shop.name;
        }
      } else {
        this.dialogFormData.ShopId = "";
        this.dialogFormData.ShopName = "";
      }
    },
    reset() {
      this.searchData.pageIndex = 1;
      this.searchData.pageSize = 10;
    },
    async getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getExternalLinkList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      debugger;
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    delLink(id) {
      debugger
      this.$confirm("此操作将会删除该标签, 是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          deleteExternalLink({ id: id, status: -1 }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "删除成功!"
              });
              this.getList(1);
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => {});
    },
    addLink() {
      this.dialogFormData = {
        Id: "",
        Type: 2,
        Title: "",
        ShopId: "",
        ShopName: "",
        Thumbnail: "",
        SystemId: ""
      };
      this.isShowEditDialog = true;
      this.dialogTitle = "新增跳转";
    },
    saveLink() {
      this.$refs.dialogFormData.validate(async valid => {
        if (valid) {
          var sysData = await this.$refs.editSys.getSysfunctionData();
          this.dialogFormData.Url = sysData.Url;
          this.dialogFormData.SystemId = sysData.SysId;
          this.dialogFormData.SystemDesc = sysData.ResDesc;
          if (this.dialogFormData.Type == 2) {
            this.dialogFormData.ShopInfo = {};
          } else if (this.dialogFormData.Type == 1) {
            this.dialogFormData.ShopInfo = {
              Id: this.dialogFormData.ShopId,
              Name: this.dialogFormData.ShopName
            };
          } else {
            this.$message.error("参数异常");
          }
          updateExternalLink(this.dialogFormData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getList();
                this.isShowEditDialog = false;
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    modifyRank(id) {
      GetLabel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = {
            Name: res.d.data.Name,
            Id: res.d.data.id,
            Rank: res.d.data.Rank,
            IsModifyRank: true
          };
          this.isShowEditDialog = true;
          this.dialogTitle = "修改权重";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
      });
    },
    edit(id) {
      getExternalLink({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = {
            ...res.d.data,
            ShopId: "",
            ShopName: ""
          };
          if (this.dialogFormData.Type == 1) {
            this.dialogFormData.ShopId = this.dialogFormData.ShopInfo.Id;
            this.dialogFormData.ShopName = this.dialogFormData.ShopInfo.Name;
            this.changeShop(this.dialogFormData.ShopId);
          }
          this.isShowEditDialog = true;
          this.dialogTitle = "编辑跳转";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
      });
    },
    getShopData() {
      GetShops({}).then(response => {
        this.shopData = response.data.data;
      });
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
</style>
