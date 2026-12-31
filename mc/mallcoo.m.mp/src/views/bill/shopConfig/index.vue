<template>
  <div>
    <!-- 查看小票按钮 -->
    <div v-if="shopReceiptImgUrl" class="preview-tickets" @click="handlePreviewImg">
      <span class="iconfont icon-tickets"></span>
      查看小票
    </div>

    <div class="config-steps">
      <div v-if="shopReceiptImgUrl" class="config-steps-item">
        <div class="steps-header" :class="{ active: isOpen }" @click="toggleOpen">
          <div class="title">配置说明</div>
          <div class="arrow-r"></div>
        </div>
        <div class="steps-content" v-if="isOpen">
          <div class="ul ul-normal">
            <div class="li">
              在此页面，请将AI智能识别的本商户票据特征文字与本商户进行关联。完成此操作后，用户拍摄本商户的消费票据时，系统将能够快速、准确地将其与本商户关联匹配
            </div>
          </div>
          <div class="" style="font-size: 12px; color: #333; margin-top: 9px">
            关于特征文字：
          </div>
          <div class="ul ul-normal">
            <div class="li">
              1.如果AI智能识别出的票面特征文字与本商户的名称不完全一致，您需要进行手动配置以完成票据与商户的关联
            </div>
            <div class="li">
              2.如果本商户的消费票据上没有商户名称，只有logo，您需要利用消费票据上特有的商户特征文本，如商户口号等，将其与本商户关联起来
            </div>
            <div class="li">
              通过这样的配置，您将能够更准确地管理商户票据，提高工作效率
            </div>
          </div>
        </div>
      </div>

      <!-- 未识别出商户 -->
      <div
        id="configStep1_0"
        class="config-steps-item"
        :class="{
          'config-steps-item--active': activeStep(1),
        }"
        v-if="config.step1 === 0"
      >
        <div class="steps-header">
          <div class="title">第一步</div>
        </div>
        <div class="steps-content">
          <div class="placeholder-info">
            <span class="nodata-icon">?</span>
            <span class="text">未识别出商户</span>
          </div>
          <div class="tip">请选择该小票的正确商户</div>
          <div class="ul ul-normal">
            <div class="li">如果AI识别出的不是所拍摄小票的正确的商户：</div>
            <div class="li">1.确认手中票据及拍照方式是否符合 <span class="fc_default" @click="gotoGuide">使用须知</span> 要求。</div>
            <div class="li">2.若票据无误，可手动选择您认为正确的商户。</div>
            <div class="li">
              3.该商户不在AI票据识别支持的商户列表中，在猫酷运营平台->服务->AI票据识别->商户列表，启用该商户AI识别
            </div>
          </div>
          <div class="step-btns" v-if="!config.shopId">
            <div class="step-btn" @click="handleSelectShop">选择商户</div>
          </div>
          <template v-if="config.shopId">
            <div class="steps-select" @click="handleSelectShop">
              <div class="label">选择商户</div>
              <div class="value">{{ config.shopName }}<span class="arrow-r"></span></div>
            </div>
            <div class="step-line"></div>
            <div class="tip">进行商户特征文本标注？</div>
            <div class="ul ul-bg">
              <div class="li has-dot">标注后将大幅提高识别准确率</div>
              <div class="li has-dot">
                高度相似名称商户需要标注后才能准确识别
              </div>
            </div>
            <div class="ul-ex">
              <div class="li">例：《耐克》与《耐克儿童》</div>
            </div>
            <div class="step-btns">
              <div
                class="step-btn step-btn--normal"
                :class="{
                  'step-btn--active': config.step4 !== -1 && config.step2 === -1,
                }"
                @click="handleSkip"
              >
                跳过
              </div>
              <div class="step-btn" :class="{ 'step-btn--active': config.step2 === 1 }" @click="handleConfirmStep(1, 1)">
                进行标注
              </div>
            </div>
          </template>
        </div>
      </div>

      <!-- 识别出了商户 -->
      <div
        id="configStep1_1"
        class="config-steps-item"
        :class="{
          'config-steps-item--active': activeStep(1),
        }"
        v-if="config.step1 === 1"
      >
        <div class="steps-header">
          <div class="title">第一步</div>
        </div>

        <div v-if="fromSelect !== '' && fromSelect !== '1'" class="steps-content">
          <div class="p-info">
            <div class="label">AI识别结果</div>
            <div v-if="fromSelect === '0'" class="value warn-text--color" style="font-size: 16px;">未识别出商户</div>
            <div v-if="fromSelect === '2'" class="value warn-text--color" style="font-size: 16px;">未匹配该商户</div>
          </div>
          <div class="p-info">
            <div class="label">当前所选商户</div>
            <div class="value" v-if="configData.shopConfigDetail">
              <img class="s-img" :src="configData.shopConfigDetail.shopLogo" /><span class="s-name">{{ configData.shopConfigDetail.shopName }}</span>
            </div>
          </div>
          <div class="ul ul-normal">
            <div v-if="fromSelect === '0'" class="li">
              注：初始化识别未识别出商户，可检查票据完善配置提高识别准确度
            </div>
            <div v-if="fromSelect === '2'" class="li">注：请检查票据和拍照姿势是否符合 <span class="fc_default" @click="gotoGuide">使用须知</span> 要求</div>
          </div>
        </div>

        <div v-else class="steps-content">
          <div class="p-info">
            <div class="label">AI识别匹配商户</div>
            <div class="value" v-if="configData.shopConfigDetail">
              <img class="s-img" :src="configData.shopConfigDetail.shopLogo" /><span class="s-name">{{ configData.shopConfigDetail.shopName }}</span>
            </div>
          </div>
          <template v-if="fromSelect !== '1'">
            <div class="tip">请问AI识别到的商户是正确的吗？</div>
            <div class="step-btns">
              <div
                v-if="configData.shopConfigDetail && (configData.shopConfigDetail.billCheckStatus === 2 || configData.shopConfigDetail.billCheckStatus === 3)"
                class="step-btn step-btn--default"
              >
                错误商户
              </div>
              <div v-else class="step-btn" :class="{ 'step-btn--active': config.checkShopType === 0 }" @click="handleCheckShop(0)">
                错误商户
              </div>
              <div class="step-btn" :class="{ 'step-btn--active': config.checkShopType === 1 }" @click="handleCheckShop(1)">
                正确商户
              </div>
            </div>
          </template>
        </div>
        <div class="steps-content" v-if="config.checkShopType === 1">
          <div class="step-line"></div>
          <div class="tip">进行商户特征文本标注？</div>
          <div class="ul ul-bg">
            <div class="li has-dot">标注后将大幅提高识别准确率</div>
            <div class="li has-dot">高度相似名称商户需要标注后才能准确识别</div>
          </div>
          <div class="step-btns">
            <div
              class="step-btn step-btn--normal"
              :class="{
                'step-btn--active': config.step4 !== -1 && config.step2 === -1,
              }"
              @click="handleSkip"
            >
              跳过
            </div>
            <div class="step-btn" :class="{ 'step-btn--active': config.step2 === 1 }" @click="handleConfirmStep(1, 1)">
              进行标注
            </div>
          </div>
        </div>
      </div>

      <!-- 已识别且选择错误商户第二步 -->
      <div
        id="configStep2_0"
        class="config-steps-item"
        :class="{
          'config-steps-item--active': activeStep(2) && !config.confirmShop,
        }"
        v-if="config.step2 === 0"
      >
        <div class="steps-header">
          <div class="title">第二步</div>
        </div>
        <div class="steps-content">
          <div class="tip">请选择该小票的正确商户</div>
          <div class="ul ul-normal">
            <div class="li">如果AI识别出的不是所拍摄小票的正确的商户：</div>
            <div class="li">
              1.确认手中票据是否有误以及拍照方式是否符合下文拍照要求，可选择重新拍摄。
            </div>
            <div class="li">2.若票据无误，可手动选择您认为正确的商户。</div>
            <div class="li">
              3.该商户不在AI票据识别支持的商户列表中，联系相关管理人员添加后再来配置
            </div>
          </div>
          <div class="step-btns" v-if="!config.shopId">
            <div class="step-btn" @click="handleSelectShop">选择商户</div>
          </div>
          <template v-if="config.shopId">
            <div class="steps-select" @click="handleSelectShop">
              <div class="label">选择商户</div>
              <div class="value">{{ config.shopName }}<span class="arrow-r"></span></div>
            </div>
            <div class="step-line"></div>
            <div class="tip">进行商户特征文本标注？</div>
            <div class="ul ul-bg">
              <div class="li has-dot">标注后将大幅提高识别准确率</div>
              <div class="li has-dot">
                高度相似名称商户需要标注后才能准确识别
              </div>
            </div>
            <div class="ul ul-ex">
              <div class="li">例：《耐克》与《耐克儿童》</div>
            </div>
            <div class="step-btns">
              <div
                class="step-btn step-btn--normal"
                @click="handleSkip"
                :class="{
                  'step-btn--active': config.step4 !== -1 && config.step3 === -1,
                }"
              >
                跳过
              </div>
              <div class="step-btn" :class="{ 'step-btn--active': config.step3 === 1 || config.confirmShop }" @click="handleConfirmStep(2, 1, 'confirmShop')">
                进行标注
              </div>
            </div>
          </template>
        </div>
      </div>

      <div class="config-steps-tips" v-if="config.step4 !== -1">
        请检查以下每一步配置是否正确，不正确可直接更改
      </div>

      <!-- 选择正确商户进行标注的第二步 -->
      <div
        id="configStep2_1"
        class="config-steps-item"
        :class="{
          'config-steps-item--active': activeStep(2) && config.confirmShop,
        }"
        v-if="config.step2 === 1 || config.confirmShop"
      >
        <div class="steps-header">
          <div v-if="config.confirmShop" class="title">第三步</div>
          <div v-else class="title">第二步</div>
          <div v-if="videoConfig[0].isWatchVideo" class="video-btn" @click="handleOpenVideo(0)">
            <span class="iconfont icon-video"></span>
            步骤介绍
          </div>
        </div>

        <div v-if="videoConfig[0].isWatchVideo" class="steps-content">
          <div class="tip">本商户独有特征</div>
          <div class="mark">
            <div class="type">AI识别商户名</div>
            <div class="name info-text--color">{{ letterList1Str }}</div>
          </div>
          <div class="ul ul-bg">
            <div class="li has-dot">商户名称、商户口号、独有的文本内容属于商户独有特征</div>
            <div class="li has-dot">店铺号、手机号不认为是商户独有特征</div>
            <div class="li has-dot">若识别出的商户名包含了商场名，请选择“没有商户特征”</div>
          </div>
          <div class="step-btns">
            <div class="step-btn" :class="{ 'step-btn--active': config.step3 === 0 }" @click="handleConfirmStep(2, 0)">
              没有商户特征
            </div>
            <div class="step-btn" :class="{ 'step-btn--active': config.step3 === 1 }" @click="handleConfirmStep(2, 1)">
              有商户特征
            </div>
          </div>
        </div>

        <div v-else class="steps-content">
          <div class="tip">请问是否包含本商户特有特征？</div>
          <div class="mark">
            <div class="type">AI识别商户名</div>
            <div class="name info-text--color">{{ letterList1Str }}</div>
          </div>

          <div class="steps-video">
            <div v-if="!videoConfig[0].isOpenVideo" class="steps-video-mask" @click="handlePlayVideo(0)">
              <span class="iconfont icon-video"></span>
            </div>
            <video
              style="width: 100%; height: 100%"
              v-if="videoConfig[0].isOpenVideo"
              :src="videoConfig[0].videoUrl"
              autoplay="true"
              muted="true"
              show-mute-btn="true"
              x5-playsinline="true"
              playsinline="true"
              webkit-playsinline="true"
              preload="true"
              x5-video-player-type="h5-page"
              controls
              @ended="handleVideoEnd(0)"
            ></video>
          </div>
          <div class="ul ul-normal">
            <div class="li">本账号首次配置需先看完“步骤介绍”</div>
          </div>
        </div>
      </div>

      <!-- 选择没有商户特征的第三步 -->
      <div id="configStep3_0" class="config-steps-item" :class="{ 'config-steps-item--active': activeStep(3) }" v-if="config.step3 === 0">
        <div class="steps-header">
          <div v-if="config.confirmShop" class="title">第四步</div>
          <div v-else class="title">第三步</div>
          <div v-if="videoConfig[1].isWatchVideo" class="video-btn" @click="handleOpenVideo(1)">
            <span class="iconfont icon-video"></span>
            步骤介绍
          </div>
        </div>

        <template v-if="videoConfig[1].isWatchVideo">
          <div class="steps-content">
            <!-- <div class="tip">请点选票面文字识别中该商户特征文本</div> -->
            <div class="tip">请点选商户名或特征文字</div>
            <div class="ul ul-bg">
              <div class="li has-dot">
                商户名称、商户口号、独有的文本内容属于商户独有特征
              </div>
              <div class="li has-dot">店铺号、手机号不认为是商户独有特征</div>
              <div class="li has-dot"><span class="font-bold">请勿</span>选中如商场名等公共信息</div>
              <div class="li has-dot"><span class="warn-text--color">错别字</span>可正常选，将在下一步纠正</div>
            </div>
            <div class="ul ul-ex">
              <div class="li">
                例：当是<span class="info-text--color">“西贝莜面村”</span>的小票，下方识别内容点选<span class="info-text--color">“西贝夜面村”</span
                >即可，即使识别稍有错误。
              </div>
            </div>
            <div class="ul ul-line">
              <div class="li">
                <span class="info-text--color">西贝夜面村</span>来福士店 交易日:2023-05-28 单号:TBCA082305280002 收银员:吴紫饴 类别:正常销售 产品 数量 金额
                A68RS-001 1 315.00 00 XL A665N-CM9 1 351.00 00 XL ZD010XS 2 0.00 00 MIC …
              </div>
            </div>
            <div class="letter-mark">
              <div class="letter-list">
                <template v-for="(item, index) in letterList2">
                  <div
                    v-if="item && item != ' '"
                    :key="index"
                    @click="handleClickLetter(index, 2)"
                    class="letter-item"
                    :class="{ 'letter-item--active': isActiveLetter(index) }"
                  >
                    {{ item }}
                  </div>
                  <div v-else :key="index" class="letter-item-line"></div>
                </template>
              </div>
              <div v-if="isShowLetterHand2" class="letter-ani-icon"></div>
            </div>
            <div class="step-btns">
              <!-- 此时点击直接报错误提示 -->
              <div class="step-btn step-btn--normal" :class="{ 'step-btn--active': config.checkLetterType === 0 }" @click="handleCancelLetter">
                不含有商户特征
              </div>
              <div
                class="step-btn"
                :class="{
                  'step-btn--default': !letterMark.length,
                  'step-btn--active': config.checkLetterType === 1,
                }"
                @click="handleConfirmLetter(2)"
              >
                确定
              </div>
            </div>
          </div>
          <div id="configStepLetter" class="steps-content" v-if="config.checkLetterType === 1">
            <div class="step-line"></div>
            <div class="tip">更正您所标注商户特征中的错别字</div>
            <div class="ul ul-bg">
              <div class="li has-dot">
                请勿增加未存在于真实票面的文本内容，如商户特征有个别字遗漏，可补充至与票面内容一致
              </div>
              <div class="li has-dot">
                请再次检查，商户特征唯一且不要包含商场名等公共信息
              </div>
            </div>
            <div class="ul ul-ex">
              <div class="li">
                例：标注出的特征为“优衣”，票面真实商户名为“优衣库”，则应改为“优衣库”
              </div>
            </div>
            <input class="letter-input" v-model.trim="letterStr" @input="handleLetterStrInput" />
            <div class="step-btns">
              <div
                class="step-btn"
                :class="{
                  'step-btn--default': !letterStr.length,
                  'step-btn--active': config.step4 !== -1,
                }"
                @click="handleConfirmStep(3)"
              >
                确定
              </div>
            </div>
          </div>
        </template>

        <div v-else class="steps-content">
          <div class="steps-video">
            <div v-if="!videoConfig[1].isOpenVideo" class="steps-video-mask" @click="handlePlayVideo(1)">
              <span class="iconfont icon-video"></span>
            </div>
            <video
              style="width: 100%; height: 100%"
              v-if="videoConfig[1].isOpenVideo"
              :src="videoConfig[1].videoUrl"
              autoplay="true"
              muted="true"
              show-mute-btn="true"
              x5-playsinline="true"
              playsinline="true"
              webkit-playsinline="true"
              preload="true"
              x5-video-player-type="h5-page"
              controls
              @ended="handleVideoEnd(1)"
            ></video>
          </div>
          <div class="ul ul-normal">
            <div class="li">本账号首次配置需先看完“步骤介绍”</div>
          </div>
        </div>
      </div>

      <!-- 点击进行标注或者有特征商户的第三步 -->
      <div id="configStep3_1" class="config-steps-item" :class="{ 'config-steps-item--active': activeStep(3) }" v-if="config.step3 === 1">
        <div class="steps-header">
          <div v-if="config.confirmShop" class="title">第四步</div>
          <div v-else class="title">第三步</div>
          <div v-if="videoConfig[1].isWatchVideo" class="video-btn" @click="handleOpenVideo(1)">
            <span class="iconfont icon-video"></span>
            步骤介绍
          </div>
        </div>
        <template v-if="videoConfig[1].isWatchVideo">
          <div class="steps-content">
            <div class="tip">请点选商户名或特征文字</div>
            <div class="ul ul-bg">
              <div class="li has-dot">有错别字，没关系</div>
              <div class="li has-dot">千万不要选中如商场名等公共信息</div>
            </div>
            <div class="ul ul-ex">
              <div class="li">
                例：AI识别为“优衣库（来福士店）”选中“优衣库”即可
              </div>
            </div>
            <div class="letter-mark">
              <div class="letter-list">
                <template v-for="(item, index) in letterList1">
                  <div
                    v-if="item && item != ' '"
                    :key="index"
                    @click="handleClickLetter(index, 1)"
                    class="letter-item"
                    :class="{ 'letter-item--active': isActiveLetter(index) }"
                  >
                    {{ item }}
                  </div>
                  <div v-else :key="index" class="letter-item-line"></div>
                </template>
              </div>
              <div v-if="isShowLetterHand1" class="letter-ani-icon"></div>
            </div>
            <div class="step-btns">
              <div
                class="step-btn"
                :class="{
                  'step-btn--default': !letterMark.length,
                  'step-btn--active': config.checkLetterType === 1,
                }"
                @click="handleConfirmLetter(1)"
              >
                确定
              </div>
            </div>
          </div>
          <div id="configStepLetter" class="steps-content" v-if="config.checkLetterType === 1">
            <div class="step-line"></div>
            <div class="tip">更正您所标注商户特征中的错别字</div>
            <div class="ul ul-bg">
              <div class="li has-dot">
                请勿增加未存在于真实票面的文本内容，如商户特征有个别字遗漏字，可补充至与票面内容一致
              </div>
            </div>
            <div class="ul ul-ex">
              <div class="li">
                例：标注出的特征为“优衣”，票面真实商户名为“优衣库”，则应改为“优衣库”
              </div>
            </div>
            <input class="letter-input" v-model.trim="letterStr" @input="handleLetterStrInput" />
            <div class="step-btns">
              <div
                class="step-btn"
                :class="{
                  'step-btn--default': !letterStr.length,
                  'step-btn--active': config.step4 !== -1,
                }"
                @click="handleConfirmStep(3)"
              >
                确定
              </div>
            </div>
          </div>
        </template>

        <div v-else class="steps-content">
          <div class="steps-video">
            <div v-if="!videoConfig[1].isOpenVideo" class="steps-video-mask" @click="handlePlayVideo(1)">
              <span class="iconfont icon-video"></span>
            </div>
            <video
              style="width: 100%; height: 100%"
              v-if="videoConfig[1].isOpenVideo"
              :src="videoConfig[1].videoUrl"
              autoplay="true"
              muted="true"
              show-mute-btn="true"
              x5-playsinline="true"
              playsinline="true"
              webkit-playsinline="true"
              preload="true"
              x5-video-player-type="h5-page"
              controls
              @ended="handleVideoEnd(1)"
            ></video>
          </div>
          <div class="ul ul-normal">
            <div class="li">本账号首次配置需先看完“步骤介绍”</div>
          </div>
        </div>
      </div>

      <div
        id="configStep4"
        class="config-steps-item"
        :class="{ 'config-steps-item--active': activeStep(4) }"
        v-if="config.step4 === 0 || config.step4 === 1 || config.step4 === 2"
      >
        <!-- 未识别到，商户特征|票面特征 -->
        <div v-if="config.step4 === 0" class="steps-content">
          <div class="tip">基于当前配置检查</div>
          <div class="compare-data">
            <div class="identify-data">
              <div class="title">基于此票据特征文本匹配的商户</div>
              <div class="value warn-text--color text-center" style="font-size: 18px"><span class="iconfont icon-clear"></span>未识别到商户</div>
            </div>
            <div class="current-data">
              <div class="title">当前正在配置的商户</div>
              <div class="p-info">
                <div class="label">商户名称</div>
                <div class="value">
                  <img class="s-img" :src="resultData.shopLogo" /><span class="s-name">{{ resultData.shopName }}</span>
                </div>
              </div>
              <div class="p-info">
                <div class="label">此商户特征文本</div>
                <div class="value">
                  <span class="s-name">{{ letterStr || resultData.shopFeature }}</span>
                </div>
              </div>
              <div class="chang-btn" @click="handleReEdit">修改此商户配置</div>
            </div>
          </div>

          <!-- 未识别到商户 -->
          <div class="ul ul-normal">
            <div class="li">提示说明：</div>
            <div class="li">
              当前商户标注的特征文本不具代表性或标注错误，可选择重新标注本商户特征文本
            </div>
          </div>
        </div>
        <!-- 识别到且匹配成功 -->
        <div v-if="config.step4 === 1" class="steps-content">
          <div class="tip">基于当前配置检查</div>
          <div class="shop-info">
            <img class="logo" :src="resultData.shopLogo" />
            <div class="content">
              <div class="name">{{ resultData.shopName }}</div>
              <div class="floor">{{ resultData.shopAddress }}</div>
            </div>
            <div class="status success-text--color"><span class="iconfont icon-correct"></span> 匹配</div>
          </div>
          <div class="step-btns">
            <div class="step-btn" @click="handleApply">应用当前配置</div>
          </div>
        </div>
        <!-- 识别到但不匹配 -->
        <div v-if="config.step4 === 2" class="steps-content">
          <div class="tip">基于当前配置检查</div>
          <div class="p-info">
            <div class="label">是否匹配商户</div>
            <div class="value warn-text--color">
              <span class="iconfont icon-clear"></span>
              不匹配
            </div>
          </div>
          <div class="ul ul-normal">
            <div class="li">当前商户标注的特征文本与本商场其他商户<span class="warn-text--color">相似度过高</span>，导致AI无法根据特征文本匹配到本商户</div>
            <div class="li">
              可选择重新标注本商户特征文本或修改当前错误匹配到的商户进行重新配置
            </div>
          </div>

          <div class="compare-data">
            <!-- 识别到了商户 -->
            <div class="identify-data">
              <template v-if="resultData.shopReceiptMode === 1">
                <div class="title">此票据AI识别的商户特征文本</div>
                <div class="value info-text--color">
                  {{ letterList1Str }}
                </div>
              </template>
              <template v-if="resultData.shopReceiptMode === 2">
                <div class="title">此票据票面文字识别的商户特征文本</div>
                <div class="value info-text--color">
                  {{ letterList2Str }}
                </div>
              </template>
              <div class="line"></div>
              <div class="title">基于此票据特征文本匹配的商户</div>
              <div class="p-info">
                <div class="label">商户名称</div>
                <div class="value">
                  <img class="s-img" :src="resultData.identifiedShopLogo" /><span class="s-name">{{ resultData.identifiedShopName }}</span>
                </div>
              </div>
              <div class="p-info">
                <div class="label">商户配置的特征文本</div>
                <div class="value">
                  <span class="s-name">{{ resultData.identifiedShopFeature }}</span>
                </div>
              </div>
              <div
                v-if="resultData.identifyOpenAIIdentify && (resultData.identifyBillCheckStatus === 2 || resultData.identifyBillCheckStatus === 3)"
                class="chang-btn"
                :data-url="`/m/bill/detail/index?id=${resultData.id}&mallId=${resultData.mallId}&shopId=${resultData.identifiedShopId}`"
                @click="gotoPage"
              >
                修改此商户配置
              </div>
            </div>

            <div class="current-data">
              <div class="title">当前正在配置的商户</div>
              <div class="p-info">
                <div class="label">商户名称</div>
                <div class="value">
                  <img class="s-img" :src="resultData.shopLogo" /><span class="s-name">{{ resultData.shopName }}</span>
                </div>
              </div>
              <div class="p-info">
                <div class="label">商户配置的特征文本</div>
                <div class="value">
                  <span class="s-name">{{ letterStr || resultData.shopFeature }}</span>
                </div>
              </div>
              <div class="chang-btn" @click="handleReEdit">
                修改当前商户配置
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="config-steps-item" :class="{ 'config-steps-item--active': activeStep(4) }"></div>

      <!-- 全屏视频播放 -->
      <div @touchmove.stop.prevent class="full-page-video" v-if="videoPlay">
        <div class="full-page-video-mask" @click.stop="videoPlay = false"></div>
        <video
          :src="videoUrl"
          autoplay="true"
          muted="true"
          show-mute-btn="true"
          x5-playsinline="true"
          playsinline="true"
          webkit-playsinline="true"
          preload="true"
          x5-video-player-type="h5-page"
          controls
        ></video>
      </div>
    </div>

    <!-- 预览图 -->
    <custom-preview ref="previewRef"></custom-preview>
  </div>
</template>
<script>
import { updateShopConfig, getByShopId, getCheckResult, getReceiptIdentifyContent } from "@/api/bill"
import CustomPreview from "../components/custom-preview"

export default {
  name: "BillShopConfig",
  components: {
    "custom-preview": CustomPreview,
  },
  data() {
    return {
      letterStr: "",
      letterList1Str: "",
      letterList1: [],
      letterList2Str: "",
      letterList2: [],
      isShowLetterHand1: true,
      isShowLetterHand2: true,
      letterMark: [],
      shopReceiptImgUrl: "",
      rotateAngle: 0,
      manualRotateAngle: 0,
      config: {
        shopId: 0, // 0未选择商户 非0已选择商户
        shopName: "",
        checkShopType: -1, // 默认-1 0不正确 1正确
        checkLetterType: -1, // 默认-1  0或者-1隐藏输入框  1显示输入框
        confirmShop: false, // 默认false, false 未确认 true 确认
        step1: -1, // 0未识别到商户  1已识别到商户
        step2: -1, // 默认-1  0错误商户 1正确商户
        step3: -1, // 默认-1  0无特征 1有特征
        step4: -1, // 默认-1  0未识别 1已识别且匹配成功 2已识别但匹配失败
      },
      isOpen: false,
      videoPlay: false,
      videoUrl: "",
      videoConfig: [
        {
          isOpenVideo: false,
          isWatchVideo: true,
          videoUrl: "",
        },
        {
          isOpenVideo: false,
          isWatchVideo: true,
          videoUrl: "",
        },
      ],
      queryData: {},
      copyQueryData: {},
      resultData: {},
      configData: {},
      isSubmit: false,
      haveSetConfig: false,
      fromSelect: "",
      scrollTop: 0,
      defaultShopId: 0,
      a: "",
    }
  },
  async created() {
    console.log("created")
    const { id, mallId, shopId, receiptImgUrl, rotateAngle, manualRotateAngle, haveSetConfig, fromSelect } = this.$route.query
    this.fromSelect = fromSelect || ""

    // 页面查询数据
    this.queryData = {
      id,
      mallId,
      shopId,
      receiptImgUrl: decodeURIComponent(receiptImgUrl || ""),
    }

    // 暂存查询值
    this.copyQueryData = {
      id,
      shopId,
    }

    this.defaultShopId = shopId

    // 从选择商户页面进入，此时页面会刷新
    const billSelectShopData = this.$common.getLocalData("billSelectShopData")
    if (billSelectShopData) {
      this.config.shopId = JSON.parse(billSelectShopData).shopId
      this.config.shopName = JSON.parse(billSelectShopData).shopName

      this.queryData.id = JSON.parse(billSelectShopData).id
      this.queryData.shopId = JSON.parse(billSelectShopData).shopId

      // 设置视频播放状态
      this.haveSetConfig = JSON.parse(billSelectShopData).haveSetConfig
      // 视频未录制，先隐藏
      // if (this.haveSetConfig) {
      //   this.videoConfig.forEach(item => {
      //     item.isWatchVideo = true
      //   })
      // } else {
      //   this.videoConfig.forEach(item => {
      //     item.isWatchVideo = false
      //   })
      // }

      this.$common.removeLocalData("billSelectShopData")

      this.$toast.loading({
        message: "配置查询中",
        forbidClick: true,
      })

      Promise.all([this.getIdentifyContent(1), this.getIdentifyContent(2)])
        .then(res => {
          // 商户名或特征
          this.letterList1Str = res[0]
          this.letterList1 = this.letterList1Str.split("")

          // 票面文字
          this.letterList2Str = res[1]
          this.letterList2 = this.letterList2Str.split("")

          this.$toast.clear()
        })
        .catch(() => {
          this.$toast.clear()
        })

      // 状态改为选择商户
      this.config.step1 = 0
      this.isOpen = true

      this.shopReceiptImgUrl = this.queryData.receiptImgUrl
      this.rotateAngle = +rotateAngle || 0
      this.rotateAngle = +manualRotateAngle || 0

      return
    }

    if (this.queryData.shopId != 0) {
      this.$toast.loading({
        message: "配置查询中",
        forbidClick: true,
      })

      Promise.all([this.getIdentifyContent(1), this.getIdentifyContent(2), this.getConfigData()])
        .then(res => {
          // 商户名或特征
          this.letterList1Str = res[0]
          this.letterList1 = this.letterList1Str.split("")

          // 票面文字
          this.letterList2Str = res[1]
          this.letterList2 = this.letterList2Str.split("")

          this.dealWithData(res[2])
          this.$toast.clear()
        })
        .catch(() => {
          this.$toast.clear()
        })
    } else {
      this.config.step1 = 0
      this.isOpen = true

      this.shopReceiptImgUrl = this.queryData.receiptImgUrl
      this.rotateAngle = +rotateAngle || 0
      this.manualRotateAngle = +manualRotateAngle || 0

      // 设置视频播放状态
      this.haveSetConfig = haveSetConfig == "true"
      // 视频未录制，先隐藏
      // if (this.haveSetConfig) {
      //   this.videoConfig.forEach(item => {
      //     item.isWatchVideo = true
      //   })
      // } else {
      //   this.videoConfig.forEach(item => {
      //     item.isWatchVideo = false
      //   })
      // }
    }
  },
  activated() {
    console.log("activated:")
  },
  mounted() {
    this.$nextTick(() => {
      window.addEventListener("scroll", this.handlePageScroll)
    })
  },
  beforeDestroy() {
    window.removeEventListener("scroll", this.handlePageScroll)
  },
  methods: {
    handlePageScroll() {
      this.scrollTop = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop
    },
    handelScrollStep(nextStep) {
      this.$nextTick(async () => {
        const res = await this.$common.querySelector(`#configStep${nextStep}`)
        if (res.top > window.innerHeight) {
          window.scrollTo({
            top: window.innerHeight + this.scrollTop,
            behavior: "smooth",
          })
        } else {
          window.scrollTo({
            top: res.top + this.scrollTop,
            behavior: "smooth",
          })
        }
      })
    },
    handlePlayVideo(type) {
      this.videoConfig[type].isOpenVideo = !this.videoConfig[type].isOpenVideo
    },
    handleVideoEnd(type) {
      this.videoConfig[type].isWatchVideo = !this.videoConfig[type].isWatchVideo
    },
    handleOpenVideo(type) {
      this.videoPlay = true
      this.$nextTick(() => {
        setTimeout(() => {
          this.$nextTick(() => {
            this.videoUrl = this.videoConfig[type].videoUrl
          })
        }, 500)
      })
    },
    toggleOpen() {
      this.isOpen = !this.isOpen
    },
    activeStep(step) {
      if (step === 1) {
        return this.config.step2 === -1 && this.config.step3 === -1 && this.config.step4 === -1
      } else if (step === 2) {
        return this.config.step3 === -1 && this.config.step4 === -1
      } else if (step === 3) {
        return this.config.step4 === -1
      } else if (step === 4) {
        return this.config.step4 !== -1
      }
    },
    isActiveLetter(index) {
      return this.letterMark.map(item => item.index).includes(index)
    },
    handleClickLetter(index, type) {
      const tIndex = this.letterMark.findIndex(item => item.index === index)
      if (tIndex !== -1) {
        this.letterMark.splice(tIndex, 1)
      } else {
        const arr = JSON.parse(
          JSON.stringify([
            ...this.letterMark,
            {
              name: type === 1 ? this.letterList1[index] : this.letterList2[index],
              index: index,
            },
          ]),
        )
        arr.sort((a, b) => a.index - b.index)
        this.letterMark = arr
      }
      // 隐藏手图标
      if (type === 1) {
        this.isShowLetterHand1 = false
      } else {
        this.isShowLetterHand2 = false
      }

      // 重置数据
      this.config.checkLetterType = -1
      this.config.step4 = -1
      this.letterStr = ""
    },
    handleLetterStrInput() {
      this.config.step4 = -1
    },
    getLetterMark(data) {
      const letterArr = this.letterStr.split("").filter(item => item !== " ") // 标记mark的时候去处空格
      let letterMark = []
      let findIndex = 0
      for (let j = 0; j < letterArr.length; j++) {
        for (let i = findIndex; i < data.length; i++) {
          if (letterMark.length === letterArr.length) break
          if (data[i] === letterArr[j] && !letterMark.find(item => item.itemIndex === j)) {
            letterMark.push({
              name: data[i],
              index: i,
              itemIndex: j,
            })
            findIndex = i + 1
            continue
          }
        }
      }
      return letterMark
    },
    handleCancelLetter() {
      this.resetConfig()
      this.$toast("本商户暂时无法完成此项配置，请联系客户经理")
      this.config.checkLetterType = 0
    },
    handleSelectShop() {
      this.$common.goRoutePage({
        url: `/m/bill/selectShop/index?mallId=${this.queryData.mallId}&haveSetConfig=${this.haveSetConfig}`,
      })
    },
    insertConsecutiveSpaces(arrayA, arrayB) {
      let concatArray = []
      for (let i = 0; i < arrayA.length; i++) {
        if (i !== arrayA.length - 1) {
          let startIndex = arrayA[i].index
          let endIndex = arrayA[i + 1].index
          let arr = []
          for (let j = startIndex + 1; j < endIndex; j++) {
            arr.push({
              name: arrayB[j],
              index: j,
            })
          }
          // 索引间如果出现连续的空格,则插入空格
          if (arr.length && arr.map(item => item.name).every(item => item === " ")) {
            concatArray = [...concatArray, arrayA[i], ...arr]
          } else {
            concatArray = [...concatArray, arrayA[i]]
          }
        } else {
          concatArray = [...concatArray, arrayA[i]]
        }
      }
      return concatArray
    },
    handleConfirmLetter(type) {
      if (!this.letterMark.length) {
        this.handelScrollStep("Letter")
        return
      } else {
        let targetData = []
        let letterMark = JSON.parse(JSON.stringify(this.letterMark))
        if (type === 1) {
          targetData = this.insertConsecutiveSpaces(letterMark, this.letterList1)
        } else if (type === 2) {
          targetData = this.insertConsecutiveSpaces(letterMark, this.letterList2)
        }
        const str = targetData.map(item => item.name).join("")
        // 如果是点选票面文字识别 且两次识点选的文案不一致，则重置已搜索结果
        if (this.letterStr && str !== this.letterStr) {
          this.config.step4 = -1
        }
        this.letterStr = str
        this.config.checkLetterType = 1
        this.handelScrollStep("Letter")
      }
    },
    resetConfig() {
      // 重置数据
      this.config.checkLetterType = -1
      this.config.step4 = -1
      this.letterStr = ""
      this.letterMark = []
    },
    // 跳过
    handleSkip() {
      // 重置数据
      if (this.config.step2 === 1) {
        this.config.step2 = -1
      }
      this.config.confirmShop = false
      this.config.step3 = -1
      this.config.step4 = -1
      this.resetConfig()
      this.getCheckResult({}, true, () => {
        this.handelScrollStep("4")
      })
    },
    handleConfirmStep(step, value, type) {
      if (step === 1) {
        if (this.config.step2 !== value && value === 1) {
          this.config.confirmShop = false
          this.resetConfig()
        }
        this.config.step2 = value
        this.handelScrollStep(`2_${value}`)
      } else if (step === 2) {
        if (type === "confirmShop") {
          this.config.confirmShop = true
          this.handelScrollStep("2_1")
        } else {
          if (this.config.step3 != value) {
            this.resetConfig()
            if (value === 0) {
              this.isShowLetterHand2 = true
            } else if (value === 1) {
              this.isShowLetterHand1 = true
            }
          }
          this.config.step3 = value
          this.handelScrollStep(`3_${value}`)
        }
      } else if (step === 3) {
        if (!this.letterStr) return
        this.config.step4 = -1
        this.getCheckResult(
          {
            shopFeature: this.letterStr,
            shopReceiptMode: this.config.step3 === 1 ? 1 : 2,
          },
          true,
          () => {
            this.handelScrollStep("4")
          },
        )
      }
    },
    handleCheckShop(value) {
      if (this.config.checkShopType !== value) {
        // 重置数据
        this.config.confirmShop = false
        this.config.step2 = !value ? 0 : -1
        this.config.step3 = -1
        if (this.config.shopId != 0) {
          this.config.shopId = 0
          this.config.shopName = 0
          this.queryData.id = this.copyQueryData.id
          this.queryData.shopId = this.copyQueryData.shopId
        }
        this.resetConfig()

        this.config.checkShopType = value
      }
    },
    handleReEdit() {
      window.scrollTo({
        top: 0,
        behavior: "smooth",
      })
    },
    async handleApply() {
      if (this.isSubmit) return
      this.isSubmit = true

      let obj = {}

      if (this.letterStr) {
        obj = {
          shopFeature: this.letterStr,
          shopReceiptMode: this.config.step3 === 1 ? 1 : 2,
        }
      }

      try {
        await this.updateConfig({
          updateType: 4,
          shopReceiptImgUrl: this.queryData.receiptImgUrl,
          ...obj,
        })

        // 忽略应付是否小于实付校验（应用商户数据时需要调用一次）
        await this.updateConfig({
          updateType: 8,
        })

        if (this.defaultShopId != this.queryData.shopId) {
          this.$common.setLocalData(
            "billReplaceDetailPageUrl",
            `/m/bill/detail/index?id=${this.queryData.id}&shopId=${this.queryData.shopId}&mallId=${this.queryData.mallId}`,
          )
          this.$common.goBack()
        } else {
          this.$common.goBack()
        }
      } catch (e) {}

      this.isSubmit = false
    },
    dealWithData(result) {
      result.shopConfigDetail.shopLogo = this.$common.getShopLogoImage(result.shopConfigDetail.shopLogo, 100, 100, 1, 100)

      // 设置视频播放状态
      if (result.haveSetConfig) {
        this.haveSetConfig = true
        this.videoConfig.forEach(item => {
          item.isWatchVideo = true
        })
      } else {
        this.haveSetConfig = false
        this.videoConfig.forEach(item => {
          item.isWatchVideo = false
        })
      }

      // 待配置状态下，重置识别模式和标识
      if (result.shopConfigDetail.billCheckStatus === 1) {
        result.shopConfigDetail.shopReceiptMode = 0
        result.shopConfigDetail.shopFeature = ""
      }

      this.configData = result

      this.shopReceiptImgUrl = result.shopConfigDetail.shopReceiptImgUrl

      this.rotateAngle = result.shopConfigDetail.rotateAngle

      this.manualRotateAngle = result.shopConfigDetail.manualRotateAngle

      // 如果状态为配置成功或配置异常，则恢复配置步骤
      if (result.shopConfigDetail.billCheckStatus === 2 || result.shopConfigDetail.billCheckStatus === 3) {
        if (result.shopConfigDetail.shopReceiptMode === 1) {
          this.config.checkShopType = 1
          this.config.step1 = 1
          this.letterStr = result.shopConfigDetail.shopFeature
          this.letterMark = this.getLetterMark(this.letterList1)
          if (this.letterStr !== "") {
            this.config.checkLetterType = 1
            this.config.step2 = 1
            this.config.step3 = 1
            this.isShowLetterHand1 = false
            this.isShowLetterHand2 = false
          }
          this.getCheckResult(
            {
              shopFeature: this.letterStr,
              shopReceiptMode: result.shopConfigDetail.shopReceiptMode,
            },
            false,
          )
        } else if (result.shopConfigDetail.shopReceiptMode === 2) {
          this.config.checkLetterType = 1
          this.config.checkShopType = 1
          this.config.step1 = 1
          this.config.step2 = 1
          this.config.step3 = 0
          this.isShowLetterHand1 = false
          this.isShowLetterHand2 = false
          this.letterStr = result.shopConfigDetail.shopFeature
          this.letterMark = this.getLetterMark(this.letterList2)
          this.getCheckResult(
            {
              shopFeature: this.letterStr,
              shopReceiptMode: result.shopConfigDetail.shopReceiptMode,
            },
            false,
          )
        }
      } else {
        this.config.step1 = result.shopConfigDetail.shopId ? 1 : 0
        if (this.fromSelect !== "") {
          this.config.checkShopType = 1
        }
      }
    },
    getConfigData() {
      return new Promise(async (resolve, reject) => {
        try {
          const res = await getByShopId({
            mallId: this.queryData.mallId,
            shopId: this.queryData.shopId,
            needQueryIdentifyResult: false,
          })
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            resolve(res.d.data)
          } else {
            reject()
          }
        } catch (e) {
          reject()
        }
      })
    },
    getIdentifyContent(receiptMode) {
      return new Promise(async (resolve, reject) => {
        try {
          const res = await getReceiptIdentifyContent({
            mallId: this.queryData.mallId,
            shopId: this.queryData.shopId,
            receiptMode,
            receiptImgUrl: this.queryData.receiptImgUrl,
          })
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            const { identifyContent } = res.d.data
            if (identifyContent) {
              resolve(identifyContent)
            } else {
              resolve("")
            }
          } else {
            reject()
          }
        } catch (e) {
          reject()
        }
      })
    },
    async getCheckResult(query = {}, loading = true, cb) {
      if (loading) {
        this.$toast.loading({
          message: "结果查询中",
          forbidClick: true,
        })
      }
      try {
        const res = await getCheckResult({
          mallId: this.queryData.mallId,
          shopId: this.queryData.shopId,
          shopReceiptImgUrl: this.queryData.receiptImgUrl,
          ...query,
        })
        if (res.m === 1 && res.d && res.d.bizCode === 1) {
          let result = res.d.data || {}
          if (result.shopFloorList) {
            result.shopAddress = result.shopFloorList.map(item => `${item.floorName} ${item.doorNo}`).join(";")
          } else {
            result.shopAddress = ""
          }
          result.identifiedShopLogo = this.$common.getShopLogoImage(result.identifiedShopLogo, 100, 100, 1, 100)
          result.shopLogo = this.$common.getShopLogoImage(result.shopLogo, 100, 100, 1, 100)
          if (!result.shopReceiptMode) {
            result.shopReceiptMode = 1
          }

          this.resultData = result

          // 获取匹配结果
          if (this.resultData.identifiedShopId === 0) {
            this.config.step4 = 0
          } else {
            if (this.resultData.identifiedShopId === this.resultData.shopId) {
              this.config.step4 = 1
            } else {
              this.config.step4 = 2
            }
          }

          cb && cb()
        }
      } catch (e) {}
      if (loading) {
        this.$toast.clear()
      }
    },
    updateConfig(query = {}) {
      return new Promise(async (resolve, reject) => {
        try {
          const res = await updateShopConfig({
            id: this.queryData.id,
            mallId: this.queryData.mallId,
            shopId: this.queryData.shopId,
            ...query,
          })

          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            resolve()
          } else {
            reject()
          }
        } catch (e) {
          reject()
        }
      })
    },
    handlePreviewImg() {
      this.$refs.previewRef.show({
        url: this.shopReceiptImgUrl,
        rotateAngle: this.rotateAngle,
        manualRotateAngle: this.manualRotateAngle,
      })
    },
    gotoGuide() {
      this.$common.goRoutePage({
        url: `/m/bill/guide/index?mallId=${this.queryData.mallId}`,
      })
    },
  },
}
</script>

<style lang="scss" scoped>
body {
  background: #fff;
}

@keyframes fingerHandle {
  0% {
    transform: none;
  }
  70% {
    transform: scale3d(0.8, 0.8, 0.8);
  }
  100% {
    transform: none;
  }
}

// 字体颜色
.warn-text--color {
  color: #f56c6c;
}

.success-text--color {
  color: #67c23a;
}

.info-text--color {
  color: #e6a23c;
}

// 按钮类型
.step-btns {
  display: flex;
  margin-top: 13px;
  .step-btn {
    flex: 1;
    height: 40px;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 20px;
    font-size: 14px;
    font-weight: 500;
    position: relative;
    background: $bg_blue;
    color: #fff;
    &--normal {
      background: #f3f3f3;
      color: #000;
    }
    &--default {
      background: #ddd;
      color: #fff;
    }
    &--active {
      opacity: 0.8;
      font-family: "iconfont";
      &::before {
        content: "\e605已选";
        position: absolute;
        right: 0;
        top: -7px;
        background: #67c23a;
        border-radius: 7px 7px 7px 0px;
        padding: 2px 4px;
        font-size: 10px;
        color: #fff;
        opacity: 1;
      }
    }
    & + .step-btn {
      margin-left: 12px;
    }
  }
}

.preview-tickets {
  position: fixed;
  right: 16px;
  bottom: 18px;
  background: #ffffff;
  box-shadow: 0px 1px 16px 0px rgba(0, 0, 0, 0.08);
  border-radius: 14px;
  z-index: 2;
  min-width: 80px;
  height: 30px;
  font-size: 12px;
  color: #333333;
  display: flex;
  align-items: center;
  justify-content: center;
}

.config-steps {
  padding: 16px 16px 80px;
}

.config-steps-tips {
  margin: 10px 0;
  padding: 5px 11px;
  border-radius: 12px;
  font-size: 12px;
  color: #f56c6c;
  word-break: break-all;
  background: rgba(245, 108, 108, 0.21);
}

.config-steps-item {
  background: #ffffff;
  box-shadow: 0px 0px 10px 0px rgba(0, 0, 0, 0.08);
  border-radius: 8px;
  &.config-steps-item--active {
    box-shadow: 0px 0px 10px 0px rgba(56, 173, 255, 0.3);
  }
  & + .config-steps-item {
    margin-top: 10px;
  }

  .steps-header {
    padding: 10px 0;
    margin: 0 15px;
    display: flex;
    align-items: center;
    .title {
      font-size: 14px;
      color: #333;
      position: relative;
      padding-left: 10px;
      &::before {
        content: "";
        position: absolute;
        top: 50%;
        left: 0;
        transform: translateY(-50%);
        width: 3px;
        height: 12px;
        background: $bg_blue;
        border-radius: 2px;
      }
    }
    .arrow-r {
      margin-left: auto;
      display: inline-block;
      vertical-align: middle;
      @include arrow("bottom", #000, 10px, 10px);
      margin-top: -3px;
    }
    .video-btn {
      display: flex;
      align-items: center;
      margin-left: auto;
      padding: 3px 6px;
      font-size: 10px;
      color: #38adff;
      font-weight: 500;
      border-radius: 9px;
      background: rgba(56, 173, 255, 0.19);
      .iconfont {
        font-size: 10px;
        margin-right: 2px;
      }
    }
    &.active {
      .arrow-r {
        @include arrow("top", #000, 10px, 10px);
        margin-top: 3px;
      }
    }
    & + .steps-content {
      border-top: 1px solid #f4f4f4;
    }
  }

  .steps-content {
    margin: 0 12px;
    padding-bottom: 18px;
    overflow: hidden;
  }

  .steps-video {
    position: relative;
    margin-top: 10px;
    height: 181px;
    .steps-video-mask {
      position: relative;
      display: flex;
      align-items: center;
      justify-content: center;
      width: 100%;
      height: 100%;
      &::after {
        content: "";
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        opacity: 0.14;
        background: #38adff;
        border-radius: 6px;
      }
      .iconfont {
        position: relative;
        font-size: 49px;
        color: $theme-color;
      }
      video {
        width: 100%;
        height: 100%;
      }
    }
  }

  .step-line {
    border-bottom: 1px solid #f4f4f4;
  }

  .shop-info {
    display: flex;
    align-items: center;
    margin-top: 14px;
    .logo {
      width: 50px;
      height: 50px;
      margin-right: 12px;
    }
    .content {
      flex: 1;
      min-width: 0;
      .name {
        font-size: 16px;
        color: #333333;
        font-weight: 500;
      }
      .floor {
        font-size: 12px;
        color: #999999;
        margin-top: 5px;
        font-weight: 500;
      }
    }
    .status {
      font-size: 16px;
      font-weight: 500;
    }
  }

  .placeholder-info {
    display: flex;
    align-items: center;
    padding: 10px 0;
    .nodata-icon {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 30px;
      height: 30px;
      background: #dbdfe3;
      border-radius: 4px;
      margin-right: 11px;
      font-size: 16px;
      font-weight: 500;
      color: 333;
    }
    .text {
      font-size: 16px;
      color: #f56c6c;
    }
  }

  .steps-select {
    padding: 15px 0;
    display: flex;
    align-items: center;
    .label {
      font-size: 14px;
      color: #333;
    }
    .value {
      font-size: 14px;
      color: #333;
      margin-left: auto;
      .arrow-r {
        display: inline-block;
        margin-left: 7px;
        margin-right: 2px;
        @include arrow("right", #999, 8px, 8px);
      }
    }
  }

  .p-info {
    display: flex;
    align-items: center;
    padding: 10px 0;
    .label {
      font-size: 14px;
      color: #606267;
    }
    .value {
      display: flex;
      align-items: center;
      flex: 1;
      min-width: 0;
      justify-content: flex-end;
      .iconfont {
        margin-right: 4px;
      }
      .s-img {
        width: 20px;
        height: 20px;
      }
      .s-name {
        font-size: 14px;
        color: #333;
        font-weight: 500;
        margin-left: 7px;
        max-width: 140px;
      }
    }
  }

  .tip {
    font-size: 16px;
    color: #000000;
    margin-top: 16px;
  }

  .mark {
    margin-top: 14px;
    padding: 11px 17px;
    background: #f7f7f7;
    border-radius: 6px;
    .type {
      font-size: 14px;
      color: #606267;
    }
    .name {
      font-size: 18px;
      margin-top: 6px;
    }
  }

  .letter-mark {
    position: relative;
    margin-top: 9px;
    background: #f3f3f3;
    border-radius: 6px;
    .letter-list {
      position: relative;
      text-align: center;
      max-height: 195px;
      overflow-y: auto;
      padding: 7px 5px 0;
      .letter-item {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        vertical-align: top;
        width: 26px;
        height: 31px;
        font-size: 13px;
        color: #444444;
        margin-right: 8px;
        margin-bottom: 7px;
        background: #fff;
        border-radius: 5px;
        &.letter-item--active {
          background: $bg_blue;
          color: #fff;
        }
      }
      .letter-item-line {
        display: inline-flex;
        margin-top: 5px;
        width: 2px;
        height: 22px;
        background: #aaa;
        border-radius: 5px;
        margin-right: 8px;
      }
    }
    .letter-ani-icon {
      position: absolute;
      right: 37%;
      bottom: -15px;
      width: 37px;
      height: 35px;
      background: url(https://i1.mallcoo.cn/sp_mall/79ned23a-5cc3-4b58-9d0a-ea4151d55429.png) center center / 100% auto no-repeat;
      animation: fingerHandle 1s ease infinite both;
      z-index: 2;
    }
  }

  .letter-input {
    width: 100%;
    margin-top: 10px;
    padding: 0 12px;
    background: #ffffff;
    border: 1px solid rgba(204, 204, 204, 1);
    border-radius: 6px;
    height: 35px;
    font-size: 13px;
    color: #333;
    font-weight: 500;
  }

  .ul {
    margin-top: 8px;
    font-size: 12px;
    color: #606267;
    .li {
      word-break: break-all;
      &.has-dot {
        position: relative;
        padding: 0 9px;
        line-height: 23px;
        &::before {
          content: "";
          width: 4px;
          height: 4px;
          background: #d8d8d8;
          border-radius: 50%;
          position: absolute;
          top: 4px;
          left: 0;
        }
      }
    }
    &.ul-line {
      border: 1px dashed #979797;
      border-radius: 6px;
      padding: 10px;
      margin: 8px 18px 0;
      .li {
        line-height: 20px;
      }
    }
    &.ul-bg {
      background: #f7f7f7;
      border-radius: 6px;
      padding: 14px 9px 9px;
      .li {
        line-height: 1.2;
        color: #606267;
        & + .li {
          margin-top: 7px;
        }
      }
    }
    &.ul-ex {
      padding: 0 18px;
      .li {
        color: #999;
        line-height: 1.4;
      }
    }
    &.ul-normal {
      .li {
        line-height: 20px;
      }
    }
  }

  .compare-data {
    .identify-data {
      margin-top: 10px;
      background: #f7f7f7;
      border-radius: 6px;
      padding: 12px 14px;
      .title {
        font-size: 28prx;
        font-weight: 500;
        color: #333333;
        text-align: center;
      }
      .value {
        margin-top: 9px;
        font-size: 14px;
        word-break: break-all;
        .iconfont {
          margin-right: 4px;
        }
      }
      .line {
        border-top: 2px dashed #999;
        transform: scaleY(0.1);
        margin: 15px 0;
      }
    }
    .current-data {
      margin-top: 10px;
      background: #f7f7f7;
      border-radius: 6px;
      padding: 12px 14px;
      text-align: center;
      .title {
        font-size: 28prx;
        font-weight: 500;
        color: #333333;
        text-align: center;
      }
    }
    .chang-btn {
      margin-top: 13px;
      font-size: 14px;
      font-weight: 500;
      color: #38adff;
      text-align: center;
    }
  }
}

.full-page-video {
  position: fixed;
  left: 0;
  top: 0;
  width: 100%;
  height: 100%;
  z-index: 1000;
  display: flex;
  align-items: center;
  justify-content: center;
  .full-page-video-mask {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: #000;
  }
  video {
    position: relative;
    width: 100%;
  }
}
</style>
