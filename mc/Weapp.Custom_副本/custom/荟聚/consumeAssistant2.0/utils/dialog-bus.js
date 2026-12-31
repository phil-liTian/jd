import { notifyCurrentPage } from './notify'

const _callbacks = new Map()
let _seq = 0

function genId() {
  _seq += 1
  return String(_seq)
}

function _hasObserver(name) {
  const pages = getCurrentPages()
  if (!pages || !pages.length) return false
  const page = pages[pages.length - 1]
  return !!(page.observers && typeof page.observers[name] === 'function')
}

function requestParkPop(callerId, callback) {
  if (!_hasObserver('onRequestParkPop')) {
    callback(null)
    return
  }
  _callbacks.set(callerId, callback)
  notifyCurrentPage({ name: 'onRequestParkPop', value: { callerId } })
}

function requestConfirmDialog(callerId, { title }, callback) {
  if (!_hasObserver('onRequestConfirmDialog')) {
    callback(false)
    return
  }
  _callbacks.set(callerId, callback)
  notifyCurrentPage({ name: 'onRequestConfirmDialog', value: { callerId, title } })
}

function replyParkPop(callerId, data) {
  const cb = _callbacks.get(callerId)
  _callbacks.delete(callerId)
  if (typeof cb === 'function') cb(data)
}

function replyConfirmDialog(callerId, confirmed) {
  const cb = _callbacks.get(callerId)
  _callbacks.delete(callerId)
  if (typeof cb === 'function') cb(confirmed)
}

export const dialogBus = { genId, requestParkPop, requestConfirmDialog, replyParkPop, replyConfirmDialog }
