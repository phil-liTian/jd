import { request } from '@/utils/request'

export function getList(data) {
  return request({
    url: '/rule/getList',
    methods: 'post',
    data,
  })
}

export function getOne(data) {
  return request({
    url: '/rule/getOne',
    methods: 'post',
    data,
  })
}

export function addRule(data) {
  return request({
    url: '/rule/add',
    methods: 'post',
    data,
  })
}

export function updateQuota(data) {
  return request({
    url: '/rule/updateQuota',
    methods: 'post',
    data,
  })
}

export function updateStatus(data) {
  return request({
    url: '/rule/updateStatus',
    methods: 'post',
    data,
  })
}

export function updateRule(data) {
  return request({
    url: '/rule/update',
    methods: 'post',
    data,
  })
}

export function getOrderList(data) {
  return request({
    url: '/order/getList',
    methods: 'post',
    data,
  })
}

export function getTagsrList(data) {
  return request({
    url: '/tag/getList',
    methods: 'post',
    data,
  })
}

export function getAdvanceGet(data) {
  return request({
    url: '/advancesetting/advanceGet',
    methods: 'post',
    data,
  })
}

export function saveAdvance(data) {
  return request({
    url: '/advancesetting/advanceSave',
    methods: 'post',
    data,
  })
}

export function updateRank(data) {
  return request({
    url: '/rule/updateRank',
    methods: 'post',
    data,
  })
}