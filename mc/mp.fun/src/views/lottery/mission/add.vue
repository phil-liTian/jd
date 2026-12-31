<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>{{ this.$route.meta.title }}{{ this.$route.query.id ? "" : "新增活动" }}</h1>
      <div class="act">
        <h1><a @click="goBack">←返回活动列表</a></h1>
      </div>
    </div>

    <div class="pg-box">
      <el-steps :active="active" align-center finish-status="success">
        <el-step @click.native="changeStep(0)" title="基础设置"></el-step>
        <el-step @click.native="changeStep(1)" title="参与设置"></el-step>
        <el-step @click.native="changeStep(2)" title="奖项设置"></el-step>
      </el-steps>
      <el-row>
        <el-form
          :model="formData"
          ref="Form1"
          label-width="250px"
          :rules="form1Rules"
          :disabled="isDetail"
        >
          <div v-show="active == 0">
            <div class="box-t1">
              <div class="t">基本信息</div>
            </div>
            <el-form-item label="活动名称" prop="Name">
              <el-input v-model="formData.Name" class="wd-350" maxlength="15"></el-input>
            </el-form-item>
            <el-form-item label="活动时间" prop="DateTime">
              <el-date-picker
                v-model="formData.DateTime"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                style="width: 350px"
                value-format="yyyy-MM-dd HH:mm:ss"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="活动主图" prop="Photo">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarMission"
              >
                <img
                  v-if="formData.Photo"
                  :src="form.photo"
                  class="avatar"
                  alt
                  width="100%"
                />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <div slot="tip" class="el-upload__tip">
                  注意“请上传750PX*415PX,大小在4M以内的图片。仅支持PNG/JPG/JPEG/GIF格式，RGB模式
                </div>
              </el-upload>
              <span v-if="formData.Photo" @click="handleRemoveMission">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>
            <el-form-item label="活动规则说明" prop="Content">
              <div class="edit-zindexout">
                <Editor v-model="formData.Content" class="ht-350 wd-800" refN1="c" />
                <div class="edit-zindex height343style" v-if="isDetail"></div>
              </div>
            </el-form-item>
            <el-form-item label="排序权重" prop="Rank">
              <el-input-number
                class="wd-250"
                v-Int
                :min="0"
                placeholder="请输入数字，数字越大排序越前"
                v-model="formData.Rank"
                :controls="false"
              ></el-input-number>
            </el-form-item>
            <el-form-item label="开奖设置" prop="ConditionType">
              <el-radio-group
                v-model="formData.ConditionType"
                @change="conditionTypeChange"
                size="small"
                type="vertical"
              >
                <el-radio :label="2">只判断活动结束时间</el-radio>
                <el-radio :label="1">只判断人数</el-radio>
              </el-radio-group>
              <span style="margin-left: 10px" v-if="formData.ConditionType === 1"
                ><span style="color: red">*</span>开奖人数门槛：</span
              >
              <el-input-number
                v-Int
                :min="1"
                v-model="formData.LimitCount"
                :controls="false"
                aria-placeholder="请输入"
                v-if="formData.ConditionType === 1"
              ></el-input-number>
            </el-form-item>
            <div class="box-t1">
              <div class="t">分享设置</div>
            </div>
            <el-form-item label="转发标题" prop="WeixinRelay.Title">
              <el-input
                :maxlength="20"
                v-model="formData.WeixinRelay.Title"
                class="wd-350"
              ></el-input>
            </el-form-item>
            <el-form-item label="转发内容" prop="WeixinRelay.Content">
              <el-input
                :maxlength="100"
                v-model="formData.WeixinRelay.Content"
                class="wd-350"
              ></el-input>
            </el-form-item>
            <el-form-item label="显示图片" prop="WeixinRelay.Photo">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess"
              >
                <img
                  v-if="formData.WeixinRelay.Photo"
                  :src="form.img"
                  class="avatar"
                  alt
                  width="100%"
                />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <div slot="tip" class="el-upload__tip">
                  注意：请上传长宽比5：4，大小在4M以内的图片。仅支持PNG/JPG/JPEG格式，RGB模式
                </div>
              </el-upload>
              <span v-if="formData.WeixinRelay.Photo" @click="handleRemove">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>

            <el-form-item label-width="140px"></el-form-item>
          </div>
        </el-form>
        <el-form
          :model="formData2"
          ref="Form2"
          :rules="form2Rules"
          label-width="250px"
          :disabled="isDetail"
        >
          <div v-show="active == 1">
            <div class="box-t1">
              <div class="t">参与门槛</div>
            </div>
            <el-form-item label="参与等级限制" prop="JoinMemberTypeList">
              <el-checkbox-group v-model="formData2.JoinMemberTypeList">
                <el-checkbox
                  v-for="item in memberTypeList"
                  :label="item.Code"
                  :key="item.Code"
                  >{{ item.Name }}</el-checkbox
                >
              </el-checkbox-group>
            </el-form-item>

             <div class="box-t1" v-if="IsCanWechatConfig || formData4.IsOpenJoinThreshold">
              <div class="t">企微活动配置<span style="margin-left: 10px;color:red;">需开通企微管家方可使用</span></div>
            </div>
            <qwForm :formData="formData4" ref="qwForm" :details="formData" v-if="IsCanWechatConfig  || formData4.IsOpenJoinThreshold"/>

            <div class="box-t1">
              <div class="t">任务设置</div>
              <el-form-item style="white-space: nowrap" label-width="0">
                <el-col :span="6">
                  <el-button type="primary" @click="selectMission" round
                    >新增任务</el-button
                  >
                </el-col>
              </el-form-item>
              <el-form-item label-width="0">
                <template>
                  <el-table
                    v-loading="missionTable.listLoading"
                    :data="missionTable.pageData"
                    border
                  >
                    <!-- <el-table-column label="序号" width="60">
                      <template slot-scope="scope">{{ scope.$index + 1 }}</template>
                    </el-table-column> -->
                    <el-table-column
                      prop="ID"
                      label="任务ID"
                      min-width="80"
                    ></el-table-column>
                    <el-table-column
                      prop="Name"
                      label="任务名称"
                      min-width="100"
                    ></el-table-column>
                    <el-table-column
                      prop="MissionNature"
                      label="任务性质"
                      min-width="100"
                    >
                      <template slot-scope="scope">
                        {{ convertMissionNature(scope.row.MissionNature) }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="MissionRule" label="任务规则" min-width="100">
                      <template slot-scope="scope">
                        {{ convertMissionRule(scope.row.MissionRule) }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="Status" label="任务状态" width="120">
                      <template slot-scope="scope">{{
                        scope.row.Status == 1 ? "启用" : "禁用"
                      }}</template>
                    </el-table-column>
                    <el-table-column prop="RewardNature" label="奖励性质" min-width="100">
                      <template slot-scope="scope">
                        {{ convertRewardNature(scope.row.RewardNature) }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="RewardType" label="奖励类型" min-width="100">
                      <template slot-scope="scope">
                        {{ convertRewardType(scope.row.RewardType) }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="Rank" label="排序权重" min-width="80">
                    </el-table-column>

                    <el-table-column fixed="right" label="操作" min-width="100">
                      <template slot-scope="scope">
                       <el-form style="width:120px;display:inline;margin-right:15px;">
                        <el-button
                          type="text"
                          @click="editSpecialMission(scope.row, scope.$index)"
                          >
                            {{ convertEditDesc(scope.row.LotteryStatus) }}
                          </el-button
                        >
                        </el-form>
                        <el-button
                          type="text"
                          v-if="scope.row.Status == 0"
                          @click="missionShelfOnOp(scope.row)"
                          >启用</el-button
                        >
                        <el-button
                          type="text"
                          v-else
                          @click="missionShelfOffOp(scope.row)"
                          >禁用</el-button
                        >
                        <el-form>
                        <el-button
                          v-if="scope.row.Status != 0"
                          @click="redirectJoinList(scope.row.ID)"
                          type="text"
                          size="small"
                          >【参与记录】</el-button
                        ></el-form>
                      </template>
                    </el-table-column>
                  </el-table>
                  <!-- <pagination
                    v-show="missionTable.total > 0"
                    :total="missionTable.total"
                    :page.sync="missionTable.pageIndex"
                    :limit.sync="missionTable.pageSize"
                    @pagination="missionPaginationFunc"
                  /> -->
                </template>
              </el-form-item>
              <el-form-item label-width="140px"></el-form-item>
            </div>
          </div>
        </el-form>
        <el-form
          :model="formData3"
          ref="Form3"
          :rules="form3Rules"
          label-width="250px"
          :disabled="isDetail"
        >
          <div v-show="active == 2">
            <div class="box-t1">
              <div class="t">奖品设置</div>
            </div>
            <el-form-item label="活动奖品" prop="RefID">
              <el-button type="primary" class="mg-l-10" @click="selectPrize(false)" round
                >添加奖品</el-button
              >
              <el-input style="display:none;" v-model="formData3.RefID"></el-input>
            </el-form-item>
            <el-form-item label="奖品数量" prop="PrizeCount">
              <el-input-number
                v-Int
                :min="0"
                v-model="formData3.PrizeCount"
                :controls="false"
              ></el-input-number>
              <span style="margin-left: 10px"
                >奖品类型：{{ convertChangePrizeType(this.formData3.PrizeType) }}</span
              >
              <span style="margin-left: 10px" v-if="this.formData3.PrizeType!=4">奖品总库存：{{ this.StockCount }}</span>
            </el-form-item>
            <el-form-item
              label="积分值"
              prop="Bonus"
              v-if="this.formData3.PrizeType === 4"
            >
              <span style="margin-left: 10px">{{ this.formData3.Bonus }}</span>
            </el-form-item>
            <el-form-item
              label="奖品编号"
              prop="Code"
              v-else-if="this.formData3.PrizeType"
            >
              <span style="margin-left: 10px">{{ this.formData3.Code }}</span>
            </el-form-item>
            <el-form-item label="奖品名称" prop="Name">
              <el-input v-model="formData3.Name" class="wd-350" maxlength="15"></el-input>
            <span v-if="formData3.PrizeType==4" style="color:red">*修改积分类型奖项的奖品名称后，生效积分值不变，如有需求请更换奖项</span>
            </el-form-item>
            <el-form-item label="奖品图片" prop="Photo">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarPrize"
              >
                <img
                  v-if="formPrize.img"
                  :src="formPrize.img"
                  class="avatar"
                  alt
                  width="100%"
                />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <div slot="tip" class="el-upload__tip">
                  注意：请上传750PX*750PX，大小在4M以内的图片。仅支持PNG/JPG/JPEG/GIF格式，RGB模式
                </div>
              </el-upload>
              <span v-if="formData3.Photo" @click="handleRemovePrize">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>
            <el-form-item label="奖品展示价">
              <el-input-number
                :min="0"
                v-model="formData.Price"
                :controls="false"
              ></el-input-number>
              <span style="margin-left: 10px"> 元 </span>
            </el-form-item>
            <el-form-item label="实物及虚拟奖品兑奖过期时间">
              <el-input-number
                v-Int
                :min="0"
                v-model="formData.ExpireTime"
                :controls="false"
              ></el-input-number>
              <span style="margin-left: 10px"> 天（设置为0没有过期时间）</span>
              <span style="margin-left: 20px; color: red"
                >为避免客诉，活动上架后，若要更改此项配置。请提前发公告通知用户。
              </span>
            </el-form-item>
            <el-form-item label="奖品介绍说明" prop="PrizeDesc">
              <div class="edit-zindexout">
                <Editor v-model="formData3.PrizeDesc" class="ht-350 wd-800" refN1="c" />
                <div class="edit-zindex height343style" v-if="isDetail"></div>
              </div>
            </el-form-item></div
        ></el-form>
        <el-row style="text-align: center">
          <el-button
            type="primary"
            @click="prev()"
            v-show="this.active != 0 && !this.isEdit"
            >上一步</el-button
          >
          <el-button
            type="primary"
            @click="save()"
            v-show="this.active != 2 && !this.isEdit"
            >下一步</el-button
          >
          <el-button
            type="primary"
            @click="save()"
            v-show="this.active != 2 && this.isEdit"
            >保存</el-button
          >
          <el-button
            type="primary"
            @click="allSave()"
            v-show="!isDetail && this.active == 2"
            >保存</el-button
          >
        </el-row>
      </el-row>
      <Prize ref="prizeRef" :isMultipleChoice="false" :isMultipleCoupon="false" @rowSelecteds="rowSelected"></Prize>
    </div>
    <el-dialog :visible.sync="dmission" width="60%" title="编辑任务">
      <el-form
        :model="missionForm"
        label-width="120px"
        :rules="missionRules"
        ref="missionForm"
      >
        <el-form-item label="任务名称" prop="Name">
          <el-input v-model="missionForm.Name" class="wd-200" maxlength="10"></el-input>
        </el-form-item>
        <el-form-item label="任务图标" prop="Photo">
          <el-upload
            action="#"
            :show-file-list="false"
            class="avatar-uploader"
            :http-request="handleAvatarTask"
          >
            <img
              v-if="missionForm.Photo"
              :src="form.missionImg"
              class="avatar"
              alt
              width="100%"
            />
            <i v-else class="el-icon-plus avatar-uploader-icon"></i>
            <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，750x750</div>
          </el-upload>
          <span v-if="missionForm.Photo" @click="handleRemoveTask">
            <i class="el-icon-delete"></i
          ></span>
        </el-form-item>
        <el-form-item label="任务描述" prop="Content">
          <el-input
            v-model="missionForm.Content"
            class="wd-350"
            maxlength="20"
          ></el-input>
        </el-form-item>
        <el-form-item label="任务性质" prop="MissionNature">
          <el-select
          :disabled="this.missionForm.HasShelfOn&&this.missionForm.HasShelfOn===true"
            v-model="missionForm.MissionNature"
            @change="missionNatureChange(missionForm.MissionNature)"
            size="small"
            placeholder="请选择"
            style="width: 120px"
            clearable
          >
            <el-option :value="1" label="内置" />
            <el-option :value="2" label="IMS" />
          </el-select>
        </el-form-item>
        <el-form-item
          label="任务规则"
          v-if="this.missionForm.MissionNature === 2"
          prop="MissionRuleID"
        >
          <el-select
          :disabled="this.missionForm.HasShelfOn&&this.missionForm.HasShelfOn===true"
            v-model="missionForm.MissionRuleID"
            filterable
            placeholder="请选择ims规则引擎"
            style="width: 290px"
          >
            <el-option
              v-for="item in imsrules"
              :key="item.Code"
              :label="item.Name"
              :value="item.Code"
            >
              <span style="float: left">{{ item.Code }}</span>
              <span
                style="
                  float: right;
                  color: #409eff;
                  font-size: 13px;
                  max-width: 400px;
                  text-overflow: ellipsis;
                "
                >{{ item.Name }}</span
              >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          label="任务规则"
          v-if="this.missionForm.MissionNature === 1"
          prop="MissionRule"
        >
          <el-radio-group v-model="missionForm.MissionRule" :disabled="this.missionForm.HasShelfOn&&this.missionForm.HasShelfOn===true" @change="missionRuleChange">
            <el-radio :label="1">积分兑换</el-radio>
             <!-- <el-radio :label="2">好友助力（好友需完成登录注册）
            </el-radio>
            <div style="display:inline;">
            <span style="font-size:14px;color:red;">功能下线提示</span>
            <el-tooltip
                    class="item"
                    effect="light"
                    placement="top-start"
                >
                <span slot="content" style="color: red"
                >使用该功能可能会因用户投诉<a style="color:blue;" @click="goShowTips">存在诱导分享</a>而被微信判定违规进行处理，<br/>我们将于2023年7月3日24点下线该功能，新增抽奖请勿使用。</span
              >
                 <div class="title-middle-icon">?</div>
                </el-tooltip>
                </div> -->
            <el-radio :label="3" v-show="false">IMS</el-radio>
            <el-radio v-if="missionForm.MissionRule == 4 || IsCanWechatConfig" :label="4">企微加客户联系人发放</el-radio>
            <!-- <el-radio :label="5">企微入群发放</el-radio> -->
          </el-radio-group>
        </el-form-item>
        <el-form-item label="奖励性质" prop="RewardNature">
          <el-select
            v-model="missionForm.RewardNature"
            size="small"
            placeholder="请选择"
            style="width: 120px"
            clearable
          >
            <el-option :value="1" label="内置" />
          </el-select>
        </el-form-item>
        <el-form-item label="奖励类型" prop="RewardType">
          <el-radio-group v-model="missionForm.RewardType">
            <el-radio :label="1">机会券</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="任务配置" prop="IsSetSchedule">
          <el-switch
            v-model="missionForm.IsSetSchedule"
            @change="setScheduleChange(missionForm.IsSetSchedule)"
            :disabled="
              this.missionForm.MissionRule != undefined &&
              this.missionForm.MissionRule === 1
            "
          ></el-switch>
          <span class="mg-l-10"> 业务配置任务进度 </span>
        </el-form-item>
        <el-form-item label="任务节点完成值" prop="NodeValue">
          <el-input-number
            v-Int
            :min="1"
            :disabled="
              !this.missionForm.IsSetSchedule || this.missionForm.IsSetSchedule === false
            "
            v-model="missionForm.NodeValue"
            :controls="false"
          ></el-input-number>
        </el-form-item>
        <el-form-item
          label="积分兑换"
          v-if="
            this.missionForm.MissionRule === 1 && this.missionForm.MissionNature === 1
          "
          prop="Bonus"
        >
          <el-input-number
            v-Int
            :min="1"
            v-model="missionForm.Bonus"
            :controls="false"
          ></el-input-number>
          <span class="mg-l-10"> 积分兑换1个机会券 </span>
          <span style="margin-left: 20px; color: red"
            >为避免客诉，抽奖开始后，若要更改此项配置。请提前发公告通知用户。</span
          >
        </el-form-item>

       <el-form-item
          label="添加指定企微客户联系人获"
          v-if="
            this.missionForm.MissionRule === 4 && this.missionForm.MissionNature === 1
          "
        >
          <el-input-number
            v-Int
            :min="1"
            v-model="missionForm.Bonus"
            :controls="false"
          ></el-input-number>
          <span class="mg-l-3"> 个机会券 </span>
         <el-button size="mini" type="primary" @click="show('type1', 'WeComContactsConfig')"
          >配置企微客户联系人</el-button
        >
        <el-tooltip
          class="item"
          effect="dark"
          content="此处配置的企微客户联系人用于C端校验，用户仅可通过本活动添加圈定的客户联系人中的任意一个才可获得机会，且不可重复获得"
          placement="top-start"
        >
          <i class="el-icon-info"></i>
        </el-tooltip>
        <el-button
          style="margin-left: 10px;"
          size="mini"
          type="primary"
          @click="show('type4', 'WeComContactsQrCode')"
          >选择联系人企微二维码</el-button
        >
        <el-tooltip
          class="item"
          effect="dark"
          content="小程序环境下，当用户尚未添加企微客户联系人时，展示于游戏活动页面引导用户添加获取机会"
          placement="top-start"
        >
          <i class="el-icon-info"></i>
        </el-tooltip>
        </el-form-item>

        <el-form-item
          label="达到任务节点完成值可获得"
          v-if="
            this.missionForm.MissionRule === 2 || this.missionForm.MissionNature === 2
          "
          prop="ChanceCouponCount"
        >
          <el-input-number
            v-Int
            :min="1"
            v-model="missionForm.ChanceCouponCount"
            :controls="false"
          ></el-input-number>
          <span class="mg-l-10"> 个机会券 </span>
           <span style="margin-left: 20px; color: red"
                >为避免客诉，抽奖开始后，若要更改此项配置。请提前发公告通知用户。</span
              >
        </el-form-item>
        <el-form-item label="" prop="IsSetLimit"
        v-if="
            this.missionForm.MissionRule === 0 ||this.missionForm.MissionRule === 1 ||this.missionForm.MissionRule === 2 ||this.missionForm.MissionRule === 3
          ">
          <el-switch
            v-model="missionForm.IsSetLimit"
            @change="setLimitChange(missionForm.IsSetLimit)"
            :disabled="this.limitDisable"
          ></el-switch>
          <span class="mg-l-10" v-if="this.missionForm.MissionRule === 1">
            设置兑换上限
            <span class="mg-l-10" style="color: red"> 活动期间每人 </span>
          </span>
          <span class="mg-l-10" v-else> 设置节点触发上限 </span>
          <el-select
            class="mg-l-10"
            v-model="missionForm.NodeRegion"
            style="width: 130px"
            clearable
            :disabled="
              this.limitDisable ||
              !this.missionForm.IsSetLimit ||
              this.missionForm.IsSetLimit === false
            "
          >
            <el-option
              :label="this.missionForm.MissionRule === 3 ? '活动期间' : '最多'"
              :value="1"
            ></el-option>
            <el-option label="每日" :value="2"></el-option>
            <el-option
              v-if="this.missionForm.MissionRule === 3"
              label="每周"
              :value="3"
            ></el-option>
            <el-option
              v-if="this.missionForm.MissionRule === 3"
              label="每月"
              :value="4"
            ></el-option>
          </el-select>
          <span
            class="mg-l-10"
            style="color: red"
            v-if="this.missionForm.MissionRule === 1"
          >
            允许兑换
          </span>
          <span class="mg-l-10" style="color: red" v-else> 每人允许触发 </span>

          <el-input-number
            :disabled="
              !this.missionForm.IsSetLimit || this.missionForm.IsSetLimit === false
            "
            v-Int
            :min="1"
            v-model="missionForm.TriggerCountLimit"
            :controls="false"
          ></el-input-number>
          <span class="mg-l-10" v-if="this.missionForm.MissionRule === 1">
            个机会券
          </span>
          <span class="mg-l-10" v-else> 次 </span>
        </el-form-item>



        <el-form-item label="" prop="IsSettingNewUser" v-if="this.missionForm.MissionRule === 2">
          <el-switch
            v-model="missionForm.IsSettingNewUser"
          ></el-switch>
          <span class="mg-l-10"> 设置仅当天卡激活用户算作助力人 </span>
        </el-form-item>


        <el-form-item label="排序权重" prop="Rank">
          <el-input-number
            v-Int
            :min="0"
            v-model="missionForm.Rank"
            :controls="false"
          ></el-input-number>
        </el-form-item>
        <el-form-item label="任务跳转" v-if="this.missionForm.MissionNature === 2">
          <system
            ref="editSys"
            :sysRes="resList[0]"
            :isSysEdit="false"
            :mallID="10008"
          ></system>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dmission = false">取 消</el-button>
        <el-button type="primary"  v-if="this.formData.Status != 2 && this.formData.Status != 3" @click="saveLotteryMission()">确 定</el-button>
      </span>
    </el-dialog>
    <wecom :type="popType" :selectId="configid" v-if="popShow" @close="close" @getData="setTypeData" :status="this.formData.Status" />
  </div>
</template>
<script>
import Editor from "@/components/Editor";
import Prize from "@/components/Prize";
import { getWecomConfig } from '@/api/lottery/globalconfig'
import {
  addMission,
  modifyBaseMission,
  GetMissionByID,
  editRuleConfig,
  getRuleConfigByID,
  addPrizeMulti,
  getPrizeMultiApi,
  getImsRulesList,
  getLotteryMissionList,
  addLotteryMission,
  shelfOnLotteryMission,
  shelfOffLotteryMission,
  getJoinRecordCount,
} from "@/api/lottery/mission";
import { getMemberCardTypeList, getStockCount } from "@/api/lottery/lotterytype";
import { formatImgUrl, uploadSuccess, parseFilePath } from "@/utils";
import Pagination from "@/components/Pagination";
import imgup from "@/components/ImgUp";
import { mapGetters } from "vuex";
import { getRes, updateRes } from "@/api/system";
import System from "@/components/System";
import qwForm from '@/components/qw/qwForm'
import wecom from '@/components/qw/wecom'
export default {
  components: { Prize, Editor, Pagination, imgup, System, qwForm,wecom },
  data() {
    const validateMemberList = (rule, value, callback) => {
      if (!value) {
        callback(new Error("所选会员列表不能为空"));
      } else if (value.length == 0) {
        callback(new Error("所选会员列表不能为空"));
      } else {
        callback();
      }
    };
        const validateNodeRegion  = (rule, value, callback) => {
          if (this.missionForm.IsSetLimit && this.missionForm.IsSetLimit === true) {
        if (!value || value == null||value===0) {
           callback(new Error("所选会员列表不能为空"));
        } else {
          callback();
        }
      }
    };

    return {
      form: {
        name: "",
        region: "beijing",
        img: "",
        txt: "<p>hello world!!</p>",
        photo: "",
        missionImg: "",
        wxImg: "",
      },
      formPrize: {
        img: "",
      },
      opt: 0,
      active: 0,
      dmission: false,
      isDetail: false,
      isEdit: false,
      isPrizeList: false,
      StockCount: 0,
      memberTypeList: [],
      configid:0,
      IsCanWechatConfig:false,
      popType: '',
      popShow: false,
      formData: {
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        DateTime: [],
        Name: "",
        Content: "",
        Explain: "",
        ExpireTime: 0,
        PrizeName: "",
        Photo: "",
        ImgUrl: "",
        WeixinRelay: { Title: "", Content: "", Photo: "" },
        ConditionType: 2,
        Status:0,
      },
      formData2: {
        lotteryID: 0,
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        JoinMemberTypeList: [],
        IsNotShowChanceAdd:true,
        IsOpenJoinThreshold: false,
        ThresholdType: 0,
        IsOpenAddWeComContacts: false,
        WeComContactsSendChance: 1,
        IsOpenAddWeComCrowd: false,
        WeComCrowdSendChance: 1,
        ThresholdFirstID: '',
        ThresholdSecondID: '',
        WeComContactsConfig: '', //机会加赠企微联系人配置
        WeComContactsQrCode: '', //机会加赠企微
        WeComCrowdConfig: '', //机会加赠企微群
        WeComCrowdQrCode: '', //机会加赠企微群码配置
      },
      missionTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
      },
      formData3: {
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        LotteryType: 10,
        PrizeType:0
      },
      formData4: {
        IsNotShowChanceAdd:true,
        IsOpenJoinThreshold: false,
        ThresholdType: 0,
        IsOpenAddWeComContacts: false,
        WeComContactsSendChance: 1,
        IsOpenAddWeComCrowd: false,
        WeComCrowdSendChance: 1,
        ThresholdFirstID: '',
        ThresholdSecondID: '',
        WeComContactsConfig: '', //机会加赠企微联系人配置
        WeComContactsQrCode: '', //机会加赠企微
        WeComCrowdConfig: '', //机会加赠企微群
        WeComCrowdQrCode: '', //机会加赠企微群码配置
      },
      missionForm: {
        NodeValue: 1,
        IsSetSchedule: false,
        MissionRule: null,
        RewardNature: 1,
        RewardType: 1,
        Photo: "sp_mall/6f/v9/we/ec-45c4-4a25-9b5d-fd105d96d84d.png",
        WeComContactsConfig:'',
        WeComContactsQrCode:'',
        WeComCrowdConfig:'',
        WeComCrowdQrCode:''
      },
      limitDisable: false,
      isSysEdit: false,
      resList: [{}],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      searchData: {},
      DateTime: [],
      form1Rules: {
        Name: [{ required: true, message: "必填", trigger: "blur" }],
        Content: [{ required: true, message: "必填", trigger: "blur" }],
        Photo: [{ required: true, message: "必填", trigger: "blur" }],
        DateTime: [{ required: true, message: "必填", trigger: "change" }],
        Rank: [{ required: true, message: "必填", trigger: "blur" }],
        ConditionType: [{ required: true, message: "必填", trigger: "blur" }],
        LimitCount: [{ required: true, message: "必填", trigger: "blur" }],
      },
      form2Rules: {
        JoinMemberTypeList: [
          { required: true, trigger: "focus", validator: validateMemberList },
        ],
      },
      form3Rules: {
        Name: [{ required: true, message: "必填", trigger: "blur" }],
        PrizeCount: [{ required: true, message: "必填", trigger: "blur" }],
        //Price: [{ required: true, message: "必填", trigger: "blur" }],
        RefID: [{ required: true, message: "必填", trigger: "blur" }],
        Photo: [{ required: true, message: "必填", trigger: "blur" }],
        PrizeDesc: [{ required: true, message: "必填", trigger: "blur" }],
      },
      missionRules: {
        Name: [{ required: true, message: "必填", trigger: "blur" }],
        //Price: [{ required: true, message: "必填", trigger: "blur" }],
        //Photo: [{ required: true, message: "必填", trigger: "blur" }],
        MissionNature: [{ required: true, message: "必填", trigger: "blur" }],
        MissionRuleID: [{ required: true, message: "必填", trigger: "blur" }],
        RewardNature: [{ required: true, message: "必填", trigger: "blur" }],
        RewardType: [{ required: true, message: "必填", trigger: "blur" }],
        MissionRule: [{ required: true, message: "必填", trigger: "blur" }],
        IsSetSchedule: [{ required: true, message: "必填", trigger: "blur" }],
        Bonus: [{ required: true, message: "必填", trigger: "blur" }],
        ChanceCouponCount: [{ required: true, message: "必填", trigger: "blur" }],

      },
    };
  },
  created() {
    this.opt = this.$route.query.opt;
    let id = this.$route.query.id;
    this.isDetail = this.$route.query.isDetail == "true" ? true : false;
    let isPrizeList = this.$route.query.isPrizeList == "true" ? true : false;
    if (isPrizeList) {
      this.active = 2;
    }

    this.getConfig()
    this.initMemberTypeList();
    this.getImsRulesList();
    if (id && id > 0) {
      if (this.isDetail) {
        this.$route.meta.title = "活动详情";
      } else {
        this.$route.meta.title = "编辑活动";
        this.isEdit = true;
      }
      this.getByID(id).then(() => {
        this.getRuleConfigByID(id);
        this.getPrizeMulti(id);
        this.getMissionTable();
      });
    }
  },
  computed: {
    ...mapGetters(["mallId", "mallInfo"]),
  },
  methods: {
    async conditionTypeChange(value){
      if (value != undefined) {
        if (value === 2) {
          this.formData.LimitCount = 0;
        }
      }},
    async missionRuleChange(value) {
      if (value != undefined) {
          this.missionForm.IsSettingNewUser = false;
        if (value === 1) {
          this.missionForm.NodeValue = 1;
          this.missionForm.IsSetSchedule = false;
        } else if (value === 2) {
          this.missionForm.IsSetSchedule = true;
        }else if(value === 4){
          this.missionForm.NodeValue = 1;
          this.missionForm.IsSetSchedule = false;
        }else if(value === 5){
          this.missionForm.NodeValue = 1;
          this.missionForm.IsSetSchedule = false;
        }
      }
    },
    async getConfig() {
      let data = {
        mallID: this.$route.query.mallID,
      }
      let { d } = await getWecomConfig(data)
      this.IsCanWechatConfig = d
    },
    close() {
      this.popShow = !this.popShow
    },
    show(type, currentStatus) {
      debugger
      this.popType = type
      this.popShow = true
      this.currentStatus = currentStatus
      //console.log(this.formData4[currentStatus], currentStatus)
      this.configid = this.formData4[currentStatus]
      //console.log(this.id, this.formData4[this.currentStatus])
    },
    setTypeData(e) {
      if (this.formData.Status != 0) {
        this.close()
        return
      }
      if (this.popType != 'type4' && this.popType != 'type5') {
        this.formData4[this.currentStatus] = e.id
      } else {
        this.formData4[this.currentStatus] = e.businessConfigId
      }
      this.close()
    },
    goShowTips(){
      window.open("https://developers.weixin.qq.com/miniprogram/product/#_5-1-%E6%BB%A5%E7%94%A8%E5%88%86%E4%BA%AB%E8%A1%8C%E4%B8%BA", "_blank");
    },
    setLimitChange(value) {
      if (!value || value === false) {
        this.missionForm.NodeRegion = null;
        this.missionForm.TriggerCountLimit = 1;
      }else{
          this.missionForm.TriggerCountLimit = 1;
      }
    },
    setScheduleChange(value) {
      if (!value || value === false) {
        this.missionForm.NodeValue = 1;
      }
    },
    missionNatureChange(value) {
      if (value && value === 2) {
        this.missionForm.MissionRule = 3;
      } else {
        this.missionForm.MissionRule = null;
      }
    },
    redirectJoinList(id) {
      let { href } = this.$router.resolve({
        name: "MissionJoinList",
        query: { missionID: id, mallID: this.$route.query.mallID },
      });
      window.open(href, "_blank");
    },
    async missionShelfOnOp(data) {
      if (!data.ID || data.ID <= 0) {
        this.$message.warning("请先编辑任务信息");
        return;
      }
      let res = await shelfOnLotteryMission({ ID: data.ID });
      if (res.m == 1) {
        this.$message.success("启用成功");
        this.getMissionTable();
      } else {
        this.$message.error(res.e);
      }
    },
    async missionShelfOffOp(data) {
      let res = await shelfOffLotteryMission({ ID: data.ID });
      if (res.m == 1) {
        this.$message.success("禁用成功");
        this.getMissionTable();
      } else {
        this.$message.error(res.e);
      }
    },
    async editSpecialMission(e, index) {
      this.limitDisable = false;
      let row = _.cloneDeep(e);
      this.form.missionImg = "";
      if (row.Photo) {
        let file = parseFilePath(row.Photo);
        this.form.missionImg = `${file.prev}`;
      }
      console.log(row.ID,"row.MissionID");
      let res = await getJoinRecordCount({ID:row.ID});
      if (res.d > 0) {
        this.limitDisable = true;
      }
      //this.missionForm =  {NodeValue:1,IsSetSchedule:false,MissionRule:null,RewardNature:1,RewardType:1};
      this.missionForm = row;
      this.missionForm = Object.assign({}, this.missionForm);
      if (this.missionForm.NodeRegion === 0) {
        this.missionForm.NodeRegion = null;
      }
      this.getRes({ resIDList: [row.SysfunctionResID] });
      this.dmission = true;

this.formData4.WeComContactsConfig = e.WeComContactsConfig
this.formData4.WeComContactsQrCode = e.WeComContactsQrCode
this.formData4.WeComCrowdConfig = e.WeComCrowdConfig
this.formData4.WeComCrowdQrCode = e.WeComCrowdQrCode

    },
        checkForm3() {
      if (this.missionForm.IsSetLimit && this.missionForm.IsSetLimit === true) {
        if (!this.missionForm.NodeRegion || this.missionForm.NodeRegion == null||this.missionForm.NodeRegion===0) {
          this.$message.warning("请设置节点触发上限！");
          return false;
        } else if(!this.missionForm.NodeValue || this.missionForm.NodeValue == null||this.missionForm.NodeValue===0) {
          this.$message.warning("请设置节点触发上限！");
          return false;
        }
        else {
          return true;
        }
      }
    },
    async saveLotteryMission() {
       let check = this.checkForm3();
        if (check != undefined && check === false) return;
      this.$refs.missionForm.validate((val) => {
        if (val) {
          this.addLotteryMission();
        }
      });
    },
    async addLotteryMission() {
      this.missionForm.LotteryID = this.formData.ID;
      if (this.missionForm.MissionNature === 2) {
        var resdata = this.$refs.editSys.getData();
        resdata.mallID = this.$route.query.mallID;
        if (this.opt == 3) {
          resdata.ID = 0;
        }
        var result = await updateRes({ updateList: [resdata] });
        if (result.m == 1) {
          this.missionForm.sysfunctionResID = result.d[0];
        } else {
          this.$message.error(res.e);
          return;
        }
        let item = this.imsrules.find((it) => it.Code == this.missionForm.MissionRuleID);
        if (item) {
          this.missionForm.MissionRuleName = item.Name;
        }
      }else{
        if(this.missionForm.MissionRule === 4){
          if(this.formData4.WeComContactsConfig === ''){
            this.$message.error("请配置企微客户联系人");
            return;
          }else if(this.formData4.WeComContactsQrCode === ''){
            this.$message.error("请配置企微客户联系人二维码");
            return;
          }
          if(this.missionForm.Bonus == undefined){
            this.missionForm.Bonus = 1;
          }
          this.missionForm.ChanceCouponCount = this.missionForm.Bonus;
           this.missionForm.WeComContactsConfig = this.formData4.WeComContactsConfig
           this.missionForm.WeComContactsQrCode = this.formData4.WeComContactsQrCode
        }else if(this.missionForm.MissionRule === 5){
          if(this.formData4.WeComCrowdConfig === ''){
            this.$message.error("请配置企微群信息");
            return;
          }else if(this.formData4.WeComCrowdQrCode === ''){
            this.$message.error("请配置企微群二维码");
            return;
          }
          if(this.missionForm.Bonus == undefined){
            this.missionForm.Bonus = 1;
          }
          this.missionForm.ChanceCouponCount = this.missionForm.Bonus;
           this.missionForm.WeComCrowdConfig = this.formData4.WeComCrowdConfig
           this.missionForm.WeComCrowdQrCode = this.formData4.WeComCrowdQrCode
        }
      }

      if(this.missionForm.NodeRegion === null){
        this.$delete(this.missionForm,'NodeRegion')
      }
      let res = await addLotteryMission(this.missionForm);
      if (res.m == 1) {
        this.dmission = false;
        this.getMissionTable();
        this.$message.success("保存成功");
      } else {
        this.$message.error(res.e);
      }
    },
    async getMissionTable() {
      this.missionTable.listLoading = true;
      let req = {
        LotteryID: this.formData.ID,
      };
      let res = await getLotteryMissionList(req);
      if (res.d) {
        this.missionTable.pageData = res.d;
      }
      this.missionTable.listLoading = false;
    },
    async getRes(data) {
      await getRes(data).then((res) => {
        this.resList = res?.d || [{}];
      });
    },
    async getImsRulesList() {
      let res = await getImsRulesList({ mallID: this.mallId });
      if (res.m == 1) {
        this.imsrules = res.d;
      }
    },
    selectMission() {
      this.limitDisable = false;
      this.missionForm = {
        NodeValue: 1,
        IsSetSchedule: false,
        IsSettingNewUser: false,
        MissionRule: null,
        RewardNature: 1,
        RewardType: 1,
        Photo: "sp_mall/6f/v9/we/ec-45c4-4a25-9b5d-fd105d96d84d.png",
        WeComContactsConfig:'',
        WeComContactsQrCode:'',
        WeComCrowdConfig:'',
        WeComCrowdQrCode:''
      };
      let prev = formatImgUrl(this.missionForm.Photo, 150, 150);
      this.form.missionImg = `${prev}`;
      this.dmission = true;
    },
    missionPaginationFunc(e) {
      this.missionTable.pageIndex = e.page;
      this.missionTable.pageSize = e.limit;
      this.missionTable.listLoading = true;
      this.getMissionTable();
    },

    selectPrize() {
      if (this.formData.Status === 1) {
        this.$confirm("活动已发布，为避免客诉，请谨慎更换奖品!", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
        }).then(() => {
          this.$refs.prizeRef.showDialog();
        });
      } else {
        this.$refs.prizeRef.showDialog();
      }
    },
    goBack() {
      let params = { mallID: this.$route.query.mallID, lotteryType: 10 };
      this.$router.push({ name: "GameIndex", query: params });
    },
    changeStep(e) {
      if (this.isEdit || this.isDetail) {
        this.active = e;
      }
    },
    async initMemberTypeList() {
      let res = await getMemberCardTypeList({
        MallID: this.$route.query.mallID,
      });
      if (res.d) {
        this.memberTypeList = res.d;
        this.memberTypeList.forEach((it) => (it.Code = parseInt(it.Code)));
        this.formData2.JoinMemberTypeList = res.d.map((m) => m.Code);
      }
    },

    async getStock(id, type) {
      let res = await getStockCount({ PrizeType: type, RefID: id });
      if (res.d) {
        this.StockCount = res.d;
      }
    },
    formatImgUrl: formatImgUrl,

    next() {
      if (++this.active > 1) this.active = 2;
    },
    back() {
      if (--this.active < 1) this.active = 0;
    },

    allSave() {
      this.addPrizeMulti();
    },
    prev() {
      this.back();
    },
    async addPrizeMulti() {
      this.$refs.Form3.validate((val) => {
        if (val) {
          this.savePrizeMulti();
        }
      });
    },
    async savePrizeMulti() {
      this.formData3.LotteryID = this.formData.ID;
      this.formData3.lotteryType = 10;
      this.formData3.MissionShowPrice = this.formData.Price;
      this.formData3.ExpireTime = this.formData.ExpireTime;
      let res = await addPrizeMulti(this.formData3);
      if (res.m == 1) {
        this.getPrizeMulti(this.formData3.LotteryID);
        this.$message.success("保存成功");
      } else {
        this.$message.error(res.e);
      }
    },
    async getPrizeMulti(lotteryID) {
      let res = await getPrizeMultiApi({ lotteryID: lotteryID });
      if (res.d) {
        this.formData3 = res.d;
        let file = parseFilePath(res.d.Photo);
        this.formPrize.img = `${file.prev}`;
        this.getStock(res.d.RefID, res.d.PrizeType);
      }
    },
    convertRewardType(type) {
      switch (type) {
        case 1:
          return "机会券";
          break;
        default:
          return "";
          break;
      }
    },
    convertEditDesc(status){
      if(status == 0 || status == 1){
        return "编辑";
      }else{
        return "查看";
      }
    },
    convertRewardNature(type) {
      switch (type) {
        case 1:
          return "内置";
          break;
        default:
          return "";
          break;
      }
    },
    convertMissionRule(type) {
      switch (type) {
        case 1:
          return "积分兑换";
          break;
        case 2:
          return "好友助力";
          break;
        case 3:
          return "IMS";
          break;
        case 4:
          return "企微加客户联系人发放";
          break;
        case 5:
          return "企微入群发放";
          break;
        default:
          return "";
          break;
      }
    },
    convertMissionNature(type) {
      switch (type) {
        case 1:
          return "内置";
          break;
        case 2:
          return "IMS";
          break;
        default:
          return "";
          break;
      }
    },
    convertChangePrizeType(type) {
      switch (type) {
        case 1:
          return "实物";
          break;
        case 2:
          return "虚拟商品";
          break;
        case 3:
          return "券";
          break;
        case 4:
          return "积分";
          break;
        default:
          return "";
          break;
      }
    },
    convertPrizeCategory(type) {
      switch (type) {
        case 1:
          return "普通款";
          break;
        case 2:
          return "隐藏款";
          break;
        default:
          return "";
          break;
      }
    },

    async getList() {
      if (this.formData.ID) {
        this.searchData.LotteryID = this.formData.ID;
      }
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await getFakeDatasApi(this.searchData);
      if (res.d) {
        this.table.pageData = res.d.DataList;
        this.table.total = res.d.TotalCount;
      } else {
        this.table.pageData = [];
        this.table.total = 0;
      }
      this.table.listLoading = false;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },

    async getByID(id) {
      let res = await GetMissionByID({ id: id });
      if (res.d) {
        res.d.DateTime = [res.d.StartTime, res.d.EndTime];
        this.formData = res.d;
        this.formData.ID = id;
        if (res.d.Photo) {
          let missionPhoto = parseFilePath(res.d.Photo);
          this.form.photo = `${missionPhoto.prev}`;
        }
        if (res.d.WeixinRelay.Photo) {
          let file = parseFilePath(res.d.WeixinRelay.Photo);
          this.form.img = `${file.prev}`;
        }
        if(res.d.Price===null){
        this.$delete(this.formData,'Price');
        }

      }
    },
    async getRuleConfigByID(id) {
      let res = await getRuleConfigByID({ id: id });
      if (res.d != null && res.d.ID > 0) {
        //this.formData2 = res.d;
        this.formData2.JoinMemberTypeList = res.d.JoinMemberTypeList
          ? res.d.JoinMemberTypeList
          : [];
        this.formData4.IsNotShowChanceAdd=true,
        this.formData4.IsOpenJoinThreshold= res.d.IsOpenJoinThreshold
        this.formData4.ThresholdType= res.d.ThresholdType
        this.formData4.ThresholdFirstID= res.d.ThresholdFirstID
        this.formData4.ThresholdSecondID= res.d.ThresholdSecondID
        this.formData4.IsOpenAddWeComContacts= false
        this.formData4.WeComContactsSendChance= 1
        this.formData4.IsOpenAddWeComCrowd= false
        this.formData4.WeComCrowdSendChance= 1
        this.formData4.WeComContactsConfig= '' //机会加赠企微联系人配置
        this.formData4.WeComContactsQrCode= '' //机会加赠企微
        this.formData4.WeComCrowdConfig= '' //机会加赠企微群
        this.formData4.WeComCrowdQrCode= '' //机会加赠企微群码配置

      } else {
        if (this.isEdit || this.isDetail) {
          this.formData2.JoinMemberTypeList = [];
        }
      }
      this.formData2.LotteryID = id;
    },
    checkForm() {
      if (this.formData.ConditionType && this.formData.ConditionType === 1) {
        if (!this.formData.LimitCount || this.formData.LimitCount == null) {
          this.$message.warning("请输入开奖人数门槛");
          return false;
        } else {
          return true;
        }
      }
    },
    save() {
      if (this.active == 0) {
        let check = this.checkForm();
        if (check != undefined && check === false) return;
        this.$refs.Form1.validate((val) => {
          if (val) {
            this.formData.StartTime = this.formData.DateTime[0];
            this.formData.EndTime = this.formData.DateTime[1];
            if (this.formData.ID > 0) {
              this.modifyBaseMission();
            } else {
              this.addMission();
            }
          }
        });
      } else if (this.active == 1) {
        this.$refs.Form2.validate((val) => {
          if (val) {
            this.editRuleConfig();
          }
        });
      } else if (this.active == 2) {
        this.addPrizeMulti();
      }
    },
    async addMission() {
      let res = await addMission(this.formData);
      if (res.m != 1) {
        this.$message.error(res.e);
        return;
      } else {
        this.formData.ID = res.d;
        if (!this.isEdit) {
          this.next();
        } else {
          this.$message.success("保存成功");
        }
      }
    },
    async modifyBaseMission() {
      let res = await modifyBaseMission(this.formData);
      if (res.m != 1) {
        this.$message.error(res.e);
        return;
      } else {
        if (!this.isEdit) {
          this.next();
        } else {
          this.$message.success("保存成功");
        }
      }
    },
    async editRuleConfig() {
      this.formData2.LotteryID = this.formData.ID;
      this.formData2.ID = 0;
      this.formData2.LotteryType = 10;

      //企微
      if(this.$refs['qwForm'] == undefined){
        this.formData2.IsOpenJoinThreshold = false
         // 未打开参与门槛限制
        this.formData2.ThresholdType = 0
        this.formData2.ThresholdFirstID = ''
        this.formData2.ThresholdSecondID = ''
        this.formData2.IsOpenAddWeComContacts = false
        this.formData2.WeComContactsSendChance = 1
        this.formData2.WeComContactsConfig = ''
        this.formData2.WeComContactsQrCode = ''
        this.formData2.IsOpenAddWeComCrowd = false
        this.formData2.WeComCrowdSendChance = 1
        this.formData2.WeComCrowdConfig = ''
        this.formData2.WeComCrowdQrCode = ''
      }else{
         var wecomData = this.$refs['qwForm'].getData()
        this.formData2.IsOpenJoinThreshold = wecomData.IsOpenJoinThreshold
        if (wecomData.IsOpenJoinThreshold) {
        if (wecomData.ThresholdType == '' || wecomData.ThresholdType == 0) {
          this.$message.error('请选择参与门槛')
          return
        }
        if (wecomData.ThresholdType == 1) {
          if (wecomData.ThresholdFirstID == '') {
            this.$message.error('请配置企微客户联系人')
            return
          }
          if (wecomData.ThresholdSecondID == '') {
            this.$message.error('请配置联系人企微二维码')
            return
          }
        } else if (wecomData.ThresholdType == 2) {
          if (wecomData.ThresholdFirstID == '') {
            this.$message.error('请配置企微群')
            return
          }
          if (wecomData.ThresholdSecondID == '') {
            this.$message.error('请配置企微群二维码')
            return
          }
        } else if (wecomData.ThresholdType == 3) {
          if (wecomData.ThresholdFirstID == '') {
            this.$message.error('请配置企微客户')
            return
          }
        } else {
          this.$message.error('请选择参与门槛')
          return
        }

        // 打开了参与门槛限制
        this.formData2.ThresholdType = wecomData.ThresholdType
        this.formData2.ThresholdFirstID = wecomData.ThresholdFirstID
        this.formData2.ThresholdSecondID = wecomData.ThresholdSecondID
      } else {
        // 未打开参与门槛限制
        this.formData2.ThresholdType = 0
        this.formData2.ThresholdFirstID = ''
        this.formData2.ThresholdSecondID = ''
      }
      }

        this.formData2.IsOpenAddWeComContacts = false
        this.formData2.WeComContactsSendChance = 1
        this.formData2.WeComContactsConfig = ''
        this.formData2.WeComContactsQrCode = ''
        this.formData2.IsOpenAddWeComCrowd = false
        this.formData2.WeComCrowdSendChance = 1
        this.formData2.WeComCrowdConfig = ''
        this.formData2.WeComCrowdQrCode = ''

      let res = await editRuleConfig(this.formData2);
      if (res.m != 1) {
        this.$message.error(res.e);
        return;
      } else {
        if (!this.isEdit) {
          this.next();
        } else {
          this.$message.success("保存成功");
        }
      }
    },
    async handleAvatarMission(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 415 });
        let prev = formatImgUrl(res.path, 150, 83);
        this.form.photo = `${prev}`;
        this.formData.Photo = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleRemoveMission() {
      this.form.photo = ``;
      this.formData.Photo = ``;
      return false;
    },
    async handleRemoveTask() {
      this.missionForm.Photo = `sp_mall/6f/v9/we/ec-45c4-4a25-9b5d-fd105d96d84d.png`;
      let prev = formatImgUrl(this.missionForm.Photo, 150, 150);
      this.form.missionImg = `${prev}`;
      return false;
    },
    async handleAvatarTask(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 });
        let prev = formatImgUrl(res.path, 150, 150);
        this.form.missionImg = `${prev}`;
        this.missionForm.Photo = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },

    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { ratioWidth: 5, ratioHeight: 4 });
        let prev = formatImgUrl(res.path, 200, 160);
        this.form.img = `${prev}`;
        this.formData.WeixinRelay.Photo = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleRemove() {
      this.form.img = ``;
      this.formData.WeixinRelay.Photo = ``;
      return false;
    },
    async handleAvatarPrize(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 });
        let prev = formatImgUrl(res.path, 200, 200);
        this.formPrize.img = `${prev}`;
        this.formData3.Photo = `${res.path}`;
        debugger;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleRemovePrize() {
      this.formPrize.img = ``;
      this.formData3.Photo = ``;
      return false;
    },
    rowSelected(data) {
      var e ={}
      if(Array.isArray(data)){
        e = data[0]
      }else{
        e = data
      }
      e.ShelfStatus = 1;
       if(e.PrizeType===4){
          e.RefID = 0;
          //this.StockCount = 0;
       }
      e.ID = this.formData3.ID;
      this.formPrize.img = ``;
      this.formData3 = e;
      if(e.PrizeType!=4){
      this.getStock(e.RefID, e.PrizeType);
      }
    },
  },
};
</script>
<style lang="scss">
.height343style {
  width: 800px;
  height: 343px;
}
.form-selfitem {
  margin-bottom: 0px !important;
}
.self-cell {
  font-size: 12px;
}
.avatar-uploader .el-upload {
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
  width: 178px;
  height: 178px;
  line-height: 178px;
  text-align: center;
}
.avatar {
  width: 178px;
  display: block;
}
.center input {
  text-align: center;
}
// 界面设置
.interface {
  display: flex;
  margin: 20px 40px;
  .name {
    font-family: PingFangSC-Medium;
    font-size: 16px;
    color: #303133;
    line-height: 18px;
    margin-bottom: 20px;
    font-weight: 600;
  }
  .interface-left {
    flex: 0 0 600px;
    padding-top: 20px;
    position: relative;
    .phone-mould {
      position: absolute;
      left: 432px;
      top: 95px;
      .phone-mould-li {
        padding-top: 20px;
      }
    }
    .phone {
      width: 417px;
      height: 959px;
      padding: 58px 20px;
      border: 1px solid #dcdfe6;
      border-radius: 50px;
      position: relative;
      overflow: auto;
      .phone-home {
        position: absolute;
        bottom: 15px;
        left: 50%;
        transform: translateX(-50%);
        width: 57px;
        height: 60px;
        border-radius: 50%;
        border: 1px solid #dcdfe6;
      }
      .phone-content {
        width: 375px;
        height: 812px;
        overflow: auto;
        position: relative;
        .prize {
          width: 24px;
          position: absolute;
          right: 0;
          top: 145px;
          img {
            width: 100%;
          }
        }
        .phone-main {
          min-height: 812px;
          width: 100%;
          background-size: 100% 100%;
          background-repeat: no-repeat;
          background-size: 100% auto;
          overflow: hidden;
        }
      }
    }
  }
  .interface-right {
    flex: 1;
    background: #f3f3f3;
    border-radius: 4px;
    padding: 20px;
  }
}
//转盘样式
.wheel-main-content {
  margin: 0 auto;
  width: 321.5px;
  height: 321.5px;
  position: relative;
  margin-top: 200px;
  .lun-main {
    width: 100%;
    height: 100%;
    position: relative;
    .lun-bg {
      width: 100%;
      img {
        width: 100%;
      }
    }
    .lun-prize-list {
      width: 248.5px;
      height: 248.5px;
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
      .lun-ul {
        width: 100%;
        height: 100%;
        position: relative;
        .lun-li {
          display: flex;
          flex-direction: column;
          // justify-content: center;
          padding-top: 20px;
          align-items: center;
          width: 90px;
          position: absolute;
          // background: rgba($color: #000000, $alpha: .4);
          left: 50%;
          top: 0;
          height: 125px;
          transform-origin: 50% 100%;
          margin-left: -46px;
          .lun-title {
            font-family: PingFangSC-Regular;
            font-size: 10px;
            color: #000000;
            letter-spacing: 0;
            text-align: center;
          }
          .lun-li-line {
            display: block;
            content: "";
            width: 2px;
            height: 120px;
            position: absolute;
            left: 50%;
            bottom: 0;
            // transform: translateX(-50%) rotate(45deg);
            transform: rotate(30deg);
            transform-origin: bottom;
            background: #fffab8;
          }
          .lun-img {
            width: 50%;
            margin-top: 5px;
            img {
              width: 100%;
            }
          }
        }
      }
    }
  }
  .lun-jiantou {
    width: 70px;

    img {
      width: 100%;
    }
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
  }
}
.wheel-tips {
  display: flex;
  flex-direction: column;
  align-items: center;
  margin-top: 15.5px;
  .tips-top {
    padding: 7px 10px;
    background: rgba($color: #000000, $alpha: 0.13);
    border-radius: 16px;
    font-family: PingFangSC-Semibold;
    font-size: 12px;
    color: #fff1e4;
    letter-spacing: 0;
    text-align: center;
    display: flex;
    justify-content: center;
    align-items: center;
    margin-bottom: 6.5px;
    .doit {
      width: 4px;
      height: 4px;
      border-radius: 50%;
      background: #67c239;
      margin-right: 4px;
    }
    .text {
      color: #fff1e4;
    }
  }
  .tips-bottom {
    font-family: PingFangSC-Semibold;
    font-size: 10px;
    color: #fff1e4;
    letter-spacing: 0;
  }
}
.interface-item {
  display: flex;
  margin-bottom: 20px;
  .interface-bg-color {
    margin-left: 10px;
    display: flex;
    // flex-direction: column;
    align-items: center;
    .interface-winrecord-top {
      // margin-top: 20px;
      margin-left: 10px;
      display: flex;
      width: 200px;
      .interface-f1 {
        font-size: 14px;
        color: #606266;
        width: 100px;
        margin-left: 10px;
      }
    }
  }
  .interface-upload {
    width: 100px;
    margin-left: 15px;
    display: flex;
    .avatar-uploader {
      width: 100px;
      height: 100px;
      .el-upload {
        width: 100%;
        height: 100%;
        .avatar {
          width: 100px;
          height: 100px;
        }
        .avatar-uploader-icon {
          width: 100px;
          height: 100px;
          line-height: 100px;
        }
      }
    }
    .interface-winrecord-top {
      margin-left: 10px;
      display: flex;
      font-size: 14px;
      color: #606266;
      letter-spacing: 0;
      line-height: 14px;
      display: flex;
      align-items: center;
      width: 180px;
      .interface-f1 {
        width: 130px;
        margin-left: 6px;
      }
    }
  }
  .interface-title {
    display: flex;
    align-items: center;
    width: 130px;
    justify-content: flex-end;
    .title-icon {
      width: 14px;
      height: 14px;
      background: #c0c4cc;
      text-align: center;
      line-height: 14px;
      color: #fff;
      border-radius: 50%;
      font-size: 10px;
    }
    .title-name {
      font-size: 14px;
      color: #606266;
      letter-spacing: 0;
      text-align: right;
      line-height: 14px;
      margin-left: 4px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  }
}
.interface-text {
  font-size: 12px;
  color: #a5a5a5;
  letter-spacing: 0.08px;
  line-height: 17px;
  margin-bottom: 20px;
}
.tips-top {
  position: relative;
}
.tips-bottom {
  position: relative;
}
.edit-tips-one {
  font-family: PingFangSC-Medium;
  font-size: 10px;
  color: #409eff;
  width: 38px;
  height: 16px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #fff;
  border-radius: 8px;
  cursor: pointer;
  position: absolute;
  right: -50px;
  top: 50%;
  transform: translateY(-50%);
}
.edit-text-item {
  display: flex;
  font-size: 14px;
  color: #606266;
  letter-spacing: 0;
  line-height: 14px;
  align-items: center;
  // margin-top: 20px;
  margin-bottom: 10px;
  .edit-text-ipt {
    margin: 0 7px;
    width: 80px;
  }
}
.prize-list-main {
  background: url("https://i1.mallcoo.cn/sp_mall/61rem865-9bc5-47ab-b101-ae271edf1f5e.png");
  background-size: 100% 100%;
  width: 347px;
  height: 115px;
  margin-top: 25px;
  position: relative;
  .prize-list {
    position: absolute;
    right: 19px;
    bottom: 4px;
    width: 250px;
    height: 84px;
    overflow: auto;
    ul {
      height: 100%;
      display: flex;
      align-items: center;
      li {
        width: 60px;
        height: 60px;
        flex: 0 0 60px;
        margin-right: 12px;
        img {
          width: 100%;
        }
      }
    }
  }
}
.Xrule {
  position: absolute;
  right: 0;
  top: 30px;
  width: 24px;
  img {
    width: 100%;
  }
}
.gift-main {
  position: absolute;
  left: 50%;
  transform: translateX(-50%);
  bottom: 185px;
  .gift-box-main {
    width: 244px;
    height: 248px;
    .box-img {
      width: 100%;
      height: 100%;
      img {
        width: 100%;
      }
    }
  }
}
.play-btn {
  display: flex;
  align-items: center;
  flex-direction: column;
  position: absolute;
  bottom: 30px;
  left: 50%;
  transform: translateX(-50%);
  .play-btn-detail {
    height: 44px;
    width: 147px;
    margin-bottom: 19px;
    img {
      width: 100%;
    }
  }
  .play-btn-img {
    width: 150px;
    height: 41px;
    img {
      width: 100%;
    }
  }
}
.prize-list-img {
  width: 375px;
  margin-top: 15px;
  img {
    width: 100%;
  }
}
.interface-item {
  position: relative;
}
.el-link-download {
  position: absolute;
  left: 420px;
  top: 50%;
  transform: translateY(-50%);
  color: #409eff;
  cursor: pointer;
}

          .title-middle-icon{
            width: 14px;
    height: 14px;
    background: #c0c4cc;
    text-align: center;
    line-height: 14px;
    color: #fff;
    border-radius: 50%;
    font-size: 10px;
    margin-left: 5px;
    display: inline-block;
          }
</style>
