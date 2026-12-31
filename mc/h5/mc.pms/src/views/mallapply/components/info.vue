<template>
  <div>
    <el-form
      style="width: 1200px; margin: 0 auto"
      ref="form"
      :model="form"
      :rules="2 == mallEntType ? rules : formalRules"
      label-width="230px"
      size="large"
      v-show="isEdit"
    >
      <el-form-item label="申请人姓名 " prop="applicantName">
        <el-input
          v-model="form.applicantName"
          clearable
          placeholder="请输入申请人姓名"
          class="wd-500"
          maxlength="30"
          show-word-limit
        ></el-input>
      </el-form-item>
      <el-form-item label="项目名称 " prop="mallName">
        <el-input
          v-model="form.mallName"
          clearable
          placeholder="请输入项目名称，规范命名，提高工单通过率"
          class="wd-500"
          maxlength="30"
        ></el-input>
        <el-popover placement="top-start" width="400" trigger="hover" content="">
          <div>
            <p>命名规则：</p>
            <p>1）正式项目名称应为项目对外展示的名称，如项目公众号、小程序等平台的名称命名</p>
            <p>2）正式项目名称中不可有带有标注性质的文字内容，如“正式”、“线上项目”等</p>
            <p class="mg-b-20">3）测试项目可通过“项目名称（测试）”的方法标注</p>
            <p>示例：</p>
            <p>正式项目：XX购物中心</p>
            <p>测试项目：XX购物中心（测试）</p>
          </div>
          <i slot="reference" class="el-icon-question mg-l-10"></i>
        </el-popover>
      </el-form-item>
      <el-form-item label="英文名 " prop="mallEnName">
        <el-input
          v-model="form.mallEnName"
          clearable
          placeholder="请输入英文名"
          class="wd-500"
          maxlength="30"
        ></el-input>
      </el-form-item>

      <el-form-item label="项目地址 " prop="mallProCiDi">
        <el-select
          v-model="form.mallProvinceId"
          placeholder="请选择省市"
          style="width: 20%"
          @change="selectProvinceHandle(1, $event)"
        >
          <el-option
            v-for="item in provinceList"
            :key="item.id"
            :label="item.name"
            :value="item.id"
          />
        </el-select>
        <el-select
          v-model="form.mallCityId"
          placeholder="请选择城市"
          class="mg-l-10"
          style="width: 30%"
          @change="selectCityHandle(1, $event)"
        >
          <el-option v-for="item in cityList" :key="item.id" :label="item.name" :value="item.id" />
        </el-select>
        <el-select
          v-if="districtList.length"
          v-model="form.mallDistrictId"
          placeholder="请选择区县"
          class="mg-l-10"
          style="width: 30%"
          @change="selectDistrictHadle(1, $event)"
          @visible-change="$forceUpdate()"
        >
          <el-option
            v-for="item in districtList"
            :key="item.id"
            :label="item.name"
            :value="item.id"
          />
        </el-select>
        <br />
      </el-form-item>
      <el-form-item label="" prop="mallAddress">
        <el-input
          v-model="form.mallAddress"
          clearable
          placeholder="请输入项目详细地址"
          class="wd-500"
          maxlength="200"
        ></el-input>
      </el-form-item>
      <el-form-item label="地图坐标 " prop="jwd">
        <el-input
          v-model="form.mallLongitude"
          clearable
          placeholder="请输入经度 "
          class="wd-200"
          maxlength="15"
        ></el-input>
        <el-input
          v-model="form.mallLatitude"
          clearable
          placeholder="请输入纬度 "
          class="wd-200 mg-l-20"
          maxlength="15"
        ></el-input>
        <el-button type="primary" icon="el-icon-location" class="mg-l-20" @click="setMapHandle"
          >设置地图坐标</el-button
        >
      </el-form-item>
      <el-form-item label="客户主责区域 " prop="signAreaId">
        <el-select
          v-model="form.signAreaId"
          placeholder="请选择客户主责区域"
          class="wd-500"
          @change="chooseSignAreaId"
        >
          <el-option
            v-for="item in signAreaIdOptions"
            :key="item.code"
            :label="item.name"
            :value="Number(item.code)"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="签约片区 " prop="signAreaCityId" v-if="form.signAreaId == 3">
        <el-select
          v-model="form.signAreaCityId"
          placeholder="请选择签约片区"
          class="wd-500"
          @visible-change="$forceUpdate()"
        >
          <el-option
            v-for="item in signAreaCityIdOptions"
            :key="item.code"
            :label="item.name"
            :value="Number(item.code)"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="项目分级 " prop="projectTypeId">
        <el-radio-group v-model="form.projectTypeId">
          <el-radio
            v-for="item in projectTypeIdOptions"
            :key="item.code"
            :label="Number(item.code)"
            :value="Number(item.code)"
            >{{ item.name }}</el-radio
          >
        </el-radio-group>
        <el-popover placement="top-start" width="550" trigger="hover" content="">
          <div>
            <p>项目分级标准：</p>
            <p>1、S级项目，单项目收入产出在区域排前10%，全国项目不超过80个</p>
            <p>2、A级项目，单项目收入产出在区域排前20%，全国项目不超过80个</p>
            <p>3、B级项目，单项目收入产出在区域排前20%-40%，能够购买一定运营产品服务</p>
            <p>4、C级项目，单项目收入产出在区域排40%以后的尾部客户</p>
          </div>
          <i slot="reference" class="el-icon-question mg-l-10"></i>
        </el-popover>
      </el-form-item>
      <el-form-item label="项目能级 " prop="projectLevelId">
        <el-radio-group v-model="form.projectLevelId">
          <el-radio
            v-for="item in projectLevelIdOptions"
            :key="item.code"
            :label="Number(item.code)"
            :value="Number(item.code)"
            >{{ item.name }}</el-radio
          >
        </el-radio-group>
      </el-form-item>
      <el-form-item label="项目类型 " prop="itemTypePrimaryId">
        <el-select
          v-model="form.itemTypePrimaryId"
          placeholder="一级分类"
          style="width: 30%"
          @change="selectItemTypePrimary($event)"
          @visible-change="$forceUpdate()"
        >
          <el-option
            v-for="item in itemPrimaryOptions"
            :key="item.code"
            :label="item.name"
            :value="Number(item.code)"
          />
        </el-select>
        <el-select
          v-model="form.itemTypeSecondId"
          v-if="form.itemTypePrimaryId == 1"
          placeholder="二级分类"
          class="mg-l-10"
          style="width: 30%"
          @change="selectItemTypeSecond($event)"
          @visible-change="$forceUpdate()"
        >
          <el-option
            v-for="item in itemSecondOptions"
            :key="item.code"
            :label="item.name"
            :value="Number(item.code)"
          />
        </el-select>
        <el-popover placement="top-start" width="400" trigger="hover" content="">
          <div>
            <p>实体商业：有实体线下建筑的商业，包括：购物中心，百货，奥特莱斯，专业市场，商超</p>
            <p>平台：内部建设的项目，如：金币乐园</p>
            <p>
              虚拟：项目没有实际线下业务，仅搭建线上平台。举例：和我们已经合作了一个项目，客户又希望做一个电商，需要重新创建项目用于电商使用。
            </p>
            <p>其他：除以上类型以外的合作项目</p>
          </div>
          <i slot="reference" class="el-icon-question mg-l-10"></i>
        </el-popover>
      </el-form-item>
      <el-form-item label="商务经理 " prop="bizManagerVal">
        <el-select
          v-model="form.bizManagerVal"
          placeholder="请输入商务经理"
          clearable
          filterable
          class="wd-500"
          @change="handleCus($event, 'bizManager')"
        >
          <el-option
            v-for="item in managerOptions"
            :key="item.id"
            :label="`[${item.name}]${item.realName || item.nickName}`"
            :value="`${item.id}__${item.name}__${item.realName || item.nickName}`"
          >
          </el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="客户负责人" prop="managerName">
        <el-input
          v-model="form.managerName"
          clearable
          placeholder="请输入客户负责人"
          class="wd-500"
          maxlength="20"
        ></el-input>
      </el-form-item>
      <el-form-item label="负责人职位 " prop="managerPosition">
        <el-input
          v-model="form.managerPosition"
          clearable
          placeholder="请输入负责人职位"
          class="wd-500"
          maxlength="20"
        ></el-input>
      </el-form-item>
      <el-form-item label="负责人电话 " prop="managerPhone">
        <el-input
          v-model="form.managerPhone"
          clearable
          placeholder="请输入负责人电话"
          class="wd-500"
          maxlength="20"
        ></el-input>
      </el-form-item>
      <el-form-item label="负责人邮箱 " prop="managerEmail">
        <el-input
          v-model="form.managerEmail"
          clearable
          placeholder="请输入负责人邮箱"
          class="wd-500"
          maxlength="60"
        ></el-input>
      </el-form-item>
      <el-form-item label="客户对接人 " prop="connectorName">
        <el-input
          v-model="form.connectorName"
          clearable
          placeholder="请输入客户对接人"
          class="wd-500"
          maxlength="20"
        ></el-input>
      </el-form-item>
      <el-form-item label="对接人职位 " prop="connectorPosition">
        <el-input
          v-model="form.connectorPosition"
          clearable
          placeholder="请输入对接人职位"
          class="wd-500"
          maxlength="20"
        ></el-input>
      </el-form-item>
      <el-form-item label="对接人电话 " prop="connectorPhone">
        <el-input
          v-model="form.connectorPhone"
          clearable
          placeholder="请输入对接人电话"
          class="wd-500"
          maxlength="20"
        ></el-input>
      </el-form-item>
      <el-form-item label="对接人邮箱 " prop="connectorEmail">
        <el-input
          v-model="form.connectorEmail"
          clearable
          placeholder="请输入对接人邮箱"
          class="wd-500"
          maxlength="60"
        ></el-input>
      </el-form-item>
      <template v-if="stepnum >= 3">
        <el-form-item label="运营区域 " prop="optAreaId">
          <el-select
            v-model="form.optAreaId"
            placeholder="请选择运营区域"
            class="wd-500"
            clearable=""
            @change="chooseOptAreaId"
          >
            <el-option
              v-for="item in optAreaIdOptions"
              :key="item.code"
              :label="item.name"
              :value="Number(item.code)"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="运营片区 " prop="optAreaCityId" v-if="form.optAreaId == 3">
          <el-select
            v-model="form.optAreaCityId"
            placeholder="请选择运营片区"
            class="wd-500"
            @visible-change="$forceUpdate()"
          >
            <el-option
              v-for="item in optAreaCityIdOptions"
              :key="item.code"
              :label="item.name"
              :value="Number(item.code)"
            />
          </el-select>
        </el-form-item>
      </template>
      <template v-if="stepnum == 4">
        <el-form-item label="项目经理 " prop="projectManagerVal">
          <el-select
            v-model="form.projectManagerVal"
            placeholder="请输入项目经理"
            clearable
            filterable
            class="wd-500"
            @change="handleCus($event, 'projectManager')"
          >
            <el-option
              v-for="item in managerOptions"
              :key="item.id"
              :label="`[${item.name}]${item.realName || item.nickName}`"
              :value="`${item.id}__${item.name}__${item.realName || item.nickName}`"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="项目类型 " prop="projectGroupType">
          <el-radio-group v-model="form.projectGroupType" @change="chooseGroupType">
            <el-radio :label="1">单项目</el-radio>
            <el-radio :label="2">集团项目</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="所属集团 " prop="groupId" v-if="form.projectGroupType == 2">
          <el-select
            v-model="form.groupId"
            class="wd-500"
            clearable
            placeholder="请选择所属集团"
            @visible-change="$forceUpdate()"
          >
            <el-option
              v-for="item in groupList"
              :key="item.id"
              :label="'[' + item.id + ']' + item.name"
              :value="item.id"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="CRM类型" prop="crmType" v-show="form.projectGroupType == 1">
          <el-radio-group v-model="form.crmType">
            <!-- <el-radio :label="1">云CRM1.0</el-radio> -->
            <el-radio :label="3">云CRM2.0</el-radio>
            <el-radio :label="6">云CRM3.0</el-radio>
            <el-radio :label="4">私有化CRM2.0</el-radio>
            <el-radio :label="5">私有化CRM3.0</el-radio>
            <el-radio :label="2">第三方CRM</el-radio>
          </el-radio-group>
        </el-form-item>
      </template>
      <el-form-item label="公司logo " prop="comLogo">
        <el-upload
          style="float: left"
          action="#"
          :show-file-list="false"
          class="avatar-uploader"
          :http-request="handleAvatarSuccess"
          :before-upload="beforeAvatarUpload"
        >
          <img v-if="form.comLogo" :src="form.oriComLogo" class="avatar" alt width="100%" />
          <i v-else class="el-icon-plus avatar-uploader-icon" />

          <div slot="tip" class="el-upload__tip">
            请上传500PX*500PX,大小在4M以内的图片。仅支持PNG/JPG/JPEG/GIF格式
          </div>
        </el-upload>
        <div>
          <p>示例：请上传无圆角的logo图片</p>
          <img
            src="@/assets/sample-logo3.png"
            style="border: 1px solid #eee; padding: 5px"
            width="35%"
          />
        </div>
        <img alt width="40%" />
      </el-form-item>
      <el-form-item label="客服电话 " prop="comPhone">
        <el-input
          v-model="form.comPhone"
          clearable
          placeholder="请输入客服电话"
          class="wd-500"
          maxlength="20"
        ></el-input>
      </el-form-item>
      <el-form-item label="公司名称 " prop="comName">
        <el-input
          v-model="form.comName"
          clearable
          placeholder="请输入公司名称"
          class="wd-500"
          maxlength="30"
        ></el-input>
      </el-form-item>
      <el-form-item label="公司注册地址 " prop="comProCiDi">
        <el-select
          v-model="form.comProvinceId"
          placeholder="请选择省市"
          style="width: 20%"
          @change="selectProvinceHandle(2, $event)"
        >
          <el-option
            v-for="item in comProvinceList"
            :key="item.id"
            :label="item.name"
            :value="item.id"
          />
        </el-select>
        <el-select
          v-model="form.comCityId"
          placeholder="请选择城市"
          class="mg-l-10"
          style="width: 30%"
          @change="selectCityHandle(2, $event)"
        >
          <el-option
            v-for="item in comCityList"
            :key="item.id"
            :label="item.name"
            :value="item.id"
          />
        </el-select>
        <el-select
          v-model="form.comDistrictId"
          placeholder="请选择区县"
          class="mg-l-10"
          style="width: 30%"
          @visible-change="$forceUpdate()"
          @change="selectDistrictHadle(2, $event)"
        >
          <el-option
            v-for="item in comDistrictList"
            :key="item.id"
            :label="item.name"
            :value="item.id"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="" prop="comAddress">
        <el-input
          v-model="form.comAddress"
          clearable
          placeholder="请输入公司详细地址"
          class="wd-500"
          maxlength="100"
        ></el-input>
      </el-form-item>
      <el-form-item label="公司联系人姓名 " prop="comLinkName">
        <el-input
          v-model="form.comLinkName"
          clearable
          placeholder="请输入公司联系人姓名"
          class="wd-500"
          maxlength="20"
        ></el-input>
      </el-form-item>
      <el-form-item label="联系人电话 " prop="comLinkPhone">
        <el-input
          v-model="form.comLinkPhone"
          clearable
          placeholder="请输入联系人电话"
          class="wd-500"
          maxlength="20"
        ></el-input>
      </el-form-item>
      <el-form-item label="邮箱 " prop="comEmail">
        <el-input
          v-model="form.comEmail"
          clearable
          placeholder="请输入邮箱"
          class="wd-500"
          maxlength="60"
        ></el-input>
      </el-form-item>
      <el-form-item label="QQ " prop="comQq">
        <el-input
          v-model="form.comQq"
          clearable
          placeholder="请输入QQ"
          class="wd-500"
          maxlength="20"
        ></el-input>
      </el-form-item>
      <el-form-item label="合同信息 " prop="contract">
        <el-input
          type="textarea"
          v-model="form.contract"
          clearable
          placeholder="请输入合同信息"
          class="wd-500"
          maxlength="2000"
        ></el-input>
      </el-form-item>
      <el-form-item label="备注 " prop="remark">
        <el-input
          type="textarea"
          v-model="form.remark"
          clearable
          placeholder="请输入备注"
          class="wd-500"
          maxlength="200"
        ></el-input>
      </el-form-item>

      <el-form-item v-show="isEdit && !isSecondEdit">
        <el-button @click="goBack">取消</el-button>
        <el-button type="primary" @click.prevent="onSubmit(2)">保存草稿</el-button>
        <!-- <el-button type="primary" @click.prevent="onSubmit(3)">保存并下一步</el-button> -->
        <el-button type="primary" @click.prevent="onSubmit(1)">提交工单</el-button>
      </el-form-item>

      <el-form-item v-show="isSecondEdit">
        <el-button @click.prevent="goNextStep(2)">取消</el-button>
        <el-button type="primary" @click.prevent="goNextStep(1)">保存项目</el-button>
      </el-form-item>
    </el-form>
    <el-form
      style="width: 1200px; margin: 0 auto"
      label-width="230px"
      size="large"
      v-show="!isEdit"
    >
      <el-form-item label="申请人姓名 :">{{ form.applicantName }} </el-form-item>
      <el-form-item label="项目类型 :"
        >{{ showEnumData.mallEntType[form.mallEntType] }}
      </el-form-item>
      <el-form-item label="项目名称 :">{{ form.mallName }} </el-form-item>
      <el-form-item label="英文名 :"> {{ form.mallEnName }}</el-form-item>
      <el-form-item label="项目地址 :"> {{ getDetailAddress(form, 1) }}</el-form-item>
      <el-form-item label="地图坐标 :">
        <span v-if="form.mallLongitude"
          >经度 :{{ form.mallLongitude }} 纬度 :{{ form.mallLatitude }}</span
        >
      </el-form-item>
      <el-form-item label="客户主责区域 :">
        {{ form.signArea }}
      </el-form-item>
      <el-form-item label="签约片区 :" v-show="form.signAreaId == 3">
        {{ form.signAreaCity }}
      </el-form-item>
      <el-form-item label="项目分级 :">
        {{ form.projectType }}
      </el-form-item>
      <el-form-item label="项目能级 :">{{ form.projectLevel }}</el-form-item>
      <el-form-item label="项目类型 :">
        <span>{{ form.itemTypePrimary }} </span>
        <span>{{ form.itemTypeSecond }} </span>
      </el-form-item>
      <el-form-item label="商务经理 :"> {{ form.bizManager }} </el-form-item>
      <el-form-item label="客户负责人 :"> {{ form.managerName }} </el-form-item>
      <el-form-item label="负责人职位 :"> {{ form.managerPosition }} </el-form-item>
      <el-form-item label="负责人电话 :"> {{ form.managerPhone }} </el-form-item>
      <el-form-item label="负责人邮箱 :"> {{ form.managerEmail }} </el-form-item>
      <el-form-item label="客户对接人 :"> {{ form.connectorName }} </el-form-item>
      <el-form-item label="对接人职位 :"> {{ form.connectorPosition }} </el-form-item>
      <el-form-item label="对接人电话 :"> {{ form.connectorPhone }} </el-form-item>
      <el-form-item label="对接人邮箱 :"> {{ form.connectorEmail }}</el-form-item>
      <template v-if="stepnum >= 3">
        <el-form-item label="运营区域 :">{{ form.optArea }}</el-form-item>
        <el-form-item label="运营片区 :" v-show="form.optAreaId == 3"
          >{{ form.optAreaCity }}
        </el-form-item>
      </template>
      <template v-if="stepnum == 4">
        <el-form-item label="项目经理 :" prop="projectManager">
          {{ form.projectManager }}
        </el-form-item>
        <el-form-item label="项目类型 :" prop="projectGroupType">
          {{ showEnumData.projectGroupType[form.projectGroupType] }}
        </el-form-item>
        <el-form-item label="所属集团 :" prop="groupName" v-if="form.projectGroupType == 2"
          >{{ form.groupName }}
        </el-form-item>
        <el-form-item label="CRM类型 :" prop="crmType">
          {{ showEnumData.crmType[form.crmType] }}</el-form-item
        >
      </template>
      <el-form-item label="公司logo :"><img :src="form.oriComLogo" class="image" /> </el-form-item>
      <el-form-item label="客服电话 :"> {{ form.comPhone }} </el-form-item>
      <el-form-item label="公司名称 :"> {{ form.comName }} </el-form-item>
      <el-form-item label="公司注册地址 :"> {{ getDetailAddress(form, 2) }} </el-form-item>
      <el-form-item label="公司联系人姓名 :"> {{ form.comLinkName }} </el-form-item>
      <el-form-item label="联系人电话 :"> {{ form.comLinkPhone }} </el-form-item>
      <el-form-item label="邮箱 :"> {{ form.comEmail }} </el-form-item>
      <el-form-item label="QQ :"> {{ form.comQq }} </el-form-item>
      <el-form-item label="合同信息 :"> {{ form.contract }} </el-form-item>
      <el-form-item label="备注 :"> {{ form.remark }} </el-form-item>
    </el-form>
    <el-dialog :title="'地图'" :visible="isShowMapDialog" width="60%" @close="closeHandle">
      <div class="mg-b-20">
        <el-autocomplete
          v-model="inputmapaddress"
          :fetch-suggestions="querySearch"
          placeholder="请输入搜索地址"
          style="width: 50%"
          clearable
          @select="selectAddressHandle"
        >
        </el-autocomplete>
        <el-button
          type="primary"
          size="small"
          class="mg-l-10"
          style="width: 70px"
          @click="mapSearchHandle"
          >搜索</el-button
        >
      </div>
      <BaiduMap
        v-if="isShowMapDialog"
        class="mp-map-view"
        ak="zRQ5xe768ge1QaKAwXDpz5HHWInxubKA"
        @ready="mapReadHandle"
        :center="mapaddress"
        :zoom="zoom"
        @zoomend="zoomEndHandle"
        @moveend="zoomEndHandle"
        :scroll-wheel-zoom="true"
      >
        <!-- <bm-search :keyword="keyword" :auto-viewport="true" :location="mapaddress"></bm-search> -->
        <bm-navigation anchor="BMAP_ANCHOR_TOP_LEFT"></bm-navigation>
        <bm-marker :position="pointaddress" :dragging="true" @dragend="dragPointHandle">
          <bm-label
            content="鼠标放在红色气球上按住可拖拽移动"
            :labelStyle="{ color: 'red', fontSize: '14px', borderRadius: '10px', padding: '2px' }"
            :offset="{ width: -35, height: 30 }"
          />
        </bm-marker>

        <bm-geolocation
          anchor="BMAP_ANCHOR_BOTTOM_RIGHT"
          :showAddressBar="true"
          :autoLocation="true"
        ></bm-geolocation>
        <bm-control anchor="BMAP_ANCHOR_TOP_RIGHT" :offset="{ width: 10, height: 10 }">
          <el-button size="mini" round @click="addZoom(19)">缩放至最大</el-button>
          <el-button size="mini" round @click="addZoom(12)">还原</el-button>
          <el-button size="mini" round @click="addZoom(3)">缩放至最小</el-button>
        </bm-control>
      </BaiduMap>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowMapDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmMapHandle">确认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { formatImgUrl, uploadSuccess } from "@/utils/img";
import { addMallApply, addMallProdApply } from "@/api/mallapply";
import {
  getRegionListByParent,
  getGroupBriList,
  getMultipleBasicData,
  getCmsUserList
} from "@/api/service";
import enumData from "@/utils/enum";
import BaiduMap from "vue-baidu-map/components/map/Map.vue";
import BmNavigation from "vue-baidu-map/components/controls/Navigation.vue";
import BmControl from "vue-baidu-map/components/controls/Control.vue";
import BmMarker from "vue-baidu-map/components/overlays/Marker.vue";
import BmLabel from "vue-baidu-map/components/overlays/Label.vue";
import BmGeolocation from "vue-baidu-map/components/controls/Geolocation.vue";
import BmSearch from "vue-baidu-map/components/search/LocalSearch.vue";
import { mapGetters } from "vuex";
const defaultMapAddress = "上海市";
const defaultPointaddress = { lng: 121.48053886, lat: 31.23592904 };
export default {
  name: "InfoPage",
  components: {
    BaiduMap,
    BmNavigation,
    BmControl,
    BmMarker,
    BmLabel,
    BmGeolocation,
    BmSearch
  },
  props: {
    isEdit: {
      type: Boolean,
      default: false
    },
    isSecondEdit: {
      type: Boolean,
      default: false
    },
    result: { type: Object, default: () => ({}) },
    stepnum: {
      type: Number | String,
      default: ""
    }
  },
  data() {
    // 校验商场所在省市区是否选择完毕
    let checkMallProCiDi = (rule, value, callback) => {
      // 正式商场
      if (this.mallEntType == 1) {
        if (
          this.form.mallProvinceId == null ||
          this.form.mallCityId == null ||
          !this.checkmallDistrictId(this.form.mallDistrictId)
        ) {
          callback(new Error("请选择项目所在省市区"));
        }
      } else {
        // 测试商场
        if (
          this.form.mallProvinceId != null &&
          (this.form.mallCityId == null || !this.checkmallDistrictId(this.form.mallDistrictId))
        ) {
          callback(new Error("请选择项目所在省市区"));
        } else if (
          this.form.mallAddress != null &&
          this.form.mallAddress != "" &&
          (this.form.mallProvinceId == null ||
            this.form.mallCityId == null ||
            !this.checkmallDistrictId(this.form.mallDistrictId))
        ) {
          callback(new Error("请选择项目所在省市区"));
        }
      }
      callback();
    };
    // 校验测试商场详细地址
    let checkMallAddress = (rule, value, callback) => {
      if (this.form.mallProvinceId != null && !value) {
        callback(new Error("请输入项目详细地址"));
      }

      callback();
    };
    let checkComProCiDi = (rule, value, callback) => {
      if (
        this.form.comProvinceId != null &&
        (this.form.comCityId == null || !this.checkcomDistrictId(this.form.comDistrictId))
      ) {
        callback(new Error("请选择公司所在省市区"));
      } else if (
        this.form.comAddress != null &&
        this.form.comAddress != "" &&
        (this.form.comCityId == null ||
          !this.checkcomDistrictId(this.form.comDistrictId) ||
          this.form.comProvinceId == null)
      ) {
        callback(new Error("请选择公司所在省市区"));
      }
      callback();
    };
    // 校验测试商场的公司注册详细地址
    let checkComAddress = (rule, value, callback) => {
      if (this.form.comProvinceId != null && !value) {
        callback(new Error("请输入公司详细地址"));
      }
      callback();
    };
    let checkItemTypeId = (rule, value, callback) => {
      if (!value) {
        callback(new Error("请选择项目类型"));
      }
      if (this.form.itemTypePrimaryId == 1) {
        if (!this.form.itemTypeSecondId) {
          callback(new Error("请选择项目类型"));
        }
      }
      callback();
    };
    return {
      BMap: null,
      map: null,
      zoom: 15,
      keyword: "上海",
      inputmapaddress: "",
      searchmapaddress: "",
      mapaddress: defaultMapAddress,
      pointaddress: { lng: 121.48053886, lat: 31.23592904 },
      resPoint: { mallLatitude: "", mallLongitude: "" },
      isShowMapDialog: false,
      form: {
        mallProvince: "",
        mallCity: "",
        mallLongitude: "",
        applicantName: this.$store.getters.userInfo.NickName,
        bizManagerVal: "",
        bizManager: "",
        bizManagerId: "",
        bizManagerName: "",
        projectManagerVal: "",
        projectManager: "",
        projectManagerId: "",
        projectManagerName: "",
        mallName: "",
        mallEnName: "",
        mallProCiDi: "",
        mallProvinceId: "",
        mallCityId: "",
        mallDistrictId: "",
        mallAddress: "",
        mallLatitude: "",
        signAreaId: "",
        signAreaCityId: "",
        projectTypeId: "",
        projectLevelId: "",
        itemTypePrimaryId: "",
        managerName: "",
        managerPosition: "",
        managerPhone: "",
        managerEmail: "",
        connectorName: "",
        connectorPosition: "",
        connectorPhone: "",
        connectorEmail: "",
        optAreaId: "",
        optAreaCityId: "",
        projectGroupType: "",
        groupId: "",
        crmType: "",
        comLogo: "",
        oriComLogo: "",
        comPhone: "",
        comName: "",
        comProvinceId: "",
        comCityId: "",
        comDistrictId: "",
        comAddress: "",
        comLinkName: "",
        comLinkPhone: "",
        comEmail: "",
        comQq: "",
        contract: "",
        remark: ""
      },
      copyForm: {},
      mallEntType: "",
      showEnumData: "",
      districtList: [],
      cityList: [],
      provinceList: [],
      comDistrictList: [],
      comCityList: [],
      comProvinceList: [],
      groupList: [],
      signAreaIdOptions: [],
      signAreaCityIdOptions: [],
      optAreaIdOptions: [],
      optAreaCityIdOptions: [],
      projectTypeIdOptions: [],
      projectLevelIdOptions: [],
      itemPrimaryOptions: [],
      itemSecondOptions: [],
      rules: {
        applicantName: [{ required: true, message: "请输入申请人姓名", trigger: "change" }],
        mallName: [{ required: true, message: "请输入项目名称", trigger: "change" }],
        mallEnName: [{ pattern: /^[A-Za-z]*(\s[A-Za-z]*)*$/, message: "请输入正确的项目英文名称" }],
        managerPhone: [
          {
            pattern: /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "请输入正确的电话号码"
          }
        ],
        managerEmail: [
          {
            pattern: /^[a-zA-Z0-9_.-]+@[a-zA-Z0-9_-]+(\.[a-zA-Z0-9_-]+)+$/,
            message: "请输入正确的邮箱"
          }
        ],
        connectorPhone: [
          {
            pattern: /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "请输入正确的电话号码"
          }
        ],
        connectorEmail: [
          {
            pattern: /^[a-zA-Z0-9_.-]+@[a-zA-Z0-9_-]+(\.[a-zA-Z0-9_-]+)+$/,
            message: "请输入正确的邮箱"
          }
        ],
        comPhone: [
          {
            pattern: /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "请输入正确的电话号码"
          }
        ],
        comLinkPhone: [
          {
            pattern: /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "请输入正确的电话号码"
          }
        ],
        comEmail: [
          {
            pattern: /^[a-zA-Z0-9_.-]+@[a-zA-Z0-9_-]+(\.[a-zA-Z0-9_-]+)+$/,
            message: "请输入正确的邮箱"
          }
        ],
        comQq: [
          {
            pattern: /^\d{5,11}$/,
            message: "请输入正确的QQ"
          }
        ],
        mallProCiDi: [
          {
            message: "",
            trigger: "change",
            validator: checkMallProCiDi
          }
        ]
      },
      formalRules: {
        applicantName: [{ required: true, message: "请输入申请人姓名", trigger: "change" }],
        mallName: [
          { required: true, message: "请输入项目名称", trigger: "change" },
          { pattern: /^[A-Za-z0-9\u4e00-\u9fa5]+$/, message: "请输入正确的项目名称" }
        ],
        mallEnName: [{ pattern: /^[A-Za-z]*(\s[A-Za-z]*)*$/, message: "请输入正确的项目英文名称" }],
        mallProCiDi: [
          {
            required: true,
            message: "",
            trigger: "change",
            validator: checkMallProCiDi
          }
        ],
        signAreaId: [{ required: true, message: "请选择客户主责区域", trigger: "blur" }],
        projectTypeId: [{ required: true, message: "请选择项目分级", trigger: "change" }],
        projectLevelId: [{ required: true, message: "请选择项目能级", trigger: "change" }],
        itemTypePrimaryId: [
          { required: true, message: "", trigger: "blur", validator: checkItemTypeId }
        ],
        bizManagerVal: [
          { required: true, message: "请选择商务经理", trigger: "change" },
          {
            validator: (rule, value, callback) => {
              if (value && value.split("_").length < 3 && value.length > 20) {
                callback(new Error("长度不能超过20个字符"));
              }
              callback();
            }
          }
        ],
        managerPosition: [{ required: true, message: "请输入负责人职位", trigger: "blur" }],
        managerPhone: [
          { required: true, message: "请输入负责人电话", trigger: "blur" },
          {
            pattern: /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "请输入正确的电话号码"
          }
        ],
        managerEmail: [
          { required: true, message: "请输入负责人邮箱", trigger: "blur" },
          {
            pattern: /^[a-zA-Z0-9_.-]+@[a-zA-Z0-9_-]+(\.[a-zA-Z0-9_-]+)+$/,
            message: "请输入正确的邮箱"
          }
        ],
        managerName: [{ required: true, message: "请输入客户负责人", trigger: "blur" }],
        connectorPhone: [
          {
            pattern: /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "请输入正确的电话号码"
          }
        ],
        connectorEmail: [
          {
            pattern: /^[a-zA-Z0-9_.-]+@[a-zA-Z0-9_-]+(\.[a-zA-Z0-9_-]+)+$/,
            message: "请输入正确的邮箱"
          }
        ],
        comPhone: [
          {
            pattern: /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "请输入正确的电话号码"
          }
        ],
        comLinkPhone: [
          {
            pattern: /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "请输入正确的电话号码"
          }
        ],
        comEmail: [
          {
            pattern: /^[a-zA-Z0-9_.-]+@[a-zA-Z0-9_-]+(\.[a-zA-Z0-9_-]+)+$/,
            message: "请输入正确的邮箱"
          }
        ],
        comQq: [
          {
            pattern: /^\d{5,11}$/,
            message: "请输入正确的QQ"
          }
        ]
      },
      preventDuplicate: false,
      managerOptions: []
    };
  },
  watch: {
    result(val = {}) {
      this.form = _.cloneDeep(val);
      this.copyForm = _.cloneDeep(val);
      this.selectProvinceList();
    }
  },
  created() {
    this.showEnumData = enumData;
    this.selectProvinceList();
  },
  mounted() {
    this.mallEntType = this.$route.query.mallEntType;
    this.getMultipleBasicData();
    if (this.stepnum == 4) {
      this.getGroupList();
    }
    this.getCmsUserList();
  },
  computed: {
    ...mapGetters(["userInfo"])
  },
  methods: {
    async getCmsUserList() {
      const res = await getCmsUserList({});
      if (res.m === 1 && res.d?.data) {
        this.managerOptions = res.d.data;
      }
    },
    handleCus(val, prop) {
      if (val) {
        if (val.split("__").length > 2) {
          this.form[prop] = val.split("__")[1];
          this.form[prop + "Id"] = val.split("__")[0];
          this.form[prop + "Name"] = val.split("__")[2];
        } else {
          this.form[prop] = val;
        }
      }
    },
    async getMultipleBasicData() {
      // 1-运营区域 12-运营片区 13-项目分级 14-项目能级 22-项目一级分类 23-项目二级分类
      let req = { codeArray: [1, 12, 13, 14, 22, 23] };
      let res = await getMultipleBasicData(req);
      this.signAreaIdOptions = res.d.data["1"] || {};
      this.optAreaIdOptions = res.d.data["1"] || {};
      this.signAreaCityIdOptions = res.d.data["12"] || {};
      this.optAreaCityIdOptions = res.d.data["12"] || {};
      this.projectTypeIdOptions = res.d.data["13"] || {};
      this.projectLevelIdOptions = res.d.data["14"] || {};
      this.itemPrimaryOptions = res.d.data["22"] || {};
      this.itemSecondOptions = res.d.data["23"] || {};
    },
    querySearch(queryString, callback) {
      let BMap = this.BMap;
      let options = {
        onSearchComplete: function(results) {
          if (local.getStatus() === 0) {
            let arr = [];
            for (let i = 0; i < results.getCurrentNumPois(); i++) {
              let x = results.getPoi(i);
              let value = x.address == x.title ? x.address : x.address + x.title;
              let item = { value, point: x.point };
              arr.push(item);
              callback(arr);
            }
          } else {
            callback([]);
          }
        }
      };
      let local = new BMap.LocalSearch(this.map, options);
      local.search(queryString);
    },
    selectAddressHandle(item) {
      let { point } = item;
      this.searchmapaddress = point;
    },
    closeHandle() {
      this.isShowMapDialog = false;
      this.inputmapaddress = "";
      this.searchmapaddress = "";
    },
    mapSearchHandle() {
      this.mapaddress = this.searchmapaddress;
      this.zoom = 15;
    },
    //地图ready事件监听
    mapReadHandle({ BMap, map }) {
      this.BMap = BMap;
      this.map = map;
    },
    //打开地图弹框
    setMapHandle() {
      let { mallLongitude: lng, mallLatitude: lat, mallProvince, mallCity } = this.form;
      let data = { lng, lat };
      let mapaddress = `${mallProvince}${mallCity}`;
      mapaddress = mapaddress ? mapaddress : defaultMapAddress;

      this.mapaddress = lng && lat ? { ...data } : mapaddress;
      this.pointaddress = lng && lat ? { ...data } : defaultPointaddress;
      this.isShowMapDialog = true;
    },
    //拖拽地点图标
    dragPointHandle({ type, target, pixel, point }) {
      let { lng: mallLongitude, lat: mallLatitude } = point;
      this.resPoint = { mallLongitude, mallLatitude };
      this.mapaddress = { lng: mallLongitude, lat: mallLatitude };
    },
    //确定地点，赋值经纬度
    confirmMapHandle() {
      this.form = { ...this.form, ...this.resPoint };
      this.isShowMapDialog = false;
    },
    //地图缩放结束事件
    zoomEndHandle(o) {
      let { target } = o;
      let { re } = target;
      this.pointaddress = { ...re };
      let { lng: mallLongitude, lat: mallLatitude } = re;
      this.resPoint = { mallLongitude, mallLatitude };
      this.zoom = target.getZoom();
    },
    //缩放按钮
    addZoom(level) {
      this.zoom = level;
    },
    chooseSignAreaId(value) {
      if (value != 3) {
        this.form.signAreaCityId = null;
        this.form.signAreaCity = null;
      }
    },
    chooseOptAreaId(value) {
      if (value != 3) {
        this.form.optAreaCityId = null;
        this.form.optAreaCity = null;
      }
    },
    chooseGroupType(value) {
      if (value == 1) {
        this.form.groupId = null;
        this.form.groupName = null;
      } else if (value == 2) {
        this.form.crmType = null;
      }
    },
    async getGroupList() {
      let submitdata = {};
      let res = await getGroupBriList(submitdata);
      this.groupList = res.d.data || {};
    },
    // 查询省
    async selectProvinceList() {
      var req = { parentId: 0 };
      let res = await getRegionListByParent(req);
      this.provinceList = res.d.d.data || {};
      this.comProvinceList = res.d.d.data || {};
      // 编辑时回显商场的省市区
      if (this.form.mallProvinceId != null) {
        var req1 = { parentId: this.form.mallProvinceId };
        let res1 = await getRegionListByParent(req1);
        this.cityList = res1.d.d.data || {};

        var req2 = { parentId: this.form.mallCityId };
        let res2 = await getRegionListByParent(req2);
        this.districtList = res2.d.d.data || {};
      }

      // 编辑时回显公司注册地址省市区
      if (this.form.comProvinceId != null) {
        var req1 = { parentId: this.form.comProvinceId };
        let res1 = await getRegionListByParent(req1);
        this.comCityList = res1.d.d.data || {};

        var req2 = { parentId: this.form.comCityId };
        let res2 = await getRegionListByParent(req2);
        this.comDistrictList = res2.d.d.data || {};
      }
    },
    // 查询下级市
    async selectProvinceHandle(type, provinceId) {
      //1商场地址，2是公司注册地址
      if (type == 1) {
        let province = this.provinceList.find(item => item.id == provinceId);
        this.form.mallProvince = province.name;

        var req = { parentId: provinceId };
        let res = await getRegionListByParent(req);
        this.cityList = res.d.d.data || {};
        this.form.mallCityId = null;
        this.form.mallCityId = null;
        this.form.mallCityLevel = null;
        this.form.mallDistrictId = null;
        this.form.mallDistrict = null;
      } else {
        let province = this.comProvinceList.find(item => item.id == provinceId);
        this.form.comProvince = province.name;

        var req = { parentId: provinceId };
        let res = await getRegionListByParent(req);
        this.comCityList = res.d.d.data || {};
        this.form.comCityId = null;
        this.form.comDistrictId = null;
        this.form.comDistrict = null;
      }
    },
    // 查询下级县
    async selectCityHandle(type, cityId) {
      //1商场地址，2是公司注册地址
      if (type == 1) {
        let city = this.cityList.find(item => item.id == cityId);
        this.form.mallCity = city.name;
        this.form.mallCityLevel = city.cityLevel;

        var req = { parentId: cityId };
        let res = await getRegionListByParent(req);
        this.districtList = res.d.d.data || {};
        this.form.mallDistrictId = null;
        this.form.mallDistrict = null;
      } else {
        let city = this.comCityList.find(item => item.id == cityId);
        this.form.comCity = city.name;

        var req = { parentId: cityId };
        let res = await getRegionListByParent(req);
        this.comDistrictList = res.d.d.data || {};
        this.form.comDistrictId = null;
        this.form.comDistrict = null;
      }
    },
    //选择区
    selectDistrictHadle(type, districtId) {
      //1商场地址，2是公司注册地址
      if (type == 1) {
        let district = this.districtList.find(item => item.id == districtId);
        this.form.mallDistrict = district.name;
      } else {
        let district = this.comDistrictList.find(item => item.id == districtId);
        this.form.comDistrict = district.name;
      }
    },
    selectItemTypePrimary(itemTypePrimaryId) {
      let itemPrimary = this.itemPrimaryOptions.find(item => item.code == itemTypePrimaryId);
      this.form.itemTypePrimary = itemPrimary.name;

      if (itemTypePrimaryId != 1) {
        this.form.itemTypeSecond = "";
        this.form.itemTypeSecondId = "";
      }
    },
    selectItemTypeSecond(itemTypeSecondId) {
      let itemSecond = this.itemSecondOptions.find(item => item.code == itemTypeSecondId);
      this.form.itemTypeSecond = itemSecond.name;
    },
    // 上传图片
    async handleAvatarSuccess(obj) {
      try {
        const res = await uploadSuccess(obj, { width: 500, height: 500 });
        let prev = formatImgUrl(res.path, 500, 500);
        // 图片原始路径，带http://域名，例如https://i1-bms.cmsk1979.com/sp_mall/6bydf351-b036-4e2d-a125-26baa1135078.png
        let oriComLogo = `${prev}`;
        this.form = { ...this.form, oriComLogo };
        // 处理后的图片路径，不带http://域名，例如sp_mall/6bydf351-b036-4e2d-a125-26baa1135078.png
        let comLogo = res.path;
        this.form = { ...this.form, comLogo };
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    beforeAvatarUpload(file) {
      const isPNG = file.type === "image/png";
      const isJPG = file.type === "image/jpg";
      const isJPEG = file.type === "image/jpeg";
      const isGIF = file.type === "image/gif";
      const isLt4M = file.size / 1024 / 1024 < 4;
      const isPic = true;

      if (!isPNG && !isJPG && !isJPEG && !isGIF) {
        isPic = false;
        this.$message.error("上传图片仅支持PNG/JPG/JPEG/GIF格式!");
      }
      if (!isLt4M) {
        this.$message.error("上传图片大小不能超过 4MB!");
      }
      return isLt4M && isPic;
    },
    // 审核时点编辑后保存商场或者取消编辑时的方法
    goNextStep(type) {
      // 2-取消 1-保存
      if (type == 2) {
        this.form = JSON.parse(JSON.stringify(this.copyForm));
        this.$parent.nextHandle();
      } else {
        // 校验输入并跳转到审核页
        this.preSubmit(1);
      }
    },
    // 提交前的准备工作
    preSubmit(type) {
      // 1-审核下一步 2-保存草稿返回 3-保存草稿跳下一步开通产品
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        if (this.form.mallEntType == 1 && this.form.mallName.indexOf("正式") != -1) {
          this.$message.error("正式的项目名称直接用项目的对外展示名称，不准有“正式”二字");
          return;
        }

        if (this.form.mallEntType == 1 && this.form.mallName.indexOf("线上项目") != -1) {
          this.$message.error("正式的项目名称直接用项目的对外展示名称，不准有“线上项目”等文字");
          return;
        }

        if (this.stepnum == 4) {
          var groupItem = this.groupList.find(item => item.id == this.form.groupId);
          if (groupItem != null) {
            this.form.groupName = groupItem.name;
          }
        }

        var signAreaIdItem = this.signAreaIdOptions.find(item => item.code == this.form.signAreaId);
        var signAreaCityIdItem = this.signAreaCityIdOptions.find(
          item => item.code == this.form.signAreaCityId
        );

        if (signAreaIdItem != null) {
          this.form.signArea = signAreaIdItem.name;
        }

        if (signAreaCityIdItem != null) {
          this.form.signAreaCity = signAreaCityIdItem.name;
        }

        var projectTypeItem = this.projectTypeIdOptions.find(
          item => item.code == this.form.projectTypeId
        );
        var projectLevelItem = this.projectLevelIdOptions.find(
          item => item.code == this.form.projectLevelId
        );

        if (projectTypeItem != null) {
          this.form.projectType = projectTypeItem.name;
        }

        if (projectLevelItem != null) {
          this.form.projectLevel = projectLevelItem.name;
        }

        var optAreaIdItem = this.optAreaIdOptions.find(item => item.code == this.form.optAreaId);
        var optAreaCityIdItem = this.optAreaCityIdOptions.find(
          item => item.code == this.form.optAreaCityId
        );

        if (optAreaIdItem != null) {
          this.form.optArea = optAreaIdItem.name;
        }

        if (optAreaCityIdItem != null) {
          this.form.optAreaCity = optAreaCityIdItem.name;
        }
        if (type == 1) {
          let res = await addMallApply(this.form);
          this.form.id = res?.d?.data;
          // const _data = {
          //   mallApplyId: add.d.data,
          //   tempStorage: 1,
          //   isApply: false,
          //   contractNo: "",
          //   feeType: 0,
          //   fileList: [],
          //   giveDateRange: [],
          //   giveDays: 0,
          //   mallProdIdList: [],
          //   orderType: 2,
          //   projectProdIdList: [],
          //   signType: 1
          // };
          // var res = await addMallProdApply(_data);
          var success = res.m == 1 && res.d.bizCode == 1;
          var message = res.m != 1 ? res.e : res.d.msg;
          var that = this;

          if (success) {
            that.$message({
              type: "success",
              message: "提交成功!"
            });
            that.$router.push({
              name: "mallApplyList",
              query: { a: "1" }
            });
          } else {
            this.$message({
              type: "error",
              message: message
            });
          }
        } else {
          let res = await addMallApply(this.form);
          if (type == 3 && res.m == 1 && res.d.bizCode == 1) {
            this.form.id = res.d.data;
            this.$emit("infoHandle", "product");
            this.$emit("applyIdHandle", res.d.data);
          } else {
            this.resultCallback(res);
          }
        }
      });
    },
    getDetailAddress(data, type) {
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
    onSubmit(value) {
      this.form.tempStorage = value;
      this.form.mallEntType = this.mallEntType;
      this.preSubmit(value);
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "保存成功" : info);
        this.goBack();
      } else {
        this.$message.error(msg);
      }
    },
    goBack() {
      this.$router.push({
        name: "mallApplyList",
        query: { a: "1" }
      });
    },
    checkmallDistrictId(disId) {
      if (this.districtList == null || this.districtList.length == 0) return true;
      else return disId != null;
    },
    checkcomDistrictId(disId) {
      if (this.comDistrictList == null || this.comDistrictList.length == 0) return true;
      else return disId != null;
    }
  }
};
</script>
<style lang="scss" scoped>
.mp-map-view {
  width: 100%;
  height: 500px;
}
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
