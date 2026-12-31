<template>
  <div style="padding: 10px">
    <el-container style="background: #fff">
      <el-header>
        <h1>新增美团点评团单</h1>
        <el-divider />
      </el-header>
      <el-main>
        <el-form :disabled="pgtype === 'see'" label-width="170" ref="ruleFormRef" :model="searchHeaders" :rules="rules">
          <h1>基础信息</h1>
          <el-form-item label="团单类型：" prop="productType">
            <el-radio-group :disabled="pgtype !== 'add' && pgtype !== 'copy'" v-model="searchHeaders.productType"
              @change="productTypeChangeHandler">
              <el-radio :value="2">代金券</el-radio>
              <el-radio :value="1">团购</el-radio>
            </el-radio-group>
          </el-form-item>
          <template v-if="searchHeaders.productType === 2">
            <el-form-item label="代金券种类：" prop="voucherType">
              <el-radio-group :disabled="pgtype !== 'add' && pgtype !== 'copy'" v-model="searchHeaders.voucherType">
                <el-radio :value="1">单品单类</el-radio>
                <el-radio :value="2">多品多类</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="代金券面值（元）：" prop="originalPrice">
              <el-row :gutter="20">
                <el-col :span="5">
                  <el-input-number :precision="2" :min="0.01" :max="1000000" style="width: 100px"
                    controls-position="right" placeholder="请输入" v-model="searchHeaders.originalPrice"></el-input-number>
                </el-col>
                <el-col :span="19">
                  <el-text type="info">注:依照美团点评平台审核规则，代金券需满足0.01≤面值范围<=1000000</el-text>
                </el-col>
              </el-row>
            </el-form-item>
            <el-form-item label="代金券售价（元）：" prop="salePrice">
              <el-row :gutter="20">
                <el-col :span="5"> <el-input-number :precision="2" :min="0.01" :max="1000000" style="width: 100px"
                    controls-position="right" placeholder="请输入" v-model="searchHeaders.salePrice"></el-input-number>
                </el-col>
                <el-col :span="19">
                  <el-text type="info">注：依照美团点评平台审核规则，代金券需满足0.01≤面值范围<=1000000</el-text>
                </el-col>
              </el-row>
            </el-form-item>
            <el-form-item label="代金券名称：" prop="productName">
              <span>{{ searchHeaders.salePrice }}抵扣{{ searchHeaders.originalPrice }}元代金券</span>
              <el-text style="margin-left: 35px" type="info">注：依照美团点评平台审核规则，代金券使用【代金券售价】抵【代金券面值】作为代金券名称</el-text>
            </el-form-item>
          </template>
          <template v-else>
            <el-form-item label="商品搭配：" prop="serviceDetails">
              <el-col v-for="(items, index) in searchHeaders.serviceDetails" :key="index">
                <div style="background: #f4f4f4; padding: 12px" class="marbtm" v-if="items.units?.length">
                  <el-col>
                    <el-select class="marbtm" style="width: 100px" v-model="items.optionalCount"
                      @change="originalePriceHandler($event, 'select', index)">
                      <el-option v-for="item in items.optionsArr" :key="item.value" :label="item.label"
                        :value="item.value" />
                    </el-select>
                  </el-col>
                  <el-col class="marbtm"
                    v-if="items.units?.length != 1 && items.optionalCount !== items.units?.length"><el-text>可重复选择一项服务</el-text>
                    <el-switch v-model="items.repeatable"
                      @change="originalePriceHandler($event, 'swithc', index)" /></el-col>
                  <el-col class="marbtm" v-for="(item, indexs) in items.units" :key="indexs">
                    <el-input :max="20" v-model="item.projectName" class="marrig" style="width: 100px"
                      placeholder="单品名称"></el-input>
                    <el-input-number controls-position="right" :min="1" :precision="0" v-model="item.amount"
                      class="marrig" style="width: 100px" placeholder="请输入"></el-input-number>
                    <el-select class="marrig" style="width: 100px" v-model="item.unit">
                      <el-option v-for="item in seavicedetailUnit" :key="item.value" :label="item.label"
                        :value="item.value" />
                    </el-select>
                    <el-input-number @change="tuanBtnsHanlder('input', [index, indexs])" :precision="2" :min="0.01"
                      :max="999999.99" controls-position="right" v-model="item.price" class="marrig"
                      style="width: 130px" placeholder="请输入"></el-input-number>元
                    <el-button @click="tuanBtnsHanlder('delete', [index, indexs])" type="primary">删除</el-button>
                  </el-col>
                  <el-button @click="tuanBtnsHanlder('addItem', index)" type="primary" icon="Plus">添加单品</el-button>
                </div>
              </el-col>
              <el-col>
                <el-button @click="tuanBtnsHanlder('addGroup', null)" type="primary" icon="Plus">再加一组</el-button>
              </el-col>
              <el-col>
                <el-text>{{ searchHeaders.serviceDetailsDesc }}</el-text>
              </el-col>
            </el-form-item>
            <el-form-item label="团购售价（元）：" prop="salePrice">
              <el-row :gutter="20">
                <el-col :span="5"> <el-input-number :precision="2" :min="0.01" style="width: 100px"
                    controls-position="right" placeholder="请输入" v-model="searchHeaders.salePrice"></el-input-number>
                </el-col>
                <el-col :span="19">
                  <el-text type="info">注：依照美团点评平台审核规则，团购券需满足0.01≤面值范围</el-text>
                </el-col>
              </el-row>
            </el-form-item>
            <el-form-item label="团购名称：" prop="productName">
              <el-input :maxlength="25" style="width: 200px" placeholder="请输入团购名称"
                v-model="searchHeaders.productName"></el-input>
              <el-text style="margin-left: 20px"
                type="info">注：依照美团点评平台审核规则，不可出现绝对化词汇，例如：国家级、最高级、最佳、顶级、极品、第一品牌等</el-text>
              <el-col><el-text type="danger">根据美团侧命名要求，团购名称中不得出现价格信息</el-text></el-col>
            </el-form-item>
          </template>
          <el-form-item :label="`${typeName[searchHeaders.productType]}头图：`" prop="images">
            <mc-Upload :setting="{
              minWidth: 640,
              minHeight: 360,
              fileList: imageFileList,
              size: 5,
              accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif',
              fileType: 1,
              listType: 'picture-card',
              tip: '',
              autoUpload: true,
              limit: 5,
              isSquare: false,
              showMain: true,
            }" @change="handleImage($event, 'images', 0)"></mc-Upload>
            <el-col>
              <el-text type="info">图片上传说明：</el-text>
            </el-col>
            <el-col :span="22">
              <el-text type="info"> （1）最多上传5张图片,图片大小<el-text type="warning">不超过5M</el-text>，建议分辨率不低于<el-text
                  type="warning">640*360px</el-text>，推荐图片比例16:9；</el-text>
            </el-col>
            <el-col :span="22"><el-text type="info">（2）图片清晰美观，不包含第三方水印、无拉伸变形无白边。图片素材内有关限制条款的文字必须清晰可见，不得过小过偏；</el-text>
            </el-col>
            <el-col :span="22"><el-text type="info"> （3）为避免手机呈现遮挡，建议上传的头图中，将品牌及金额等重要信息居中；</el-text> </el-col>
            <el-col :span="22"><el-text type="info"> （4）如体现商家logo、商家名称，需与企业号主体名称或品牌一致，不得盗用他人商标；</el-text> </el-col>
            <el-col :span="22"><el-text type="info">（5）不得使用仿冒官方的词汇或logo元素，如“美团同款”、“官方推荐”等。</el-text> </el-col>
          </el-form-item>
          <el-form-item label="图文详情:" props="richTexts" required>
            <el-row :gutter="2">
              <el-col :span="14"><el-button @click="addRichTextBtnsHandler('text')" type="primary" icon="Plus">
                  添加文字介绍</el-button></el-col>
              <el-col :span="6"><el-button @click="addRichTextBtnsHandler('img')" type="primary" icon="Plus">
                  添加图片介绍</el-button></el-col>
            </el-row>
          </el-form-item>
          <el-form-item v-for="(item, index) in searchHeaders.richTexts" :key="index">
            <el-row :gutter="20">
              <el-col :span="18" v-if="item.type === 1">
                <WangEditor style="width: 400px" :height="'50px'" :mode="toolbarMode" :toolConfig="toolbarConfig"
                  v-model="item.data" />
              </el-col>
              <el-col :span="18" v-else>
                <mc-Upload :setting="{
                  fileList: item.fileList,
                  minWidth: searchHeaders.productType === 2 ? 640 : 480,
                  minHeight: searchHeaders.productType === 2 ? 400 : 480,
                  maxWidth: 10000,
                  maxHeight: 10000,
                  size: searchHeaders.productType === 2 ? 10 : 5,
                  accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif',
                  fileType: 1,
                  listType: 'picture-card',
                  tip: '',
                  autoUpload: true,
                  limit: 1,
                  isSquare: false,
                  showMain: false,
                }" @change="handleImage($event, 'ritch', index)" style="width: 400px"></mc-Upload>
              </el-col>
              <el-col :span="4">
                <el-button @click="handlerRichTextsBtns(index, 'up')" :disabled="index === 0" style="margin-left: 12px"
                  link>上移</el-button>
                <el-button @click="handlerRichTextsBtns(index, 'down')"
                  :disabled="index === searchHeaders.richTexts?.length - 1" link>下移</el-button>
                <el-button @click="handlerRichTextsBtns(index, 'delete')" link>删除</el-button>
              </el-col>
            </el-row>
          </el-form-item>
          <el-form-item label-width="160">
            <el-col>
              <el-text type="info">图文详情说明：</el-text>
            </el-col>
            <template v-if="searchHeaders.productType === 2">
              <el-col :span="22">
                <el-text type="info"> （1）每张图片像素至少为<el-text
                    type="warning">640*400px</el-text>，最大不得超过10000*10000px，<el-text
                    type="warning">建议将长图切成多张图片上传，</el-text>每张图片大小不超过10M；</el-text>
              </el-col>
              <el-col :span="22"><el-text type="info">（2）最多可添加30张图片，但所有图片像素加起来不可超过1亿像素（像素=长*宽）；</el-text> </el-col>
              <el-col :span="22"><el-text type="info"> （3）文字不超过1000字，文字与图片内容须保持一致。</el-text> </el-col>
            </template>
            <template v-else>
              <el-col :span="22">
                <el-text type="info"> （1）建议图片比例为<el-text type="warning">16:9</el-text>，且宽高均大于<el-text
                    type="warning">480px,大小5M以内</el-text></el-text>
              </el-col>
              <el-col :span="22"><el-text type="info">（2）保证图片的真实性，不可使用其他商户图片，图片上不添加任何导向性文字，详见<el-link target="_blank"
                    href="https://rules-center.meituan.com/rules-detail/97?commonType=3 " type="primary"
                    underline>《到店综合业务商户信息发布规范》。</el-link></el-text>
              </el-col>
            </template>
          </el-form-item>
          <el-form-item label="补充信息：" prop="textArea">
            <el-input style="width: 400px" type="textarea" :rows="4" placeholder="请填写对服务内容的补充说明"
              v-model="searchHeaders.textArea"></el-input>
          </el-form-item>
          <el-form-item label="核销方：" prop="verification">
            <el-radio-group v-model="searchHeaders.verification">
              <el-radio :value="2">项目核销</el-radio>
              <el-radio :value="3">商户核销</el-radio>
              <div v-if="searchHeaders.verification === 3"
                style="display: flex; align-items: center; justify-content: center">
                <el-text type="primary" @click="handleChooseShops">已选择{{ searchHeaders.joinShops?.length
                }}家商户,点击修改</el-text>
                <el-button style="margin-left: 10px" size="small" type="primary" :icon="Upload"
                  @click="dialogObj.shopUploadDiaObj.show = true">导入核销商户</el-button>
              </div>
            </el-radio-group>
            <el-col>
              <el-text type="danger">美团点评平台规则不支持核销方名称中带有特殊字符，因此核销方名称中特殊字符将自动过滤不展示于C端</el-text>
            </el-col>
          </el-form-item>
          <el-row align="middle">
            <el-col :span="1.8">
              <h1>购买须知：</h1>
            </el-col>
            <el-col :span="22"><el-text type="info">请务必确保团单上下文信息一致。如消费者有质疑，以“购买须知”为准。</el-text></el-col>
          </el-row>
          <el-form-item label="库存类型：" porp="stockType">
            <el-radio-group v-model="searchHeaders.stockType">
              <el-radio :value="2">限库存</el-radio>
              <el-radio :value="1">不限库存</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item v-if="searchHeaders.stockType === 2" label-width="290" label="团单库存数量（份）">
            <el-input-number :min="1" :precision="0" controls-position="right" tyle="width: 200px"
              placeholder="请输入团单库存数量（份）" v-model="searchHeaders.stockAmount"></el-input-number>
          </el-form-item>
          <el-form-item label="售卖开始时间：" prop="saleDateType" :disabled="searchHeaders.approvalStatus > 1">
            <el-radio-group v-model="searchHeaders.saleDateType">
              <el-radio :value="1">审核通过立即售卖</el-radio>
              <el-radio :value="2">指定时间售卖</el-radio>
            </el-radio-group>
            <el-date-picker value-format="YYYY-MM-DD" format="YYYY-MM-DD" v-if="searchHeaders.saleDateType == 2"
              style="margin-left: 12px" v-model="searchHeaders.saleBeginDate" type="date" placeholder="请选择" />
            <el-col>
              <el-text type="info">注：提交团单后，“售卖开始时间”无法更改，请务必确认好后再填写；</el-text>
            </el-col>
          </el-form-item>
          <el-form-item label="售卖结束时间：" prop="saleEndDateType">
            <el-radio-group v-model="searchHeaders.saleEndDateType">
              <el-radio :value="1">自动延期保持售卖</el-radio>
              <el-radio :value="2">指定时间结束售卖</el-radio>
            </el-radio-group>
            <el-date-picker value-format="YYYY-MM-DD" format="YYYY-MM-DD" v-if="searchHeaders.saleEndDateType == 2"
              style="margin-left: 12px" v-model="searchHeaders.saleEndDate" type="date" placeholder="请选择" />
          </el-form-item>
          <el-form-item label="提前预热：" prop="useWarmUpTime">
            <el-radio-group v-model="searchHeaders.useWarmUpTime">
              <el-radio :value="false">否</el-radio>
              <el-radio :value="true">是</el-radio>
            </el-radio-group>
            <el-date-picker value-format="YYYY-MM-DD HH:mm:ss" format="YYYY-MM-DD HH:mm:ss"
              v-if="searchHeaders.useWarmUpTime" style="margin-left: 12px" v-model="searchHeaders.warmUpTime"
              type="datetime" placeholder="请选择" />
            <el-col>
              <el-text type="info">可在团单开售时间之前，提前在项目页面中展示，最终预热开始时间以团单审核通过时间为准</el-text>
            </el-col>
          </el-form-item>
          <el-form-item label="定时释放库存：" prop="timeStocks" :disabled="searchHeaders.approvalStatus > 1">
            <el-button type="primary" @click="operationBtnsHandler('add', '')" icon="Plus">新建释放规则</el-button>
          </el-form-item>
          <el-form-item label="" v-if="searchHeaders.timeStocks?.length">
            <el-table style="width: 400px" center :data="searchHeaders.timeStocks" stripe highlight-current-row>
              <el-table-column width="200" label="每日释放时间" property="times">
                <template v-slot="scope"> {{ scope.row.startTime }} - {{ scope.row.endTime }} </template>
              </el-table-column>
              <el-table-column label="释放量" property="stockValue" />
              <el-table-column label="操作" width="150" property="Id">
                <template v-slot="scope">
                  <el-space wrap :size="16">
                    <el-button :disabled="searchHeaders.approvalStatus > 1 && pgtype !== 'copy'"
                      @click="operationBtnsHandler('edit', scope.$index)" link type="primary">编辑</el-button>
                    <el-button :disabled="searchHeaders.approvalStatus > 1 && pgtype !== 'copy'"
                      @click="operationBtnsHandler('delete', scope.$index)" link type="primary">删除</el-button>
                  </el-space>
                </template>
              </el-table-column>
              <el-col>
                <el-text type="info">注：提交团单后，“定时释放库存规则”无法更改，请务必确认好后再填写;</el-text>
              </el-col>
            </el-table>
          </el-form-item>
          <el-form-item :label="`${typeName[searchHeaders.productType]}使用有效期：`" prop="effectiveDate">
            <el-radio-group v-model="searchHeaders.effectiveDate.type">
              <el-radio :value="2">相对时间</el-radio>
              <el-radio :value="1">指定时间</el-radio>
            </el-radio-group>
            <el-col v-if="searchHeaders.effectiveDate.type == 2"> 用户购买后 &ensp;<el-input-number :min="1" :precision="0"
                controls-position="right" v-model="searchHeaders.effectiveDate.number"></el-input-number> &ensp;天内有效
            </el-col>
            <el-col v-else> <el-date-picker value-format="YYYY-MM-DD" format="YYYY-MM-DD"
                v-model="dateRange.effectiveDate" type="daterange" range-separator="至" start-placeholder="开始时间"
                end-placeholder="结束时间" /> </el-col>
            <el-col>
              <el-text type="info">注：有效期的变更不会改变已购买用户的券的使用有效期</el-text>
            </el-col>
          </el-form-item>
          <el-form-item label="使用时段限制：" prop="exceptDateType">
            <el-radio-group v-model="searchHeaders.exceptDateType">
              <el-radio :value="1">全部时间可用</el-radio>
              <el-radio :value="2">部分时间不可用</el-radio>
            </el-radio-group>
            <el-col>
              <div v-if="searchHeaders.exceptDateType === 2" style="background: #f4f4f4; padding: 12px 0">
                <el-form-item label-width="12">
                  <el-text type="warning">提醒：法定节假日按照当年国家规定，非法定节日仅限节日当天 </el-text>
                </el-form-item>
                <el-col>
                  <el-form-item label="每周不可用时间：">
                    <el-checkbox-group v-model="searchHeaders.exceptWeekdayList">
                      <el-checkbox v-for="item in weekList" :key="item.value" :value="item.value">
                        {{ item.label }}
                      </el-checkbox>
                    </el-checkbox-group>
                  </el-form-item>
                </el-col>
                <el-form-item label="节假日不可用时间：">
                  <el-checkbox-group v-model="searchHeaders.exceptHolidayList">
                    <el-checkbox v-for="item in holidaysArr" :key="item.value" :value="item.value">
                      {{ item.label }}
                    </el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
                <el-form-item label="自定义不可用时间：">
                  <el-col style="margin-bottom: 12px" v-for="(item, index) in searchHeaders.exceptDateList"
                    :key="index">
                    <el-row :gutter="20">
                      <el-col :span="10">
                        <el-date-picker value-format="YYYY-MM-DD" format="YYYY-MM-DD" style="width: 300px"
                          v-model="item.dateRange" type="daterange" range-separator="至" start-placeholder="开始时间"
                          end-placeholder="结束时间" />
                      </el-col>
                      <el-col :span="4">
                        <el-button @click="exceptDateBtnsHandler('delete', index)" link type="primary">删除</el-button>
                      </el-col>
                    </el-row>
                  </el-col>
                </el-form-item>
                <el-form-item label-width="170">
                  <el-button @click="exceptDateBtnsHandler('add', 0)" icon="Plus" type="primary">添加时间</el-button>
                </el-form-item>
              </div>
            </el-col>
          </el-form-item>
          <el-form-item label="可否与其他优惠同享：" prop="promotion.type">
            <el-radio-group v-model="searchHeaders.promotion.type">
              <div>
                <el-radio :value="1">不可与其他优惠同享</el-radio>
                <div>
                  <el-radio :value="2">可与其他优惠同享</el-radio>
                </div>
                <div>
                  <el-radio :value="3">可与 &ensp;<el-input v-model="searchHeaders.promotion.text" style="width: 200px"
                      placeholder="例如会员卡，店内88折"></el-input> &ensp;优惠同享，但不再与其他优惠同享</el-radio>
                </div>
              </div>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="团购管理员联系人：" prop="admin.contact">
            <el-input v-model="searchHeaders.admin.contact" style="width: 200px" placeholder="请输入"></el-input>
          </el-form-item>
          <el-form-item label="团购管理员联系方式：" prop="admin.contact_info">
            <el-input v-model="searchHeaders.admin.contact_info" style="width: 200px" placeholder="请输入"></el-input>
          </el-form-item>
          <el-form-item label="是否需要预约：" prop="reservation.need">
            <el-radio-group v-model="searchHeaders.reservation.need">
              <el-radio :value="true">是</el-radio>
              <el-radio :value="false">否</el-radio>
            </el-radio-group>
            <el-col v-if="searchHeaders.reservation.need">
              <div style="background: #f4f4f4; padding: 12px">
                <el-form-item label-width="120" label="提前预约时间" required>
                  <el-col>
                    <el-button @click="handleReservationClearBtns('a')" type="primary" link>清除</el-button>
                  </el-col>
                  <el-col>
                    <el-radio-group v-model="searchHeaders.reservation.dateType">
                      <el-col>
                        <el-radio :value="1">请您提前
                          <el-input-number :precision="0" :min="1" style="width: 100px" controls-position="right"
                            v-model="searchHeaders.reservation.aDetail.number" placeholder="填写数字"></el-input-number>
                          <el-select style="width: 100px" v-model="searchHeaders.reservation.aDetail.select">
                            <el-option v-for="item in preArr" :key="item.value" :label="item.label"
                              :value="item.value" />
                          </el-select>
                          预约
                        </el-radio>
                      </el-col>
                      <el-col>
                        <el-radio :value="2">
                          <el-input style="width: 110px" v-model="searchHeaders.reservation.bDetail.text"
                            placeholder="如周一至周五"></el-input>
                          请提前
                          <el-input-number :precision="0" style="width: 100px" :min="1" controls-position="right"
                            v-model="searchHeaders.reservation.bDetail.number" placeholder="填写数字"></el-input-number>
                          <el-select style="width: 100px" v-model="searchHeaders.reservation.bDetail.select">
                            <el-option v-for="item in preArr" :key="item.value" :label="item.label"
                              :value="item.value" />
                          </el-select>
                          预约，其余情况无需预约
                        </el-radio>
                      </el-col>
                      <el-col>
                        <el-radio :value="3">
                          <el-input style="width: 110px" v-model="searchHeaders.reservation.cDetail.text1"
                            placeholder="如周一至周五"></el-input>
                          请提前
                          <el-input-number :precision="0" style="width: 100px" :min="1" controls-position="right"
                            v-model="searchHeaders.reservation.cDetail.number1" placeholder="填写数字"></el-input-number>
                          <el-select style="width: 100px" v-model="searchHeaders.reservation.cDetail.select1">
                            <el-option v-for="item in preArr" :key="item.value" :label="item.label"
                              :value="item.value" />
                          </el-select>
                          预约， <el-input style="width: 100px" v-model="searchHeaders.reservation.cDetail.text2"
                            placeholder="如周六日"></el-input>
                          请提前
                          <el-input-number :precision="0" style="width: 100px" :min="1" controls-position="right"
                            v-model="searchHeaders.reservation.cDetail.number2" placeholder="填写数字"></el-input-number>
                          <el-select style="width: 100px" v-model="searchHeaders.reservation.cDetail.select2">
                            <el-option v-for="item in preArr" :key="item.value" :label="item.label"
                              :value="item.value" />
                          </el-select>
                          预约
                        </el-radio>
                      </el-col>
                    </el-radio-group>
                  </el-col>
                </el-form-item>
                <el-form-item label-width="120" label="预约保留情况">
                  <el-col>
                    <el-button @click="handleReservationClearBtns('b')" type="primary" link>清除</el-button>
                  </el-col>
                  <el-col>
                    <el-checkbox v-model="searchHeaders.reservation.keepDetail">预约保留情况请您咨询商家</el-checkbox>
                  </el-col>
                </el-form-item>
                <el-form-item label-width="120" label="改约具体情况">
                  <el-col>
                    <el-button @click="handleReservationClearBtns('c')" type="primary" link>清除</el-button>
                  </el-col>
                  <el-col>
                    <el-radio-group v-model="searchHeaders.reservation.changeDetail.changeType">
                      <el-col>
                        <el-radio :value="1">
                          <el-input-number :precision="0" controls-position="right" :min="1"
                            v-model="searchHeaders.reservation.changeDetail.number"
                            placeholder="填写数字"></el-input-number>
                          <el-select style="width: 100px" v-model="searchHeaders.reservation.changeDetail.select">
                            <el-option v-for="item in preArr" :key="item.value" :label="item.label"
                              :value="item.value" />
                          </el-select>
                          预约
                        </el-radio>
                      </el-col>
                      <el-radio :value="0">改约详情请您咨询商家</el-radio>
                    </el-radio-group>
                  </el-col>
                </el-form-item>
                <el-form-item label-width="120" label="预约时间限制">
                  <el-col>
                    <el-button @click="handleReservationClearBtns('d')" type="primary" link>清除</el-button>
                  </el-col>
                  <el-col>
                    <el-checkbox v-model="searchHeaders.reservation.timeLimitDetail.checkUse">为保证您的消费体验，请您每天
                      <el-time-picker v-model="searchHeaders.reservation.timeLimitDetail.time" style="width: 150px"
                        placeholder="选择时间" format="HH:mm" value-format="HH:mm" />
                      <el-select style="width: 100px" v-model="searchHeaders.reservation.timeLimitDetail.select">
                        <el-option label="前" :value="1" />
                        <el-option label="后" :value="2" />
                      </el-select>
                      预约
                    </el-checkbox>
                  </el-col>
                </el-form-item>
              </div>
            </el-col>
          </el-form-item>
          <el-form-item label="单人购买限制：" prop="saleLimitType">
            <el-radio-group v-model="searchHeaders.saleLimitType">
              <el-radio :value="2">限制</el-radio>
              <el-radio :value="1">不限制</el-radio>
            </el-radio-group>
            <el-col v-if="searchHeaders.saleLimitType === 2">
              单人最多购买数量（张）<el-input-number :min="1" :precision="0" controls-position="right"
                v-model="searchHeaders.saleLimitMax" style="width: 150px" placeholder="请输入"></el-input-number>
            </el-col>
          </el-form-item>
          <el-form-item v-if="checkPermission('mtshop_deal_group_edit')">
            <el-button v-if="searchHeaders.mtId < 1 || pgtype === 'copy'" @click="submitBtns('save')"
              type="primary">保存</el-button>
            <el-button @click="submitBtns('submit')" type="primary">提交团单</el-button>
          </el-form-item>
        </el-form>
      </el-main>
    </el-container>
    <el-dialog title="选择商户" v-model="dialogObj.showShopDialog" width="1200px">
      <iframe id="iframeID" style="width: 100%; min-height: 500px; border: 0 none; overflow-y: auto" :src="iframeURL"
        :key="searchHeaders.mallId" @load="loadHandle"></iframe>
    </el-dialog>
    <el-dialog center title="导入核销商户ID" v-model="dialogObj.shopUploadDiaObj.show">
      <el-divider />
      <el-text v-if="dialogObj.shopUploadDiaObj.data?.length > 0">共导入{{
        dialogObj.shopUploadDiaObj.uploadResult.totalCount
      }}条， 导入成功<el-text type="success">{{ dialogObj.shopUploadDiaObj.uploadResult.successCount }}条</el-text>
        导入失败<el-text type="danger">{{ dialogObj.shopUploadDiaObj.uploadResult.failCount }}条</el-text>
      </el-text>
      <el-text v-else>下载商户列表，上传后覆盖前一份上传记录</el-text>
      <el-table class="martp" v-if="dialogObj.shopUploadDiaObj.data?.length" center
        :data="dialogObj.shopUploadDiaObj.data" stripe highlight-current-row>
        <el-table-column width="180" label="导入失败的商户ID" property="id" />
        <el-table-column width="180" label="导入失败的商户名称" property="name" />
        <el-table-column show-overflow-tooltip width="200" label="失败原因" property="msg" />
      </el-table>
      <template #footer>
        <el-col>
          <el-button @click="handleDialogSaveBtns('godownload')">去下载商户列表</el-button>
        </el-col>
        <el-col class="martp">
          <el-upload key="userupload" action="#" :limit="1" :file-list="dialogObj.shopUploadDiaObj.file" :http-request="(res) => {
            uploadFileHandle(res)
          }
            " ref="uploadEl" accept=".xls,.xlsx,.csv">
            <el-button type="primary" :icon="Upload">上传核销商户ID</el-button>
          </el-upload>
        </el-col>
        <!-- <el-button type="primary" @click="handleDialogSaveBtns('upload')">上传核销商户ID</el-button> -->
      </template>
    </el-dialog>
    <el-dialog title="新增释放规则" v-model="dialogObj.showTimeStocks">
      <el-form label-width="150">
        <el-form-item label="每日释放时间:">
          <el-col>
            <el-time-picker style="width: 300px" v-model="dateRange.timeStocks" is-range range-separator="至"
              start-placeholder="开始时间" end-placeholder="结束时间" format="HH:mm:ss" value-format="HH:mm:ss" />
          </el-col>
        </el-form-item>
        <el-form-item label="释放量:">
          <el-input-number :precision="0" :min="1" controls-position="right"
            v-model="dialogObj.timeStocks.stockValue"></el-input-number>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogObj.showTimeStocks = false">关闭</el-button>
        <el-button type="primary" @click="handleDialogSaveBtns('timeStocks')">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import axios from 'axios'
import { Upload } from '@element-plus/icons-vue'
import WangEditor from '@/components/WangEditor/index.vue'
import checkPermission from '@/utils/permission'
import { dayjs } from 'element-plus'
const route = useRoute()
const router = useRouter()
const ruleFormRef = ref<FormInstance>()
const pgtype = ref<any>(route.query.pgtype || '') //see copy edit
const imageFileList = ref<any>([])
const toolbarConfig = ref(['bold'])
const toolbarMode = ref('simple')
const holidaysArr = ref<any>([])
const dialogObj = ref<any>({
  showTimeStocks: false,
  timeStocksIndex: '',
  timeStocksType: 'add',
  timeStocks: { startTime: '', endTime: '', stockValue: 1 },
  showShopDialog: false,
  shopUploadDiaObj: {
    show: false,
    data: [],
    uploadResult: {},
    file: [],
  },
})
const seavicedetailUnit = ref<any>([
  { value: 1, label: '份' },
  { value: 2, label: '个' },
  { value: 3, label: '只' },
  { value: 4, label: '盒' },
])
const preArr = ref([
  { value: 1, label: '天' },
  { value: 2, label: '小时' },
  { value: 3, label: '分钟' },
])
const typeName = ref<any>({ 2: '代金券', 1: '团购券' })
const weekList = ref([
  { value: 1, label: '周一' },
  { value: 2, label: '周二' },
  { value: 3, label: '周三' },
  { value: 4, label: '周四' },
  { value: 5, label: '周五' },
  { value: 6, label: '周六' },
  { value: 7, label: '周日' },
])
const searchHeaders = ref<any>({
  mallId: route.query.mallID,
  admin: {
    contact: '',
    contact_info: '',
  },
  effectiveDate: {
    beginDate: '',
    endDate: '',
    number: 0,
    type: 1, //1.绝对时间 2:相对
  },
  exceptDateList: [],
  exceptDateType: 1, //1.全部 2.部分
  exceptHolidayList: [],
  exceptWeekdayList: [],
  id: 0,
  mtId: 0,
  images: [],
  joinShops: [],
  productName: '',
  productType: 2, //2代 1 团
  promotion: {
    text: '',
    type: 1, //1.不再与其他优惠同享2,可与其他优惠同享3,可与制定同享，其他不同享
  },
  reservation: {
    aDetail: {
      number: 0,
      select: 1,
    },
    bDetail: {
      number: 0,
      select: 1,
      text: '',
    },
    cDetail: {
      number1: 0,
      number2: 0,
      select1: 1,
      select2: 1,
      text1: '',
      text2: '',
    },
    changeDetail: {
      changeType: 1,
      number: 1,
      select: 1,
    },
    dateType: 1,
    keepDetail: false,
    need: false,
    submit: false, //编辑进去则为true
    timeLimitDetail: {
      select: 1,
      time: '',
      checkUse: false,
    },
  },
  richTexts: [],
  saleBeginDate: '',
  saleDateType: 1, //1.审核通过立即售卖.2指定时间售卖
  saleEndDate: '',
  saleEndDateType: 2, //1.自动延期保持售卖，2.指定时间结束售卖
  saleLimitMax: 1,
  saleLimitType: 1,
  salePrice: 0,
  serviceDetails: [],
  stockAmount: '',
  stockType: 1, //1.不限库存，2.限库存
  textArea: '',
  timeStocks: [],
  useWarmUpTime: 0,
  verification: 2, //2.项目，3:商家
  originalPrice: 1,
  voucherType: 1, //1单，2.多
  warmUpTime: '',
  types: '',
  serviceDetailsDesc: '',
})
const dateRange = ref<any>({
  timeStocks: [],
  exceptDate: [],
  effectiveDate: [],
})
/**
 每一组商品搭配价格计算：
全部可选：总价
x选n，开启可重复：x中最高价乘以n
x选n，没开启可重复：x中价格从高到底前n的几个，价格加起来
（和每组每项里的份数无关）
 */
const originalePriceHandler = (e: any, type: string, index: number) => {
  handlerServiceDetailsArrChange(type, index)
}
const handlerServiceDetailsArrChange = (type: string, indext: number) => {
  const newValue = searchHeaders.value.serviceDetails
  let itemCount = 0
  let allPrice = 0
  newValue.forEach((item: any, index: number) => {
    itemCount += item.units?.length
    if (item.units?.length < 1) {
      newValue.splice(index, 1)
    }
    item.optionsArr = [{ value: item.units?.length, label: '全部可选' }]
    if (item.units?.length > 0) {
      item.units.forEach((itemo: any, index: any) => {
        if (index < item.units?.length - 1) {
          item.optionsArr.push({ value: index + 1, label: `${item.units?.length}选${index + 1}` })
        }
        itemo.amountUnit = `${itemo.amount}${seavicedetailUnit.value?.find((itemd: any) => itemd.value === itemo.unit)?.label}`
      })
    }
    item.optionalCount = type === 'addItem' && indext === index ? item.units?.length : item.optionalCount || item.units?.length
    item.optionalCount = type === 'delete' && indext[0] === index ? item.units?.length : item.optionalCount
    let unitsNew = [...item.units]
    unitsNew.sort((x: any, y: any) => y.price - x.price)
    if (item.optionalCount !== item.units.length) {
      //部分可选的时候
      if (item.repeatable) {
        allPrice += unitsNew[0].price * item.optionalCount
      } else {
        unitsNew = unitsNew.splice(0, item.optionalCount)
        unitsNew.forEach((items: any) => {
          allPrice += items.price
        })
      }
    } else {
      //全部可选
      unitsNew.forEach((items: any) => {
        allPrice += items.price
      })
    }
  })
  const groupCount = newValue.length
  if (searchHeaders.value.productType === 1) {
    searchHeaders.value.originalPrice = allPrice
  }
  console.log(allPrice, 'ddddddd')
  searchHeaders.value.serviceDetailsDesc = `共${groupCount}组,${itemCount}个单品，总价值(原价)${allPrice}元`
}

watch(dateRange.value, (newvalue) => {
  if (newvalue.timeStocks.length) {
    //库存释放时间
    dialogObj.value.timeStocks.startTime = newvalue.timeStocks[0] // dayjs(newvalue.timeStocks[0]).format('HH:mm:ss')
    dialogObj.value.timeStocks.endTime = newvalue.timeStocks[1] // dayjs(newvalue.timeStocks[1]).format('HH:mm:ss')
  }
  if (newvalue.effectiveDate.length) {
    //代金券使用有效期
    searchHeaders.value.effectiveDate.beginDate = newvalue.effectiveDate[0] //  dayjs(newvalue.effectiveDate[0]).format('YYYY-MM-DD')
    searchHeaders.value.effectiveDate.endDate = newvalue.effectiveDate[1] // dayjs(newvalue.effectiveDate[1]).format('YYYY-MM-DD')
  }
})
onMounted(() => {
  getholidays()
  if (!isNullOrEmpty(route.query.id)) {
    //获取配置详情
    getDetailConfig()
  }
})
//获取配置详情
const getDetailConfig = async () => {
  const res: any = await mtGettDetailByIDAPI({ id: route.query.id, mallId: route.query.mallID })
  if (res?.bizCode === 1) {
    res.data.joinShops = res.data.joinShops.map((item: any) => {
      return { ID: item.shopId, Name: item.shopName }
    })
    searchHeaders.value = { ...searchHeaders.value, ...res.data }
    const { reservation } = searchHeaders.value
    imageFileList.value = res.data.images.map((item: any) => {
      return { url: formatImgUrl(item.mcUrl, 640, 360), mtKey: item?.mtKey, filePath: item.mcUrl }
    })
    searchHeaders.value.richTexts.forEach((item: any, index: number) => {
      if (item.type === 2) {
        item.fileList = isNullOrEmpty(item.mcUrl) ? [] : [{ url: formatImgUrl(item.mcUrl, 640, 400), name: '', mtKey: '' }]
      }
    })
    searchHeaders.value.exceptDateList = searchHeaders.value.exceptDateList.map((item: any) => {
      return { from: item.from, to: item.to, dateRange: [item.from, item.to] }
    })

    dateRange.value.effectiveDate = [searchHeaders.value.effectiveDate.beginDate, searchHeaders.value.effectiveDate.endDate]
    //处理个/份盒只
    searchHeaders.value.serviceDetails.forEach((item: any) => {
      item.units.forEach((items: any, index: number) => {
        const { numbers, characters } = separateCharactersAndNumbers(items.amountUnit)
        items.amount = numbers
        items.unit = seavicedetailUnit.value?.find((itemd: any) => itemd.label === characters)?.value
      })
    })
    reservation.timeLimitDetail = isNullOrEmpty(reservation.timeLimitDetail)
      ? {
        select: 1,
        time: '',
        checkUse: false,
      }
      : reservation.timeLimitDetail
    handlerServiceDetailsArrChange('', 0)
    if (pgtype.value === 'copy') {
      searchHeaders.value.images = []
      imageFileList.value = []
      searchHeaders.value.richTexts = []
      searchHeaders.value.saleBeginDate = ''
      searchHeaders.value.saleEndDate = ''
    }
  }
}
const getholidays = async () => {
  const res: any = await mtgetHolidaysAPI({ year: dayjs().year() })
  if (res?.bizCode === 1) {
    holidaysArr.value = res.data?.map((item: any) => {
      item.beginTime = dayjs(item.beginTime).format('YYYY-MM-DD')
      item.endTime = dayjs(item.endTime).format('YYYY-MM-DD')
      const showlabel = item.beginTime === item.endTime ? item.beginTime : `${item.beginTime}至${item.endTime}`
      return { value: item.type, label: `${item.holidayName}(${showlabel})` }
    })
  }
}
const iframeURL = computed(() => {
  return `${config.local}/a/commpage/shop?mallId=${route.query.mallID}&status=1&lng=${searchHeaders.value.joinShops?.length}`
})
function handleImage(e: any, type: string, index: number) {
  console.log(e)
  if (type === 'ritch') {
    searchHeaders.value.richTexts[index].fileList = e.map((item: any) => {
      return { url: item.url, name: item.name }
    })
    searchHeaders.value.richTexts[index].mcUrl = e[0].filePath
  } else {
    imageFileList.value = e.map((item: any) => {
      return { url: item.url, filePath: item.filePath, mtKey: item.mtKey, name: item.name }
    })
    searchHeaders.value.images = e?.map((item: any) => {
      return { mcUrl: item.filePath, mtkey: '' }
    })
  }

  // fileList.value =
  // formData.value.bgImgUrl = e[0].filePath
}
//图文详情操作
const handlerRichTextsBtns = (index: number, type: string) => {
  if (type === 'up') {
    ;[searchHeaders.value.richTexts[index - 1], searchHeaders.value.richTexts[index]] = [searchHeaders.value.richTexts[index], searchHeaders.value.richTexts[index - 1]]
  } else if (type === 'down') {
    ;[searchHeaders.value.richTexts[index], searchHeaders.value.richTexts[index + 1]] = [searchHeaders.value.richTexts[index + 1], searchHeaders.value.richTexts[index]]
  } else if (type === 'delete') {
    //删除某一个
    searchHeaders.value.richTexts.splice(index, 1)
  }
}
const addRichTextBtnsHandler = (type: string) => {
  if (type === 'text') {
    searchHeaders.value.richTexts.push({
      data: '',
      mcUrl: '',
      type: 1,
    })
  } else if (type === 'img') {
    searchHeaders.value.richTexts.push({
      data: '',
      mcUrl: '',
      type: 2,
      fileList: [],
    })
  }
}
const handleChooseShops = () => {
  dialogObj.value.showShopDialog = true
}
function loadHandle() {
  const _iframe = document.getElementById('iframeID')?.contentWindow
  const postData = JSON.parse(
    JSON.stringify({
      type: 'mp-pagemessage',
      fromSource: {
        searchData: searchHeaders.value.joinShops.map((item: any) => item.ID),
      },
    })
  )
  // 附初始值
  _iframe.postMessage(postData, '*')

  // 监听选中值
  window.addEventListener('message', (e) => {
    const { type, fromSource } = e.data
    if (type == 'mp-shopinfomessage' && fromSource?.length) {
      searchHeaders.value.joinShops = fromSource
    }
    dialogObj.value.showShopDialog = false
  })
}
//时间
const operationBtnsHandler = (type: string, data: any) => {
  if (type === 'add') {
    dateRange.value.timeStocks = []
    dialogObj.value.showTimeStocks = true
    dialogObj.value.timeStocks = { startTime: '', endTime: '', stockValue: 1 }
  } else if (type === 'edit') {
    dialogObj.value.showTimeStocks = true
    dialogObj.value.timeStocksIndex = data
    dialogObj.value.timeStocksType = type
    dialogObj.value.timeStocks = searchHeaders.value.timeStocks[data]
  } else if (type === 'delete') {
    searchHeaders.value.timeStocks.splice(data, 1)
  }
}
const exceptDateBtnsHandler = (type: string, index: number) => {
  if (type === 'add') {
    searchHeaders.value.exceptDateList.push({
      from: '',
      to: '',
    })
  } else if (type === 'delete') {
    searchHeaders.value.exceptDateList.splice(index, 1)
  }
}
//团单类型选择切换需要调用接口获取对应数据
const productTypeChangeHandler = async (e: any) => {
  //切换了团单类型需要清理到图文详情的内容
  searchHeaders.value.richTexts = []
}
/** 弹框保存按钮*/
const handleDialogSaveBtns = (type: string) => {
  if (type === 'timeStocks') {
    const { timeStocks, timeStocksType, timeStocksIndex } = dialogObj.value
    if (dateRange.value.timeStocks?.length < 1) {
      ElMessage.error('请选择释放时间')
      return
    }
    if (timeStocks?.stockValue < 1) {
      ElMessage.error('请填写释放库存')
      return
    }

    if (timeStocksType === 'edit') {
      //编辑
      searchHeaders.value.timeStocks.splice(timeStocksIndex, 1, timeStocks)
    } else {
      //新增
      searchHeaders.value.timeStocks.push(timeStocks)
    }
    dialogObj.value.showTimeStocks = false
    //保存后至空
    dialogObj.value.timeStocks = { startTime: '', endTime: '', stockValue: 1, index: '' }
  } else if (type === 'godownload') {
    //去下载商户
    window.open(`${config.local}/Shop/List/?mallID=${route.query.mallID}&groupID=4`, '_black')
  } else if (type === 'upload') {
    //上传
  }
}
//团购商品搭配按钮处理
const tuanBtnsHanlder = (type: string, data: any) => {
  if (type === 'delete') {
    searchHeaders.value.serviceDetails[data[0]].units.splice(data[1], 1)
  } else if (type === 'addGroup') {
    searchHeaders.value.serviceDetails.push({
      // optionalCount: 0,
      repeatable: false,
      units: [
        {
          projectName: '',
          price: 1,
          amount: 1, //数量加uit
          unit: 1, //
        },
      ],
    })
  } else if (type === 'addItem') {
    searchHeaders.value.serviceDetails[data].units.push({
      projectName: '',
      price: 1,
      amount: 1, //数量加uit
      unit: 1, //
    })
  }
  handlerServiceDetailsArrChange(type, data)
}

const validate = {
  imagesF: (rule, value, callback) => {
    if (value?.length < 1) {
      callback(new Error(`请上传${typeName.value[searchHeaders.value.productType]}头图`))
    } else {
      callback()
    }
  },
  richTextsF: (rule, value, callback) => {
    if (value?.length < 1) {
      callback(new Error(`请填写图文详情`))
    } else {
      value.forEach((item: any, index: number) => {
        if (isNullOrEmpty(item.data)) {
          callback(new Error(`请配置第${index + 1}项的文字说明`))
        }
        if (isNullOrEmpty(item.price)) {
          callback(new Error(`请配置第${item.productName}的图片`))
        }
      })
      callback()
    }
  },
}
const rules = reactive<FormRules>({
  productType: [{ required: true, trigger: 'change', message: '请选择' }],
  voucherType: [{ required: true, trigger: 'change', message: '请选择' }],
  originalPrice: [{ required: true, trigger: 'blur', message: '请输入' }],
  salePrice: [{ required: true, trigger: 'blur', message: '请输入' }],
  productName: [{ required: true, trigger: 'blur', message: '请输入' }],
  serviceDetails: [{ required: true,message: '请添加商品搭配' }],
  images: [{ required: true, trigger: 'change', validator: validate.imagesF }],
  richTexts: [{ required: true, trigger: 'change', validator: validate.richTextsF }],
  textArea: [{ required: true, trigger: 'blur', message: '请输入' }],
  verification: [{ required: true, trigger: 'change', message: '请选择' }],
  stockType: [{ required: true, trigger: 'change', message: '请选择' }],
  saleDateType: [{ required: true, trigger: 'change', message: '请选择' }],
  saleEndDateType: [{ required: true, trigger: 'change', message: '请选择' }],
  // timeStocks: [{ required: true, trigger: 'change' }],
  effectiveDate: [{ required: true, trigger: 'change', message: '请选择' }],
  exceptDateType: [{ required: true, trigger: 'change', message: '请选择' }],
  'promotion.type': [{ required: true, trigger: 'change', message: '请输入' }],
  'admin.contact': [{ required: true, trigger: 'bulr', message: '请输入' }],
  'admin.contact_info': [{ required: true, trigger: 'bulr', message: '请输入' }],
  'reservation.need': [{ required: true, trigger: 'change', message: '请选择' }],
  saleLimitType: [{ required: true, trigger: 'change', message: '请选择' }],
})
const handlerReservation = () => {
  const { type, aDetail, bDetail, cDetail, need, timeLimitDetail } = searchHeaders.value.reservation
  if (!need) {
    return false
  }
  if (type === 1 && isNullOrEmpty(aDetail.number)) {
    ElMessage.error('请配置提前预约时间')
  }
  if (type === 2 && isNullOrEmpty(bDetail.text)) {
    ElMessage.error('请配置提前预约时间')
    return true
  }
  if (type === 3 && (isNullOrEmpty(cDetail.text1) || isNullOrEmpty(cDetail.text2))) {
    ElMessage.error('请配置提前预约时间')
    return true
  }
  if (timeLimitDetail.checkUse && isNullOrEmpty(timeLimitDetail?.time)) {
    ElMessage.error('请配置预约时间限制')
    return true
  }
}
const submitBtns = useDebounce(async (submitType: string) => {
  if (!ruleFormRef.value) {
    return
  }
  let isError = false
  const {
    productType,
    salePrice,
    originalPrice,
    serviceDetails,
    saleDateType,
    saleBeginDate,
    saleEndDateType,
    saleEndDate,
    useWarmUpTime,
    warmUpTime,
    timeStocks,
    effectiveDate,
    exceptDateType,
    exceptDateList,
    exceptWeekdayList,
    exceptHolidayList,
    promotion,
    richTexts,
    images,
    joinShops,
    verification,
  } = searchHeaders.value
  if (productType === 2 && salePrice > originalPrice) {
    ElMessage.error('售价不能大于原价')
    return
  }
  if (productType === 1) {
    //团购
    seavicedetail: for (let index = 0; index < serviceDetails?.length; index++) {
      let items = serviceDetails[index].units
      for (let uniindex = 0; uniindex < items?.length; uniindex++) {
        let item = items[uniindex]
        if (isNullOrEmpty(item.projectName)) {
          ElMessage.error(`请配置第${index + 1}项的单品名称`)
          isError = true
          break seavicedetail
        }
      }
    }
    if (isError) {
      return
    }
  } else {
    searchHeaders.value.productName = `${salePrice}抵扣${originalPrice}元代金券`
  }
  imgagesFOR: for (let index = 0; index < images?.length; index++) {
    let items = images[index]
    if (isNullOrEmpty(items.mcUrl)) {
      ElMessage.error(`请配置头图第${index + 1}张的图片`)
      isError = true
      break imgagesFOR
    }
  }
  if (verification === 3) {
    joinShopsFOR: for (let index = 0; index < joinShops?.length; index++) {
      let items = joinShops[index]
      if (isNullOrEmpty(items.Name) || items.ID < 1) {
        ElMessage.error(`选择的第${index + 1}个商户有问题，请重新选择核销商户`)
        isError = true
        break joinShopsFOR
      }
    }
  }
  if (isError) {
    return
  }

  if (richTexts?.length < 1) {
    ElMessage.error('请配置图文详情')
    return
  } else {
    let richTextsLength = 0
    let richTextImagesCount = 0
    richTextsFOR: for (let index = 0; index < richTexts?.length; index++) {
      let items = richTexts[index]
      if (items.type === 1) {
        if (isNullOrEmpty(items.data)) {
          ElMessage.error(`请配置图文详情第${index + 1}项的文本`)
          isError = true
          break richTextsFOR
        } else {
          richTextsLength += items.data.length - 10
        }
      }
      if (items.type === 2) {
        if (isNullOrEmpty(items.mcUrl)) {
          ElMessage.error(`请配置图文详情第${index + 1}项的图片`)
          isError = true
          break richTextsFOR
        } else {
          richTextImagesCount += 1
        }
      }
    }
    if (richTextImagesCount > 30) {
      ElMessage.error('最多配置30张图片')
      return
    }
    if (richTextsLength > 1000) {
      ElMessage.error('总文字不超过1000个')
      return
    }
    if (isError) {
      return
    }
  }

  if (saleDateType === 2 && isNullOrEmpty(saleBeginDate)) {
    ElMessage.error('请选择开始售卖时间')
    return
  }
  if (saleEndDateType === 2 && isNullOrEmpty(saleEndDate)) {
    ElMessage.error('请选择售卖结束时间')
    return
  }
  if (productType === 2 && useWarmUpTime === 2 && isNullOrEmpty(warmUpTime)) {
    ElMessage.error('请选择预热时间')
    return
  }
  // if (timeStocks?.length < 1) {
  //   ElMessage.error('请配置定时释放库存规则')
  //   return
  // }
  if (effectiveDate.type === 1 && isNullOrEmpty(effectiveDate.beginDate)) {
    ElMessage.error(`请选择${typeName.value[productType]}使用有效期`)
    return
  }
  if (exceptDateList?.length < 1 && exceptWeekdayList?.length < 1 && exceptHolidayList?.length < 1 && exceptDateType === 2) {
    ElMessage.error('请配置使用时段限制')
    return
  }
  if (exceptDateList?.length > 0 && exceptDateType === 2) {
    let ishasNull = false
    exloop: for (let index = 0; index < exceptDateList?.length; index++) {
      let items = exceptDateList[index]
      if (isNullOrEmpty(items?.dateRange) || isNullOrEmpty(items.dateRange[0]) || isNullOrEmpty(items.dateRange[1])) {
        ElMessage.error(`请配置或删除第${index + 1}个自定义不可用时段(不可为空)`)
        ishasNull = true
        break exloop
      }
    }
    if (ishasNull) {
      return
    }

  }
  if (promotion.type === 3 && isNullOrEmpty(promotion.text)) {
    ElMessage.error('请输入与其他优惠同享')
    return
  }
  //处理预约的配置

  if (handlerReservation()) {
    return
  }

  await ruleFormRef.value.validate((valid: any, fields: any) => {
    if (valid) {
      if (submitType === 'save') {
        realSubmit(submitType)
      } else {
        ElMessageBox({
          title: '提示',
          message: '提交团单后，该团单将提交给美团点评审核，请谨慎执行',
          type: 'warning',
          showCancelButton: true,
          center: true,
        }).then(async (Action: any) => {
          if (Action === 'confirm') {
            realSubmit(submitType)
          }
        })
      }
    } else {
      ElMessage.error('输入字段有误，请修改后重新提交')
    }
  })
})
const realSubmit = async (submitType: string) => {
  // if (searchHeaders.value.productType === 1) {
  //   let orgPrice = 0
  //   searchHeaders.value.serviceDetails.forEach((item: any) => {
  //     item.units.forEach((items: any) => {
  //       orgPrice += items.price
  //       items.amountUnit = `${items.amount}${seavicedetailUnit.value?.find((itemd: any) => itemd.value === items.unit)?.label}`
  //     })
  //   })
  //   searchHeaders.value.originalPrice = orgPrice
  // }
  searchHeaders.value.exceptDateList = searchHeaders.value.exceptDateList.map((item: any) => {
    if (item.dateRange?.length > 1) {
      return { from: item.dateRange[0], to: item.dateRange[1], dateRange: item.dateRange }
    } else {
      return item
    }
  })
  const joinShops = searchHeaders.value.joinShops.map((item: any) => {
    return { shopId: item.ID, shopName: item.Name }
  })
  const { reservation } = searchHeaders.value
  // if (!reservation.timeLimitDetail.checkUse) {
  //   reservation.timeLimitDetail = {}
  // }
  const res: any = await mtAddOrUpateConfigAPI({
    ...searchHeaders.value,
    joinShops,
    submit: submitType === 'submit',
    id: pgtype.value === 'copy' ? 0 : searchHeaders.value.id,
  })
  if (res?.bizCode === 1) {
    ElMessage.success('操作成功')
    router.push({
      name: 'meituan-tuanList',
      query: { mallID: route.query.mallID, pgtype: submitType === 'submit' ? pgtype.value : '' },
    })
  } else {
  }
}
/**
 * 预约情况下的清除按钮
 * @param type
 */

const handleReservationClearBtns = (type: string) => {
  const { reservation } = searchHeaders.value
  if (type === 'a') {
    reservation.aDetail = {
      number: 1,
    }
    reservation.bDetail = {
      number: 1,
      text: '',
    }
    reservation.cDetail = {
      number1: 1,
      number2: 1,
      text1: '',
      text2: '',
    }
  } else if (type === 'b') {
    reservation.keepDetail = false
  } else if (type === 'c') {
    reservation.changeDetail = {
      number: 1,
      select: 1,
    }
  } else if (type === 'd') {
    reservation.timeLimitDetail = {
      time: '',
      select: 1,
      type: false,
    }
  }
}
/**
 * 上传文件
 */
const uploadFileHandle = useDebounce(async (obj: any) => {
  dialogObj.value.shopUploadDiaObj.file = []
  const formData = new FormData()
  formData.append('file', obj.file)
  formData.append('folder', 'sp_mall')
  formData.append('UpLoadFileType', '1')
  await UpFile1(formData)
})
function UpFile1(data: any) {
  axios
    .post(`/api/mtshop/dealgroup/getJoinShopList?mallId=${route.query.mallID}`, data, {
      headers: {
        'Content-Type': 'multipart/form-data',
        SSOCookie: document.cookie,
      },
    })
    .then((res: any) => {
      const result1 = res.data?.d
      if (result1?.bizCode === 1) {
        const result = result1?.data
        if (result.totalCount === result.successList?.length) {
          //全部成功
          searchHeaders.value.joinShops = result.successList.map((item: any) => {
            return { ID: item.id, Name: item.name }
          })
          dialogObj.value.shopUploadDiaObj.show = false
          ElMessage.success('上传成功')
        } else {
          //全部成功
          searchHeaders.value.joinShops = result.successList.map((item: any) => {
            return { ID: item.id, Name: item.name }
          })
          dialogObj.value.shopUploadDiaObj.data = result.failList
          dialogObj.value.shopUploadDiaObj.uploadResult = result
        }
      } else {
        ElMessage.error(result1?.msg)
      }
    })
    .catch((error) => {
      ElMessage.error(error.e)
    })
}
//处理返回的个/份盒
const separateCharactersAndNumbers = (input: any) => {
  if (isNullOrEmpty(input)) {
    return
  }
  let numbers = ''
  let characters = ''
  for (const char of input) {
    if (/\d/.test(char)) {
      numbers += char
    } else {
      characters += char
    }
  }

  return { numbers, characters }
}
</script>
<style lang="scss"></style>
