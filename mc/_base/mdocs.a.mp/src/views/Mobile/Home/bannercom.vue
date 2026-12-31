<template>
  <div class="banner">
    <swiper
      class="bannerswiper"
      :modules="modules"
      :slides-per-view="1"
      :space-between="50"
      :pagination="{ clickable: true }"
      autoplay
      loop
      @swiper="onSwiper"
      @slideChange="onSlideChange"
    >
      <swiper-slide v-for="(slide, index) in List" :key="index"><img :src="slide.imgsrc" @click="jumpto(slide)" alt="" /></swiper-slide>
    </swiper>
  </div>
</template>

<script lang="ts">
import { defineComponent, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { Swiper, SwiperSlide } from 'swiper/vue'
import SwiperCore, { Pagination, Autoplay } from 'swiper'
import 'swiper/swiper.min.css'
import 'swiper/swiper.scss'
import 'swiper/swiper-bundle.min.css'
SwiperCore.use([Pagination, Autoplay])
import config from '@/utils/config'

import banner1 from '@/assets/images/banner1.png'
import banner2 from '@/assets/images/banner2.png'

export default defineComponent({
  name: 'banner',
  components: { Swiper, SwiperSlide },
  setup() {
    const router = useRouter()
    const List = [
      {
        title: 'img1',
        imgsrc: banner1,
      },
      {
        title: 'img2',
        imgsrc: banner2,
        url: `${config.baseUrl}/a/mdocs/mobile/detail?docType=1&docID=126`,
      },
    ]

    const onSwiper = () => {}
    const onSlideChange = () => {}
    const jumpto = (slide: any) => {
      if (!slide.url) return
      // window.location.href = slide.url
      if (window.location.href.includes('-t')) {
        router.push({ path: '/a/mdocs/mobile/detail', query: { docType: 1, docID: 491 } })
      } else {
        router.push({ path: '/a/mdocs/mobile/detail', query: { docType: 1, docID: 126 } })
      }
    }

    onMounted(() => {})
    return {
      List,
      onSwiper,
      onSlideChange,
      modules: [],
      jumpto,
    }
  },
})
</script>
<style lang="scss" scoped>
.banner {
  .bannerswiper {
    height: 100%;
    :deep(.swiper-wrapper) {
      .swiper-slide {
        img {
          width: 100%;
          height: 100%;
          border-radius: 10px;
        }
      }
    }
    :deep(.swiper-pagination) {
      .swiper-pagination-bullet {
        width: 4px;
        height: 4px;
        border-radius: 2px;
        background: #fff;
      }
      .swiper-pagination-bullet-active {
        width: 10px;
      }
    }
  }
}
</style>
