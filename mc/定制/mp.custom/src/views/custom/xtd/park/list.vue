<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title || '停车场配置' }}</h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :ResetFun="resetFun"
        :SearchFun="loadPageList"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="120px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="停车场名称">
                  <el-input placeholder="请输入停车场名称" v-model="searchData.parkName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.status" placeholder="全部" style="width: 100%" clearable>
                    <el-option label="启用" :value="1"></el-option>
                    <el-option label="禁用" :value="0"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="openEdit(null)" type="primary">新增停车场</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="parkName" label="停车场名称" min-width="180"></el-table-column>
          <el-table-column prop="parkCode" label="外部编号" min-width="150"></el-table-column>
          <el-table-column prop="latitude" label="纬度" min-width="120"></el-table-column>
          <el-table-column prop="longitude" label="经度" min-width="120"></el-table-column>
          <el-table-column label="封面图片" min-width="120">
            <template slot-scope="{ row }">
              <el-image
                v-if="row.coverImage"
                :src="formatImgUrl(row.coverImage)"
                style="width: 60px; height: 60px; object-fit: cover"
                fit="cover"
                :preview-src-list="[formatImgUrl(row.coverImage)]"
              ></el-image>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column label="状态" min-width="100">
            <template slot-scope="{ row }">
              <el-tag :type="row.status === 1 ? 'success' : 'danger'">
                {{ row.status === 1 ? '启用' : '禁用' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" fixed="right" width="160">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="openEdit(row)">编辑</el-button>
              <el-button
                type="text"
                size="small"
                :class="row.status === 1 ? 'danger-text' : ''"
                @click="toggleStatus(row)"
              >{{ row.status === 1 ? '禁用' : '启用' }}</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog
      :visible.sync="editFormVisible"
      :title="editForm.id ? '编辑停车场' : '新增停车场'"
      width="560px"
      v-if="editFormVisible"
      @close="editFormVisible = false"
    >
      <el-form :model="editForm" label-position="right" label-width="100px" ref="editForm" :rules="rules">
        <el-form-item label="停车场名称" prop="parkName">
          <el-input v-model="editForm.parkName" placeholder="请输入停车场名称" maxlength="50" show-word-limit></el-input>
        </el-form-item>
        <el-form-item label="外部编号" prop="parkCode">
          <el-input v-model="editForm.parkCode" placeholder="请输入外部编号"></el-input>
        </el-form-item>
        <el-form-item label="经纬度" prop="longitude">
          <map-picker v-model="coordinateValue" />
        </el-form-item>
        <el-form-item label="封面图片" prop="coverImage">
          <custom-upload
            v-model="editForm"
            fKey="coverImage"
            :width="200"
            :height="120"
            :check="false"
            :ShowSty="{ width: 100, height: 60 }"
          ></custom-upload>
          <div class="tips">建议尺寸 200x120，支持 PNG / JPG / JPEG</div>
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button type="primary" @click="doSave()" :loading="saving">保存</el-button>
        <el-button @click="editFormVisible = false">取消</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import MapPicker from "@/components/MapPicker";
import { mapGetters } from "vuex";
import { formatImgUrl } from "@/utils";
import { getParkExtendPageList, saveParkExtend, updateParkExtendStatus } from "@/api/xtd-api";

export default {
  components: { customTable, customUpload, MapPicker },
  data() {
    return {
      searchData: { parkName: null, status: null, PageIndex: 1, PageSize: 20 },
      editFormVisible: false,
      saving: false,
      editForm: { id: 0, parkName: null, parkCode: null, latitude: null, longitude: null, coverImage: null },
      rules: {
        parkName: [{ required: true, message: "请输入停车场名称", trigger: "blur" }],
        longitude: [{
          validator: (rule, value, callback) => {
            if (value !== null && value !== "" && isNaN(Number(value))) {
              callback(new Error("经度必须为数字"));
            } else {
              callback();
            }
          },
          trigger: "blur"
        }]
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    // 地图选择器的坐标值，双向绑定到 editForm 的经纬度
    coordinateValue: {
      get() {
        return {
          longitude: this.editForm.longitude,
          latitude: this.editForm.latitude
        };
      },
      set(value) {
        if (value && value.longitude !== undefined && value.latitude !== undefined) {
          this.editForm.longitude = value.longitude;
          this.editForm.latitude = value.latitude;
        }
      }
    }
  },
  methods: {
    formatImgUrl(path) {
      return formatImgUrl(path);
    },
    resetFun() {
      this.searchData = { parkName: null, status: null, PageIndex: 1, PageSize: 20, MallID: this.mallId };
    },
    loadPageList(data) {
      return getParkExtendPageList({ ...data, MallID: this.mallId });
    },
    openEdit(row) {
      if (row) {
        this.editForm = {
          id: row.id,
          parkName: row.parkName,
          parkCode: row.parkCode,
          latitude: row.latitude,
          longitude: row.longitude,
          coverImage: row.coverImage
        };
      } else {
        this.editForm = { id: 0, parkName: null, parkCode: null, latitude: null, longitude: null, coverImage: null };
      }
      this.editFormVisible = true;
    },
    doSave() {
      this.$refs.editForm.validate(valid => {
        if (!valid) return;
        this.saving = true;
        const params = {
          ...this.editForm,
          MallID: this.mallId,
          latitude: this.editForm.latitude !== null && this.editForm.latitude !== "" ? Number(this.editForm.latitude) : null,
          longitude: this.editForm.longitude !== null && this.editForm.longitude !== "" ? Number(this.editForm.longitude) : null
        };
        saveParkExtend(params)
          .then(res => {
            if (res.m === 1) {
              this.$message.success("保存成功");
              this.editFormVisible = false;
              this.$refs.customTab && this.$refs.customTab.queryHandler && this.$refs.customTab.queryHandler();
            } else {
              this.$message.error(res.e || "保存失败");
            }
          })
          .finally(() => {
            this.saving = false;
          });
      });
   },
    toggleStatus(row) {
      const newStatus = row.status === 1 ? 0 : 1;
      const label = newStatus === 1 ? "启用" : "禁用";
      this.$confirm("确认要" + label + "停车场【" + row.parkName + "】吗？", "提示", { type: "warning" }).then(() => {
        updateParkExtendStatus({ MallID: this.mallId, Id: row.id, Status: newStatus }).then(res => {
          if (res.m === 1) {
            this.$message.success(label + "成功");
            this.$refs.customTab && this.$refs.customTab.queryHandler && this.$refs.customTab.queryHandler();
          } else {
            this.$message.error(res.e || label + "失败");
          }
        });
      });
    }
  },
  created() {
    this.searchData.MallID = this.mallId;
  }
};
</script>

<style scoped>
.danger-text {
  color: #f56c6c;
}
.tips {
  color: #999;
  font-size: 12px;
  line-height: 1.5;
}
</style>