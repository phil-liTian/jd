window.addEventListener('__mc_request', (e: Event) => {
  chrome.runtime.sendMessage({
    type: 'REQUEST_CAPTURED',
    entry: (e as CustomEvent).detail,
  }).catch(() => {})
})
