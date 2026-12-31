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
        <el-step @click.native="changeStep(1)" title="奖项设置"></el-step>
        <el-step @click.native="changeStep(2)" title="参与设置"></el-step>
        <el-step @click.native="changeStep(3)" title="界面设置"></el-step>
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
              <el-checkbox
                v-model="formData.IsEndByNoPrize"
                label="奖品发放完毕立即下架活动"
                class="mg-l-10"
              ></el-checkbox>
            </el-form-item>
            <el-form-item label="开售时间" prop="ActionTime">
              <el-date-picker
                v-model="formData.ActionTime"
                type="datetime"
                style="width: 200px"
                value-format="yyyy-MM-dd HH:mm:ss"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="活动主图" prop="Photo">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarXbox"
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
                  注意“请上传750PX*750PX,大小在4M以内的图片。仅支持PNG/JPG/JPEG/GIF格式，RGB模式
                </div>
              </el-upload>
              <span v-if="formData.Photo" @click="handleRemoveXbox">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>
            <el-form-item label="活动标签" prop="TagType">
              <el-select v-model="formData.TagType" class="wd-100">
                <el-option label="无" :value="0"></el-option>
                <el-option label="新品" :value="1"></el-option>
                <el-option label="热门" :value="2"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="规则说明" prop="Content">
              <div class="edit-zindexout">
                <Editor v-model="formData.Content" class="ht-350 wd-800" refN1="c" />
                <div class="edit-zindex height343style" v-if="isDetail"></div>
              </div>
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
                <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，5:4</div>
              </el-upload>
              <span v-if="formData.WeixinRelay.Photo" @click="handleRemove">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>

            <el-form-item label-width="140px"></el-form-item>
          </div>
          <div v-show="active == 1">
            <div class="box-t1">
              <div class="t">中奖设置</div>
            </div>
            <el-form-item label="获奖轮播">
              <el-switch v-model="formData.IsEnableWinCarousel"></el-switch>
            </el-form-item>
            <el-form-item label="实物及虚拟奖品兑奖过期时间" prop="ExpireTime">
              <el-input-number
                v-Int
                style="margin-left: 10px"
                :min="0"
                v-model="formData.ExpireTime"
                :controls="false"
              ></el-input-number>
              <span style="margin-left: 10px">天</span>
              <span style="margin-left: 10px">(设置为0为则没有过期时间)</span>
              <span style="margin-left: 20px; color: red"
                >为避免客诉，抽奖开始后，若要更改此项配置。请提前发公告通知用户。</span
              >
            </el-form-item>

            <div class="box-t1">
              <div class="t">奖品设置</div>
            </div>
            <el-form-item label="商品详情介绍" prop="PrizeContent">
              <div class="edit-zindexout">
                <Editor v-model="formData.PrizeContent" class="ht-350 wd-800" refN1="c" />
                <div class="edit-zindex height343style" v-if="isDetail"></div>
              </div>
            </el-form-item>
            <el-form-item style="white-space: nowrap" label="奖品款式" label-width="100">
              <el-col :span="6">
                <el-select v-model="addPrizeCategory" class="wd-100">
                  <el-option label="普通款" :value="1"></el-option>
                  <el-option label="隐藏款" :value="2"></el-option>
                </el-select>
                <el-button
                  type="primary"
                  class="mg-l-10"
                  @click="selectPrize(false)"
                  round
                  >添加奖品</el-button
                >
                <span style="margin-left: 10px">上架奖品配额总量:</span>
                <span style="font-weight: bold">{{ this.totalPrizeCount }}</span>
                <span style="margin-left: 10px; color: red"
                  >为避免客诉，活动发布后，建议您谨慎上架/下架奖项，同时需避开抽奖高峰期进行上下架奖项操作。</span
                >
              </el-col>
            </el-form-item>
            <el-form-item label-width="0">
              <template>
                <el-table :data="specialTable" border>
                  <el-table-column label="序号" width="60">
                    <template slot-scope="scope">{{ scope.$index + 1 }}</template>
                  </el-table-column>
                  <el-table-column prop="PrizeType" label="奖品类型" width="80">
                    <template slot-scope="scope">{{
                      convertChangePrizeType(scope.row.PrizeType)
                    }}</template>
                  </el-table-column>
                  <el-table-column
                    prop="Name"
                    label="奖品名称"
                    min-width="80"
                  ></el-table-column>
                  <el-table-column
                    prop="Code"
                    label="奖品编号"
                    width="80"
                  ></el-table-column>
                  <el-table-column prop="PrizeCategory" label="奖品款式" min-width="80">
                    <template slot-scope="scope">{{
                      convertPrizeCategory(scope.row.PrizeCategory)
                    }}</template>
                  </el-table-column>

                  <el-table-column
                    prop="TotalPrizeCount"
                    label="奖品配额总量"
                    min-width="100"
                  ></el-table-column>
                  <el-table-column
                    prop="PrizeCount"
                    label="配额剩余总量"
                    min-width="100"
                  ></el-table-column>
                  <el-table-column
                    prop="PrizeCountByDay"
                    label="奖品每日配额"
                    min-width="100"
                    ><template slot-scope="scope">{{
                      scope.row.IsEnableAdvancedSetting ? scope.row.PrizeCountByDay : ""
                    }}</template></el-table-column
                  >
                  <el-table-column
                    prop="PrizeRemainCountByDay"
                    label="每日配额剩余"
                    min-width="100"
                  >
                    <template slot-scope="scope">{{
                      scope.row.IsEnableAdvancedSetting && scope.row.PrizeCountByDay
                        ? scope.row.PrizeRemainCountByDay
                        : ""
                    }}</template></el-table-column
                  >
                  <el-table-column
                    prop="Chance"
                    label="概率权重"
                    min-width="80"
                  ></el-table-column>
                  <el-table-column prop="Rate" label="出奖概率" min-width="80">
                    <template slot-scope="scope">{{
                      !(
                        scope.row.Rate &&
                        scope.row.Rate !== 0 &&
                        scope.row.ShelfStatus != 1
                      )
                        ? ""
                        : scope.row.Rate + "%"
                    }}</template>
                  </el-table-column>
                  <el-table-column prop="ShelfStatus" label="奖品状态" width="120">
                    <template slot-scope="scope">{{
                      scope.row.ShelfStatus == 1 ? "下架" : (scope.row.ShelfStatus == 0 ?"草稿":"上架")
                    }}</template>
                  </el-table-column>

                  <el-table-column fixed="right" label="操作" min-width="100">
                    <template slot-scope="scope">
                      <el-button
                        type="text"
                        @click="editSpecialPrize(scope.row, scope.$index)"
                        >编辑</el-button
                      >
                      <el-button
                        type="text"
                        v-if="scope.row.ShelfStatus == 1"
                        @click="prizeShelfOnOp(scope.row)"
                        >上架</el-button
                      >
                      <el-button type="text" v-if="scope.row.ShelfStatus == 2" @click="prizeShelfOffOp(scope.row)"
                        >下架</el-button
                      >
                      <el-button
                        v-if="checkPermission('Xbox_AdjustPrizeCount') && scope.row.ShelfStatus>0"
                        @click="changePrizeCount(scope.row)"
                        type="text"
                        size="small"
                        >调整总配额</el-button
                      >
                      <el-button type="text" v-if="scope.row.ShelfStatus == 0" @click="prizeShelfDel(scope.row)"
                        >删除</el-button
                      >
                    </template>
                  </el-table-column>
                </el-table>
              </template>
            </el-form-item>
            <el-form-item label-width="140px"></el-form-item>
          </div>
        </el-form>
        <el-form
          :model="formData1"
          ref="Form2"
          :rules="form2Rules"
          label-width="250px"
          :disabled="isDetail"
        >
          <div v-show="active == 2">
            <div class="box-t1">
              <div class="t">参与设置</div>
            </div>
            <el-form-item label="参与等级限制" prop="JoinMemberTypeList">
              <el-checkbox-group v-model="formData1.JoinMemberTypeList">
                <el-checkbox
                  v-for="item in memberTypeList"
                  :label="item.Code"
                  :key="item.Code"
                  >{{ item.Name }}</el-checkbox
                >
              </el-checkbox-group>
              抽盒机会的发放、赠送、购买仅限于勾选了等级的用户。若要设置等级限制，请在相关发送渠道中说明。
            </el-form-item>

            <div class="box-t1">
              <div class="t">购买设置</div>
            </div>
            <el-form-item label="市场价">
              <span style="margin-left: 20px">
                <el-input-number
                  v-Int
                  :min="0"
                  v-model="formData.Price"
                  :controls="false"
                ></el-input-number>
              </span>
            </el-form-item>
            <el-form-item label="积分购买">
              <span style="margin-left: 20px">
                <el-input-number
                  v-Int
                  :min="0"
                  v-model="formData1.Bonus"
                  :controls="false"
                ></el-input-number>
                <span style="margin-left: 10px">积分兑换一盒</span>
              </span>
              <span style="margin-left: 20px; color: red"
                >为避免客诉，抽奖开始后，若要更改此项配置。请提前发公告通知用户。</span
              >
            </el-form-item>
            <el-form-item>
              <span style="margin-left: 20px">
                <el-switch v-model="formData1.IsEnableChanceLimitBonus"></el-switch>
                <span style="margin-left: 10px">设置兑换上限</span>
              </span>
              <span
                v-show="formData1.IsEnableChanceLimitBonus == true"
                style="margin-left: 10px"
              >
                <span style="margin-right: 10px; color: red">活动期间每人</span>
                <el-select v-model="formData1.GetTypeBonus" style="width: 130px">
                  <el-option label="最多" :value="1"></el-option>
                  <el-option label="每日" :value="2"></el-option>
                </el-select>
                <span style="margin-left: 10px; color: red">允许兑换</span>
                <el-input-number
                  v-Int
                  style="margin-left: 10px"
                  :min="1"
                  v-model="formData1.GetChanceCountLimitBonus"
                  :controls="false"
                  prop="GetChanceCountLimitBonus"
                ></el-input-number>
                <span style="margin-left: 10px">次机会</span>
              </span>
            </el-form-item>


            <el-form-item>
              <span style="margin-left: 20px">
                <el-switch v-model="formData1.IsOpenCustomizeTips"></el-switch>
                <span style="margin-left: 10px">设置C端兑换弹窗自定义文案</span>
              </span>
              <span
                v-show="formData1.IsOpenCustomizeTips == true"
                style="margin-left: 10px"
              >                
                 <!-- <el-form-item label="活动名称" prop="Name">
              <el-input v-model="formData.Name" class="wd-350" maxlength="15"></el-input>
            </el-form-item> -->
            <el-input v-model="formData1.CustomizeTips" class="wd-230" maxlength="15"></el-input>
              </span>
            </el-form-item>

            <div class="box-t1" v-if="IsCanWechatConfig || formData3.IsOpenJoinThreshold || formData3.IsOpenAddWeComContacts || formData3.IsOpenAddWeComCrowd">
              <div class="t">企微活动配置<span style="margin-left: 10px;color:red;">需开通企微管家方可使用</span></div>
            </div>
            <qwForm :formData="formData3" ref="qwForm" :details="formData" v-if="IsCanWechatConfig  || formData3.IsOpenJoinThreshold || formData3.IsOpenAddWeComContacts || formData3.IsOpenAddWeComCrowd"/>

          </div>
        </el-form>
        <el-form :model="formData1" ref="Form3" label-width="250px" :disabled="isDetail">
          <div v-show="active == 3" v-loading="uiLoading">
            <div class="box-t1">
              <div class="t">界面设置</div>
            </div>
            <!-- 界面设置 -->
            <div class="interface">
              <div class="interface-left">
                <div class="name">界面预览</div>
                <div class="phone-mould">
                  <div class="phone-mould-li" @click="selectMould(1)">
                    <el-button type="primary" plain>模板一</el-button>
                  </div>
                  <div class="phone-mould-li" @click="selectMould(2)">
                    <el-button type="primary" plain>模板二</el-button>
                  </div>
                </div>
                <div class="phone">
                  <div class="phone-home"></div>
                  <div class="phone-content">
                    <!-- 中奖记录 -->
                    <div
                      class="prize"
                      :style="{ top: interfaceObj.WinButtonMarginTop + 'px' }"
                    >
                      <img
                        :src="
                          formatImgUrl(interfaceObj.WinButtonImg, 48, 100, 3, 100, 'png')
                        "
                        alt=""
                      />
                    </div>
                    <!-- 规则图标 -->
                    <div
                      class="Xrule"
                      :style="{ top: interfaceObj.RuleMarginTop + 'px' }"
                    >
                      <div>
                        <img
                          :src="
                            formatImgUrl(interfaceObj.RuleImg, 48, 100, 3, 100, 'png')
                          "
                          alt=""
                        />
                      </div>
                    </div>
                    <div
                      class="phone-main"
                      :style="{
                        backgroundImage: `url(${formatImgUrl(
                          interfaceObj.BackGroundImg,
                          750,
                          750,
                          3,
                          100
                        )}`,
                        backgroundColor: interfaceObj.BackGroundColor,
                      }"
                    >
                      <div>
                        <div
                          class="prize-list-main"
                          :style="{
                            marginTop: interfaceObj.HeadStyleMarginTop + 'px',
                            backgroundImage: `url(${formatImgUrl(
                              interfaceObj.HeadStyleImg,
                              694,
                              230,
                              3,
                              1,
                              'png'
                            )})`,
                          }"
                        >
                          <div class="prize-list">
                            <ul>
                              <li v-for="(item, index) in arrList" :key="index">
                                <img
                                  :src="formatImgUrl(item.Photo, 100, 100, 3, 100)"
                                  alt=""
                                />
                              </li>
                            </ul>
                          </div>
                        </div>
                        <!-- 中奖纪录 -->
                        <div class="prize-list-img">
                          <img
                            src="https://i1.mallcoo.cn/sp_mall/63r3pe36-8d68-4051-835a-dcd693948ee9.png"
                            alt=""
                          />
                        </div>
                      </div>
                      <div
                        class="gift-main"
                        :style="{
                          bottom: interfaceObj.PrizeAreaImgMarginTop + 'px',
                        }"
                      >
                        <div class="gift-box-main">
                          <div class="box-img">
                            <img
                              :src="
                                formatImgUrl(
                                  interfaceObj.PrizeAreaImg,
                                  750,
                                  750,
                                  3,
                                  90,
                                  'png'
                                )
                              "
                              alt=""
                            />
                          </div>
                        </div>
                      </div>
                      <!-- 抽盒按钮 -->
                      <div class="play-btn">
                        <div class="play-btn-detail">
                          <img
                            src="https://i1.mallcoo.cn/sp_mall/60rcpe77-f91a-40ad-bed9-fd14df5c68e4.png"
                            alt=""
                          />
                        </div>
                        <div class="play-btn-img">
                          <img
                            :src="
                              formatImgUrl(
                                interfaceObj.StartButtonImg,
                                140,
                                170,
                                3,
                                90,
                                'png'
                              )
                            "
                            alt=""
                          />
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
              <div class="interface-right">
                <div class="name">界面设置</div>
                <!-- 界面的每一个item -->
                <div class="interface-item">
                  <div class="interface-title">
                    <el-tooltip
                      class="item"
                      effect="dark"
                      content="图片像素宽度建议为750px，格式为jpg\bmp\png\gif"
                      placement="top-start"
                    >
                      <div class="title-icon">?</div>
                    </el-tooltip>
                    <div class="title-name">活动背景</div>
                  </div>
                  <div class="interface-upload">
                    <el-upload
                      action="#"
                      :show-file-list="false"
                      class="avatar-uploader"
                      :data="{ name: 'BackGroundImg' }"
                      :http-request="uploadSuccessImg"
                    >
                      <img
                        v-if="interfaceObj.BackGroundImg"
                        :src="
                          formatImgUrl(interfaceObj.BackGroundImg, 100, 100, 2, 90, 'png')
                        "
                        class="avatar"
                        alt
                        width="100%"
                      />
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                    </el-upload>
                  </div>
                  <div class="interface-bg-color">
                    <el-color-picker
                      v-model="interfaceObj.BackGroundColor"
                      size="medium"
                    ></el-color-picker>
                  </div>
                </div>
                <div class="interface-item">
                  <div class="interface-title">
                    <el-tooltip
                      class="item"
                      effect="dark"
                      content="图片像素建议为 694*230px，格式为jpg\bmp\png"
                      placement="top-start"
                    >
                      <div class="title-icon">?</div>
                    </el-tooltip>
                    <div class="title-name">可抽款式背景</div>
                  </div>
                  <div class="interface-upload">
                    <el-upload
                      action="#"
                      :show-file-list="false"
                      class="avatar-uploader"
                      :data="{ name: 'HeadStyleImg' }"
                      :http-request="uploadSuccessImg"
                    >
                      <img
                        v-if="interfaceObj.HeadStyleImg"
                        :src="
                          formatImgUrl(interfaceObj.HeadStyleImg, 100, 100, 2, 90, 'png')
                        "
                        class="avatar"
                        alt
                        width="100%"
                      />
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                    </el-upload>
                    <div class="interface-winrecord-top">
                      <el-input v-model="interfaceObj.HeadStyleMarginTop"></el-input>
                      <div class="interface-f1">px 上边距</div>
                    </div>
                    <div class="el-link-download" @click="downloadLink">下载模板</div>
                  </div>
                </div>
                <div class="interface-item">
                  <div class="interface-title">
                    <el-tooltip
                      class="item"
                      effect="dark"
                      content="图片像素宽度建议为 48px，格式为jpg\bmp\png"
                      placement="top-start"
                    >
                      <div class="title-icon">?</div>
                    </el-tooltip>
                    <div class="title-name">规则</div>
                  </div>
                  <div class="interface-upload">
                    <el-upload
                      action="#"
                      :show-file-list="false"
                      class="avatar-uploader"
                      :data="{ name: 'RuleImg' }"
                      :http-request="uploadSuccessImg"
                    >
                      <img
                        v-if="interfaceObj.RuleImg"
                        :src="formatImgUrl(interfaceObj.RuleImg, 100, 100, 2, 90, 'png')"
                        class="avatar"
                        alt
                        width="100%"
                      />
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                    </el-upload>
                    <div class="interface-winrecord-top">
                      <el-input v-model="interfaceObj.RuleMarginTop"></el-input>
                      <div class="interface-f1">px 上边距</div>
                    </div>
                  </div>
                </div>
                <div class="interface-item">
                  <div class="interface-title">
                    <el-tooltip
                      class="item"
                      effect="dark"
                      content="图片像素宽度建议为 48px，格式为jpg\bmp\png"
                      placement="top-start"
                    >
                      <div class="title-icon">?</div>
                    </el-tooltip>
                    <div class="title-name">我的兑换</div>
                  </div>
                  <div class="interface-upload">
                    <el-upload
                      action="#"
                      :show-file-list="false"
                      class="avatar-uploader"
                      :data="{ name: 'WinButtonImg' }"
                      :http-request="uploadSuccessImg"
                    >
                      <img
                        v-if="interfaceObj.WinButtonImg"
                        :src="
                          formatImgUrl(interfaceObj.WinButtonImg, 100, 100, 2, 90, 'png')
                        "
                        class="avatar"
                        alt
                        width="100%"
                      />
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                    </el-upload>
                    <div class="interface-winrecord-top">
                      <el-input v-model="interfaceObj.WinButtonMarginTop"></el-input>
                      <div class="interface-f1">px 上边距</div>
                    </div>
                  </div>
                </div>
                <div class="interface-item">
                  <div class="interface-title">
                    <el-tooltip
                      class="item"
                      effect="dark"
                      content="图片像素宽度建议为 750*750px，格式为jpg\bmp\png"
                      placement="top-start"
                    >
                      <div class="title-icon">?</div>
                    </el-tooltip>
                    <div class="title-name">盲盒主图</div>
                  </div>
                  <div class="interface-upload">
                    <el-upload
                      action="#"
                      :show-file-list="false"
                      class="avatar-uploader"
                      :data="{ name: 'PrizeAreaImg' }"
                      :http-request="uploadSuccessImg"
                    >
                      <img
                        v-if="interfaceObj.PrizeAreaImg"
                        :src="
                          formatImgUrl(interfaceObj.PrizeAreaImg, 750, 750, 3, 90, 'png')
                        "
                        class="avatar"
                        alt
                        width="100%"
                      />
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                    </el-upload>
                    <div class="interface-winrecord-top">
                      <el-input v-model="interfaceObj.PrizeAreaImgMarginTop"></el-input>
                      <div class="interface-f1">px 下边距</div>
                    </div>
                  </div>
                </div>
                <div class="interface-item">
                  <div class="interface-title">
                    <el-tooltip
                      class="item"
                      effect="dark"
                      content="图片像素宽度建议为 140px，格式为jpg\bmp\png"
                      placement="top-start"
                    >
                      <div class="title-icon">?</div>
                    </el-tooltip>
                    <div class="title-name">抽盒按钮</div>
                  </div>
                  <div class="interface-upload">
                    <el-upload
                      action="#"
                      :show-file-list="false"
                      class="avatar-uploader"
                      :data="{ name: 'StartButtonImg' }"
                      :http-request="uploadSuccessImg"
                    >
                      <img
                        v-if="interfaceObj.StartButtonImg"
                        :src="
                          formatImgUrl(
                            interfaceObj.StartButtonImg,
                            140,
                            180,
                            3,
                            90,
                            'png'
                          )
                        "
                        class="avatar"
                        alt
                        width="100%"
                      />
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                    </el-upload>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </el-form>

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
            v-show="this.active != 3 && !this.isEdit"
            >下一步</el-button
          >
          <el-button
            type="primary"
            @click="save()"
            v-show="this.active != 3 && this.isEdit"
            >保存</el-button
          >
          <el-button
            type="primary"
            @click="allSave()"
            v-show="!isDetail && this.active == 3"
            >保存</el-button
          >
        </el-row>
      </el-row>
      <Prize ref="prizeRef" :isMultipleChoice="true" @rowSelecteds="rowSelected"></Prize>
    </div>
    <el-dialog :visible.sync="dspecial" width="50%" title="编辑奖品">
      <el-form
        :model="specialrow"
        label-width="120px"
        :rules="specialRules"
        ref="specialForm"
      >
        <el-form-item v-if="specialrow.PrizeType != 4" label="商品库存">
          <span>{{ specialrow.StockCount || StockCount }}</span>
        </el-form-item>
        <el-form-item label="奖品名称" prop="Name">
          <el-input v-model="specialrow.Name" style="width: 50%"></el-input>
            <span v-if="specialrow.PrizeType==4" style="color:red"><br> *修改积分类型奖项的奖品名称后，生效积分值不变，如有需求请下架该奖项后进行新增奖项</span>
        </el-form-item>
          <el-form-item v-if="specialrow.PrizeType==4 && specialrow.Bonus>0" label="积分值">
            <span>{{specialrow.Bonus}}积分</span>
          </el-form-item>

        <el-form-item label="奖品数量" prop="PrizeCount">
          <el-input-number
            v-Int
            :min="0"
            v-model="specialrow.PrizeCount"
            :controls="false"
            :disabled="specialrow.ID > 0 && specialrow.ShelfStatus != 0"
            style="width: 50%"
          ></el-input-number>
        </el-form-item>

        <el-form-item label="奖品图" prop="Photo">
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
            <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，750x750</div>
          </el-upload>
        </el-form-item>
        <!-- <el-form-item
          label="出奖概率"
          prop="Chance"
        >
          <el-input-number
            :precision="4"
            :disabled="specialrow.ShelfStatus == 2"
            :min="0"
            v-model="specialrow.Chance"
            :controls="false"
            style="width: 50%"
          ></el-input-number
          >%
        </el-form-item> -->
        <el-form-item label="概率权重" prop="Chance">
          <el-input-number
            v-Int
            :min="0"
            v-model="specialrow.Chance"
            :controls="false"
            style="width: 50%"
          ></el-input-number
          ><span style="margin-left: 10px">数字越大，概率越高</span>
        </el-form-item>
        <el-form-item>
          注意：当前该奖项权重所对应的概率=该奖项权重/上架状态下且有库存的隐藏款以及普通款奖项权重之和
        </el-form-item>
         <el-form-item label="C端展示权重" prop="SortNum">
          <el-input-number
            v-Int
            :min="0"
            v-model="specialrow.SortNum"
            :controls="false"
            style="width: 50%"
          ></el-input-number
          ><span style="margin-left: 10px">数字越大，排序越靠前</span>
        </el-form-item>

        <el-form-item label="高级设置" v-if="specialrow.PrizeCategory === 2">
         <el-label style="color:red;">注：开启后至少需配置一项，方可保存。</el-label>
          <el-switch
            v-model="specialrow.IsEnableAdvancedSetting"
            v-if="specialrow.PrizeCategory === 2"
          ></el-switch>
        </el-form-item>
        <el-form-item
          label="发放规则"
          v-if="
            specialrow.IsEnableAdvancedSetting == true && specialrow.PrizeCategory === 2
          "
          prop="PrizeRemainCountByDay"
        >
          每日配额
          <el-input-number
            v-Int
            :min="0"
            @input="PrizeCountByDayInput($event)"
            :value="specialrow.PrizeCountByDay"
            :controls="false"
          ></el-input-number>
          <span style="margin-left: 10px"
            >件,本期剩余{{ specialrow.PrizeRemainCountByDay || 0 }}件 ,本期已发放{{ specialrow.PrizeSendByDay || 0 }}件；</span>
             <span style="color:red;">注：每日配额不得设置为0。</span>
        </el-form-item>
        <el-form-item
          label="中奖限制"
          v-if="
            specialrow.IsEnableAdvancedSetting == true && specialrow.PrizeCategory === 2
          "
        >
          每人至多中奖
          <el-input
            v-Int
            :min="0"
            v-model="specialrow.WinCountLimitByUser"
            style="width: 100px"
            oninput="value=value.replace(/^(0+)|[^\d]+/g,'')"
          ></el-input> 
          <span style="margin-left: 10px">次</span>
        </el-form-item>
        <el-form-item
          label="出奖限制"
          v-if="
            specialrow.IsEnableAdvancedSetting == true && specialrow.PrizeCategory === 2
          "
        >
          <el-select
            v-model="specialrow.PrizeLimitType"
            size="small"
            placeholder="请选择"
            style="width: 120px"
            clearable
          >
            <el-option :value="0" label="请选择" />
            <el-option :value="1" label="积分消耗" />
            <el-option :value="2" label="参与次数" />
            <!-- <el-option :value="4" label="参与人数" /> -->
          </el-select>
          达到
          <el-input
            v-Int
            :min="1"
            v-model="specialrow.PrizeLimitCount"
            :disabled="specialrow.PrizeLimitType === null || specialrow.PrizeLimitType === 0 || specialrow.PrizeLimitType=== undefined || specialrow.PrizeLimitType=== ''"
            style="width: 100px"
            oninput="value=value.replace(/^(0+)|[^\d]+/g,'')"
          ></el-input>
          <span style="margin-left: 10px">后放出奖品</span>
        </el-form-item>
      </el-form>

      <span slot="footer" class="dialog-footer">
        <el-button @click="dspecial = false">取 消</el-button>
        <el-button type="primary" @click="saveSpecialRow()">确 定</el-button>
      </span>
    </el-dialog>
    <el-dialog
      title="调整奖品总配额"
      :visible.sync="dialogPrizeCountVisible"
      style="width: 50%; margin: 0 auto"
    >
      <el-form :model="formData">
        <el-form-item label="商品库存" v-if="prizeCountFormData.PrizeType != 4">{{
          StockCount
        }}</el-form-item>
        <el-form-item label="商品库存" v-if="prizeCountFormData.PrizeType == 4"
          >无上限</el-form-item
        >
        <el-form-item label="当前奖品剩余数量">{{
          prizeCountFormData.PrizeCount
        }}</el-form-item>
        <el-form-item label="调整数量" label-width="100px">
          <el-input-number v-model="prizeCountFormData.ChangeCount"></el-input-number>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogPrizeCountVisible = false">取 消</el-button>
        <el-button type="primary" @click="saveChangePrizeCount()">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog
      title="编辑样式"
      :visible.sync="editTextStyle"
      style="width: 50%; margin: 0 auto"
    >
      <el-form :model="formData">
        <el-form-item label="标准文案" label-width="100px">
          <div class="edit-text-item">
            <div>文字大小</div>
            <div class="edit-text-ipt">
              <el-input v-model="editTextStyleObj.StandardFontSize"></el-input>
            </div>
            <div>PX</div>
          </div>
          <div class="edit-text-item">
            <div>文字颜色</div>
            <div class="edit-text-ipt">
              <el-color-picker
                v-model="editTextStyleObj.StandardFontColor"
              ></el-color-picker>
            </div>
          </div>
        </el-form-item>
        <el-form-item label="数字文案" label-width="100px">
          <div class="edit-text-item">
            <div>文字大小</div>
            <div class="edit-text-ipt">
              <el-input v-model="editTextStyleObj.NumberFontSize"></el-input>
            </div>
            <div>PX</div>
          </div>
          <div class="edit-text-item">
            <div>文字颜色</div>
            <div class="edit-text-ipt">
              <el-color-picker
                v-model="editTextStyleObj.NumberFontColor"
              ></el-color-picker>
            </div>
          </div>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="editTextStyle = false">取 消</el-button>
        <el-button type="primary" @click="saveEditText()">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import Editor from "@/components/Editor";
import { UpLoad } from "@/api/upload";
import Prize from "@/components/Prize";
import { getWecomConfig } from '@/api/lottery/globalconfig'
import {
  addXBox,
  modifyBaseXBox,
  modifyPrizeXBox,
  deleteXBox,
  getXBoxByID,
  editRuleConfig,
  getRuleConfigByID,
  addPrizeMulti,
  delDraftPrizeMulti,
  addPrizeMultiDraft,
  getPrizeMultiApi,
  getUIConfigByID,
  editUIConfig,
  prizeShelfOff,
  prizeShelfOn,
  adjustPrizeCount,
  existsShelfOnPrize,
} from "@/api/lottery/xbox";
import { getMemberCardTypeList, getStockCount } from "@/api/lottery/lotterytype";
import { formatImgUrl, uploadSuccess, parseFilePath, uploadFile } from "@/utils";
import Pagination from "@/components/Pagination";
import imgup from "@/components/ImgUp";
import qwForm from '@/components/qw/qwForm'
export default {
  components: { Prize, Editor, Pagination, imgup,qwForm },
  data() {
    let checkCountByFree = (rule, value, callback) => {
      
      if (!value && value != 0) {
        callback(new Error("必填"));
      } else if (value < 0) {
        callback(new Error("不能输入负数"));
      } else {
        const r = /^\+?[0-9][0-9]*$/;
        if (!r.test(value)) {
          return callback(new Error("请输入整数"));
        }
      }

      callback();
    };
    let checkWinCountLimit = (rule, value, callback) => {
      
      if (!value || value == "") {
        return callback();
      }
      if (value < 0) {
        callback(new Error("不能输入负数"));
      }
      const r = /^\+?[0-9][0-9]*$/;
      if (!r.test(value)) {
        return callback(new Error("请输入整数"));
      }

      callback();
    };

    const validateDayOfWeekList = (rule, value, callback) => {
      if (!value) {
        callback(new Error("所选日期不能为空"));
      } else if (value.length == 0) {
        callback(new Error("所选日期不能为空"));
      } else {
        callback();
      }
    };
    const validateMemberList = (rule, value, callback) => {
      if (!value) {
        callback(new Error("所选会员列表不能为空"));
      } else if (value.length == 0) {
        callback(new Error("所选会员列表不能为空"));
      } else {
        callback();
      }
    };

    const validatePrizeRemainCountByDay = (rule, value, callback) => {
      if (value < 0) {
        callback(new Error("本期剩余不能为负数"));
      } else {
        callback();
      }
    };
    return {
      form: {
        name: "",
        region: "beijing",
        img: "",
        txt: "<p>hello world!!</p>",
        photo: "",
      },
      formPrize: {
        name: "",
        region: "beijing",
        img: "",
        txt: "<p>hello world!!</p>",
      },
      active: 0,
      dpVisible: false,
      isDetail: false,
      isEdit: false,
      isPrizeList: false,
      StockCount: 0,
      memberTypeList: [],
      addPrizeCategory: null,
      IsCanWechatConfig:false,
      formData: {
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        DateTime: [],
        Name: "",
        Content: "",
        Explain: "",
        ExpireTime: 7,
        PrizeName: "",
        Photo: "",
        ImgUrl: "",
        WeixinRelay: { Title: "", Content: "", Photo: "" },
        DayOfWeekList: [1, 2, 3, 4, 5, 6, 7],
        TimeList: [],
        Status: 0,
      },
      formData3: {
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
      formData1: {
        lotteryID: 0,
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        IsShowJoinCount: true,
        FakeJoinCount: 0,
        FreeCountByDay: 0,
        IsEnableExchangeBonus: false,
        IsEnableChanceLimitBonus: false,
        IsEnableExchangeShare: false,
        IsEnableChanceLimitShare: false,
        IsClearedByDay: false,
        CustomizeTips:"",
        Bonus: 0,
        GetTypeBonus: 1,
        GetChanceCountLimitBonus: 0,
        ChanceCountShare: 0,
        GetTypeShare: 1,
        GetChanceCountLimitShare: 0,
        JoinMemberTypeList: [],
        DailyChanceList: [],
        IsOpenJoinThreshold: false,
        ThresholdType: 0,
        ThresholdFirstID: '',
        ThresholdSecondID: '',
        IsOpenAddWeComContacts: false,
        WeComContactsSendChance: 0,
        WeComContactsConfig: '',
        WeComContactsQrCode: '',
        IsOpenAddWeComCrowd: false,
        WeComCrowdSendChance: 0,
        WeComCrowdConfig: '',
        WeComCrowdQrCode: '',
      },
      formData2: {
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        LotteryType: 6,
      },
      IsEnableChanceLimitBonus: false,
      prizeCountFormData: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      searchData: {},
      DateTime: [],
      recordVisible: false,
      dialogPrizeCountVisible: false,
      form1Rules: {
        Name: [{ required: true, message: "必填", trigger: "blur" }],
        Content: [{ required: true, message: "必填", trigger: "blur" }],
        Photo: [{ required: true, message: "必填", trigger: "blur" }],
        TagType: [{ required: true, message: "必填", trigger: "blur" }],
        DateTime: [{ required: true, message: "必填", trigger: "change" }],
        DayOfWeekList: [
          {
            required: true,
            trigger: "focus",
            validator: validateDayOfWeekList,
          },
        ],
      },
      form2Rules: {
        JoinMemberTypeList: [
          { required: true, trigger: "focus", validator: validateMemberList },
        ],
        GetChanceCountLimitBonus: [{ required: true, message: "必填", trigger: "blur" }],
        // ExpireTime: [
        //   { required: true, message: '必填', trigger: 'blur' },
        //   { type: 'number', message: '必须为数字' },
        // ],
        // Bonus: [{ required: true, message: '必填', trigger: 'blur' }],
        // CountByFree: [
        //   { required: true, validator: checkCountByFree, trigger: 'blur' },
        //   { type: 'number', message: '必须为数字' },
        // ],
        // CountLimitByDay: [{ required: true, message: '必填', trigger: 'blur' }],
        // WinCountLimit: [{ validator: checkWinCountLimit, trigger: 'blur' }],
      },
      specialRules: {
        PrizeCount: [{ required: true, message: "必填", trigger: "blur" }],
        //Price: [{ required: true, message: "必填", trigger: "blur" }],
        // Photo: [{ required: true, message: '必填', trigger: 'blur' }],
        Chance: [{ required: true, message: "必填", trigger: "blur" }],
        SortNum: [{ required: true, message: "必填", trigger: "blur" }],
        PrizeRemainCountByDay: [
          { required: false, trigger: "focus", validator: validatePrizeRemainCountByDay },
        ],
      },
      timestamp: 0,
      prizeCountDisable: true,
      refID: 0,
      isNormal: false,
      normalTable: [],
      specialTable: [],
      dnormal: false,
      dspecial: false,
      normalrow: {},
      specialrow: { Photo: "" },
      rowIndex: -1,
      totalChance: 0,
      totalPrizeCount: 0,
      specialForm: {
        Name: [{ required: true, message: "必填", trigger: "blur" }],
      },
      // 界面设置
      mainStyle: "transform: rotate(0deg)",
      arr: [],
      interfaceObj: {
        PrizeAreaImg: "sp_mall/69/r6/p0/01-0936-4f4d-9734-1c6f762be2b8.png",
        PrizeAreaImgMarginTop: 180,
        WinButtonImg: "sp_mall/65/re/me/b0-e8f2-4e20-8a63-e7f007723ecb.png",
        WinButtonMarginTop: 145,
        BackGroundImg: "sp_mall/62/r9/pe/ac-6848-48ac-99bb-4c62dfce053e.png",
        StartButtonImg: "sp_mall/68/rc/md/bc-a85d-4045-b5a9-fc0cd9aa7185.png",
        CuttingLineImg: "#FFC6D1",
        BackGroundColor: "rgb(115 72 162)",
        RuleImg: "sp_mall/68/r7/m9/95-3615-4743-a68c-0dbfcb98d5d5.png",
        RuleMarginTop: "60",
        HeadStyleImg: "sp_mall/61/re/m8/65-9bc5-47ab-b101-ae271edf1f5e.png",
        HeadStyleMarginTop: "25",
        ThanksImg: "sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png",
        JoinFontStyle: {
          StandardFontSize: 10,
          StandardFontColor: "#ffffff",
          NumberFontSize: 10,
          NumberFontColor: "#ffffff",
        },
        PrizeMultiImgList: [],
        ChanceFontStyle: {
          StandardFontSize: 12,
          StandardFontColor: "#ffffff",
          NumberFontSize: 12,
          NumberFontColor: "#ffffff",
        },
        CuttingLineLength: 120,
      },
      // 编辑文字样式弹窗
      editTextStyle: false,
      prizeOriginArray: [], //奖品原数据
      isDrawRecord: false,
      editTextStyleObj: {
        StandardFontSize: "",
        StandardFontColor: "",
        NumberFontSize: "",
        NumberFontColor: "",
      },
      uiLoading: false,
      isDrawRecord: false,
      lineStyle: "", //切割线的样式
      arrList: [],
      // 模板数据数组
      mouldArr: [
        {
          PrizeAreaImg: "sp_mall/69/r6/p0/01-0936-4f4d-9734-1c6f762be2b8.png",
          PrizeAreaImgMarginTop: 180,
          WinButtonImg: "sp_mall/65/re/me/b0-e8f2-4e20-8a63-e7f007723ecb.png",
          WinButtonMarginTop: 145,
          BackGroundImg: "sp_mall/62/r9/pe/ac-6848-48ac-99bb-4c62dfce053e.png",
          StartButtonImg: "sp_mall/68/rc/md/bc-a85d-4045-b5a9-fc0cd9aa7185.png",
          CuttingLineImg: "#FFC6D1",
          BackGroundColor: "rgb(115 72 162)",
          RuleImg: "sp_mall/68/r7/m9/95-3615-4743-a68c-0dbfcb98d5d5.png",
          RuleMarginTop: "60",
          HeadStyleImg: "sp_mall/61/re/m8/65-9bc5-47ab-b101-ae271edf1f5e.png",
          HeadStyleMarginTop: "25",
          ThanksImg: "sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png",
          JoinFontStyle: {
            StandardFontSize: 10,
            StandardFontColor: "#ffffff",
            NumberFontSize: 10,
            NumberFontColor: "#ffffff",
          },
          PrizeMultiImgList: [],
          ChanceFontStyle: {
            StandardFontSize: 12,
            StandardFontColor: "#ffffff",
            NumberFontSize: 12,
            NumberFontColor: "#ffffff",
          },
          CuttingLineLength: 120,
        },
        {
          PrizeAreaImg: "sp_mall/6a/r4/wa/e4-5a4b-4a1d-94d2-6e6255a0add7.png",
          PrizeAreaImgMarginTop: 180,
          WinButtonImg: "sp_mall/60/rf/z0/96-75f1-44ed-9f67-518cd27f55af.png",
          WinButtonMarginTop: 145,
          BackGroundImg: "sp_mall/66/r1/wc/5b-587c-4c0c-ba0b-4365016950f6.png",
          StartButtonImg: "sp_mall/63/r7/w2/25-4938-4f36-8632-1fa4e1fc51d9.png",
          CuttingLineImg: "#FFC6D1",
          BackGroundColor: "rgb(245 141 112)",
          RuleImg: "sp_mall/63/re/wb/74-937d-49ce-b5d7-457ad4adb055.png",
          RuleMarginTop: "60",
          HeadStyleImg: "sp_mall/67/rb/w8/7e-6267-4ca1-a5cf-361395ed2b64.png",
          HeadStyleMarginTop: "25",
          ThanksImg: "sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png",
          JoinFontStyle: {
            StandardFontSize: 10,
            StandardFontColor: "#ffffff",
            NumberFontSize: 10,
            NumberFontColor: "#ffffff",
          },
          PrizeMultiImgList: [],
          ChanceFontStyle: {
            StandardFontSize: 12,
            StandardFontColor: "#ffffff",
            NumberFontSize: 12,
            NumberFontColor: "#ffffff",
          },
          CuttingLineLength: 120,
        },
      ],
    };
  },
  created() {
    let id = this.$route.query.id;
    this.isDetail = this.$route.query.isDetail == "true" ? true : false;
    let isPrizeList = this.$route.query.isPrizeList == "true" ? true : false;
    if (isPrizeList) {
      this.active = 1;
    }

    this.getConfig()
    this.initMemberTypeList();
    this.interfaceObj = JSON.parse(JSON.stringify(this.mouldArr[0]));
    this.$route.meta.title = "";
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
      });
    }
    // console.log(formatImgUrl(this.interfaceObj.ThanksImg, 140, 140, 3, 90, 'png'))
  },
  methods: {
    goBack() {
      let params = { mallID: this.$route.query.mallID, lotteryType: 6 };
      this.$router.push({ name: "GameIndex", query: params });
    },
    async getConfig() {
       
      let data = {
        mallID: this.$route.query.mallID,
      }
      let { d } = await getWecomConfig(data)
      this.IsCanWechatConfig = d
    },
    downloadLink() {
      var alink = document.createElement("a");
      alink.href =
        "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAArYAAADmCAYAAAAgEsYyAAAAAXNSR0IArs4c6QAAAERlWElmTU0AKgAAAAgAAYdpAAQAAAABAAAAGgAAAAAAA6ABAAMAAAABAAEAAKACAAQAAAABAAACtqADAAQAAAABAAAA5gAAAADF7vGWAABAAElEQVR4AexdB4BcVdW+b7bvpvdKOqEEEgISICFUgyhNpNgpiiAm9PpjAUSlExJEUQTsSkQRAUVaJAFBII2EnpDee7J9Z97/ffe+++bN26m7m93ZzTnJzL3v3nPL+97szPfOO/dcR4m0KgLjX3VdO+C8iY5j85IKAoKAICAICAKCgCCwtyIw/r/uD1RM3azPP6Junnekc0tTsIg0pZG0EQQEAUFAEBAEBAFBQBAQBPINgcJ8m5DMJ45A1WWX3atcd2X5zJnTWVp15ZUDC123b1wjSS4adYtnzpwfrqmaOnUiyi4v69Xr687NN9cE6yunTr004jhjymbOvDRYvifytVdeeVBDNFpcMWPG25n6r5k27XNRpb5dMXPmKUFd94or+lcrNbR8+vT/stx1XUddd116XLwOnLvuWh/sS7efNq03+vtjpLDwW6X33bcsXN9Wx7j+V6lYrLD8gQfutHOomjbtdsd1Pyp74IFf2bJkae3UqfsVFxVtdO67b2uw3r3mmorq2truwTLmywoLq8K6LK+eNu0Y3P1uKpk5810eJxPM6W7lOPXlM2bcmKy+Ncoqp027Bbh0BVZXtMZ4MoYgIAgIAoJAfiIgxDY/r4ueFQjbvvBV8F0XVDQ6tSEWux4kAnwvhbhuHWoqGtU6zrfR0YFhUks9x3FGoO6QRm1QQNIIcvNSsrpsy0CmT7bjNjQ0XIVO+6Dt5zK1jznO/tAdH9arjka/gPK7Ki+77HIQ5F+oG27oUlVdvS6sl+K4kfsHSG0JzvOESEND5xRtWq3YffzxAvXuuy7wirmx2Bhcm+LQ4J9yI5GEc6i58srhJV27rkYbXnst+ID8uKq+fj+Qzim4MVpty6tqas5D/qf22KbVDQ2/Rf7r9jiQntug1JfwGTgDNz7/CZQHs8NAwP2xgxU2X3355ZNjsdhMe5xNipP8XHDubIN5PBhTqijcHqR2MspKQHAbffZBzOtb46YtPCc5FgQEAUFAEGh9BITYtj7mzRrRdZx/wYL52Vw6ca+/vmt1VdWZaDO75vLLfesnyFxl2YwZL2fqC+TqxUw6wXoQjzNBPIthBf6TLu/fPykRd6+8skd1ff0vCgoKbi25//5FwT6Yx/y64217uBxk54Hqyy57D/WPwxI9St1++3XlV13V0+rVNDSchrqZZQUFI1UkUm/Lm5K6sObWOU4ja3Bxefka5/bbtzWlz3RtqubM+QdI2hLoXJtOz33ooaLqd945AzckF8UaGk6o2rr1Muj7hLXsoIPOrVq8+EHg91rtFVecVDJ9+nu6P5Bi9L8UFtrDbf8gtQ/ZfDglIcQNxBKQ7GeB9YWwiP45rJPVcWHhClVX9/OsdD2lMqV2hvVjrrsYn8fG31t44oBrXgEy/E6SNuDmIoKAICAICAJ7AwKNfyD2hrPO43PEj7NTc9ll3+QU8SO+D4hsCaxUF4H8vQlrrZ65e/PN5VVbtpyQ7DQiBQXvlE2fvjxYB2vmuSAzpTDNDonGYnd4dT1Rtgv5UUHdcB4kAtxJ3RYuT3cM14aRaFcBUpS+3b33blOXXRaFPAvL4hFh6xwsbd0xeCNiy7FByF/E4/aJDUVFnbw5+o/cMf5klP3buf/+DenmCXJ8HCyNgMHtTT2w78Orp07VBBm4V2E+r8Nn42KQuptxXGn7QoPONZWVF+P4l7ZsT6U4/ynA5lX270Qi12MuCq9Tq95553xcz/XA6M8gc98unTFjaXAOzsUXk9BfBDJ6VywapdVbE1vM/Uic79yg2wH6rw22DedhFf8pdNZhLoeirknEtuyee1ag7c/Cfed6XF5a+peq2tovhNsBgxjwiGGOjW5k0OaJsL4cCwKCgCAgCHRMBITY5uF1BfE4yZvWIPxgl/IYfqlb8MNtiisruyD3DR6gbiSSfiByc3nsGOvbcuYpIMHFVZs3T0XbP8HS+2VTCn/dadPuBwkYbo+zSemfmVLvrruqPIKZUiVcQX3M77zqzZtfwlyeQf5IPE6vsno4NxLbRlZREP1jSseMeQ3k7X3q4vHz8wCir22Hfkei7S4Q3EZWYOC2BFbHL1EXj8bvR8Ln+vrRNsa6Hq8aYNUDZbtRty/1cDwX2B2r83gDdh/b/J5OMY/FEbhdcJySoqIP4R/L7Gr84Z4Jv1d9/ixIJThX3/ILl4WRsfr604HPBSF93jHtQzcI55xzklrXQfL/Ch2+2lYaGgqAR9fwJHDdinGdipLVKbQJ68uxICAICAKCQMdEQIhtnl1Xjxyehcf0ZXhMvxnTew7kZBqnicVEn2LqLYA6wyu7BqTuFBAPfcyyoNRs3nw/yNEop7j41GA5iMBEPJR+0paBCA6tvuKKoWFrr61nCv/MFUi0RTNYznz5NdfQ6sn55iT0vQVhPgN9v1OzZcu9aHyJ7QBzPBBzf84eM6W1unrLlp/DYrkMGJ0Fy2M1WMsdUcfBk2tgo9QVwKMMJOcqnF83WDd/AWsr+33dq9/OlFLxwAMHM4V7xmhYjd+H9fOk0gceWAqcp4H1TmWdFi5OaztZizn90w4PUk3L7fySGTN8Uutee22/urq6PnTnQP0gnPuNVh/nMRufn1mVl19+WhR+tDiRp8rGjPm7X48MPnOvgOT/Em4Qq9CeluqR8IndB2W3WD3oLMDisPvhlnAJbkfOsuVMcZ0ORicxtH0hobyw8IaK++57K1jWnDws7CfURKP9MNaqJP1UYl48mUZ1aHM8rvHG0vvvfz5JOykSBAQBQUAQ6EAICLHN04tZFY1OwdTKQUTOw+Pxe7EK/pNcpwoi8DWQk0vwY39ruXkUrLtAVIFuWIA1Fn3fYPsEcekDX803QE5OBbH5ny0PpyBV14JI/suWNzjOcCxqSyBKti7b1Ln77o1Vl19+KR6Z/wUE5G8gIM+5113Xubq6+kD0cWuwH1p03RtvnFS9a9cz8A39N/yHT3HuuEMTKsz9TOgeCyJ7Biys/2A7WHPLkfywoLDwV6kiHgCj7tQtKSw01mHXLQBmYEntQ6prao4CmZ+J2Q4EOS+JGis+zfnjcI1pgZ2Fa1YLs+zDcA+5xrt58k8Obh0PA7tF0B3jn3c0WgC9blrJdccg5Q3N/SCPOwDMGr8xMmhHdxa6ASSU48tFm5fRN6M6HBNsk0N+Lj6PV2v9WOwsLCjUN3eB9oU4z7GY62pc9w2Yw5WBung2FpuPAyG2cUQkJwgIAoJAh0RAiG2+XtZY7HQQhhr8UK8A2fgdHhNPrp47159t5ZVXHlYAQgafWT4u7w5C+GlWlnTvPodWUJDhYbDCPoS2z0SKix/B8c9Ke/W6FnW7QWq/CtVYSXn5m2yjxXXfhC5/+GeDiHwVZCLVY+eVsBYu9lopLEyKNtiDZqTl99//BIj4RXjcrk+ypqbmcMw/AkvzG+FunZ/8ZAvI+WdAbJ+H3ljUv0L3BOj/FgTnFsxdk1q2A8F9CH6mx+IR/HM4r68kI+207MKf2VVduxprruNEYOk1Ds3hwUPHWFzWpVqpH4WKczos69nzRl6XYCNMh9EoSkDahsFKeissr4djnn/CpGpR1sPqUg8+2SeC1H3AstKZM+lrq11ZcL5PQler8mYB4dMK8Tn5KnDWZeE3fN7WwldX37R4N1Kfpw79dJGMZh74/REJX75gnCcwTh0s4Of5hYEM+l2M+ZmJsNx1EbXOvQrlf8DivtValVENXLc/jhN8eKHjW6Yxp28HulV8wuA2NDyKjn8Cc/0tzsyZmkhXX331ECxU+1ppWdn9zp137gq2kbwgIAgIAoJAx0ZAiG0eXl9YJHtW7dp1BMjAKyQFmOLYmlde+T/86Mdn29BwKyxzR6G+BIVFeJQ+i5U127bx8frK0smTV4IIP4qFMzfU1dYOg9luCh7hnwBC/GWQgYug8ztYOnewjRYQD5DA74HEbAXBnYXH8dfj0fPdtro1UloO7TggmpNxbmvL77230aNl6jjTp2+HW8IEdcABTnUs9n0Qpe9D/5cgZj+Ek+7VIEkT8QieFlyFcGPn4dxp+X0VBP/h0oqKG4LnjrZ9gPU2kEtDZhE7Fhgk9TVlfwlSXFwMEjUhoSzXg+3bC0EOB2HO14GkjcPrKJDaqUhLQdRXgtQeinQB4uy+Dev4QJDuH0L/OAzDx//0N+2Deu2ukm5onNyNGONIvHhuiYusEFYM49Fdw7fGp+srlzpYiX8T1Gcc4iqEfcNCx1tBuDUhhz/0j3EOh+Mzd31QN1ke5Hw0rPvfwef4ZPxN3FToOO/jM3AIrm05rttRsdraK9DXI6iT77dkAEqZICAICAIdGAH54s/Di1u9e/f1oLB/BBHRhAkX6dp6xzkTxM0XkFAd8gsEVPvY4vhYvxIZbxHQd7yyRSCBY7GIbIZTX0/yEsGj6XOD+jYPMngfyFIEZOoOLDb6a6rH91Z/T6Tu1Vf3wsp3EjXtYpBqjPrt2w9umDOnFPXXAZuL9aYFDzygQHA6gaR1t+1AWOsQHut7NYsXPwMC+wucGwx8yif1KBvnxGK+FRqkqBDtE4mf7SyUOvfcsxlFfuisUHXWh3CpcKsrKw/CeTyB+SwGQXunvKxsSZCAszNcxyW1W7fOh6V+KI9hxa0H4X2t5L77lvA4ncDaOgk3LtPR9xDkP291QewdXPO30NdztmxPptWI9sH+SyKRlU0ZB8T+MJwDXRJWIv81uMMUArdjcM2Kgd1jyNMF4/iqyspJ0PGt900ZS9oIAoKAICAItC8EhNjm2fXS1qxo9CLEYN2vKhbTxJY7iYF8LMCCnh83dbp81I3H5leAVNB3938lDzzgP+IN9wnScw+IzpykpDYWm4R5+J8bWIoHhtvneoxH7YcGdyKrqqv7CfogMT0Vj9lHwQr7UbhP7QIQjb6GVfBfKHGcYaqwsB79fKd80qSfw7qt1bUvsVL7I2brIi42UwUFp5RPnDim0cp/WERBlOKLnFy3COS2JTwswtNOeewR2ONSKngVnlX52Ux6qeqdkpL73Nraj+quuGJc8fTpC6gHjL+M8x1dWlj4YKp2LVoO9wr0x13RqpvSLyzAv8ffwx9guT0W7S+ABXoy0p9Giooewmf2Y/aJz+hyWLefhM6X6IbBMhFBQBAQBASBjo+AT1A6/qm2jzOkNQvWpmcYgxULn/xJg3i4sM76x7lmYOmLwGL7exC4MiykuiZTe5DbpAvIYBX7KgjDF4LtMd+1sILCwJyb1F522RhYHn8Eq9tp8Iscylin9B1GyLIL8Rj5PvTZHy4JvwSJOY7nH+y9BhZnFOwu6dXreZC9BhDxK7CwaZo6++wHlUdsgeUJbjT6oOrWbaBTW/tfjHMpSO0FwX5AkEugNx64/MyWY4FSMc4JQ7SNwKr6MubTL5vRgcFqWOu1f3U6fV5/kmJijP4frG9o+IN7ww0T6yor+zdw4Znj3BOMbZuqL/RTSLxT1WdVHovx6QOfHKQVO+egEq7z4bjOJ8NP+DyUDwCpfRYY3In+SnCT9VXU90JZT3wce+Gc8PGK/Q03PEcHb5yC/UleEBAEBAFBoGMhIMQ2z64nFlG9AReATemmBWvUJBA2zXJB+kZDtz/IyuNsg6gFC+Gr2mgxEzZ0uAU//ifDxeEzSS2x6QYM1KH/S+AHqccKFGedxRy6g3D0BgH5DXyEv4L8y3gEfjwJF4hW96rdux9CZ/OwoOoGtWVL1yrXfQ9Wt2+g7OHgICAz56OvP5NkAQMHROcSHP+SBBiuCFq1rHv3Z0DmS6q2bftsARbSgbA+gTGuCu4YBpPhmZhDUVlFxfO2f/RRBhIMV922ETxOfxzkrXNWozuO71KRSh+LxkbAx5j+0tr9AD7H1yB28PNwfXgKZXQL+F95z563pGpvy3ET0Bv9PAHCeXxTyS39x+Fqcxqu39m231Rp7ZYtJ+NzcgNuso62Ovj89sYd1FiQ1/+ij3ocV+P6DUf9EXAn6Y3P549RvxX4bYW7zRY4E5+G/N8QGm50Uy3EdmxJBQFBQBAQBPIfASG2eXiNMhFPREOohMlsBaeOH22dBk5jQyBPn8xikJg7Qf4uhxX0ajzWfyFYn1PecR4qjEQ+zKlNQNmzjn4WhKQIxRucgoKjSOSpQustiNaTJL3wGT0ExKkOxZtAWK+E1XYGYrU+7cXvVTVXXbVvtK7uKBDQK9kWxO0rSIaUFhQ8ymMr6KMGVu8nQHjOg2X3bOCwEVsLX4D6e60O0m9izFmMtGDLgFVX9O3Hu7XlrZXCAutbj5s7Jkjy/iB3c9CPdjtgfySlIP+/A676ZgHk8AKUpbW445oNgGV7LpqvVTt28PrhI5ib4LNYjmvwV7RaXz558rNq5sy0HWDMnnhVBJUQ9eEZHD/DOM819fXX4TO9DDdav8V1/hGu2QTc1P0aZPh6XNPuxSUl9yKU3J1wu3hBSG0QRckLAoKAINBxERBi2w6vLX1uMW2+0gosv8NBJP6MH/mD8LoYBOAXaRtkqAThuimDiq4GwSiFRQ2cJFEYjgmr/W/Dh+7vOIeFthbW5rNhvX0UxxtBVE4MEnsQld+CqFyKmLYPoP4stgGppbX2Q7pLcDc0xHG9He2mJ9tCFz64vwe5+6eqre2OeT2MaV2C133IuyDEU0DujoPv7UT2SwH5KgRmn3Yjkcd0gXk7EsQpaEX3w20FdJqdpTVTVVU17W+ysDDqLWTT88A5OnBdGYUbn/1x/j+BRfZ7rKA/M1w8foKyE4DBg7BMFyL/HIjuw7Hy8h9W3Hnn2vCJ4EIegOt5KMpnwtp7FYlxWCfTMXc9A66/xFijCwsKjmvk52xcTbgQ0BfojgvfuGmrMdxQsHnJdfhMr8e8GvnnwGpLt5PvY5e25fhsPdwQidzldyoZQUAQEAQEgQ6NQNN+RDs0JPl9cvihPwY/1h+lmyV+2L8FQvgyNly4A3o9cJGPLJ4xIyMRTtdnurraadMOADH9FohGHYhGMV6fA/Fs5A7BPrDw59ZgXyBf54CE/Bnn9Tcs8rqQYbyC9Trvuteg7+e5sA7+shtAkL6O/umyYOUvZa77E1jmxjcgri9IHS24mjgjdu9s6G+uqaw8LVZW9oiqqSlUl11WDItfBcjRoyB3v8Bua/8F4fsW5nAQXDYmo+/e5SUl/kIqEKyPUKaJIQcE0XsQxy0u2HTiNfTNuMQ5ixONLkOjEX7DW+B5gtiyIPxfgH/p34Dz5SDnF4LUHoy5z8Zn4jD7mYBry+/hizrDqa5egZuIJ2BJvyFhBzqQTriLXIjPFG8+chIQ0S5wJ5mOz+LXcG6LSGpLpk9/L0knr2O+12OOT2N+u6HbFcdTkL/I6iIk2ENwHbkQ5W/jM34TFoX9rv6yy8bVTJ16Mj5/p0NPL4gsu//+V5A/Eed8FPr5HiKBfIx+7872xsyOJ6kgIAgIAoJA+0NAiG0+XzPXXQRStcpOEVHtH8fWsclIgVXRKYidJr7wG/0WSEAsHDIqQdkcrMA4XZOUZ1VUXFq6FRZVxmHV+iCLP0Gs2CDxTNkPoj/8A6u0zucj5FRKCEH2KtwPxjn33ruOrhXQm4EoCMan+O67K3F8BduCvAxEciMI6hqk01nGR+ywzE6GC8ZSHkNu5hvdIjDbp+HLexWP4Y+5Go/sJ4BI/QHxVZ+0bg84p9dADjfC2s1H6FpAmIYDY9/ibMubm2IOpzuFhQlWy2z7xLnUBnV53sBqAlK6dNBlpStuDv4ViUTOsbFjrb5HBMchOsJnYMH+Rmlxse+WQR1Ye8/IYKVdDTU9ju3TT2fM2IUbCRdjnwMMn8Rnw3xIfAWTKT/66Gdr5849DQR1AhQi0I+ChN+GEG6vWlXM/U9wm5hZMnOmCc02Y4bCE4DD4Ds9FddtA67VfVaXKcZ7DcnJ2E74UyDmCS4NQT3JCwKCgCAgCHQcBPB7INKaCIx/Nf6Ift5ER/BvTfBlLEFAEBAEBAFBQBDISwTG/9f9gYoZ4xPMGzfPO9K5pSkThQFERBAQBAQBQUAQEAQEAUFAEGj/CAixbf/XUM5AEBAEBAFBQBAQBAQBQQAICLGVj4EgIAgIAoKAICAICAKCQIdAQBaPdYjLKCchCAgC7pIT91H11afFlHsI4jjshyWCA4AKN7ooVw7+iQgCLY2Aq7DmVO3GZ20nlmgud53IBxFHvarKOz3rjPonykQEAUGgtREQYtvaiMt4goAg0GIIuAuOO1C5tWchqsfpbl31IezYcNhQ8IXQYYtNQDoSBPQmIk5fAIG40bFPY3nwVLV7Z11s/tGznYh6EkEOn3DG/nujACUICAKtg4AQ29bBWUYRBASBFkTAXXLsSFXX8COE6j2HVJbBhUUEgTxCAGEJY1PcmJqCQIR3RedPmh4p63GHs99Tu/JojjIVQaBDIiA+th3ysspJCQIdEwF33sm9o/MnPuDW1b/rKhekVkQQyHsEKrBbyk1u9Zal7sKjLnPf+lZR3s9YJigItGMEhNi244snUxcE9iYE3PlHT3SdnYthn/0OzlvIwd508TvGufbGdjn3u4VLXsETh34d45TkLASB/ENAiG3+XROZkSAgCIQQcBdMutBVsRdR3CdUJYeCQPtCwFVHuPUNb7oLjx7fviYusxUE2gcCQmzbx3WSWQoCey0C0QUT78UWxr8CACV7LQhy4h0LAdcd5MZic9x5R5/VsU5MzkYQaHsEhNi2/TWQGQgCgkAKBLDo5mbHVVemqJZiQaA9I1DuOrE/gNwe055PQuYuCOQbAkJs8+2KyHwEAUFAI0BrFhbdfE/gEAQ6MAJFILd/cRdOHtaBz1FOTRBoVQSE2LYq3DKYICAIZIOAO//YcfjBfwy68h2VDWCi054R6OW6safcJWd3as8nIXMXBPIFAfnRyJcrIfMQBAQBjYDr3lzoqvpZOKgQSASBvQIB1x0Tq1t7315xrnKSgsAeRkA2aNjDAEv3goAgkCMCC5+/BC1G5tiqWeofrO6qYjFHlRZHVUlRDGmDKimM6uOCgtbf/WHDtjK1eWepqqwpVEP77lZ9ulU36/ya2/imXx+qFn3SU3dz23lvqbHDtibtsgrzjWHDjE6l9UnrW6OQ13HNlnK1dXdJ0nlu3lGienWtbY2p5DQGwthdAPeb+5zxc97NqaEoCwKCQAICQmwT4JADQUAQaEsE+DjWrVvb6n613//toWrlxuQG4kjEVaUguyVFILpFILzFyIP4loL4mjzKC02Z0WGeBJn61PFS9FFR2qA+te+mjBD//Jn91L/eHqT1rj1rkTpz4oqMbaiwfH1n9bW7J6syzG+fPpXq4SvmZtUuk9J2kEQSQkpdfYHauqtErdtartaDgGMLWXXiIWt13eNzhqnHXhilpoxfo86dvEyN6N+6G22t2Vyuvnj7caohGlFdK+rUv257Ts+Lb/94fR/1zP8GqYUg6H/93ouqf48qvy5PMriFit2OuZyWJ/ORaQgC7RIBIbbt8rLJpAWBjolArH79dbBctXqs2pq61F5ZtABW1Rbol1LYKbUZ0gVk67kA2UrVVUVZ3OJZWZP9XhQ19RFN6nZVF6vK2qZZJaOxiNq0vURt2F6maDlej3TNljJ/qlc8NEFbt23BwF5VmtgSp7+9NkTV1hVoEjlmyLZWJ7Z9u9eomItPEGRHZbHaiRcxp7ywYIAmtcw/P2+g+vqJHzGbX+KoU92FxxztjP3PnPyamMxGEGg/CAixbT/XSmYqCHRoBLRv7cLnp7bFSQ7uXanKS6KqBtZIEjMS3dqGggQC1xLzKoT1NxvpVNbgq+3G4/1spaYurksrc1Pk87eeoDbtKE3ZlAQ2KBu2Gd257/ZVG0GCKV3K69VJh64OqmnCvQJW8WXruqhBvSrV/vtsT6hviYPCghgssdWKllsKxztomCG2n4YV+X8f9Nbl/543ID+JLWbnxuqvQiLEVl8peRMEckcg/i2Ye9t20cILo3I8JvuJM/aVl9rFpGWSgsDeiMA7LxyrXNW9LU79gUv/m3RYPtIm2a2pBdFlyhfII0mvLdPlIMOmzOjMWdxXLQWBo5DA9epaowkzXRGykaCPKi22H6/pqnZVF6pDRm5J25zzs1JS2KCtlrvRbjf62F1dBFeIerXf4B1WJWk6oGdVWmLLRj061+pH+SSRA3pUqjrg8cTcoX5/h4/epF5/nxh0BpHtrJbCRWIVSCatwRTeRMy89DV1wB4gt0P67A4Q284gttv0mMcdtE7dOetgVd8Q0deGbhtD+7Wuq4SeSMY3Z4r7yfmlzrDHajKqioIgIAg0QqBDE1t3weQpbiz6JM5amxGiCyY9WjBu7oWNUJACQUAQaHMEYAk8HXFr23wewQnQAtiJr9QGzKC6n98Mi6cltp8/coU69YiVfl02mU4BAvyP1wdr0jhywE7122v/o5uTRH6yoRMWlxWZV3UBXA+K1JZd8YnSl/Qz3z0pYTj6C//gy/PVlEPXJJQHDwbDmsq+6YM6AMSV6exF/dTaLcYHefrFr6sJ+yX6Ca/a1Mm3hrKvF+YP0K9gv8E8XTtu++M49YfrZweLG+VduBVUQ7eytlCnVUjNq0hV1cA9BDcZXLDGVOshv2pT3Ff6Z/BVps8vdSqhT1Jr5XnM8aKTP7CH+ZSWq53LpmBCT+XTpGQugkB7QaBjE1s3OhMXwncOc1yXq07vllWn7eXjKfPcmxBwYrHTsaB+r5cFS3uq2e/093GgNZTy8dou6r2V3dRbH/VSDz69v1+fS4ZuBDf//hB15AGbVOcy84g+3P7Gcxeqm0IuE++v6uYT24JQHdtv212sSJrDbgrBvh1sIcfFdNWeu8Q+vXcHqxPyz/5vsLrziYO0lTuhIscDLnJTKYyy40Ykj+yQ4xB7RD3mNpyOjoXY7hF0pdOOjkCHJbbuosmT3Wh030YXMFLQo1GZFAgCgkCbIuAuOO5A160b3KaT8Ab/CATyx38ap4q9cF8kY2V4dM6UYcDieRyX4Bjlw7D6fxQsqs2Rp9/YR/3mxRGwODaO08/ICieMW6vKYcn91XOjsx6GocpIYDtjMZrtl1bQCIJypRISVPoZb0K4Me3GABeGHZXxBWzPvjVIvfZeX7WrqkjtxOv6cxapgxH+69JT3lMPPHWA7pbhtIb326loZR4ObEYgPwxhy6b//UD1JBaYUUYPTo0XLeWcw54QhnQ7c+LyrKJT7Inxs+nTcZ3PZKMnOoKAINAYgQ5LbGNR98Ikxp+dqmfvtxvDICWCgCDQpgi49YYRtekklFq/tUxdiVX/W0DqchESzl9f/YpeFJVLu6AurYuWfAbLB8Oy+dhVczSpZXlZST38fWGJhHzrsx/oGLd0XaBf7n/e6admIeQW5YyjVqjrz16k83w78spT/XxxhoVlz88fqH70p7G+fjDzzzcT7z/4OJ8+t185bqkaN3yrDjNWVBBVn8CHtSHq6JBo+w40fr0frTF+x+xv9MDUi8cqvMVzJOblxfX63HlDUcEbCaRlSCu8mwyd1+UNWo8W5R/BzYFCK/Fvrp6jIyNUADe2JXFvBzIAu+91cw6ZnRqkdnASMkVBoC0QaJfE1n3nhL6xhur7HOVMUI77rqMKf6uK+j7pHDhLP1tz3z+ts1u95awwoK5y/hwZPKttI52HJyXHgoAgAAScUVgP3uZIfLCmW86klpOmD+ddfzlI3X/J600+h1MmrFS/+NdoHf92/IjNau6Sfl5fjk9qWVBRGlXbvaf4Uw5ZrRhuy8rCZfEHUuUge1a4CC4oRYi7m046BcKNpdNjHS23Vg5EiC/KkhXd1TenT9J5LlZ79KpXdD44j3SL2I7cb6Oac/czipbbpshP/7E/MCpBjF0S64Y23+CiKeeAvwf8Tag3m9ZWWgkCey8C7ZPYNlT/GaT2GH3ZXGe4q6KnqLq1W6ILJv4hEiv+laredjjq4isIvOsbiRQ+svdeajlzQSB/EYg5bk8Y19pchvWNPx6nBfTGLy5C9ANGPEB0BEY+QNQBPwoC8u9jxzL6vVIY4qo5QqvnjG+/rg4cvA27jpX4xJbRDIJSDqJmhYumgmL9V1lG66SVOsS3tUIXi0zSs3ONYnQBElyGHiMWOg/LMN0adBlcHJgm24QhSJzrG+LPzh6DVZs3AXT34PmmElpVIznc6PC8Yzgta+nlbm0LQGwpKzZ2Vgzn1u4kEu3Z7uYsExYE8gCBxG/FPJhQpil4OxMZUpuozB/Gaa5TNw0LUGqSfCe+64yd3XRzSuJYciQICAItiQBcQVuyu6b2NQjWT1oJaVlkiKwj9tugQ1Ol6u9uLHCyxHb0oOY/NaallkKrrBWG+QoK3R6skCQGpTqw0QR3SbNCYm6lOIO1lnoMkfWnG1+2TRJShuwy/rWFOsyX3QAhqFQUsLTWBcamDuc/Fi4LmYQxZ7lojXF8ubWwTkHyeV14XKnDmCFFNAguWqMP8m3nGU8zknIuwqMwlu2kAzONlof1sfz4m8hDZGRKgkBaBBK/FdOq5knlAbMq1YKJWzCb1HezWHwbnq3jOGKtDYMix4JA3iDgbRfVxvOhpZCkyIbqWr6hc9pYqx/AYmtl9KC4tdeWNTUNugKQZN/8u/HaYnrNF97R2/LafknwglKDcFhWyrD1r5Xgxg2Z/GvZhtbpmVgItrMKu3fB1WAHF4pxJy8Qy8qABbl/9yr11++/aIfx06ALQX20aYvAXsJOYX/HNrjZCsOAWRnWLx5xYTlCl7VLcSJxU3e7PAGZtCDQNgjEvwnaZvycR3UQ6NKd73zbVe6v0dgP5ZWpI+xnPs2df1Qn5ZY+5ox/aUUmfakXBASBVkTAQVCmPHBF4BmTFFli+0kaYksrIR+pWxntLZCyx01N6Rs6d0nfhObPvT1QRze46vOLYUGOW2IZ3zUoQdeEOejj7Y976kVcqzaZnbioW5KFK0IhFm399dWhwa6T5ndUmcf94cqgVTjoihDWS3fcOQfXDlqBgy4WvDmxQleEdikRJ0WgsnZ5NjJpQaDVEEj8Vmy1YZs3kHPI3FnukhPfiNXXfhOxL8+H68HgzD26Q7B47Gbl1H4/Nn/iS7gZfkQV9n/CLjjL3F40BAFBYE8hEFHOVtys7qnuc+p3WN84n/gEu2alkpUbO/khqfphI4Nkj+RTtU1W/sfZwxHVoL9a9El3vegprLOruli9g0VZQWL7xnt9FOdIAs4oBKu9rWTZ9o33zfax4X6KijLjTItrGXx5gz67th9atbuU16muIJ5dK+r0XBl9ICiJPrZNs9iOH7lZxdAtd2tjNIQK+Pb+DPF7dWxaDPbzaa8ilBj8gOH/Gx5/CHxsraxorxZbN5rZX8OepKSCgCDgI9AuiS1n7xz4wkok34cl9gdq4dFT8O16IX4YGdQ6uQmBjYzQ2exEN+aeiAVnH4AgT/H6svWSCgKCQKsj4H7U6kOmGHBYYJtV7sCVSt7HNrdW0oWusjqZ0mcRRoubMCQThu46HbuX/eONwdi8wUZLUOqZUOitZG3DZcUB39twXfD4ys8vUUUIC9aVJBYElmkJYvbWNRTqDRm2wbK8dVex+vULIzXZ/NKxy/QuZewj6IoQ9rENjpEuf+T+GxVfQfnjyyN8Yss5pdpkgi4SJZh7LRbN0ZWCG0h075R8Q4pg/3mVL6zIm7+JvMJFJiMIZECg3RJbe150TVBqznM4fi624Kh/KNc5xdZlkY6O1dX+GHpfzUI3L1Tc988erZy6z8YcZ4zjRvbDpLhFEc1KjAIhPlkAQaT9IeC69dg7NT8MVAnEFlbQVPLBqgCxTbPZQKr24fJjD1rnE1uGzVq3tdwncSeNX6P2G7xd/e6lEdrXNdw22fFJ2DaXVk9aL+necMMjh2m1kjSLx0gCn583UG2F/jbE1SVx3bq7VM+Dx9wKN5VMPGBDUmLbVFeEZOME/YMZnSKdcGcz6yqyAhbt7p22pFPPrzrHibmFFWtiH5yZX/OS2QgCiQhwlesuhF2FK5m7AsbFDyJO7C3llD7jjJq1KVG19Y7aPbG1ULnvntTfrd39GXscSAl8ym9AfH+MDOjmZdZ976yjYk7dGWCtp2NPoH1J5bE9MOYaXxySlxOXSQkCWSOAT7eDhylu23+mB/eqVNwYIIrNBUgu+YifO3BtqwTRQxgukj4SvjmL45bTlrDYnnTYGtWjS62aPGaD6tmlRl3+8yMUIwNQGAmAEnST0MewLp94yFpdTgJ7wyOfwiYPJtLhOZOX+Qvf3vww7pYQJIe608Dbdlg2GemhKUILrpU33u9js34ILr+gGZmSwrh/cTCEWbIuGfLLElv6TI8b0Y6IbaQY0c4aGi2CTnaeUiYItDECFeAk/DIchW/xExk7WqnaaOz90153Iu6Tyin/mzPqz0tbc46F4//r/h9+TuLfFqHR4eNEBpVScApp61Gbvj5DsMJM/dv5/WD3P4/f1/moEVF/puHke/pH1vUb6Syb0NXZOQp3FXRF8OUTNWzboa+edplfEM5kml+G88PPdOL5B47Gv+Z+B65pgZLEwQ8rfmfUEUULzphVt3toYk38KOTaFq/wctqg3ag0WJByeK0Ei3haydR/xvr0w8MEnUkhfX2m9hlOL+P4Yd++RmCln17m/jOcf8b5Z/qANLd/fYPV6Kz9gkz4JFwfF3FNo+FYsOkBTGjvjxrPNLW+x4RBauM2rE3F+X3p7yPiHQZz+Cp3vTVe2wbvUnOi8XvkdX2Hq9joXlr7w86OmhsdGGzp5xPm112pPhOUep8PYXA7XjOcX1dmw4X5sLJGolvUwIlF6qSexepf2NaW0hsbGew/mXvOdFcb8L5zMNp0MwTzg/JdakfUbN7wblE3FRs1jE1U5eDu6r9R85Ufvj6VnRA6a9RQrce3ZB8f7nzGx/pc3MXdvxjBoTti0tbtM0z9L2rI/sz3DlLuCEOwD0UYrjejh/p9JmYyXN/QBKoxRswxcYMXRcaqupjZ0SyxT3NUun9/5W4frA8eWNxfFe+7WA3sGd/MghUJ+Jtmie+h8RMr2T69ZOrfGCiS9BHBYr/6oka+w401M+DXuEFCScb5NfP7IfzzlzA4DjKPH26ReBz+/CbWZtN/evwynH7m+e/hz09mfMOIJB5nxj89Pmna05g4Eba3iUjvWLLkymeeix53z+/rTl0dnAHc9RMGwNc/vgU9cVX3w99wzZeWLQulkVhie1vtjH81wy+T1ZS0ZRFIuJwt27X0JggIAoKAICAICAKCQLtFINNdY5oTS7BeptGTKkFAEBAEBAFBQBAQBAQBQSCvESgEs/0xHpc3eoTPWSM8dFrODKNj2nrUpq+Ppa+Hq0ba9pi7rj+i4I0JQ9XyI4NIR52CuicbTv9lnUqzBDhD/zCjpx0/2/kF5wXXie/YYzzmn2XzCKETGRdZPKF7ZId5xogK46tiNUyKjSbgMYyV04UICeTABcspxoWC/51DH7zE6WYyCmeqT27kj88nY/u4atJcpvaZ6ps7v4z9J511vLC5zzoyjd/c+kz4xM8kea654zepfe1aPIJd700o8fMcniXC94WLEo6bX5/QXU4Hqzd1Ult2GRfJwVjElGz72Ezz27C9TK2nOwSkT9ca1a+HeYzO3cY+hs8oT5/b644YEA9P9s7y+JO8Mfts127LbE/fWRsKrBvcCLjDWqrPL3f44mIrXj9uE8ztaDdgHtzml9Kve7XqCdeDD9Z21Tu0saw/5sZz5Pa/KxAGjcKvqlEDdiKKQkTZTRIYKqwHxmf7gsL0n5Dw9x/dr1dvqdC7jrF/N4WfVG/4J9NH2X48qnE+qzZ30qHD2K4UkR32QZxbunSnFXzBp5P0s+dD4gztU8zfKYIrSkF5yuuTbk651GWef/reUn1+bKtM/Vu9pqbNHb+588vYPoNChurmfn1nbJ9p/EzXxbTnOx0u8dIpfKhiCAFIX6p0A8CHpNIt31HllsXj8qEH/Ml1Rjd2Ve42/Imk3M4R3af8A0tZkemk8qneXTDpatd17w7OCSf9cMEhr14ULMuHvO/6wYvuKr1M+djSt/p+tfSJe0pU7X6p5uiUDkXsA7irlB0AImt+7FLp6vI6eNwV4AemwPi5pdWVSkEgXxCIVir1yQ3K9XxD82Va4Xlw4RIXk5Ew8sWFU9uxMxejD2yrLFKrsI2rjQF7wac/UpMPsmQ93FPi8TIsVNuB9r261Ol4tn+ZO1QrHD9unfra8R/r/NqtZeqmx0yEg/6In/vj89/S5QxtdclMurQZefSqOTaLEGH91a+fNz7Ax2Au52NOySSGX5bv/Wa8WrvFbOhw2KjN6junvqf+/Mow36/3zInL1akTVuljllN6dK5Rd37jLXX742MR2cFEkjj24PXqvBM/Ur96bt9GG04wHNgXj1mGbXDXJZuGX8ZdzuYt66He+rCXendldxDp5D9ZfbvXqMNGblKH7btZcdFYWBZ+0kPNePIAkFvTfvTgHerqMxer4Na/4TZtcexU4Pt90NVtMbSMKQi0HAINiHBTtQhO/69gDWRKbqq2xro//f2qa27b0VBmnP4L1EUgthfriRSom+cd6dzSlEkltdQ2paM2bRPp+oiKbf8OiKL5llVqQyRS1CRAWvs8Dil5t9vXy2Y9XOTW4za9sThFfbAu5HMwzeS4Url2vXJXP6qcvmfgV2cyOs5knmg8tpQIAq2OAG/EeuDzvmlWqw+dacDZi/qrfyMUFolrcOvaTO16ItJBtvLigv7qtXcTdx1j2+B2sWXFsIZ4smlHiR/FIBov1raMYHSDLZ61lc2CmyfYfmz6H8TItaS2ANbVcyYvVy8t7K9emD/QqqiI91Vy3Ni1Oo4ut/XdF9sJz1vayye11Dnl8JW6zYVTPlJjhm5T/8D2uGs8wsxtgknK08n92NJ30dIePhkN6/bHQrBPgcgehpBmtCqnk7HDtqoLTgLJ/te+Wo2h2n729H5q6mnv4clkOtNSul5btk4/jet1Vst2Kr0JAm2BQCEWvXY5Fsa4ScoBuVU7X0pqrOgR2XbKTzrd0enS7Tdf05LT7BDE1jn4mW3u+6eNVdXbzgV/K1LRTn9xxv5zU0sCtSf66lq4s/CSst/fnYzUOnxO1u0zSnU9HkMjn6sUdsEHabdy1/4OezrNVs6Ar4McD8+1F9EXBFofge4nKGf7i8qtx11/Hkl1XQHCf2XxtCQw53Mnf6IYkzZb2bjdWErD+gVY/mulvCTOYEkQl6wwUQJsvU7B1ZKWo5KbLKSSj9bAxcGTTyN27qJPuiF2rrH0spgbNkxCvFoKN0D45mfeh2tCjerbrVrNfGp/Xc63ow5YD3cAQ+i5cn3C6E369fZHvdRTrw9WhXBDOACuEumEAWmshdXqkcB+al9jme0Pl4hchPPeiZuSWXOM/WPxih46NFpw+91c+mtx3c4T4CcxpMW7lQ4FgTZDwAHFJIfpfIRytvxJuZWLG02ls9p57B1db7/0+h03PNiosokFHYLY8tyd/Z6io9nDTcShTZrdUnH/jeWqelx4cCcCX7beX4HbwZhwVfbHILZW3JrVSi27E9bbU9AvrGGpXVNsE0kFgbZDgP7iAy5Wzqq74LplnlC13WTiI3dBWCsrjAXLkFfdK2pUt851qht2wdLHyJsyxK2pgB8prJ65yAH7bFNl2D5W+7TCGktitz8I4NeOX+p3Q2JKV4LHnh/ll2WbYazbkz+1JqX6t07+QE1ACLGn3xiiTpuwUltn/z0Poc+2lypaSC/93Ht6FzLbwdhhcdJ+MdrOXrxTPffWAFhr8Z2TRA6FawNf9MXNJONHblXzPu6lhvXbbcjsqC2qd9fcyGx4jM9+arXahbEZg/iKMxarfCG1TjHiDPf5cni6ciwIdAwEGL6u94VYCvQsQvC90OicBjgbL7y+0y+W3lH9rUZ1TSlwmtJI2jQdgaCP7W+7XtWoI4eEtO8lMI2YeJCNFLItcOtVbMm3E7T1xa7AxmWDvoH+TXzMBAU5EATyCYEdryp3/SN5MyM+ct+Bnbm6g8SWBayme2qCUZDazTtKsdCqBlvUNibIS9fB1gG/3lxk9D479IKzXNpw4decJf3UuZOXquIMC77YLxd9ZYovms343FmMmCdbeJdN+3Q6W7GL2p7oN92YqeqcAjwF2OcmpYqTeqOlaiblgkD7RKDybaU2/xHfE/GnUPpEnEjN1btvfHpjQ0/jj7PX+9i2z8vbaNYOoxvgrqbZpJY9w+rFL0w3Grdw6J/Gyg+UWvpD5Qy5DBZh80iu0USkQBDIBwS6TsTu0auVu/Xf+TAbVVHaoF+tNZkCPMLnI/5UMqJ/PBpCKp2WKOdirKF9P866q5YgtRyMlul0bhNZTyiJYt6QWkZG6I+1MkJqk1wlKeqQCFQcig1o8N219anE03NjpQcVvn/kiw0TE8ubcNQE580mjCJNskOg5zn4Nt8nO91stPilmUTcBmzrvOwuOHTPS1IrRYJAHiHQ+2zldJ2URxOSqQgCLYOA42Bzpr7nK1WR48LglhleehEE2g4BLCxzOn2q0fhd1K6BjQqbUCDEtgmg7YkmThfcpfBOpiUlWpeyN9dFrLmVP1dqy0spdaRCEGh7BPAV1e8C5fQ5F4+35euq7a+HzKAlEHAKEBJtMBaCy01bS8ApfbRHBHrCaFE8YI/MXH4p9gisuXWqfawYAaFFBf4rbuOFN0EbLtYcq9i6P+CRwOwWHVk6EwRaHIHuU5QaeLl2r2nxvqVDQaAVEXBKBik15LtwBdu3FUeVoQSBPEOAERO6Y0H7HhAhtnsA1FRduquuxCqBJNLleET0qkhS0YwivftHvL0ltI2XoID/rvs9tiZ6Na4sOUEgHxGoQJSQobfANQGhY1K42eTjtGVOggARcApKldMLccWHYKFYUS8BRRAQBMr2U07pqBbHocOE+2pxZPZEh5VLPx3u1inEI6kuk8PF2R/TKluPkL28+3EQJmw7XAsKOynVKdGtIRmh5SAkvNi1DXtV/gZbTCIkR5dDsh9bNAWB1kagsCdcEy7SMZ6dzbMQF3FJa89AxhMEckJA+9J2OwYbj5yG72Z834sIAoJAHIHun1Vq3f3xYy9X4VSB0DRNhNg2DbcmtYopF7frIeGOYozb2VSpQXxLu/3o5ieVW7ta9+Qwdm0K0WTWq7OEV+/tvPpXyhl+I4KEt4j/dorRpVgQaAEESgdj69GrlFPzsVK73lJq9wLl1uEGT0QQyAME9BOF0qEwMMBQwI0XxEKbB1dFppCXCJQMAQXqhQ15NidM74DCpaPim4InVGU8EGKbEaKWUYBR1HE/dE5p1Fv5mEZFWRdEsY2kJbV1G3xSq9sHiG2QyLLOktnwOG6sBkHxsfnHcDwqK0i+A1K4jRwLAm2KQOlI3Ijh1fuLyuFNHQiuql2hVN16pbhHeawWTyRS77TVpnOXwTsEAjpMo1NqyGsJ4o/z89hpHKyz3TrE+clJCAJ7HAHyoB2zE4YZ5KzdL6Egh4PCHHRFtTkIvHfmPirSgO1l4kKfK/0lGC9KkcMPc8Nu+OHSMg9aWoVYtMX4Ao3Vx/Wr3o3nqRXp5B8nI7JhsmuVY7UbQG5/qZyhl9siSQWB9oEAF+XwFRInySLKkIocCgJNQ0D7eiNsl4ggIAg0HYEyPLkOEdtukZ3DmtqhENumIpdru6KCASoKf9igFA/BUaZLgOgGJLKwPGG3BaU2Yr/lBrONpcOg3uW4qSnF9a/+0O9ZWxDQbzJCa5WCdWGS6+5+Rznb8BCg+9FWXVJBoP0iQP9zEUFAEBAEBIH8RKAU7gihcI5FqqHCXXJzsXPgzanjlqY4G/nGTwFMixcXlA5SUZDToBR0DR4lz0drDKllLXxQLKnloVu3Do9c12EB2GyQ2ABVxWMwt3INVbSEiasttylbhnXc9Y8jgPKBeLwmW+9anCQVBAQBQUAQEAQEgZZGAAG6Cro07rTwAxZublyRvkTCfaXHpwVrI42vWmEWxJbuCk6xmUdhDwQ/aLyqNoHUak3cr9Rs9OceoLyawPoVgUxYh1vxumt+E9CQrCAgCAgCgoAgIAgIAnsAgcLGFAmWtSZFRhBiuweuT9IunZLGgWq5+0xGwSUqH232EmcYLy6S6YI4nsnubry+3B2vw35rFszQBSwY8jNMYJMNb3Xc3Yux4hyLcUQEAUFAEBAEBAFBQBDYUwgk4zSu61n1chtUXBFyw6vp2skuEFfSZiP0EeRiMb6iWETG1badD8MqcLgb7HgFYTK2JPTixkBNyWaRMERtUHSxV8bEuiDYNKjLvLvhr8rpfDBycg8UxkaOBQFBQBAQBAQBQaAFEEjGhwqLm7QyU9hKC1yPVu2iAFZbu8q7BIvHEKKrkbikqYmWWqsTJrqW99rUtDTamuzWrMWmD6/Z5pIKAoKAICAICAKCgCCQtwgIsc3bS5NiYg07QWy9MF81qxAoAbFsPXFKBiun2xRzBKaqSWyAqQZdEqgUPmaZJbjBvLvh76gwrg0sFxEEBAFBQBAQBAQBQSAfERBim49XJd2cGrbGa0Oxa1XPz5jtccFOg6Q1mGdjexy23tryoI4erB7hxXa+pbPyJggIAoKAICAICAKCQL4iIMQ2X69Mqnk17IjX1Kzw8w53Cus0HgR0gXWvNQQ2YLm1Flyf0HrWXEto/XL0mpDn8ZaX/LEkIwgIAoKAICAICAKCQD4iIMQ2H69Kujnp3cc8hWCM2a7YTGHXYr3fsialJLS2HxDYgEeCLtVklgqosCTWElzbLCGtXopNIJYnFMmBICAICAKCgCAgCAgC+YSAREXIp6uRzVzKhmNTBsSoZaSEQVdhh7DnTWDjHicpd8U9JsqBtcSiP28dme9vyyryWc1pLan19ElwSW410UXKYkt6dbptrnLKhqJURBAQBAQBQUAQEAQEgfxDQIht/l2T9DPiZg0lg+I6fb5s8rCmupUfm7y1xPLII6vWMmuJrq6iHiSBwJoi3c6r1grUUTvfVmrAV7wWVlFSQUAQEAQEAUFAEBAE8gMBcUXIj+vQ7Fm4m/+hCaruyLO22jwJKl/W1cCmbKAttFrRq7dkVzNZNjKNtcU2ukupyg89bUkEAUFAEBAEBAFBQBDILwSE2ObX9WjabHa/q9ydCzV5ZQceFzVE15pdkdqsHsQ70Anf0EjnkVp3BE2AvTq2Ibl1abUVEQQEAUFAEBAEBAFBIA8REGKbhxcltynFsDvY44bEomHQAusTVXZIwup1HCzXZYEKZm29ttKiwOpoolv5rteLJIKAICAICAKCgCAgCOQXAkJs8+t65D6bbXOUW7Nak1FraWUnlqv6RBVlmrB6I9hyTV5ZhkqfFDPPMrxpPTbES1tsa9Yr1YBtfUUEAUFAEBAEBAFBQBDIMwSE2ObZBclpOvWbYa2dpQmpbkcCakUz08Zk1is2RJi6HnllGmyuuyGZ9XQ0w6UuO6j2FqlpJXkTBAQBQUAQEAQEAUEgPxAQYpsf16EJs4ALwpqHsdNtjbak+tZWrydaV8lBKZqMIiVJ1USVZYE8y6yuVsCB1vOUdJ3XUFttbfQFtBMRBAQBQUAQEAQEAUEgXxAQYpsvVyLXeWx+1oT3AuvUpNYjnszbl1fkE18OESS5dkiPv+pD3ZZ6PGIHyOhEF3jt69axVkQQEAQEAUFAEBAEBIG8QkCIbV5djiwnU/m+cjchvJdHNrV1NpAnEWUZxSe53rEtt3VMNXFlBqLbeilJLbvlSzfHm07rNqBERBAQBAQBQUAQEAQEgfxCQIhtfl2PzLOphbV09YPKjUUTCCkbWqLLCpvXrgOBY0t0qR8kxJbEspzi8WQ9hk+GLdGFb69HcbWuvAkCgoAgIAgIAoKAIJAPCAixzYerkO0cGnYotWq6ijVUJRBXklVNYNGPJrQeK7XklizVJ6fQCRJaW57QnjrsCy8tfsaUx2INStVvs7WSCgKCgCAgCAgCgoAgkBcICLHNi8uQxSSiCLG1coaK1W3xGafmm5Z0MgUbJSGlJBBVF4y6rQAAP9BJREFUj6VaAqzr8WaJr01tO6aUBHKL46CeilZqHXkTBAQBQUAQEAQEAUEgXxAozJeJyDzSINCwXbkr7lWqdq1W8jhsIvMEC7XEUxNSKGlyi5Tl2jLLhhB7TL2g+O29voLkWLf3GuhuYrXBppIXBAQBQUAQEAQEAUGgzREQYtvmlyDDBOq3gNTerVTdJt+Cqokrm5Gw2uYeafXrWM16FLhIdT5QxrZsogmr14fuC2+2nU2po3XZnm2Yxmq8VpIIAoKAICAICAKCgCCQHwgIsc2P65B8FtXLlMuFYvXbNdkkoySptKIJJg6CZazTZJUMNCxs75VrgopjS16pakmrJbs21d14lf5YYrENoyvHgoAgIAgIAoKAINDGCAixbeMLkHL4bS8rteFPYKJRrWKtpmSfzJNgWlJKzknRZUxRYMu0PstQSX0K9fz2LPD0rY5NWUXR43mdswseK6eAVSKCgCAgCAgCgoAgIAjkDQJCbPPmUngTwSN+d93vlNr5uiGQKPYJKQilQ1LJMrw0wdRHhqh6WZ14ajqv+SzeNB/1lILtLUGOs2GvPzuW7sCM5/frFAeHk7wgIAgIAoKAICAICAJtjkCHJLbuwkkTVH3pOuewF1a2OcK5TGDXfOWu/33c9QBtfdIZyIfLNGMN1HNIq6MJLAsgNq/rvAKPs+pKXe+xX533Ko2FNtAnyyNCbAmhiCAgCAgCgoAgIAjkDwIdM9xX1Bkcc6rfc+dN/J770ckl+QN3ipkg6oFa/VMVw0sh75NSEEiSSh5TghZaHrOYZR4XNbqBcl3vHSOx/JdZfWDrbb/sh53afpmykR6f42gFFkIipSaVd0FAEBAEBAFBQBAQBPIEgY5JbJ3ICpCy8pirbnV37nrXnXf0F0DKNE/LE9zNNGLV8KP9s3I/vlG5sNYmME/MVhNJb9Ykl/blE0yvTHfm6QXP0ueh1IOSfelyT18nePMO/ZSZoB6PE8Yv6pZXUMpkBAFBQBAQBAQBQUAQ6JCuCCpSskJhy1mPrA2PubG/qLcnfujOU/ep3gN+7QyeBUaZB7L29yrm1mOejiaRJI6aTJKFaxZp5miILGo8BSYUS3B1sa3WHRhV02lcz7Qy77YNj9gdm9mUB95QCWU6ogLrCmCtLejEpiKCgCAgCAgCgoAgIAjkDQId0mLrjP33RjCyalfTNZpq8c9x9nVd52fuxnUro/Mm/dCdP3lUq14FJxZR0bqEIV0XW9Nq6mjfvdRjriSumnCCcZLoknh6VcbtgAUhsfUsZlv2YdVse6bBcl+BjSi2gR3fK/PbF/fRavImCAgCgoAgIAgIAoJAPiHQMS22RDjmrtJkFvSOZM8Fk9OETqleKPqu68a+G3170jsRx/mLihQ+4Yx7eUlLXxh3ydmdVPX6E2OOc3Jsy4dfNFQzPgqJt2+tRTGJKN/9Ms5blyFlxjsBFplzapx66oa46vOOt9N9eR3a9tTXJNfqeh3o4QLjaz37BmLLqYgIAoKAICAICAKCgCCQTwh0XGIbcT4Bmd1X2zlJajWTM0TQsEReBvcgVB2kovW3ROdN3ACy9jrU3lBO4evKKVmiLb9ZXi335ZsLVY/Z+6mG6LiYUmMjjjosVrX2KIxb7GjmyOGSd0aSaEmuYa/m3ZZZkqlbJ2GUhqR65xgYIkhYqWOF5XYuuhhvugzF9pj1elxP1W+OjFO6j+1KUkFAEBAEBAFBQBAQBPIGgQ5LbB03NgcU7CSfqYG5aaIGR1FD2CzZ9cv7gsqdDrXTlYpCp1LF3p5Ui7LVjhNZBa3NqIPvgMPKBuwpWwDS3Bv1fVDex3Ve6KPqVZHuG+QvhpVrmkx7jBA6EP3mX3xLtoMElpVsYuZoGttjlmprLjsDU9WElg30oTkvk0eRUWGt0WOHzJvE9I8DPS/qopwqfDFWLlMtqEg4RqFTPtKrlEQQEAQEAUFAEBAEBIH8QaDDEltVWPKCaqi7jS4IFJJIazm15FBvdhAo55ZdhuYaAgl6V4LWI9xYbIRur3tCCQmhzuue0bd3pNkheqCKxzqD4/v72dq2bKbbkD3iP445vin2iKrWtfOhsumbOhTb3M8jY0mt1vHeOB8NhRkqTmhxHC7X43vlus6OgzQSwUembBiHExEEBAFBQBAQBAQBQSCvEOiQi8c0wgcf8ybI3HbwM49kWipIIudZU0kiPVYXJKBsY4QUGP9IUn3KaXKaHAfbazpqxjL6aIJmzPPFYQxl9brWPXpzYd6bntbXdJVtdRd6Dqy2Z8B+zIxMnzbPnvVUWcA8X3iz4+tCvHEslus+bV4fmHKt55Uzz35YrYVuCE6RPZJUEBAEBAFBQBAQBASBvEGgwxJbx7k5BrL6MhmcJq2W5YHVMasFdTqPN6aaeGqGSWupx/RsOTRIECnmnWmwzBvHo4CWKFOfeTa17VlG0WXszfzXY+rhUcfxg3mO6Q3PHF7m3TsDXcJxOGvW2jz12I8Zn0dxCZfpM6YuVPw8DphnmR6/08HxDiQnCAgCgoAgIAgIAoJAHiHQYYktMYZv7POkZUGLJUmaZmgkgZY5okiTN5/peW2oC9HtqaH/a02Uauqp36nDI0NcDSk2Y1LXax8YSxfizZBPo2Pbcwp6BM0iA+11qR3H6JgZmN789uwXLzMXU6f7NF3pMe0YnFJwWiy3dUy1QMeW6ePOh3oVkggCgoAgIAgIAoKAIJBfCHRoYqvcgucNH7Sk05JcsrUQ+fOuiya7HpOLE1q08+yYTEki2YH5ZxrGeaDVNf0bXTt+4sVn//xHsSnHt6TSjk/yqYmqnraxDLOVbWO6MP2YmekudTGPdRmqTcr2bMs+dSdxZeqyznSlU7bxy4oHKFXS3+jLuyAgCAgCgoAgIAgIAnmGQIcmts6hsz9G6K25PuZkaaB3hrcZgkj2FrTcss4cQ5mMTgtKPbLHQ53FmyW4JjUVJJuWzOqmugvT2NfTFd447Afj+CN589FDe4WmNcezghK2wz/W+fM3xbrc10VH1EkQr4BjJLSHEkkty/VLNwoQ7a6HJXQjB4KAICAICAKCgCAgCOQTAh2a2BLogoKCmUw1+dOmSBJPXQISp2mdJnM+o0OZ5n2sY97TMeSRZejLdOjXmRZxgqzbe3TStGcbEkxTo4fHm61jymEsQaWeHhZlVod1tkzPgKRUF3BK/Mf27JS9m2PmqcNiS4JZaxRZp3vSOn571ut2OjHt9Qnjo9J1EmtFBAFBQBAQBAQBQUAQyEsEOjyxVWP7PgGKtsaQQEPxzJUgqwPd06TNI6VkdxBdxHddjxQM0BBElhkdlpFs6kN2hX8enfRVWOZp6Dqb93owtWYCui9LVK2e7p/1mmjGibNur6fv9e+PbydvJsmm1EC1N39vZBZAtJYdH8ckulpMc42NHh7lTpfxShX18BQkEQQEAUFAEBAEBAFBIP8Q6PDE1nFmRcHLfm5onGFuPsklYfPYnEkMefS0UOnVa/JHiylrvBRlPNJlIIK6Dd4skdRt8WbIrmGKlvjaj4HfngW6A7Rnv16effOlhw+OZRXYeyDPPgwpRsb8p4ZHYM0QnElwHvH2nIQZn20p7JovPfseU0yhvAsCgoAgIAgIAoKAIJCnCHR4Ymtw7/wQyBl3EfMvgyWLmgr6Bx6pBJsjwSQF1Kk+xqGv5/WkWZ9nNSUbRL0mjba9JoVeP3rs+PhmIlBAuSazHps0RNOOzy7NnJiauZiWtpzd6jyLkef4Zlr6gL3rngOzpFKgPDHP8c2s4uNEykZgU4bhpkDeBQFBQBAQBAQBQUAQyFME9gpi64z/5yawvT9oRqcvhEdgNYUzRDBeZ2gdySEpn0lRy2O+4eUTSargWKviTdNWHhhOidSQSipoLd0JGwXFjs9mugddSYKpSanXRhNOL68Jru1CD44DPb4d2IyH4b1xTWqHN+1Nw+C7Gdh2bM5HE+1ep8YLJScICAKCgCAgCAgCgkCeIrBXEFtiHympuAlUbadPHTXLs3ZMSypJ81CmlQzlM4zRljH1yK5tr9mjR3ZZhmP+85iwTtlGl1E3JLoc9JOpocjIeXoeZdZ1tsyMTzJs5meP4ymnwPHjU+CxHgfFdhyvuXdsy/X0/TKO4HQaoxRfIoKAICAICAKCgCAgCOQ5AnsNsXUOeG4dyNwPLCEkAaUYehinkLrMFHoqAZJI6qkZIRR0e9vOI5HxDpnzyCSJsKdn2aSuNW/eUN48WIYSOz56YC9sbedtU01Uqe31GU/ZhxFNaDl9Pb7p1+p504eiV+4NaoY2ZcrBx6PPubY7SQUBQUAQEAQEAUFAEMhrBPYaYquvwrgBM0FIF+k8yJ6htjxizlC6YFmch5o6TVU1I9RsEV0xZXOvPVJd5JWRRNr+dKr1OJ4RQ06NtdbrCPpxyy0Jbbw9c6w1/3Sd15+eB2v1+IZIcwRDYk0PuhWyWgd98NyYN1NFBY+9EbzpK6fbMbIhA4EUEQT2QgQqo0rtbNgLT9w75QZ8IdYiEHprCsfMdyEkVfhs8NXK8OQ7NDK/PEFgryK2OkKCU3wpsI+RgZLAGbHkkvwOpZrRxkmloXxG21o82c5vTwJLkqmbslRnDHE0DNKQTN2vGTH4bggsv9GYs72aOZljztX0azQ8HZt443Nuwflp4uqNaeowAnX8MexUzfz1CNTH/whDe/U+MzhNyXcABC55V6kLFyv1xo4OcDId4BQW7FLqT+uU2h4ikItQ/tcNSr2e5jqtrjE6b+/cM0D8fq1Sl+LzMhUvcJhWkfd3K8XPKF8b69IPyXqry3YtLb9cpdRF+Fv5/sdK7Q5dn5Yei/2RRF/+nlI/W6nUaix1ziT/2mz+ltnGyqvblbrqfaU+qLQlLZ8uq1LqW0vMa2V1y/cvPQoCzUWgsLkdtLf2ziEvvxqdP/E3jqvO1wSWhJQWTP9EcMwiiC4j0dPHtHmyDCkyDjrQ7fUx2msCSQ2+TKKLmNd9mPY8tGIIpu2Xo3ltzSh4t7MydaxlGVuwxNbrY28wU+fp+BNAz/o8ORWvzkVrPS+O6s0fA1AtwvIB38TuFmV2qpJ2EATq8OPJV8x+1ALn9S5+DB9bEyhoYvb/hivVLfTNQsvfbcua2GEOza4fplTPosQG1WBlLXFeib1mPjp/IIKJFKTXe3GLUvNBTBeDmN02Kq67EMT2ORCXT3VV6gi8ksl7uF4kvwNKlTq0SzKNppeRZP3PI9Vj0XeG02j6QKGWJNCWRHpfWSGN+CHrrW5LE2/iSpJIObgzlhmEPs+mpmXf3wTeO/B3wnGn9MrcdxTnz7/lWs88xWvGzxMJ/12fKHXNUKX265S5n1w1ajCOldK9yjRmz1rSfEegFf5c8w+CSLTsCtepPhI0brQlnToFweN/LZr08Zi0jyTSvDSd5IEuNTWa5LKIpNP7NvaJrm2P/kgpE8Vr75cb0sm+DWk1Y5ue4+1NzpBbUxfuNdDeG9LMx+hpcot56TF4LiC5WnQeY/b8rHLK9zVl8r7XIFADdrAWVsDmSrLHqfwRbom+M80t2dj1GNuSlEztW7L+KwNAbNN0SCvtQs/aOql7GsUUVWu8a7UPiG1LyzzMyxKYo7q1bO+/gyWYBC6Z7KiPl/4Olux0xMnOjy3+DiI6e2u8bTDXFb9yX8W1yFb+C2JJYksZigt4Rh+T39Pvs7eZEUaWKzUCr1ylBCTzumGG1NJie9dypb47Qqlh6T6EuQ4CfX5PWOGYIoJAviGwVxJb57AXdrgLTjhNxWreABHtBoanCay+OAFCa0mvR/u8a2eJrm4ECmoJpmGQPqE1nYHrxkmmz1+9npiY9qYvTZrNZDwNS2btWNRIbMNR40SXOWpYwZF3aGbt6ZLUoiJIwplnmY5Z2+t024GkeyECtM6dB2tjU6VTEvNeN1hRZ+6ffY+PwnJMcjUe1sILcphL15C1liPyx/fMvpnHXgmi+BasZsXQP6V3Y/2nNxkL2WGwoGZDJjP96M8FkaHxqxB/o5OaQB7t4+qhe4DYcm4UWt4PaGGrH90v1mfxqJ2W7GyFTxtSSb8SENtUlaHyj9DPQ6vihbR+XolH+9nKOf2UOroJNynEw7pTnJzks5ft+LwRuHYYrP9LlVoONwFabm8ZCa+y4mx7yKwXvKHI9BnP3JtoCAItj8BeSWwJozPuxQ/dhcd+ScXqn8ah/inWJBEEj+Ln8aPDIs0PPdKr89TAsaP1WWIJr9deE0X2ZAgkm/osk8VaSEONPg/jJDmYN1ZcatpxTcoWtszk4u1tG6NjSSuPKHouOg30xMLCnkoNmgqFJMxEt5S3vQEBfhSOx0ehJYWftO5JSGeqMUguKUxzaWdaJb5nS2xpqbPENhkR/jce8/LR7wQQ2yObQEQTZ6XUfzwL42Eg77k+6iYhXuH5N+6Tg0WOj7vXZSCV/EZ6B+ST0gW/EP/YaPJNfT++R+L5kfjtSmGx3QyLLa8BZTL0ytN8FXHx0iseAefNRq8Un6/OWf7KbQKJvXeFUkGrv10kZWaU+T1I+jJrxzX+450Hz4HuJ80RkturhsI3+CN8neOmhzdOLSlBi639O23J/qUvQaC5CGT5J9/cYfKzvTN29r/ceZOudx33bs7Qt7ZqzopvA5LWYB46/NLXeqjThJENPXIap5meRRTlpJh+v1o3/hYnol6/HnXlEfuy9fE8yzC+1mMt8xSra7/BQu3BVExfSDXhNnrMswPdX6RcOYOvwLcgfmVFBIEWRID+o3/A4+dchASHwkVU//ehyWf7/mU8dh7TwlbGbMfOVo+WQUswj2vCTcQnWMBD32HKI2uUKrJ/+qbIf//GIPhZVviHipbYXBab0Yq9cn28fVNyh4OoBYn76Wke7S/BZ8USW+r1hbU1lWwAQbfE9tPA8MBmXHNei3uWG8LNe6ov4TM0IM3Ydk7VuMN4ZLWJEMAbsFT+0FY/WUpXmTneTc6n4Vvr3dMlU826rAfmcusopZjyZowflVT3CK/jho5PR7KVtYEbo1+syraV8VVuistN9iOIpiBgENiriS0hcMbPvSc6/+iDHCd2nqaXPls0pE+zR48AkuhqayeP2ZY/JlofGV1myjVbRIUloJ6Sp8yWRuL1pgX1dHdkm5DEejMYyyxJNVreXEyXfp1tb3TjfZFk++29E3AcfAwGfUdCe3kYdpSEfowvwcoYFLto7E38kNnHwVzg9Bn8oCYTktIGmgezlDFYaBO2EJGAkSA1RWgxW+kRuGzbW8IX1qcljhEIUoklmrUYj36gYWE5heRwKYhlKvli/8YYhHWtha4PHhGTkHFeQb/TpZ419hOkwUfjFbhW9Bd9F9fFyuY6m2ucktQEpQuITrrH0vXQtxEaSEbLWoBlFZgvquA0Uub5leR/fnJol7LDLCrof/0oyCmtrbxBmDbEuMBkakpCescnhtSSNE7bR6lsrcPBvrngi5jTOn0crNtW+Nkndtk87ufc6TZBss/XeptHuhU3id8fodS+gRscOwbT5fjbfA0YNEVyaUdshNg2BWVpkysC+KiJRMb1+0ZswXpSxvPoE6vZJWHBlwqODIHlAY9YQOE3sEdwfcutV2bJJJV1e9MiybvpLK5vaStJsZHG7YN1hjzH2xsCGzw2vZjebF/xvl1EQMAv60CQ2vLRSeYnRe0ZARKlJzYkP4P/4Yfsf14VH3+mIrY/XZn6sXGynh84oHFEBKvHH+gZWfrZ/hJEg5Y7PmK+CFbHbOSy99LHHeUCNoZIyiQkLOn0GLGAr1RyNvwsfXKWRIlEg24PlGM8IsMbDRKSsJC0zsHLCn1eSWytq8CEbkodgpsJKx+AcL8MojQEj6Dpqxl2U/jGQKuZPCWJngPizkfMt47E/iz4emhNOQDk6+ExsDDiGqQjxCSj/TG3Xx+c2hKZad4k/b9ZG190RmJ51ZDsIgnwJmnGirhf7FeBayrimG4ejGTwtOfqQQt10PXiT7CUv4ZrcRJuOvmZ4g3bBnwWSFrXg4zSV5nCyBDfXGzyqd5505Zpfvz7DH6WUvW1BE8b6ErCz2LwaUAqfc6zqS4aqfqUckEgHQL4aIowvi1QOB+W200gt9f4rBIZHfEAX2Ka0WpGCA1abklqPSLrFRuiizLjd4smgXxjssk+2dISVZO31NTU2Xe2NiSWrUzeHtvUlpMcU4LvbGF6Zo3J45FXBM55gy+HWQbPrEQ6HALF+AhwhbUV/hhzQQmFj3g744ecwlXjqWQQ9HaH6lfhR5XCPjhGULwug0V+nqq0OHIeqayqRfhxpY+gJYZM2YY/jLQmJpNyzI/jhqaSTNUvo+UoHBaMcWH5mJ6k7mSQibD8E6SYZIihtei7GJQtIKt2wVWwPFn+12viBNw+7p4IghrcDIGr2okziSXDTVkh8SExZqgvColF0Aq227Mqk9AGy412+vcFOHeSWgp9jFub1JqRlXpwFW66QFzpa3r5EFsaTz8GeWesVwpdLYJWTlOa+Z0ROmaiD/tZ5t/AdcPNDUGm1vz+5A2AXdxGQkpXiKbIC561ln9LJLBWeEPzCtwT+LfSF58BWnW5oDKTkGz2w2eTbfQL/TLtjzST0KI6NQne4XaMa0yhi8nXM9woUe+6D1snIgrHEhEEiAA+yiIWgYJD5lzrzp+8wXWjd+BXMmItsuYXEz+bmsx6RJS/op7FVtfz206Ln4nXQ4Ec2Nf3NFEQIJzxdszRYYBi8pasxnXMz7htb3qyP+ymjWkdbG8IsdFyCvD8kz61pUOpKNIBEeBq8JtHxk+MK8d/vNQcnwXiks0CqJtGxNvb3FcXmdylg5sWluh9zOP2Zba3xJSL1i5M8mPJOLSpiOMPcV+Wa0gjkqHRoUeztKJaYksLWVheBNEgsT0CJDSMHYloqvkF+6EVOpmPa3ix2m/XGtI1BASV8XCD8ndY+Ow3QdgNwS7KShYdIthHOM/H3g+vNqWM+JBuZT7j69JiTeIbnlu433TH3FyBbi5fGxC3XKfTt3WzYMmk8AYofB1MTfp3Rh+4a3n85oI3MsNxA0g/1znpm+paWkx5E0DhjQatrslcV1g/DjdBqfy9ebPGSBuUL+HzZm/mePw3XGOSWt5YHo3PKn2PrfCGjH/brLcbMfx4X0Ngs3FbsP00JeVNlXVVGYzPpoggkI8ICLENXRXnkFfudhdO2ujG3IfBLvEVYgXfIpqc4tgySFYZxmqUkA+7JZgKtMV/o2tK7LtdiGaOSWc94uwNZoZiY4qZgKG5psxSXqMXbG9bmDamtclHSGYHfhsOZQETgVGX9w6MwJsgblb4qLethIQoTOTsXFIRVEYOSGVBbG7UBDv2nk5ppf41CGtzBFxIW/JsH/SrDMoujEGh5S4XIZEmYeE3xDdhBQVfSylr8Fibi/qyCXmWshNUcHU9yVkun0XenFmSx7bXvJ9uBPOVGw4zNxQklp8lWmvpgkNrKa3oTRHeEKRzW6EVNBmx5Z8fyTBvROh+Qcs7/al5o0KXlLkg2ZRz+5trMgpz/sm+hrzaSASMcGGJbQ+Ms6dJLecT9C0fHHpqwXoRQSAfEMjx6y8fprzn5+CMnfsbd8Exq2C5fRRMdYjHJ803jGaQHoHVPNGzmnp5zXM5Rc9VQRNdXeeVhacPPX7J6W5DpJalhujalJpGgm2CeUt0E9vF2zvdjsa341fQdYCz204l7dAIvOVZmXiS9Ovjo97W+DHkZxtGMfhzc2RDKlIRW6PR+J2+tnylE/bPcbxh0qm2Sd3jsDRug8WrOUKrIv0srTBEVVCsO0MuxDbogsDH4bRe5qOQyP4RZNAKj6310JZlk9LSe/VQ46tK0hnc2EFHNUjxAeJ4NmIDrf3pbqioR/1UQh9pOy6fYNB6HRbuGnYIbugo/DsNE8mgP24l7nigvsclSGyXVyW6Ou3xwWUAQSBLBITYpgDKGfefl933TzsoVr3lXpDFb+pFZVYXZNT/7kOG683iwhqvwNfzynzW62l7x75PLotZRlKsJT4Oe4j/ZNtyW0p9bwytZzWtHn7wuT1uny/CoXKSpyHJ3oQA/RKDpIrB/blwJtuFWc3BioT0NwfHe+Be8xw7mdAye0qfxjUk4kFiHtT4EqxaJBq/ODBYmj7/EebAUE1BsXFh+XjcLswJ1tvoENQLb5VL/9x0QvzpT0mhPyajVXjGVVOYxTsXtdkdsYjRvzbBwhciytbHNltXhKALAhcRntUvi4m0gQq/4R5YaayaHJ7nP7IZj8J7FSPuLV5h+faQ1NZqkmhLbOmDne5G6+IlILZpLjB933kTxo8gXySptCKTDPOzxG9zumikE/qeW+F1DAsXjzI0F/2JmdK9hqS+qcJ5vg7CbuUx/A3TJ94ugLTlkgoCbY2AENs0V8DZ7yncV6uL3AVH/wWuCb/Et83guHnVI5L8xrWcUqcBC67t21plfcLqVYSPPVJrukzo1Bs2aN019fHhSWKDZfH2TqdxcMr6Kpy44BwoslciYH+Q7cnz8Ss3COCuUly41JrCz2wqa1aS32c9NZanasP+cpV0Yb/o+3j3J6l7pF+k9Y1MrZVY8xdYazlPbtHKrXbDYdgStZMfMVQbCRAJxudB7N6BBX4FSAvnawlLLhZb+gtzZb+1enK3OdtP8hm0XSkXTtnPMK2YXwRJs8LyQ3DzFOB5tipvU17Ha4aZDTBIaHnMz/h3PzRTpq85I1ukkyCx5UI2umgEiWyY7NIfObiYNF3fyermAWfr082bAubpl83oFbkuVEzWv5QJAi2FgBDbLJB0xs15zv3o5DGxyl3T8VD/PDTBfSp/piDkj3yzZls/i4wlriyjWlhYyG6sldbT17p44yGdCCimfdzRwGvo1bPcm4+vi0xhd+X0+zKeUY1nFyJ7MQL0x+OCEy7+IKHhlrG0/jF+5wiQLdYlE1qPfpXC/5A/aqUBNsEduVKFDQv2PQLWqttGBUsa52nVJIGxu0lx5TlfzRH+APPxbjrZhh9r+6ifPqSMuJCrJAtTxSgFy2DpvWxI4iKhXPrm42g+QieZZZ59Ms9IF/TR5CKmjbDMUdJFumA9PwP3LI/7q3JBkn3szfp8kmdxI2FvBEgCLx5kZsdvvJ+vVIqhv7jI6jyU7w8c2osEo11wzs9vNn6/jB98dt/Es+C1Zcgu+jfTAst0DVIr1pJvj4MpN2mw0TeC5bnmn8H8KJzfj/D3+8AK3FyBTDNCBD/zTVnIZ3qUd0GgZRFowtd2y06gvfTmjPon7onVhe6C4+6JqdrrHdf5IrhkkWGccVJpiCrPCmVko7oKGUtyWeWJIa440BmjQ3U2Y5lOmbfE13TGEoj1m2XetjIW3UghGEbPz2IFyTFQw7eayF6NAB8fkqxxH/snNxooaJn7cn+lGKd25gqlbsEPVTKhNZC7ZCUTGyrJ1g0H0QoLH58HNxMI16c77gTSzPHTxYxN1Z6W6PBuXFx1/t3hqVqY8ps/NlgxRBJ3bgquVE/fMn3t+M5KcQEQiVkyodU0uBDKWqdpJQvGKL0B82e4MQojJjA8F31kSWzp7sB2dJOgBTCVkCTduzxOaqnHrxgrtPr+1fuc2LJg+iHIDGUr9Pg4OpUMBtk8ATcozRUSJm5owUVm/4fzt7uYccr0E6elkq41P1pqIlYwzm8uPsbNnV9LtOf1p1Wf8hX8Xdpz5DEul9KuDTj/VMLPaT98tvrjZowkdoCXMsxXS1jhXwCptd8DJ+Ka0lp8+VBEWVmGGzZ87hh+jT7uvLkVEQTaGgEhtjleAWfcy/CeUl935x3/vZhTey3+li/EcZnPLfltaxktv4j0MTI6ZV1cfFUU2WgKZvtd6oCk2mbM2D4DJDfepSG5kSJYaHtMwbf6cVAXQksU93Yh0Zm1znx6+LjQElviQsLA0E0kRG+AQCXbZYo/luHYlrTUUOizR5cGK9QNC/387vokXLrnj6fvH7f2ZjsaLX/EgkK/3ZYitewvk6WYOiTxYeHj6Wig3BJe6pHYUubtwqN5zNfGtj0IJDqVhEktv0P47RKUSgxKIpNJuDFAOj1agFuC2HKR1vdAaDFcI8JKP1fexHAzA1p1uT0siT7xIAFrL8Jwdrz+B+FcjsbfaVAiOOCjf+4UyBsWEteBHnHlYkKSeoagu2RwsJXJM8JCBPjZSAqNNTKXcIEi8aV0AWP4jIcrCfO1Q3EDiBsKWpNJbrsOy+6zrjuTN0FgDyEgxLaJwDrjX+LP+1R34ZRbY7HqK7Al7/k47m+6834q+KthCSmz4V8QbSZBIf7brM9mWaab63foeI2RMmfrtHNCxcFKRzvodDBq+DUoIggYBF7CDx+ttfzB5CPJsNA6xBBUtLQwhFNYaDnSK8UDFQ94ea4op1tBOqHVlNbEXIQLoOxiLK7QD28CkU1fQWstH90y9mgmsX63dH+g9Wken9E0Q0hAUrl4pOv22mGJpNzFXG74oHELhkbjefL8eI0Zn5VC63AyIam95xNY0D0LPP0teW3C/sJ0c0gWosr2ST9OurSQ2KTz2bTE27YLpzbGcnijjLAej4MWzHA9yR5jHx8Fcver1UqRiGWzIUG4Hx4zzJaN3hGuD/qs8iYivPgwqB+8AQmWJ8szXBj9hHke3HAiKAznRkLLjSoYOixsid6E60BiS2IZFi4W/SFIJy34l+6jco71zP4Yjuyu5fGbLi42DV4Lzun64Xji87FZnHr/SrNjXbptm8PzlGNBoKURwMdSpDkIOGP/zYd2/we+eZNaeOzEmFt3FtwUzgTzHGz69Syv+AEybDQ4mkdWdREU7Ha+lrkytUSW7XU5do7gLXjZvngedBC+7Q6DaQnf6CKCQAgBxk392wZTeGwK69UoEJsbhrWsdTI4Dfp6fndEsCRznvE9SWz5OJXbujZXXgNpeNLDIZu+GGng3uXZaKbXoUW7KX7BtHwHLeGpRiGxHI8bkjdgpeSL1mYUqXEpiC0jUVhSeyBuSq4cmtziyhsgujykkkfWGOso3SrS6aVqb8u5kC6ZnAP/0s/2AoECIctFSNIZ65U+x+kId7o+uZVzNsInHS0hvBmxIcy+BdLImwpanRejnC8u0OLf6A9S/A3t4z0xYaQO3riwPUXfxCw3CwN5o8ifj1yFRJ4bqfDGiXIcvkOS+WHzRpA3Y3TjIRG+Z7nZGKYlXCD0wPImCOSIgBDbHAFLpQ6LK2jn7Lmo5+sKd95xY1UkeoRy8XKcCWClo1Hufe0EevFJLDL89vFNt14exDZSiF+qUvDkEtx2l6Gbiv2gh18VEUEgDQK0xPGHhtu/cvvLVBK0wKTSaa1yzvdlWM0op/Y2aXPf6Q+YLLST7ZePgPlYncJHrRkf2+JP1YbZosXKkgnTQ/w9nZ9rXKt5OVopSWqfBdGilZBhz1JdT5JFkia6KkzFV0lLulo09SxoqczGmp5r/9txc5IuHFeq/tJ9TlK1SVde0fgb31en7zsXb4I/ap9VLgBb6ZFIq8RrxIVxqeRA7yaG157xcMfiGFn14Mr49tncHS7VTUSqfklmGTGD1mAKsUy3yxwXWp43QCneGPCmlG4JVw7VTeVNEGh1BPC1LLInEHDGv7wQ/fL1EPt3l11wk1u74Tbl+fCxzOl0EH5dcBvs8qsNv67kvSSxBXx1Ma8SfFuIRZZwieSIAFdOU7h9Lu+Z2loYkog7XKUTrtantYnyBH7orcXZlKR/Jym1j7eDmow5ylcyIQng49oPQWz5SPwO3DdmsjTRl5NWS7oB0EIYfjycbJw9VUYiQ+JuiXkyi5odm36ZXHw1DC4I+KbJC5kLom3DeLXkhEjEmkJs74HNIEdDcZOnvQh/D/RnpjC1eZJrRkw4GFb1MUjTfR65yJEbN3AhJxfR8fNAlxq7bfPk7kod28OMke07CffDq+LuB/xM8UYoEy6MZ8ud0F7ZZsZ/Cs8yT+uT7aiiJwi0HAJCbFsOyww9FdYqJwQ3N0vodFiGdlItCDQNAf6g0ReyKT/wTRsxfSsS1vAWsOla2JiZ6XSCdZYQB8sy5Z/fAlKLH2PKhYPSkwjq0KL8OAg3hQuj2pLUcg606B3eDVZunAcllX+tqc3sE231WjvlTQWJtxVGQLBb5/JRfHBh4w58phnmjOScxC8oDIG1BfXtQcaDMDJcFn2RGbNWv3DTQbKai/Dvm8R28S48M4R19xk8qaHQHSOdldVoNX5fCbcGu5CRYQHP7p+Z1NpeOB63BqYbg4T/sqhI2toIhJhWaw8v4wkCgsCeQoDWm0zxTNONTevLLI/EJdNj0PxgHFvqHAgS8nlYiNMJH9/TchgULvi5d7kpuW5Y4+1Kb/zQ1J2PBxijYckKCiM65OJDa9uSOP8Z1i0KrWLcLrQERHEkziHZY3r+2PMRL62jfNyfL9aoGs/qx/Ooowm6Hco4kLwLQIqsEGsb5oxkKbhZAS280/+/vXMPtqu66/ha594bEvMoCe+kNCmvCSJN0to/lHbKKFNRGV9Mq1irrRX6kspQOvwBY6mjVGnHdOw4ahVbpkBHkTrFFpQSm5KEAoYEUNrSPAiER5KbG5Kbm9z32f6+59zN3dn3nL3OY59zk+zPmpycs/d6f9Y+93z32r/1Wy9Wd73StZIMuibXTYn85PnZ+qwFmU9ae7WjnvqYDK3OKifL0Ge5f9OTDZkxyLuCgkTtzcYmNquRL2CZoKS35a2mPvZ/2YYP2HdDnhayngAcm6t6pPq00E0WdSwgq0WIc90ggLDtBmXqgMAsELDflpZWQsdN1aKTeKV9fC75rkU66XBq6HmlZVCS9A9sUkjKm0Da1lF9kWY70+LSeWP/mhbdVDhs/fv5xbagysSHvArIxvGbVoJMDORzVm6kLraXPD/IZvOLu6r2g1plLtEg04fZDtp44wf2OD8O2jRD/ndNXxCOAwL6jqw/UB2jO3+mtQbpRuoUu+aSnj6SJcmGXvbcmiWVra2uVwn+5LbP68084F/3VHc7y/J4oXL1Xfu4mR60GlrxBNJqXeSDQC0Cx8Gf5lrN4hwEIDDbBOROqtkfuHinsNlueyP1q38fmZol1OxtZSW6idznbKZa3gMqHgRM7GoWSsJbwkGfP7OivRuGUNvuMwGSngmvlUc+gmXrq6BFY5pxlpB6eH9jO8BVc/J/JwnEpjf1NuaoV7c2bNhsNyz/Y3a4PzJzhS+urL25h8w1NEutazMOnzj32A06JIxjzwazbToTt5F3CHSSAMK2k3QpGwInMAG5fbrMHkcWIWiGWDbJ8UIbLaC599XpLYhN91aCFrfdY+YLsh/Uo9pOCAXVHQrWDKfZWdn86mbixhXVzTY06yxhvMYeOzfiMixUT9HizQlNrist5alAQTuCZQUtHNOWyzss/TMmVkNPIbQ73D12fWpTkTjInEYmHHLr9mmbsY1n7Z+2mzUFXaua3SVA4GQngLA92UeY/kEAAkECmtV63mY8ZVcsu8h4gwhllOiVwJefWM2QaWZULwkLmStI5MqdWl7uvX7lDHNPLXuNGkEzfxIv2v1NgkXJtDOcPCPI5lemCVpIdMeuqu/TZs0lJJQlmrLC0al4bZesxVqhIIGdNDUJpe92vB69x6EdH7hxGfF7xZXZlGeSi21GPRkkZB8zUbrdrrcdJmi1CUM66LrTxinaNjie8dXMqzZdkeeBeJZW/p7/cKl5VbDrYu2u6hbUX7dZ3N+3pxHq2yNTNsfyedztoGvkwNRdYZJzt9tBfcUigLAt1njTWwgECchO7/M7g8nqJpCN3/ttAUq3glbIK8xv4K9Z7JlBW41qsY1eu01YyMY2GSTEJFovX2wLf0y4xrNf8l+r3ankpkpiREJXLy3a0WK9n7P0mi2t59s2WUe9z79oM8f1Zlsru0ltr3oFUP5rTNDEmxGozR97i9nYWrz6p62Mbzk/7Okh2Y6HTQQ16mJNu13d/JNk7tqfb7/IOfk5VZC5h3baisMLdoOg8IyJdNkwx6Fs12AcJNKSphmyd1YYNyGXzKNz8Q2JZjyTcVeeXn83NZlxxOFLu6oLpnSj0GrQ90ft+KH1VUHXgjwgJINuHu6yfiWDrjHZj7/N0upGSaYycdANiwSqrrU4yOZWG4BcZa/4xuE3zqoupJS3j2ctrTwsxNtE/9Jpcc7833Uz9bzV12ud6LOX2qMhlI9l3YgppO3mq2f5HwL5E2jgpyD/SikRAhA4vgkkf0CbbWn8I9tsvmbSa+tUuXXStqbxY9t3psRDsjztFCW/mrJLrRe06OUiE+VaCa4V5LX8h+qxv8SDXnITtsFmzmQ6oF3e5DtUL+V7lwncZlwtadtg+QFVSC76qZ6Z/n/ti9Ourj78ZtsNaipPnELeAz5p4lYCTW6XZDYR2xHHaWbzXavtnzZG6SAb53ru3eLH+ek80ku1ylI6jXMyLuva0LhrAwPN1sq2Nd4gJF1fK8cSq9cvr/pITuaXxwCJZ90E6pqTSzN9rnXNKZ9uCOLvpGbhda3oBigtFuWzWsL62/uqNze6wVHQE4ekO7Xq2fz+l4nO116tX57+JqTFff3UxECgPQII2/b4kRsCJw2Bc+wHPuSqq5HOdmNVtBZxyWRAwX4zKy7A5Iy+XtBK8HhzCE3GybuCfuhlc6gZzwtM2NTbsatemReZGNHrgzZrutnE2oYDVQGiGaqfTswC1sufPC8zhmtNqIbC755TdYsm8aoZ4lpBAuKD9hh6nYn5q03oNBOusFm9rF3qmikrTpu8Hs43Lr9nvLodVG9WkJeLLTaGeg3aTUq7QTuOaSZYs69JV2VxuRJ6/3BJfBR+/4CNu542yGWYXIdl3Tz+ztnV2d5NdtOlWWPl+aNzw3W0k+I8+w5JZMfmEXFZmlWWffFv2qxybE4Rx/EOgU4R0G8CoQsEop3X3hSN7f3Czw58q1qb3VXfff5mNmjoAnuqmCagWSk9ItSPTDuPW6dLbPyTHvc/Z2JUrovaXZSmR/LxzmoSp40s4tKs1xK7lZeozRIGjfdoZkptiLHTHq+HNsXQoh8tVFppgrtZTxKyz2xk7DSLphuArCBTDNl5apYYh/pZpE7eOM3q9tt1q6cGulEjQGBWCOy/190/sMT9+8iVleqvm/8N99GF6y70F9y5vdn2MGPbLDHSQ+AEJtDsnvF5dlX2fmflZOe32EwC9GomhPx3NlNWvbTyJLGkgUU67Qj7RkSt2hcStUoj29fY/lXHhOIRkD13PZvu4tGgxycDgcD9/MnQRfoAAQhAAAIQgAAEIFAEAgjbIowyfYQABCAAAQhAAAIFIICwLcAg00UIQAACEIAABCBQBAII2yKMMn2EAAQgAAEIQAACBSCAsC3AINNFCEAAAhCAAAQgUAQCCNsijDJ9hAAEIAABCEAAAgUggLAtwCDTRQhAAAIQgAAEIFAEAgjbIowyfYQABCAAAQhAAAIFIICwLcAg00UIQAACEIAABCBQBAII2yKMMn2EAAQgAAEIQAACBSCAsC3AINNFCEAAAhCAAAQgUAQCCNsijDJ9hAAEIAABCEAAAgUggLAtwCDTRQhAAAIQgAAEIFAEAgjbIowyfYQABCAAAQhAAAIFIICwLcAg00UIQAACEIAABCBQBAII2yKMMn2EAAQgAAEIQAACBSCAsC3AINNFCEAAAhCAAAQgUAQCCNsijDJ9hAAEIAABCEAAAgUggLAtwCDTRQhAAAIQgAAEIFAEAgjbIowyfYQABCAAAQhAAAIFIICwLcAg00UIQAACEIAABCBQBAII2yKMMn2EAAQgAAEIQAACBSCAsC3AINNFCEAAAhCAAAQgUAQCCNsijDJ9hAAEIAABCEAAAgUggLAtwCDTRQhAAAIQgAAEIFAEAgjbIowyfYQABCAAAQhAAAIFIICwLcAg00UIQAACEIAABCBQBAII2yKMMn2EAAQgAAEIQAACBSCAsC3AINNFCEAAAhCAAAQgUAQCCNsijDJ9hAAEIAABCEAAAgUggLAtwCDTRQhAAAIQgAAEIFAEAgjbIowyfYQABCAAAQhAAAKzTeDQBud2fNq5wcc71hKEbcfQUjAEIAABCEAAAhCAQIXA8Hbn9t7loomDzu35Z+dGXuoIGIRtR7BSKAQgAAEIQAACEIDAGwT2fcNFUVQ5jKJJ5/rvfSMqzw8I2zxpUhYEIAABCEAAAhCAwLEEzPQgGtl1zLno6Dbnhp465lweBwjbPChSBgQgAAEIQAACEIDATALRuHP77595Xmf6dd5mb3MMCNscYVIUBCAAAQhAAAIQgECCwOvfddH4gcSJ6Y/R2F7nDn5/+kQOnxC2OUCkCAhAAAIQgAAEIACBFIHJIecOPJg6mToceMBO5Ddri7BN8eUQAhCAAAQgAAEIQCAHAiZao8nhzIKiicPODb+YmaaZSIRtM7RICwEIQAACEIAABCAQJjC+z8wM1ofTKcXwS85VHSY0lj4jFcI2Aw5REIAABCAAAQhAAAItELCFYRW3Xg1kraSLJhpIGU6CsA0zIgUEIAABCEAAAhCAQKMERna46PDmRlNX05XzsbNF2DaHvfXUkTN/F6kQjaVOcAgBCEAAAhCAAAROcAL997XQgZQtwsRYS0oXYdsC+paylCeOzMg3OTjjFCcgAAEIQAACEIDACUtg6GlX2Xyh3Q70lGdOCDZQJsK2AUi5JPFjtuwvFSYOpU5wCAEIQAACEIAABE5UAmXbjOHfcmr8nNFWCuptJRN5WiLw8oxcZYTtDCacgAAEIAABCEDgxCEg7wcj5q5r9CXzbrDNRaOvtd/2yVFXHtr2yejZ9zzhfO8Wf+k628mhsYCwbYxT+6nGJ19xPlWMLgJndzeOifMUGQ4hAAEIQAACEDiuCJjJq0TrqInYkd3V99HdQT+1LXXBFpL5nuiz0aQ8JUy48tbLXnU+2hK5nq2lyG1xc07Z4i95RCJqRkDYzkDSoRMrV77knn9Ke8otiWuIJo86P7LTubkXxKd4hwAEIAABCEAAArNPIDIT18NPOXf0xyZiTciOveKi1sxe8+jLUhf5pd6Vr6osMRsbltgdsIK32vHWku97wK9ev1EVMVWYB+4GyvD+tnLkS9+ZkfTo/844xQkIQAACEIAABCAwawS0BuiFW1z02j+66NAGF43smk1RWw/DaRZxhT0M/0wUjW8oP/2u+5UQYVsPVwfOl3z5WzOKPfqsncrHKfGMsjkBAQhAAAIQgAAEmiVw8HsuGteE6AkUoui3oq3vvgxh280xW3Tqf6ari3RXNLgpfZpjCEAAAhCAAAQgMDsESn2zU2+7tXo3jrBtF2IT+f3ZX5/py1b5Dz1ia8hGmiiJpBCAAAQgAAEIQKBDBN70Huf7Fneo8A4V6/1/+dUbnkTYdohvM8VGk6Z3D323mSykhQAEIAABCEAAAp0h0LPAuaXXO1+a05nycy812uZLb7pGxSJsc4fbYoGD623l4f+1mJlsEIAABCAAAQhAIEcCc5c7d851zvu0r9Ic68ijKO9e937eVf5t33ldxSFs84CaQxlRZA4r9t9t7jRycGycQ3soAgIQgAAEIACBghNYsMa5M95/PEMY8673ar963U/iRiJsYxLHwXtUHnNu353mJGH/cdAamgABCEAAAhCAQOEJLH6v84t/4bjE4H30Mb/6+99LNg5hm6TR5c8H3YKH01VGE7aHw2tfsl09tqejOIYABCAAAQhAAALdJ3DmNc4vWN39ejNqtOfct/vVj301nQRhmybSxePbD9/wuRE350fpKrUjmdv797bjR2UTjXQ0xxCAAAQgAAEIQKCLBEwuLv2o83NXdLHO+lXZhlf/0rNm0y21UiBsa1Hp0rnXJpeM3jV89Y0TvmeG7UEUlV008E2bvV1rs7fbutQiqoEABCAAAQhAAAI1CHjzkLDsT5yfc0aNyK6e2lSav+AP6tWIsK1HpkvnN46+s/++kV+9dtz37apVZWT7M0d7/s5mcL/i3PAPnYvYpawWJ85BAAIQgAAEINBhAr2LTNze4HzP/A5XVK94c+s1d+6v+wsfGq2XAmFbj0wXzz84fPnuvxr8+IeGonk/qFdtNPxjF+39J+d23+pc/9ecG3qiaoc7vo/NHepB4zwEIAABCEAAAvkSmHO2idtPmY/bru9O1u975/6yv3hd5l6/vfn2ltJaJfD85Iqh6wdv+9RfLrrjhrP8wAfqlVPxnHDkWef0SgTve5w5m0uc4SMEIAABCEAAAhDoEIFeM00YG+9Q4TOKHTYh/Wv+0v/eMSMmdaL3HZuiW5132c+3I2eLz+oHX8qOL4fy2wP2+qVbTCC/eePNzG9yLzO+m+0z09np0ON+u3Iw1b8J1+duOnzLK+f1vHz3qt7nLl/oh948nbj+J5/dvbDezaRjejlQfgBvsP5Q+aH4UPOCct9nAwjVHyo/lN8F6m+3f6H6g+0PtS/UwPqXbiXGy4dzRgjdr4X6l1F0JSqcP9C+QAXh8rMLCI5PkH+o/dnx2a0L/30Itz9UQ6h92fHh+kP5Q/GB9ocaEBi/0PUT+nqaO6RAA7Pjg80PlB5sfyB/8PclyC9QQYBPqP+h/gWaF/x9DY9fdv+C7cvObu3LDj4azEwQrn/6+jsSTZs3DEYL3cvlZfYHphpv+qj/feP39L9jszs/WWGphj70b98U+FVJlsDn/AhMj2V+ZVISBCAAAQhAAAIQONEJhBR1Rv+wsc2AQxQEIAABCEAAAhCAwIlDoNfMCP7cpsqzbW199my0PV7P1NalUH49zcoKgfwuUH8UyG/qPrN+m1zNjLfY7PhE+6ys6ytdtRz278v63Ez7lpX2nLWsZ8/yhf7IafNKI6f2RRM/VfLlPhdFZmRbO0RWQVYIRNvlEcgfiA89imm3/HbbrwHICuH2ZeXWg7RA+YH6A9nD5QcKCD08CF0/oa9HFLAlaLf+EN/s0Wl/fELDF25f4PoIdCA0PqH6Q/GBy8f+9ITaH4rP7mCwfYEGBq+vYP722t/+35dA/dnRwfEJfn+zh6fzf38C49N2+9u+fgMDEIgOXd/h71f2AIXKb4ufPfCPAg/9w3//pwENRoucXgqL/GDllfz+7HenvzIanTKS6vF0AVMRM06kMnCYM4Gk6ceWywK/+DnXTXEQgAAEIAABCEAgDwKTW9/9Be/KN+VRlsr4yviH7fWRSnHX9d3pruv76jFFe9fzIb/m0buOOVnjAFOEGlA4BQEIQAACEIAABCBQn4CJ2uX1YzsQ46OG6kPYdoA9RUIAAhCAAAQgAIGTnMCKbvbP9mNtqD6EbTdHhbogAAEIQAACEIDAyUFgRTe7Ya7DmLHtJnDqggAEIAABCEAAAkUgEO1+3zzr5xld7WvkELZdBU5lEIAABCAAAQhAoAgEBg6c22w3zVvBQZt1vc2Xes4zbw1/YfkPN1WGd7ZjQzhgihBmRAoIQAACEIAABCAAgZhAafQt8cfgu3eve1/6rFuwaLlf89jn/KpHX+hZs/FWP3fuW80d2B2W/0iwDCWI3NzomfeeGUqLsA0RIh4CEIAABCAAAQhAYJpA2TUibA+YU9M/9fMXrfCrN/yZv/ChY/bf9RevG+hZvfFmX5p/nrkTXlv2pfHpCup88uPBmeLsjRnqlMtpCEAAAhCAAAQgAAEI1CAwYCYHa9280//Gr3wgaG7gVz28z8q48YrH/2PS3rP94kbjQd0aTFCjwZyCAAQgAAEIQAACECgqAe+eM9OAdNhvu9n+tetd+mV/yX1D6cjQ8YFo8Rt5XnXLnrT0q+x1SiLfuJtcuDNxXPMjpgg1sXASAhCAAAQgAAEIQKAWAb9q4xM2K3uzxe2yXY8f12c/Z+lb/apNn29F1Kbr+PbklQ/63p4LTTv/rW37+6LVsce70if82x/qT6dNHzNjmybCMQQgAAEIQAACEIBAJgFbCKaFX3p1JPhLH91tBf/x1KvhOv4fZA/BL63eg88AAAAASUVORK5CYII="; //base64格式的图片
      alink.download = "可抽款式背景模板"; //图片名
      alink.click();
    },
    ChanceChange(e) {
      this.specialrow.Chance = (e / this.totalChance) * 100;
    },
    //选择不同的模板
    selectMould(index) {
      this.$confirm("更换模板将重置当前界面设置，保存后生效，是否继续?", "提示", {
        type: "warning",
      })
        .then(() => {
          this.interfaceObj = JSON.parse(JSON.stringify(this.mouldArr[index - 1]));
          this.changeLine();
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消修改",
          });
        });
    },
    changeStep(e) {
      if (this.isEdit || this.isDetail) {
        this.active = e;
        if (e === 3) {
          this.getUIConfig();
        }
      }
    },
    PrizeCountByDayInput(e) {
      let v=0;
      if(!e)
      {
        v=0-(this.specialrow.PrizeCountByDay||0);
      }else{
        v=e-(this.specialrow.PrizeCountByDay||0);
      }
      if(this.specialrow.PrizeRemainCountByDay == undefined){
        this.specialrow.PrizeRemainCountByDay =0;
      }
         this.specialrow.PrizeRemainCountByDay =
          v + this.specialrow.PrizeRemainCountByDay;   

          if(!e || this.specialrow.PrizeCountByDay ===0)
          {
            this.specialrow.PrizeCountByDay=undefined;
          }else{
            this.specialrow.PrizeCountByDay = e;
          }
    },
    async initMemberTypeList() {
      let res = await getMemberCardTypeList({
        MallID: this.$route.query.mallID,
      });
      if (res.d) {
        this.memberTypeList = res.d;
        this.memberTypeList.forEach((it) => (it.Code = parseInt(it.Code)));
        this.formData1.JoinMemberTypeList = res.d.map((m) => m.Code);
        this.formData1.DailyChanceList = res.d.map((m) => {
          return { CardTypeID: m.Code };
        });
      }
    },

    async getStock(id, type) {
      let res = await getStockCount({ PrizeType: type, RefID: id });
      if (res.d) {
        this.StockCount = res.d;
      }
    },
    getMemberTypeName(code) {
      let memberType = this.memberTypeList.find((it) => it.Code === code);
      if (memberType) {
        return memberType.Name;
      }
    },
    headerHandle(h, { column, $index }) {
      return h("el-button", {
        props: { type: "success" },
        domProps: {
          innerHTML: '<i class="el-icon-plus mg-r-5"></i>' + column.label,
        },
        on: {
          click: () => {
            if (this.formData.TimeList == null) this.formData.TimeList = [];
            this.formData.TimeList.push({
              BeginTime: "0:00",
              EndTime: "23:59",
            });
          },
        },
      });
    },
    delTime(row) {
      this.$confirm("确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          this.formData.TimeList.splice(row.index, 1);
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除",
          });
        });
    },
    formatImgUrl: formatImgUrl,
    setParentModeVal(value) {
      this.$emit("input", value);
    },
    changeLine(row) {
      let len = this.arr.length;
      //处理切割线的样式
      this.lineStyle = `transform: rotate(${360 / (len * 2)}deg);
                        transform-origin: center bottom;
                        -webkit-transform: rotate(${360 / (len * 2)}deg);
                        -webkit-transform-origin: center bottom;
                        background: ${this.interfaceObj.CuttingLineImg};
                        height: ${this.interfaceObj.CuttingLineLength}px;
                        `;
    },
    changePrizeImg(obj) {
      uploadSuccess(obj).then((res) => {
        var arr = this.prizeOriginArray.map((item) => {
          if (item.ID == obj.data.id) {
            item.Photo2 = res.path;
            item.Photo = res.path;
          }

          return item;
        });
        this.handleOriginData(arr);
      });
    },
    uploadSuccessImg(obj) {
      uploadSuccess(obj).then((res) => {
        this.interfaceObj[obj.data.name] = res.path;
        if (obj.data.name == "ThanksImg") {
          this.handleOriginData(this.prizeOriginArray);
        }
      });
    },
    //获取ui的配置
    getUIConfig() {
      this.uiLoading = true;
      getUIConfigByID({ id: this.formData.ID }).then((res) => {
        if (res.m == 1) {
          let data = res.d;
          for (let name in this.interfaceObj) {
            this.interfaceObj[name] = data[name] ? data[name] : this.interfaceObj[name];
          }
        }

        this.getPrizeList();
        this.uiLoading = false;
      });
    },
    init(arr1, arr2) {
      if (Array.isArray(arr2)) {
        var obj = arr2.length > 0 ? arr2[0] : {};
      } else {
        obj = arr2;
      }

      if (Array.isArray(arr2)) {
        var obj = arr2.length > 0 ? arr2[0] : {};
      } else {
        obj = arr2;
      }

      this.handlePrizeData(arr1, obj, {
        Name: "谢谢参与",
        Photo: this.interfaceObj.ThanksImg,
      });

      this.arrList = [...arr1];
    },

    editText(status) {
      this.editTextStyle = true;
      if (status == 2) {
        this.editTextStyleObj = JSON.parse(
          JSON.stringify(this.interfaceObj.JoinFontStyle)
        );
      } else {
        this.editTextStyleObj = JSON.parse(
          JSON.stringify(this.interfaceObj.ChanceFontStyle)
        );
      }
      this.editTextStatus = status;
    },
    saveEditText() {
      if (this.editTextStatus == 2) {
        this.interfaceObj.JoinFontStyle = JSON.parse(
          JSON.stringify(this.editTextStyleObj)
        );
      } else {
        this.interfaceObj.ChanceFontStyle = JSON.parse(
          JSON.stringify(this.editTextStyleObj)
        );
      }
      this.editTextStyle = false;
    },
    getPrizeList() {
      let lotteryID = this.formData.ID;
      getPrizeMultiApi({ lotteryID: lotteryID }).then((res) => {
        if (res.d) {
          this.handleOriginData(res.d);
        }
      });
    },
    handleOriginData(data) {
      let PrizeMultiImgList = [];
      //过滤出上架普通奖品的商品
      let arr1 = data.filter((item) => {
        let obj = {};
        obj.PrizeMultiID = item.ID;
        obj.PrizeImg = item.Photo2;
        obj.Name = item.Name;

        if (item.ShelfStatus == 2) {
          PrizeMultiImgList.push(obj);
        }

        return item.ShelfStatus == 2;
      });

      if (arr1.length == 0) {
        this.$message.error("请先上架奖品");
        return;
      }

      this.interfaceObj.PrizeMultiImgList = PrizeMultiImgList;

      this.prizeOriginArray = data.filter((item) => {
        return item.ShelfStatus == 2;
      });
      // 过滤出安慰奖
      let arr2 = data.filter((item) => {
        // item.Photo = formatImgUrl(item.Photo)
        return item.ShelfStatus == 2 && item.PrizeCategory == 2;
      });

      this.init(arr1, arr2);
    },
    transitionEnd() {
      this.$alert("动画结束").then(() => {
        this.mainStyle = `transform: rotate(${0}deg);
                        -webkit-transform: rotate(${0}deg)`;
      });
    },
    //计算转盘的角度
    handleData(arr) {
      //计算奖品旋转角度
      // arr = [{}, {}, {}, {}, {}, {}, {}, {}, {}, {}];
      //6:30deg 8: 20deg 10: 0
      let addDeg = arr.length < 8 ? 30 : arr.length < 10 ? 22.5 : 18;
      var everyDeg = 360 / arr.length;
      this.arr = arr.map((item, index) => {
        item.name = item.Name;
        item.style = `transform: rotate(${index * everyDeg + addDeg}deg); 
                        transform-origin: center bottom;
                        -webkit-transform: rotate(${index * everyDeg + addDeg}deg);
                        -webkit-transform-origin: center bottom;`;

        console.log(index * everyDeg);

        return item;
      });
    },
    //处理奖品生成转盘奖品
    handlePrizeData(prizeList, prize1Obj, prize2Obj) {
      let isPrize1 = Object.keys(prize1Obj).length ? true : false,
        allArray = [],
        len = 0;

      //确定用什么表盘
      if (prizeList.length > 0 && prizeList.length < 4) {
        len = 6;
      } else if (prizeList.length > 3 && prizeList.length < 7) {
        len = 8;
      } else {
        len = 10;
      }

      //处理切割线的样式
      this.lineStyle = `transform: rotate(${360 / (len * 2)}deg);
                        transform-origin: center bottom;
                        -webkit-transform: rotate(${360 / (len * 2)}deg);
                        -webkit-transform-origin: center bottom;
                        background: ${this.interfaceObj.CuttingLineImg};
                        `;

      //定义三个变量prizeArrObj：{ is: false, index: -1 }, prize1Switch: false, prize2Switch: false
      let prizeArrObj = { is: true, index: 0 },
        prize1Switch = true,
        prize2Switch = true,
        prize1Num = 0;

      for (let i = 0; i < len; i++) {
        if (prizeArrObj.is) {
          if (prizeArrObj.index > prizeList.length - 1) {
            //超过数组长度从头开始选
            prizeArrObj.index = 0;
          }

          allArray.push(prizeList[prizeArrObj.index]);

          //重置筛选变量
          prizeArrObj.is = false;
          prizeArrObj.index++;
        } else {
          prizeArrObj.is = true;

          //判断是否在添加数量之内
          if (prize1Num >= len - prizeList.length) {
            if (prizeArrObj.index > prizeList.length - 1) {
              //超过数组长度从头开始选
              prizeArrObj.index = 0;
            }
            allArray.push(prizeList[prizeArrObj.index]);
            prizeArrObj.index++;
          } else {
            if (prize1Switch && isPrize1) {
              //安慰奖
              allArray.push(prize1Obj);
              prize1Switch = !prize2Switch;
            } else if (prize2Switch) {
              //谢谢参与
              allArray.push(prize2Obj);
              prize1Switch = true;
              prize2Switch = isPrize1 ? false : true;
            }
          }

          prize1Num++;
        }
      }
      //绘制表盘
      this.handleData(JSON.parse(JSON.stringify(allArray)));
    },
    next() {
      if (++this.active > 2) this.active = 3;
    },
    back() {
      if (--this.active < 1) this.active = 0;
    },
    printFn(value) {
      const precision = 14;
      return Number(math.format(value, precision));
    },
    addNum(num1, num2) {
      var sq1, sq2, m;
      try {
        sq1 = num1.toString().split(".")[1].length;
      } catch (e) {
        sq1 = 0;
      }
      try {
        sq2 = num2.toString().split(".")[1].length;
      } catch (e) {
        sq2 = 0;
      }
      m = Math.pow(10, Math.max(sq1, sq2));
      return (num1 * m + num2 * m) / m;
    },
    async prizeShelfOnOp(data) {
      if (!data.ID || data.ID <= 0) {
        this.$message.warning("请先编辑奖品信息");
        return;
      }
      let res = await prizeShelfOn({ ID: data.ID, lotteryID: data.LotteryID });
      if (res.m == 1) {
        this.$message.success("上架成功");
        this.getPrizeMulti(data.LotteryID);
      } else {
        this.$message.error(res.e);
      }
    },
    async prizeShelfDel(data){
        let res = await delDraftPrizeMulti({ ID: data.ID, lotteryID: data.LotteryID });
        if (res.m == 1) {
          this.$message.success("删除成功");
          this.getPrizeMulti(data.LotteryID);
      } else {
         this.$message.error(res.e);
      }
    },
    async prizeShelfOffOp(data) {
      let res = await prizeShelfOff({ ID: data.ID, lotteryID: data.LotteryID });
      if (res.m == 1) {
        this.$message.success("下架成功");
        this.getPrizeMulti(data.LotteryID);
      } else {
        this.$message.error(res.e);
      }
    },
    async saveChangePrizeCount() {
      let res = await adjustPrizeCount(this.prizeCountFormData);
      if (res.m == 1) {
        
        this.$message.success("更新成功");
        this.dialogPrizeCountVisible = false;
        this.getPrizeMulti(this.prizeCountFormData.LotteryID);
      } else {
        this.$message.error(res.e);
      }
    },
    changePrizeCount(row) {
      if (!row.ID || row.ID <= 0) {
        this.$message.warning("请先编辑奖品信息");
        return;
      }
      this.prizeCountFormData = _.cloneDeep(row);
      this.dialogPrizeCountVisible = true;
      this.prizeCountFormData.LotteryID = row.LotteryID;
      this.getStock(row.RefID, row.PrizeType);
    },

    allSave() {
      this.editUIConfig();
    },
    prev() {
      this.back();
    },

    saveSpecialRow() {
      this.specialrow.LotteryID = this.formData.ID;
      this.specialrow.lotteryType = 6;
      if (!this.specialrow.Photo || this.specialrow.Photo == "") {
        this.$message.warning("请上传奖品图");
        return;
      }
      if(this.specialrow.IsEnableAdvancedSetting)
      {
         if((!this.specialrow.PrizeCountByDay || this.specialrow.PrizeCountByDay === 0) && 
          (!this.specialrow.WinCountLimitByUser || this.specialrow.WinCountLimitByUser === 0 ) && 
         (!this.specialrow.PrizeLimitCount || this.specialrow.PrizeLimitCount === 0 )
         )
         {
           this.$message.warning("奖品高级设置尚未配置！");
          return;
         }
      }
      this.$refs.specialForm.validate((val) => {
        if (val) {
          this.addPrizeMulti();
        }
      });
    },
    async addPrizeMulti() {
      if (!this.specialrow.PrizeLimitType) {
        this.specialrow.PrizeLimitType = 0;
      }
      if(!this.specialrow.IsEnableAdvancedSetting)
      {
        this.specialrow.PrizeCountByDay=undefined;
        this.specialrow.PrizeRemainCountByDay=0;
        this.specialrow.WinCountLimitByUser="";
        this.specialrow.PrizeLimitCount="";
        this.specialrow.PrizeLimitType=0;
      }
      let res = await addPrizeMulti(this.specialrow);
      if (res.m == 1) {
        this.dspecial = false;
        this.getPrizeMulti(this.specialrow.LotteryID);
      } else {
        this.$message.error(res.e);
        return;
      }
    },    
    async addPrizeMultiDraft(data) {
      var data1 ={
        PrizeDraftList :data
      }
      let res = await addPrizeMultiDraft(data1);
      if (res.m == 1) {
        this.dspecial = false;
        this.getPrizeMulti(this.formData.ID);
      } else {
        this.$message.error(res.e);
        return;
      }
    },
    async getPrizeMulti(lotteryID) {
      let res = await getPrizeMultiApi({ lotteryID: lotteryID });
      let totalPrizeCount = 0;
      if (res.d) {
        res.d.forEach((d) => {
          if (d.IsEnableAdvancedSetting === false || d.PrizeLimitType === 0) {
            d.PrizeLimitType = null;
          }
          if (d.ShelfStatus == 2) {
            totalPrizeCount = totalPrizeCount + d.TotalPrizeCount;
          }
        });
        this.specialTable = res.d;
        this.totalPrizeCount = totalPrizeCount;
      }
    },

    editSpecialPrize(e, index) {
      let row = _.cloneDeep(e);
      this.specialrow = [];
      this.formPrize.img = "";
      
      if (row.Photo) {
        let file = parseFilePath(row.Photo);
        this.formPrize.img = `${file.prev}`;
      }
      this.rowIndex = index;
      this.specialrow = row;
      this.specialrow = Object.assign({}, this.specialrow);
      this.dspecial = true;
      this.getStock(row.RefID, row.PrizeType);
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
      let res = await getXBoxByID({ id: id });
      if (res.d.Photo) {
        let xboxPhoto = parseFilePath(res.d.Photo);
        this.form.photo = `${xboxPhoto.prev}`;
      }
      if (res.d.WeixinRelay.Photo) {
        let file = parseFilePath(res.d.WeixinRelay.Photo);
        this.form.img = `${file.prev}`;
      }
      this.refID = res.d.RefID;
      res.d.DateTime = [res.d.StartTime, res.d.EndTime];
      this.formData = res.d;
      this.formData.ID = id;
      this.formData.DayOfWeekList = res.d.DayOfWeekList
        ? res.d.DayOfWeekList
        : [1, 2, 3, 4, 5, 6, 7];
      if (this.formData.Price == null) {
        this.formData.Price = undefined;
      }
    },
    async getRuleConfigByID(id) {
      let res = await getRuleConfigByID({ id: id });
      if (res.d != null && res.d.ID > 0) {
        this.formData1 = res.d;
        this.isDrawRecord = res.d.IsDrawRecord;
        this.IsEnableChanceLimitBonus = res.d.IsEnableChanceLimitBonus;
        this.formData1.JoinMemberTypeList = res.d.JoinMemberTypeList
          ? res.d.JoinMemberTypeList
          : [];
          
        this.formData3.IsOpenJoinThreshold = res.d.IsOpenJoinThreshold
        this.formData3.ThresholdType = res.d.ThresholdType
        this.formData3.ThresholdFirstID = res.d.ThresholdFirstID
        this.formData3.ThresholdSecondID = res.d.ThresholdSecondID
        this.formData3.IsOpenAddWeComContacts = res.d.IsOpenAddWeComContacts
        this.formData3.WeComContactsSendChance = res.d.WeComContactsSendChance
        this.formData3.WeComContactsConfig = res.d.WeComContactsConfig
        this.formData3.WeComContactsQrCode = res.d.WeComContactsQrCode
        this.formData3.IsOpenAddWeComCrowd = res.d.IsOpenAddWeComCrowd
        this.formData3.WeComCrowdSendChance = res.d.WeComCrowdSendChance
        this.formData3.WeComCrowdConfig = res.d.WeComCrowdConfig
        this.formData3.WeComCrowdQrCode = res.d.WeComCrowdQrCode

        let dailyChances = this.memberTypeList.map((m) => {
          return { CardTypeID: m.Code };
        });
        if (res.d.DailyChanceList !== null && res.d.DailyChanceList !== []) {
          dailyChances.forEach((it) => {
            let item = res.d.DailyChanceList.find((m) => m.CardTypeID === it.CardTypeID);
            if (item) {
              it.ChanceCountInit = item.ChanceCountInit;
              it.FreeCountByDay = item.FreeCountByDay;
            }
          });
        }
        this.formData1.DailyChanceList = dailyChances;
      }
      this.formData1.LotteryID = id;
    },
    async getUIConfigByID(id) {
      let res = await getUIConfigByID({ id: id });
      if (res.d != null && res.d.ID > 0) {
        this.formData1 = res.d;
      }
      this.formData1.LotteryID = id;
    },

    save() {
      if (this.active == 0) {
        this.$refs.Form1.validate((val) => {
          if (val) {
            this.formData.StartTime = this.formData.DateTime[0];
            this.formData.EndTime = this.formData.DateTime[1];
            if (
              this.formData.ActionTime < this.formData.StartTime ||
              this.formData.ActionTime > this.formData.EndTime
            ) {
              this.$message.error("开售时间须在活动时间范围内。");
              return;
            }
            if (this.formData.ID > 0) {
              this.modifyBaseXBox();
            } else {
              this.addXBox();
            }
          }
        });
      } else if (this.active == 2) {
        this.$refs.Form2.validate((val) => {
          if (val) {
            this.editRuleConfig();
          }
        });
      } else if (this.active == 1) {
        if (this.specialTable.length > 0) {
          this.modifyPrizeXBox();
        } else {
          this.$message.warning("请添加奖品");
        }
      }
    },
    async addXBox() {
      let res = await addXBox(this.formData);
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
    async modifyBaseXBox() {
      let res = await modifyBaseXBox(this.formData);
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
      //this.formData.PrizeMultiParamList = this.specialTable
      this.formData1.LotteryID = this.formData.ID;
      this.formData1.ID = 0;
      this.formData1.LotteryType = 6;
      if (this.formData.Price) {
        this.formData1.Price = this.formData.Price;
      } else {
        this.formData1.Price = null;
      }
      if (this.formData1.IsEnableChanceLimitBonus == false) {
        //设置兑换上限关闭
        this.formData1.GetChanceCountLimitBonus = 0;
      } else {
        if (!this.formData1.GetChanceCountLimitBonus) {
          this.$message.error("兑换上限机会次数必填");
          return;
        }
      }
      if(this.formData1.IsOpenCustomizeTips){
         if(this.formData1.CustomizeTips == ''){
            this.$message.error("请输入设置C端兑换弹窗自定义文案");
            return;
         }
      }
      
      //企微
      if(this.$refs['qwForm'] == undefined){
        this.formData1.IsOpenJoinThreshold = false
         // 未打开参与门槛限制
        this.formData1.ThresholdType = 0
        this.formData1.ThresholdFirstID = ''
        this.formData1.ThresholdSecondID = ''
        this.formData1.IsOpenAddWeComContacts = false
        this.formData1.WeComContactsSendChance = 1
        this.formData1.WeComContactsConfig = ''
        this.formData1.WeComContactsQrCode = ''
        this.formData1.IsOpenAddWeComCrowd = false
        this.formData1.WeComCrowdSendChance = 1
        this.formData1.WeComCrowdConfig = ''
        this.formData1.WeComCrowdQrCode = ''
      }else{        
      var wecomData = this.$refs['qwForm'].getData()
      this.formData1.IsOpenJoinThreshold = wecomData.IsOpenJoinThreshold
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
        this.formData1.ThresholdType = wecomData.ThresholdType
        this.formData1.ThresholdFirstID = wecomData.ThresholdFirstID
        this.formData1.ThresholdSecondID = wecomData.ThresholdSecondID
      } else {
        // 未打开参与门槛限制
        this.formData1.ThresholdType = 0
        this.formData1.ThresholdFirstID = ''
        this.formData1.ThresholdSecondID = ''
      }
      if (wecomData.IsOpenAddWeComContacts) {
          if (wecomData.WeComContactsSendChance == '' || wecomData.WeComContactsSendChance == 0) {
            this.$message.error('请配置机会加赠企微客户联系人赠送机会次数')
            return
          }
          if (wecomData.WeComContactsConfig == '' || wecomData.WeComContactsConfig == 0) {
            this.$message.error('请配置机会加赠的企微客户联系人')
            return
          }
          if (wecomData.WeComContactsQrCode == '' || wecomData.WeComContactsQrCode == 0) {
            this.$message.error('请配置机会加赠的联系人企微二维码')
            return
          }          
        this.formData1.IsOpenAddWeComContacts = wecomData.IsOpenAddWeComContacts
        this.formData1.WeComContactsSendChance = wecomData.WeComContactsSendChance
        this.formData1.WeComContactsConfig = wecomData.WeComContactsConfig
        this.formData1.WeComContactsQrCode = wecomData.WeComContactsQrCode
        }else{
        this.formData1.IsOpenAddWeComContacts = false
        this.formData1.WeComContactsSendChance = 1
        this.formData1.WeComContactsConfig = ''
        this.formData1.WeComContactsQrCode = ''
      }
      
        if (wecomData.IsOpenAddWeComCrowd) {
          if (wecomData.WeComCrowdSendChance == '' || wecomData.WeComCrowdSendChance == 0) {
            this.$message.error('请配置机会加赠企微群赠送机会次数')
            return
          }
          if (wecomData.WeComCrowdConfig == '' || wecomData.WeComCrowdConfig == 0) {
            this.$message.error('请配置机会加赠的企微群')
            return
          }
          if (wecomData.WeComCrowdQrCode == '' || wecomData.WeComCrowdQrCode == 0) {
            this.$message.error('请配置机会加赠的企微群二维码')
            return
          }
          
        this.formData1.IsOpenAddWeComCrowd = wecomData.IsOpenAddWeComCrowd
        this.formData1.WeComCrowdSendChance = wecomData.WeComCrowdSendChance
        this.formData1.WeComCrowdConfig = wecomData.WeComCrowdConfig
        this.formData1.WeComCrowdQrCode = wecomData.WeComCrowdQrCode
        }else{
        this.formData1.IsOpenAddWeComCrowd = false
        this.formData1.WeComCrowdSendChance = 1
        this.formData1.WeComCrowdConfig = ''
        this.formData1.WeComCrowdQrCode = ''
        }
      }
      let res = await editRuleConfig(this.formData1);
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
    async modifyPrizeXBox() {
      let lotteryID = this.formData.ID;
      let resExists = await existsShelfOnPrize({ LotteryID: lotteryID });
      if (resExists.m != 1) {
        this.$message.error(resExists.e);
        return;
      }

      let res = await modifyPrizeXBox(this.formData);
      if (res.m != 1) {
        this.$message.error(res.e);
        return;
      } else {
        if (!this.isEdit) {
          this.next();
        } else {
          this.$message.success("保存成功");
        }
        this.getUIConfig();
      }
    },
    async editUIConfig() {
      this.formData2.LotteryID = this.formData.ID;
      this.formData2 = {
        ...this.formData2,
        ...this.interfaceObj,
      };
      let res = await editUIConfig(this.formData2);
      if (res.m != 1) {
        this.$message.error(res.e);
        return;
      } else {
        this.$message.success("保存成功");
      }
    },
    async handleAvatarXbox(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 });
        let prev = formatImgUrl(res.path, 200, 200);
        this.form.photo = `${prev}`;
        this.formData.Photo = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleRemoveXbox() {
      this.form.photo = ``;
      this.formData.Photo = ``;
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
        this.specialrow.Photo = `${res.path}`;
         
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    rowSelected(e) {
      e.ShelfStatus = 1;
      e.PrizeCategory = this.addPrizeCategory;
      var prizeMuList = [];
      debugger
      for(var i =0;i<e.length;i++){
        var prizeModel={}
        prizeModel = e[i]         
        prizeModel.PrizeCategory = this.addPrizeCategory;
        prizeModel.MallID = this.$route.query.mallID
        prizeModel.LotteryID = this.formData.ID
        prizeModel.LotteryType = 6
        if(prizeModel.PrizeType == 3){
           // 券 需要判断是否存在
           debugger
           var isCanAdd = true
          for(var j=0;j<this.specialTable.length;j++){
            var specialItem = this.specialTable[j];
            if(specialItem.PrizeType == prizeModel.PrizeType && specialItem.RefID == prizeModel.RefID){
              isCanAdd = false
            }
          }
          if(isCanAdd){
          prizeMuList.push(prizeModel)
          }
        }else{
        prizeMuList.push(prizeModel);
        }
      }
      if(prizeMuList.length > 0){
        this.addPrizeMultiDraft(prizeMuList)
      }else{
        this.$message({ message: "请选择新增奖项", type: "warning" });
        return;
      }

      // for(var i=0;i<e.length;i++){
      //    e[i].PrizeCategory = this.addPrizeCategory;
      //    this.specialTable.push(e[i])
      //    console.log("P:"+JSON.stringify(e[i]))
      // }
    },
    selectPrize(e) {
      if (!this.addPrizeCategory || this.addPrizeCategory === null) {
        this.$message({ message: "请选择奖品款式", type: "warning" });
      } else this.$refs.prizeRef.showDialog();
    },
    DayOfWeekHandle() {},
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
.wd-230{
  width: 230px !important;
}
</style>
