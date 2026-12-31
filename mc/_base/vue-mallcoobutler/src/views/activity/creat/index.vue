<template>
  <div class="bg"></div>
  <div class="pg">
    <div class="list-item">
      <nut-form :model-value="formData" ref="formDataForm">
        <nut-form-item prop="Name" required :rules="[{ required: true, message: '请输入活动名称' }]">
          <template v-slot:label><span class="label-tit">活动名称</span></template>
          <nut-input placeholder="请输入活动名称" :disabled="isCheck" v-model="formData.Name" max-length="50" input-align="right" :border="false" />
        </nut-form-item>
        <nut-form-item label-width="95" prop="CategoryID" required :rules="[{ required: true, message: '请选择活动分类' }]">
          <template v-slot:label><span class="label-tit">选择活动分类</span></template>
          <div class="body-rig" :class="formData.data.cateName ? '' : 'empty'" @click="!isCheck ? (cateInfo.visible = true) : ''">
            {{ !formData.data.cateName ? '请选择活动分类' : formData.data.cateName }}
            <RectRight color="#c0c4cc" size="10" />
          </div>
        </nut-form-item>
        <div class="label-tit mar">活动时间</div>
        <div>
          <nut-form-item label-width="95" prop="StartTime" required :rules="[{ required: true, message: '请选择活动开始时间' }]">
            <template v-slot:label><span class="label-tit item-clr">活动开始时间</span></template>
            <div class="body-rig" :class="formData.StartTime ? '' : 'empty'" @click="handleShowDateTimePicker('StartTime', false, formData.StartTime)">
              {{ formData.StartTime ? formData.StartTime : '请选择活动开始时间' }}
              <RectRight color="#c0c4cc" size="10" />
            </div>
          </nut-form-item>
        </div>
        <nut-form-item label-width="95" prop="EndTime" required :rules="[{ required: true, message: '请选择活动结束时间' }]">
          <template v-slot:label><span class="label-tit item-clr">活动结束时间</span></template>
          <div class="body-rig" :class="formData.EndTime ? '' : 'empty'" @click="handleShowDateTimePicker('EndTime', false, formData.EndTime)">
            {{ formData.EndTime ? formData.EndTime : '请选择活动结束时间' }}
            <RectRight color="#c0c4cc" size="10" />
          </div>
        </nut-form-item>
        <div>
          <nut-form-item>
            <template v-slot:label>
              <div class="label-tit">活动展示时间</div>
            </template>
            <div class="body-rig">
              <nut-switch v-model="formData.data.openedShowTime" :disable="isCheck" />
            </div>
          </nut-form-item>
        </div>
        <template v-if="formData.data.openedShowTime">
          <div>
            <nut-form-item label-width="125" prop="ShowStartTime" required :rules="[{ required: true, message: '请选择活动展示开始时间' }]">
              <template v-slot:label><span class="label-tit item-clr">活动展示开始时间</span></template>
              <div class="body-rig" :class="formData.ShowStartTime ? '' : 'empty'" @click="handleShowDateTimePicker('ShowStartTime', false, formData.ShowStartTime)">
                {{ formData.ShowStartTime ? formData.ShowStartTime : '请选择活动展示开始时间' }}
                <RectRight color="#c0c4cc" size="10" />
              </div>
            </nut-form-item>
          </div>
          <nut-form-item label-width="125" prop="ShowEndTime" required :rules="[{ required: true, message: '请选择活动展示结束时间' }]">
            <template v-slot:label><span class="label-tit item-clr">活动展示结束时间</span></template>
            <div class="body-rig" :class="formData.ShowEndTime ? '' : 'empty'" @click="handleShowDateTimePicker('ShowEndTime', false, formData.ShowEndTime)">
              {{ formData.ShowEndTime ? formData.ShowEndTime : '请选择活动展示结束时间' }}
              <RectRight color="#c0c4cc" size="10" />
            </div>
          </nut-form-item>
        </template>
        <nut-form-item>
          <template v-slot:label>
            <div class="label-tit">权重</div>
          </template>
          <nut-input placeholder="请输入权重" type="number" :disabled="isCheck" max-length="5" v-model="formData.Rank" input-align="right" :border="false" />
        </nut-form-item>
        <nut-form-item label-width="180" prop="Photo" error-message-align="right" required :rules="[{ required: true, message: '请选择图片' }]">
          <template v-slot:label
            ><span class="label-tit">
              活动头图
              <div class="tips">图片上传建议尺寸： 750px * 340px ，大小在4M以内。图片格式：PNG、JPG、GIF、JPEG</div>
            </span></template
          >
          <div class="body-rig empty" :class="!formData.Photo ? 'center' : ''">
            <nut-uploader
              :disabled="isCheck"
              :before-xhr-upload="($event, $option) => handleSuccessFiles($event, $option, 1)"
              :before-upload="$event => hanldeBeforeFiles($event, 1)"
              v-model:file-list="formData.data.photoList"
              ref="uploadRef"
            >
              <nut-row type="flex" align="center" justify="end">
                <span v-if="!formData.Photo">请选择图片</span>
                <div class="upload-lay" v-if="formData.Photo">
                  <nut-image class="upload-lay-img" :src="formData.data.photo" width="82" height="82" fit="cover" round style="border-radius: 10px" />
                  <CircleClose class="upload-lay-del" v-if="!isCheck" color="#00000066" size="10" @click="uploadDel(1)" />
                </div>
                <RectRight color="#c0c4cc" size="10" />
              </nut-row>
            </nut-uploader>
          </div>
        </nut-form-item>
        <nut-form-item prop="Article" required :rules="[{ required: true, message: '请完善活动详情' }]">
          <template v-slot:label><span class="label-tit">活动详情</span></template>
          <div class="body-rig" :class="formData.Article ? '' : 'empty'" @click="showEditor = true">
            {{ !formData.Article ? '请完善活动详情' : '已填写' }}
            <RectRight color="#c0c4cc" size="10" />
          </div>
        </nut-form-item>
        <div class="label-tit mar"><span class="required">*</span>活动规则</div>
        <nut-form-item label="" label-width="0" prop="Pact" error-message-align="center" required :rules="[{ required: true, message: '请填写活动规则' }]">
          <nut-textarea :disabled="isCheck" class="textarea-bg" v-model="formData.Pact" :rows="5" max-length="500" limit-show autosize placeholder="请填写活动规则，限500字内" />
        </nut-form-item>
        <div>
          <nut-form-item>
            <template v-slot:label>
              <div class="label-tit">活动需要报名</div>
            </template>
            <div class="body-rig">
              <nut-switch v-model="formData.IsNeedSign" :disable="isCheck || isEdit" />
            </div>
          </nut-form-item>
        </div>
        <template v-if="formData.IsNeedSign">
          <div class="label-tit mar">
            报名时间
            <div class="tips wdt">报名开始后，不能更换入场券或调整是否审核开关</div>
          </div>
          <div>
            <nut-form-item prop="SignStartTime" label-width="95" required :rules="[{ required: true, message: '请选择报名开始时间' }]">
              <template v-slot:label><span class="label-tit item-clr">报名开始时间</span></template>
              <div class="body-rig" :class="formData.SignStartTime ? '' : 'empty'" @click="handleShowDateTimePicker('SignStartTime', false, formData.SignStartTime)">
                {{ formData.SignStartTime ? formData.SignStartTime : '请选择报名开始时间' }}
                <RectRight color="#c0c4cc" size="10" />
              </div>
            </nut-form-item>
          </div>
          <nut-form-item prop="SignEndTime" label-width="95" required :rules="[{ required: true, message: '请选择报名结束时间' }]">
            <template v-slot:label><span class="label-tit item-clr">报名结束时间</span></template>
            <div class="body-rig" :class="formData.SignEndTime ? '' : 'empty'" @click="handleShowDateTimePicker('SignEndTime', false, formData.SignEndTime)">
              {{ formData.SignEndTime ? formData.SignEndTime : '请选择报名结束时间' }}
              <RectRight color="#c0c4cc" size="10" />
            </div>
          </nut-form-item>
          <div>
            <nut-form-item prop="SessionType" required :rules="[{ required: true, message: '请选择场次类型' }]">
              <template v-slot:label><span class="label-tit">场次类型</span></template>
              <div class="body-rig" :class="formData.SessionType ? '' : 'empty'" @click="!isCheck && !isEdit ? (showSessionType = true) : ''">
                {{ formData.SessionType ? formData.data.sessionTypeStr : '请选择场次类型' }}
                <RectRight color="#c0c4cc" size="10" />
              </div>
            </nut-form-item>
          </div>
          <template v-if="formData.SessionType == 1">
            <div>
              <nut-form-item prop="data.singleSession.SessionDate" required :rules="[{ required: true, message: '请选择场次日期' }]">
                <template v-slot:label><span class="label-tit item-clr">单场次日期</span></template>
                <div class="body-rig" :class="formData.data.singleSession.SessionDate ? '' : 'empty'" @click="!isEdit ? handleShowDatePicker('singleSession', formData.data.singleSession.SessionDate) : ''">
                  {{ formData.data.singleSession.SessionDate ? formData.data.singleSession.SessionDate : '请选择场次日期' }}
                  <RectRight color="#c0c4cc" size="10" />
                </div>
              </nut-form-item>
            </div>
            <nut-row type="flex" align="center" justify="space-between">
              <div>
                <nut-form-item label-width="0" label=" " prop="data.singleSession.SessionStartTime" required :rules="[{ required: true, message: '选择场次开始时间' }]">
                  <div class="session-bg" :class="formData.data.singleSession.SessionStartTime ? 'cur' : ''" @click="!isEdit ? handleShowTimePicker('singleSession', 'SessionStartTime', formData.data.singleSession.SessionStartTime) : ''">
                    {{ formData.data.singleSession.SessionStartTime ? `场次开始：${formData.data.singleSession.SessionStartTime}` : '选择场次开始时间' }}
                  </div>
                </nut-form-item>
              </div>
              <div class="label-tit">-</div>
              <div>
                <nut-form-item label-width="0" label=" " prop="data.singleSession.SessionEndTime" required :rules="[{ required: true, message: '选择场次结束日期' }]">
                  <div class="session-bg" :class="formData.data.singleSession.SessionEndTime ? 'cur' : ''" @click="!isEdit ? handleShowTimePicker('singleSession', 'SessionEndTime', formData.data.singleSession.SessionEndTime) : ''">
                    {{ formData.data.singleSession.SessionEndTime ? `场次结束：${formData.data.singleSession.SessionEndTime}` : '选择场次结束日期' }}
                  </div>
                </nut-form-item>
              </div>
            </nut-row>
            <nut-row type="flex" align="center" justify="space-between">
              <div>
                <nut-form-item label-width="0" label=" " prop="data.singleSession.EnterStartTime" required :rules="[{ required: true, message: '选择入场开始时间' }]">
                  <div class="session-bg" :class="formData.data.singleSession.EnterStartTime ? 'cur' : ''" @click="!isEdit ? handleShowTimePicker('singleSession', 'EnterStartTime', formData.data.singleSession.EnterStartTime) : ''">
                    {{ formData.data.singleSession.EnterStartTime ? `入场开始：${formData.data.singleSession.EnterStartTime}` : '选择入场开始时间' }}
                  </div>
                </nut-form-item>
              </div>
              <div class="label-tit">-</div>
              <div>
                <nut-form-item label-width="0" label=" " prop="data.singleSession.EnterEndTime" required :rules="[{ required: true, message: '选择入场结束日期' }]">
                  <div class="session-bg" :class="formData.data.singleSession.EnterEndTime ? 'cur' : ''" @click="!isEdit ? handleShowTimePicker('singleSession', 'EnterEndTime', formData.data.singleSession.EnterEndTime) : ''">
                    {{ formData.data.singleSession.EnterEndTime ? `入场结束：${formData.data.singleSession.EnterEndTime}` : '选择入场结束日期' }}
                  </div>
                </nut-form-item>
              </div>
            </nut-row>
          </template>
          <template v-if="formData.SessionType == 2">
            <div v-if="formData.data.multipleSession.length > 0" style="padding: 0px 15px" @click="showMultipleSessionListPop = true">
              <nut-form-item label-width="0" class="session-bg list">
                <nut-row type="flex" align="center" justify="space-between">
                  <div>
                    <div v-for="(item, index) in formData.data.multipleSession" :key="index">
                      <template v-if="index < 3">
                        <span class="list-txt mar">场次{{ index + 1 }}</span
                        ><span class="list-txt">{{ item.SessionDate }}</span
                        ><span class="list-txt">{{ item.SessionStartTime }}-{{ item.SessionEndTime }}</span>
                      </template>
                    </div>
                  </div>
                  <RectRight color="#c0c4cc" size="10" />
                </nut-row>
                <div class="session-more" v-if="formData.data.multipleSession.length > 3">更多场次</div>
              </nut-form-item>
            </div>
            <nut-form-item
              prop="data.multipleSession"
              required
              error-message-align="center"
              v-if="!isCheck"
              :rules="[
                { required: true, message: '请新增场次' },
                { validator: multipleSessionValidator, message: '请新增场次' },
              ]"
            >
              <nut-row type="flex" align="center" justify="space-between">
                <div class="session-add-bt" :class="formData.data.multipleSession.length > 0 ? 'srt' : ''" @click="showMultipleSessionAdd = true">新增场次</div>
                <div class="label-tit" v-if="formData.data.multipleSession.length > 0" @click="multipleSessionListDataClear"><span class="icon icon-trash"></span> 清空</div>
              </nut-row>
            </nut-form-item>
          </template>
          <template v-if="formData.SessionType == 3">
            <div>
              <nut-form-item label-width="125" prop="data.cycleSession.startTime" required :rules="[{ required: true, message: '请选择周期开始时间' }]">
                <template v-slot:label><span class="label-tit item-clr">周期开始时间</span></template>
                <div class="body-rig" :class="formData.data.cycleSession.startTime ? '' : 'empty'" @click="!isEdit ? handleShowDateTimePicker('startTime', true, formData.data.cycleSession.startTime) : ''">
                  {{ formData.data.cycleSession.startTime ? formData.data.cycleSession.startTime : '请选择周期开始时间' }}
                  <RectRight color="#c0c4cc" size="10" />
                </div>
              </nut-form-item>
            </div>
            <div>
              <nut-form-item label-width="125" prop="data.cycleSession.endTime" required :rules="[{ required: true, message: '请选择周期结束时间' }]">
                <template v-slot:label><span class="label-tit item-clr">周期结束时间</span></template>
                <div class="body-rig" :class="formData.data.cycleSession.endTime ? '' : 'empty'" @click="!isEdit ? handleShowDateTimePicker('endTime', true, formData.data.cycleSession.endTime) : ''">
                  {{ formData.data.cycleSession.endTime ? formData.data.cycleSession.endTime : '请选择周期结束时间' }}
                  <RectRight color="#c0c4cc" size="10" />
                </div>
              </nut-form-item>
            </div>
          </template>
          <template v-if="formData.SessionType == 1 || formData.SessionType == 3">
            <div>
              <nut-form-item :prop="formData.SessionType == 1 ? 'data.singleSession.TotalCount' : 'data.cycleSession.TotalCount'" required :rules="[{ required: true, message: '请填写场次名额' }]">
                <template v-slot:label><span class="label-tit item-clr">场次名额</span></template>
                <nut-input :disabled="isCheck" v-if="formData.SessionType == 1" placeholder="请输入" type="number" v-model="formData.data.singleSession.TotalCount" input-align="right" :border="false" />
                <nut-input :disabled="isCheck" v-if="formData.SessionType == 3" placeholder="请输入" type="number" v-model="formData.data.cycleSession.TotalCount" input-align="right" :border="false" />
              </nut-form-item>
            </div>
            <nut-form-item>
              <div class="label-tit">
                <div class="tips rt">当前剩余：{{ formData.SessionType == 1 ? formData.data.singleSession.OverCount : formData.data.cycleSession.OverCount }}</div>
              </div>
            </nut-form-item>
          </template>
          <div v-if="formData.SessionType == 2">
            <nut-form-item>
              <template v-slot:label>
                <div class="label-tit">报名次数限制</div>
              </template>
              <div class="body-rig">
                <nut-switch v-model="formData.IsSignLimit" :disable="isCheck" />
              </div>
            </nut-form-item>
          </div>
          <template v-if="formData.IsSignLimit">
            <div>
              <nut-form-item label-width="180" prop="SignLimitCount" required :rules="[{ required: true, message: '请填写可报名人次数' }]">
                <template v-slot:label><span class="label-tit item-clr">用户最多可报名人次数</span></template>
                <nut-input :disabled="isCheck" placeholder="请输入" type="number" v-model="formData.SignLimitCount" input-align="right" :border="false" />
              </nut-form-item>
            </div>
            <nut-form-item label-width="180">
              <template v-slot:label><span class="label-tit item-clr">单场次最多可报名人次数</span></template>
              <nut-input :disabled="isCheck" placeholder="请输入" type="number" v-model="formData.SingleSignCount" input-align="right" :border="false" />
            </nut-form-item>
          </template>
          <div class="label-tit mar">
            设置入场券
            <div class="tips wdt">入场券核销时间为：入场开始时间至场次结束时间</div>
          </div>
          <div v-if="formData.CVRID">
            <nut-form-item>
              <div class="quan-lay">
                <nut-row type="flex" align="center">
                  <nut-image class="quan-img" src="https://i1.mallcoo.cn/sp_mall/74i8wdb8-c6c0-4df7-a994-3025eb5ea6d1.png" width="80" height="80" fit="cover" round style="border-radius: 10px" />
                  <div>
                    <div class="quan-txt">{{ formData.CVRName }}</div>
                    <div class="quan-txt grey">{{ formData.CVTypeName }}</div>
                  </div>
                </nut-row>
                <div v-if="!isCheck && !isEdit" class="quan-del" @click="quanDel">
                  <div class="icon icon-trash"></div>
                </div>
                <div class="quan-line"></div>
                <div class="quan-txt s">总库存：{{ formData.data.coupon.TotalQuantity }} 可投放库存：{{ formData.data.coupon.TotalRemaindQuantity }}</div>
                <div class="quan-txt s">活动剩余库存：{{ isPerfect ? '' : formData.data.coupon.RemaindCount }}</div>
              </div>
            </nut-form-item>
          </div>
          <nut-form-item v-if="!formData.CVRID" prop="CVRName" error-message-align="center" required :rules="[{ required: true, message: '请添加入场券' }]">
            <div class="quan-add-bt" @click="!isCheck && !isEdit ? (showCouponList = true) : ''">+添加入场券</div>
          </nut-form-item>
          <div>
            <nut-form-item label-width="180">
              <template v-slot:label>
                <div class="label-tit">
                  报名条件
                  <div class="tips wdt">仅限选择的卡等级会员可参与</div>
                </div>
              </template>
              <div class="body-rig">
                <nut-switch v-model="formData.IsNeedCardType" :disable="isCheck" />
              </div>
            </nut-form-item>
          </div>
          <nut-form-item label-width="95" v-if="formData.IsNeedCardType" prop="MallCardTypeName" error-message-align="left" required :rules="[{ required: true, message: '请选择会员等级' }]">
            <template v-slot:label><span class="label-tit item-clr">选择会员等级</span></template>
            <div class="body-rig" :class="formData.MallCardTypeIDList.length ? '' : 'empty'" @click="showMemberCardListPop">
              <div class="ellipsis">{{ formData.MallCardTypeIDList.length ? formData.MallCardTypeName : '请选择' }}</div>
              <RectRight color="#c0c4cc" size="10" />
            </div>
          </nut-form-item>
          <div>
            <nut-form-item>
              <template v-slot:label>
                <div class="label-tit">报名需要费用</div>
              </template>
              <div class="body-rig">
                <nut-switch v-model="formData.IsNeedFee" :disable="isCheck || isEdit" />
              </div>
            </nut-form-item>
          </div>
          <div>
            <nut-form-item label-width="110" v-if="formData.IsNeedFee" prop="PayType" required :rules="[{ required: true, message: '请选择支付方式' }]">
              <template v-slot:label><span class="label-tit item-clr">选择支付方式</span></template>
              <div class="body-rig" :class="formData.PayType ? '' : 'empty'" @click="!isCheck && !isEdit ? (showPayType = true) : ''">
                {{ formData.PayType ? formData.data.payTypeStr : '请选择' }}
                <RectRight color="#c0c4cc" size="10" />
              </div>
            </nut-form-item>
          </div>
          <template v-if="formData.IsNeedFee">
            <nut-form-item label=" " v-if="formData.PayType == 1" error-message-align="right" prop="data.bonusPayData.DeductionBonus" required :rules="[{ required: true, message: '请填写支付积分' }]">
              <nut-row type="flex" align="center" justify="end">
                <nut-input class="pay-input" :disabled="isCheck || isEdit" v-model="formData.data.bonusPayData.DeductionBonus" input-align="right" :border="false" />
                <div class="label-tit">积分</div>
              </nut-row>
            </nut-form-item>
            <nut-form-item label=" " v-if="formData.PayType == 2" error-message-align="right" prop="data.amountPayData.PayAmount" required :rules="[{ required: true, message: '请填写支付金额' }]">
              <nut-row type="flex" align="center" justify="end">
                <nut-input class="pay-input" :disabled="isCheck || isEdit" v-model="formData.data.amountPayData.PayAmount" input-align="right" :border="false" />
                <div class="label-tit">元</div>
              </nut-row>
            </nut-form-item>
            <div v-if="formData.PayType == 3">
              <nut-form-item prop="data.mixPayData.TotalAmount" error-message-align="right" required :rules="[{ required: true, message: '请填写总价' }]">
                <template v-slot:label><span class="label-tit item-clr">总价</span></template>
                <nut-row type="flex" align="center" justify="end">
                  <nut-input class="pay-input" @blur="mixPayInputBlur" :disabled="isCheck || isEdit" v-model="formData.data.mixPayData.TotalAmount" input-align="right" :border="false" />
                  <div class="label-tit">元</div>
                </nut-row>
              </nut-form-item>
            </div>
            <nut-form-item v-if="formData.PayType == 3" error-message-align="right" label-width="55" prop="data.mixPayData.PayAmount" required :rules="[{ required: true, message: '请填写支付金额' }]">
              <template v-slot:label><span class="label-tit item-clr">需支付</span></template>
              <nut-row type="flex" align="center" justify="end">
                <nut-input class="pay-input s dis" v-model="formData.data.mixPayData.DeductionBonus" input-align="right" :border="false" readonly />
                <div class="label-tit">积分+</div>
                <nut-input class="pay-input s" @blur="mixPayInputBlur" :disabled="isCheck || isEdit" v-model="formData.data.mixPayData.PayAmount" input-align="right" :border="false" />
                <div class="label-tit">元</div>
              </nut-row>
            </nut-form-item>
          </template>
          <div>
            <nut-form-item>
              <template v-slot:label>
                <div class="label-tit">报名支持退款</div>
              </template>
              <div class="body-rig">
                <nut-switch v-model="formData.IsSupportRefund" :disable="isCheck || isEdit" />
              </div>
            </nut-form-item>
          </div>
          <div>
            <nut-form-item v-if="formData.IsSupportRefund" label-width="110" prop="data.payRefundStr" required :rules="[{ required: true, message: '请选择退款方式' }]">
              <template v-slot:label><span class="label-tit item-clr">选择退款方式</span></template>
              <div class="body-rig" :class="formData.IsAutoExpiredRefund || formData.RefundDateType == 2 ? '' : 'empty'" @click="!isCheck && !isEdit ? (showRefundType = true) : ''">
                {{ formData.IsAutoExpiredRefund || formData.RefundDateType == 2 ? formData.data.payRefundStr : '请选择' }}
                <RectRight color="#c0c4cc" size="10" />
              </div>
            </nut-form-item>
          </div>
          <div class="label-tit mar" v-if="formData.IsSupportRefund">
            <div class="tips wdt" v-if="formData.RefundDateType == 2">随意退：报名成功至场次结束后15天内可退，逾时将不支持退款申请 过期自动退：场次结束后即触发自动退款</div>
            <div class="tips wdt" v-if="formData.IsAutoExpiredRefund">过期自动退：场次结束后即触发自动退款</div>
          </div>
        </template>
        <div>
          <nut-form-item>
            <template v-slot:label>
              <div class="label-tit">活动支持分享</div>
            </template>
            <div class="body-rig">
              <nut-switch v-model="formData.IsSupportShare" :disable="isCheck" />
            </div>
          </nut-form-item>
        </div>
        <nut-form-item label-width="180" v-if="formData.IsSupportShare" prop="AppletRelay.Photo" error-message-align="right" required :rules="[{ required: true, message: '请选择图片' }]">
          <template v-slot:label
            ><span class="label-tit">
              小程序分享图
              <div class="tips">图片尺寸：500px * 400px ，大小在4M以内。图片格式：PNG、JPG、GIF、JPEG</div>
            </span></template
          >
          <div class="body-rig empty" :class="!formData.AppletRelay.Photo ? 'center' : ''">
            <nut-uploader
              :disabled="isCheck"
              :before-xhr-upload="($event, $option) => handleSuccessFiles($event, $option, 2)"
              :before-upload="$event => hanldeBeforeFiles($event, 2)"
              v-model:file-list="formData.data.photoShareList"
              ref="uploadShareRef"
            >
              <nut-row type="flex" align="center" justify="end">
                <span v-if="!formData.AppletRelay.Photo">请选择图片</span>
                <div class="upload-lay" v-if="formData.AppletRelay.Photo">
                  <nut-image class="upload-lay-img" :src="formData.data.photoShare" width="82" height="82" fit="cover" round style="border-radius: 10px" />
                  <CircleClose v-if="!isCheck" class="upload-lay-del" color="#00000066" size="10" @click="uploadDel(2)" />
                </div>
                <RectRight color="#c0c4cc" size="10" />
              </nut-row>
            </nut-uploader>
          </div>
        </nut-form-item>
        <nut-form-item v-if="formData.IsSupportShare">
          <template v-slot:label><span class="label-tit">转发标题</span></template>
          <nut-input :disabled="isCheck" placeholder="请输入" v-model="formData.AppletRelay.Title" input-align="right" :border="false" />
        </nut-form-item>
      </nut-form>
      <div class="bottom-lay">
        <nut-row type="flex" align="center" justify="space-between">
          <div class="btm-bt blue" v-if="!isCheck" @click="formDataSubmit(false)">提交</div>
          <div class="btm-bt blue" v-if="!isCheck && !isEdit" @click="formDataSubmit(true)">暂存</div>
        </nut-row>
      </div>
    </div>
    <nut-popup position="bottom" v-model:visible="showDateTimePicker">
      <nut-date-picker title="请选择" v-model="currentDateTime" @confirm="popupDateTimeConfirm" :formatter="dateTimeformatter" type="datetime" @cancel="showDateTimePicker = false"> </nut-date-picker>
    </nut-popup>
    <nut-popup position="bottom" v-model:visible="showDatePicker">
      <nut-date-picker title="请选择" v-model="currentDate" is-show-chinese @confirm="popupDateConfirm" @cancel="showDatePicker = false"> </nut-date-picker>
    </nut-popup>
    <nut-popup position="bottom" v-model:visible="showTimePicker">
      <nut-date-picker title="请选择" v-model="currentTime" is-show-chinese @confirm="popupTimeConfirm" :formatter="timeformatter" type="hour-minute" @cancel="showTimePicker = false"> </nut-date-picker>
    </nut-popup>
    <nut-popup position="bottom" round :style="{ height: '90%' }" v-model:visible="showEditor">
      <div class="editor-top">
        <div class="etr-txt" @click="showEditor = false">取消</div>
        <div class="etr-tit">填写活动详情</div>
        <div class="etr-txt blue" @click="editorConfirm">确定</div>
      </div>
      <quill-editor content-type="html" :content="content" v-model="content" :options="editorOption" @update:content="onEditorUpdate($event)" ref="quillEditor" @focus="onEditorFocus($event)"> </quill-editor>
      <nut-overlay v-model:visible="showEditor" v-if="isCheck" :overlay-style="overlayStyle"></nut-overlay>
    </nut-popup>
    <nut-popup position="bottom" round :style="{ height: '90%' }" v-model:visible="showEditorImgUpload">
      <div class="editor-top">
        <div class="etr-txt" @click="(showEditorImgUpload = false), (formData.data.editorImgList = [])">取消</div>
        <div class="etr-tit">选择上传图片</div>
        <div class="etr-txt blue" @click="editorImgUploadConfirm">确定</div>
      </div>
      <nut-row type="flex" align="center" justify="space-between">
        <nut-uploader :before-xhr-upload="($event, $option) => handleEditorSuccessFiles($event, $option)" maximum="10" multiple v-model:file-list="formData.data.editorImgList" ref="quillUpload">
          <div class="quan-add-bt editor">添加图片</div>
        </nut-uploader>
        <div class="quan-add-bt editor" @click="editorImgClear">清空图片</div>
      </nut-row>
      <div class="editor-img-lay" v-if="formData.data.editorImgList.length > 0" v-for="(item, index) in formData.data.editorImgList">
        <img class="editor-img" :src="item.fullPath" fit="none" />
        <CircleClose class="editor-del" color="#00000099" size="10" @click="editorImgDel(index)" />
      </div>
    </nut-popup>

    <nut-popup position="bottom" round :style="{ height: '30%' }" v-model:visible="showSessionType">
      <div class="popup-lay">
        <div class="popup-bt" :class="item.select ? 'select' : ''" @click="sessionTypeClick(index)" v-for="(item, index) in sessionTypeList" :key="index">{{ item.name }}</div>
      </div>
    </nut-popup>
    <nut-popup position="bottom" round :style="{ height: '47%' }" @click-overlay="multipleSessionItemDataReset" v-model:visible="showMultipleSessionAdd">
      <div class="session-pop-tit">{{ multipleSessionItemData.isNew ? '新增场次' : '修改场次' }}</div>
      <nut-form class="popup-lay session-lay" :model-value="multipleSessionItemData" ref="multipleSessionItemDataForm">
        <div>
          <nut-form-item prop="SessionDate" required :rules="[{ required: true, message: '请选择场次日期' }]">
            <template v-slot:label><span class="label-tit item-clr">单场次日期</span></template>
            <div class="body-rig" :class="multipleSessionItemData.SessionDate ? '' : 'empty'" @click="!isEdit || multipleSessionItemData.isNew ? handleShowDatePicker('multipleSession', multipleSessionItemData.SessionDate) : ''">
              {{ multipleSessionItemData.SessionDate ? multipleSessionItemData.SessionDate : '请选择场次日期' }}
              <RectRight color="#c0c4cc" size="10" />
            </div>
          </nut-form-item>
        </div>
        <nut-row type="flex" align="center" justify="space-between">
          <div>
            <nut-form-item label-width="0" label=" " prop="SessionStartTime" required :rules="[{ required: true, message: '请选择场次开始日期' }]">
              <div
                class="session-bg"
                :class="multipleSessionItemData.SessionStartTime ? 'cur' : ''"
                @click="!isEdit || multipleSessionItemData.isNew ? handleShowTimePicker('multipleSession', 'SessionStartTime', multipleSessionItemData.SessionStartTime) : ''"
              >
                {{ multipleSessionItemData.SessionStartTime ? `场次开始：${multipleSessionItemData.SessionStartTime}` : '选择场次开始时间' }}
              </div>
            </nut-form-item>
          </div>
          <div class="label-tit">-</div>
          <div>
            <nut-form-item label-width="0" label=" " prop="SessionEndTime" required :rules="[{ required: true, message: '请选择场次结束日期' }]">
              <div
                class="session-bg"
                :class="multipleSessionItemData.SessionEndTime ? 'cur' : ''"
                @click="!isEdit || multipleSessionItemData.isNew ? handleShowTimePicker('multipleSession', 'SessionEndTime', multipleSessionItemData.SessionEndTime) : ''"
              >
                {{ multipleSessionItemData.SessionEndTime ? `场次结束：${multipleSessionItemData.SessionEndTime}` : '选择场次结束日期' }}
              </div>
            </nut-form-item>
          </div>
        </nut-row>
        <nut-row type="flex" align="center" justify="space-between">
          <div>
            <nut-form-item label-width="0" label=" " prop="EnterStartTime" required :rules="[{ required: true, message: '请选择入场开始日期' }]">
              <div
                class="session-bg"
                :class="multipleSessionItemData.EnterStartTime ? 'cur' : ''"
                @click="!isEdit || multipleSessionItemData.isNew ? handleShowTimePicker('multipleSession', 'EnterStartTime', multipleSessionItemData.EnterStartTime) : ''"
              >
                {{ multipleSessionItemData.EnterStartTime ? `入场开始：${multipleSessionItemData.EnterStartTime}` : '选择入场开始时间' }}
              </div>
            </nut-form-item>
          </div>
          <div class="label-tit">-</div>
          <div>
            <nut-form-item label-width="0" label=" " prop="EnterEndTime" required :rules="[{ required: true, message: '请选择入场结束日期' }]">
              <div
                class="session-bg"
                :class="multipleSessionItemData.EnterEndTime ? 'cur' : ''"
                @click="!isEdit || multipleSessionItemData.isNew ? handleShowTimePicker('multipleSession', 'EnterEndTime', multipleSessionItemData.EnterEndTime) : ''"
              >
                {{ multipleSessionItemData.EnterEndTime ? `入场结束：${multipleSessionItemData.EnterEndTime}` : '选择入场结束日期' }}
              </div>
            </nut-form-item>
          </div>
        </nut-row>
        <div>
          <nut-form-item prop="TotalCount" required :rules="[{ required: true, message: '请填写场次名额' }]">
            <template v-slot:label><span class="label-tit item-clr">场次名额</span></template>
            <nut-input placeholder="请输入" type="number" v-model="multipleSessionItemData.TotalCount" input-align="right" :border="false" />
          </nut-form-item>
        </div>
        <nut-row type="flex" align="center" justify="space-between">
          <div class="session-bt" @click="multipleSessionItemDataReset">取消</div>
          <div class="session-bt blue" @click="multipleSessionItemDataSubmit">保存</div>
        </nut-row>
      </nut-form>
    </nut-popup>
    <nut-popup position="bottom" round :style="{ height: '60%' }" v-model:visible="showMultipleSessionListPop">
      <div class="session-pop-tit">报名场次</div>
      <div class="popup-lay">
        <div class="session-pop-list">
          <template v-for="(item, index) in formData.data.multipleSession" :key="index">
            <nut-row type="flex" align="center" justify="space-between">
              <nut-row type="flex" align="center" justify="space-between" class="session-bg pop" :style="isCheck ? 'width:100%' : ''" @click="!isCheck ? multipleSessionItemEdit(index) : ''">
                <span class="list-txt mar">场次{{ index + 1 }}</span>
                <div>
                  <div>
                    <span class="list-txt">{{ item.SessionDate }}</span
                    ><span class="list-txt">{{ item.SessionStartTime }}-{{ item.SessionEndTime }}</span>
                  </div>
                  <div>
                    <span class="list-txt">场次名额：{{ item.TotalCount }}</span
                    ><span class="list-txt">剩余名额：{{ item.OverCount }}</span>
                  </div>
                </div>
                <RectRight color="#c0c4cc" size="10" />
              </nut-row>
              <div class="label-tit" v-if="formData.data.multipleSession.length > 0 && !isCheck" @click="multipleSessionItemDataDelete(index)"><span class="icon icon-trash"></span> 删除</div>
            </nut-row>
          </template>
        </div>
        <div class="session-bt blue" @click="showMultipleSessionListPop = false">确定</div>
      </div>
    </nut-popup>
    <nut-popup position="bottom" round :style="{ height: '30%' }" v-model:visible="showMemberCardList">
      <div class="popup-lay">
        <nut-checkbox class="checkbox-item" v-model="item.select" v-for="(item, index) in memberCardList" :key="index">{{ item.Title }}</nut-checkbox>
        <nut-row type="flex" align="center" justify="space-between">
          <div class="session-bt" @click="showMemberCardList = false">取消</div>
          <div class="session-bt blue" @click="changeBoxSubmit">确定</div>
        </nut-row>
      </div>
    </nut-popup>
    <nut-popup position="bottom" round :style="{ height: '30%' }" v-model:visible="showPayType">
      <div class="popup-lay">
        <div class="popup-bt" :class="item.select ? 'select' : ''" @click="payTypeClick(index)" v-for="(item, index) in payTypeList" :key="index">{{ item.name }}</div>
      </div>
    </nut-popup>
    <nut-popup position="bottom" round :style="{ height: '30%' }" v-model:visible="showRefundType" @click-overlay="refundTypeCancel">
      <div class="popup-lay">
        <div class="popup-bt" :class="item.select ? 'select' : ''" @click="refundTypeClick(index)" v-for="(item, index) in refundTypeList" :key="index">{{ item.name }}</div>
        <div class="popup-bt confirm" @click="refundConfirmClick">确定</div>
      </div>
    </nut-popup>
    <nut-popup position="center" round :style="{ height: '22%', width: '70%', padding: '0 10px 10px 10px' }" v-model:visible="showMultipleSessionItemDelete">
      <div class="popup-lay">
        <div class="pop-tit">确定删除所选场次？删除后 仅对未报名用户生效</div>
        <nut-row type="flex" align="center" justify="space-between">
          <div class="session-bt" @click="showMultipleSessionItemDelete = false">取消</div>
          <div class="session-bt blue" @click="multipleSessionItemDeleteSubmit">确定</div>
        </nut-row>
      </div>
    </nut-popup>
    <nut-cascader title="分类选择" v-model:visible="cateInfo.visible" v-model="cateInfo.value" textKey="Name" valueKey="Name" :options="cateInfo.leftCate" childrenKey="rightCate" @change="cateChange"></nut-cascader>
  </div>
  <custom-coupon :isShowPop="showCouponList" :isShowRange="false" @close="showCouponList = false" @putIn="putIn"></custom-coupon>
</template>
<script lang="ts" setup>
import { getCurrentInstance } from '@vue/runtime-core'
import { ref, reactive, onMounted } from 'vue'
import { RectRight, CircleClose } from '@nutui/icons-vue'
import { showToast } from '@nutui/nutui'
import { getCategoryList, getActInfo, getMemberCard, getBonusScaler, activityRegister } from '@/api/activity'
import { uploadFile, formatImgUrl } from '@/utils/img'
import { dateFormat } from '@/utils/common'
import { useRouter, useRoute } from 'vue-router'
const use_Router = useRouter()
const router = useRoute()
const { proxy } = getCurrentInstance()
const uploadFileLimit = {
  types: 'png/jpg/gif/jpeg/JPEG',
  size: 4,
  width: 750,
  height: 340,
  shareWidth: 500,
  shareHeight: 400,
}
const overlayStyle = ref({
  backgroundColor: 'rgba(0, 0, 0, 0)',
})
let isEdit = ref(false)
let isCheck = ref(false)
let isPerfect = ref(false)
let actId = ref('')
const cateInfo = reactive({
  visible: false,
  value: [],
  leftCate: [],
})
let editorOption = {
  modules: {
    toolbar: {
      container: [
        ['bold', 'italic', 'underline', 'strike'], // 加粗 斜体 下划线 删除线
        [{ size: ['small', false, 'large', 'huge'] }], // 字体大小
        [{ color: [] }, { background: [] }], // 字体颜色、字体背景颜色
        ['link', 'image', 'video'], // 链接、图片、视频
        [{ indent: '-1' }, { indent: '+1' }], // 缩进
        [{ align: [] }], // 对齐方式
        //[{ font: [] }], // 字体种类
        //[{ header: [1, 2, 3, 4, 5, 6, false] }], // 标题
        //[{ direction: 'ltl' }], // 文本方向
        //[{ direction: 'rtl' }], // 文本方向
        //[{ list: 'ordered' }, { list: 'bullet' }], // 有序、无序列表
        //[{ script: 'sub' }, { script: 'super' }], // 上标/下标
        //['blockquote', 'code-block'], // 引用  代码块
        //['clean'], // 清除文本格式
      ],
      handlers: {
        image: function (value: any) {
          if (value) {
            // 调用自定义图片上传
            showEditorImgUpload.value = true
          } else {
            proxy.$refs.quillEditor.getQuill().format('image', false)
          }
        },
      },
    },
  },
}

const sessionTypeList = reactive([
  { type: 1, name: '单场次活动', select: false },
  { type: 2, name: '多场次活动', select: false },
  { type: 3, name: '周期性活动', select: false },
])

const payTypeList = reactive([
  { type: 1, name: '全积分', select: false },
  { type: 2, name: '全金额', select: false },
  { type: 3, name: '混合支付', select: false },
])
const refundTypeList = reactive([
  { type: 1, name: '随意退', select: false },
  { type: 2, name: '过期自动退', select: false },
])

const formData = reactive({
  IsStaging: false,
  ActID: '',
  MallID: useUserStore().mid,
  ShopID: useUserStore().sid,
  Name: '',
  CategoryID: '',
  CategoryName: '',
  SubCategoryID: '',
  SubCategoryName: '',
  StartTime: '',
  EndTime: '',
  ShowStartTime: '',
  ShowEndTime: '',
  Rank: '',
  Photo: '',
  Article: '',
  Pact: '',
  IsSupportShare: false,
  IsNeedSign: false,
  SignStartTime: '',
  SignEndTime: '',
  SessionType: '',
  SessionList: [],
  IsSignLimit: false,
  SignLimitCount: '',
  SingleSignCount: '',
  IsNeedCardType: false,
  IsAllCardType: false,
  MallCardTypeIDList: [],
  MallCardTypeName: '',
  IsNeedFee: false,
  PayType: '',
  TotalAmount: '',
  DeductionBonus: '',
  PayAmount: '',
  IsSupportRefund: false,
  RefundDateType: '',
  IsAutoExpiredRefund: false,
  AppletRelay: {
    Photo: '',
    Title: '',
    Content: '',
  },
  CVRID: '',
  CVRNo: '',
  CVRName: '',
  CVTypeID: '',
  CVTypeName: '',
  PICMID: '',
  data: {
    cateName: '',
    openedShowTime: false,
    photo: '',
    photoList: [],
    photoShare: '',
    photoShareList: [],
    sessionTypeStr: '',
    payTypeStr: '',
    payRefundStr: '',
    singleSession: {
      SessionID: '',
      SessionDate: '',
      SessionStartTime: '',
      SessionEndTime: '',
      EnterStartTime: '',
      EnterEndTime: '',
      TotalCount: '',
      OverCount: '',
      initialTotalCount: '',
    },
    cycleSession: {
      SessionID: '',
      SessionStartDate: '',
      SessionEndDate: '',
      startTime: '',
      endTime: '',
      TotalCount: '',
      OverCount: '',
      initialTotalCount: '',
    },
    multipleSession: [],
    deleteMultipleSession: [],
    coupon: {
      TotalQuantity: '',
      TotalRemaindQuantity: '',
      RemaindCount: '',
    },
    bonusPayData: {
      DeductionBonus: '',
    },
    amountPayData: {
      PayAmount: '',
    },
    mixPayData: {
      TotalAmount: '',
      DeductionBonus: '',
      PayAmount: '',
    },
    editorImgList: [],
  },
})
const multipleSessionItemData = reactive({
  isNew: true,
  index: 0,
  SessionID: '',
  SessionDate: '',
  SessionStartTime: '',
  SessionEndTime: '',
  EnterStartTime: '',
  EnterEndTime: '',
  TotalCount: '',
})
const formDataForm = ref()
const multipleSessionItemDataForm = ref()
const content = ref('')
const editorInput = ref('')
const memberCardList = ref([])
const scaler = ref(0)
const currentDateTime = ref(new Date())
const currentDate = ref(new Date())
const currentTime = ref(new Date())
const dateTimeType = ref('')
const dateType = ref('')
const timeTypeData = reactive({
  sessionType: '',
  type: '',
  index: 0,
})
const showDateTimePicker = ref(false)
const showDatePicker = ref(false)
const showTimePicker = ref(false)
const isCyclePicker = ref(false)
const showEditor = ref(false)
const showEditorImgUpload = ref(false)
const showSessionType = ref(false)
const showMultipleSessionAdd = ref(false)
const showPayType = ref(false)
const showRefundType = ref(false)
const showMultipleSessionListPop = ref(false)
const showMultipleSessionItemDelete = ref(false)
const showCouponList = ref(false)
const showMemberCardList = ref(false)
const isRegistering = ref(false)
const handleShowDateTimePicker = (type: string, isCycle: boolean, dateTime: string) => {
  if (isCheck.value) return
  showDateTimePicker.value = true
  dateTimeType.value = type
  isCyclePicker.value = isCycle
  currentDateTime.value = dateTime ? new Date(dateTime) : new Date()
}
const handleShowDatePicker = (type: string, date: string) => {
  if (isCheck.value) return
  showDatePicker.value = true
  dateType.value = type
  currentDate.value = date ? new Date(date) : new Date()
}
const handleShowTimePicker = (sessionType: string, type: string, time: string) => {
  if (isCheck.value) return
  showTimePicker.value = true
  timeTypeData.sessionType = sessionType
  timeTypeData.type = type
  currentTime.value = time ? new Date('2022-01-01 ' + time) : new Date()
}
const dateTimeformatter = (type: string, option: any) => {
  switch (type) {
    case 'year':
      option.text += '年'
      break
    case 'month':
      option.text += '月'
      break
    case 'day':
      option.text += '日'
      break
    case 'hour':
      option.text += '时'
      break
    case 'minute':
      option.text += '分'
      break
    default:
      option.text += ''
  }
  return option
}
const timeformatter = (type: string, option: any) => {
  switch (type) {
    case 'hour':
      option.text += '时'
      break
    case 'minute':
      option.text += '分'
      break
    default:
      option.text += ''
  }
  return option
}
const fileToDataURL = (file: Blob): Promise<any> => {
  return new Promise(resolve => {
    const reader = new FileReader()
    reader.onloadend = e => resolve((e.target as FileReader).result)
    reader.readAsDataURL(file)
  })
}
const dataURLToImage = (dataURL: string): Promise<HTMLImageElement> => {
  return new Promise(resolve => {
    const img = new Image()
    img.onload = () => resolve(img)
    img.src = dataURL
  })
}

const hanldeBeforeFiles = async (file: File[], t: number) => {
  const upFile = file[0]
  const name = file[0].name
  const size = file[0].size
  if (size > uploadFileLimit.size * 1024 * 1024) {
    showToast.text(`图片大小不能超过${uploadFileLimit.size}MB!`)
    return false
  }
  const names = name.split('.')
  const type = names[names.length - 1]
  if (!uploadFileLimit.types.split('/').includes(type)) {
    showToast.text(`请上传${uploadFileLimit.types}格式!`)
    return false
  }
  const base64 = await fileToDataURL(file[0])
  const img = await dataURLToImage(base64)
  let width = t == 1 ? uploadFileLimit.width : uploadFileLimit.shareWidth
  let height = t == 1 ? uploadFileLimit.height : uploadFileLimit.shareHeight
  if (width !== img.width || height !== img.height) {
    showToast.text(`请上传${width}px * ${height}px分辨率的图片!`)
    return false
  }
  return [upFile]
}

const handleSuccessFiles = async (xhr: XMLHttpRequest, options: any, t: number) => {
  const res = await uploadFile(options.sourceFile)
  if (res.code === 1) {
    const { fileName, fullPath, fileType, filePath } = res
    t == 1 ? (formData.Photo = 'sp_mall/' + filePath) : (formData.AppletRelay.Photo = 'sp_mall/' + filePath)
    t == 1 ? (formData.data.photo = fullPath) : (formData.data.photoShare = fullPath)
    return
  }
  showToast.text('上传失败请重新上传')
  t == 1 ? proxy.$refs.uploadRef.clearUploadQueue() : proxy.$refs.uploadShareRef.clearUploadQueue()
}
const handleEditorSuccessFiles = async (xhr: XMLHttpRequest, options: any) => {
  const res = await uploadFile(options.sourceFile)
  if (res.code === 1) {
    const { fileName, fullPath, fileType } = res
    formData.data.editorImgList.forEach(ele => {
      if (ele.name == fileName + '.' + fileType) {
        ele.fullPath = fullPath
      }
    })
    console.log(formData.data.editorImgList)
  }
}
const editorImgClear = () => {
  formData.data.editorImgList = []
  proxy.$refs.quillUpload.clearUploadQueue()
}
const editorImgDel = (index: number) => {
  formData.data.editorImgList.splice(index, 1)
}
const editorImgUploadConfirm = () => {
  showEditorImgUpload.value = false
  formData.data.editorImgList.forEach(ele => {
    console.log(proxy.$refs.quillEditor.getQuill())
    let length = proxy.$refs.quillEditor.getQuill().selection.savedRange.index
    proxy.$refs.quillEditor.getQuill().insertEmbed(length, 'image', ele.fullPath)
    proxy.$refs.quillEditor.getQuill().setSelection(length + 1)
  })
  content.value = proxy.$refs.quillEditor.getContents()
  formData.Article = proxy.$refs.quillEditor.getContents()
  editorImgClear()
}
const uploadDel = (t: number) => {
  t == 1 ? (formData.Photo = '') : (formData.AppletRelay.Photo = '')
  t == 1 ? (formData.data.photo = '') : (formData.data.photoShare = '')
  t == 1 ? proxy.$refs.uploadRef.clearUploadQueue() : proxy.$refs.uploadShareRef.clearUploadQueue()
}
const popupDateTimeConfirm = ({ selectedValue, selectedOptions }) => {
  const date = selectedOptions
    .slice(0, 3)
    .map((op: any) => op.value)
    .join('-')
  const time = selectedOptions
    .slice(3)
    .map((op: any) => op.value)
    .join(':')
  showDateTimePicker.value = false
  if (isCyclePicker.value) {
    let dateKey = dateTimeType.value == 'startTime' ? 'SessionStartDate' : 'SessionEndDate'
    // let timeKey = dateTimeType.value == 'startTime' ? 'SessionStartTime' : 'SessionEndTime'
    formData.data.cycleSession[dateKey] = date
    // formData.data.cycleSession[timeKey] = time + ':00'
    formData.data.cycleSession[dateTimeType.value] = date + ' ' + time + ':00'
    if (new Date(formData.data.cycleSession.startTime) >= new Date(formData.data.cycleSession.endTime)) {
      formData.data.cycleSession[dateKey] = ''
      formData.data.cycleSession[dateTimeType.value] = ''
      showToast.text('周期开始时间不能晚于结束时间')
    }
    return
  }
  formData[dateTimeType.value] = date + ' ' + time + ':00'
  if ((dateTimeType.value == 'StartTime' || dateTimeType.value == 'EndTime') && new Date(formData.StartTime) >= new Date(formData.EndTime)) {
    formData[dateTimeType.value] = ''
    showToast.text('活动开始时间不能晚于结束时间')
  }
  if ((dateTimeType.value == 'ShowStartTime' || dateTimeType.value == 'ShowEndTime') && new Date(formData.ShowStartTime) >= new Date(formData.ShowEndTime)) {
    formData[dateTimeType.value] = ''
    showToast.text('活动展示时间不能晚于结束时间')
  }
  if ((dateTimeType.value == 'SignStartTime' || dateTimeType.value == 'SignEndTime') && new Date(formData.SignStartTime) >= new Date(formData.SignEndTime)) {
    formData[dateTimeType.value] = ''
    showToast.text('报名开始时间不能晚于结束时间')
  }
}
const popupDateConfirm = ({ selectedValue, selectedOptions }) => {
  const date = selectedOptions
    .slice(0)
    .map((op: any) => op.value)
    .join('-')
  switch (dateType.value) {
    case 'singleSession':
      formData.data.singleSession.SessionDate = date
      break
    case 'multipleSession':
      multipleSessionItemData.SessionDate = date
      break
  }
  showDatePicker.value = false
}
const popupTimeConfirm = ({ selectedValue, selectedOptions }) => {
  const time = selectedOptions
    .slice(0)
    .map((op: any) => op.value)
    .join(':')
  switch (timeTypeData.sessionType) {
    case 'singleSession':
      formData.data.singleSession[timeTypeData.type] = time
      if ((timeTypeData.type == 'SessionStartTime' || timeTypeData.type == 'SessionEndTime') && timeStamp(formData.data.singleSession.SessionStartTime) >= timeStamp(formData.data.singleSession.SessionEndTime)) {
        formData.data.singleSession[timeTypeData.type] = ''
        showToast.text('场次时间不能晚于结束时间')
      }
      if ((timeTypeData.type == 'EnterStartTime' || timeTypeData.type == 'EnterEndTime') && timeStamp(formData.data.singleSession.EnterStartTime) >= timeStamp(formData.data.singleSession.EnterEndTime)) {
        formData.data.singleSession[timeTypeData.type] = ''
        showToast.text('入场时间不能晚于结束时间')
      }
      break
    case 'multipleSession':
      multipleSessionItemData[timeTypeData.type] = time
      if ((timeTypeData.type == 'SessionStartTime' || timeTypeData.type == 'SessionEndTime') && timeStamp(multipleSessionItemData.SessionStartTime) >= timeStamp(multipleSessionItemData.SessionEndTime)) {
        multipleSessionItemData[timeTypeData.type] = ''
        showToast.text('场次时间不能晚于结束时间')
      }
      if ((timeTypeData.type == 'EnterStartTime' || timeTypeData.type == 'EnterEndTime') && timeStamp(multipleSessionItemData.EnterStartTime) >= timeStamp(multipleSessionItemData.EnterEndTime)) {
        multipleSessionItemData[timeTypeData.type] = ''
        showToast.text('入场时间不能晚于结束时间')
      }
      break
  }
  showTimePicker.value = false
}
const timeStamp = (time: string) => {
  if (time !== null) {
    let hour: any = time.split(':')[0]
    let min: any = time.split(':')[1]
    return Number(hour * 3600) + Number(min * 60)
  }
}
const onEditorUpdate = (val: any) => {
  editorInput.value = val
}
const onEditorFocus = e => {
  if (isCheck.value) {
    proxy.$refs.quillEditor.getQuill().blur() //设置富文本编辑器不可编辑
  }
}
const editorConfirm = () => {
  let value = editorInput.value == '<p><br></p>' || editorInput.value == '<p><br></p><p><br></p>' ? '' : editorInput.value
  content.value = value
  formData.Article = value
  showEditor.value = false
  console.log(content.value)
}

const sessionTypeClick = (index: number) => {
  sessionTypeList.forEach((element, idx) => {
    element.select = index === idx
  })
  formData.SessionType = sessionTypeList[index].type
  formData.data.sessionTypeStr = sessionTypeList[index].name
  showSessionType.value = false
}
const payTypeClick = (index: number) => {
  payTypeList.forEach((element, idx) => {
    element.select = index === idx
  })
  formData.PayType = payTypeList[index].type
  formData.data.payTypeStr = payTypeList[index].name
  showPayType.value = false
}
const refundTypeClick = (index: number) => {
  refundTypeList[index].select = !refundTypeList[index].select
}
const refundTypeCancel = () => {
  refundTypeList[0].select = formData.RefundDateType == 2
  refundTypeList[1].select = formData.IsAutoExpiredRefund
}
const refundConfirmClick = () => {
  formData.RefundDateType = refundTypeList[0].select ? 2 : -1
  formData.IsAutoExpiredRefund = refundTypeList[1].select
  formData.data.payRefundStr = refundTypeList[0].select ? '随意退' : ''
  formData.data.payRefundStr += refundTypeList[1].select ? (refundTypeList[0].select ? '/过期自动退' : '过期自动退') : ''
  showRefundType.value = false
}
const multipleSessionItemDataSubmit = () => {
  multipleSessionItemDataForm.value.validate().then(({ valid, errors }: any) => {
    if (valid) {
      if (multipleSessionItemData.isNew) {
        formData.data.multipleSession.push(JSON.parse(JSON.stringify(multipleSessionItemData)))
      } else {
        formData.data.multipleSession[multipleSessionItemData.index].EnterEndTime = multipleSessionItemData.EnterEndTime
        formData.data.multipleSession[multipleSessionItemData.index].EnterStartTime = multipleSessionItemData.EnterStartTime
        formData.data.multipleSession[multipleSessionItemData.index].SessionDate = multipleSessionItemData.SessionDate
        formData.data.multipleSession[multipleSessionItemData.index].SessionEndTime = multipleSessionItemData.SessionEndTime
        formData.data.multipleSession[multipleSessionItemData.index].SessionStartTime = multipleSessionItemData.SessionStartTime
        formData.data.multipleSession[multipleSessionItemData.index].TotalCount = multipleSessionItemData.TotalCount
      }
      showMultipleSessionAdd.value = false
      multipleSessionItemDataClear()
    } else {
      console.log('error submit!!', errors)
    }
  })
}
const multipleSessionItemDataClear = () => {
  multipleSessionItemData.SessionID = ''
  multipleSessionItemData.EnterEndTime = ''
  multipleSessionItemData.EnterStartTime = ''
  multipleSessionItemData.SessionDate = ''
  multipleSessionItemData.SessionEndTime = ''
  multipleSessionItemData.SessionStartTime = ''
  multipleSessionItemData.TotalCount = ''
  multipleSessionItemData.isNew = true
  multipleSessionItemData.index = 0
}
const multipleSessionListDataClear = () => {
  formData.data.multipleSession.forEach(ele => {
    if (ele.SessionID) {
      ele.IsDelete = true
      formData.data.deleteMultipleSession.push(ele)
    }
  })
  formData.data.multipleSession = []
}
const multipleSessionItemDataDelete = (index: number) => {
  if (formData.data.multipleSession[index].SessionID && formData.data.multipleSession[index].OverCount != formData.data.multipleSession[index].TotalCount) {
    showToast.warn('该场次已存在报名信息不能删除')
    return
  }
  showMultipleSessionItemDelete.value = true
  multipleSessionItemData.index = index
}
const multipleSessionItemDeleteSubmit = () => {
  showMultipleSessionItemDelete.value = false
  if (formData.data.multipleSession[multipleSessionItemData.index].SessionID) {
    formData.data.multipleSession[multipleSessionItemData.index].IsDelete = true
    formData.data.deleteMultipleSession.push(formData.data.multipleSession[multipleSessionItemData.index])
  }
  formData.data.multipleSession.splice(multipleSessionItemData.index, 1)
}
const multipleSessionItemDataReset = () => {
  multipleSessionItemDataForm.value.reset()
  showMultipleSessionAdd.value = false
  if (!multipleSessionItemData.isNew) {
    multipleSessionItemDataClear()
  }
}
const multipleSessionItemEdit = (index: number) => {
  multipleSessionItemData.isNew = false
  multipleSessionItemData.index = index
  multipleSessionItemData.EnterEndTime = formData.data.multipleSession[index].EnterEndTime
  multipleSessionItemData.EnterStartTime = formData.data.multipleSession[index].EnterStartTime
  multipleSessionItemData.SessionDate = formData.data.multipleSession[index].SessionDate
  multipleSessionItemData.SessionEndTime = formData.data.multipleSession[index].SessionEndTime
  multipleSessionItemData.SessionStartTime = formData.data.multipleSession[index].SessionStartTime
  multipleSessionItemData.TotalCount = formData.data.multipleSession[index].TotalCount
  showMultipleSessionAdd.value = true
}
const putIn = (e: any) => {
  formData.CVRID = e.ID
  formData.CVRNo = e.RuleNo
  formData.CVRName = e.Name
  formData.CVTypeID = e.Type
  formData.CVTypeName = e.TypeName
  formData.data.coupon.TotalQuantity = e.StoreCount
  formData.data.coupon.TotalRemaindQuantity = e.StoreOverCount
  showCouponList.value = false
}
const quanDel = () => {
  formData.CVRID = ''
  formData.CVRNo = ''
  formData.CVRName = ''
  formData.CVTypeID = ''
  formData.CVTypeName = ''
  formData.data.coupon.TotalQuantity = ''
  formData.data.coupon.TotalRemaindQuantity = ''
}
const cateChange = (...args: any) => {
  formData.CategoryID = args[1][0].CateID
  formData.CategoryName = args[1][0].value
  formData.SubCategoryID = args[1][1].value == '不限' ? '' : args[1][1].CateID
  formData.SubCategoryName = args[1][1].value == '不限' ? '' : args[1][1].value
  formData.data.cateName = args[1][1].value == '不限' ? args[1][0].value : args[1][1].value
}
const showMemberCardListPop = () => {
  if (isCheck.value) return
  memberCardList.value.forEach((element: any) => {
    element.select = false
    formData.MallCardTypeIDList.forEach(ele => {
      if (element.ID == ele) {
        element.select = true
        return
      }
    })
  })
  showMemberCardList.value = true
}
const changeBoxSubmit = () => {
  formData.MallCardTypeIDList = []
  formData.MallCardTypeName = ''
  memberCardList.value.forEach((element: any) => {
    if (element.select) {
      formData.MallCardTypeIDList.push(element.ID)
      formData.MallCardTypeName += element.Title + ','
    }
  })
  formData.MallCardTypeName = formData.MallCardTypeName.substring(0, formData.MallCardTypeName.length - 1)
  showMemberCardList.value = false
}
//获取活动分类
const getCategory = async () => {
  const res: any = await getCategoryList({
    MallID: useUserStore().mid,
  })
  if (res.m === 1) {
    res.d.CategoryListModels.forEach((ele: any) => {
      if (ele.Level === 1) {
        ele.rightCate = []
        cateInfo.leftCate.push(ele)
      }
    })
    cateInfo.leftCate.forEach((element: any) => {
      element.rightCate.push({ CateID: element.CateID, ParentID: element.ParentID, Name: '不限' })
      res.d.CategoryListModels.forEach((ele: any) => {
        if (element.CateID === ele.ParentID) {
          element.rightCate.push(ele)
        }
      })
    })
  }
}
//获取会员等级
const getMemberCardList = async () => {
  const res: any = await getMemberCard({
    MallID: useUserStore().mid,
  })
  if (res.m === 1) {
    res.d.forEach((ele: any) => {
      ele.select = false
      memberCardList.value.push(ele)
    })
  }
}

//获取积分兑换比例
const getScaler = async () => {
  const res: any = await getBonusScaler({
    MallID: useUserStore().mid,
  })
  if (res.m === 1) {
    scaler.value = res.d
  }
}

const mixPayInputBlur = async () => {
  let total = formData.data.mixPayData.TotalAmount ? Number(formData.data.mixPayData.TotalAmount) : 0
  let pay = formData.data.mixPayData.PayAmount ? Number(formData.data.mixPayData.PayAmount) : 0
  if (pay > total) {
    showToast.warn('需支付金额不能大于总价，请重新填写')
  }
  formData.data.mixPayData.DeductionBonus = (total - pay) * 100 * scaler.value
}

//查询活动详情
const getInfo = async () => {
  const res: any = await getActInfo({
    MallID: useUserStore().mid,
    ShopID: useUserStore().sid,
    ActID: actId.value,
  })
  if (res.m === 1) {
    formData.ActID = res.d.ActID
    formData.Name = res.d.Name
    formData.StartTime = res.d.StartTime
    formData.EndTime = res.d.EndTime
    formData.CategoryID = res.d.CategoryID
    formData.CategoryName = res.d.CategoryName
    formData.SubCategoryID = res.d.SubCategoryID
    formData.SubCategoryName = res.d.SubCategoryName
    cateInfo.value.push(res.d.CategoryName)
    cateInfo.value.push(res.d.SubCategoryName ? res.d.SubCategoryName : '不限')
    formData.data.cateName = res.d.SubCategoryName ? res.d.SubCategoryName : res.d.CategoryName
    formData.data.openedShowTime = res.d.ShowStartTime && res.d.ShowEndTime ? true : false
    formData.ShowStartTime = res.d.ShowStartTime
    formData.ShowEndTime = res.d.ShowEndTime
    formData.Rank = res.d.Rank
    formData.Photo = res.d.Photo
    formData.data.photo = formatImgUrl(res.d.Photo, 750, 340, 3, 100)
    if (res.d.Photo) {
      formData.data.photoList.push({
        url: formData.data.photo,
        status: 'success',
        message: '上传成功',
        type: 'image',
      })
    }
    formData.Article = res.d.Article
    content.value = res.d.Article
    proxy.$refs.quillEditor.setContents(res.d.Article)
    formData.Pact = res.d.Pact
    formData.IsSupportShare = res.d.IsSupportShare
    formData.AppletRelay.Photo = res.d.AppletRelay.Photo
    formData.data.photoShare = formatImgUrl(res.d.AppletRelay.Photo, 500, 400, 3, 100)
    if (res.d.AppletRelay.Photo) {
      formData.data.photoShareList.push({
        url: formData.data.photoShare,
        status: 'success',
        message: '上传成功',
        type: 'image',
      })
    }
    formData.AppletRelay.Title = res.d.AppletRelay.Title
    formData.IsNeedSign = res.d.IsNeedSign
    formData.SignStartTime = res.d.SignStartTime
    formData.SignEndTime = res.d.SignEndTime
    formData.SessionType = res.d.SessionType
    sessionTypeList.forEach(element => {
      element.select = element.type === formData.SessionType
      formData.data.sessionTypeStr = element.type === formData.SessionType ? element.name : formData.data.sessionTypeStr
    })
    formData.SessionList = res.d.SessionList
    switch (formData.SessionType) {
      case 1:
        formData.data.singleSession.SessionID = res.d.SessionList[0].SessionID
        formData.data.singleSession.SessionDate = res.d.SessionList[0].SessionStartDate
        formData.data.singleSession.SessionStartTime = dateFormat(res.d.SessionList[0].SessionStartTime, 'HH:mm')
        formData.data.singleSession.SessionEndTime = dateFormat(res.d.SessionList[0].SessionEndTime, 'HH:mm')
        formData.data.singleSession.EnterStartTime = dateFormat(res.d.SessionList[0].EnterStartTime, 'HH:mm')
        formData.data.singleSession.EnterEndTime = dateFormat(res.d.SessionList[0].EnterEndTime, 'HH:mm')
        formData.data.singleSession.TotalCount = res.d.SessionList[0].TotalCount
        formData.data.singleSession.OverCount = res.d.SessionList[0].OverCount
        formData.data.singleSession.initialTotalCount = res.d.SessionList[0].TotalCount
        break
      case 2:
        res.d.SessionList.forEach(ele => {
          let data = {
            SessionID: ele.SessionID,
            SessionDate: ele.SessionStartDate,
            SessionStartTime: dateFormat(ele.SessionStartTime, 'HH:mm'),
            SessionEndTime: dateFormat(ele.SessionEndTime, 'HH:mm'),
            EnterStartTime: dateFormat(ele.EnterStartTime, 'HH:mm'),
            EnterEndTime: dateFormat(ele.EnterEndTime, 'HH:mm'),
            TotalCount: ele.TotalCount,
            OverCount: ele.OverCount,
            IsDelete: false,
            initialTotalCount: ele.TotalCount,
          }
          formData.data.multipleSession.push(data)
        })
        break
      case 3:
        formData.data.cycleSession.SessionID = res.d.SessionList[0].SessionID
        formData.data.cycleSession.SessionStartDate = res.d.SessionList[0].SessionStartDate
        formData.data.cycleSession.SessionEndDate = res.d.SessionList[0].SessionEndDate
        formData.data.cycleSession.startTime = res.d.SessionList[0].SessionStartTime
        formData.data.cycleSession.endTime = res.d.SessionList[0].SessionEndTime
        formData.data.cycleSession.TotalCount = res.d.SessionList[0].TotalCount
        formData.data.cycleSession.OverCount = res.d.SessionList[0].OverCount
        formData.data.cycleSession.initialTotalCount = res.d.SessionList[0].TotalCount
        break
    }
    formData.IsSignLimit = res.d.IsSignLimit
    formData.SignLimitCount = res.d.SignLimitCount
    formData.SingleSignCount = res.d.SingleSignCount
    formData.IsNeedCardType = res.d.IsNeedCardType
    formData.IsAllCardType = res.d.IsAllCardType
    if (formData.IsNeedCardType) {
      formData.MallCardTypeIDList = res.d.MallCardTypeIDList
      formData.MallCardTypeName = res.d.MallCardTypeName
      memberCardList.value.forEach((element: any) => {
        element.select = false
        formData.MallCardTypeIDList.forEach(ele => {
          if (element.ID == ele) {
            element.select = true
            return
          }
        })
      })
    }
    formData.IsNeedFee = res.d.IsNeedFee
    formData.PayType = res.d.PayType
    formData.TotalAmount = res.d.TotalAmount
    formData.PayAmount = res.d.PayAmount
    formData.DeductionBonus = res.d.DeductionBonus
    if (formData.IsNeedFee) {
      payTypeList.forEach(element => {
        element.select = element.type === formData.PayType
        formData.data.payTypeStr = element.type === formData.PayType ? element.name : formData.data.payTypeStr
      })
      switch (formData.PayType) {
        case 1:
          formData.data.bonusPayData.DeductionBonus = formData.DeductionBonus
          break
        case 2:
          formData.data.amountPayData.PayAmount = formData.PayAmount
          break
        case 3:
          formData.data.mixPayData.DeductionBonus = formData.DeductionBonus
          formData.data.mixPayData.PayAmount = formData.PayAmount
          formData.data.mixPayData.TotalAmount = formData.TotalAmount
          break
      }
    }

    formData.IsSupportRefund = res.d.IsSupportRefund
    formData.RefundDateType = res.d.RefundDateType
    formData.IsAutoExpiredRefund = res.d.IsAutoExpiredRefund
    if (formData.IsSupportRefund) {
      refundTypeList[0].select = formData.RefundDateType == 2
      refundTypeList[1].select = formData.IsAutoExpiredRefund
      formData.data.payRefundStr = refundTypeList[0].select ? '随意退' : ''
      formData.data.payRefundStr += refundTypeList[1].select ? (refundTypeList[0].select ? '/过期自动退' : '过期自动退') : ''
    }

    formData.CVRID = res.d.CVRID
    formData.CVRNo = res.d.CVRNo
    formData.CVRName = res.d.CVRName
    formData.CVTypeID = res.d.CVTypeID
    formData.CVTypeName = res.d.CVTypeName
    formData.PICMID = res.d.PICMID
    formData.data.coupon.TotalQuantity = res.d.TotalQuantity
    formData.data.coupon.TotalRemaindQuantity = res.d.TotalRemaindQuantity
    formData.data.coupon.RemaindCount = res.d.RemaindCount
    console.log(formData)
  }
}
const multipleSessionValidator = (val: any) => {
  if (val.length > 0) {
    return Promise.resolve()
  } else {
    return Promise.reject('请新增场次')
  }
}
const formDataSubmit = (isStaging: boolean) => {
  formDataForm.value.validate().then(({ valid, errors }: any) => {
    if (valid) {
      register(isStaging)
    } else {
      console.log('error submit!!', errors)
    }
  })
}
const register = async (isStaging: boolean) => {
  if (isRegistering.value) {
    return
  }
  isRegistering.value = true
  showToast.loading(isStaging ? '暂存中...' : '提交中...')
  var req = JSON.parse(JSON.stringify(formData))
  delete req.data
  req.IsStaging = isStaging

  switch (formData.SessionType) {
    case 1:
      if ((isEdit.value || isPerfect.value) && req.SessionList.length > 0) {
        req.SessionList[0].OperateCount = Number(formData.data.singleSession.TotalCount) - Number(formData.data.singleSession.initialTotalCount)
        if (isPerfect.value) {
          req.SessionList[0].SessionStartDate = formData.data.singleSession.SessionDate
          req.SessionList[0].SessionEndDate = formData.data.singleSession.SessionDate
          req.SessionList[0].SessionStartTime = formData.data.singleSession.SessionDate + ' ' + formData.data.singleSession.SessionStartTime + ':00'
          req.SessionList[0].SessionEndTime = formData.data.singleSession.SessionDate + ' ' + formData.data.singleSession.SessionEndTime + ':00'
          req.SessionList[0].EnterStartTime = formData.data.singleSession.SessionDate + ' ' + formData.data.singleSession.EnterStartTime + ':00'
          req.SessionList[0].EnterEndTime = formData.data.singleSession.SessionDate + ' ' + formData.data.singleSession.EnterEndTime + ':00'
        }
      } else {
        req.SessionList.push({
          SessionStartDate: formData.data.singleSession.SessionDate,
          SessionEndDate: formData.data.singleSession.SessionDate,
          SessionStartTime: formData.data.singleSession.SessionDate + ' ' + formData.data.singleSession.SessionStartTime + ':00',
          SessionEndTime: formData.data.singleSession.SessionDate + ' ' + formData.data.singleSession.SessionEndTime + ':00',
          EnterStartTime: formData.data.singleSession.SessionDate + ' ' + formData.data.singleSession.EnterStartTime + ':00',
          EnterEndTime: formData.data.singleSession.SessionDate + ' ' + formData.data.singleSession.EnterEndTime + ':00',
          TotalCount: formData.data.singleSession.TotalCount,
        })
      }
      break
    case 2:
      req.SessionList = []
      formData.data.multipleSession.forEach((ele: any) => {
        let data = {
          SessionStartDate: ele.SessionDate,
          SessionEndDate: ele.SessionDate,
          SessionStartTime: ele.SessionDate + ' ' + ele.SessionStartTime + ':00',
          SessionEndTime: ele.SessionDate + ' ' + ele.SessionEndTime + ':00',
          EnterStartTime: ele.SessionDate + ' ' + ele.EnterStartTime + ':00',
          EnterEndTime: ele.SessionDate + ' ' + ele.EnterEndTime + ':00',
          TotalCount: ele.TotalCount,
        }
        if (isEdit.value || isPerfect.value) {
          if (ele.SessionID) {
            data.SessionID = ele.SessionID
            data.IsDelete = ele.IsDelete
          }
          data.OperateCount = Number(ele.TotalCount) - Number(ele.initialTotalCount)
        }
        req.SessionList.push(data)
      })
      if ((isEdit.value || isPerfect.value) && formData.data.deleteMultipleSession.length > 0) {
        formData.data.deleteMultipleSession.forEach((ele: any) => {
          ele.SessionStartDate = ele.SessionDate
          ele.SessionEndDate = ele.SessionDate
          ele.SessionStartTime = ele.SessionDate + ' ' + ele.SessionStartTime + ':00'
          ele.SessionEndTime = ele.SessionDate + ' ' + ele.SessionEndTime + ':00'
          ele.EnterStartTime = ele.SessionDate + ' ' + ele.EnterStartTime + ':00'
          ele.EnterEndTime = ele.SessionDate + ' ' + ele.EnterEndTime + ':00'
          req.SessionList.push(ele)
        })
      }
      break
    case 3:
      if ((isEdit.value || isPerfect.value) && req.SessionList.length > 0) {
        req.SessionList[0].OperateCount = Number(formData.data.cycleSession.TotalCount) - Number(formData.data.cycleSession.initialTotalCount)
        if (isPerfect.value) {
          req.SessionList[0].SessionStartDate = formData.data.cycleSession.SessionStartDate
          req.SessionList[0].SessionEndDate = formData.data.cycleSession.SessionEndDate
          req.SessionList[0].SessionStartTime = formData.data.cycleSession.startTime
          req.SessionList[0].SessionEndTime = formData.data.cycleSession.endTime
        }
      } else {
        req.SessionList.push({
          sessionStartDate: formData.data.cycleSession.SessionStartDate,
          sessionEndDate: formData.data.cycleSession.SessionEndDate,
          SessionStartTime: formData.data.cycleSession.startTime,
          SessionEndTime: formData.data.cycleSession.endTime,
          TotalCount: formData.data.cycleSession.TotalCount,
        })
      }
      break
  }
  // if (tCount > Number(formData.data.coupon.TotalRemaindQuantity)) {
  //   showToast.warn('场次名额不能大于入场券可投放库存数')
  //   return
  // }
  if (formData.IsNeedFee) {
    switch (formData.PayType) {
      case 1:
        req.DeductionBonus = formData.data.bonusPayData.DeductionBonus
        break
      case 2:
        req.PayAmount = formData.data.amountPayData.PayAmount
        break
      case 3:
        req.TotalAmount = formData.data.mixPayData.TotalAmount
        req.PayAmount = formData.data.mixPayData.PayAmount
        req.DeductionBonus = formData.data.mixPayData.DeductionBonus
        break
    }
  }
  const res: any = await activityRegister(req)
  if (res.m === 1) {
    showToast.success(isStaging ? '暂存成功' : '提交成功')
    use_Router.back()
  } else {
    showToast.warn(res.e)
  }
  isRegistering.value = false
}
onMounted(() => {
  // 初始进入后加载数据
  isEdit.value = router.query.d == 'edit'
  isCheck.value = router.query.d == 'check'
  isPerfect.value = router.query.d == 'perfect'
  actId.value = router.query.id ? router.query.id : ''
  getCategory()
  getMemberCardList()
  console.log(useUserStore().mid)
  console.log(useUserStore().sid)
  getScaler()
  if (actId.value) {
    getInfo()
  }
})
</script>
<style lang="scss" scoped>
.bg {
  height: 8vh;
}

.pg {
  margin: 12px;
  .label-tit {
    font-size: 14px;
    color: #333;
    font-weight: 500;
    .required {
      color: #fa2c19;
      margin-right: 4px;
    }
    &.mar {
      margin: 10px 0 10px 16px;
    }
    &.item-clr {
      color: #606267;
      font-weight: 400;
    }
    .tips {
      font-size: 10px;
      color: #e6a23c;
      font-weight: 400;
      max-width: 170px;
      margin-top: 5px;
      &.wdt {
        max-width: 100%;
      }
      &.rt {
        max-width: 100%;
        text-align: right;
        margin-top: -15px;
      }
    }
  }

  .body-rig {
    color: #616268;
    display: flex;
    align-items: center;
    justify-content: end;
    &.empty {
      color: #c0c4cc;
    }
    &.center {
      margin-top: 25%;
    }
    ::v-deep .nut-uploader .nut-uploader__preview {
      margin-right: 0;
    }
  }
  .upload-lay {
    position: relative;
    width: 90px;
    height: 90px;
    .upload-lay-del {
      position: absolute;
      top: 0;
      right: 0;
    }
    .upload-lay-img {
      position: absolute;
      left: 0;
      bottom: 0;
    }
  }
  .editor-img-lay {
    position: relative;
    margin-top: 20px;
    .editor-img {
      max-width: 100%;
    }
    .editor-del {
      position: absolute;
      width: 20px;
      height: 20px;
      top: 0;
      right: 0;
    }
  }

  .editor-top {
    display: flex;
    justify-content: space-between;
    padding: 20px 20px 15px;
    align-items: baseline;
    .etr-tit {
      font-size: 16px;
      color: #1a1a1a;
    }
    .etr-txt {
      font-size: 14px;
      color: #808080;
      &.blue {
        color: #3aa0ff;
      }
    }
  }
  .textarea-bg {
    background: #f4f4f4;
    border-radius: 16px;
    padding: 10px !important;
  }
  .session-pop-tit {
    font-size: 16px;
    color: #444444;
    text-align: center;
    line-height: 32px;
    font-weight: 500;
    margin-top: 20px;
  }

  .session-bg {
    width: 120px;
    background: #efefef;
    border-radius: 8px;
    text-align: center;
    padding: 10px 5px;
    &.cur {
      color: #606266;
    }
    &.list {
      width: 100%;
      border-radius: 8px;
      color: #606267;
      padding: 10px;
      line-height: 24px;
    }
    &.pop {
      width: 75%;
      border-radius: 8px;
      color: #606267;
      padding: 10px;
      margin-bottom: 10px;
    }
    .list-txt {
      font-size: 14px;
      color: #616268;
      font-weight: 400;
      margin-right: 5px;
      &.mar {
        margin-right: 30px;
      }
    }
  }
  .session-more {
    font-size: 14px;
    color: #37abfd;
    text-align: center;
    font-weight: 400;
    width: 100%;
    text-align: center;
    margin-top: 10px;
  }
  .session-add-bt {
    background: #37aafc21;
    border-radius: 40px;
    font-size: 14px;
    color: #37acfe;
    text-align: center;
    font-weight: 500;
    width: 100%;
    padding: 10px 0;
    &.srt {
      width: 80%;
    }
  }
  .quan-lay {
    position: relative;
    background: #f4f4f4;
    border-radius: 16px;
    padding: 10px;
    .quan-del {
      position: absolute;
      top: 0;
      right: 0;
      width: 28px;
      height: 28px;
      border-radius: 0 16px 0 42px;
      background: #e5e5e5;
      display: flex;
      align-items: center;
      justify-content: center;

      .icon {
        color: #303133;
        font-size: 10px;
        margin: 0 0 5px 5px;
      }
    }
    .quan-img {
      margin-right: 10px;
    }
    .quan-txt {
      color: #333333;
      font-weight: 500;
      margin-bottom: 5px;
      font-size: 14px;
      &.grey {
        color: #606267;
        font-weight: 400;
      }
      &.s {
        font-size: 12px;
        color: #606267;
        font-weight: 400;
      }
    }
    .quan-line {
      width: 100%;
      height: 1px;
      background: #dddddd;
      margin: 15px 0 10px;
    }
  }
  .quan-add-bt {
    background: #37aafc21;
    border-radius: 40px;
    font-size: 14px;
    color: #37acfe;
    text-align: center;
    font-weight: 500;
    width: 100%;
    padding: 10px 0;
    &.editor {
      width: 100px;
      margin: 0 10px;
    }
  }
  .popup-lay {
    padding: 30px 10px;
    ::v-deep .nut-cell-group__wrap {
      box-shadow: none;
    }
    .checkbox-item {
      margin-bottom: 10px;
    }
    .pop-tit {
      color: #333;
      text-align: center;
      font-weight: 500;
      margin-bottom: 25px;
      padding: 0 20px;
    }
    &.session-lay {
      padding: 0 10px 30px;
    }
    .session-pop-list {
      height: 300px;
      overflow: scroll;
    }
    .session-bt {
      background: #e5e5e5;
      border-radius: 20px;
      width: 100%;
      padding: 10px 0;
      font-size: 14px;
      color: #444;
      text-align: center;
      margin: 20px 20px 0 0;
      &.blue {
        background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
        color: #fff;
        margin-right: 0px;
      }
    }
    .popup-bt {
      width: 100%;
      background: #efefef;
      border-radius: 8px;
      font-size: 14px;
      color: #606266;
      text-align: center;
      font-weight: 400;
      padding: 10px 0;
      margin-bottom: 15px;
      &.select {
        background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
        color: #fff;
      }
      &.confirm {
        border-radius: 20px;
        margin: 30px 0 15px;
      }
    }
  }
  .pay-input {
    width: 120px;
    background: #efefef;
    border-radius: 8px;
    margin: 0 10px;
    padding: 3px;
    &.s {
      width: 80px;
    }
    &.dis {
      background: #ccc;
    }
  }
  .list-item {
  }
  ::v-deep {
    input::placeholder {
      color: #c0c4cc;
    }
  }
}
.bottom-lay {
  .btm-bt {
    background: #e5e5e5;
    border-radius: 20px;
    width: 100%;
    padding: 10px 0;
    font-size: 14px;
    color: #444;
    text-align: center;
    margin: 20px 0;
    &.blue {
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
      color: #fff;
      margin: 20px 0 20px 10px;
    }
  }
}
.ellipsis {
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  width: 150px;
  text-align: end;
}
</style>
