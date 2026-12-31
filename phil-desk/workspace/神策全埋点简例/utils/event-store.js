let events = []
let sequence = 0
const listeners = []

function push(payload, mode) {
  const copy = JSON.parse(JSON.stringify(payload))
  events.unshift({
    id: ++sequence,
    event: copy.event || copy.type,
    time: new Date(copy.time || Date.now()).toLocaleTimeString(),
    mode,
    properties: copy.properties || {},
    payload: copy
  })
  events = events.slice(0, 100)
  listeners.slice().forEach(listener => listener())
}

function list() {
  return events.slice()
}

function subscribe(listener) {
  listeners.push(listener)
  return function () {
    const index = listeners.indexOf(listener)
    if (index !== -1) listeners.splice(index, 1)
  }
}

function clear() {
  events = []
  listeners.slice().forEach(listener => listener())
}

module.exports = { push, list, subscribe, clear }

