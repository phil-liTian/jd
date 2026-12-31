import axios from 'axios'

const api = axios.create({ baseURL: '/', timeout: 0 })

export async function concurrentRequest(id, delay) {
  const res = await api.get('/test/concurrent', { params: { id, delay } })
  return res.data
}

export async function createOrderNoIdempotent(businessKey) {
  const res = await api.post('/test/order/no-idempotent', null, {
    params: businessKey ? { businessKey } : {},
  })
  return res.data
}

export async function applyIdempotentToken(businessKey) {
  const res = await api.post('/test/order/apply-token', null, {
    params: businessKey ? { businessKey } : {},
  })
  return res.data
}

export async function submitOrderWithToken(token, body) {
  const res = await api.post('/test/order/submit', body || {}, {
    headers: { 'X-Idempotency-Token': token },
  })
  return res.data
}

export async function resetOrders() {
  const res = await api.get('/test/order/reset')
  return res.data
}
