import Layout from '@/layout'
const njgh = [
  {
    path: '/a/custom/njgh',
    component: Layout,
    redirect: '/a/custom/njgh/homePageConfig',
    children: [
      {
        path: 'homePageConfig',
        component: () =>
          import('@/views/custom/njgh/home-page-config/index.vue'),
        name: 'NJGHHomePageConfig',
        meta: { title: '来宾楼首页配置', icon: 'medaltype', affix: true, mall: true }
      },
      {
        path: 'muralSpaceConfig',
        component: () =>
          import('@/views/custom/njgh/mural-space-config/index.vue'),
        name: 'NJGHMuralSpaceConfig',
        meta: { title: '壁画空间配置', icon: 'medaltype', affix: true, mall: true }
      },
      {
        path: 'reservationConfig',
        component: () =>
          import('@/views/custom/njgh/reservation-config/index.vue'),
        name: 'NJGHReservationConfig',
        meta: { title: '参观预约配置', icon: 'medaltype', affix: true, mall: true }
      },
      {
        path: 'reservationOrder',
        component: () =>
          import('@/views/custom/njgh/reservation-order/index.vue'),
        name: 'NJGHReservationOrder',
        meta: { title: '预约订单管理', icon: 'medaltype', affix: true, mall: true }
      },
      {
        path: 'ticketVerificationLog',
        component: () =>
          import('@/views/custom/njgh/ticket-verification-log/index.vue'),
        name: 'NJGHTicketVerificationLog',
        meta: { title: '门票核销记录', icon: 'medaltype', affix: true, mall: true }
      },
      {
        path: 'audioGuideConfig',
        component: () =>
          import('@/views/custom/njgh/audio-guide-config/index.vue'),
        name: 'NJGHAudioGuideConfig',
        meta: { title: '语音讲解配置', icon: 'medaltype', affix: true, mall: true }
      }
    ]
  }
]
export default njgh