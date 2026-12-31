<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form
            style="width: 1100px; margin: 0 auto"
            ref="form"
            label-width="230px"
            size="large"
          >
            <el-form-item label="申请编号 :" prop="id">
              <span>{{ mallApplyDetail.id }}</span>
            </el-form-item>
            <el-form-item label="申请时间 :" prop="createTime">
              <span>{{ mallApplyDetail.createTime }}</span>
            </el-form-item>
            <el-form-item label="申请人账号 :" prop="creater">
              <span>{{ mallApplyDetail.creater }}</span>
            </el-form-item>
            <el-form-item label="申请人姓名 :" prop="applicantName">
              <span>{{ mallApplyDetail.applicantName }}</span>
            </el-form-item>
            <el-form-item label="项目类型 :" prop="mallEntType">
              <span>{{ showEnumData.mallEntType[mallApplyDetail.mallEntType] }}</span>
            </el-form-item>
            <el-form-item label="项目名称 :" prop="mallName">
              <span>{{ mallApplyDetail.mallName }}</span>
            </el-form-item>
            <el-form-item label="英文名 :" prop="mallEnName">
              <span>{{ mallApplyDetail.mallEnName }}</span>
            </el-form-item>
            <el-form-item label="项目地址 :" prop="mallAddress">
              <span>{{ getAddress(mallApplyDetail, 1) }}</span>
            </el-form-item>
            <el-form-item label="地图坐标 :" prop="jwd">
              <span v-if="mallApplyDetail.mallLongitude"
                >经度 :{{ mallApplyDetail.mallLongitude }} 纬度 :{{
                  mallApplyDetail.mallLatitude
                }}</span
              >
            </el-form-item>
            <el-form-item label="客户主责区域 :" prop="signAreaId"
              ><span>{{ mallApplyDetail.signArea }}</span>
            </el-form-item>
            <el-form-item
              label="签约片区 :"
              prop="signAreaCity"
              v-show="mallApplyDetail.signAreaId == 3"
              ><span>{{ mallApplyDetail.signAreaCity }}</span>
            </el-form-item>
            <el-form-item label="项目分级 :"
              ><span>{{ mallApplyDetail.projectType }} </span>
            </el-form-item>
            <el-form-item label="项目能级 :">
              <span>{{ mallApplyDetail.projectLevel }} </span></el-form-item
            >
            <el-form-item label="项目类型 :">
              <span>{{ mallApplyDetail.itemTypePrimary }} </span>
              <span>{{ mallApplyDetail.itemTypeSecond }} </span>
            </el-form-item>
            <el-form-item label="商务经理 :" prop="bizManager">
              {{ mallApplyDetail.bizManager }}</el-form-item
            >
            <el-form-item label="客户负责人 :" prop="managerName">
              {{ mallApplyDetail.managerName }}
            </el-form-item>
            <el-form-item label="负责人职位 :" prop="managerPosition">
              {{ mallApplyDetail.managerPosition }}
            </el-form-item>
            <el-form-item label="负责人电话 :" prop="managerPhone">
              {{ mallApplyDetail.managerPhone }}</el-form-item
            >
            <el-form-item label="负责人邮箱 :" prop="managerEmail">
              {{ mallApplyDetail.managerEmail }}</el-form-item
            >
            <el-form-item label="客户对接人 :" prop="connectorName"
              >{{ mallApplyDetail.connectorName }}
            </el-form-item>
            <el-form-item label="对接人职位 :" prop="connectorPosition">
              {{ mallApplyDetail.connectorPosition }}</el-form-item
            >
            <el-form-item label="对接人电话 :" prop="connectorPhone">
              {{ mallApplyDetail.connectorPhone }}</el-form-item
            >
            <el-form-item label="对接人邮箱 :" prop="connectorEmail">
              {{ mallApplyDetail.connectorEmail }}</el-form-item
            >
            <template>
              <el-form-item label="运营区域 :" prop="optAreaId">
                {{ mallApplyDetail.optArea }}</el-form-item
              >
              <el-form-item
                label="运营片区 :"
                prop="optAreaCityId"
                v-if="mallApplyDetail.optAreaId == 3"
              >
                {{ mallApplyDetail.optAreaCity }}
              </el-form-item>
            </template>
            <template>
              <el-form-item label="项目经理 :" prop="projectManager"
                >{{ mallApplyDetail.projectManager }}
              </el-form-item>
              <el-form-item label="运营经理 :" prop="custManager"
                >{{ mallApplyDetail.custManager }}
              </el-form-item>
            </template>
            <el-form-item label="公司logo :" prop="comLogo">
              <img :src="mallApplyDetail.oriComLogo" class="image" />
            </el-form-item>
            <el-form-item label="客服电话 :" prop="comPhone">
              {{ mallApplyDetail.comPhone }}
            </el-form-item>
            <el-form-item label="公司名称 :" prop="comName">
              {{ mallApplyDetail.comName }}
            </el-form-item>
            <el-form-item label="公司地址 :" prop="comAddress"
              >{{ getAddress(mallApplyDetail, 2) }}
            </el-form-item>
            <el-form-item label="公司联系人姓名 :" prop="comLinkName"
              >{{ mallApplyDetail.comLinkName }}
            </el-form-item>
            <el-form-item label="联系人电话 :" prop="comLinkPhone">
              {{ mallApplyDetail.comLinkPhone }}
            </el-form-item>
            <el-form-item label="邮箱 :" prop="comEmail">
              {{ mallApplyDetail.comEmail }}
            </el-form-item>
            <el-form-item label="QQ :" prop="comQq"> {{ mallApplyDetail.comQq }} </el-form-item>
            <el-form-item label="合同信息 :" prop="contract"
              >{{ mallApplyDetail.contract }}
            </el-form-item>
            <el-form-item label="备注 :" prop="remark">
              {{ mallApplyDetail.remark }}
            </el-form-item>

            <el-form-item>
              <el-button type="primary" @click.prevent="goBack">关闭</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getMallApplyDetail } from "@/api/mallapply";
import { parseFilePath } from "@/utils/img";
import enumData from "@/utils/enum";
export default {
  data() {
    return {
      mallApplyDetail: {},
      showEnumData: ""
    };
  },
  created() {
    this.showEnumData = enumData;
    this.id = this.$route.query.id;
  },
  mounted() {
    this.getDetail();
  },
  methods: {
    async getDetail() {
      var req = {
        id: this.id
      };

      let res = await getMallApplyDetail(req);
      this.mallApplyDetail = res.d.data || {};
      this.loadPhoto();
    },
    getAddress(data, type) {
      if (type == 1 && data.mallAddress) {
        return (
          data.mallProvince + " " + data.mallCity + " " + data.mallDistrict + " " + data.mallAddress
        );
      }
      if (type == 2 && data.comAddress) {
        return (
          data.comProvince + " " + data.comCity + " " + data.comDistrict + " " + data.comAddress
        );
      }
    },
    loadPhoto() {
      if (this.mallApplyDetail.comLogo) {
        let file = parseFilePath(this.mallApplyDetail.comLogo);
        this.mallApplyDetail.oriComLogo = `${file.prev}`;
      }
    },
    goBack() {
      this.$router.push({
        name: "mallApplyList",
        query: { a: "1" }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 200px;
  height: 200px;
  line-height: 200px;
  text-align: center;
}
.avatar {
  width: 200px;
  height: 200px;
  display: block;
}
</style>
