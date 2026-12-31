import request from '@/utils/request'
const api = '/tlbs/'

function requestGetPlaceSuggestion(params) {
  return request({
    url: api + 'ws/place/v1/suggestion',
    method: 'get',
    params,
  })
}

export default {
  name: 'tlbsRequest',
  requestGetPlaceSuggestion,
}
